using System.Net.Sockets;
using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Network;
using SnakeGame.UI;

namespace SnakeGame.Tests;

/// <summary>
/// Hai đầu kết nối giả trong bộ nhớ: gửi ở đầu này thì đầu kia nhận. Gửi qua JSON như mạng thật
/// để bắt lỗi serialize, nhưng không mở socket nào.
/// </summary>
internal sealed class FakeConnection : ILanConnection
{
    private readonly Queue<LanMessage> _inbox = new();

    public FakeConnection? Peer { get; private set; }

    public bool IsConnected { get; private set; } = true;

    public List<LanMessage> Sent { get; } = new();

    public static (FakeConnection Host, FakeConnection Guest) Pair()
    {
        var host = new FakeConnection();
        var guest = new FakeConnection();
        host.Peer = guest;
        guest.Peer = host;
        return (host, guest);
    }

    public bool Send(LanMessage message)
    {
        if (!IsConnected)
        {
            return false;
        }

        Sent.Add(message);
        Peer?._inbox.Enqueue(LanMessage.FromJson(message.ToJson()));
        return true;
    }

    public List<LanMessage> ReceiveAll()
    {
        var all = _inbox.ToList();
        _inbox.Clear();
        return all;
    }

    /// <summary>Giống socket thật: đóng một đầu thì đầu kia cũng thấy mất kết nối (sau khi đọc hết gói còn lại).</summary>
    public void Close()
    {
        IsConnected = false;
        if (Peer is not null)
        {
            Peer.IsConnected = false;
        }
    }

    /// <summary>Mất mạng mà không ai đóng socket (rút dây): không còn gói nào tới, nhưng IsConnected vẫn true.</summary>
    public void DropSilently() => Peer = null;

    public void Dispose() => Close();
}

public class LanSessionTests
{
    private static (LanHostSession Host, LanClientSession Client, FakeConnection HostEnd, FakeConnection GuestEnd) Connect()
    {
        var (hostEnd, guestEnd) = FakeConnection.Pair();
        var host = new LanHostSession(hostEnd, 0);
        var client = new LanClientSession(guestEnd, 0, "Phước");
        host.Poll(0);
        client.Poll(0);
        return (host, client, hostEnd, guestEnd);
    }

    private static GameEngine TwoSnakeGame(IController guest)
    {
        var game = TestHelpers.CreateEngine(12, 8);
        game.AddSnake(0, Direction.Right, null, new(3, 2), new(2, 2), new(1, 2));
        game.AddSnake(1, Direction.Left, guest, new(8, 5), new(9, 5), new(10, 5));
        game.Start();
        return game;
    }

    [Fact]
    public void VaoPhong_MayChuBietTenVaKhachSanSang_KhachBietMinhLaRan1()
    {
        var (host, client, _, _) = Connect();

        Assert.Equal("Phước", host.GuestName);
        Assert.True(host.GuestReady);
        Assert.Equal(LanHostSession.GuestPlayerId, client.PlayerId);
        Assert.True(host.IsConnected && client.IsConnected);
    }

    [Fact]
    public void PhimCuaKhach_DiVaoHangDoiCuaRanKhach_VaRanRe()
    {
        var (host, client, _, _) = Connect();
        var game = TwoSnakeGame(host.StartRound());

        client.SendInput(Direction.Up);
        host.Poll(10);
        game.Tick();

        Assert.Equal(Direction.Up, game.Snakes[1].Direction);
    }

    [Fact]
    public void StartRound_BoPhimConSotTuVanTruoc_VaChoKhachBaoSanSang()
    {
        var (host, client, _, _) = Connect();
        client.SendInput(Direction.Up);
        host.Poll(10);

        var input = host.StartRound();

        Assert.Equal(0, input.Count);
        Assert.False(host.GuestReady);
        client.SendReady();
        host.Poll(20);
        Assert.True(host.GuestReady);
    }

    [Fact]
    public void Snapshot_KhachChiGiuGoiMoiNhat_ApVaoEngineDeVeGiongMayChu()
    {
        var (host, client, _, _) = Connect();
        var game = TwoSnakeGame(host.StartRound());
        game.Foods.Add(FoodFactory.Create(FoodType.Gold, new Point(6, 6), game.Settings));

        host.SendState(game.CreateSnapshot());
        game.Tick();
        host.SendState(game.CreateSnapshot());
        client.Poll(10);

        var latest = client.TakeLatestSnapshot();
        Assert.NotNull(latest);
        Assert.Equal(game.TickCount, latest.TickCount);
        Assert.Null(client.TakeLatestSnapshot());

        var view = LanClientSession.CreateViewEngine(latest);
        Assert.Equal(game.Snakes.Select(s => s.Body.ToList()), view.Snakes.Select(s => s.Body.ToList()));
        Assert.Equal(FoodType.Gold, Assert.Single(view.Foods).Type);
        Assert.Equal(game.Grid.Width, view.Grid.Width);
    }

    [Fact]
    public void HetVan_KhachNhanKetQua_MotLan()
    {
        var (host, client, _, _) = Connect();

        host.SendResult(1);
        client.Poll(10);

        Assert.True(client.TryTakeResult(out int? winner));
        Assert.Equal(1, winner);
        Assert.False(client.TryTakeResult(out _));
    }

    [Fact]
    public void HetVan_Hoa_WinnerNull()
    {
        var (host, client, _, _) = Connect();

        host.SendResult(null);
        client.Poll(10);

        Assert.True(client.TryTakeResult(out int? winner));
        Assert.Null(winner);
    }

