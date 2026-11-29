using SnakeGame.Core;

namespace SnakeGame.Network;

/// <summary>
/// Phần chung của một phiên chơi LAN (máy chủ hoặc máy khách) trên một kết nối đã mở.
/// Không chạm vào WinForms: giao diện gọi <see cref="Poll"/> trong Timer tick (luồng giao diện) để lấy các thông điệp
/// mà luồng nền của <see cref="LineConnection"/> đã xếp vào hàng đợi, rồi đọc lại trạng thái phiên.
/// </summary>
/// <remarks>
/// Phiên tự trả lời Ping, tự gửi Ping mỗi <see cref="PingIntervalMs"/> để đo độ trễ và để bên kia biết mình còn sống.
/// Quá <see cref="TimeoutMs"/> không nhận được gì thì coi là mất kết nối (rút dây mạng, tắt Wi-Fi: TCP không tự báo ngay).
/// Thời gian truyền vào từ ngoài (<c>nowMs</c>) để unit test giả lập được việc hết giờ.
/// </remarks>
public abstract class LanSession : IDisposable
{
    /// <summary>Khoảng cách giữa hai lần gửi Ping.</summary>
    public const int PingIntervalMs = 1000;

    /// <summary>Không nhận được thông điệp nào trong khoảng này thì coi như mất kết nối.</summary>
    public const int TimeoutMs = 5000;

    private long _lastReceivedMs;
    private long _lastPingMs;

    protected LanSession(ILanConnection connection, long nowMs)
    {
        ArgumentNullException.ThrowIfNull(connection);
        Connection = connection;
        _lastReceivedMs = nowMs;
        _lastPingMs = nowMs - PingIntervalMs; // Lần Poll đầu gửi Ping ngay.
    }

    protected ILanConnection Connection { get; }

    /// <summary>Độ trễ đi và về đo bằng Ping gần nhất (ms), null nếu chưa đo được.</summary>
    public long? PingMs { get; private set; }

    /// <summary>Lý do mất kết nối để hiện cho người chơi, null khi còn kết nối.</summary>
    public string? DisconnectReason { get; private set; }

    public bool IsConnected => DisconnectReason is null;

    /// <summary>
    /// Xử lý hết thông điệp đang chờ, kiểm tra mất kết nối và gửi Ping khi tới lúc. Gọi trên luồng giao diện.
    /// </summary>
    /// <param name="nowMs">Thời điểm hiện tại tính bằng ms (thường là <c>Environment.TickCount64</c>).</param>
    public void Poll(long nowMs)
    {
        if (!IsConnected)
        {
            return;
        }

        var messages = Connection.ReceiveAll();
        if (messages.Count > 0)
        {
            _lastReceivedMs = nowMs;
        }

        foreach (var message in messages)
        {
            switch (message.Type)
            {
                case LanMessageType.Ping:
                    Connection.Send(LanMessage.Pong(message.Time ?? 0));
                    break;
                case LanMessageType.Pong when message.Time is long sentAt:
                    PingMs = Math.Max(0, nowMs - sentAt);
                    break;
                case LanMessageType.Bye:
                    Disconnect("Người chơi bên kia đã rời phòng.");
                    return;
                default:
                    Handle(message);
                    break;
            }

            if (!IsConnected)
            {
                return;
            }
        }

        if (!Connection.IsConnected)
        {
            Disconnect("Mất kết nối với máy bên kia.");
            return;
        }

        if (nowMs - _lastReceivedMs > TimeoutMs)
        {
            Disconnect($"Không nhận được dữ liệu từ máy bên kia trong {TimeoutMs / 1000} giây, coi như mất kết nối.");
            return;
        }

        if (nowMs - _lastPingMs >= PingIntervalMs)
        {
            _lastPingMs = nowMs;
            Connection.Send(LanMessage.Ping(nowMs));
        }
    }

    /// <summary>Chủ động rời phòng: báo Bye cho bên kia rồi đóng kết nối.</summary>
    public void Leave()
    {
        if (IsConnected)
        {
            Connection.Send(LanMessage.Bye());
            Disconnect("Bạn đã rời phòng.");
        }
    }

