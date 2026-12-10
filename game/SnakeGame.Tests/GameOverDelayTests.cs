using SnakeGame.Core;

namespace SnakeGame.Tests;

// Hoãn hết ván (GameEngine.GameOverDelayMs): rắn cuối chết thì ván vẫn chạy thêm một lúc rồi mới hết,
// để giao diện cho rắn chết nhấp nháy rồi biến mất. Interval mặc định 150 ms: 300 ms = 2 tick.
public class GameOverDelayTests
{
    [Fact]
    public void MacDinh_RanChet_HetVanNgay()
    {
        var game = TestHelpers.CreateEngine();
        game.AddSnake(0, Direction.Right, null, new Point(9, 2), new Point(8, 2));

        game.Tick();

        Assert.Equal(GameState.GameOver, game.State);
        Assert.False(game.IsEnding);
    }

    [Fact]
    public void CoHoan_RanChet_VanChayTiep_HetGioMoiHetVan()
    {
        var game = TestHelpers.CreateEngine();
        game.GameOverDelayMs = 300;
        game.AddSnake(0, Direction.Right, null, new Point(9, 2), new Point(8, 2));
        int gameOvers = 0;
        game.GameOver += (_, _) => gameOvers++;

        game.Tick();
        Assert.Equal(GameState.Playing, game.State);
        Assert.True(game.IsEnding);

        game.Tick();
        Assert.Equal(GameState.Playing, game.State);

        game.Tick();
        Assert.Equal(GameState.GameOver, game.State);

        game.Tick(3);
        Assert.Equal(1, gameOvers);
    }

    [Fact]
    public void CoHoan_HaiRan_NguoiThangChotLucDau_RanConLaiVanDiTiep()
    {
        var game = TestHelpers.CreateEngine();
        game.GameOverDelayMs = 300;
        game.AddSnake(0, Direction.Right, null, new Point(9, 2), new Point(8, 2));
        var survivor = game.AddSnake(1, Direction.Right, null, new Point(7, 5), new Point(6, 5));
        Snake? winner = null;
        game.GameOver += (_, e) => winner = e.Winner;

        game.Tick();
        Assert.True(game.IsEnding);
        Assert.Equal(new Point(8, 5), survivor.Head);

        game.Tick();
        Assert.Equal(new Point(9, 5), survivor.Head);

        game.Tick(); // tick 3: rắn còn lại đâm tường, đúng lúc hết giờ hoãn
        Assert.Equal(GameState.GameOver, game.State);
        Assert.Same(survivor, winner);
    }
}
