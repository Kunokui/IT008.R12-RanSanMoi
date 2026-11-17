using System.Text.Json;
using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class SnapshotTests
{
    private static GameEngine CreatePlayedGame()
    {
        var settings = new GameSettings { Width = 15, Height = 10, FoodCount = 3 };
        ModeCatalog.Apply(settings, new[] { GameMode.Borderless, GameMode.Portal, GameMode.WallGrow });
        var game = new GameEngine(settings, new Random(3));
        game.AddSnake(new ScriptedController(null, Direction.Down, null, Direction.Left));
        game.AddSnake(new ScriptedController(Direction.Up, null, Direction.Right));
        game.Tick(15);

        // Bảo đảm snapshot có đủ mọi thứ dù 15 tick đầu chưa ăn được mồi nào.
        game.Walls.Add(new Point(0, 9));
        game.Walls.Add(new Point(14, 0));
        game.Foods.Add(PoisonRule.CreatePoison(new Point(7, 9)));
        return game;
    }

    private static GameEngine CreateClient(int width = 15, int height = 10) =>
        new(new GameSettings { Width = width, Height = height, FoodCount = 3 }, new Random(99));

    [Fact]
    public void QuaJsonRoiApLai_ChoRaDungTrangThaiCu()
    {
        var host = CreatePlayedGame();
        string json = host.CreateSnapshot().ToJson();

        var client = CreateClient();
        client.ApplySnapshot(GameSnapshot.FromJson(json));

        Assert.Equal(json, client.CreateSnapshot().ToJson());
        Assert.Equal(host.Snakes.Select(s => s.Body.ToArray()), client.Snakes.Select(s => s.Body.ToArray()));
        Assert.Equal(host.Foods.Select(f => (f.Position, f.Type, f.PairId)), client.Foods.Select(f => (f.Position, f.Type, f.PairId)));
        Assert.Equal(host.Walls.OrderBy(p => p.X).ThenBy(p => p.Y), client.Walls.OrderBy(p => p.X).ThenBy(p => p.Y));
        Assert.Equal(host.TickCount, client.TickCount);
        Assert.Equal(host.State, client.State);
    }

    [Fact]
    public void Snapshot_ChupDuThongTinRan()
    {
        var game = TestHelpers.CreateEngine(10, 10);
        var snake = game.AddSnake(3, Direction.Up, null, new(4, 4), new(4, 5));
        snake.Grow(2);
        game.AddScore(snake, 7);

        var s = Assert.Single(game.CreateSnapshot().Snakes);

        Assert.Equal(3, s.Id);
        Assert.Equal(new[] { new Point(4, 4), new Point(4, 5) }, s.Body);
        Assert.Equal(Direction.Up, s.Direction);
        Assert.True(s.IsAlive);
        Assert.Equal(7, s.Score);
        Assert.Equal(2, s.PendingGrowth);
    }

    [Fact]
    public void ToJson_MotDong_EnumGhiBangTen()
    {
        var game = TestHelpers.CreateEngine(10, 10);
        game.AddSnake(0, Direction.Right, null, new Point(1, 1));
        game.Foods.Add(PoisonRule.CreatePoison(new Point(5, 5)));

        string json = game.CreateSnapshot().ToJson();

        Assert.DoesNotContain('\n', json);
        Assert.Contains("\"Direction\":\"Right\"", json);
        Assert.Contains("\"Type\":\"Poison\"", json);
        Assert.Contains("\"State\":\"Playing\"", json);
    }

    [Fact]
    public void Apply_GiuControllerCuaRanCungId()
    {
        var host = TestHelpers.CreateEngine(10, 10);
        host.AddSnake(0, Direction.Right, null, new Point(1, 1));
        var client = TestHelpers.CreateEngine(10, 10);
        var controller = new ScriptedController();
        client.AddSnake(0, Direction.Left, controller, new Point(8, 8));

        client.ApplySnapshot(host.CreateSnapshot());

        var snake = Assert.Single(client.Snakes);
        Assert.Same(controller, snake.Controller);
        Assert.Equal(new Point(1, 1), snake.Head);
    }

    [Fact]
    public void Apply_SauDoStartKhongSinhThemMoi()
    {
        var host = TestHelpers.CreateEngine(15, 10);
        host.AddSnake(0, Direction.Right, null, new Point(1, 1));
        var client = CreateClient();

        client.ApplySnapshot(host.CreateSnapshot());
        client.Start();

        Assert.Empty(client.Foods);
    }

    [Fact]
    public void Apply_KhacKichThuocBan_BaoLoi()
    {
        var host = TestHelpers.CreateEngine(10, 10);

        Assert.Throws<ArgumentException>(() => CreateClient(15, 10).ApplySnapshot(host.CreateSnapshot()));
    }

    [Fact]
    public void Apply_KhacPhienBan_BaoLoi()
    {
        var snapshot = TestHelpers.CreateEngine(15, 10).CreateSnapshot() with { Version = 999 };

        Assert.Throws<ArgumentException>(() => CreateClient().ApplySnapshot(snapshot));
    }

    [Fact]
    public void FromJson_SaiDinhDang_BaoJsonException()
    {
        Assert.ThrowsAny<JsonException>(() => GameSnapshot.FromJson("{ khong phai json"));
        Assert.ThrowsAny<JsonException>(() => GameSnapshot.FromJson("null"));
    }

    [Fact]
    public void Apply_VanDaHet_ClientCungHet()
    {
        var host = TestHelpers.CreateEngine(10, 10);
        host.AddSnake(0, Direction.Right, null, new Point(9, 1));
        host.Tick();
        var client = TestHelpers.CreateEngine(10, 10);

        client.ApplySnapshot(host.CreateSnapshot());

        Assert.Equal(GameState.GameOver, client.State);
        Assert.False(Assert.Single(client.Snakes).IsAlive);
    }
}
