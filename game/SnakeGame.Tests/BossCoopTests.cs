using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

/// <summary>
/// Ván boss nhiều người là ván chơi chung (<see cref="IGameRule.IsCooperative"/>): một người chết thì đồng đội chơi tiếp,
/// hết ván khi hạ được boss (người bắn phát cuối thắng) hoặc khi mọi người chơi đều chết (không ai thắng).
/// </summary>
public class BossCoopTests
{
    // Bàn 20 × 12 Cổ điển (đụng mép là chết). Boss đứng yên ở giữa, đòn đầu tiên sau 100 giây nên không ai trúng đòn.
    // Rắn đi ngang hàng 1 và hàng 10, xa boss; mồi đạn dời ra góc để không ai ăn.
    private static (GameEngine Game, BossRule Rule) Create(params PlayerKind[] players)
    {
        var rule = new BossRule(new[] { new FixedAttack("Đòn thử", new Point(0, 0)) })
        {
            StartDelaySeconds = 100,
            MoveSeconds = 0,
        };
        var settings = new GameSettings { Width = 20, Height = 12, FoodCount = 0, Interval = 100, Players = players };
        settings.Rules.Add(new ClassicRule());
        settings.Rules.Add(rule);
        return (new GameEngine(settings, new Random(1)), rule);
    }

    private static void Start(GameEngine game)
    {
        game.Start();
        foreach (var food in game.Foods.Where(f => f.Type == FoodType.Bullet))
            food.Position = new Point(0, 11);
    }

    /// <summary>Rắn 2 đốt, đầu ở (<paramref name="x"/>, <paramref name="y"/>), đi sang phải.</summary>
    private static Snake Add(GameEngine game, int id, int x, int y) =>
        game.AddSnake(id, Direction.Right, null, new Point(x, y), new Point(x - 1, y));

    [Fact]
    public void BossRule_LaVanChoiChung()
    {
        var (game, _) = Create(PlayerKind.Arrows);
        Assert.True(game.IsCooperative);
        Assert.False(TestHelpers.CreateEngine(10, 10, new ClassicRule()).IsCooperative);
    }

    [Fact]
    public void HaiNguoi_MotNguoiChet_DongDoiChoiTiep()
    {
        var (game, _) = Create(PlayerKind.Arrows, PlayerKind.Wasd);
        var p1 = Add(game, 0, 19, 1); // sát mép phải: tick 1 chết
        var p2 = Add(game, 1, 3, 10);
        Start(game);

        game.Tick();

        Assert.False(p1.IsAlive);
        Assert.True(p2.IsAlive);
        Assert.Equal(GameState.Playing, game.State); // ván thường thì p2 đã thắng và hết ván ở đây

        game.Tick(5);
        Assert.Equal(GameState.Playing, game.State);
    }

    [Fact]
    public void HaiNguoi_CaHaiChet_HetVan_KhongAiThang()
    {
        var (game, _) = Create(PlayerKind.Arrows, PlayerKind.Wasd);
        var p1 = Add(game, 0, 19, 1); // chết tick 1
        var p2 = Add(game, 1, 18, 10); // chết tick 2
        GameOverEventArgs? over = null;
        game.GameOver += (_, e) => over = e;
        Start(game);

        game.Tick();
        Assert.Equal(GameState.Playing, game.State);

        game.Tick();
        Assert.False(p1.IsAlive);
        Assert.False(p2.IsAlive);
        Assert.Equal(GameState.GameOver, game.State);
        Assert.NotNull(over);
        Assert.Null(over!.Winner);
    }

    [Fact]
    public void ConMotNguoiSong_HaDuocBoss_NguoiDoThang()
    {
        var (game, rule) = Create(PlayerKind.Arrows, PlayerKind.Wasd);
        var p1 = Add(game, 0, 19, 1);
        var p2 = Add(game, 1, 3, 10);
        GameOverEventArgs? over = null;
        game.GameOver += (_, e) => over = e;
        Start(game);
        game.Tick();
        Assert.False(p1.IsAlive);

        rule.DamageBoss(game, rule.MaxHealth, p2);

        Assert.True(rule.Boss!.IsDefeated);
        Assert.Equal(GameState.GameOver, game.State);
        Assert.Same(p2, over?.Winner);
    }

    [Fact]
    public void MotNguoiHaiBot_NguoiChet_HetVan_BotKhongDuocTinhThang()
    {
        // Ván thường: người chết thì bot điểm cao nhất thắng. Ván boss: cả đội thua, không ai thắng.
        var (game, _) = Create(PlayerKind.Arrows, PlayerKind.BotEasy, PlayerKind.BotMedium);
        var human = Add(game, 0, 19, 1);
        var bot1 = Add(game, 1, 3, 4);
        var bot2 = Add(game, 2, 3, 10);
        game.AddScore(bot2, 5);
        GameOverEventArgs? over = null;
        game.GameOver += (_, e) => over = e;
        Start(game);

        game.Tick();

        Assert.False(human.IsAlive);
        Assert.True(bot1.IsAlive);
        Assert.True(bot2.IsAlive);
        Assert.Equal(GameState.GameOver, game.State);
        Assert.Null(over?.Winner);
    }

    [Fact]
    public void ChiCoBot_MotBotChet_BotConLaiDanhTiep()
    {
        // Màn "Xem máy chơi": không có người, chỉ hết khi mọi bot chết hoặc hạ được boss.
        var (game, _) = Create(PlayerKind.BotEasy, PlayerKind.BotMedium);
        var bot1 = Add(game, 0, 19, 1);
        var bot2 = Add(game, 1, 3, 10);
        Start(game);

        game.Tick();

        Assert.False(bot1.IsAlive);
        Assert.True(bot2.IsAlive);
        Assert.Equal(GameState.Playing, game.State);
    }

    [Fact]
    public void MotNguoi_Chet_HetVanNhuCu()
    {
        var (game, _) = Create(PlayerKind.Arrows);
        var p1 = Add(game, 0, 19, 1);
        Start(game);

        game.Tick();

        Assert.False(p1.IsAlive);
        Assert.Equal(GameState.GameOver, game.State);
    }
}
