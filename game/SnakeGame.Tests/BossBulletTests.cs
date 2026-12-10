using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class BossBulletTests
{
    // Bàn 10 × 10, rắn dài 1 đốt đi thẳng, boss đứng yên ở (4, 4) – (5, 5). Không có đòn, không có mồi thường.
    private static (GameEngine Game, BossRule Rule, Snake Snake) Create(
        Point head, int maxHealth = 10, Point[]? walls = null, Direction direction = Direction.Right)
    {
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MaxHealth = maxHealth, MoveSeconds = 0 };
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(0, direction, null, head);
        game.Walls.UnionWith(walls ?? Array.Empty<Point>());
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
    public void MoiDan_KhongTinhVaoSoMoiThuong_SoMoiDanTheoSoMoiDaChon()
    {
        var settings = GameSettings.Create(MapSize.Small, GameSpeed.Normal, foodCount: 3);
        ModeCatalog.Apply(settings, new[] { GameMode.Boss });
        var game = new GameEngine(settings, new Random(1));
        game.AddSnake((IController?)null);

        game.Start();

        Assert.Equal(3, game.Foods.Count(f => !FoodSpawner.IsRuleManaged(f.Type)));
        Assert.Equal(2, game.Foods.Count(f => f.Type == FoodType.Bullet)); // chọn 3 mồi thì 2 mồi đạn (nửa, làm tròn lên)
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
    public void Dan_BanNguocHuong_TuQuayVeTrungBoss()
    {
        // Rắn ở cột 9 đi lên, không hướng về boss: đạn ra ở (9, 5) rồi tự quay sang trái.
        var (game, rule, _) = Create(new Point(9, 6), direction: Direction.Up);
        BulletFood(game).Position = new Point(9, 5);

        game.Tick();
        BulletFood(game).Position = new Point(0, 9);

        var bullet = Assert.Single(rule.Bullets);
        Assert.Equal(new Point(7, 5), bullet.Position);
        Assert.Equal(Direction.Left, bullet.Direction);

        game.Tick();

        Assert.Empty(rule.Bullets);
        Assert.Equal(rule.MaxHealth - 1, rule.Boss!.Health);
    }

    [Fact]
    public void Dan_BayQuaTuong_VanTrungBoss()
    {
        var (game, rule, _) = Create(new Point(0, 4), walls: new[] { new Point(3, 4) });
        BulletFood(game).Position = new Point(1, 4);

        game.Tick();
        BulletFood(game).Position = new Point(9, 0);
        Assert.Equal(new Point(3, 4), Assert.Single(rule.Bullets).Position);

        game.Tick();

        Assert.Empty(rule.Bullets);
        Assert.Equal(rule.MaxHealth - 1, rule.Boss!.Health);
        Assert.Contains(new Point(3, 4), game.Walls);
    }

    [Fact]
    public void Dan_ChayTheoBossDangDiChuyen_LuonTrung()
    {
        // Boss đi mỗi tick (nhanh nhất có thể), đạn 2 ô mỗi tick vẫn đuổi kịp.
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MoveSeconds = 0.1 };
        var settings = new GameSettings { Width = 20, Height = 12, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(3));
        var snake = game.AddSnake(0, Direction.Down, null, new Point(0, 0));
        game.Start();
        BulletFood(game).Position = new Point(0, 1);

        game.Tick();
        BulletFood(game).Position = new Point(19, 11);
        for (int i = 0; i < 30 && rule.Bullets.Count > 0; i++)
        {
            game.Tick();
        }

        Assert.Empty(rule.Bullets);
        Assert.Equal(rule.MaxHealth - 1, rule.Boss!.Health);
        Assert.True(snake.IsAlive);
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