    [Fact]
    public void TryApply_SnapshotKhacPhienBan_NgatKetNoiCoLyDo_KhongVangLoi()
    {
        var (host, client, _, _) = Connect();
        var game = TwoSnakeGame(new NetworkController());
        var view = LanClientSession.CreateViewEngine(game.CreateSnapshot());
        var old = game.CreateSnapshot() with { Version = 1 };

        bool applied = client.TryApply(view, old);

        Assert.False(applied);
        Assert.False(client.IsConnected);
        Assert.Contains("phiên bản", client.DisconnectReason);
        host.Poll(10);
        Assert.False(host.IsConnected);
    }

    [Fact]
    public void Bye_BenKiaBietLaDoiThuDaRoiPhong()
    {
        var (host, client, _, _) = Connect();

        client.Leave();
        host.Poll(10);

        Assert.False(host.IsConnected);
        Assert.Contains("rời phòng", host.DisconnectReason);
        Assert.Equal("Bạn đã rời phòng.", client.DisconnectReason);
    }

    [Fact]
    public void SocketDong_KhongCoBye_BaoMatKetNoi()
    {
        var (host, _, hostEnd, _) = Connect();

        hostEnd.Peer!.Close();
        host.Poll(10);

        Assert.False(host.IsConnected);
        Assert.Contains("Mất kết nối", host.DisconnectReason);
    }

    [Fact]
    public void RutDayMang_QuaThoiGianCho_BaoMatKetNoi_ConTrongHanThiChuaBao()
    {
        var (host, _, hostEnd, guestEnd) = Connect();
        host.Poll(1); // Đọc nốt gói Pong khách gửi lúc vào phòng: lần nhận cuối là t = 1.
        guestEnd.DropSilently(); // Khách không gửi gì tới máy chủ nữa, socket vẫn "mở".

        host.Poll(1 + LanSession.TimeoutMs);
        Assert.True(host.IsConnected);

        host.Poll(2 + LanSession.TimeoutMs);
        Assert.False(host.IsConnected);
        Assert.Contains("giây", host.DisconnectReason);
        Assert.False(hostEnd.IsConnected);
    }

    [Fact]
    public void Ping_TuDongGuiMoiGiay_VaGiuKetNoiSong()
    {
        var (host, client, hostEnd, _) = Connect();
        int pingsBefore = hostEnd.Sent.Count(m => m.Type == LanMessageType.Ping);

        // 20 giây chỉ có Ping/Pong qua lại vẫn không bị coi là mất kết nối.
        for (long t = 100; t <= 20_000; t += 100)
        {
            host.Poll(t);
            client.Poll(t + 30);
        }

        Assert.True(host.IsConnected && client.IsConnected);
        Assert.True(hostEnd.Sent.Count(m => m.Type == LanMessageType.Ping) - pingsBefore >= 19);
        Assert.NotNull(host.PingMs);
        Assert.NotNull(client.PingMs);
    }

    [Fact]
    public void Pong_TinhDoTreTheoMocThoiGianTraVe()
    {
        var (host, client, _, _) = Connect(); // Poll(0) của máy chủ đã gửi Ping(0).

        client.Poll(5); // Khách trả Pong(0).
        host.Poll(42);

        Assert.Equal(42, host.PingMs);
    }

    [Fact]
    public void SauKhiMatKetNoi_GuiKhongLamGi_KhongVangLoi()
    {
        var (host, client, _, _) = Connect();
        client.Leave();

        client.SendInput(Direction.Up);
        client.SendReady();
        host.Poll(10);
        host.SendState(TwoSnakeGame(new NetworkController()).CreateSnapshot());
        host.SendResult(0);

        Assert.False(host.IsConnected);
    }
}

public class LanMessageNewTypesTests
{
    [Fact]
    public void Result_VaReady_DocLaiDung()
    {
        var result = LanMessage.FromJson(LanMessage.Result(1).ToJson());
        var draw = LanMessage.FromJson(LanMessage.Result(null).ToJson());
        var ready = LanMessage.FromJson(LanMessage.Ready().ToJson());

        Assert.Equal(LanMessageType.Result, result.Type);
        Assert.Equal(1, result.PlayerId);
        Assert.Equal(LanMessageType.Result, draw.Type);
        Assert.Null(draw.PlayerId);
        Assert.Equal(LanMessageType.Ready, ready.Type);
    }
}

public class LanAddressTests
{
    [Theory]
    [InlineData("VirtualBox Host-Only Network", true)]
    [InlineData("vEthernet (WSL) Hyper-V Virtual Ethernet Adapter", true)]
    [InlineData("VMware Network Adapter VMnet8", true)]
    [InlineData("Wi-Fi Intel(R) Wi-Fi 6 AX201", false)]
    [InlineData("Radmin VPN Famatech Radmin VPN Ethernet Adapter", false)]
    public void IsVirtualAdapter_NhanRaCardAo(string name, bool expected) =>
        Assert.Equal(expected, LanHost.IsVirtualAdapter(name));

    [Fact]
    public void GetLocalAddresses_CardThatXepTruocCardAo()
    {
        var addresses = LanHost.GetLocalAddresses();

        Assert.Equal(addresses.OrderBy(a => a.IsVirtual).Select(a => a.Address), addresses.Select(a => a.Address));
        Assert.DoesNotContain(addresses, a => a.Address == "127.0.0.1");
    }

    [Fact]
    public void DescribeConnectError_TuChoi_GoiYKiemTraMayChu()
    {
        var ex = new SocketException((int)SocketError.ConnectionRefused);

        string text = LanLobbyForm.DescribeConnectError(ex, "192.168.1.5", 5050);

        Assert.Contains("cổng 5050 không có ai nghe", text);
    }

    [Fact]
    public void DescribeConnectError_HetGio_GoiYTuongLuaVaRadmin()
    {
        string text = LanLobbyForm.DescribeConnectError(new TimeoutException(), "10.0.0.2", 5050);

        Assert.Contains("Radmin", text);
    }
}
