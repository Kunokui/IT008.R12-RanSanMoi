using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class GameSettingsTests
{
    [Theory]
    [InlineData(MapSize.Small, 15, 10)]
    [InlineData(MapSize.Medium, 26, 17)]
    [InlineData(MapSize.Large, 35, 24)]
    public void Map_DatCoBanDo_DoiKichThuocBan(MapSize map, int width, int height)
    {
        var settings = new GameSettings { Map = map };

        Assert.Equal(width, settings.Width);
        Assert.Equal(height, settings.Height);
    }

    [Theory]
    [InlineData(GameSpeed.Slow, 200)]
    [InlineData(GameSpeed.Normal, 150)]
    [InlineData(GameSpeed.Fast, 100)]
    public void Speed_DatTocDo_DoiInterval(GameSpeed speed, int interval)
    {
        var settings = new GameSettings { Speed = speed };

        Assert.Equal(interval, settings.Interval);
    }

    [Fact]
    public void MacDinh_KhopCoVuaVaTocDoVua()
    {
        var settings = new GameSettings();

        Assert.Equal(MapSize.Medium, settings.Map);
        Assert.Equal(GameSpeed.Normal, settings.Speed);
        Assert.Equal((settings.Width, settings.Height), GameSettings.GetMapDimensions(MapSize.Medium));
        Assert.Equal(GameSettings.GetBaseInterval(GameSpeed.Normal), settings.Interval);
    }

    [Fact]
    public void Create_GanDuCacLuaChon()
    {
        var settings = GameSettings.Create(MapSize.Large, GameSpeed.Fast, foodCount: 3);

        Assert.Equal(35, settings.Width);
        Assert.Equal(24, settings.Height);
        Assert.Equal(100, settings.Interval);
        Assert.Equal(3, settings.FoodCount);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(10)]
    public void Create_SoMoiNhieu_HopLe(int foodCount)
    {
        Assert.Equal(foodCount, GameSettings.Create(MapSize.Small, GameSpeed.Slow, foodCount).FoodCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(6)]
    [InlineData(11)]
    public void Create_SoMoiKhongHopLe_BaoLoi(int foodCount)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GameSettings.Create(MapSize.Small, GameSpeed.Slow, foodCount));
    }

    [Theory]
    [InlineData(0, 150)]
    [InlineData(4, 150)]
    [InlineData(5, 140)]
    [InlineData(12, 130)]
    [InlineData(1000, 50)]
    public void GetInterval_AnCangNhieuCangNhanh_KhongDuoiMin(int foodsEaten, int expected)
    {
        var settings = new GameSettings { Interval = 150, SpeedUpEvery = 5, SpeedUpStep = 10, MinInterval = 50 };

        Assert.Equal(expected, settings.GetInterval(foodsEaten));
    }

    [Fact]
    public void GetInterval_TatTangToc_GiuNguyen()
    {
        var settings = new GameSettings { Interval = 150, SpeedUpEvery = 0 };

        Assert.Equal(150, settings.GetInterval(100));
    }
}

public class FoodSpawnerTests
{
    private static GameEngine CreateEngine(int width, int height, int foodCount, int seed = 1)
    {
        var settings = new GameSettings { Width = width, Height = height, FoodCount = foodCount };
        return new GameEngine(settings, new Random(seed));
    }

