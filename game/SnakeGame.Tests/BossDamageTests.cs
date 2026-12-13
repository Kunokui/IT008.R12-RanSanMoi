using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class BossDamageTests
{
    // Interval 100 ms: 1 giây = 10 tick. Chờ 1 giây, báo trước 1 giây, đánh 0,5 giây, nghỉ 2 giây:
    // tick 10 bắt đầu báo trước, tick 20 bắt đầu đánh, tick 25 hết đòn, tick 55 đòn sau bắt đầu đánh.
    private const int AttackTick = 20;
    private const int EndAttackTick = 25;
    private const int NextAttackTick = 55;

    // Bàn width × 10 Không viền, rắn đi ngang hàng 0 (đầu ở x = length - 1) nên sống mãi nếu không trúng đòn.
    // Boss ở giữa bàn, không đụng hàng 0; mồi đạn dời ra góc dưới phải để rắn không ăn.
    private static (GameEngine Game, BossRule Rule, Snake Snake) Create(int length, Point[] attackCells, int width = 10)
    {
        var rule = new BossRule(new[] { new FixedAttack("Đòn thử", attackCells) })
        {
            StartDelaySeconds = 1,
            CooldownSeconds = 2,
            MoveSeconds = 0,
        };
        var settings = new GameSettings { Width = width, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(new BorderlessRule());
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var body = Enumerable.Range(0, length).Select(i => new Point(length - 1 - i, 0)).ToArray();
        var snake = game.AddSnake(0, Direction.Right, null, body);
        game.Start();
        Assert.Single(game.Foods, f => f.Type == FoodType.Bullet).Position = new Point(width - 1, 9);
        return (game, rule, snake);
    }

    private static Point[] Row(int y, int width = 10) => Enumerable.Range(0, width).Select(x => new Point(x, y)).ToArray();

    private static void TickUntil(GameEngine game, int tick)
    {
        while (game.TickCount < tick && game.State != GameState.GameOver)
        {
            game.Tick();
        }
    }

    [Fact]
    public void DungTrongODangBaoTruoc_ChuaChet_DenLucDanhThiChet()
    {
        var (game, rule, snake) = Create(1, Row(0));
        var hits = new List<SnakeHitEventArgs>();
        rule.SnakeHit += (_, e) => hits.Add(e);

        TickUntil(game, AttackTick - 1);
        Assert.Equal(BossPhase.Warning, rule.Phase);
        Assert.Contains(snake.Head, rule.WarningCells);
        Assert.True(snake.IsAlive);

        game.Tick();

        Assert.Equal(BossPhase.Attacking, rule.Phase);
        Assert.False(snake.IsAlive);
        var hit = Assert.Single(hits);
        Assert.Same(snake, hit.Snake);
        Assert.False(hit.Blocked);
        Assert.Equal("Đòn thử", hit.Attack.Ten);
        Assert.Equal(GameState.GameOver, game.State);
    }

    [Fact]
    public void ChiThanTrongVung_KhongChet()
    {
        // Lúc đòn đánh (tick 20 tới 24), đuôi rắn 3 đốt đi qua (0, 0), (1, 0) nhưng đầu thì không: chỉ đầu mới tính.
        var (game, rule, snake) = Create(3, new[] { new Point(0, 0), new Point(1, 0) });
        int hits = 0;
        rule.SnakeHit += (_, _) => hits++;

        TickUntil(game, AttackTick);
        Assert.Equal(new Point(2, 0), snake.Head);
        Assert.Contains(new Point(0, 0), snake.Body);

        TickUntil(game, EndAttackTick);

        Assert.True(snake.IsAlive);
        Assert.Equal(0, hits);
    }

    [Fact]
    public void NgoaiVung_KhongSaoSuotDon()
    {
        var (game, rule, snake) = Create(1, Row(9));
        int hits = 0;
        rule.SnakeHit += (_, _) => hits++;

        TickUntil(game, EndAttackTick);

        Assert.Equal(BossPhase.Cooldown, rule.Phase);
        Assert.True(snake.IsAlive);
        Assert.Equal(0, hits);
    }

    [Fact]
    public void DiVaoVungGiuaLucDanh_CungChet()
    {
        // Đòn đánh ô (3, 0) từ tick 20 tới hết tick 24. Đầu rắn ở x = tick % 10: lúc đòn bắt đầu rắn chưa tới,
        // tick 23 mới bước vào ô đang bị đánh thì chết ngay.
        var (game, _, snake) = Create(1, new[] { new Point(3, 0) });

        TickUntil(game, AttackTick);
        Assert.True(snake.IsAlive);

        TickUntil(game, 22);
        Assert.True(snake.IsAlive);

        game.Tick();

        Assert.Equal(new Point(3, 0), snake.Head);
        Assert.False(snake.IsAlive);
    }

    [Fact]
    public void TickDonVuaHet_KhongDanhNua()
    {
        // Đầu rắn tới (5, 0) đúng tick 25, lúc đòn vừa hết.
        var (game, rule, snake) = Create(1, new[] { new Point(5, 0) });

        TickUntil(game, EndAttackTick);

        Assert.Equal(new Point(5, 0), snake.Head);
        Assert.Empty(rule.DangerCells);
        Assert.True(snake.IsAlive);
    }

    [Fact]
    public void Khien_DoThayMotDon_DungYenTrongVungSuotDonVanSong_DonSauThiChet()
    {
        // Bàn rộng 100 ô để rắn không qua mép trước tick 55 (qua mép ở chế độ Không viền không làm vỡ khiên nữa,
        // nhưng giữ bàn rộng cho đòn boss dễ đoán).
        var (game, rule, snake) = Create(1, Row(0, 100), width: 100);
        game.AddEffect(snake, new ShieldEffect());
        var hits = new List<SnakeHitEventArgs>();
        rule.SnakeHit += (_, e) => hits.Add(e);

        TickUntil(game, AttackTick);

        Assert.True(snake.IsAlive);
        Assert.False(snake.HasEffect<ShieldEffect>());
        Assert.True(Assert.Single(hits).Blocked);

        TickUntil(game, EndAttackTick);
        Assert.True(snake.IsAlive);
        Assert.Single(hits);

        TickUntil(game, NextAttackTick - 1);
        Assert.True(snake.IsAlive);

        game.Tick();

        Assert.False(snake.IsAlive);
        Assert.False(hits[^1].Blocked);
    }

    [Fact]
    public void BongMa_KhongCheDuoc()
    {
        var (game, _, snake) = Create(1, Row(0));
        game.AddEffect(snake, new GhostEffect(1000));

        TickUntil(game, AttackTick);

        Assert.False(snake.IsAlive);
    }

    [Fact]
    public void HaiRan_ChiRanTrongVungChet_RanKiaChoiTiep()
    {
        var rule = new BossRule(new[] { new FixedAttack("Đòn thử", Row(0)) }) { StartDelaySeconds = 1, CooldownSeconds = 2, MoveSeconds = 0 };
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(new BorderlessRule());
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var inside = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        var outside = game.AddSnake(1, Direction.Right, null, new Point(0, 9));
        GameOverEventArgs? over = null;
        game.GameOver += (_, e) => over = e;
        game.Start();
        Assert.Single(game.Foods, f => f.Type == FoodType.Bullet).Position = new Point(9, 5);

        TickUntil(game, AttackTick);

        Assert.False(inside.IsAlive);
        Assert.True(outside.IsAlive);
        // Ván boss là ván chơi chung: còn đồng đội sống thì chơi tiếp, không ai "thắng" vì sống sót (xem BossCoopTests).
        Assert.Equal(GameState.Playing, game.State);
        Assert.Null(over);
    }

    [Fact]
    public void Khien_VoViDonBoss_ThiDuocBatTu()
    {
        var (game, _, snake) = Create(1, Row(0, 100), width: 100);
        game.AddEffect(snake, new ShieldEffect());

        TickUntil(game, AttackTick);

        Assert.True(snake.HasEffect<InvincibleEffect>());
    }

    [Fact]
    public void BatTu_DauTrongODo_KhongChet_KhongBaoTrungDon()
    {
        var (game, rule, snake) = Create(1, Row(0, 100), width: 100);
        game.AddEffect(snake, new InvincibleEffect(1000));
        int hits = 0;
        rule.SnakeHit += (_, _) => hits++;

        TickUntil(game, EndAttackTick);

        Assert.True(snake.IsAlive);
        Assert.Equal(0, hits);
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(3, 1)]
    [InlineData(5, 1)]
    [InlineData(6, 2)]
    [InlineData(8, 2)]
    [InlineData(9, 3)]
    [InlineData(15, 5)]
    public void SatThuongDan_MoiBaDotThemMot(int length, int damage)
    {
        var rule = new BossRule();
        var body = Enumerable.Range(0, length).Select(i => new Point(length - i, 0)).ToArray();

        Assert.Equal(damage, rule.DamageFor(new Snake(0, body, Direction.Right)));
        Assert.Equal(1, new BossRule { LengthPerDamage = 0 }.DamageFor(new Snake(0, body, Direction.Right)));
    }

    [Fact]
    public void AnMoiDan_RanDai6_DanTru2Mau()
    {
        var (game, rule, snake) = Create(6, Row(9));
        var bullet = Assert.Single(game.Foods, f => f.Type == FoodType.Bullet);
        bullet.Position = snake.Head.Move(Direction.Right);
        int before = rule.Boss!.Health;

        game.Tick(10); // đạn tự bay tới boss

        Assert.Equal(before - 2, rule.Boss.Health);
    }
}
