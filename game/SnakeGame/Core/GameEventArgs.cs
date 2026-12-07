using SnakeGame.Core.Foods;

namespace SnakeGame.Core;

/// <summary>Dữ liệu của sự kiện <see cref="GameEngine.ScoreChanged"/>.</summary>
public class ScoreChangedEventArgs : EventArgs
{
    public ScoreChangedEventArgs(Snake snake, int score)
    {
        Snake = snake;
        Score = score;
    }

    public Snake Snake { get; }

    /// <summary>Điểm mới của rắn.</summary>
    public int Score { get; }
}

/// <summary>Dữ liệu của sự kiện <see cref="GameEngine.FoodEaten"/>.</summary>
public class FoodEatenEventArgs : EventArgs
{
    public FoodEatenEventArgs(Snake snake, Food food)
    {
        Snake = snake;
        Food = food;
    }

    public Snake Snake { get; }

    public Food Food { get; }
}

/// <summary>Dữ liệu của sự kiện <see cref="GameEngine.SnakeDied"/>.</summary>
public class SnakeDiedEventArgs : EventArgs
{
    public SnakeDiedEventArgs(Snake snake)
    {
        Snake = snake;
    }

    /// <summary>Rắn vừa chết.</summary>
    public Snake Snake { get; }
}

/// <summary>Dữ liệu của sự kiện <see cref="GameEngine.GameOver"/>.</summary>
public class GameOverEventArgs : EventArgs
{
    public GameOverEventArgs(Snake? winner)
    {
        Winner = winner;
    }

    /// <summary>Rắn còn sống cuối cùng khi chơi nhiều rắn; <c>null</c> nếu chơi một mình hoặc tất cả cùng chết.</summary>
    public Snake? Winner { get; }
}
