using SnakeGame.Core;
using SnakeGame.Core.Bosses;

namespace SnakeGame.Tests;

/// <summary>Test các đòn tấn công của boss (#38 phần 2): chỉ kiểm tra ô được chọn, không cần chạy cả ván.</summary>
public class BossAttackTests
{
    // Ba cỡ bàn như menu: nhỏ, vừa, lớn.
    public static TheoryData<int, int> Boards => new() { { 15, 10 }, { 26, 17 }, { 35, 24 } };

    // Ván có boss đứng yên, không đòn nào, hai rắn ở hai góc. Seed khác nhau thì đòn chọn ô khác nhau.
    private static (GameEngine Game, Boss Boss) Create(int width, int height, int seed)
    {
        var settings = new GameSettings { Width = width, Height = height, FoodCount = 0, Interval = 100 };
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MoveSeconds = 0 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(seed));
        game.AddSnake(0, Direction.Right, null, new Point(2, 1), new Point(1, 1), new Point(0, 1));
        game.AddSnake(1, Direction.Left, null,
            new Point(width - 3, height - 2), new Point(width - 2, height - 2), new Point(width - 1, height - 2));
        game.Start();
        return (game, rule.Boss!);
    }

    // Các điều mọi đòn phải giữ, theo yêu cầu trong #38.
    private static void AssertFair(GameEngine game, Boss boss, IReadOnlyCollection<Point> cells)
    {
        int share = boss.IsEnraged ? BossAttackSafety.EnragedMaxShare : BossAttackSafety.MaxShare;
        Assert.NotEmpty(cells);
        var attacked = cells.ToHashSet();
        foreach (var cell in cells)
        {
            Assert.True(game.Grid.Contains(cell), $"Ô {cell} nằm ngoài bàn.");
            Assert.False(boss.Contains(cell), $"Ô {cell} trùng boss.");
            Assert.DoesNotContain(cell, game.Walls);
        }

        Assert.True(cells.Count <= game.Grid.Width * game.Grid.Height / share, $"Đánh {cells.Count} ô, quá 1/{share} bàn.");
        foreach (var snake in game.Snakes.Where(s => s.IsAlive))
        {
            Assert.Contains(BossAttackSafety.Neighbors(snake.Head), c => BossAttackSafety.IsSafe(game, boss, attacked, c));
        }
    }

    // ---------------- Quét hàng/cột ----------------

    [Theory]
    [MemberData(nameof(Boards))]
    public void QuetHangCot_OHopLe_LuonConLoiNe(int width, int height)
    {
        for (int seed = 0; seed < 50; seed++)
        {
            var (game, boss) = Create(width, height, seed);
            AssertFair(game, boss, new LineSweepAttack().ChooseCells(game, boss));
        }
    }

    [Fact]
    public void QuetHangCot_DanhTronMotHangHoacMotCotDiQuaBoss()
    {
        bool sawRow = false, sawColumn = false;
        for (int seed = 0; seed < 50; seed++)
        {
            var (game, boss) = Create(26, 17, seed);
            var cells = new LineSweepAttack().ChooseCells(game, boss);

            var rows = cells.Select(c => c.Y).Distinct().ToList();
            var columns = cells.Select(c => c.X).Distinct().ToList();
            if (rows.Count == 1)
            {
                sawRow = true;
                Assert.InRange(rows[0], boss.Position.Y, boss.Position.Y + Boss.Size - 1);
                Assert.Equal(game.Grid.Width - Boss.Size, cells.Count); // Cả hàng trừ 2 ô của boss.
            }
            else
            {
                sawColumn = true;
                Assert.Single(columns);
                Assert.InRange(columns[0], boss.Position.X, boss.Position.X + Boss.Size - 1);
                Assert.Equal(game.Grid.Height - Boss.Size, cells.Count);
            }
        }

        Assert.True(sawRow && sawColumn, "50 seed mà chỉ thấy một kiểu quét.");
    }

    [Fact]
    public void QuetHangCot_KhongDanhOTuong()
    {
        var (game, boss) = Create(26, 17, 1);
        for (int x = 0; x < game.Grid.Width; x++)
        {
            game.Walls.Add(new Point(x, boss.Position.Y));
            game.Walls.Add(new Point(x, boss.Position.Y + 1));
        }

        var cells = new LineSweepAttack().ChooseCells(game, boss);

        Assert.DoesNotContain(cells, game.Walls.Contains);
    }

    // ---------------- Rơi đá ----------------

    [Theory]
    [MemberData(nameof(Boards))]
    public void RoiDa_OHopLe_LuonConLoiNe(int width, int height)
    {
        for (int seed = 0; seed < 50; seed++)
        {
            var (game, boss) = Create(width, height, seed);
            AssertFair(game, boss, new RockFallAttack().ChooseCells(game, boss));
        }
    }

    [Fact]
    public void RoiDa_KhongNhamTruoc_KhoiDaNamGanDauRan()
    {
        var attack = new RockFallAttack { Lead = 0 };
        for (int seed = 0; seed < 50; seed++)
        {
            var (game, boss) = Create(26, 17, seed);
            var cells = attack.ChooseCells(game, boss);

            // Mỗi ô đá cách đầu một rắn nào đó không quá Spread + cạnh khối đá.
            foreach (var cell in cells)
            {
                Assert.Contains(game.Snakes, s =>
                    Math.Abs(cell.X - s.Head.X) <= attack.Spread + RockFallAttack.RockSize
                    && Math.Abs(cell.Y - s.Head.Y) <= attack.Spread + RockFallAttack.RockSize);
            }

            Assert.True(cells.Count <= attack.Rocks * RockFallAttack.RockSize * RockFallAttack.RockSize);
        }
    }

    [Fact]
    public void RoiDa_NhamTruoc_KhoiDaNamGanChoRanSapToi()
    {
        // Interval 100 ms, báo trước 1,5 giây, Lead 0,7: nhắm trước 10,5 ≈ 10 ô (làm tròn số chẵn gần nhất).
        var attack = new RockFallAttack();
        for (int seed = 0; seed < 50; seed++)
        {
            var (game, boss) = Create(26, 17, seed);
            var right = game.Snakes[0]; // Đầu (2, 1), đi sang phải: nhắm (12, 1).
            Assert.Equal(new Point(12, 1), attack.AimPoint(game, right));
            var cells = attack.ChooseCells(game, boss);

            foreach (var cell in cells)
            {
                Assert.Contains(game.Snakes, s =>
                    Math.Abs(cell.X - attack.AimPoint(game, s).X) <= attack.Spread + RockFallAttack.RockSize
                    && Math.Abs(cell.Y - attack.AimPoint(game, s).Y) <= attack.Spread + RockFallAttack.RockSize);
            }
        }
    }

    [Fact]
    public void RoiDa_NhamTruoc_DungOMepBan()
    {
        var (game, _) = Create(15, 10, 1);
        var left = game.Snakes[1]; // Đầu (12, 8), đi sang trái. Lead 2: nhắm trước 30 ô, quá mép nên dừng ở (0, 8).

        Assert.Equal(new Point(2, 8), new RockFallAttack().AimPoint(game, left));
        Assert.Equal(new Point(0, 8), new RockFallAttack { Lead = 2 }.AimPoint(game, left));
        Assert.Equal(left.Head, new RockFallAttack { Lead = 0 }.AimPoint(game, left));
    }

    [Fact]
    public void RoiDa_KhongConRan_VanRoiTrongBan()
    {
        var (game, boss) = Create(15, 10, 3);
        foreach (var snake in game.Snakes.ToList())
        {
            game.KillSnake(snake);
        }

        var cells = new RockFallAttack().ChooseCells(game, boss);

        Assert.NotEmpty(cells);
        Assert.All(cells, c => Assert.True(game.Grid.Contains(c)));
    }

    // ---------------- Boss nổi giận: đòn to hơn, chặn trước mặt ----------------

    // Interval 100 ms, nổi giận: báo trước 1,5 / 1,875 = 0,8 giây = 8 tick, nên "trước mặt" là 8 ô phía trước đầu rắn.
    private static (GameEngine Game, Boss Boss) CreateEnraged(int width, int height, int seed)
    {
        var (game, boss) = Create(width, height, seed);
        game.Rules.OfType<BossRule>().Single().DamageBoss(game, boss.MaxHealth / 2 + 1);
        Assert.True(boss.IsEnraged);
        return (game, boss);
    }

    [Theory]
    [MemberData(nameof(Boards))]
    public void NoiGian_HaiDon_VanOHopLe_LuonConLoiNe(int width, int height)
    {
        for (int seed = 0; seed < 50; seed++)
        {
            var (game, boss) = CreateEnraged(width, height, seed);
            AssertFair(game, boss, new LineSweepAttack().ChooseCells(game, boss));
            AssertFair(game, boss, new RockFallAttack().ChooseCells(game, boss));
        }
    }

    [Fact]
    public void NoiGian_TruocMat_LaChoDauRanSeToiLucDonDanh()
    {
        var (game, _) = CreateEnraged(26, 17, 1);
        var right = game.Snakes[0]; // Đầu (2, 1) đi phải.
        var left = game.Snakes[1]; // Đầu (23, 15) đi trái.

        Assert.Equal(new Point(10, 1), BossAttackSafety.InFront(game, right, new RockFallAttack()));
        Assert.Equal(new Point(15, 15), BossAttackSafety.InFront(game, left, new RockFallAttack()));
    }

    [Fact]
    public void NoiGian_SapDungMepBan_KhongChanTruocMat()
    {
        // Bàn 10 ô: rắn đi phải từ x = 2 chỉ đi được 7 ô là tới mép, chưa tới lúc đòn đánh: không chặn ở chân tường.
        var (game, _) = CreateEnraged(10, 10, 1);

        Assert.Null(BossAttackSafety.InFront(game, game.Snakes[0], new RockFallAttack()));
    }

    [Fact]
    public void NoiGian_RoiDa_NamKhoi3x3_CoKhoiNgayTruocMat()
    {
        var attack = new RockFallAttack();
        for (int seed = 0; seed < 50; seed++)
        {
            var (game, boss) = CreateEnraged(26, 17, seed);
            var cells = attack.ChooseCells(game, boss);

            Assert.True(cells.Count <= attack.EnragedRocks * attack.EnragedRockSize * attack.EnragedRockSize);
            Assert.True(cells.Count > attack.Rocks * RockFallAttack.RockSize * RockFallAttack.RockSize);
            foreach (var snake in game.Snakes)
            {
                var front = BossAttackSafety.InFront(game, snake, attack)!.Value;
                if (!boss.Contains(front))
                {
                    Assert.Contains(front, cells);
                }
            }
        }
    }

    [Fact]
    public void NoiGian_QuetHangCot_HaiDuongQuaBoss_VaDuongCatTruocMat()
    {
        var attack = new LineSweepAttack();
        for (int seed = 0; seed < 50; seed++)
        {
            var (game, boss) = CreateEnraged(26, 17, seed);
            var cells = attack.ChooseCells(game, boss).ToHashSet();

            // Hai rắn đều đi ngang, nên đường cắt trước mặt là trọn cột qua ô trước mặt (trừ ô boss).
            foreach (var snake in game.Snakes)
            {
                var front = BossAttackSafety.InFront(game, snake, attack)!.Value;
                for (int y = 0; y < game.Grid.Height; y++)
                {
                    var cell = new Point(front.X, y);
                    if (!boss.Contains(cell) && !BossAttackSafety.Neighbors(snake.Head).Contains(cell))
                    {
                        Assert.Contains(cell, cells);
                    }
                }
            }

            // Cả hai hàng hoặc cả hai cột của boss: ô ngay cạnh boss trên đường đó đều bị đánh.
            bool bothRows = Enumerable.Range(0, Boss.Size).All(k =>
                Enumerable.Range(0, game.Grid.Width).Count(x => cells.Contains(new Point(x, boss.Position.Y + k))) >= game.Grid.Width - Boss.Size - 3);
            bool bothCols = Enumerable.Range(0, Boss.Size).All(k =>
                Enumerable.Range(0, game.Grid.Height).Count(y => cells.Contains(new Point(boss.Position.X + k, y))) >= game.Grid.Height - Boss.Size - 3);
            Assert.True(bothRows || bothCols, $"seed {seed}: không thấy hai hàng/cột qua boss.");
        }
    }

    // ---------------- Trong chế độ Đánh boss ----------------

    [Fact]
    public void CheDoDanhBoss_CoItNhatHaiDonKhacNhau()
    {
        var attacks = BossAttacks.CreateDefault();

        Assert.True(attacks.Count >= 2);
        Assert.Equal(attacks.Count, attacks.Select(a => a.GetType()).Distinct().Count());
        Assert.All(attacks, a => Assert.InRange(a.WarningSeconds, 1.0, 1.5)); // Báo trước 1–1,5 giây.
    }

    [Fact]
    public void CheDoDanhBoss_ChayLauVanRaDuHaiDon()
    {
        var rule = new BossRule { StartDelaySeconds = 0.5, CooldownSeconds = 0.5 };
        var settings = new GameSettings { Width = 26, Height = 17, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(new SnakeGame.Core.Modes.BorderlessRule());
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(5));
        game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        var seen = new HashSet<string>();
        rule.AttackWarning += (_, e) => seen.Add(e.Attack.Ten);

        game.Start();
        for (int i = 0; i < 200 && game.State == GameState.Playing; i++)
        {
            game.Tick();
        }

        Assert.Contains("Quét hàng/cột", seen);
        Assert.Contains("Rơi đá", seen);
    }

    // ---------------- Chừa lối né ----------------

    [Fact]
    public void KeepEscape_DauRanBiVayKin_BoDanhCacOQuanhDau()
    {
        var (game, boss) = Create(26, 17, 1);
        var head = game.Snakes[0].Head; // (2, 1)
        var cells = BossAttackSafety.Neighbors(head).Append(new Point(20, 1)).ToList();

        var kept = BossAttackSafety.KeepEscape(game, boss, cells);

        Assert.DoesNotContain(kept, c => BossAttackSafety.Neighbors(head).Contains(c));
        Assert.Contains(new Point(20, 1), kept); // Ô xa đầu rắn vẫn bị đánh.
    }

    [Fact]
    public void KeepEscape_ConLoiNe_GiuNguyen()
    {
        var (game, boss) = Create(26, 17, 1);
        var head = game.Snakes[0].Head;
        var cells = new List<Point> { head.Move(Direction.Up), head.Move(Direction.Right) };

        var kept = BossAttackSafety.KeepEscape(game, boss, cells);

        Assert.Equal(cells.ToHashSet(), kept);
    }
}
