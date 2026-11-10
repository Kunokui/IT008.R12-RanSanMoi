using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Core;

/// <summary>
/// Toàn bộ luật chơi của một ván, không phụ thuộc WinForms. Giao diện gọi <see cref="Tick"/> mỗi lần Timer chạy,
/// rồi vẽ lại theo <see cref="Snakes"/> và <see cref="Foods"/>.
/// </summary>
public class GameEngine
{
    private readonly List<Snake> _snakes = new();
    private bool _started;

    /// <param name="settings">Cài đặt của ván.</param>
    /// <param name="random">Nguồn số ngẫu nhiên duy nhất của ván. Test truyền <c>new Random(seed)</c> để kết quả luôn giống nhau.</param>
    public GameEngine(GameSettings settings, Random random)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(random);
        Settings = settings;
        Random = random;
        Grid = new Grid(settings.Width, settings.Height);
        Rules = new List<IGameRule>(settings.Rules);
    }

    /// <summary>Điểm của một rắn thay đổi.</summary>
    public event EventHandler<ScoreChangedEventArgs>? ScoreChanged;

    /// <summary>Một rắn vừa ăn mồi.</summary>
    public event EventHandler<FoodEatenEventArgs>? FoodEaten;

    /// <summary>Ván kết thúc. Sau sự kiện này <see cref="Tick"/> không làm gì nữa.</summary>
    public event EventHandler<GameOverEventArgs>? GameOver;

    public GameSettings Settings { get; }

    public Random Random { get; }

    public Grid Grid { get; }

    /// <summary>Tất cả rắn trong ván, kể cả rắn đã chết (<see cref="Snake.IsAlive"/> = false).</summary>
    public IReadOnlyList<Snake> Snakes => _snakes;

    /// <summary>Các mồi đang có trên bàn.</summary>
    public List<Food> Foods { get; } = new();

    /// <summary>Các chế độ đang bật, gọi theo thứ tự trong danh sách.</summary>
    public List<IGameRule> Rules { get; }

    public GameState State { get; private set; } = GameState.Playing;

    /// <summary>Số tick đã chạy. Hiệu ứng có thời hạn tính theo số tick, không theo đồng hồ.</summary>
    public long TickCount { get; private set; }

    /// <summary>Thêm một rắn dài <paramref name="length"/> đốt ở vị trí xuất phát mặc định theo thứ tự thêm vào.</summary>
    public Snake AddSnake(IController? controller, int length = 3)
    {
        var (head, direction) = GetSpawn(_snakes.Count, length);
        var snake = new Snake(_snakes.Count, head, direction, length) { Controller = controller };
        _snakes.Add(snake);
        return snake;
    }

    /// <summary>Thêm một rắn tự tạo sẵn (dùng khi cần đặt vị trí riêng, ví dụ trong test).</summary>
    public void AddSnake(Snake snake)
    {
        ArgumentNullException.ThrowIfNull(snake);
        _snakes.Add(snake);
    }

    /// <summary>
    /// Bắt đầu ván: gọi <see cref="IGameRule.OnStart"/> và sinh mồi. Không gọi thì <see cref="Tick"/> đầu tiên sẽ tự gọi.
    /// Phải thêm rắn trước khi bắt đầu.
    /// </summary>
    public void Start()
    {
        if (_started)
        {
            return;
        }

        _started = true;
        foreach (var rule in Rules)
        {
            rule.OnStart(this);
        }

        RefillFoods();
    }

    public void Pause()
    {
        if (State == GameState.Playing)
        {
            State = GameState.Paused;
        }
    }

    public void Resume()
    {
        if (State == GameState.Paused)
        {
            State = GameState.Playing;
        }
    }

    public void TogglePause()
    {
        if (State == GameState.Playing)
        {
            Pause();
        }
        else
        {
            Resume();
        }
    }

    /// <summary>
    /// Chạy một bước: lấy hướng từ <see cref="IController"/> của từng rắn → tính vị trí mới của tất cả rắn
    /// → kiểm tra va chạm → ăn mồi → gọi các <see cref="IGameRule"/>. Không làm gì nếu đang tạm dừng hoặc đã thua.
    /// </summary>
    public void Tick()
    {
        if (State != GameState.Playing)
        {
            return;
        }

        Start();
        TickCount++;

        // TODO (#1 phần 2): di chuyển, va chạm, ăn mồi.
    }

    /// <summary>Mồi ở ô <paramref name="point"/>, hoặc null nếu ô trống.</summary>
    public Food? FoodAt(Point point) => Foods.Find(f => f.Position == point);

    /// <summary>Cộng (hoặc trừ, nếu âm) điểm cho rắn và phát sự kiện <see cref="ScoreChanged"/>.</summary>
    public void AddScore(Snake snake, int points)
    {
        ArgumentNullException.ThrowIfNull(snake);
        snake.Score += points;
        OnScoreChanged(new ScoreChangedEventArgs(snake, snake.Score));
    }

    /// <summary>Cho rắn chết. Rắn chết không di chuyển và không còn là chướng ngại trên bàn.</summary>
    public void KillSnake(Snake snake)
    {
        ArgumentNullException.ThrowIfNull(snake);
        snake.IsAlive = false;
    }

    /// <summary>Kết thúc ván ngay (rule có thể gọi, ví dụ khi thắng boss).</summary>
    public void EndGame(Snake? winner = null)
    {
        if (State == GameState.GameOver)
        {
            return;
        }

        State = GameState.GameOver;
        OnGameOver(new GameOverEventArgs(winner));
    }

    protected virtual void OnScoreChanged(ScoreChangedEventArgs e) => ScoreChanged?.Invoke(this, e);

    protected virtual void OnFoodEaten(FoodEatenEventArgs e) => FoodEaten?.Invoke(this, e);

    protected virtual void OnGameOver(GameOverEventArgs e) => GameOver?.Invoke(this, e);

    /// <summary>Giữ đủ <see cref="GameSettings.FoodCount"/> mồi trên bàn.</summary>
    private void RefillFoods()
    {
        // TODO (Phước, #2): sinh mồi từ danh sách ô trống, dùng Random của engine.
    }

    // Vị trí xuất phát mặc định: rắn 1 ở giữa bên trái đi sang phải, rắn 2 ở giữa bên phải đi sang trái,
    // rắn 3 sát cạnh trên, rắn 4 sát cạnh dưới.
    private (Point Head, Direction Direction) GetSpawn(int index, int length)
    {
        int w = Grid.Width;
        int h = Grid.Height;
        return (index % 4) switch
        {
            0 => (new Point(length + 1, h / 2), Direction.Right),
            1 => (new Point(w - length - 2, h / 2), Direction.Left),
            2 => (new Point(length + 1, 1), Direction.Right),
            _ => (new Point(w - length - 2, h - 2), Direction.Left),
        };
    }
}