    [Fact]
    public void Start_SinhDuSoMoi_KhongTrungRanVaKhongTrungNhau()
    {
        var game = CreateEngine(10, 10, foodCount: 5);
        var snake = game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5), new(1, 5));

        game.Start();

        Assert.Equal(5, game.Foods.Count);
        Assert.Equal(5, game.Foods.Select(f => f.Position).Distinct().Count());
        Assert.All(game.Foods, f =>
        {
            Assert.True(game.Grid.Contains(f.Position));
            Assert.False(snake.Contains(f.Position));
        });
    }

    [Fact]
    public void GetEmptyCells_BoQuaThanRanVaMoi()
    {
        var game = CreateEngine(3, 1, foodCount: 0);
        game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.Foods.Add(new Food(new Point(1, 0)));

        var cells = FoodSpawner.GetEmptyCells(game);

        Assert.Equal(new[] { new Point(2, 0) }, cells);
    }

    [Fact]
    public void GetEmptyCells_RanChetKhongChiemO()
    {
        var game = CreateEngine(2, 1, foodCount: 0);
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.KillSnake(snake);

        Assert.Equal(2, FoodSpawner.GetEmptyCells(game).Count);
    }

    [Fact]
    public void GetEmptyCells_IsBlocked_BoQuaOBiChan()
    {
        var game = CreateEngine(3, 1, foodCount: 0);

        var cells = FoodSpawner.GetEmptyCells(game, p => p.X == 1);

        Assert.Equal(new[] { new Point(0, 0), new Point(2, 0) }, cells);
    }

    [Fact]
    public void Start_BanGanKin_ChiSinhVaoOConTrong()
    {
        // Bàn 4×1, rắn chiếm 3 ô: chỉ còn đúng ô (3, 0).
        var game = CreateEngine(4, 1, foodCount: 3);
        game.AddSnake(0, Direction.Left, null, new(0, 0), new(1, 0), new(2, 0));

        game.Start();

        var food = Assert.Single(game.Foods);
        Assert.Equal(new Point(3, 0), food.Position);
    }

    [Fact]
    public void Start_BanKin_KhongSinhMoiVaKhongTreo()
    {
        var game = CreateEngine(2, 1, foodCount: 1);
        game.AddSnake(0, Direction.Left, null, new(0, 0), new(1, 0));

        game.Start();

        Assert.Empty(game.Foods);
    }

    [Fact]
    public void Start_CungSeed_ViTriMoiGiongNhau()
    {
        var a = CreateEngine(25, 17, foodCount: 3, seed: 42);
        var b = CreateEngine(25, 17, foodCount: 3, seed: 42);
        a.AddSnake((IController?)null);
        b.AddSnake((IController?)null);

        a.Start();
        b.Start();

        Assert.Equal(a.Foods.Select(f => f.Position), b.Foods.Select(f => f.Position));
    }

    [Fact]
    public void Tick_AnMoi_SinhMoiMoiVaTangToc()
    {
        var settings = new GameSettings
        {
            Width = 10, Height = 1, FoodCount = 1, Interval = 150, SpeedUpEvery = 1, SpeedUpStep = 10,
        };
        var game = new GameEngine(settings, new Random(1));
        game.AddSnake(0, Direction.Right, null, new(1, 0), new(0, 0));
        game.Foods.Add(new Food(new Point(2, 0)));
        game.Start(); // Đã đủ 1 mồi nên không sinh thêm.

        game.Tick();

        Assert.Equal(1, game.FoodsEaten);
        Assert.Equal(140, game.Interval);
        var food = Assert.Single(game.Foods);
        Assert.NotEqual(new Point(2, 0), food.Position);
        Assert.False(game.Snakes[0].Contains(food.Position));
    }

    [Fact]
    public void Interval_BatDauBangInterval_CuaSettings()
    {
        var game = CreateEngine(10, 10, foodCount: 0);

        Assert.Equal(game.Settings.Interval, game.Interval);
        Assert.Equal(0, game.FoodsEaten);
    }
}

public class BorderlessRuleTests
{
    [Theory]
    [InlineData(Direction.Right, 4, 2, 0, 2)]
    [InlineData(Direction.Left, 0, 2, 4, 2)]
    [InlineData(Direction.Up, 2, 0, 2, 4)]
    [InlineData(Direction.Down, 2, 4, 2, 0)]
    public void Tick_DiRaKhoiCanh_XuatHienCanhDoiDien(Direction direction, int x, int y, int expectedX, int expectedY)
    {
        var game = TestHelpers.CreateEngine(5, 5, new BorderlessRule());
        var snake = new Snake(0, new[] { new Point(x, y) }, direction);
        game.AddSnake(snake);

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(expectedX, expectedY), snake.Head);
    }

    [Fact]
    public void Tick_XuyenTuongVaoThanMinh_VanThua()
    {
        // Rắn dài nằm kín hàng 0 trên bàn 4×2, đầu ở (3, 0) đi sang phải → ra (0, 0) là thân mình.
        var game = TestHelpers.CreateEngine(4, 2, new BorderlessRule());
        var snake = game.AddSnake(0, Direction.Right, null, new(3, 0), new(2, 0), new(1, 0), new(0, 0), new(0, 1));

        game.Tick();

        Assert.False(snake.IsAlive);
        Assert.Equal(GameState.GameOver, game.State);
    }

    [Fact]
    public void Tick_XuyenTuongVaoODuoiCu_HopLe()
    {
        // Đầu (3, 0) sang phải → (0, 0) là đuôi; đuôi dời đi ở tick này nên không thua.
        var game = TestHelpers.CreateEngine(4, 1, new BorderlessRule());
        var snake = game.AddSnake(0, Direction.Right, null, new(3, 0), new(2, 0), new(1, 0), new(0, 0));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(0, 0), snake.Head);
    }

    [Fact]
    public void Tick_ClassicDungTruoc_DungTuongVanThua()
    {
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule(), new BorderlessRule());
        var snake = game.AddSnake(0, Direction.Right, null, new Point(4, 2));

        game.Tick();

        Assert.False(snake.IsAlive);
    }

    [Fact]
    public void Wrap_DiemTrongBan_GiuNguyen()
    {
        Assert.Equal(new Point(2, 3), BorderlessRule.Wrap(new Point(2, 3), new Grid(5, 5)));
    }
}
