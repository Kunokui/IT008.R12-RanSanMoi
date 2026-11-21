using System.Net.Sockets;
using System.Text;
using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Network;

namespace SnakeGame.Tests;

public class LanMessageTests
{
    [Fact]
    public void ToJson_MotDong_EnumGhiBangTen_BoTruongNull()
    {
        string json = LanMessage.Input(Direction.Left).ToJson();

        Assert.DoesNotContain('\n', json);
        Assert.Contains("\"Input\"", json);
        Assert.Contains("\"Left\"", json);
        Assert.DoesNotContain("Snapshot", json);
    }

    [Theory]
    [MemberData(nameof(Messages))]
    public void FromJson_DocLaiDungThongDiep(LanMessage message)
    {
        var back = LanMessage.FromJson(message.ToJson());

        Assert.Equal(message.Type, back.Type);
        Assert.Equal(message.Name, back.Name);
        Assert.Equal(message.PlayerId, back.PlayerId);
        Assert.Equal(message.Move, back.Move);
        Assert.Equal(message.Time, back.Time);
    }

    public static TheoryData<LanMessage> Messages() => new()
    {
        LanMessage.Hello("Phước"),
        LanMessage.Welcome(1),
        LanMessage.Input(Direction.Down),
        LanMessage.Ping(123456),
        LanMessage.Pong(123456),
        LanMessage.Bye(),
    };

    [Fact]
    public void FromJson_State_GiuDuSnapshot()
    {
        var game = TestHelpers.CreateEngine();
        game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5));
        game.Foods.Add(FoodFactory.Create(FoodType.Gold, new Point(7, 7), game.Settings));

        var back = LanMessage.FromJson(LanMessage.State(game.CreateSnapshot()).ToJson());

        Assert.NotNull(back.Snapshot);
        Assert.Equal(new[] { new Point(3, 5), new Point(2, 5) }, back.Snapshot.Snakes[0].Body);
        Assert.Equal(FoodType.Gold, back.Snapshot.Foods[0].Type);
    }

    [Fact]
    public void FromJson_SaiDinhDang_BaoLoi()
    {
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => LanMessage.FromJson("{khong phai json"));
    }
}

public class NetworkControllerTests
{
    [Fact]
    public void GetDirection_MoiTickLayMotHuongTheoThuTu()
    {
        var controller = new NetworkController();
        controller.Enqueue(Direction.Up);
        controller.Enqueue(Direction.Left);

        Assert.Equal(Direction.Up, controller.GetDirection(null!, null!));
        Assert.Equal(Direction.Left, controller.GetDirection(null!, null!));
        Assert.Null(controller.GetDirection(null!, null!));
    }

    [Fact]
    public void Enqueue_QuaGioiHanHoacTrungHuongCuoi_BoQua()
    {
        var controller = new NetworkController();
        controller.Enqueue(Direction.Up);
        controller.Enqueue(Direction.Up);
        controller.Enqueue(Direction.Left);
        controller.Enqueue(Direction.Down);
        controller.Enqueue(Direction.Right);

        Assert.Equal(NetworkController.MaxQueued, controller.Count);
    }

    [Fact]
    public void Engine_RanNhanHuongTuMang()
    {
        var game = TestHelpers.CreateEngine();
        var controller = new NetworkController();
        var snake = game.AddSnake(0, Direction.Right, controller, new(3, 5), new(2, 5));
        controller.Enqueue(Direction.Up);

        game.Tick();

        Assert.Equal(new Point(3, 4), snake.Head);
    }
}

/// <summary>Test gửi nhận thật qua TCP trên 127.0.0.1 (cổng do hệ điều hành chọn).</summary>
public sealed class LineConnectionTests : IDisposable
{
    private readonly LanHost _host = LanHost.Start(0);
    private readonly LineConnection _client;
    private readonly LineConnection _server;

    public LineConnectionTests()
    {
        _client = LineConnection.Connect("127.0.0.1", _host.Port);
        _server = AcceptWithin(_host, 2000);
    }

    public void Dispose()
    {
        _client.Dispose();
        _server.Dispose();
        _host.Dispose();
    }

