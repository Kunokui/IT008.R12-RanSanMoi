namespace SnakeGame.Models
{
    /// <summary>
    /// Hướng di chuyển của rắn.
    /// </summary>
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }

    public static class DirectionExtensions
    {
        /// <summary>
        /// Độ dời (dx, dy) trên lưới ứng với mỗi hướng.
        /// </summary>
        public static Point ToOffset(this Direction direction) => direction switch
        {
            Direction.Up => new Point(0, -1),
            Direction.Down => new Point(0, 1),
            Direction.Left => new Point(-1, 0),
            Direction.Right => new Point(1, 0),
            _ => Point.Empty
        };

        public static bool IsOpposite(this Direction a, Direction b) =>
            (a == Direction.Up && b == Direction.Down) ||
            (a == Direction.Down && b == Direction.Up) ||
            (a == Direction.Left && b == Direction.Right) ||
            (a == Direction.Right && b == Direction.Left);
    }
}
