using SnakeGame.Core.Modes;

namespace SnakeGame.Core;

/// <summary>
/// Các lựa chọn của một ván. Màn hình chọn chế độ tạo đối tượng này rồi truyền cho <see cref="GameEngine"/>.
/// </summary>
/// <remarks>
/// Đây là các giá trị engine và <c>GameForm</c> đọc. Phước (#2) thêm phần chọn cỡ bản đồ
/// (nhỏ 15×10, vừa 25×17, lớn 35×24) và tốc độ (chậm / vừa / nhanh) rồi quy ra các thuộc tính dưới đây.
/// </remarks>
public sealed class GameSettings
{
    /// <summary>Số cột của bàn.</summary>
    public int Width { get; set; } = 25;

    /// <summary>Số hàng của bàn.</summary>
    public int Height { get; set; } = 17;

    /// <summary>Khoảng cách giữa hai tick, tính bằng mili giây (gán cho <c>Timer.Interval</c>).</summary>
    public int Interval { get; set; } = 150;

    /// <summary>Số mồi luôn có trên bàn (1, 3 hoặc 5).</summary>
    public int FoodCount { get; set; } = 1;

    /// <summary>Các chế độ đang bật, engine gọi theo đúng thứ tự này.</summary>
    public List<IGameRule> Rules { get; } = new();
}
