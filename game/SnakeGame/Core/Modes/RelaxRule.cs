namespace SnakeGame.Core.Modes;

/// <summary>
/// Chế độ Thư giãn: không thể thua, dùng để luyện tập. Đi ra khỏi cạnh thì sang cạnh đối diện như Không viền;
/// đụng thân mình, thân rắn khác, tường trong bàn hay đâm đầu đều đi xuyên qua.
/// </summary>
/// <remarks>
/// Xung đột với Cổ điển, Không viền và Mồi độc (xem <see cref="ModeCatalog"/>). Hiệu ứng của mồi đặc biệt
/// vẫn được hỏi trước rule nên không bị ảnh hưởng.
/// </remarks>
public sealed class RelaxRule : IGameRule
{
    public string Ten => "Thư giãn";

    /// <summary>Đi qua mép bàn thì sang cạnh đối diện như Không viền.</summary>
    public Point? WrapEdge(GameEngine game, Point outside) => BorderlessRule.Wrap(outside, game.Grid);

    public bool OnCollision(GameEngine game, Snake snake, Collision collision)
    {
        if (collision.Type == CollisionType.Wall)
        {
            snake.NextHead = BorderlessRule.Wrap(snake.NextHead, game.Grid);
        }

        return true;
    }
}
