namespace SnakeGame.Core.Bosses;

/// <summary>
/// Boss của chế độ Đánh boss: một khối <see cref="Size"/> × <see cref="Size"/> ô có máu.
/// <see cref="BossRule"/> tạo boss lúc bắt đầu ván và lo mọi luật chơi; lớp này chỉ giữ vị trí và máu.
/// </summary>
public sealed class Boss
{
    /// <summary>Boss chiếm 2 × 2 ô.</summary>
    public const int Size = 2;

    public Boss(Point position, int maxHealth)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxHealth);
        Position = position;
        MaxHealth = maxHealth;
        Health = maxHealth;
    }

    /// <summary>Ô góc trên bên trái của boss.</summary>
    public Point Position { get; internal set; }

    /// <summary>Máu còn lại, từ 0 tới <see cref="MaxHealth"/>.</summary>
    public int Health { get; internal set; }

    /// <summary>Số lần boss đã bật lại khi đụng tường, cạnh bàn hay rắn. Giao diện dùng để đổi màu boss mỗi lần bật.</summary>
    public int Bounces { get; internal set; }

    /// <summary>Máu lúc đầu ván, dùng để vẽ thanh máu.</summary>
    public int MaxHealth { get; }

    /// <summary>Boss đã hết máu chưa.</summary>
    public bool IsDefeated => Health <= 0;

    /// <summary>
    /// Boss nổi giận: còn dưới một nửa máu (và chưa hết máu). Lúc này boss ra đòn và đi nhanh hơn
    /// (<see cref="BossRule.EnragedSpeedup"/>); giao diện có thể đổi cách vẽ.
    /// </summary>
    public bool IsEnraged => !IsDefeated && Health * 2 < MaxHealth;

    /// <summary>Các ô boss đang chiếm, theo thứ tự từng hàng từ trên xuống.</summary>
    public IEnumerable<Point> Cells => CellsAt(Position);

    /// <summary>Ô <paramref name="point"/> có thuộc boss không.</summary>
    public bool Contains(Point point) =>
        point.X >= Position.X && point.X < Position.X + Size
        && point.Y >= Position.Y && point.Y < Position.Y + Size;

    /// <summary>Các ô boss sẽ chiếm nếu góc trên bên trái ở <paramref name="position"/>.</summary>
    public static IEnumerable<Point> CellsAt(Point position)
    {
        for (int dy = 0; dy < Size; dy++)
        {
            for (int dx = 0; dx < Size; dx++)
            {
                yield return new Point(position.X + dx, position.Y + dy);
            }
        }
    }
}
