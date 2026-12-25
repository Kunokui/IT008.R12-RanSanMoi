using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Core;

/// <summary>
/// Toàn bộ luật chơi của một ván, không phụ thuộc WinForms. Giao diện gọi <see cref="Tick"/> mỗi lần Timer chạy,
/// rồi vẽ lại theo <see cref="Snakes"/> và <see cref="Foods"/>.
/// </summary>
public partial class GameEngine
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
        Interval = settings.Interval;
    }

    /// <summary>Điểm của một rắn thay đổi.</summary>
    public event EventHandler<ScoreChangedEventArgs>? ScoreChanged;

    /// <summary>Một rắn vừa ăn mồi.</summary>
    public event EventHandler<FoodEatenEventArgs>? FoodEaten;

    /// <summary>
    /// Một rắn vừa chết, vì bất kỳ lý do gì (đụng tường, cắn thân, đâm rắn khác, đâm boss, trúng đòn boss…): mọi cách chết
    /// đều đi qua <see cref="KillSnake"/>. Mỗi rắn chỉ báo một lần. Phát giữa tick, trước <see cref="GameOver"/> nếu
    /// cái chết làm hết ván; giao diện chỉ nên phát âm thanh, hiệu ứng, không sửa ván trong handler.
    /// </summary>
    public event EventHandler<SnakeDiedEventArgs>? SnakeDied;

    /// <summary>Ván kết thúc. Sau sự kiện này <see cref="Tick"/> không làm gì nữa.</summary>
    public event EventHandler<GameOverEventArgs>? GameOver;

    public GameSettings Settings { get; }

    public Random Random { get; }

    public Grid Grid { get; }

    /// <summary>Tất cả rắn trong ván, kể cả rắn đã chết (<see cref="Snake.IsAlive"/> = false).</summary>
    public IReadOnlyList<Snake> Snakes => _snakes;

    /// <summary>Các mồi đang có trên bàn.</summary>
    public List<Food> Foods { get; } = new();

    /// <summary>
    /// Các ô tường nằm trong bàn (chế độ Mọc tường, chướng ngại…). Rule thêm hoặc bớt ô trực tiếp vào tập này;
    /// đầu rắn đi vào ô tường thì engine báo va chạm <see cref="CollisionType.Obstacle"/>, mồi không sinh vào ô tường.
    /// </summary>
    /// <remarks>Cạnh bàn không nằm trong tập này: đi ra ngoài bàn vẫn là <see cref="CollisionType.Wall"/>.</remarks>
    public HashSet<Point> Walls { get; } = new();

    /// <summary>Các chế độ đang bật, gọi theo thứ tự trong danh sách.</summary>
    public List<IGameRule> Rules { get; }

    /// <summary>Ván chơi chung: có rule bật <see cref="IGameRule.IsCooperative"/> (ví dụ đánh boss).</summary>
    public bool IsCooperative => Rules.Any(r => r.IsCooperative);

    public GameState State { get; private set; } = GameState.Playing;

    /// <summary>Số tick đã chạy. Hiệu ứng có thời hạn tính theo số tick, không theo đồng hồ.</summary>
    public long TickCount { get; private set; }

    /// <summary>
    /// Hoãn hết ván bấy nhiêu ms sau khi điều kiện hết ván xảy ra (rắn cuối cùng chết…): trong lúc đó ván vẫn chạy
    /// (boss đi, đạn bay, rắn còn sống vẫn đi) để giao diện kịp cho rắn chết nhấp nháy rồi biến mất. Người thắng chốt
    /// ngay lúc điều kiện xảy ra. Mặc định 0: hết ván ngay. Rule tự gọi <see cref="EndGame"/> (hạ boss) thì không hoãn.
    /// </summary>
    public int GameOverDelayMs { get; set; }

    /// <summary>Đang trong thời gian hoãn hết ván (<see cref="GameOverDelayMs"/>): kết quả đã chốt, chờ hết giờ.</summary>
    public bool IsEnding => _endAtTick is not null;

    private long? _endAtTick;
    private Snake? _pendingWinner;

    /// <summary>
    /// Khoảng cách hiện tại giữa hai tick (ms). Bắt đầu bằng <see cref="GameSettings.Interval"/> rồi giảm dần khi ăn mồi
    /// (xem <see cref="GameSettings.GetInterval"/>). <c>GameForm</c> gán giá trị này cho <c>Timer.Interval</c> sau mỗi tick.
    /// </summary>
    public int Interval { get; private set; }

    /// <summary>Tổng số mồi tất cả rắn đã ăn trong ván.</summary>
    public int FoodsEaten { get; private set; }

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

        // Chỉ rắn còn sống lúc đầu tick mới di chuyển. Rắn chết không còn là chướng ngại.
        // Rắn đứng yên ở tick này (bị đóng băng, hoặc khiên vừa đỡ va chạm) vẫn là chướng ngại, cả thân lẫn đuôi.
        var alive = _snakes.FindAll(s => s.IsAlive);
        var frozen = alive.FindAll(IsFrozen);
        var moving = alive.FindAll(s => !IsFrozen(s));

        // Hiệu ứng (ví dụ khiên) đỡ va chạm bằng cách đặt NextHead = Head: rắn đứng yên ở tick này.
        void MoveStoppedToFrozen()
        {
            foreach (var snake in moving.FindAll(s => s.IsAlive && IsStanding(s)))
            {
                moving.Remove(snake);
                frozen.Add(snake);
            }
        }

        // 1. Đổi hướng theo controller (bỏ qua lệnh quay đầu 180°) và tính ô đầu mới.
        // Controller vẫn được hỏi đúng một lần mỗi tick; rắn bị đóng băng thì bỏ lệnh đó.
        foreach (var snake in alive)
        {
            var wanted = snake.Controller?.GetDirection(this, snake);
            if (frozen.Contains(snake))
            {
                snake.NextHead = snake.Head;
                continue;
            }

            if (wanted is Direction direction && direction != snake.Direction.Opposite())
            {
                snake.Direction = direction;
            }

            snake.NextHead = snake.Head.Move(snake.Direction);
        }

        // 2. Đụng tường. Xử lý trước vì rule (ví dụ Không viền) có thể đưa đầu sang chỗ khác.
        foreach (var snake in moving)
        {
            if (Grid.Contains(snake.NextHead))
            {
                continue;
            }

            // Rule cho đi xuyên cạnh (Không viền, Thư giãn): qua mép không phải va chạm, hiệu ứng như khiên không bị dùng.
            if (WrapEdge(snake.NextHead) is Point wrapped)
            {
                snake.NextHead = wrapped;
                continue;
            }

            HandleCollision(snake, new Collision(CollisionType.Wall, snake.NextHead));

            // Rule nhận xử lý nhưng đầu vẫn ở ngoài bàn thì cũng tính là chết.
            if (snake.IsAlive && !Grid.Contains(snake.NextHead))
            {
                KillSnake(snake);
            }
        }

        moving.RemoveAll(s => !s.IsAlive);
        MoveStoppedToFrozen();

        // 2b. Đụng tường trong bàn. Xét sau bước 2 để ô đã xuyên cạnh (Không viền) mà trúng tường vẫn tính.
        // Rule nhận xử lý (ví dụ Thư giãn) thì đầu được đi vào ô tường.
        foreach (var snake in moving)
        {
            if (Walls.Contains(snake.NextHead))
            {
                HandleCollision(snake, new Collision(CollisionType.Obstacle, snake.NextHead));
            }
        }

        moving.RemoveAll(s => !s.IsAlive);
        MoveStoppedToFrozen();

        // 2c. Đâm vào vật cản do rule đặt (ô của boss). Khiên đỡ được như va chạm thường, bóng ma không đi xuyên.
        foreach (var snake in moving)
        {
            if (IsRuleObstacle(snake.NextHead))
            {
                HandleCollision(snake, new Collision(CollisionType.RuleObstacle, snake.NextHead));
            }
        }

        moving.RemoveAll(s => !s.IsAlive);
        MoveStoppedToFrozen();

        // 3. Rắn nào sắp ăn mồi. Ăn mồi (hoặc còn đốt chờ mọc) thì đuôi đứng yên ở tick này.
        var eaten = new Dictionary<Snake, Food>();
        foreach (var snake in moving)
        {
            var food = FoodAt(snake.NextHead);
            if (food is not null)
            {
                eaten[snake] = food;
            }
        }

        bool KeepsTail(Snake s) =>
            frozen.Contains(s) || s.PendingGrowth > 0 || (eaten.TryGetValue(s, out var f) && f.Growth > 0);

        // 4. Va chạm thân và đầu. Tìm hết trước rồi mới xử lý, để mọi rắn được xét như di chuyển cùng lúc.
        // Rắn bị đóng băng được xét như chướng ngại đứng yên (cả thân, kể cả đuôi).
        var obstacles = moving.Concat(frozen).ToList();
        var collisions = new List<(Snake Snake, Collision Collision)>();
        foreach (var snake in moving)
        {
            var collision = FindBodyCollision(snake, obstacles, KeepsTail);
            if (collision is not null)
            {
                collisions.Add((snake, collision));
            }
        }

        foreach (var (snake, collision) in collisions)
        {
            HandleCollision(snake, collision);
        }

        // 5. Rắn còn sống di chuyển. Rắn được khiên đỡ va chạm ở bước 4 thì đứng yên và không ăn mồi định ăn.
        foreach (var snake in moving)
        {
            if (!snake.IsAlive)
            {
                continue;
            }

            if (IsStanding(snake))
            {
                eaten.Remove(snake);
                continue;
            }

            if (eaten.TryGetValue(snake, out var food))
            {
                snake.Grow(food.Growth);
            }

            snake.MoveTo(snake.NextHead);
        }

        // Trừ thời hạn hiệu ứng sau khi di chuyển và trước khi ăn mồi: hiệu ứng nhận ở tick này còn nguyên thời hạn,
        // hiệu ứng N tick bảo vệ rắn trong đúng N lần di chuyển tiếp theo.
        UpdateEffects();

        // 6. Ăn mồi. Hai rắn cùng lao vào một mồi thì đã chết vì đâm đầu ở bước 4.
        foreach (var (snake, food) in eaten)
        {
            if (!snake.IsAlive || !Foods.Remove(food))
            {
                continue;
            }

            if (food.Points != 0)
            {
                AddScore(snake, food.Points * GetScoreMultiplier(snake));
            }

            UpdateInterval();
            food.Effect?.Apply(this, snake, food);
            OnFoodEaten(new FoodEatenEventArgs(snake, food));
            foreach (var rule in Rules)
            {
                rule.OnFoodEaten(this, snake, food);
            }
        }

        UpdateFoods();
        RefillFoods();

        foreach (var rule in Rules)
        {
            rule.OnTick(this);
        }

        // 7. Hết ván: chơi một mình thì khi rắn chết; nhiều rắn thì khi chỉ còn tối đa một con
        //    (ván chơi chung như đánh boss thì khi mọi người chơi đều chết, xem IGameRule.IsCooperative).
        CheckGameOver();
    }

    /// <summary>
    /// Ô <paramref name="point"/> có bị rule nào chặn như vật cản không (ví dụ ô của boss), xem
    /// <see cref="IGameRule.IsObstacle"/>. Bot dùng hàm này cùng <see cref="Walls"/> để biết ô nào không đi vào được.
    /// </summary>
    public bool IsRuleObstacle(Point point) => Rules.Any(r => r.IsObstacle(this, point));

    /// <summary>Mồi ở ô <paramref name="point"/>, hoặc null nếu ô trống.</summary>
    public Food? FoodAt(Point point) => Foods.Find(f => f.Position == point);

    /// <summary>Cộng (hoặc trừ, nếu âm) điểm cho rắn và phát sự kiện <see cref="ScoreChanged"/>.</summary>
    public void AddScore(Snake snake, int points)
    {
        ArgumentNullException.ThrowIfNull(snake);
        snake.Score += points;
        OnScoreChanged(new ScoreChangedEventArgs(snake, snake.Score));
    }

    /// <summary>
    /// Cho rắn chết rồi phát <see cref="SnakeDied"/>. Rắn chết không di chuyển và không còn là chướng ngại trên bàn.
    /// Rắn đã chết thì không làm gì (không báo lần hai).
    /// </summary>
    public void KillSnake(Snake snake)
    {
        ArgumentNullException.ThrowIfNull(snake);
        if (!snake.IsAlive)
        {
            return;
        }

        snake.IsAlive = false;
        RecalculateInterval(); // Hiệu ứng của rắn chết không còn làm nhanh/chậm ván.
        OnSnakeDied(new SnakeDiedEventArgs(snake));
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

    protected virtual void OnSnakeDied(SnakeDiedEventArgs e) => SnakeDied?.Invoke(this, e);

    protected virtual void OnGameOver(GameOverEventArgs e) => GameOver?.Invoke(this, e);

    /// <summary>
    /// Gắn hiệu ứng có thời hạn cho rắn rồi gọi <see cref="TimedEffect.OnApplied"/>. Rắn đã có hiệu ứng cùng loại thì
    /// chỉ làm mới thời hạn của hiệu ứng cũ (không cộng dồn) và trả về hiệu ứng cũ.
    /// </summary>
    public TimedEffect AddEffect(Snake snake, TimedEffect effect)
    {
        ArgumentNullException.ThrowIfNull(snake);
        ArgumentNullException.ThrowIfNull(effect);

        var existing = snake.Effects.FirstOrDefault(e => e.GetType() == effect.GetType());
        if (existing is not null)
        {
            existing.DurationTicks = effect.DurationTicks;
            existing.RemainingTicks = Math.Max(existing.RemainingTicks, effect.RemainingTicks);
            existing.OnApplied(this, snake);
            RecalculateInterval();
            return existing;
        }

        snake.AddEffect(effect);
        effect.OnApplied(this, snake);
        RecalculateInterval();
        return effect;
    }

    /// <summary>Gỡ hiệu ứng khỏi rắn ngay (không chờ hết hạn) và gọi <see cref="TimedEffect.OnExpired"/>.</summary>
    public void RemoveEffect(Snake snake, TimedEffect effect)
    {
        ArgumentNullException.ThrowIfNull(snake);
        ArgumentNullException.ThrowIfNull(effect);
        if (snake.RemoveEffect(effect))
        {
            effect.OnExpired(this, snake);
            RecalculateInterval();
        }
    }

    // Mỗi tick: gọi OnTick của hiệu ứng, trừ thời hạn, gỡ hiệu ứng đã hết hạn. Rắn chết thì hiệu ứng đứng yên.
    private void UpdateEffects()
    {
        foreach (var snake in _snakes)
        {
            if (!snake.IsAlive)
            {
                continue;
            }

            foreach (var effect in snake.Effects.ToList())
            {
                effect.OnTick(this, snake);
                effect.RemainingTicks--;
                if (effect.RemainingTicks <= 0)
                {
                    RemoveEffect(snake, effect);
                }
            }
        }
    }

    // Mồi có thời gian tồn tại (ví dụ mồi vàng) tự biến mất khi hết hạn.
    private void UpdateFoods()
    {
        foreach (var food in Foods)
        {
            if (food.RemainingTicks is not null)
            {
                food.RemainingTicks--;
            }
        }

        Foods.RemoveAll(f => f.IsExpired);
    }

    // Rule đầu tiên trả lời (khác null) quyết định: ô trong bàn thì đi xuyên, ô ngoài bàn thì cạnh là tường.
    private Point? WrapEdge(Point outside)
    {
        foreach (var rule in Rules)
        {
            if (rule.WrapEdge(this, outside) is Point answer)
            {
                return Grid.Contains(answer) ? answer : null;
            }
        }

        return null;
    }

    // Hỏi hiệu ứng của rắn trước (khiên, bóng ma…), rồi tới các rule theo thứ tự; không ai nhận xử lý thì rắn chết.
    private void HandleCollision(Snake snake, Collision collision)
    {
        foreach (var effect in snake.Effects.ToList())
        {
            if (effect.OnCollision(this, snake, collision))
            {
                return;
            }
        }

        foreach (var rule in Rules)
        {
            if (rule.OnCollision(this, snake, collision))
            {
                return;
            }
        }

        KillSnake(snake);
    }

    // Va chạm của snake khi đầu đi vào NextHead, so với vị trí sau khi di chuyển của mọi rắn trong moving.
    private static Collision? FindBodyCollision(Snake snake, List<Snake> moving, Func<Snake, bool> keepsTail)
    {
        var head = snake.NextHead;

        // Hai đầu cùng vào một ô, hoặc hai rắn đổi chỗ đầu cho nhau.
        // Rắn đứng yên (đóng băng, khiên) thì đâm vào đầu nó tính là đâm vào thân (xét ở dưới), không phải đối đầu.
        foreach (var other in moving)
        {
            if (other == snake || IsStanding(other))
            {
                continue;
            }

            if (other.NextHead == head || (other.NextHead == snake.Head && head == other.Head))
            {
                return new Collision(CollisionType.HeadOn, head, other);
            }
        }

        if (BodyAfterMoveContains(snake, head, keepsTail(snake)))
        {
            return new Collision(CollisionType.Self, head);
        }

        foreach (var other in moving)
        {
            if (other != snake && BodyAfterMoveContains(other, head, keepsTail(other)))
            {
                return new Collision(CollisionType.OtherBody, head, other);
            }
        }

        return null;
    }

    // Thân của rắn sau khi di chuyển, không tính đầu mới: các đốt cũ, bỏ đuôi nếu đuôi dời đi.
    // Nhờ vậy đi vào ô đuôi cũ ở tick không ăn mồi là hợp lệ.
    private static bool BodyAfterMoveContains(Snake snake, Point point, bool keepsTail)
    {
        int count = keepsTail ? snake.Length : snake.Length - 1;
        for (int i = 0; i < count; i++)
        {
            if (snake.Body[i] == point)
            {
                return true;
            }
        }

        return false;
    }

    private void CheckGameOver()
    {
        if (State == GameState.GameOver || _snakes.Count == 0)
        {
            return;
        }

        if (_endAtTick is long endAt)
        {
            if (TickCount >= endAt)
            {
                EndGame(_pendingWinner);
            }

            return;
        }

        var alive = _snakes.FindAll(s => s.IsAlive);
        if (alive.Count == 0)
        {
            Finish(null);
        }
        else if (IsCooperative)
        {
            // Ván chơi chung (đánh boss): còn người sống thì chơi tiếp; mọi người chơi đều chết thì cả đội thua,
            // không ai thắng. Thắng chỉ khi rule tự gọi EndGame (hạ được boss).
            if (AllHumansDead())
            {
                Finish(null);
            }
        }
        else if (_snakes.Count > 1 && alive.Count == 1)
        {
            Finish(alive[0]);
        }
        else if (AllHumansDead())
        {
            Snake? winner = alive.OrderByDescending(s => s.Score).FirstOrDefault();
            Finish(winner);
        }
        else if (IsBoardFull())
        {
            // Bàn kín thì không còn gì để ăn: hết ván ngay. Nhiều rắn thì rắn nhiều điểm nhất thắng, bằng điểm là hoà.
            int best = alive.Max(s => s.Score);
            var leaders = alive.FindAll(s => s.Score == best);
            EndGame(_snakes.Count > 1 && leaders.Count == 1 ? leaders[0] : null);
        }
    }

    // Bàn kín: không còn ô trống và không còn mồi ăn được (mồi độc không tính).
    private bool IsBoardFull() =>
        Foods.TrueForAll(f => f.Type == FoodType.Poison) && FoodSpawner.GetEmptyCells(this).Count == 0;

    // Điều kiện hết ván đã xảy ra: hết ván ngay, hoặc chốt người thắng rồi chờ GameOverDelayMs (ít nhất một tick).
    private void Finish(Snake? winner)
    {
        if (GameOverDelayMs <= 0)
        {
            EndGame(winner);
            return;
        }

        _pendingWinner = winner;
        _endAtTick = TickCount + Math.Max(1, (long)Math.Ceiling(GameOverDelayMs / (double)Interval));
    }

    private bool AllHumansDead()
    {

        if (Settings.Players.Count != _snakes.Count)
        {
            return false;
        }
        bool hasHuman = false;
        for (int i = 0; i < _snakes.Count; i++)
        {
            if (Settings.Players[i] is PlayerKind.Arrows or PlayerKind.Wasd)
            {
                hasHuman = true;
                if (_snakes[i].IsAlive)
                {
                    return false; 
                }
            }
        }

        return hasHuman;
    }

    /// <summary>Giữ đủ <see cref="GameSettings.FoodCount"/> mồi trên bàn, chọn từ danh sách ô trống.</summary>
    private void RefillFoods() => FoodSpawner.Refill(this, Settings.FoodCount);

    // Tốc độ tăng dần theo tổng số mồi cả ván đã ăn.
    private void UpdateInterval()
    {
        FoodsEaten++;
        RecalculateInterval();
    }

    /// <summary>Rắn có đang bị đóng băng không (có hiệu ứng với <see cref="TimedEffect.Freezes"/> = true).</summary>
    public static bool IsFrozen(Snake snake)
    {
        ArgumentNullException.ThrowIfNull(snake);
        return snake.Effects.Any(e => e.Freezes);
    }

    // Rắn đứng yên ở tick đang xử lý: đầu không đổi ô (bị đóng băng, hoặc khiên vừa đỡ va chạm).
    private static bool IsStanding(Snake snake) => snake.NextHead == snake.Head;

    /// <summary>Interval nhỏ nhất engine cho phép, kể cả khi nhiều hiệu ứng tăng tốc cộng dồn.</summary>
    public const int MinTickInterval = 20;

    /// <summary>Hệ số nhân điểm mồi của rắn: tích <see cref="TimedEffect.ScoreMultiplier"/> của các hiệu ứng đang có.</summary>
    public int GetScoreMultiplier(Snake snake)
    {
        ArgumentNullException.ThrowIfNull(snake);
        int multiplier = 1;
        foreach (var effect in snake.Effects)
        {
            multiplier *= effect.ScoreMultiplier;
        }

        return multiplier;
    }

    // Interval = mức tăng tốc theo số mồi đã ăn × hệ số tốc độ của mọi hiệu ứng trên các rắn còn sống.
    private void RecalculateInterval()
    {
        double multiplier = 1.0;
        foreach (var snake in _snakes)
        {
            if (!snake.IsAlive)
            {
                continue;
            }

            foreach (var effect in snake.Effects)
            {
                multiplier *= effect.SpeedMultiplier;
            }
        }

        int interval = (int)Math.Round(Settings.GetInterval(FoodsEaten) * multiplier);
        Interval = Math.Max(MinTickInterval, interval);
    }

    // Vị trí xuất phát mặc định, mỗi rắn một hàng riêng nên không rắn nào đối đầu ngay khi vào ván:
    // rắn 1 ở một phần ba phía trên, bên trái, đi sang phải; rắn 2 đối xứng ở một phần ba phía dưới, bên phải, đi sang trái;
    // rắn 3 sát cạnh trên đi sang phải; rắn 4 sát cạnh dưới đi sang trái.
    // Trước đây rắn 1 và 2 cùng nằm ở hàng giữa, đi ngược chiều nhau, khoảng 8 tick là đâm đầu nếu không ai bẻ lái.
    private (Point Head, Direction Direction) GetSpawn(int index, int length)
    {
        int w = Grid.Width;
        int h = Grid.Height;
        int upper = h / 3;
        int lower = h - 1 - h / 3;
        return (index % 4) switch
        {
            0 => (new Point(length + 1, upper), Direction.Right),
            1 => (new Point(w - length - 2, lower), Direction.Left),
            2 => (new Point(length + 1, 1), Direction.Right),
            _ => (new Point(w - length - 2, h - 2), Direction.Left),
        };
    }
}
