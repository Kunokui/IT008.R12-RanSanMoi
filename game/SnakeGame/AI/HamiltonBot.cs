using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;
using Point = SnakeGame.Core.Point;

namespace SnakeGame.AI;

/// <summary>
/// AI Khó: đi theo một <b>chu trình Hamilton</b> (đường khép kín qua mọi ô của bàn đúng một lần),
/// thêm <b>đường tắt</b> khi an toàn để ăn mồi nhanh hơn. Đi đúng chu trình thì rắn không bao giờ tự cắn mình
/// và lấp kín được cả bàn.
/// </summary>
/// <remarks>
/// <para>
/// Bất biến giữ an toàn: đánh số các ô theo thứ tự trên chu trình. Từ đuôi đi tới đầu, số thứ tự các đốt luôn tăng dần
/// (vòng tròn) và tổng quãng đường nhỏ hơn số ô của bàn. Khi đó mọi ô "phía trước" đầu, tới trước đuôi, đều trống.
/// Đường tắt chỉ được nhảy tới ô vẫn nằm trong vùng trống phía trước đó, cách đuôi một khoảng đệm,
/// và không vượt qua mồi; rắn dài quá nửa bàn thì thôi đi tắt, chỉ đi đúng chu trình.
/// </para>
/// <para>
/// Bàn có hai cạnh cùng lẻ thì không có chu trình (tô bàn như bàn cờ, mỗi bước đổi màu ô, nên chu trình cần số ô chẵn).
/// Bàn có tường trong, mồi độc, cổng dịch chuyển, có rắn khác còn sống, hoặc thân rắn chưa nằm đúng thứ tự trên chu trình
/// thì chu trình không còn bảo đảm an toàn: lúc đó bot nhường cho <see cref="BfsBot"/>.
/// </para>
/// </remarks>
public sealed class HamiltonBot : IBotStrategy
{
    private readonly BfsBot _fallback = new();
    private int _width;
    private int _height;
    private Point[]? _cycle;
    private int[,]? _index;

    /// <summary>Cho phép đi tắt (mặc định bật). Tắt đi thì bot chỉ đi đúng chu trình, dùng để so sánh trong test.</summary>
    public bool UseShortcuts { get; init; } = true;

    /// <summary>Số ô đệm giữa chỗ nhảy tới và đuôi khi đi tắt (cộng thêm số đốt còn chờ mọc).</summary>
    public int TailBuffer { get; init; } = 3;

    /// <summary>Đường đi dự tính: ô sắp bước tới rồi đi theo chu trình tới mồi gần nhất phía trước.</summary>
    public IReadOnlyList<Point> PlannedPath { get; private set; } = Array.Empty<Point>();

    /// <summary><c>true</c> nếu tick vừa rồi bot đi theo chu trình, <c>false</c> nếu đã nhường cho BFS.</summary>
    public bool IsFollowingCycle { get; private set; }

    public Direction? ChooseDirection(GameEngine game, Snake snake)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(snake);

        if (!CanUseCycle(game, snake) || !EnsureCycle(game.Grid.Width, game.Grid.Height) || !AlignWithBody(snake))
        {
            return Fallback(game, snake);
        }

        int n = _cycle!.Length;
        int head = IndexOf(snake.Head);
        int distToTail = snake.Length == 1 ? n : Distance(head, IndexOf(snake.Tail), n);

        // Mồi gần nhất phía trước theo chiều chu trình.
        int distToFood = n;
        int foodIndex = -1;
        foreach (var food in game.Foods)
        {
            int d = Distance(head, IndexOf(food.Position), n);
            if (d > 0 && d < distToFood)
            {
                distToFood = d;
                foodIndex = IndexOf(food.Position);
            }
        }

        // Được nhảy xa nhất bao nhiêu ô theo chu trình.
        int limit = 1;
        if (UseShortcuts && snake.Length + snake.PendingGrowth <= n / 2)
        {
            limit = Math.Min(distToTail - TailBuffer - snake.PendingGrowth, distToFood);
            limit = Math.Max(limit, 1);
        }

        Direction? best = null;
        int bestDistance = 0;
        Point bestCell = default;
        foreach (var dir in AiController.GetValidDirections(snake))
        {
            var next = AiController.GetNextPosition(game, snake, dir);
            if (!AiController.IsSafe(game, snake, next))
            {
                continue;
            }

            int d = Distance(head, IndexOf(next), n);
            if (d >= 1 && d <= limit && d > bestDistance)
            {
                best = dir;
                bestDistance = d;
                bestCell = next;
            }
        }

        if (best is null)
        {
            return Fallback(game, snake);
        }

