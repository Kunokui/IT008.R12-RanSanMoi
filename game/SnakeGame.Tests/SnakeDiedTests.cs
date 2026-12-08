using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class SnakeDiedTests
{
    // Ghi lại thứ tự các sự kiện "chết" và "hết ván" để kiểm tra rắn chết được báo trước khi hết ván.
    private static List<string> Record(GameEngine game)
    {
        var events = new List<string>();
        game.SnakeDied += (_, e) => events.Add($"chết {e.Snake.Id}");
        game.GameOver += (_, _) => events.Add("hết ván");
        return events;
    }

    [Fact]
    public void DungTuong_BaoChetMotLan_TruocHetVan()
    {
        var game = TestHelpers.CreateEngine(10, 10, new ClassicRule());
        game.AddSnake(0, Direction.Right, null, new Point(9, 5));
        var events = Record(game);

        game.Tick(3);

        Assert.Equal(new[] { "chết 0", "hết ván" }, events);
    }

    [Fact]
    public void HaiRanDamDau_BaoCaHai_RoiMoiHetVan()
    {
        var game = TestHelpers.CreateEngine(10, 10);
        game.AddSnake(0, Direction.Right, null, new Point(3, 5));
        game.AddSnake(1, Direction.Left, null, new Point(5, 5));
        var events = Record(game);

        game.Tick();

        Assert.Equal(new[] { "chết 0", "chết 1", "hết ván" }, events);
    }

    [Fact]
    public void MotRanChet_VanChuaHet_ChiBaoChet()
    {
        var game = TestHelpers.CreateEngine(10, 10, new ClassicRule());
        game.AddSnake(0, Direction.Right, null, new Point(9, 1));
        game.AddSnake(1, Direction.Right, null, new Point(1, 5));
        game.AddSnake(2, Direction.Right, null, new Point(1, 8));
        var events = Record(game);

        game.Tick();

        Assert.Equal(new[] { "chết 0" }, events);
        Assert.Equal(GameState.Playing, game.State);
    }

    [Fact]
    public void KhienDoVaCham_KhongBaoChet()
    {
        var game = TestHelpers.CreateEngine(10, 10, new ClassicRule());
        var snake = game.AddSnake(0, Direction.Right, null, new Point(9, 5));
        game.AddEffect(snake, new ShieldEffect());
        var events = Record(game);

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Empty(events);
    }

    [Fact]
    public void GoiKillSnakeHaiLan_ChiBaoMotLan()
    {
        var game = TestHelpers.CreateEngine(10, 10);
        var snake = game.AddSnake(0, Direction.Right, null, new Point(1, 1));
        int died = 0;
        game.SnakeDied += (_, e) =>
        {
            Assert.Same(snake, e.Snake);
            Assert.False(e.Snake.IsAlive);
            died++;
        };

        game.KillSnake(snake);
        game.KillSnake(snake);

        Assert.Equal(1, died);
    }

    [Fact]
    public void DamVaoBoss_CungBaoChet()
    {
        // Bàn 10 × 10, boss đứng yên ở (4, 4), không có đòn; rắn ở (0, 4) đi sang phải, tick 4 đâm vào boss.
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MoveSeconds = 0 };
        var game = TestHelpers.CreateEngine(10, 10, rule);
        game.AddSnake(0, Direction.Right, null, new Point(0, 4));
        game.Start();
        Assert.Equal(new Point(4, 4), rule.Boss!.Position);
        Assert.Single(game.Foods, f => f.Type == FoodType.Bullet).Position = new Point(9, 9);
        var events = Record(game);

        game.Tick(4);

        Assert.Equal(new[] { "chết 0", "hết ván" }, events);
    }

    [Fact]
    public void TrungDonBoss_CungBaoChet()
    {
        // Đòn đánh cả hàng 0 từ tick 20 (chờ 1 giây, báo trước 1 giây, Interval 100 ms); rắn đi ngang hàng 0 ở Không viền.
        var row = Enumerable.Range(0, 10).Select(x => new Point(x, 0)).ToArray();
        var rule = new BossRule(new[] { new FixedAttack("Đòn thử", row) }) { StartDelaySeconds = 1, MoveSeconds = 0 };
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(new BorderlessRule());
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.Start();
        Assert.Single(game.Foods, f => f.Type == FoodType.Bullet).Position = new Point(9, 9);
        var events = Record(game);

        game.Tick(19);
        Assert.Empty(events);

        game.Tick();

        Assert.Equal(new[] { "chết 0", "hết ván" }, events);
    }
}
