using SnakeGame.Core;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests;

// Rắn lấp kín bàn: không còn ô trống để sinh mồi nên hết ván ngay.
public class BoardFullTests
{
    // Bàn 2 × 2, rắn 3 đốt, đi xuống ăn quả mồi ở ô trống cuối cùng (0, 1).
    private static GameEngine CreateAlmostFull(Food food)
    {
        var game = TestHelpers.CreateEngine(2, 2);
        game.AddSnake(0, Direction.Down, null, new Point(0, 0), new Point(1, 0), new Point(1, 1));
        game.Foods.Add(food);
        return game;
    }

    [Fact]
    public void AnMoiCuoi_KinBan_HetVanNgay_KeCaKhiCoHoan()
    {
        var game = CreateAlmostFull(new Food(new Point(0, 1)));
        game.GameOverDelayMs = 300;
        GameOverEventArgs? over = null;
        game.GameOver += (_, e) => over = e;

        game.Tick();

        Assert.Equal(GameState.GameOver, game.State);
        Assert.NotNull(over);
        Assert.Null(over.Winner);
        Assert.True(game.Snakes[0].IsAlive);
        Assert.Equal(1, game.Snakes[0].Score);
    }

    [Fact]
    public void ConOTrong_VanChoiTiep()
    {
        var game = CreateAlmostFull(new Food(new Point(0, 1)) { Growth = 0 });

        game.Tick();

        Assert.Equal(GameState.Playing, game.State);
    }

    [Fact]
    public void KinBanNhungConMoi_VanChoiTiep()
    {
        var game = TestHelpers.CreateEngine(2, 3);
        game.AddSnake(0, Direction.Down, null, new Point(0, 0), new Point(1, 0), new Point(1, 1), new Point(1, 2));
        game.Foods.Add(new Food(new Point(0, 1)));
        game.Foods.Add(new Food(new Point(0, 2)));

        game.Tick();
        Assert.Equal(GameState.Playing, game.State);

        game.Tick();
        Assert.Equal(GameState.GameOver, game.State);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(5, 1)]
    [InlineData(1, null)]
    public void HaiRan_KinBan_NhieuDiemHonThang_BangDiemThiHoa(int otherScore, int? winnerId)
    {
        var game = TestHelpers.CreateEngine(4, 2);
        game.AddSnake(0, Direction.Down, null, new Point(0, 0), new Point(1, 0), new Point(1, 1));
        // Rắn 1 chạy vòng theo đuôi mình trong khối 2 × 2 bên phải.
        var other = game.AddSnake(1, Direction.Down, new ScriptedController(Direction.Down),
            new Point(2, 0), new Point(3, 0), new Point(3, 1), new Point(2, 1));
        other.Score = otherScore;
        game.Foods.Add(new Food(new Point(0, 1)));
        GameOverEventArgs? over = null;
        game.GameOver += (_, e) => over = e;

        game.Tick();

        Assert.NotNull(over);
        Assert.Equal(winnerId, over.Winner?.Id);
    }
}
