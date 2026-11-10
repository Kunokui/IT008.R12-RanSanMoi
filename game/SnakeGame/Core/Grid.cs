namespace SnakeGame.Core;

/// <summary>Bàn chơi hình chữ nhật gồm <see cref="Width"/> × <see cref="Height"/> ô.</summary>
public sealed class Grid
{
    public Grid(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        Width = width;
        Height = height;
    }

    public int Width { get; }

    public int Height { get; }

    /// <summary>Ô <paramref name="point"/> có nằm trong bàn không.</summary>
    public bool Contains(Point point) =>
        point.X >= 0 && point.X < Width && point.Y >= 0 && point.Y < Height;
}
