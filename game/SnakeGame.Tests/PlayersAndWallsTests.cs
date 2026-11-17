using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class PlayersTests
{
    [Fact]
    public void MacDinh_MotNguoiDungPhimMuiTen()
    {
        var settings = new GameSettings();

        Assert.Equal(new[] { PlayerKind.Arrows }, settings.Players);
        Assert.False(settings.IsMultiplayer);
    }

    [Fact]
    public void GanHaiNguoiChungMay_GiuDungThuTu()
    {
        var settings = new GameSettings { Players = new[] { PlayerKind.Arrows, PlayerKind.Wasd } };

        Assert.Equal(new[] { PlayerKind.Arrows, PlayerKind.Wasd }, settings.Players);
        Assert.True(settings.IsMultiplayer);
    }

    [Fact]
    public void GanDanhSach_SuaMangGocSauDoKhongAnhHuong()
    {
        var players = new[] { PlayerKind.Arrows, PlayerKind.BotEasy };
        var settings = new GameSettings { Players = players };

        players[1] = PlayerKind.Wasd;

        Assert.Equal(PlayerKind.BotEasy, settings.Players[1]);
    }

    [Fact]
    public void NhieuBot_HopLe()
    {
        var settings = new GameSettings
        {
            Players = new[] { PlayerKind.Arrows, PlayerKind.BotEasy, PlayerKind.BotEasy, PlayerKind.BotEasy },
        };

        Assert.Equal(4, settings.Players.Count);
    }

    [Fact]
    public void DanhSachRong_BaoLoi()
    {
        var settings = new GameSettings();

        Assert.Throws<ArgumentOutOfRangeException>(() => settings.Players = Array.Empty<PlayerKind>());
    }

    [Fact]
    public void QuaSoNguoiToiDa_BaoLoi()
    {
        var settings = new GameSettings();
        var players = Enumerable.Repeat(PlayerKind.BotEasy, GameSettings.MaxPlayers + 1).ToArray();

        Assert.Throws<ArgumentOutOfRangeException>(() => settings.Players = players);
    }

    [Theory]
    [InlineData(PlayerKind.Arrows)]
    [InlineData(PlayerKind.Wasd)]
    public void HaiRanCungKieuPhim_BaoLoi(PlayerKind keyboard)
    {
        var settings = new GameSettings();

        Assert.Throws<ArgumentException>(() => settings.Players = new[] { keyboard, keyboard });
    }

    [Fact]
    public void Null_BaoLoi()
    {
        var settings = new GameSettings();

        Assert.Throws<ArgumentNullException>(() => settings.Players = null!);
    }
}

public class WallsTests
{
    [Fact]
    public void Tick_DamVaoTuongTrongBan_RanChet()
    {
        var game = TestHelpers.CreateEngine(10, 10);
        var snake = game.AddSnake(0, Direction.Right, null, new Point(3, 5), new Point(2, 5));
        game.Walls.Add(new Point(4, 5));

        game.Tick();

        Assert.False(snake.IsAlive);
        Assert.Equal(GameState.GameOver, game.State);
    }

    [Fact]
    public void Tick_DamVaoTuong_RuleNhanVaChamKieuObstacle()
    {
        var rule = new GhiVaCham(handles: false);
        var game = TestHelpers.CreateEngine(10, 10, rule);
        game.AddSnake(0, Direction.Right, null, new Point(3, 5));
        game.Walls.Add(new Point(4, 5));

        game.Tick();

        var collision = Assert.Single(rule.Collisions);
        Assert.Equal(CollisionType.Obstacle, collision.Type);
        Assert.Equal(new Point(4, 5), collision.Position);
    }

    [Fact]
    public void Tick_RuleNhanXuLyTuong_RanDiXuyenQua()
    {
        var game = TestHelpers.CreateEngine(10, 10, new GhiVaCham(handles: true));
        var snake = game.AddSnake(0, Direction.Right, null, new Point(3, 5));
        game.Walls.Add(new Point(4, 5));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(4, 5), snake.Head);
    }

    [Fact]
    public void Tick_XuyenCanhVaoOTuong_VanChet()
    {
        // Không viền đưa đầu từ (4, 2) sang (0, 2), mà (0, 2) là tường.
        var game = TestHelpers.CreateEngine(5, 5, new BorderlessRule());
        var snake = game.AddSnake(0, Direction.Right, null, new Point(4, 2));
        game.Walls.Add(new Point(0, 2));

        game.Tick();

        Assert.False(snake.IsAlive);
    }

    [Fact]
    public void Tick_ClassicRule_KhongNhanTuongTrongBan()
    {
        // ClassicRule chỉ xử lý cạnh bàn; tường trong bàn engine mặc định cho chết.
        var game = TestHelpers.CreateEngine(10, 10, new ClassicRule());
        var snake = game.AddSnake(0, Direction.Down, null, new Point(5, 5));
        game.Walls.Add(new Point(5, 6));

        game.Tick();

        Assert.False(snake.IsAlive);
    }

    [Fact]
    public void Tick_TuongKhongChanRanDiNgangQua()
    {
        var game = TestHelpers.CreateEngine(10, 10);
        var snake = game.AddSnake(0, Direction.Right, null, new Point(3, 5));
        game.Walls.Add(new Point(4, 4));
        game.Walls.Add(new Point(4, 6));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(4, 5), snake.Head);
    }

    [Fact]
    public void GetEmptyCells_BoQuaOTuong()
    {
        var game = TestHelpers.CreateEngine(3, 1);
        game.Walls.Add(new Point(1, 0));

        Assert.Equal(new[] { new Point(0, 0), new Point(2, 0) }, FoodSpawner.GetEmptyCells(game));
    }

    [Fact]
    public void Start_TuongLapGanKinBan_MoiChiVaoOConLai()
    {
        var settings = new GameSettings { Width = 4, Height = 1, FoodCount = 3 };
        var game = new GameEngine(settings, new Random(1));
        game.AddSnake(0, Direction.Left, null, new Point(0, 0));
        game.Walls.Add(new Point(1, 0));
        game.Walls.Add(new Point(2, 0));

        game.Start();

        var food = Assert.Single(game.Foods);
        Assert.Equal(new Point(3, 0), food.Position);
    }

    private sealed class GhiVaCham : IGameRule
    {
        private readonly bool _handles;

        public GhiVaCham(bool handles) => _handles = handles;

        public List<Collision> Collisions { get; } = new();

        public string Ten => "Ghi va chạm";

        public bool OnCollision(GameEngine game, Snake snake, Collision collision)
        {
            Collisions.Add(collision);
            return _handles;
        }
    }
}

public class PoisonFoodCountTests
{
    [Fact]
    public void Refill_MoiDocKhongTinhVaoSoMoi()
    {
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = 1 };
        var game = new GameEngine(settings, new Random(1));
        game.AddSnake(0, Direction.Right, null, new Point(1, 5));
        game.Foods.Add(new Food(new Point(8, 8), FoodType.Poison));

        game.Start();

        Assert.Equal(2, game.Foods.Count);
        // Mồi sinh thêm có thể là mồi thường hoặc mồi đặc biệt (vàng…), miễn không phải mồi do rule quản lý.
        Assert.Single(game.Foods, f => !FoodSpawner.IsRuleManaged(f.Type));
    }
}
