using SnakeGame.Core.Foods;

namespace SnakeGame.Core;

/// <summary>
/// Một con rắn trên bàn. Chỉ giữ dữ liệu; việc di chuyển và va chạm do <see cref="GameEngine"/> quyết định.
/// </summary>
public sealed class Snake
{
    // _body[0] là đầu, _body[^1] là đuôi.
    private readonly List<Point> _body;
    private readonly List<TimedEffect> _effects = new();

    /// <summary>Tạo rắn từ danh sách đốt cho sẵn, đốt đầu tiên là đầu.</summary>
    public Snake(int id, IEnumerable<Point> body, Direction direction)
    {
        ArgumentNullException.ThrowIfNull(body);
        _body = new List<Point>(body);
        if (_body.Count == 0)
        {
            throw new ArgumentException("Rắn phải có ít nhất một đốt.", nameof(body));
        }

        Id = id;
        Direction = direction;
        NextHead = Head;
    }

    /// <summary>Tạo rắn thẳng hàng dài <paramref name="length"/> đốt, đầu ở <paramref name="head"/>, đang đi theo <paramref name="direction"/>.</summary>
    public Snake(int id, Point head, Direction direction, int length = 3)
        : this(id, BuildStraightBody(head, direction, length), direction)
    {
    }

    /// <summary>Số thứ tự của rắn trong ván (0 là người chơi 1).</summary>
    public int Id { get; }

    /// <summary>Các đốt từ đầu tới đuôi.</summary>
    public IReadOnlyList<Point> Body => _body;

    public Point Head => _body[0];

    public Point Tail => _body[^1];

    public int Length => _body.Count;

    /// <summary>Hướng rắn đi ở tick vừa rồi. Engine đổi hướng theo <see cref="Controller"/> và chặn quay đầu 180°.</summary>
    public Direction Direction { get; internal set; }

    /// <summary>
    /// Ô đầu rắn sẽ tới ở tick đang xử lý. Rule được phép sửa giá trị này trong <c>IGameRule.OnCollision</c>,
    /// ví dụ đi xuyên tường thì đưa đầu sang cạnh đối diện.
    /// </summary>
    public Point NextHead { get; set; }

    public bool IsAlive { get; internal set; } = true;

    /// <summary>Điểm của rắn. Muốn cộng điểm thì gọi <see cref="GameEngine.AddScore"/> để giao diện nhận được sự kiện.</summary>
    public int Score { get; internal set; }

    /// <summary>Số đốt còn chờ mọc. Mỗi tick mọc một đốt (đuôi đứng yên).</summary>
    public int PendingGrowth { get; private set; }

    /// <summary>Người hoặc máy điều khiển rắn. Để null thì rắn cứ đi thẳng.</summary>
    public IController? Controller { get; set; }

    /// <summary>Các hiệu ứng có thời hạn đang có (HUD đọc để hiện thời gian còn lại). Thêm bằng <see cref="GameEngine.AddEffect"/>.</summary>
    public IReadOnlyList<TimedEffect> Effects => _effects;

    /// <summary>Hiệu ứng loại <typeparamref name="T"/> đang có, hoặc null.</summary>
    public T? GetEffect<T>() where T : TimedEffect => _effects.OfType<T>().FirstOrDefault();

    /// <summary>Rắn có đang chịu hiệu ứng loại <typeparamref name="T"/> không.</summary>
    public bool HasEffect<T>() where T : TimedEffect => GetEffect<T>() is not null;

    /// <summary>Cho rắn dài thêm <paramref name="segments"/> đốt, mọc dần trong các tick tiếp theo.</summary>
    public void Grow(int segments = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(segments);
        PendingGrowth += segments;
    }

    /// <summary>Ô <paramref name="point"/> có phải một đốt của rắn không.</summary>
    public bool Contains(Point point) => _body.Contains(point);

    internal void AddEffect(TimedEffect effect) => _effects.Add(effect);

    internal bool RemoveEffect(TimedEffect effect) => _effects.Remove(effect);

    /// <summary>Đưa đầu tới <paramref name="newHead"/>; đuôi dời theo, trừ khi rắn đang mọc dài.</summary>
    internal void MoveTo(Point newHead)
    {
        _body.Insert(0, newHead);
        if (PendingGrowth > 0)
        {
            PendingGrowth--;
        }
        else
        {
            _body.RemoveAt(_body.Count - 1);
        }
    }

    /// <summary>
    /// Đặt đầu sang ô <paramref name="point"/> mà không dời các đốt khác (đi qua cổng dịch chuyển).
    /// Thân phía sau vẫn ở chỗ cũ và đi theo đầu ở các tick sau.
    /// </summary>
    internal void TeleportHead(Point point)
    {
        _body[0] = point;
        NextHead = point;
    }

    private static List<Point> BuildStraightBody(Point head, Direction direction, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);
        var body = new List<Point>(length) { head };
        var back = direction.Opposite();
        for (int i = 1; i < length; i++)
        {
            body.Add(body[^1].Move(back));
        }

        return body;
    }
}