        IsFollowingCycle = true;
        PlannedPath = BuildPlannedPath(bestCell, foodIndex);
        return best;
    }

    /// <summary>
    /// Dựng chu trình Hamilton trên bàn <paramref name="width"/> × <paramref name="height"/>, trả về thứ tự các ô
    /// (ô cuối kề ô đầu). Trả về null nếu không dựng được (hai cạnh cùng lẻ, hoặc bàn hẹp hơn 2 ô).
    /// </summary>
    /// <remarks>
    /// Số hàng chẵn: đi hết hàng 0 sang phải, các hàng sau đi zíc zắc trong các cột 1..W-1, hàng cuối kết thúc ở cột 1,
    /// rồi đi ngược lên theo cột 0 về ô xuất phát. Số hàng lẻ mà số cột chẵn thì làm y hệt nhưng đổi vai hàng và cột.
    /// </remarks>
    public static Point[]? BuildCycle(int width, int height)
    {
        if (width < 2 || height < 2)
        {
            return null;
        }

        if (height % 2 == 0)
        {
            return BuildRowCycle(width, height);
        }

        if (width % 2 == 0)
        {
            return BuildRowCycle(height, width).Select(p => new Point(p.Y, p.X)).ToArray();
        }

        return null;
    }

    private static Point[] BuildRowCycle(int width, int height)
    {
        var cells = new List<Point>(width * height);
        for (int x = 0; x < width; x++)
        {
            cells.Add(new Point(x, 0));
        }

        for (int y = 1; y < height; y++)
        {
            if (y % 2 == 1)
            {
                for (int x = width - 1; x >= 1; x--)
                {
                    cells.Add(new Point(x, y));
                }
            }
            else
            {
                for (int x = 1; x < width; x++)
                {
                    cells.Add(new Point(x, y));
                }
            }
        }

        for (int y = height - 1; y >= 1; y--)
        {
            cells.Add(new Point(0, y));
        }

        return cells.ToArray();
    }

    // Chu trình chỉ an toàn khi trên bàn không có gì khác chặn đường ngoài thân chính rắn này.
    private static bool CanUseCycle(GameEngine game, Snake snake) =>
        game.Walls.Count == 0
        && !game.Rules.Any(r => r is WallGrowRule or PoisonRule or PortalRule or BossRule)
        && !game.Foods.Any(f => f.Type is FoodType.Poison or FoodType.Portal)
        && !game.Snakes.Any(s => s != snake && s.IsAlive);

    private bool EnsureCycle(int width, int height)
    {
        if (_cycle is not null && _width == width && _height == height)
        {
            return true;
        }

        _cycle = BuildCycle(width, height);
        _width = width;
        _height = height;
        _index = null;
        if (_cycle is null)
        {
            return false;
        }

        RebuildIndex();
        return true;
    }

    // Chọn chiều đi của chu trình (xuôi hoặc ngược) sao cho thân rắn đang nằm đúng thứ tự. Không chiều nào được thì false.
    private bool AlignWithBody(Snake snake)
    {
        if (IsBodyOrdered(snake))
        {
            return true;
        }

        Array.Reverse(_cycle!);
        RebuildIndex();
        return IsBodyOrdered(snake);
    }

    // Từ đuôi tới đầu, số thứ tự trên chu trình phải tăng dần và tổng quãng đường nhỏ hơn số ô.
    private bool IsBodyOrdered(Snake snake)
    {
        int n = _cycle!.Length;
        long span = 0;
        for (int k = snake.Length - 1; k >= 1; k--)
        {
            int d = Distance(IndexOf(snake.Body[k]), IndexOf(snake.Body[k - 1]), n);
            if (d == 0)
            {
                return false;
            }

            span += d;
            if (span >= n)
            {
                return false;
            }
        }

        return true;
    }

    private List<Point> BuildPlannedPath(Point next, int foodIndex)
    {
        var path = new List<Point> { next };
        int n = _cycle!.Length;
        int i = IndexOf(next);
        int maxCells = foodIndex >= 0 ? n : 20;
        while (i != foodIndex && path.Count < maxCells)
        {
            i = (i + 1) % n;
            path.Add(_cycle[i]);
        }

        return path;
    }

    private Direction? Fallback(GameEngine game, Snake snake)
    {
        IsFollowingCycle = false;
        var dir = _fallback.ChooseDirection(game, snake);
        PlannedPath = _fallback.PlannedPath;
        return dir;
    }

    private void RebuildIndex()
    {
        _index = new int[_width, _height];
        for (int i = 0; i < _cycle!.Length; i++)
        {
            _index[_cycle[i].X, _cycle[i].Y] = i;
        }
    }

    private int IndexOf(Point p) => _index![p.X, p.Y];

    // Số bước đi xuôi chu trình từ ô thứ a tới ô thứ b.
    private static int Distance(int a, int b, int n) => ((b - a) % n + n) % n;
}
