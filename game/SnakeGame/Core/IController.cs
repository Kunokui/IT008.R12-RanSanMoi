namespace SnakeGame.Core;

/// <summary>
/// Thứ điều khiển một con rắn: bàn phím, AI hoặc máy khác qua LAN.
/// </summary>
public interface IController
{
    /// <summary>
    /// Engine gọi đúng một lần ở đầu mỗi tick. Trả về hướng muốn đi, hoặc <c>null</c> để giữ hướng cũ.
    /// Hướng ngược 180° so với <see cref="Snake.Direction"/> sẽ bị engine bỏ qua.
    /// </summary>
    Direction? GetDirection(GameEngine game, Snake snake);
}
