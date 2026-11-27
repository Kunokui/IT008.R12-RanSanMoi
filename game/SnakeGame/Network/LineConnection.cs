using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace SnakeGame.Network;

/// <summary>
/// Một kết nối TCP gửi/nhận <see cref="LanMessage"/>, mỗi thông điệp một dòng JSON.
/// </summary>
/// <remarks>
/// Nhận theo mẫu <b>producer–consumer</b> (chương 8): một <see cref="Thread"/> nền (<c>IsBackground = true</c>) đọc từng dòng
/// rồi đẩy vào hàng đợi có <c>lock</c>; luồng giao diện (Timer tick) gọi <see cref="ReceiveAll"/> để lấy hết ra xử lý.
/// Nhờ vậy luồng mạng không bao giờ chạm vào control WinForms.
/// Dừng luồng đọc bằng cách đóng socket (<see cref="Close"/>), không dùng <c>Thread.Abort</c> vì .NET 10 không hỗ trợ.
/// </remarks>
public sealed class LineConnection : ILanConnection
{
    private readonly TcpClient _client;
    private readonly StreamReader _reader;
    private readonly StreamWriter _writer;
    private readonly Queue<LanMessage> _inbox = new();
    private readonly object _inboxSync = new();
    private readonly object _sendSync = new();
    private readonly Thread _readThread;
    private volatile bool _closed;
    private long _bytesSent;
    private long _bytesReceived;
    private int _badLines;

    /// <summary>Bọc một <see cref="TcpClient"/> đã kết nối và bắt đầu luồng đọc.</summary>
    public LineConnection(TcpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        _client = client;
        _client.NoDelay = true; // Gói nhỏ gửi ngay, không chờ gom (giảm trễ mỗi tick).

        var stream = client.GetStream();
        var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        _reader = new StreamReader(stream, utf8);
        _writer = new StreamWriter(stream, utf8) { AutoFlush = true, NewLine = "\n" };
        RemoteEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "?";

        _readThread = new Thread(ReadLoop) { IsBackground = true, Name = $"LAN đọc {RemoteEndPoint}" };
        _readThread.Start();
    }

    /// <summary>Địa chỉ máy bên kia, ví dụ "192.168.1.5:50123".</summary>
    public string RemoteEndPoint { get; }

    /// <summary>Còn kết nối không. Thành false khi bên kia đóng, mạng lỗi, hoặc gọi <see cref="Close"/>.</summary>
    public bool IsConnected => !_closed;

    /// <summary>Tổng số byte đã gửi (tính cả ký tự xuống dòng).</summary>
    public long BytesSent => Interlocked.Read(ref _bytesSent);

    /// <summary>Tổng số byte đã nhận.</summary>
    public long BytesReceived => Interlocked.Read(ref _bytesReceived);

    /// <summary>Số dòng nhận được nhưng không đọc được JSON (bị bỏ qua).</summary>
    public int BadLines => Volatile.Read(ref _badLines);

    /// <summary>Kết nối tới máy chủ. Quá <paramref name="timeoutMs"/> thì báo <see cref="TimeoutException"/>.</summary>
    /// <exception cref="SocketException">Không kết nối được (sai IP, máy chủ chưa mở, tường lửa chặn…).</exception>
    public static LineConnection Connect(string host, int port, int timeoutMs = 3000)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(host);
        var client = new TcpClient();
        try
        {
            if (!client.ConnectAsync(host, port).Wait(timeoutMs))
            {
                throw new TimeoutException($"Không kết nối được tới {host}:{port} sau {timeoutMs} ms.");
            }
        }
        catch (AggregateException ex) when (ex.InnerException is not null)
        {
            client.Dispose();
            throw ex.InnerException;
        }
        catch
        {
            client.Dispose();
            throw;
        }

        return new LineConnection(client);
    }

    /// <summary>Gửi một thông điệp. Trả về false nếu kết nối đã đóng hoặc vừa lỗi (khi đó kết nối tự đóng).</summary>
    public bool Send(LanMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (_closed)
        {
            return false;
        }

        string json = message.ToJson();
        lock (_sendSync)
        {
            try
            {
                _writer.WriteLine(json);
                Interlocked.Add(ref _bytesSent, Encoding.UTF8.GetByteCount(json) + 1);
                return true;
            }
            catch (Exception ex) when (ex is IOException or ObjectDisposedException or InvalidOperationException)
            {
                Close();
                return false;
            }
        }
    }

    /// <summary>Lấy hết thông điệp đang chờ, theo đúng thứ tự nhận. Không chờ; hàng đợi rỗng thì trả về danh sách rỗng.</summary>
    public List<LanMessage> ReceiveAll()
    {
        lock (_inboxSync)
        {
            var messages = new List<LanMessage>(_inbox);
            _inbox.Clear();
            return messages;
        }
    }

    /// <summary>
    /// Chờ tối đa <paramref name="timeoutMs"/> để lấy một thông điệp (dùng <c>Monitor.Wait</c>).
    /// Trả về null nếu hết giờ hoặc kết nối đã đóng mà hàng đợi rỗng. Không gọi trên luồng giao diện.
    /// </summary>
    public LanMessage? Receive(int timeoutMs)
    {
        var deadline = Environment.TickCount64 + timeoutMs;
        lock (_inboxSync)
        {
            while (_inbox.Count == 0)
            {
                long left = deadline - Environment.TickCount64;
                if (_closed || left <= 0)
                {
                    return null;
                }

                Monitor.Wait(_inboxSync, (int)left);
            }

            return _inbox.Dequeue();
        }
    }

    /// <summary>Đóng kết nối. Luồng đọc tự kết thúc khi socket đóng.</summary>
    public void Close()
    {
        if (_closed)
        {
            return;
        }

        _closed = true;
        try
        {
            _client.Close();
        }
        catch (SocketException)
        {
        }

        lock (_inboxSync)
        {
            Monitor.PulseAll(_inboxSync); // Đánh thức ai đang chờ trong Receive.
        }
    }

    public void Dispose() => Close();

    // Producer: chạy trên luồng nền, đọc từng dòng và đẩy vào hàng đợi.
    private void ReadLoop()
    {
        try
        {
            while (!_closed)
            {
                string? line = _reader.ReadLine();
                if (line is null)
                {
                    break; // Bên kia đã đóng kết nối.
                }

                Interlocked.Add(ref _bytesReceived, Encoding.UTF8.GetByteCount(line) + 1);
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                LanMessage message;
                try
                {
                    message = LanMessage.FromJson(line);
                }
                catch (JsonException)
                {
                    Interlocked.Increment(ref _badLines);
                    continue;
                }

                lock (_inboxSync)
                {
                    _inbox.Enqueue(message);
                    Monitor.PulseAll(_inboxSync);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or ObjectDisposedException or SocketException)
        {
            // Mạng lỗi hoặc đã Close(): coi như mất kết nối.
        }
        finally
        {
            Close();
        }
    }
}
