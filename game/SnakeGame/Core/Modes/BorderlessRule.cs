namespace SnakeGame.Core.Modes;

/// <summary>
/// Chế độ Không viền: đi ra khỏi một cạnh thì xuất hiện ở cạnh đối diện. Đụng thân vẫn thua như bình thường.
/// </summary>
/// <remarks>
/// Không bật chung với <see cref="ClassicRule"/>: rule nào đứng trước trong danh sách sẽ nhận xử lý va chạm tường,
/// rule đứng sau không được gọi.
/// </remarks>
public sealed class BorderlessRule : IGameRule
{
    public string Ten => "Không viền";

    public bool OnCollision(GameEngine game, Snake snake, Collision collision)
    {
        if (collision.Type != CollisionType.Wall)
        {
            return false;
        }

        snake.NextHead = Wrap(snake.NextHead, game.Grid);
        return true;
    }

    /// <summary>Đi qua mép bàn thì sang cạnh đối diện, không tính là va chạm (khiên không bị vỡ).</summary>
    public Point? WrapEdge(GameEngine game, Point outside) => Wrap(outside, game.Grid);

    /// <summary>Đưa ô ở ngoài bàn về ô tương ứng ở cạnh đối diện.</summary>
    public static Point Wrap(Point point, Grid grid) =>
        new(Mod(point.X, grid.Width), Mod(point.Y, grid.Height));

    private static int Mod(int value, int size) => ((value % size) + size) % size;
}
