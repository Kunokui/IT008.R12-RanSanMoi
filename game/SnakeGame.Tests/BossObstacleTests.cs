using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class BossObstacleTests
{
    // Ghi lại mọi va chạm engine báo cho rule, không nhận xử lý cái nào.
    private sealed class CollisionSpy : IGameRule
    {
        public List<Collision> Collisions { get; } = new();

        public string Ten => "Ghi va chạm";

        public bool OnCollision(GameEngine game, Snake snake, Collision collision)
        {
            Collisions.Add(collision);
            return false;
        }
    }

    // Bàn 10 × 10, boss đứng yên ở (4, 4) (gần giữa nhất mà cách đầu rắn hơn 3 ô), không có đòn.
    // Rắn 1 đốt ở (0, 4) đi sang phải: tick 3 tới (3, 4), tick 4 đâm vào boss. Mồi đạn dời ra góc để rắn không ăn.
    private static (GameEngine Game, BossRule Rule, Snake Snake, CollisionSpy Spy) Create(params IGameRule[] extraRules)
    {
        var spy = new CollisionSpy();
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MoveSeconds = 0 };
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(spy);
        settings.Rules.AddRange(extraRules);
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 4));
        game.Start();
        Assert.Single(game.Foods, f => f.Type == FoodType.Bullet).Position = new Point(9, 9);
        Assert.Equal(new Point(4, 4), rule.Boss!.Position);
        return (game, rule, snake, spy);
    }

    [Fact]
    public void DamVaoBoss_Chet()
    {
        var (game, _, snake, spy) = Create();

        game.Tick(3);
        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(3, 4), snake.Head);

        game.Tick();

        Assert.False(snake.IsAlive);
        Assert.Equal(new Point(3, 4), snake.Head);
        var collision = Assert.Single(spy.Collisions);
        Assert.Equal(CollisionType.RuleObstacle, collision.Type);
        Assert.Equal(new Point(4, 4), collision.Position);
        Assert.Equal(GameState.GameOver, game.State);
    }

    [Fact]
    public void Khien_DoMotLan_RanDungLai_BatTu2Giay_HetBatTuDamTiepThiChet()
    {
        var (game, _, snake, _) = Create();
        game.AddEffect(snake, new ShieldEffect());

        game.Tick(4);

        Assert.True(snake.IsAlive);
        Assert.False(snake.HasEffect<ShieldEffect>());
        Assert.True(snake.HasEffect<InvincibleEffect>());
        Assert.Equal(new Point(3, 4), snake.Head);

        // Interval 100 ms: bất tử 20 tick, cứ đâm boss thì đứng yên; hết bất tử mà vẫn đâm thì chết.
        game.Tick(10);
        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(3, 4), snake.Head);

        game.Tick(15);
        Assert.False(snake.IsAlive);
    }

    [Fact]
    public void BongMa_KhongDiXuyenBoss()
    {
        var (game, _, snake, _) = Create();
        game.AddEffect(snake, new GhostEffect(1000));

        game.Tick(4);

        Assert.False(snake.IsAlive);
        Assert.Equal(new Point(3, 4), snake.Head);
    }

    [Fact]
    public void BossHetMau_KhongConChan()
    {
        var (game, rule, _, _) = Create();

        rule.DamageBoss(game, rule.MaxHealth);

        Assert.False(game.IsRuleObstacle(new Point(4, 4)));
    }

    [Fact]
    public void OTrong_KhongGomOBoss()
    {
        var (game, rule, _, _) = Create();

        var cells = FoodSpawner.GetEmptyCells(game);

        Assert.DoesNotContain(cells, rule.Boss!.Contains);
        Assert.Equal(100 - 1 - 1 - Boss.Size * Boss.Size, cells.Count); // trừ rắn, mồi đạn, boss
        Assert.All(rule.Boss.Cells, c => Assert.True(game.IsRuleObstacle(c)));
    }

    [Fact]
    public void MocTuong_KhongMocLenOBoss()
    {
        var wallGrow = new WallGrowRule { SafeRadius = 0 };
        var (game, rule, snake, _) = Create(wallGrow);

        // Mọc tường tới khi kín bàn: mọi ô trống thành tường, trừ ô boss.
        for (int i = 0; i < 200; i++)
        {
            wallGrow.OnFoodEaten(game, snake, new Food(snake.Head));
        }

        Assert.Equal(100 - 1 - 1 - Boss.Size * Boss.Size, game.Walls.Count);
        Assert.DoesNotContain(game.Walls, rule.Boss!.Contains);
    }
}
