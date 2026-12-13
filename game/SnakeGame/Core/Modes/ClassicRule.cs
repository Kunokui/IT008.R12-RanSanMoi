namespace SnakeGame.Core.Modes;

/// <summary>
/// Chế độ Cổ điển: đụng tường là thua. Đụng thân thì engine đã mặc định cho thua nên rule không cần xử lý.
/// </summary>
/// <remarks>
/// Rule này nhận xử lý va chạm tường nên các rule đứng sau nó trong danh sách (ví dụ Không viền) sẽ không được gọi.
/// Hai chế độ này không nên bật chung.
/// </remarks>
public sealed class ClassicRule : IGameRule
{
    public string Ten => "Cổ điển";

    /// <summary>Cạnh bàn là tường: trả về chính ô ngoài bàn để rule sau (nếu có) không cho đi xuyên.</summary>
    public Point? WrapEdge(GameEngine game, Point outside) => outside;

    public bool OnCollision(GameEngine game, Snake snake, Collision collision)
    {
        if (collision.Type != CollisionType.Wall)
        {
            return false;
        }

        game.KillSnake(snake);
        return true;
    }
}
