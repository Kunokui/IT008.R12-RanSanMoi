namespace SnakeGame.Core.Foods;

/// <summary>
/// Tác dụng của một loại mồi đặc biệt (vàng, tia chớp, khiên…). Mỗi loại là một lớp riêng.
/// </summary>
public interface IFoodEffect
{
    string Ten { get; }

    /// <summary>Engine gọi ngay sau khi <paramref name="snake"/> ăn <paramref name="food"/> (đã cộng điểm và mọc đốt).</summary>
    void Apply(GameEngine game, Snake snake, Food food);
}