    private static LineConnection AcceptWithin(LanHost host, int timeoutMs)
    {
        var deadline = Environment.TickCount64 + timeoutMs;
        while (Environment.TickCount64 < deadline)
        {
            if (host.AcceptPending() is { } connection)
            {
                return connection;
            }

            Thread.Sleep(5);
        }

        throw new TimeoutException("Máy chủ không nhận được kết nối.");
    }

    [Fact]
    public void Send_HaiChieu_NhanDungThuTu()
    {
        _client.Send(LanMessage.Hello("a"));
        _client.Send(LanMessage.Input(Direction.Up));
        _server.Send(LanMessage.Welcome(1));

        Assert.Equal(LanMessageType.Hello, _server.Receive(2000)?.Type);
        Assert.Equal(Direction.Up, _server.Receive(2000)?.Move);
        Assert.Equal(1, _client.Receive(2000)?.PlayerId);
    }

    [Fact]
    public void Send_SnapshotQuaMang_ApDuocVaoEngineMayKhach()
    {
        var hostGame = TestHelpers.CreateEngine();
        hostGame.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5));
        hostGame.Tick(2);
        var clientGame = TestHelpers.CreateEngine();
        clientGame.AddSnake(0, Direction.Right, null, new Point(0, 0));

        _server.Send(LanMessage.State(hostGame.CreateSnapshot()));
        var received = _client.Receive(2000);
        clientGame.ApplySnapshot(received!.Snapshot!);

        Assert.Equal(hostGame.Snakes[0].Body, clientGame.Snakes[0].Body);
        Assert.Equal(hostGame.TickCount, clientGame.TickCount);
    }

    [Fact]
    public void ReceiveAll_LayHetHangDoi()
    {
        for (int i = 0; i < 10; i++)
        {
            _client.Send(LanMessage.Ping(i));
        }

        var all = new List<LanMessage>();
        var deadline = Environment.TickCount64 + 2000;
        while (all.Count < 10 && Environment.TickCount64 < deadline)
        {
            all.AddRange(_server.ReceiveAll());
            Thread.Sleep(5);
        }

        Assert.Equal(Enumerable.Range(0, 10).Select(i => (long?)i), all.Select(m => m.Time));
        Assert.Empty(_server.ReceiveAll());
    }

    [Fact]
    public void Receive_HetGio_TraVeNull()
    {
        Assert.Null(_server.Receive(50));
    }

    [Fact]
    public void Close_BenKiaBietMatKetNoi()
    {
        _client.Close();

        var deadline = Environment.TickCount64 + 2000;
        while (_server.IsConnected && Environment.TickCount64 < deadline)
        {
            Thread.Sleep(5);
        }

        Assert.False(_server.IsConnected);
        Assert.False(_client.Send(LanMessage.Bye()));
    }

    [Fact]
    public void DongJsonLoi_BiBoQua_DongSauVanNhan()
    {
        using var raw = new TcpClient("127.0.0.1", _host.Port);
        using var server2 = AcceptWithin(_host, 2000);
        var bytes = Encoding.UTF8.GetBytes("day khong phai json\n" + LanMessage.Bye().ToJson() + "\n");
        raw.GetStream().Write(bytes);

        var message = server2.Receive(2000);

        Assert.Equal(LanMessageType.Bye, message?.Type);
        Assert.Equal(1, server2.BadLines);
    }

    [Fact]
    public void BytesSent_DemDungSoByte()
    {
        var message = LanMessage.Hello("Phước");
        _client.Send(message);
        _server.Receive(2000);

        long expected = Encoding.UTF8.GetByteCount(message.ToJson()) + 1;
        Assert.Equal(expected, _client.BytesSent);
        Assert.Equal(expected, _server.BytesReceived);
    }

    [Fact]
    public void Connect_KhongCoMayChu_BaoLoi()
    {
        int port;
        using (var temp = LanHost.Start(0))
        {
            port = temp.Port;
        }

        Assert.ThrowsAny<Exception>(() => LineConnection.Connect("127.0.0.1", port, 1000));
    }
}
