using SnakeGame.Core;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests;

// Mỗi lúc trên bàn chỉ có tối đa một mồi đặc biệt (việc còn lại của #12).
public class SpecialFoodLimitTests
{
    // Bàn 10 × 10, mồi sinh ra luôn là mồi đặc biệt nếu được phép.
    private static GameEngine CreateEngine(int foodCount, int seed = 1)
    {
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = foodCount, SpecialFoodChance = 1.0 };
        return new GameEngine(settings, new Random(seed));
    }

    [Fact]
    public void PickType_KhongChoMoiDacBiet_LuonLaMoiThuongVaKhongRutSoNgauNhien()
    {
        var settings = new GameSettings { SpecialFoodChance = 1.0 };
        var random = new Random(7);
        var reference = new Random(7);

        Assert.Equal(FoodType.Normal, FoodFactory.PickType(settings, random, allowSpecial: false));
        Assert.Equal(reference.Next(), random.Next()); // chuỗi ngẫu nhiên không bị lệch
    }

    [Fact]
    public void IsSpecial_ChiDungChoMoiDacBiet()
    {
        Assert.False(FoodSpawner.IsSpecial(FoodType.Normal));
        Assert.False(FoodSpawner.IsSpecial(FoodType.Poison));
        Assert.False(FoodSpawner.IsSpecial(FoodType.Portal));
        Assert.True(FoodSpawner.IsSpecial(FoodType.Gold));
        Assert.True(FoodSpawner.IsSpecial(FoodType.Ghost));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Refill_NhieuMoiCungLuc_ChiMotMoiDacBiet(int seed)
    {
        var game = CreateEngine(foodCount: 4, seed);

        FoodSpawner.Refill(game, 4);

        Assert.Equal(4, game.Foods.Count);
        Assert.Single(game.Foods, f => FoodSpawner.IsSpecial(f.Type));
        Assert.Equal(3, game.Foods.Count(f => f.Type == FoodType.Normal));
    }

    [Fact]
    public void SpawnFood_DaCoMoiDacBiet_MoiMoiLaMoiThuong()
    {
        var game = CreateEngine(foodCount: 0);
        game.Foods.Add(FoodFactory.Create(FoodType.Gold, new Point(0, 0), game.Settings));

        var food = FoodSpawner.SpawnFood(game);

        Assert.NotNull(food);
        Assert.Equal(FoodType.Normal, food.Type);
    }

    [Fact]
    public void SpawnFood_MoiDacBietCuDaMat_DuocSinhMoiDacBietMoi()
    {
        var game = CreateEngine(foodCount: 0);
        var gold = FoodFactory.Create(FoodType.Gold, new Point(0, 0), game.Settings);
        game.Foods.Add(gold);
        game.Foods.Remove(gold); // bị ăn hoặc hết hạn

        var food = FoodSpawner.SpawnFood(game);

        Assert.NotNull(food);
        Assert.True(FoodSpawner.IsSpecial(food.Type));
    }

    [Fact]
    public void SpawnFood_MoiDocVaCong_KhongTinhLaMoiDacBiet()
    {
        var game = CreateEngine(foodCount: 0);
        game.Foods.Add(FoodFactory.Create(FoodType.Normal, new Point(0, 0), game.Settings));
        game.Foods.Add(new Food(new Point(1, 0), FoodType.Poison));
        game.Foods.Add(new Food(new Point(2, 0), FoodType.Portal) { PairId = 1 });

        var food = FoodSpawner.SpawnFood(game);

        Assert.NotNull(food);
        Assert.True(FoodSpawner.IsSpecial(food.Type));
    }
}
