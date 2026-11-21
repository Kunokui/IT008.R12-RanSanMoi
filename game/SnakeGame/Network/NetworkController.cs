using SnakeGame.Core;

namespace SnakeGame.Network;

/// <summary>
/// Điều khiển rắn bằng phím bấm nhận qua mạng. Máy chủ gọi <see cref="Enqueue"/> khi nhận thông điệp Input,
/// engine lấy một hướng mỗi tick qua <see cref="GetDirection"/>.
/// </summary>
/// <remarks>Giống hàng đợi phím của <c>KeyboardController</c>: tối đa <see cref="MaxQueued"/> hướng, mỗi tick lấy một.</remarks>
public sealed class NetworkController : IController
{
    /// <summary>Số hướng tối đa giữ trong hàng đợi; bấm quá nhanh thì bỏ bớt phím mới.</summary>
    public const int MaxQueued = 3;

    private readonly Queue<Direction> _queue = new();
    private readonly object _sync = new();

    /// <summary>Thêm một hướng nhận được từ máy khách. Trùng hướng cuối trong hàng đợi thì bỏ qua.</summary>
    public void Enqueue(Direction direction)
    {
        lock (_sync)
        {
            if (_queue.Count >= MaxQueued || (_queue.Count > 0 && _queue.Last() == direction))
            {
                return;
            }

            _queue.Enqueue(direction);
        }
    }

    /// <summary>Số hướng đang chờ.</summary>
    public int Count
    {
        get
        {
            lock (_sync)
            {
                return _queue.Count;
            }
        }
    }

    public Direction? GetDirection(GameEngine game, Snake snake)
    {
        lock (_sync)
        {
            return _queue.Count > 0 ? _queue.Dequeue() : null;
        }
    }
}
