using SnakeGame.AI;
using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

// Bot Trung bình lúc bàn gần kín: trước đây bám đuôi theo một vòng mãi, không ăn nốt mồi và ván không hết.
public class BfsBotEndgameTests
{
    [Theory]
    [InlineData(GameMode.Classic, 1, 1)]
    [InlineData(GameMode.Classic, 5, 2)]
    [InlineData(GameMode.Borderless, 1, 3)]
    [InlineData(GameMode.Borderless, 5, 4)]
    public void ChoiMotMinh_BanGanKin_VanPhaiKetThuc(GameMode mode, int foodCount, int seed)
    {
        var settings = GameSettings.Create(MapSize.Small, GameSpeed.Normal, foodCount);
        ModeCatalog.Apply(settings, [mode]);
        settings.Players = [PlayerKind.BotMedium];
        var game = new GameEngine(settings, new Random(seed));
        var snake = game.AddSnake(new AiController(new BfsBot()));
        int cells = game.Grid.Width * game.Grid.Height;

        for (int i = 0; i < 20000 && game.State != GameState.GameOver; i++)
        {
            game.Tick();
        }

        Assert.Equal(GameState.GameOver, game.State);
        Assert.True(snake.Length > cells * 0.9, $"rắn chỉ dài {snake.Length}/{cells}");
    }

    [Fact]
    public void QuaMoiCuoi_AnXongLaKinBan_AnNgay()
    {
        // Bàn 3 × 2, ô trống cuối là góc (2, 1): ăn xong không còn đường về đuôi nhưng bàn đã kín nên vẫn ăn.
        var game = TestHelpers.CreateEngine(3, 2);
        var snake = game.AddSnake(0, Direction.Right, new AiController(new BfsBot()),
            new Point(1, 1), new Point(0, 1), new Point(0, 0), new Point(1, 0), new Point(2, 0));
        game.Foods.Add(new Food(new Point(2, 1)));

        game.Tick();

        Assert.Equal(new Point(2, 1), snake.Head);
        Assert.Equal(GameState.GameOver, game.State);
        Assert.True(snake.IsAlive);
    }
}
