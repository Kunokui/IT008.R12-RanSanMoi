namespace SnakeGame.Core;

/// <summary>Các kiểu va chạm engine phát hiện được.</summary>
public enum CollisionType
{
    /// <summary>Đầu đi ra ngoài bàn.</summary>
    Wall,

    /// <summary>Đầu cắn vào thân mình.</summary>
    Self,

    /// <summary>Đầu đâm vào thân rắn khác.</summary>
    OtherBody,

    /// <summary>Hai đầu đâm nhau: cùng vào một ô, hoặc đổi chỗ cho nhau trong cùng một tick.</summary>
    HeadOn,

    /// <summary>Đầu đâm vào một ô tường trong bàn (<see cref="GameEngine.Walls"/>), ví dụ tường của chế độ Mọc tường.</summary>
    Obstacle,
}

/// <summary>
/// Một va chạm của rắn ở tick đang xử lý.
/// </summary>
/// <param name="Type">Kiểu va chạm.</param>
/// <param name="Position">Ô đầu rắn định đi vào.</param>
/// <param name="Other">Rắn bị đâm vào, nếu có.</param>
public sealed record Collision(CollisionType Type, Point Position, Snake? Other = null);
