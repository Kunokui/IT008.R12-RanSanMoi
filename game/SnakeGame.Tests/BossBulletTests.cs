using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class BossBulletTests
{
    // Bàn 10 × 10, rắn dài 1 đốt đi thẳng, boss đặt ở (4, 4) – (5, 5). Không có đòn, không có mồi thường.
    private static (GameEngine Game, BossRule Rule, Snake Snake) Create(Point head, int maxHealth = 10, params Point[] walls)
    {
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MaxHealth = maxHealth };
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(0, Direction.Right, null, head);
        game.Walls.UnionWith(walls);
        game.Start();
        Assert.Equal(new Point(4, 4), rule.Boss!.Position);
        return (game, rule, snake);
    }

    private static Food BulletFood(GameEngine game) => Assert.Single(game.Foods, f => f.Type == FoodType.Bullet);

    [Fact]
    public void OnStart_CoDungMotMoiDanKhongDeLenBoss()
    {
        var (game, rule, _) = Create(new Point(0, 4));

        var food = BulletFood(game);

        Assert.False(rule.Boss!.Contains(food.Position));
        Assert.True(FoodSpawner.IsRuleManaged(FoodType.Bullet));
        Assert.False(FoodSpawner.IsSpecial(FoodType.Bullet));
    }

    [Fact]
    public void MoiDan_KhongTinhVaoSoMoiThuong()
    {
        var settings = GameSettings.Create(MapSize.Small, GameSpeed.Normal, foodCount: 3);
        ModeCatalog.Apply(settings, new[] { GameMode.Boss });
        var game = new GameEngine(settings, new Random(1));
        game.AddSnake((IController?)null);

        game.Start();

        Assert.Equal(3, game.Foods.Count(f => f.Type == FoodType.Normal));
        Assert.Single(game.Foods, f => f.Type == FoodType.Bullet);
    }

    [Fact]
    public void AnMoiDan_BanMotVienTheoHuongDangDiRoiTrungBossTruMau()
    {
        var (game, rule, snake) = Create(new Point(0, 4));
        BulletFood(game).Position = new Point(1, 4);
        var fired = new List<Bullet>();
        var damaged = new List<BossDamagedEventArgs>();
        rule.BulletFired += (_, e) => fired.Add(e.Bullet);
        rule.BossDamaged += (_, e) => damaged.Add(e);

        // Tick 1: ăn mồi ở (1, 4), đạn ra từ đầu rắn và bay 2 ô tới (3, 4). Rắn dài thêm 1 đốt, +1 điểm.
        game.Tick();

        var bullet = Assert.Single(rule.Bullets);
        Assert.Same(bullet, Assert.Single(fired));
        Assert.Equal(new Point(3, 4), bullet.Position);
        Assert.Equal(Direction.Right, bullet.Direction);
        Assert.Same(snake, bullet.Owner);
        Assert.Equal(2, snake.Length);
        Assert.Equal(1, snake.Score);

        // Đã có mồi đạn mới, không đè lên boss. Dời ra góc để rắn không ăn tiếp.
        var next = BulletFood(game);
        Assert.False(rule.Boss!.Contains(next.Position));
        next.Position = new Point(9, 0);

        // Tick 2: ô kế tiếp (4, 4) là boss: trừ 1 máu, đạn biến mất.
        game.Tick();

        Assert.Empty(rule.Bullets);
        Assert.Equal(rule.MaxHealth - 1, rule.Boss.Health);
        var hit = Assert.Single(damaged);
        Assert.Same(snake, hit.Attacker);
        Assert.Equal(GameState.Playing, game.State);
    }

    [Fact]
    public void Dan_RaKhoiBan_BienMatKhongTruMau()
    {
        var (game, rule, snake) = Create(new Point(0, 0));
        BulletFood(game).Position = new Point(1, 0);

        game.Tick();
        BulletFood(game).Position = new Point(9, 9);
        game.Tick(3);

        Assert.Equal(new Point(9, 0), Assert.Single(rule.Bullets).Position);

        game.Tick();

        Assert.Empty(rule.Bullets);
        Assert.Equal(rule.MaxHealth, rule.Boss!.Health);
        Assert.True(snake.IsAlive);
    }

    [Fact]
    public void Dan_TrungTuong_BienMat()
    {
        var (game, rule, _) = Create(new Point(0, 0), walls: new[] { new Point(6, 0) });
        BulletFood(game).Position = new Point(1, 0);

        game.Tick();
        BulletFood(game).Position = new Point(9, 9);
        game.Tick();
        Assert.Equal(new Point(5, 0), Assert.Single(rule.Bullets).Position);

        game.Tick();

        Assert.Empty(rule.Bullets);
        Assert.Contains(new Point(6, 0), game.Walls);
    }

    [Fact]
    public void Dan_BayTungO_KhongVotQuaBoss()
    {
        // Rắn ăn mồi đạn ở (2, 4): đạn bay 2 ô, ô (3, 4) trống rồi (4, 4) là boss, phải trúng ngay trong tick đó
        // chứ không nhảy qua.
        var (game, rule, _) = Create(new Point(0, 4));
        BulletFood(game).Position = new Point(9, 0);
        game.Tick();
        BulletFood(game).Position = new Point(2, 4);

        game.Tick();

        Assert.Equal(2, rule.BulletSpeed);
        Assert.Empty(rule.Bullets);
        Assert.Equal(rule.MaxHealth - 1, rule.Boss!.Health);
    }

    [Fact]
    public void VienCuoi_HaBoss_HetVanNguoiThangLaRanBan()
    {
        var (game, rule, snake) = Create(new Point(0, 4), maxHealth: 1);
        BulletFood(game).Position = new Point(1, 4);
        int defeated = 0;
        GameOverEventArgs? over = null;
        rule.BossDefeated += (_, _) => defeated++;
        game.GameOver += (_, e) => over = e;

        game.Tick();
        BulletFood(game).Position = new Point(9, 0);
        game.Tick();

        Assert.True(rule.Boss!.IsDefeated);
        Assert.Equal(1, defeated);
        Assert.Empty(rule.Bullets);
        Assert.Equal(GameState.GameOver, game.State);
        Assert.Same(snake, over!.Winner);
    }
}
