using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class BossEnrageTests
{
    // Interval 100 ms: 1 giây = 10 tick. Báo trước 1 giây, đánh 0,5 giây, nghỉ 2 giây, boss máu 10.
    // Nổi giận: báo trước chia 1,875 = ceil(5,33) = 6 tick (cũng là sàn MinWarningTicks), nghỉ chia 2,5 = 8 tick,
    // đánh vẫn 5 tick, đi nhanh gấp 1,7.
    // Bàn 30 × 30 Không viền, rắn đi ngang hàng 0, boss ở giữa: trong vài chục tick boss không tới gần rắn.
    private static (GameEngine Game, BossRule Rule) Create(double moveSeconds = 0)
    {
        var attack = new FixedAttack("Đòn thử", new Point(29, 29));
        var rule = new BossRule(new[] { attack }) { StartDelaySeconds = 1, CooldownSeconds = 2, MoveSeconds = moveSeconds, MaxHealth = 10 };
        var settings = new GameSettings { Width = 30, Height = 30, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(new BorderlessRule());
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.Start();
        Assert.Single(game.Foods, f => f.Type == FoodType.Bullet).Position = new Point(29, 28);
        return (game, rule);
    }

    private static void TickUntil(GameEngine game, BossRule rule, BossPhase phase)
    {
        for (int i = 0; i < 200 && rule.Phase != phase; i++)
        {
            game.Tick();
        }

        Assert.Equal(phase, rule.Phase);
    }

    [Theory]
    [InlineData(10, false)]
    [InlineData(6, false)]
    [InlineData(5, false)] // đúng một nửa: chưa nổi giận
    [InlineData(4, true)]
    [InlineData(1, true)]
    public void NoiGian_KhiDuoiMotNuaMau(int health, bool enraged)
    {
        var boss = new Boss(new Point(0, 0), 10) { Health = health };

        Assert.Equal(enraged, boss.IsEnraged);
    }

    [Fact]
    public void BossHetMau_KhongTinhLaNoiGian()
    {
        Assert.False(new Boss(new Point(0, 0), 10) { Health = 0 }.IsEnraged);
    }

    [Fact]
    public void ChuaNoiGian_ThoiGianBinhThuong()
    {
        var (game, rule) = Create();
        rule.DamageBoss(game, 5);

        TickUntil(game, rule, BossPhase.Warning);
        Assert.Equal(10, rule.PhaseTicksLeft);
        TickUntil(game, rule, BossPhase.Attacking);
        Assert.Equal(5, rule.PhaseTicksLeft);
        TickUntil(game, rule, BossPhase.Cooldown);
        Assert.Equal(20, rule.PhaseTicksLeft);
    }

    [Fact]
    public void NoiGian_BaoTruocVaNghiNganHon_ThoiGianDanhGiuNguyen()
    {
        var (game, rule) = Create();
        rule.DamageBoss(game, 6);

        TickUntil(game, rule, BossPhase.Warning);
        Assert.Equal(6, rule.PhaseTicksLeft);
        TickUntil(game, rule, BossPhase.Attacking);
        Assert.Equal(5, rule.PhaseTicksLeft);
        TickUntil(game, rule, BossPhase.Cooldown);
        Assert.Equal(8, rule.PhaseTicksLeft);
    }

    [Fact]
    public void BossEnraged_PhatMotLan_SauBossDamaged()
    {
        var (game, rule) = Create();
        var events = new List<string>();
        rule.BossDamaged += (_, e) => events.Add($"trúng {e.Health}");
        rule.BossEnraged += (_, e) => events.Add($"nổi giận {e.Health}");

        rule.DamageBoss(game, 3);
        rule.DamageBoss(game, 3);
        rule.DamageBoss(game, 1);

        Assert.Equal(new[] { "trúng 7", "trúng 4", "nổi giận 4", "trúng 3" }, events);
    }

    [Fact]
    public void HaGucMotLan_KhongBaoNoiGian()
    {
        var (game, rule) = Create();
        int enraged = 0;
        rule.BossEnraged += (_, _) => enraged++;

        rule.DamageBoss(game, 10);

        Assert.Equal(0, enraged);
    }

    [Theory]
    [InlineData(false, 6)] // 0,4 giây = 4 tick một ô: tick 4, 8, …, 24
    [InlineData(true, 10)] // nổi giận: mỗi tick tính 170 ms, đủ 400 ms thì đi: 24 × 170 / 400 = 10,2 → 10 ô
    public void NoiGian_BossDiNhanhHon(bool enraged, int expectedMoves)
    {
        var (game, rule) = Create(moveSeconds: 0.4);
        if (enraged)
        {
            rule.DamageBoss(game, 6);
        }

        int moves = 0;
        for (int i = 0; i < 24; i++)
        {
            var before = rule.Boss!.Position;
            game.Tick();
            if (rule.Boss.Position != before)
            {
                moves++;
            }
        }

        Assert.Equal(expectedMoves, moves);
    }

    [Fact]
    public void NoiGian_VanCham_BaoTruocKhongDuoi6Tick()
    {
        // Ván Chậm 200 ms: 1,5 / 1,875 = 0,8 giây chỉ có 4 tick, rắn đi 4 ô chưa kịp thoát; sàn MinWarningTicks giữ 6 tick.
        var rule = new BossRule(new[] { new FixedAttack("Đòn thử", new Point(29, 29)) { WarningSeconds = 1.5 } }) { MaxHealth = 10 };
        var settings = new GameSettings { Width = 30, Height = 30, FoodCount = 0, Interval = 200 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.Start();

        Assert.Equal(8, rule.WarningTicksFor(game, rule.Attacks[0])); // chưa giận: 1,5 giây = 7,5 → 8 tick
        rule.DamageBoss(game, 6);
        Assert.Equal(6, rule.WarningTicksFor(game, rule.Attacks[0]));
    }

    [Fact]
    public void NoiGian_DiNhanhDung17Lan_KeCaKhiVan150ms()
    {
        // Ván 150 ms: đếm tick làm tròn lên thì 0,4 giây là 3 tick, chia 1,5 hay 1,7 đều ra 2 tick (chỉ nhanh 1,5 lần).
        // Tính bằng thời gian thì 60 tick = 9 giây: thường đi 9 / 0,4 = 22 ô, nổi giận 9 × 1,7 / 0,4 = 38 ô.
        int Moves(bool enraged)
        {
            var rule = new BossRule(Array.Empty<IBossAttack>()) { MoveSeconds = 0.4, MaxHealth = 10 };
            var settings = new GameSettings { Width = 60, Height = 60, FoodCount = 0, Interval = 150 };
            settings.Rules.Add(new BorderlessRule());
            settings.Rules.Add(rule);
            var game = new GameEngine(settings, new Random(1));
            game.AddSnake(0, Direction.Right, null, new Point(0, 0));
            game.Start();
            Assert.Single(game.Foods, f => f.Type == FoodType.Bullet).Position = new Point(59, 0);
            if (enraged)
            {
                rule.DamageBoss(game, 6);
            }

            int moves = 0;
            for (int i = 0; i < 60; i++)
            {
                var before = rule.Boss!.Position;
                game.Tick();
                moves += rule.Boss.Position != before ? 1 : 0;
            }

            return moves;
        }

        Assert.Equal(22, Moves(false));
        Assert.Equal(38, Moves(true));
    }
}
