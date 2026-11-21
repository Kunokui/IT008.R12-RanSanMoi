using SnakeGame.Core;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests;

public class LightningFoodTests
{
    // Bàn dài một hàng, rắn đi sang phải, các mồi đặt sẵn trên đường đi. Không tự sinh mồi, không tăng tốc theo số mồi.
    private static GameEngine CreateLine(int width = 100)
    {
        var settings = new GameSettings { Width = width, Height = 1, FoodCount = 0, Interval = 150, SpeedUpEvery = 0 };
        return new GameEngine(settings, new Random(1));
    }

    private static Food Lightning(GameEngine game, int x) =>
        FoodFactory.Create(FoodType.Lightning, new Point(x, 0), game.Settings);

    [Fact]
    public void Create_MoiTiaChop_CoHieuUng()
    {
        var food = FoodFactory.Create(FoodType.Lightning, new Point(1, 1), new GameSettings());

        Assert.Equal(FoodType.Lightning, food.Type);
        Assert.Equal(1, food.Points);
        Assert.Equal(1, food.Growth);
        Assert.NotNull(food.Effect);
        Assert.Null(food.RemainingTicks);
    }

    [Fact]
    public void Tick_AnTiaChop_NhanHieuUngVaVanNhanhHon()
    {
        var game = CreateLine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.Foods.Add(Lightning(game, 1));

        game.Tick();

        Assert.True(snake.HasEffect<LightningEffect>());
        Assert.Equal(90, game.Interval); // 150 × 0,6
    }

    [Fact]
    public void Tick_AnTiaChop_DiemCuaChinhNoKhongNhanDoi()
    {
        var game = CreateLine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.Foods.Add(Lightning(game, 1));

        game.Tick();

        Assert.Equal(1, snake.Score);
    }

    [Fact]
    public void Tick_TrongLucTiaChop_DiemMoiNhanDoi()
    {
        var game = CreateLine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.Foods.Add(Lightning(game, 1));
        game.Foods.Add(new Food(new Point(2, 0)));
        game.Foods.Add(FoodFactory.Create(FoodType.Gold, new Point(3, 0), game.Settings));

        game.Tick(3);

        Assert.Equal(1 + 2 + 10, snake.Score);
    }

    [Fact]
    public void Tick_HetTiaChop_TocDoVaDiemTroLaiBinhThuong()
    {
        var game = CreateLine(200);
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.Foods.Add(Lightning(game, 1));
        game.Tick();
        int han = snake.GetEffect<LightningEffect>()!.RemainingTicks;

        game.Tick(han);

        Assert.False(snake.HasEffect<LightningEffect>());
        Assert.Equal(150, game.Interval);
        Assert.Equal(1, game.GetScoreMultiplier(snake));
    }

    [Fact]
    public void DurationTicksFor_KeoDaiKhoangNamGiayThat()
    {
        var settings = new GameSettings { Interval = 150 };

        int ticks = LightningEffect.DurationTicksFor(settings);

        // Mỗi tick lúc có tia chớp dài 90 ms ⇒ 5 giây ≈ 56 tick.
        Assert.Equal(56, ticks);
        Assert.InRange(ticks * 150 * LightningEffect.SpeedFactor, 5000, 5100);
    }

    [Fact]
    public void Interval_KhongNhoHonMinTickInterval()
    {
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = 0, Interval = 25, SpeedUpEvery = 0 };
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(0, Direction.Right, null, new Point(1, 1));

        game.AddEffect(snake, new LightningEffect(10));

        Assert.Equal(GameEngine.MinTickInterval, game.Interval);
    }

    [Fact]
    public void Interval_RanCoTiaChopChet_TocDoTroLai()
    {
        var game = CreateLine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.AddEffect(snake, new LightningEffect(10));
        Assert.Equal(90, game.Interval);

        game.KillSnake(snake);

        Assert.Equal(150, game.Interval);
    }

    [Fact]
    public void Interval_KetHopTangTocTheoSoMoi()
    {
        var settings = new GameSettings
        {
            Width = 100, Height = 1, FoodCount = 0, Interval = 150, SpeedUpEvery = 1, SpeedUpStep = 10,
        };
        var game = new GameEngine(settings, new Random(1));
        game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.Foods.Add(FoodFactory.Create(FoodType.Lightning, new Point(1, 0), settings));

        game.Tick();

        // Ăn 1 mồi ⇒ 140 ms, nhân 0,6 vì tia chớp ⇒ 84 ms.
        Assert.Equal(84, game.Interval);
    }

    [Fact]
    public void MacDinh_BatMoiTiaChop()
    {
        Assert.Contains(FoodType.Lightning, new GameSettings().SpecialFoods);
    }
}
