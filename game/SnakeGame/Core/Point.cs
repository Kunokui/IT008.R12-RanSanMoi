namespace SnakeGame.Core;

/// <summary>
/// Một ô trên lưới, tính theo ô chứ không theo pixel. X tăng sang phải, Y tăng xuống dưới, ô (0, 0) ở góc trên bên trái.
/// </summary>
/// <remarks>
/// Trùng tên với <c>System.Drawing.Point</c> mà WinForms tự <c>using</c> sẵn. Ở file giao diện cần dùng cả hai thì
/// thêm dòng <c>using Point = SnakeGame.Core.Point;</c> ở đầu file, còn điểm pixel thì ghi rõ <c>System.Drawing.Point</c>.
/// </remarks>
public readonly record struct Point(int X, int Y)
{
    /// <summary>Ô kế bên theo hướng <paramref name="direction"/>.</summary>
    public Point Move(Direction direction) => direction switch
    {
        Direction.Up => new Point(X, Y - 1),
        Direction.Down => new Point(X, Y + 1),
        Direction.Left => new Point(X - 1, Y),
        Direction.Right => new Point(X + 1, Y),
        _ => throw new ArgumentOutOfRangeException(nameof(direction)),
    };
}
