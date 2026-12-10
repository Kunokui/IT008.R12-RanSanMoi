using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

/// <summary>Số mồi đạn trên bàn theo số mồi người chơi chọn: nửa số mồi (làm tròn lên), từ 1 tới MaxBulletFood (3).</summary>
public class BossBulletFoodCountTests
{
    private static (GameEngine Game, BossRule Rule, Snake Snake) Create(int foodCount, int? bulletFoods = null)
    {
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MoveSeconds = 0, BulletFoodCount = bulletFoods };
        var settings = new GameSettings { Width = 26, Height = 17, FoodCount = foodCount, Interval = 100 };
        settings.Rules.Add(new BorderlessRule());
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(0, Direction.Right, null, new Point(2, 0), new Point(1, 0), new Point(0, 0));
        game.Start();
        return (game, rule, snake);
    }

    private static int Bullets(GameEngine game) => game.Foods.Count(f => f.Type == FoodType.Bullet);

    [Theory]
    [InlineData(0, 1)] // không mồi thường vẫn có 1 mồi đạn
    [InlineData(1, 1)]
    [InlineData(3, 2)]
    [InlineData(5, 3)]
    [InlineData(7, 3)]
    [InlineData(10, 3)] // nhiều mồi thì mồi đạn vẫn chỉ tới 3
    public void SoMoiDan_NuaSoMoiDaChon_ToiDa3(int foodCount, int expected)
    {
        var (game, rule, _) = Create(foodCount);

        Assert.Equal(expected, Bullets(game));
        Assert.All(game.Foods.Where(f => f.Type == FoodType.Bullet), f => Assert.False(rule.Boss!.Contains(f.Position)));
        Assert.Equal(game.Foods.Count, game.Foods.Select(f => f.Position).Distinct().Count()); // không hai mồi chung một ô
    }

    [Fact]
    public void AnMotMoiDan_SinhLaiChoDu()
    {
        var (game, _, snake) = Create(5);
        // Dời một mồi đạn tới ngay trước đầu rắn.
        game.Foods.First(f => f.Type == FoodType.Bullet).Position = new Point(3, 0);
        foreach (var other in game.Foods.Where(f => f.Position != new Point(3, 0) && f.Position.Y == 0).ToList())
            other.Position = new Point(other.Position.X, 16);

        game.Tick();

        Assert.Equal(4, snake.Length);
        Assert.Equal(3, Bullets(game));
    }

    [Fact]
    public void MaxBulletFood_DoiDuocGioiHan()
    {
        var rule = new BossRule { MaxBulletFood = 5 };

        Assert.Equal(5, rule.BulletFoodTarget(new GameSettings { FoodCount = 10 }));
        Assert.Equal(1, new BossRule { MaxBulletFood = 0 }.BulletFoodTarget(new GameSettings { FoodCount = 10 }));
    }

    [Fact]
    public void BulletFoodCount_GhiDeSoMoiDaChon()
    {
        var (game, _, _) = Create(10, bulletFoods: 2);

        Assert.Equal(2, Bullets(game));
    }
}