    public void Dispose()
    {
        Leave();
        Connection.Dispose();
        GC.SuppressFinalize(this);
    }

    /// <summary>Xử lý thông điệp riêng của máy chủ hoặc máy khách (Ping, Pong, Bye đã xử lý ở lớp cha).</summary>
    protected abstract void Handle(LanMessage message);

    /// <summary>Đánh dấu mất kết nối với lý do cho trước rồi đóng socket. Gọi nhiều lần thì giữ lý do đầu tiên.</summary>
    protected void Disconnect(string reason)
    {
        DisconnectReason ??= reason;
        Connection.Close();
    }

    /// <summary>Gửi nếu còn kết nối; gửi lỗi thì coi như mất kết nối.</summary>
    protected void SendOrDisconnect(LanMessage message)
    {
        if (IsConnected && !Connection.Send(message))
        {
            Disconnect("Mất kết nối với máy bên kia.");
        }
    }
}

/// <summary>
/// Phiên phía máy chủ: máy chủ chạy <see cref="GameEngine"/> duy nhất, rắn của máy khách nhận hướng qua
/// <see cref="GuestInput"/>, mỗi tick gửi <see cref="GameSnapshot"/> cho máy khách.
/// </summary>
public sealed class LanHostSession : LanSession
{
    /// <summary>Máy chủ là rắn 0, máy khách là rắn 1.</summary>
    public const int GuestPlayerId = 1;

    /// <summary>Nhận kết nối của máy khách và gửi Welcome ngay.</summary>
    public LanHostSession(ILanConnection connection, long nowMs)
        : base(connection, nowMs)
    {
        SendOrDisconnect(LanMessage.Welcome(GuestPlayerId));
    }

    /// <summary>Tên máy khách gửi trong Hello.</summary>
    public string GuestName { get; private set; } = "Khách";

    /// <summary>Hàng đợi hướng của rắn máy khách trong ván hiện tại. Mỗi ván tạo mới bằng <see cref="StartRound"/>.</summary>
    public NetworkController GuestInput { get; private set; } = new();

    /// <summary>Máy khách đã sẵn sàng chơi (vừa vào phòng, hoặc vừa bấm "Chơi lại" sau ván trước).</summary>
    public bool GuestReady { get; private set; }

    /// <summary>
    /// Bắt đầu ván mới: tạo hàng đợi hướng mới cho rắn máy khách (bỏ phím còn sót từ ván trước) và
    /// chờ máy khách báo sẵn sàng cho ván sau.
    /// </summary>
    public NetworkController StartRound()
    {
        GuestReady = false;
        GuestInput = new NetworkController();
        return GuestInput;
    }

    /// <summary>Gửi trạng thái ván sau một tick.</summary>
    public void SendState(GameSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        SendOrDisconnect(LanMessage.State(snapshot));
    }

    /// <summary>Báo hết ván, gửi sau gói trạng thái cuối. <paramref name="winnerId"/> null là hoà.</summary>
    public void SendResult(int? winnerId) => SendOrDisconnect(LanMessage.Result(winnerId));

    protected override void Handle(LanMessage message)
    {
        switch (message.Type)
        {
            case LanMessageType.Hello:
                GuestName = string.IsNullOrWhiteSpace(message.Name) ? GuestName : message.Name.Trim();
                GuestReady = true;
                break;
            case LanMessageType.Ready:
                GuestReady = true;
                break;
            case LanMessageType.Input when message.Move is Direction move:
                GuestInput.Enqueue(move);
                break;
        }
    }
}

/// <summary>
/// Phiên phía máy khách: gửi phím lên, nhận snapshot về. Chỉ giữ snapshot mới nhất, vì vẽ trạng thái cũ không có ích.
/// </summary>
public sealed class LanClientSession : LanSession
{
    private GameSnapshot? _latest;
    private bool _hasResult;
    private int? _winnerId;

    /// <summary>Gửi Hello ngay khi tạo phiên.</summary>
    public LanClientSession(ILanConnection connection, long nowMs, string name = "Khách")
        : base(connection, nowMs)
    {
        SendOrDisconnect(LanMessage.Hello(name));
    }

