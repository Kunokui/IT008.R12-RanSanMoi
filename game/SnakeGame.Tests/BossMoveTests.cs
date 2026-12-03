using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests;

public class BossMoveTests
{
    // Mặc định boss đi mỗi tick (MoveSeconds 0,1 với Interval 100). Không đòn, không mồi thường, không rắn
    // (ván không có rắn thì không bao giờ hết).
    private static (GameEngine Game, BossRule Rule) Create(int width, int height, int seed = 1, double moveSeconds = 0.1)
    {
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MoveSeconds = moveSeconds };
        var settings = new GameSettings { Width = width, Height = height, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(seed));
        game.Start();
        return (game, rule);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void MoiLanDi_DiCheoMotO_KhongRaNgoaiBan_CoBatTuong(int seed)
    {
        var (game, rule) = Create(12, 8, seed);
        var boss = rule.Boss!;

        for (int i = 0; i < 200; i++)
        {
            var before = boss.Position;
            game.Tick();
            var after = boss.Position;

            Assert.Equal(1, Math.Abs(after.X - before.X));
            Assert.Equal(1, Math.Abs(after.Y - before.Y));
            Assert.All(boss.Cells, c => Assert.True(game.Grid.Contains(c)));
        }

        Assert.True(boss.Bounces >= 10, $"bật {boss.Bounces} lần");
    }

    [Fact]
    public void DungCanh_DoiDauHuongTheoTrucBiChan()
    {
        // Bàn 10 × 10, boss ở (4, 4). Đi tới khi đụng cạnh lần đầu: hướng ngang hoặc dọc đổi, trục kia giữ nguyên.
        var (game, rule) = Create(10, 10);
        var boss = rule.Boss!;
        var p0 = boss.Position;
        game.Tick();
        int dx = boss.Position.X - p0.X;
        int dy = boss.Position.Y - p0.Y;

        while (boss.Bounces == 0)
        {
            game.Tick();
        }

        var hit = boss.Position;
        game.Tick();
        int ndx = boss.Position.X - hit.X;
        int ndy = boss.Position.Y - hit.Y;

        Assert.True((ndx == -dx && ndy == dy) || (ndx == dx && ndy == -dy) || (ndx == -dx && ndy == -dy));
        Assert.Equal(1, boss.Bounces);
    }

    [Fact]
    public void KhongDiVaoTuongVaThanRan()
    {
        // Một bức tường dọc ở x = 8 và một rắn nằm ngang ở hàng 1: boss chỉ được đi trong vùng còn lại.
        var walls = Enumerable.Range(0, 10).Select(y => new Point(8, y)).ToArray();
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MoveSeconds = 0.1 };
        var settings = new GameSettings { Width = 12, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(5));
        game.Walls.UnionWith(walls);
        var snake = game.AddSnake(0, Direction.Right, null, new(5, 1), new(4, 1), new(3, 1), new(2, 1), new(1, 1));
        game.Start();
        game.Foods.Clear();
        var body = snake.Body.ToHashSet();

        for (int i = 0; i < 100; i++)
        {
            rule.OnTick(game); // chỉ cho boss đi, rắn đứng yên
            Assert.DoesNotContain(rule.Boss!.Cells, game.Walls.Contains);
            Assert.DoesNotContain(rule.Boss.Cells, body.Contains);
        }

        Assert.True(rule.Boss!.Bounces > 0);
    }

    [Fact]
    public void MoiNamDuoiBoss_BiBo_MoiDanSinhChoKhac()
    {
        // Boss đứng yên để biết chắc ô nào nằm dưới boss (cũng là trường hợp mồi sinh lên ô boss).
        var (game, rule) = Create(10, 10, moveSeconds: 0);
        var boss = rule.Boss!;
        var under = boss.Cells.ToArray();
        game.Foods.Add(new Food(under[0]));
        game.Foods.Single(f => f.Type == FoodType.Bullet).Position = under[1];

        game.Tick();

        Assert.DoesNotContain(game.Foods, f => boss.Contains(f.Position));
        Assert.Single(game.Foods, f => f.Type == FoodType.Bullet);
    }

    [Fact]
    public void MoveSeconds0_BossDungYen()
    {
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MoveSeconds = 0 };
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        game.Start();
        var start = rule.Boss!.Position;

        game.Tick(50);

        Assert.Equal(start, rule.Boss.Position);
        Assert.Equal(0, rule.Boss.Bounces);
    }
}
