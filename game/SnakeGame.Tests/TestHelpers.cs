using SnakeGame.Core;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

/// <summary>Controller trả lần lượt các hướng cho sẵn, hết thì giữ hướng cũ (trả null).</summary>
internal sealed class ScriptedController : IController
{
    private readonly Queue<Direction?> _moves;

    public ScriptedController(params Direction?[] moves)
    {
        _moves = new Queue<Direction?>(moves);
    }

    public Direction? GetDirection(GameEngine game, Snake snake) =>
        _moves.Count > 0 ? _moves.Dequeue() : null;
}

internal static class TestHelpers
{
    /// <summary>Engine với bàn <paramref name="width"/> × <paramref name="height"/>, không tự sinh mồi, Random có seed cố định.</summary>
    public static GameEngine CreateEngine(int width = 10, int height = 10, params IGameRule[] rules)
    {
        var settings = new GameSettings { Width = width, Height = height, FoodCount = 0 };
        settings.Rules.AddRange(rules);
        return new GameEngine(settings, new Random(1));
    }

    public static Snake AddSnake(
        this GameEngine game, int id, Direction direction, IController? controller, params Point[] body)
    {
        var snake = new Snake(id, body, direction) { Controller = controller };
        game.AddSnake(snake);
        return snake;
    }

    public static void Tick(this GameEngine game, int times)
    {
        for (int i = 0; i < times; i++)
        {
            game.Tick();
        }
    }
}
