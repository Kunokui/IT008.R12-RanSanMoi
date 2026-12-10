using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;
using SnakeGame.Network;

namespace SnakeGame.Tests;

public class BossSnapshotTests
{
    // Ván boss đang báo trước một đòn, boss đã mất 3 máu, có một viên đạn đang bay.
    private static (GameEngine Game, BossRule Rule, Snake Snake) CreateBossGame()
    {
        var attack = new FixedAttack("Đòn thử", new Point(0, 9), new Point(1, 9), new Point(2, 9));
        var rule = new BossRule(new[] { attack }) { StartDelaySeconds = 0.3, MoveSeconds = 0, MaxHealth = 10, MinWarningTicks = 1 };
        var settings = new GameSettings { Width = 15, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(new BorderlessRule());
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(4, Direction.Right, null, new Point(2, 0), new Point(1, 0), new Point(0, 0));
        game.Start();
        Assert.Single(game.Foods, f => f.Type == FoodType.Bullet).Position = new Point(14, 9);

        game.Tick(3);
        Assert.Equal(BossPhase.Warning, rule.Phase);
        rule.DamageBoss(game, 3, snake);
        rule.OnFoodEaten(game, snake, BossRule.CreateBulletFood(snake.Head));
        return (game, rule, snake);
    }

    private static GameEngine ViewOf(GameSnapshot snapshot) =>
        LanClientSession.CreateViewEngine(GameSnapshot.FromJson(snapshot.ToJson()));

    [Fact]
    public void KhongPhaiCheDoBoss_BossLaNull()
    {
        Assert.Null(TestHelpers.CreateEngine(15, 10).CreateSnapshot().Boss);
    }

    [Fact]
    public void MayKhach_DungLaiDuBoss_OCanhBao_Dan()
    {
        var (game, rule, snake) = CreateBossGame();
        var snapshot = game.CreateSnapshot();

        var view = ViewOf(snapshot);

        var viewRule = Assert.Single(view.Rules.OfType<BossRule>());
        Assert.Equal(rule.Boss!.Position, viewRule.Boss!.Position);
        Assert.Equal(7, viewRule.Boss.Health);
        Assert.Equal(10, viewRule.Boss.MaxHealth);
        Assert.Equal(BossPhase.Warning, viewRule.Phase);
        Assert.Equal(rule.PhaseTicksLeft, viewRule.PhaseTicksLeft);
        Assert.Equal("Đòn thử", viewRule.CurrentAttack!.Ten);
        Assert.True(viewRule.WarningCells.SetEquals(rule.WarningCells));
        Assert.Empty(viewRule.DangerCells);
        var bullet = Assert.Single(viewRule.Bullets);
        Assert.Equal(rule.Bullets[0].Position, bullet.Position);
        Assert.Equal(rule.Bullets[0].Direction, bullet.Direction);
        Assert.Same(view.Snakes.Single(s => s.Id == snake.Id), bullet.Owner);
        Assert.Equal(snapshot.ToJson(), view.CreateSnapshot().ToJson());
    }

    [Fact]
    public void MayKhach_OBossLaVatCan_GiongMayChu()
    {
        var (game, rule, _) = CreateBossGame();

        var view = ViewOf(game.CreateSnapshot());

        Assert.All(rule.Boss!.Cells, c => Assert.True(view.IsRuleObstacle(c)));
    }

    [Fact]
    public void ODangDanh_VaoSnapshot()
    {
        var (game, rule, _) = CreateBossGame();
        for (int i = 0; i < 50 && rule.Phase != BossPhase.Attacking; i++)
        {
            game.Tick();
        }

        var boss = game.CreateSnapshot().Boss!;

        Assert.Equal(BossPhase.Attacking, boss.Phase);
        Assert.Empty(boss.WarningCells);
        Assert.Equal(new[] { new Point(0, 9), new Point(1, 9), new Point(2, 9) }, boss.DangerCells);
    }

    [Fact]
    public void ApSnapshotKhongCoBoss_BoBossCu()
    {
        var (game, _, _) = CreateBossGame();
        var view = ViewOf(game.CreateSnapshot());
        var viewRule = view.Rules.OfType<BossRule>().Single();

        var plain = TestHelpers.CreateEngine(15, 10);
        plain.AddSnake(4, Direction.Right, null, new Point(2, 0));
        view.ApplySnapshot(plain.CreateSnapshot());

        Assert.Null(viewRule.Boss);
        Assert.Empty(viewRule.Bullets);
        Assert.Empty(viewRule.WarningCells);
        Assert.Null(view.CreateSnapshot().Boss);
    }
}
