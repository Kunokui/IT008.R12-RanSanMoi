namespace SnakeGame.Core.Foods;

/// <summary>
/// Một quả mồi trên bàn. Khi rắn ăn, engine cộng <see cref="Points"/> điểm, cho rắn dài thêm <see cref="Growth"/> đốt,
/// rồi gọi <see cref="Effect"/> nếu có.
/// </summary>
/// <remarks>Khung tối thiểu để engine dùng được; Phước (#2) mở rộng thêm.</remarks>
public sealed class Food
{
    public Food(Point position, FoodType type = FoodType.Normal)
    {
        Position = position;
        Type = type;
    }

    public Point Position { get; set; }

    public FoodType Type { get; }

    /// <summary>
    /// Mã cặp của mồi đi theo cặp (Cổng dịch chuyển): hai mồi cùng mã là hai đầu của một cổng. <c>null</c> là mồi lẻ.
    /// Giao diện dùng mã này để vẽ hai đầu cổng cùng màu.
    /// </summary>
    public int? PairId { get; init; }

    /// <summary>Số điểm cộng cho rắn ăn được mồi.</summary>
    public int Points { get; init; } = 1;

    /// <summary>Số đốt rắn dài thêm. Đuôi đứng yên ngay ở tick ăn mồi.</summary>
    public int Growth { get; init; } = 1;

    /// <summary>Hiệu ứng thêm của mồi đặc biệt. Mồi thường để null.</summary>
    public IFoodEffect? Effect { get; init; }

    /// <summary>
    /// Số tick mồi còn nằm trên bàn trước khi tự biến mất (ví dụ mồi vàng). <c>null</c> là mồi không bao giờ biến mất.
    /// Engine trừ đi 1 mỗi tick và bỏ mồi khỏi bàn khi về 0.
    /// </summary>
    public int? RemainingTicks { get; set; }

    /// <summary>Mồi đã hết thời gian tồn tại chưa.</summary>
    public bool IsExpired => RemainingTicks is <= 0;
}
