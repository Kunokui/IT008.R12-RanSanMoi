using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

/// <summary>Đòn giả cho test: luôn đánh đúng các ô cho sẵn.</summary>
internal sealed class FixedAttack : IBossAttack
{
    private readonly Point[] _cells;

    public FixedAttack(string ten, params Point[] cells)
    {
        Ten = ten;
        _cells = cells;
    }

    public string Ten { get; }

    public double WarningSeconds { get; init; } = 1;

    public double ActiveSeconds { get; init; } = 0.5;

    public int Calls { get; private set; }

    public IReadOnlyCollection<Point> ChooseCells(GameEngine game, Boss boss)
    {
        Calls++;
        return _cells;
    }
}

public class BossRuleTests
{
    // Interval 100 ms: 1 giây = 10 tick. Rắn đi ngang hàng 0 trên bàn Không viền nên sống mãi.
    private static (GameEngine Game, BossRule Rule, Snake Snake) Create(BossRule rule, int width = 10, int height = 10)
    {
        var settings = new GameSettings { Width = width, Height = height, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(new BorderlessRule());
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        return (game, rule, snake);
    }

    private static BossRule Rule(params IBossAttack[] attacks) =>
        // MinWarningTicks = 1: test đòn báo trước rất ngắn để kiểm tra cách đổi giây ra tick, không bị sàn 6 tick che mất.
        new(attacks) { StartDelaySeconds = 1, CooldownSeconds = 2, MoveSeconds = 0, MaxHealth = 10, MinWarningTicks = 1 };

    [Fact]
    public void OnStart_DatBossGiuaBanVaDayMau()
    {
        var (game, rule, _) = Create(Rule());

        Assert.Null(rule.Boss);
        game.Start();

        Assert.NotNull(rule.Boss);
        Assert.Equal(new Point(4, 4), rule.Boss.Position);
        Assert.Equal(rule.MaxHealth, rule.Boss.Health);
        Assert.Equal(
            new[] { new Point(4, 4), new Point(5, 4), new Point(4, 5), new Point(5, 5) },
            rule.Boss.Cells);
    }

    [Fact]
    public void OnStart_KhongDeTuongThanRanVaCachXaDauRan()
    {
        var rule = Rule();
        var settings = new GameSettings { Width = 15, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(0, Direction.Right, null, new(7, 5), new(6, 5), new(5, 5), new(4, 5));
        game.Walls.Add(new Point(7, 3));

        game.Start();

        foreach (var cell in rule.Boss!.Cells)
        {
            Assert.True(game.Grid.Contains(cell));
            Assert.False(snake.Contains(cell));
            Assert.DoesNotContain(cell, game.Walls);
            Assert.True(Math.Max(Math.Abs(cell.X - snake.Head.X), Math.Abs(cell.Y - snake.Head.Y)) > rule.SafeRadius);
        }
    }

    [Fact]
    public void OnStart_BanQuaChat_VanDatDuocBoss()
    {
        var rule = Rule();
        var settings = new GameSettings { Width = 4, Height = 4, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 0));

        game.Start();

        Assert.All(rule.Boss!.Cells, c => Assert.True(game.Grid.Contains(c)));
        Assert.DoesNotContain(snake.Head, rule.Boss.Cells);
    }

    [Fact]
    public void MayTrangThai_ChoRoiBaoTruocRoiTanCongRoiHoiChieu()
    {
        var target = new Point(0, 9);
        var (game, rule, _) = Create(Rule(new FixedAttack("Đòn", target)));

        game.Tick(9);
        Assert.Equal(BossPhase.Idle, rule.Phase);
        Assert.Empty(rule.WarningCells);

        // Chờ 1 giây = 10 tick rồi báo trước.
        game.Tick();
        Assert.Equal(BossPhase.Warning, rule.Phase);
        Assert.Equal(new[] { target }, rule.WarningCells);
        Assert.Empty(rule.DangerCells);

        // Báo trước 1 giây rồi mới gây sát thương.
        game.Tick(9);
        Assert.Equal(BossPhase.Warning, rule.Phase);
        game.Tick();
        Assert.Equal(BossPhase.Attacking, rule.Phase);
        Assert.Empty(rule.WarningCells);
        Assert.Equal(new[] { target }, rule.DangerCells);

        // Gây sát thương 0,5 giây rồi hồi chiêu 2 giây.
        game.Tick(5);
        Assert.Equal(BossPhase.Cooldown, rule.Phase);
        Assert.Null(rule.CurrentAttack);
        Assert.Empty(rule.WarningCells);
        Assert.Empty(rule.DangerCells);

        game.Tick(19);
        Assert.Equal(BossPhase.Cooldown, rule.Phase);
        game.Tick();
        Assert.Equal(BossPhase.Warning, rule.Phase);
    }

    [Fact]
    public void CacDon_DungLanLuotRoiQuayLaiDonDau()
    {
        var a = new FixedAttack("A", new Point(0, 9));
        var b = new FixedAttack("B", new Point(1, 9));
        var (game, rule, _) = Create(Rule(a, b));
        var seen = new List<string>();
        rule.AttackWarning += (_, e) => seen.Add(e.Attack.Ten);

        // Mỗi vòng: báo trước 10 + đánh 5 + hồi chiêu 20 = 35 tick.
        game.Tick(10 + 35 * 2);

        Assert.Equal(new[] { "A", "B", "A" }, seen);
    }

    [Fact]
    public void ChooseCells_BoONgoaiBanVaOCuaBoss()
    {
        var keep = new Point(0, 9);
        var (game, rule, _) = Create(Rule(new FixedAttack("Đòn", new(-1, 0), new(10, 3), new(4, 4), new(5, 5), keep)));

        game.Tick(10);

        Assert.Equal(new[] { keep }, rule.WarningCells);
    }

    [Fact]
    public void ChooseCells_Rong_BoLuotKhongBaoSuKien()
    {
        var empty = new FixedAttack("Rỗng");
        var (game, rule, _) = Create(Rule(empty));
        int warnings = 0;
        rule.AttackWarning += (_, _) => warnings++;

        game.Tick(10);

        Assert.Equal(1, empty.Calls);
        Assert.Equal(BossPhase.Cooldown, rule.Phase);
        Assert.Null(rule.CurrentAttack);
        Assert.Equal(0, warnings);
    }

    [Fact]
    public void KhongCoDon_BossChiDungCho()
    {
        var (game, rule, _) = Create(Rule());

        game.Tick(100);

        Assert.Equal(BossPhase.Idle, rule.Phase);
        Assert.Empty(rule.WarningCells);
        Assert.Empty(rule.DangerCells);
        Assert.Equal(GameState.Playing, game.State);
    }

    [Fact]
    public void SuKien_BaoTruocVaTanCong_MoiLoaiMotLanDungO()
    {
        var target = new Point(2, 8);
        var (game, rule, _) = Create(Rule(new FixedAttack("Đòn", target)));
        var events = new List<(string Name, Point[] Cells)>();
        rule.AttackWarning += (_, e) => events.Add(("warning", e.Cells.ToArray()));
        rule.AttackStarted += (_, e) => events.Add(("started", e.Cells.ToArray()));

        game.Tick(25);

        Assert.Equal(2, events.Count);
        Assert.Equal("warning", events[0].Name);
        Assert.Equal("started", events[1].Name);
        Assert.All(events, e => Assert.Equal(new[] { target }, e.Cells));
    }

    [Fact]
    public void ThoiGian_TinhTheoGiayTheoTocDoVan()
    {
        var attack = new FixedAttack("Chậm", new Point(0, 9)) { WarningSeconds = 0.25, ActiveSeconds = 0.01 };
        var (game, rule, _) = Create(Rule(attack));

        game.Tick(10);

        Assert.Equal(BossPhase.Warning, rule.Phase);
        Assert.Equal(3, rule.PhaseTicksLeft);
        game.Tick(3);
        Assert.Equal(BossPhase.Attacking, rule.Phase);
        Assert.Equal(1, rule.PhaseTicksLeft);
        Assert.Equal(15, BossRule.TicksFor(game, 1.5));
    }

    [Fact]
    public void DamageBoss_TruMauVaBaoSuKien()
    {
        var (game, rule, snake) = Create(Rule());
        game.Start();
        BossDamagedEventArgs? damaged = null;
        rule.BossDamaged += (_, e) => damaged = e;

        rule.DamageBoss(game, 3, snake);

        Assert.Equal(rule.MaxHealth - 3, rule.Boss!.Health);
        Assert.NotNull(damaged);
        Assert.Equal(3, damaged.Damage);
        Assert.Equal(rule.MaxHealth - 3, damaged.Health);
        Assert.Same(snake, damaged.Attacker);
        Assert.Equal(GameState.Playing, game.State);
    }

    [Fact]
    public void DamageBoss_HetMau_HetVanNguoiThangLaRanRaDonCuoi()
    {
        var (game, rule, snake) = Create(Rule(new FixedAttack("Đòn", new Point(0, 9))));
        game.Tick(10);
        Assert.NotEmpty(rule.WarningCells);
        int defeated = 0;
        GameOverEventArgs? over = null;
        rule.BossDefeated += (_, _) => defeated++;
        game.GameOver += (_, e) => over = e;

        rule.DamageBoss(game, rule.MaxHealth + 5, snake);
        rule.DamageBoss(game, 1, snake);

        Assert.Equal(0, rule.Boss!.Health);
        Assert.True(rule.Boss.IsDefeated);
        Assert.Equal(1, defeated);
        Assert.Empty(rule.WarningCells);
        Assert.Empty(rule.DangerCells);
        Assert.Equal(GameState.GameOver, game.State);
        Assert.Same(snake, over!.Winner);
    }

    [Fact]
    public void ModeCatalog_DanhBoss_TaoBossRuleVaXungDotVoiThuGian()
    {
        var info = ModeCatalog.Get(GameMode.Boss);

        Assert.IsType<BossRule>(info.CreateRule());
        Assert.True(ModeCatalog.Conflicts(GameMode.Boss, GameMode.Relax));
        Assert.False(ModeCatalog.Conflicts(GameMode.Boss, GameMode.WallGrow));
        Assert.Same(info, ModeCatalog.All[^1]);
    }
}
