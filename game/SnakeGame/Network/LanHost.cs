using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace SnakeGame.Network;

/// <summary>
/// Máy chủ phòng: mở cổng TCP và nhận máy khách. <see cref="AcceptPending"/> không chặn, nên gọi được trong Timer tick.
/// </summary>
/// <remarks>Lần đầu mở cổng, Windows Firewall sẽ hỏi; phải bấm <i>Allow</i> cho mạng Private thì máy khác mới vào được.</remarks>
public sealed class LanHost : IDisposable
{
    /// <summary>Cổng mặc định của game.</summary>
    public const int DefaultPort = 5050;

    private readonly TcpListener _listener;

    private LanHost(TcpListener listener)
    {
        _listener = listener;
        Port = ((IPEndPoint)listener.LocalEndpoint).Port;
    }

    /// <summary>Cổng đang mở (khi mở bằng cổng 0 thì là cổng hệ điều hành chọn, dùng trong test).</summary>
    public int Port { get; }

    /// <summary>Mở cổng <paramref name="port"/> trên mọi card mạng.</summary>
    /// <exception cref="SocketException">Cổng đang bị chương trình khác dùng.</exception>
    public static LanHost Start(int port = DefaultPort)
    {
        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        return new LanHost(listener);
    }

    /// <summary>Nhận một máy khách đang chờ, hoặc null nếu chưa có ai. Không chặn.</summary>
    public LineConnection? AcceptPending() =>
        _listener.Pending() ? new LineConnection(_listener.AcceptTcpClient()) : null;

    /// <summary>
    /// Các địa chỉ IPv4 của máy này trên mạng LAN (bỏ loopback và card đang tắt), để máy chủ hiện cho người chơi nhập ở máy khách.
    /// </summary>
    public static IReadOnlyList<string> GetLocalIPv4Addresses() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up
                && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .SelectMany(n => n.GetIPProperties().UnicastAddresses)
            .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
            .Select(a => a.Address.ToString())
            .Distinct()
            .ToList();

    public void Dispose() => _listener.Stop();
}