    /// <summary>Số thứ tự rắn của máy này (máy chủ báo trong Welcome).</summary>
    public int PlayerId { get; private set; } = LanHostSession.GuestPlayerId;

    /// <summary>
    /// Các snapshot đã nhận, chờ phát đều nhịp. Form ván chơi lấy ra bằng <see cref="SnapshotBuffer.Next"/>
    /// thay vì vẽ ngay gói mới nhất, để rắn không giật khi gói tới không đều.
    /// </summary>
    public SnapshotBuffer Buffer { get; } = new();

    /// <summary>Snapshot mới nhất chưa được lấy ra, null nếu không có gì mới. Sảnh dùng để biết ván mới đã bắt đầu.</summary>
    public GameSnapshot? LatestSnapshot => _latest;

    /// <summary>Lấy snapshot mới nhất ra để vẽ (lần lấy sau trả về null cho tới khi có gói mới).</summary>
    public GameSnapshot? TakeLatestSnapshot()
    {
        var snapshot = _latest;
        _latest = null;
        return snapshot;
    }

    /// <summary>Lấy kết quả ván nếu máy chủ vừa báo hết ván. Trả về false nếu chưa có.</summary>
    public bool TryTakeResult(out int? winnerId)
    {
        winnerId = _winnerId;
        if (!_hasResult)
        {
            return false;
        }

        _hasResult = false;
        return true;
    }

    /// <summary>Bỏ snapshot và kết quả còn sót của ván trước.</summary>
    public void ClearRound()
    {
        _latest = null;
        _hasResult = false;
        _winnerId = null;
        Buffer.Clear();
    }

    /// <summary>Gửi hướng muốn đi lên máy chủ.</summary>
    public void SendInput(Direction direction) => SendOrDisconnect(LanMessage.Input(direction));

    /// <summary>Báo máy chủ là đã bấm "Chơi lại".</summary>
    public void SendReady() => SendOrDisconnect(LanMessage.Ready());

    /// <summary>
    /// Tạo engine chỉ để vẽ ở máy khách từ snapshot đầu tiên. Engine này không bao giờ gọi <see cref="GameEngine.Tick"/>,
    /// chỉ nhận <see cref="GameEngine.ApplySnapshot"/>, nên <c>BoardControl</c> vẽ được y như ván chơi trên máy.
    /// </summary>
    /// <exception cref="ArgumentException">Snapshot khác phiên bản (hai máy chạy hai bản game khác nhau).</exception>
    public static GameEngine CreateViewEngine(GameSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var settings = new GameSettings
        {
            Width = snapshot.Width,
            Height = snapshot.Height,
            Interval = snapshot.Interval,
            FoodCount = 0,
        };
        var engine = new GameEngine(settings, new Random(0));
        engine.ApplySnapshot(snapshot);
        return engine;
    }

    /// <summary>
    /// Áp snapshot vào engine của máy khách. Snapshot hỏng hoặc khác phiên bản thì ngắt kết nối với lý do rõ ràng
    /// thay vì văng lỗi. Trả về true nếu áp được.
    /// </summary>
    public bool TryApply(GameEngine engine, GameSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(engine);
        ArgumentNullException.ThrowIfNull(snapshot);
        try
        {
            engine.ApplySnapshot(snapshot);
            return true;
        }
        catch (ArgumentException ex)
        {
            Connection.Send(LanMessage.Bye());
            Disconnect($"Không đọc được dữ liệu từ máy chủ (hai máy có thể chạy hai phiên bản game khác nhau). {ex.Message}");
            return false;
        }
    }

    protected override void Handle(LanMessage message)
    {
        switch (message.Type)
        {
            case LanMessageType.Welcome when message.PlayerId is int id:
                PlayerId = id;
                break;
            case LanMessageType.State when message.Snapshot is not null:
                _latest = message.Snapshot;
                Buffer.Add(message.Snapshot);
                break;
            case LanMessageType.Result:
                _hasResult = true;
                _winnerId = message.PlayerId;
                break;
        }
    }
}
