using SnakeGame.Core;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests;

public class GoldFoodTests
{
    [Fact]
    public void Create_MoiVang_NamDiemMotDotCoThoiHan()
    {
        var settings = new GameSettings { Interval = 150 };

        var food = FoodFactory.Create(FoodType.Gold, new Point(4, 4), settings);

        Assert.Equal(FoodType.Gold, food.Type);
        Assert.Equal(FoodFactory.GoldPoints, food.Points);
        Assert.Equal(1, food.Growth);
        Assert.Equal(settings.SecondsToTicks(FoodFactory.GoldLifetimeSeconds), food.RemainingTicks);
        Assert.Equal(34, food.RemainingTicks); // 5 giây ở 150 ms/tick
    }

    [Fact]
    public void Tick_AnMoiVang_CongNamDiemVaDaiThem()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new(2, 5), new(1, 5));
        game.Foods.Add(FoodFactory.Create(FoodType.Gold, new Point(3, 5), game.Settings));
        int? diemMoi = null;
        game.ScoreChanged += (_, e) => diemMoi = e.Score;

        game.Tick(2);

        Assert.Equal(5, snake.Score);
        Assert.Equal(5, diemMoi);
        Assert.Equal(3, snake.Length);
        Assert.Empty(game.Foods);
    }

    [Fact]
    public void Tick_KhongAiAn_MoiVangBienMatDungHan()
    {
        // Bàn dài 100 ô để rắn chạy đủ số tick mà không đụng tường và không ăn mồi vàng ở cuối hàng.
        var game = new GameEngine(new GameSettings { Width = 100, Height = 1, FoodCount = 0 }, new Random(1));
        game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        var gold = FoodFactory.Create(FoodType.Gold, new Point(99, 0), game.Settings);
        int han = gold.RemainingTicks!.Value;
        game.Foods.Add(gold);

        game.Tick(han - 1);
        Assert.Contains(gold, game.Foods);

        game.Tick();
        Assert.DoesNotContain(gold, game.Foods);
    }

    [Fact]
    public void Tick_MoiVangBienMat_SinhMoiMoiBuVao()
    {
        var settings = new GameSettings { Width = 100, Height = 3, FoodCount = 1 };
        settings.SpecialFoods.Clear();
        var game = new GameEngine(settings, new Random(1));
        game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        var gold = new Food(new Point(99, 2), FoodType.Gold) { RemainingTicks = 1 };
        game.Foods.Add(gold);
        game.Start();

        game.Tick();

        var food = Assert.Single(game.Foods);
        Assert.NotSame(gold, food);
        Assert.Equal(FoodType.Normal, food.Type);
    }

    [Fact]
    public void MacDinh_BatMoiVang()
    {
        Assert.Contains(FoodType.Gold, new GameSettings().SpecialFoods);
    }

    [Fact]
    public void Spawn_TiLe100_MotMoiVangConLaiLaMoiThuong()
    {
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = 5, SpecialFoodChance = 1 };
        settings.SpecialFoods.Clear();
        settings.SpecialFoods.Add(FoodType.Gold);
        var game = new GameEngine(settings, new Random(3));
        game.AddSnake((IController?)null);

        game.Start();

        // Mỗi lúc tối đa một mồi đặc biệt, nên dù tỉ lệ 100% cũng chỉ có một mồi vàng.
        Assert.Equal(5, game.Foods.Count);
        Assert.Single(game.Foods, f => f.Type == FoodType.Gold);
        Assert.Equal(4, game.Foods.Count(f => f.Type == FoodType.Normal));
    }

    [Fact]
    public void Spawn_TiLeMacDinh_PhanLonLaMoiThuong()
    {
        var settings = new GameSettings();
        var random = new Random(7);
        int dacBiet = 0;
        for (int i = 0; i < 1000; i++)
        {
            if (FoodFactory.PickType(settings, random) != FoodType.Normal)
            {
                dacBiet++;
            }
        }

        // 15% của 1000 lần ≈ 150; cho biên rộng để test không phụ thuộc may rủi.
        Assert.InRange(dacBiet, 100, 200);
    }
}
