using SnakeGame.Core;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests;

/// <summary>Hiệu ứng giả để test khung: đếm số lần được gọi, tuỳ chọn đỡ va chạm.</summary>
internal sealed class CountingEffect : TimedEffect
{
    public CountingEffect(int durationTicks, bool blocksCollision = false)
        : base(durationTicks)
    {
        BlocksCollision = blocksCollision;
    }

    public override string Ten => "Thử";

    public bool BlocksCollision { get; }

    public int Applied { get; private set; }

    public int Ticked { get; private set; }

    public int Expired { get; private set; }

    public override void OnApplied(GameEngine game, Snake snake) => Applied++;

    public override void OnTick(GameEngine game, Snake snake) => Ticked++;

    public override void OnExpired(GameEngine game, Snake snake) => Expired++;

    public override bool OnCollision(GameEngine game, Snake snake, Collision collision) => BlocksCollision;
}

public class TimedEffectTests
{
    [Fact]
    public void AddEffect_GanVaoRanVaGoiOnApplied()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(3, 5));
        var effect = new CountingEffect(3);

        game.AddEffect(snake, effect);

        Assert.Same(effect, snake.GetEffect<CountingEffect>());
        Assert.True(snake.HasEffect<CountingEffect>());
        Assert.Equal(1, effect.Applied);
    }

    [Fact]
    public void Tick_HetThoiHan_GoKhoiRanVaGoiOnExpired()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(1, 5));
        var effect = new CountingEffect(3);
        game.AddEffect(snake, effect);

        game.Tick(2);
        Assert.True(snake.HasEffect<CountingEffect>());
        Assert.Equal(1, effect.RemainingTicks);

        game.Tick();
        Assert.False(snake.HasEffect<CountingEffect>());
        Assert.Equal(3, effect.Ticked);
        Assert.Equal(1, effect.Expired);
    }

    [Fact]
    public void AddEffect_CungLoai_LamMoiThoiHanKhongCongDon()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(1, 5));
        var first = new CountingEffect(5);
        game.AddEffect(snake, first);
        game.Tick(3); // còn 2

        var result = game.AddEffect(snake, new CountingEffect(5));

        Assert.Same(first, result);
        Assert.Single(snake.Effects);
        Assert.Equal(5, first.RemainingTicks);
        Assert.Equal(2, first.Applied);
    }

    [Fact]
    public void RemoveEffect_GoNgayVaGoiOnExpired()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(1, 5));
        var effect = new CountingEffect(10);
        game.AddEffect(snake, effect);

        game.RemoveEffect(snake, effect);

        Assert.Empty(snake.Effects);
        Assert.Equal(1, effect.Expired);
    }

    [Fact]
    public void Tick_HieuUngDoVaCham_CanThanMinhKhongChet()
    {
        // Đầu (2, 2) sang phải vào (3, 2) là đốt giữa thân (không phải đuôi) → tự cắn.
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new(2, 2), new(2, 3), new(3, 3), new(3, 2), new(3, 1));
        game.AddEffect(snake, new CountingEffect(3, blocksCollision: true));

        game.Tick();

        Assert.True(snake.IsAlive);
    }

    [Fact]
    public void Tick_KhongCoHieuUng_CanThanMinhThiChet()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new(2, 2), new(2, 3), new(3, 3), new(3, 2), new(3, 1));
        game.AddEffect(snake, new CountingEffect(3, blocksCollision: false));

        game.Tick();

        Assert.False(snake.IsAlive);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    public void Tick_HieuUngNTick_BaoVeDungNLanDiChuyen(int duration, bool songSot)
    {
        // Lần di chuyển 1: (0,2) → (1,2) an toàn. Lần 2: (1,2) → (2,2) là thân → tự cắn.
        // Hiệu ứng 1 tick đã hết trước lần 2 nên chết; hiệu ứng 2 tick vẫn đỡ được lần 2.
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(
            0, Direction.Right, null, new(0, 2), new(0, 3), new(1, 3), new(2, 3), new(2, 2), new(2, 1), new(2, 0));
        game.AddEffect(snake, new CountingEffect(duration, blocksCollision: true));

        game.Tick(2);

        Assert.Equal(songSot, snake.IsAlive);
    }

    [Fact]
    public void Tick_RanChet_HieuUngDungYen()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(1, 5));
        var effect = new CountingEffect(5);
        game.AddEffect(snake, effect);
        game.KillSnake(snake);

        game.Tick();

        Assert.Equal(5, effect.RemainingTicks);
    }
}

public class SpecialFoodFrameworkTests
{
    [Fact]
    public void Tick_MoiCoThoiGianTonTai_TuBienMat()
    {
        var game = TestHelpers.CreateEngine();
        game.AddSnake(0, Direction.Right, null, new Point(1, 1));
        game.Foods.Add(new Food(new Point(8, 8)) { RemainingTicks = 2 });

        game.Tick();
        Assert.Single(game.Foods);

        game.Tick();
        Assert.Empty(game.Foods);
    }

    [Fact]
    public void Tick_MoiKhongThoiHan_KhongBienMat()
    {
        var game = TestHelpers.CreateEngine();
        game.AddSnake(0, Direction.Right, null, new Point(1, 1));
        game.Foods.Add(new Food(new Point(8, 8)));

        game.Tick(5);

        Assert.Single(game.Foods);
    }

    [Fact]
    public void PickType_KhongBatMoiDacBiet_LuonLaMoiThuong()
    {
        var settings = new GameSettings { SpecialFoodChance = 1 };
        settings.SpecialFoods.Clear();

        Assert.Equal(FoodType.Normal, FoodFactory.PickType(settings, new Random(1)));
    }

    [Fact]
    public void PickType_TiLe0_LuonLaMoiThuong()
    {
        var settings = new GameSettings { SpecialFoodChance = 0 };
        settings.SpecialFoods.Add(FoodType.Normal);

        for (int i = 0; i < 50; i++)
        {
            Assert.Equal(FoodType.Normal, FoodFactory.PickType(settings, new Random(i)));
        }
    }

    [Fact]
    public void Create_MoiThuong_MotDiemMotDot()
    {
        var food = FoodFactory.Create(FoodType.Normal, new Point(2, 3), new GameSettings());

        Assert.Equal(new Point(2, 3), food.Position);
        Assert.Equal(1, food.Points);
        Assert.Equal(1, food.Growth);
        Assert.Null(food.Effect);
        Assert.Null(food.RemainingTicks);
    }

    [Theory]
    [InlineData(150, 5, 34)]
    [InlineData(200, 5, 25)]
    [InlineData(100, 2, 20)]
    [InlineData(150, 0.01, 1)]
    public void SecondsToTicks_QuyDoiTheoInterval(int interval, double seconds, int expected)
    {
        var settings = new GameSettings { Interval = interval };

        Assert.Equal(expected, settings.SecondsToTicks(seconds));
    }
}
