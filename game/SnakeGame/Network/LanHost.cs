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

    /// <summary>
    /// Các địa chỉ IPv4 kèm tên card mạng, để sảnh LAN hiện cho người chơi chọn đúng IP. Card thật (Wi-Fi, Ethernet)
    /// và Radmin VPN xếp trước, card ảo (VirtualBox, VMware, Hyper-V, WSL) xếp sau và được đánh dấu.
    /// </summary>
    public static IReadOnlyList<LocalAddress> GetLocalAddresses() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up
                && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .SelectMany(n => n.GetIPProperties().UnicastAddresses
                .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                .Select(a => new LocalAddress(a.Address.ToString(), n.Name, IsVirtualAdapter(n.Name + " " + n.Description))))
            .DistinctBy(a => a.Address)
            .OrderBy(a => a.IsVirtual)
            .ToList();

    /// <summary>Tên hoặc mô tả card mạng có phải card ảo của máy ảo / WSL không (IP của nó máy khác không vào được).</summary>
    public static bool IsVirtualAdapter(string nameAndDescription)
    {
        ArgumentNullException.ThrowIfNull(nameAndDescription);
        string[] markers = ["VirtualBox", "VMware", "vEthernet", "Hyper-V", "WSL", "Docker", "Npcap Loopback"];
        return markers.Any(m => nameAndDescription.Contains(m, StringComparison.OrdinalIgnoreCase));
    }

    public void Dispose() => _listener.Stop();
}

/// <summary>Một địa chỉ IPv4 của máy này và tên card mạng mang địa chỉ đó.</summary>
/// <param name="IsVirtual">Card ảo (máy ảo, WSL…): thường không dùng để chơi LAN được.</param>
public sealed record LocalAddress(string Address, string InterfaceName, bool IsVirtual);
