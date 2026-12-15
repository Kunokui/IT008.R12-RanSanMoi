# Code và giải thích code cho các slide thuyết trình

Tài liệu này đi kèm [NOI_DUNG_SLIDE.md](NOI_DUNG_SLIDE.md). Slide 1, 2 và 9 (bìa, sản phẩm, demo) không có code. Mỗi slide còn lại được trình bày theo bốn phần:

- **Code đưa lên slide:** bản rút gọn, tối đa khoảng 6 dòng, đủ để thầy nhìn thấy ý chính.
- **Code đầy đủ:** trích nguyên văn từ bản `v1.0`, có tên file và số dòng, để mở đúng chỗ trong Visual Studio khi thầy hỏi (Ctrl+G rồi gõ số dòng).
- **Giải thích:** đọc code theo từng bước.
- **Nếu thầy hỏi:** câu hỏi dễ gặp và cách trả lời.

Quy ước khi trích code:

- Dòng `// ...` là phần đã lược bớt.
- Một vài dòng quá dài được ngắt xuống dòng; nội dung giữ nguyên. Riêng một chuỗi thông báo trong `LanSession.cs` được tách làm hai chuỗi nối bằng `+`.
- Chú thích đứng cuối dòng có dạng `// hàng 0: …` trong `BuildRowCycle` là do nhóm thêm vào để giải thích, file gốc không có.

Mọi đường dẫn tính từ thư mục `game/SnakeGame/`.

---

## Slide 3 – Cấu trúc hệ thống

**Ý cần nói:** Core không biết WinForms tồn tại. Giao diện gọi `Tick()` xuống engine. Engine báo ngược lên bằng event. Ai điều khiển rắn thì chỉ cần cài một interface `IController`.

### Code đưa lên slide

```csharp
public interface IController            // bàn phím, bot, máy khách LAN
{
    Direction? GetDirection(GameEngine game, Snake snake);
}
_engine.Tick();          // GameForm: mỗi lần Timer chạy
_board.Invalidate();     // rồi vẽ lại bàn chơi
```

### Code đầy đủ

Trích `Core/IController.cs` dòng 6–13:

```csharp
public interface IController
{
    /// <summary>
    /// Engine gọi đúng một lần ở đầu mỗi tick. Trả về hướng muốn đi, hoặc <c>null</c> để giữ hướng cũ.
    /// Hướng ngược 180° so với <see cref="Snake.Direction"/> sẽ bị engine bỏ qua.
    /// </summary>
    Direction? GetDirection(GameEngine game, Snake snake);
}
```

Trích `AI/AiController.cs` dòng 12–31 (đã lược):

```csharp
public interface IBotStrategy
{
    Direction? ChooseDirection(GameEngine game, Snake snake);
    // ...
}
public class AiController : IController
{
    private IBotStrategy LoaiBot;
    public AiController(IBotStrategy bot)
    {
        LoaiBot = bot;
    }
    // ...
    public Direction? GetDirection(GameEngine game, Snake snake)
    {
        return LoaiBot.ChooseDirection(game, snake);
    }
```

Trích `Core/GameEngine.cs` dòng 17–42 (đã lược chú thích):

```csharp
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

public event EventHandler<ScoreChangedEventArgs>? ScoreChanged;
public event EventHandler<FoodEatenEventArgs>? FoodEaten;
public event EventHandler<SnakeDiedEventArgs>? SnakeDied;
public event EventHandler<GameOverEventArgs>? GameOver;
```

Trích `UI/GameForm.cs` dòng 58–60 và 219–234:

```csharp
_engine.SnakeDied += OnSnakeDied;
_engine.FoodEaten += OnFoodEaten;
_engine.GameOver += OnGameOver;
// ...
private void OnTimerTick(object? sender, EventArgs e)
{
    if (_engine.State == GameState.GameOver)
    {
        return;
    }
    _engine.Tick();
    UpdateMusic();
    // Gọi UpdateScoreDisplay vì phần hiệu ứng có remainingTick giảm theo thời gian.
    // Không phải chỉ khi OnScoreChanged.
    UpdateScoreDisplay();
    _board.Invalidate();

    // Lỡ engine đổi interval thì đổi theo.
    ApplyTimerInterval();
}
```

### Giải thích

1. **`IController` chỉ có một hàm.** Engine hỏi "rắn này muốn đi hướng nào?" mỗi tick đúng một lần. Ba lớp cài interface này:
   - `KeyboardController`: bàn phím;
   - `AiController`: bot;
   - `NetworkController`: phím gửi qua mạng từ máy khách LAN.

   Engine không biết bên kia là ai, nên bot chơi được ở mọi chế độ mà không cần sửa engine.
2. **`AiController` dùng mẫu Strategy.** Nó nhận một `IBotStrategy` qua constructor rồi chuyển câu hỏi cho chiến lược đó. Đổi mức Dễ, Trung bình, Khó chỉ là truyền vào `GreedyBot`, `BfsBot` hay `HamiltonBot`.
3. **Constructor của engine nhận `GameSettings` và `Random`.** Truyền `Random` từ ngoài vào giúp test dùng `new Random(1)`, nên ván "ngẫu nhiên" lặp lại y hệt mỗi lần chạy test.
4. **Engine báo ra ngoài bằng 4 event** kiểu `EventHandler<T>` (chương 2 của bài giảng). Core không gọi thẳng giao diện. `GameForm` đăng ký bằng `+=` để phát âm thanh, cập nhật điểm và mở màn hình kết quả (mẫu Observer).
5. **Vòng lặp game nằm trong `OnTimerTick`.** Mỗi lần `System.Windows.Forms.Timer` chạy, form gọi `_engine.Tick()` rồi `_board.Invalidate()` để bàn chơi tự vẽ lại trong `OnPaint`. Timer chạy trên luồng giao diện, nên không phải khoá và không có lỗi cross-thread.

### Nếu thầy hỏi

- **Hỏi:** Vì sao Core không tham chiếu WinForms?
  - **Đáp:** Để test chạy không cần mở cửa sổ, để bot mô phỏng được hàng trăm ván trong vài giây, và để máy chủ LAN dùng lại đúng engine đó. Giao diện chỉ gọi `Tick()` và nghe event.
- **Hỏi:** Thêm một kiểu điều khiển mới, ví dụ tay cầm, thì sửa những đâu?
  - **Đáp:** Viết một lớp mới cài `IController`, rồi gắn vào rắn lúc tạo ván. Engine không đổi.

---

## Slide 4 – Bài toán 1: Va chạm khi nhiều rắn đi cùng lúc

**Ý cần nói:** Nếu cho từng rắn đi rồi kiểm tra ngay, kết quả phụ thuộc thứ tự duyệt. Nhóm làm hai pha: tính hết đầu mới, **tìm hết** va chạm, **rồi mới** xử lý. Thân được so ở vị trí **sau khi đi**, tức là đuôi đã dời.

### Code đưa lên slide

```csharp
foreach (var snake in moving)                   // pha 1: chỉ tìm
    if (FindBodyCollision(snake, obstacles, KeepsTail) is { } c)
        collisions.Add((snake, c));
foreach (var (snake, c) in collisions)          // pha 2: mới xử lý
    HandleCollision(snake, c);
```

### Code đầy đủ

Trích `Core/GameEngine.cs` dòng 261–291 (bước 3 và 4 của `Tick()`):

```csharp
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

// 4. Va chạm thân và đầu. Tìm hết trước rồi mới xử lý,
// để mọi rắn được xét như di chuyển cùng lúc.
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
```

Trích `Core/GameEngine.cs` dòng 518–567:

```csharp
private static Collision? FindBodyCollision(Snake snake, List<Snake> moving, Func<Snake, bool> keepsTail)
{
    var head = snake.NextHead;

    // Hai đầu cùng vào một ô, hoặc hai rắn đổi chỗ đầu cho nhau.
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
```

### Giải thích

1. **Trước bước này, mọi rắn đã có `NextHead`,** tức ô đầu sẽ tới (bước 1 của `Tick()`). Chưa rắn nào di chuyển thật.
2. **`KeepsTail` là hàm cục bộ** (local function), cho biết đuôi rắn có đứng yên ở tick này không. Đuôi đứng yên khi rắn sắp ăn mồi, còn đốt chờ mọc (`PendingGrowth`) hoặc đang bị đóng băng.
3. **Pha 1, vòng `foreach` đầu tiên, chỉ tìm.** Va chạm tìm được bỏ vào danh sách `collisions`; chưa rắn nào bị giết. Nhờ vậy rắn đứng trước hay sau trong danh sách đều được xét như nhau.
4. **Pha 2 mới gọi `HandleCollision`.** Hàm này hỏi khiên, bóng ma, rồi các rule; không ai đỡ thì rắn chết (xem slide 5).
5. **`FindBodyCollision` xét ba loại theo thứ tự:**
   - **Đối đầu (`HeadOn`):** hai đầu cùng vào một ô, hoặc hai rắn **đổi chỗ đầu** cho nhau. Điều kiện thứ hai là `other.NextHead == snake.Head && head == other.Head`. Nếu chỉ so ô đích thì ca này bị bỏ sót, vì hai đầu "đi xuyên qua nhau".
   - **Tự cắn (`Self`)** và **đâm thân rắn khác (`OtherBody`):** đều dùng `BodyAfterMoveContains`.
6. **`BodyAfterMoveContains` chỉ đếm `Length - 1` đốt khi đuôi dời đi.** Vì vậy đi vào đúng ô đuôi cũ là hợp lệ. Nhiều bản Snake khác báo thua sai ở ca này.
7. **Độ phức tạp:** với k rắn dài tối đa n ô, mỗi tick là O(k²·n). Bàn lớn nhất có 840 ô nên luôn dưới 1 ms.

### Nếu thầy hỏi

- **Hỏi:** Hai rắn cùng lao vào một quả mồi thì sao?
  - **Đáp:** Hai đầu cùng vào một ô nên là `HeadOn`, cả hai chết ở bước 4. Mồi vẫn còn nguyên, vì bước ăn mồi (bước 6) chỉ chạy cho rắn còn sống. Test `Tick_HaiRanCungLaoVaoMotMoi_KhongAiDuocDiemVaMoiConNguyen` kiểm tra đúng ca này.
- **Hỏi:** Làm sao biết đúng?
  - **Đáp:** `MultiSnakeTests` dựng từng ca bằng `ScriptedController`, một controller trả các hướng cho sẵn (xem slide 8).

---

## Slide 5 – Bài toán 2: Trộn nhiều chế độ chơi

**Ý cần nói:** Mỗi chế độ là một lớp cài `IGameRule`. Trộn chế độ nghĩa là đưa nhiều rule vào một danh sách. Va chạm đi qua **chuỗi trách nhiệm**: hiệu ứng của rắn được hỏi trước, rồi tới các rule; không ai nhận thì rắn chết.

### Code đưa lên slide

```csharp
foreach (var effect in snake.Effects.ToList())      // khiên, bóng ma…
    if (effect.OnCollision(this, snake, collision)) return;
foreach (var rule in Rules)                         // các chế độ đã chọn
    if (rule.OnCollision(this, snake, collision)) return;
KillSnake(snake);                                   // không ai nhận: chết
```

### Code đầy đủ

Trích `Core/Modes/IGameRule.cs` dòng 9–47 (đã lược chú thích):

```csharp
public interface IGameRule
{
    string Ten { get; }
    void OnStart(GameEngine game) { }
    void OnTick(GameEngine game) { }
    void OnFoodEaten(GameEngine game, Snake snake, Food food) { }
    bool IsObstacle(GameEngine game, Point point) => false;
    bool IsCooperative => false;
    Point? WrapEdge(GameEngine game, Point outside) => null;
    bool OnCollision(GameEngine game, Snake snake, Collision collision) => false;
}
```

Trích `Core/GameEngine.cs` dòng 496–515:

```csharp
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
```

Trích `Core/Modes/BorderlessRule.cs` dòng 10–33:

```csharp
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

    public Point? WrapEdge(GameEngine game, Point outside) => Wrap(outside, game.Grid);

    public static Point Wrap(Point point, Grid grid) =>
        new(Mod(point.X, grid.Width), Mod(point.Y, grid.Height));

    private static int Mod(int value, int size) => ((value % size) + size) % size;
}
```

Trích `Core/Foods/ShieldEffect.cs` dòng 23–28:

```csharp
public override bool OnCollision(GameEngine game, Snake snake, Collision collision)
{
    snake.NextHead = snake.Head;
    Break(game, snake, this);
    return true;
}
```

Trích `Core/Modes/ModeCatalog.cs` dòng 37–64 (đã lược):

```csharp
private static readonly (GameMode A, GameMode B)[] ConflictPairs =
{
    (GameMode.Classic, GameMode.Borderless),
    (GameMode.Classic, GameMode.Relax),
    (GameMode.Borderless, GameMode.Relax),
    (GameMode.Relax, GameMode.Poison),
    (GameMode.Relax, GameMode.Boss),
};

public static IReadOnlyList<ModeInfo> All { get; } = new ModeInfo[]
{
    new(GameMode.Classic, "Cổ điển", "Đụng tường hoặc thân là thua.",
        () => new ClassicRule()),
    // ... Không viền, Thư giãn, Cổng dịch chuyển, Mọc tường, Mồi độc
    new(GameMode.Boss, "Đánh boss", "Ăn mồi đạn để bắn boss, né các ô boss sắp đánh.",
        () => new BossRule()),
};

public static bool Conflicts(GameMode a, GameMode b) =>
    ConflictPairs.Any(p => (p.A == a && p.B == b) || (p.A == b && p.B == a));
```

### Giải thích

1. **`IGameRule` có 7 điểm móc.** Mỗi điểm móc đều có **cài đặt mặc định** ngay trong interface (default interface method, có từ C# 8). Rule chỉ viết lại hàm nó cần; ví dụ `BorderlessRule` chỉ viết `OnCollision` và `WrapEdge`. Khi nhóm thêm `IsObstacle` cho boss, 6 rule cũ không phải sửa dòng nào.
2. **`HandleCollision` là chuỗi trách nhiệm** (Chain of Responsibility):
   - Đầu tiên hỏi từng hiệu ứng của rắn. Khiên trả `true`: nó đặt `NextHead = Head` để rắn đứng yên, rồi vỡ.
   - Sau đó hỏi từng rule theo thứ tự. Ví dụ Không viền nhận va chạm tường và đưa đầu sang cạnh đối diện.
   - Hàm trả `true` nghĩa là "tôi đã xử lý", các mắt xích sau không được hỏi nữa.
   - Không ai nhận thì `KillSnake`.

   Nhờ đi chung một chuỗi, khiên tự đỡ được cả tường của chế độ Mọc tường lẫn đòn của boss mà không cần viết code riêng.
3. **`Mod` trong `BorderlessRule` là modulo luôn dương.** Trong C#, `-1 % 25` ra `-1`, không phải `24`. Nên phải cộng thêm `size` rồi lấy dư lần nữa.
4. **`ModeCatalog` giữ thứ tự gọi rule và bảng xung đột:**
   - `All` liệt kê chế độ đúng thứ tự engine gọi: chế độ xử lý cạnh bàn trước, Đánh boss sau cùng.
   - Mỗi `ModeInfo` giữ một `Func<IGameRule>` (delegate) để tạo rule mới cho từng ván.
   - Màn chọn chế độ gọi `GetBlocked` để làm mờ chế độ xung đột.
5. **Kết quả:** trộn chế độ không cần một câu `if (mode == …)` nào trong engine. Chế độ boss thêm sau cùng nằm gọn trong một lớp `BossRule`.

### Nếu thầy hỏi

- **Hỏi:** Vì sao Thư giãn xung đột với Mồi độc và Đánh boss?
  - **Đáp:** Thư giãn hứa không thể thua, còn hai chế độ kia có cách chết riêng.
- **Hỏi:** Bao nhiêu cách trộn chơi được?
  - **Đáp:** 52 cách. Test `ModeSets_DungSoCachTronBatDuocTrenMan` đếm đúng 3 × 16 + 4.

---

## Slide 6 – Bài toán 3 (điểm nhấn): AI ba mức

**Ý cần nói:** Mỗi mức sửa điểm yếu của mức trước.

- Greedy đi gần mồi nhất nên dễ tự chui vào ngõ cụt.
- BFS tìm đường ngắn nhất, và chỉ ăn khi ăn xong vẫn còn đường về đuôi.
- Hamilton đi theo một chu trình qua mọi ô nên không bao giờ tự cắn.

### Code đưa lên slide

```csharp
var path = FindShortestPath(game, snake.Head, snake.Direction, foods, blocked);
if (path != null && CanReachTailAfterPath(game, snake, path, enemyZones))
    return GetDirectionToNeighbor(game, snake.Head, path[0]);   // ăn an toàn
return ChooseDirectionTowardsTail(game, snake, blocked);         // câu giờ
```

### Code đầy đủ – Mức Dễ (GreedyBot)

Trích `AI/GreedyBot.cs` dòng 21–49 (đã lược):

```csharp
foreach (Direction dir in AiController.GetValidDirections(snake))
{
    Point nextPos = AiController.GetNextPosition(game, snake, dir);

    if (!AiController.IsSafe(game, snake, nextPos))
    {
        continue;
    }
    // ...
    // Tính khoảng cách từ ô kế tới quả mồi gần nó nhất
    foreach (Food food in goodFoods)
    {
        int dist = TinhKhoangCach(game, nextPos, food.Position);

        if (dist < minDistance || (dist == minDistance && dir == snake.Direction))
        {
            minDistance = dist;
            bestDir = dir;
        }
    }
}
```

- **Thuật toán:** thử từng hướng an toàn, rồi chọn hướng làm khoảng cách Manhattan (`|dx| + |dy|`) tới mồi nhỏ nhất. Ở chế độ đi xuyên cạnh, `TinhKhoangCach` lấy thêm `Width - dx` nếu ngắn hơn.
- **Điểm yếu:** Greedy chỉ nhìn một bước nên không biết phía trước có phải ngõ cụt không. Trên bàn Nhỏ, cả 20 ván Greedy đều tự chết.

### Code đầy đủ – Mức Trung bình (BfsBot)

Trích `AI/BfsBot.cs` dòng 63–83:

```csharp
// Tìm đường BFS ngắn nhất tới mồi và kiểm tra sau khi ăn còn thấy đuôi không
if (foodPositions.Count > 0)
{
    List<Point>? pathToFood =
        FindShortestPath(game, snake.Head, snake.Direction, foodPositions, blockedWithEnemy);
    if (pathToFood is not null && pathToFood.Count > 0)
    {
        if (CanReachTailAfterPath(game, snake, pathToFood, enemyHeadZones))
        {
            PlannedPath = pathToFood;
            return GetDirectionToNeighbor(game, snake.Head, pathToFood[0]);
        }
    }
}

// Nếu ăn mồi sẽ bị tự nhốt
Direction? tailDir = ChooseDirectionTowardsTail(game, snake, blockedWithEnemy);
if (tailDir is not null)
{
    PlannedPath = new List<Point> { AiController.GetNextPosition(game, snake, tailDir.Value) };
    return tailDir;
}
```

Trích `AI/BfsBot.cs` dòng 210–231 (vòng lặp chính của BFS):

```csharp
// Các bước tiếp theo trong hàng đợi BFS
while (queue.Count > 0)
{
    Point current = queue.Dequeue();
    foreach (Direction dir in AllDirections)
    {
        Point next = StepPosition(game, current, dir);
        if (!game.Grid.Contains(next) || blocked.Contains(next) || !visited.Add(next))
        {
            continue;
        }

        parent[next] = current;
        if (targets.Contains(next))
        {
            return ReconstructPath(parent, start, next);
        }
        queue.Enqueue(next);
    }
}

return null;
```

Trích `AI/BfsBot.cs` dòng 254–306 (đã lược đoạn xử lý cổng dịch chuyển):

```csharp
// Giả lập vị trí thân rắn sau khi đi hết pathToFood và ăn mồi (dài thêm 1 đốt)
int newLength = snake.Length + 1;
var virtualBody = new List<Point>(newLength);

// Phần đầu của thân mới là các bước cuối của pathToFood (đảo ngược từ đích về đầu)
for (int i = pathToFood.Count - 1; i >= 0 && virtualBody.Count < newLength; i--)
{
    virtualBody.Add(pathToFood[i]);
}

// Nếu pathToFood ngắn hơn chiều dài rắn thì nối thêm phần thân cũ chưa kịp dời hết
for (int i = 0; i < snake.Body.Count && virtualBody.Count < newLength; i++)
{
    virtualBody.Add(snake.Body[i]);
}
// ...
Point newHead = virtualBody[0];
Point newTail = virtualBody[^1];
// ... dựng virtualBlocked: bỏ thân cũ, thêm thân mới, bỏ ô đuôi mới để làm đích
var tailTarget = new HashSet<Point> { newTail };
List<Point>? pathToTail = FindShortestPath(game, newHead, virtualDir, tailTarget, virtualBlocked);
return pathToTail is not null;
```

- **BFS** (tìm kiếm theo chiều rộng) duyệt bàn theo từng lớp bằng `Queue<Point>`:
  - `visited` là một `HashSet`; `visited.Add(next)` trả `false` nếu ô đã thăm, nên mỗi ô chỉ vào hàng đợi một lần.
  - `parent` ghi ô cha của từng ô. Gặp mồi thì `ReconstructPath` lần ngược từ mồi về đầu rắn.

  Ô đầu tiên gặp là mồi gần nhất theo số bước thật, có tính cả vật cản, chứ không phải theo khoảng cách Manhattan. Độ phức tạp O(W·H) mỗi lần tìm.
- **`CanReachTailAfterPath` giả lập tương lai:**
  - Thân mới gồm các ô cuối của đường đi, nối thêm phần thân cũ chưa kịp dời, dài hơn 1 đốt vì vừa ăn.
  - Từ đầu mới, BFS lần nữa tới đuôi mới. Tìm được nghĩa là ăn xong vẫn không bị nhốt.
- **Không an toàn thì `ChooseDirectionTowardsTail`:** chọn bước vẫn còn đường về đuôi, ưu tiên bước làm đường về đuôi dài nhất để câu giờ. Đuôi luôn dời đi, nên đi theo đuôi không bao giờ kẹt. Nếu không còn đường về đuôi nữa, bot chọn hướng có nhiều ô trống liên thông nhất (`ChooseMostOpenDirection`).

### Code đầy đủ – Mức Khó (HamiltonBot)

Trích `AI/HamiltonBot.cs` dòng 120–172:

```csharp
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
        cells.Add(new Point(x, 0));                 // hàng 0: đi hết sang phải
    }

    for (int y = 1; y < height; y++)                // các hàng sau: zíc zắc trong cột 1..W-1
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

    for (int y = height - 1; y >= 1; y--)           // đi ngược lên theo cột 0 về chỗ cũ
    {
        cells.Add(new Point(0, y));
    }

    return cells.ToArray();
}
```

Trích `AI/HamiltonBot.cs` dòng 57–100 (đường tắt):

```csharp
int n = _cycle!.Length;
int head = IndexOf(snake.Head);
int distToTail = snake.Length == 1 ? n : Distance(head, IndexOf(snake.Tail), n);
// ... tìm distToFood: mồi gần nhất phía trước theo chiều chu trình

// Được nhảy xa nhất bao nhiêu ô theo chu trình.
int limit = 1;
if (UseShortcuts && snake.Length + snake.PendingGrowth <= n / 2)
{
    limit = Math.Min(distToTail - TailBuffer - snake.PendingGrowth, distToFood);
    limit = Math.Max(limit, 1);
}
// ...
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
```

- **Chu trình Hamilton** là đường khép kín đi qua mọi ô của bàn đúng một lần. `BuildCycle` dựng chu trình trong O(W·H):
  - Đi hết hàng 0.
  - Các hàng sau đi zíc zắc trong các cột từ 1 tới W−1.
  - Cuối cùng đi ngược lên theo cột 0 về ô xuất phát.
- **Điều kiện có chu trình:**
  - Cách dựng trên chỉ khép kín khi số hàng chẵn. Nếu số hàng lẻ mà số cột chẵn thì đổi vai hàng và cột (`p.Y, p.X`).
  - Nếu cả hai cạnh đều lẻ thì không có chu trình nào. Tô bàn như bàn cờ thì mỗi bước đổi màu ô, nên chu trình phải có số ô chẵn.

  Vì vậy bàn Vừa đổi từ 25 × 17 (425 ô, số lẻ) thành 26 × 17.
- **Đi đúng chu trình thì không bao giờ tự cắn.** Ô phía trước đầu luôn trống cho tới đuôi.
- **Đường tắt:**
  - `Distance(a, b, n)` là số bước đi xuôi chu trình từ ô a tới ô b.
  - Bot được nhảy tối đa `limit` ô. Giới hạn này nhỏ hơn khoảng cách tới đuôi trừ đi một khoảng đệm (`TailBuffer = 3`), và không vượt qua mồi.
  - Rắn dài quá nửa bàn thì thôi đi tắt (`limit = 1`).

  Có đường tắt, bàn Nhỏ được lấp kín sau khoảng 3.100 tick thay vì 5.400.
- **Khi chu trình không còn an toàn,** bot nhường cho `BfsBot` (`_fallback`). Các trường hợp đó là: có tường, mồi độc, cổng, rắn khác, hoặc thân rắn chưa nằm đúng thứ tự trên chu trình.

### Nếu thầy hỏi

- **Hỏi:** Vì sao BFS mà không phải DFS?
  - **Đáp:** BFS duyệt theo lớp, nên lần đầu gặp mồi chính là đường ngắn nhất. DFS tìm ra một đường nhưng không bảo đảm ngắn nhất.
- **Hỏi:** Bot mất bao lâu mỗi tick?
  - **Đáp:** BFS khoảng 0,2–0,4 ms mỗi tick, đo khi chạy ván mô phỏng. Một tick ở tốc độ Bình thường dài 150 ms.

---

## Slide 7 – Bài toán 4: Chơi qua LAN

**Ý cần nói:**

- Chỉ máy chủ chạy engine.
- Một luồng nền đọc mạng rồi đẩy thông điệp vào hàng đợi có `lock`. Timer trên luồng giao diện lấy ra xử lý.
- Ping mỗi giây; 5 giây không nhận được gì thì coi là mất kết nối.
- Máy khách đệm vài gói rồi phát đều nhịp.

### Code đưa lên slide

```csharp
string? line = _reader.ReadLine();          // luồng nền: chờ ở đây
var message = LanMessage.FromJson(line);
lock (_inboxSync) { _inbox.Enqueue(message); }   // producer
// ...
lock (_inboxSync) { /* lấy hết */ _inbox.Clear(); } // consumer: Timer
```

### Code đầy đủ

Trích `Network/LineConnection.cs` dòng 43 (tạo luồng đọc trong constructor):

```csharp
_readThread = new Thread(ReadLoop) { IsBackground = true, Name = $"LAN đọc {RemoteEndPoint}" };
```

Trích `Network/LineConnection.cs` dòng 175–220:

```csharp
// Producer: chạy trên luồng nền, đọc từng dòng và đẩy vào hàng đợi.
private void ReadLoop()
{
    try
    {
        while (!_closed)
        {
            string? line = _reader.ReadLine();
            if (line is null)
            {
                break; // Bên kia đã đóng kết nối.
            }

            Interlocked.Add(ref _bytesReceived, Encoding.UTF8.GetByteCount(line) + 1);
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            LanMessage message;
            try
            {
                message = LanMessage.FromJson(line);
            }
            catch (JsonException)
            {
                Interlocked.Increment(ref _badLines);
                continue;
            }

            lock (_inboxSync)
            {
                _inbox.Enqueue(message);
                Monitor.PulseAll(_inboxSync);
            }
        }
    }
    catch (Exception ex) when (ex is IOException or ObjectDisposedException or SocketException)
    {
        // Mạng lỗi hoặc đã Close(): coi như mất kết nối.
    }
    finally
    {
        Close();
    }
}
```

Trích `Network/LineConnection.cs` dòng 116–124:

```csharp
public List<LanMessage> ReceiveAll()
{
    lock (_inboxSync)
    {
        var messages = new List<LanMessage>(_inbox);
        _inbox.Clear();
        return messages;
    }
}
```

Trích `Network/LanSession.cs` dòng 18–21 và 85–101:

```csharp
public const int PingIntervalMs = 1000;
// ...
public const int TimeoutMs = 5000;
// ... trong Poll(long nowMs), gọi trên luồng giao diện
if (!Connection.IsConnected)
{
    Disconnect("Mất kết nối với máy bên kia.");
    return;
}

if (nowMs - _lastReceivedMs > TimeoutMs)
{
    Disconnect($"Không nhận được dữ liệu từ máy bên kia trong {TimeoutMs / 1000} giây, "
        + "coi như mất kết nối.");
    return;
}

if (nowMs - _lastPingMs >= PingIntervalMs)
{
    _lastPingMs = nowMs;
    Connection.Send(LanMessage.Ping(nowMs));
}
```

Trích `Network/SnapshotBuffer.cs` dòng 26–36:

```csharp
/// <summary>Độ đệm nhỏ nhất (số gói chờ sẵn trước khi phát).</summary>
public const int MinTarget = 1;

/// <summary>Độ đệm lớn nhất: trễ thêm tối đa chừng ấy tick.</summary>
public const int MaxTarget = 4;

/// <summary>Đang đuổi kịp máy chủ thì mỗi gói chỉ giữ chừng này phần trăm interval.</summary>
public const int CatchUpPercent = 75;

/// <summary>Chạy êm chừng này ms liên tục thì giảm độ đệm một nấc.</summary>
public const int CalmMs = 5_000;
```

### Giải thích

1. **Máy chủ là nguồn sự thật.** Chỉ máy chủ có `GameEngine` chạy `Tick()`. Rắn của khách là một `NetworkController`, tức một `IController` khác; engine không biết đó là người ở máy khác. Mỗi tick máy chủ gửi một `GameSnapshot` (trạng thái ván dạng JSON, một dòng). Máy khách chỉ dựng lại để vẽ.
2. **Luồng nền** (`Thread`, `IsBackground = true`) chạy `ReadLoop`:
   - `ReadLine()` chặn cho tới khi có dữ liệu. Vì nó chạy trên luồng riêng, giao diện không bị đơ.
   - `IsBackground = true` để khi đóng game, luồng này tự kết thúc theo chương trình.
3. **Producer–consumer** (chương 8):
   - Luồng nền là producer: `Enqueue` trong `lock`.
   - Timer trên luồng giao diện là consumer: `ReceiveAll` lấy hết trong `lock`.

   Hai bên dùng chung `_inboxSync`, nên không bao giờ cùng lúc sửa `Queue`. Luồng nền **không chạm vào control nào**, nên không có lỗi cross-thread. `Monitor.PulseAll` đánh thức ai đang chờ trong `Receive(timeoutMs)`, hàm dùng `Monitor.Wait`.
4. **Đếm byte bằng `Interlocked.Add`** để cộng an toàn giữa hai luồng mà không cần `lock`. Cờ `_closed` khai báo `volatile` để luồng nền thấy ngay khi luồng khác đóng kết nối.
5. **Dừng luồng đọc bằng cách đóng socket** (`Close()`), không dùng `Thread.Abort`, vì .NET 10 báo `PlatformNotSupportedException`.
6. **Phát hiện mất kết nối:**
   - Rút dây mạng hay tắt Wi-Fi thì TCP không báo ngay.
   - Vì vậy hai máy gửi Ping cho nhau mỗi 1.000 ms. Quá 5.000 ms không nhận được gì thì coi là mất kết nối.
   - Ping và Pong còn dùng để đo độ trễ hiện trên HUD.
7. **`SnapshotBuffer` chống giật:**
   - Gói tới không đều thì giữ sẵn 1–4 gói, rồi nhả ra mỗi gói cách nhau đúng một tick.
   - Mạng khựng thì tăng độ đệm.
   - Chạy êm liên tục 5 giây thì giảm độ đệm lại.
   - Gói dồn nhiều quá thì phát nhanh hơn, mỗi gói chỉ giữ 75% interval, cho tới khi đuổi kịp máy chủ.

### Nếu thầy hỏi

- **Hỏi:** Sao không cho luồng nền gọi thẳng `Invalidate()`?
  - **Đáp:** Control WinForms chỉ được sửa trên luồng đã tạo ra nó. Gọi từ luồng khác sẽ lỗi cross-thread. Nhóm cho luồng nền chỉ đẩy dữ liệu vào hàng đợi; việc vẽ để Timer làm.
- **Hỏi:** Sao dùng TCP mà không dùng UDP?
  - **Đáp:** TCP bảo đảm gói tới đủ và đúng thứ tự, nên mỗi dòng JSON là một thông điệp trọn vẹn. Trò chơi chỉ hai máy trong mạng LAN, độ trễ của TCP đủ nhỏ. Phần giật do Wi-Fi đã có `SnapshotBuffer` xử lý.

---

## Slide 8 – Bằng chứng: kiểm thử và mô phỏng

**Ý cần nói:**

- 536 ca test xUnit chạy không cần mở cửa sổ.
- `ScriptedController` dựng đúng tình huống cần thử.
- Một bộ test ghép thử mọi cách trộn chế độ, kiểm tra các điều luôn phải đúng sau mỗi tick.
- Độ khó của boss được chỉnh bằng mô phỏng.

### Code đưa lên slide

```csharp
var a = game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5));
var b = game.AddSnake(1, Direction.Left,  null, new(4, 5), new(5, 5));
game.Tick();
Assert.False(a.IsAlive);  Assert.False(b.IsAlive);   // đổi chỗ đầu: cả hai chết
```

### Code đầy đủ

Trích `SnakeGame.Tests/TestHelpers.cs` dòng 7–28:

```csharp
internal sealed class ScriptedController : IController
{
    private readonly Queue<Direction?> _moves;

    public ScriptedController(params Direction?[] moves)
    {
        _moves = new Queue<Direction?>(moves);
    }

    public Direction? GetDirection(GameEngine game, Snake snake) =>
        _moves.Count > 0 ? _moves.Dequeue() : null;
}

internal static class TestHelpers
{
    public static GameEngine CreateEngine(int width = 10, int height = 10, params IGameRule[] rules)
    {
        var settings = new GameSettings { Width = width, Height = height, FoodCount = 0 };
        settings.Rules.AddRange(rules);
        return new GameEngine(settings, new Random(1));
    }
```

Trích `SnakeGame.Tests/MultiSnakeTests.cs` dòng 25–39:

```csharp
[Fact]
public void Tick_HaiRanDoiChoDauChoNhau_CaHaiChetViDamDau()
{
    var game = TestHelpers.CreateEngine();
    var a = game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5));
    var b = game.AddSnake(1, Direction.Left, null, new(4, 5), new(5, 5));
    var kieuVaCham = new List<CollisionType>();
    game.Rules.Add(new GhiVaCham(kieuVaCham));

    game.Tick();

    Assert.False(a.IsAlive);
    Assert.False(b.IsAlive);
    Assert.Equal(new[] { CollisionType.HeadOn, CollisionType.HeadOn }, kieuVaCham);
}
```

Trích `SnakeGame.Tests/CombinationTests.cs` dòng 24–58:

```csharp
// Mọi tập chế độ không chứa cặp xung đột, kể cả tập rỗng (chơi Cổ điển).
public static IEnumerable<object[]> ModeSets()
{
    var all = ModeCatalog.All.Select(m => m.Mode).ToArray();
    for (int mask = 0; mask < 1 << all.Length; mask++)
    {
        var set = all.Where((_, i) => (mask & (1 << i)) != 0).ToArray();
        if (set.All(a => set.All(b => a == b || !ModeCatalog.Conflicts(a, b))))
        {
            yield return new object[] { set };
        }
    }
}

[Fact]
public void ModeSets_DungSoCachTronBatDuocTrenMan()
{
    Assert.Equal(3 * 16 + 4, ModeSets().Count());
}

[Theory]
[MemberData(nameof(ModeSets))]
public void MoiToHop_ChayDenHetVanMaKhongLoiVaSnapshotKhongMatGi(GameMode[] modes)
{
    int seed = 1;
    foreach (int players in new[] { 1, 2, 4 })
    {
        foreach (var map in new[] { MapSize.Small, MapSize.Medium })
        {
            var game = CreateGame(modes, map, players, seed++);
            RunAndCheck(game, $"{ModeCatalog.Describe(modes)}, {players} rắn, bàn {map}");
        }
    }
}
```

Trích `SnakeGame.Tests/CombinationTests.cs` dòng 140–163 (đã lược):

```csharp
private static void CheckSnake(GameEngine game, Snake snake, bool mayOverlap, string where)
{
    Assert.True(snake.Length >= 1, $"{where}: rắn {snake.Id} không còn đốt nào");
    Assert.True(snake.Body.All(game.Grid.Contains), $"{where}: rắn {snake.Id} có đốt ra ngoài bàn");
    // ...
}

// Đi đúng đường của LAN: snapshot → JSON → máy khách dựng engine chỉ để vẽ
// → snapshot lại phải y hệt.
private static void CheckSnapshotRoundTrip(GameEngine game, string where)
{
    string json = game.CreateSnapshot().ToJson();
    var snapshot = GameSnapshot.FromJson(json);
    // ... tạo engine "view" như máy khách
    view.ApplySnapshot(snapshot);

    Assert.True(json == view.CreateSnapshot().ToJson(), $"{where}: snapshot dựng lại khác bản gốc");
}
```

Trích `Core/Bosses/RockFallAttack.cs` dòng 33 và 83–90 (nhắm trước, chọn bằng mô phỏng):

```csharp
public double Lead { get; init; } = 0.7;
// ...
public Point AimPoint(GameEngine game, Snake snake)
{
    ArgumentNullException.ThrowIfNull(game);
    ArgumentNullException.ThrowIfNull(snake);

    int steps = (int)Math.Round(Lead * BossAttackSafety.WarningTicks(game, this));
    return BossAttackSafety.Ahead(game, snake, steps);
}
```

### Giải thích

1. **`ScriptedController` là một `IController` giả.** Nó trả lần lượt các hướng cho sẵn, hết thì trả `null` để giữ hướng cũ. Nhờ đó test điều khiển rắn chính xác từng tick. Đây là lợi ích trực tiếp của việc tách interface ở slide 3.
2. **`CreateEngine` tạo bàn 10 × 10:** không tự sinh mồi (`FoodCount = 0`), dùng `new Random(1)` cố định, nên test chạy lần nào cũng ra một kết quả.
3. **Test đổi chỗ đầu đặt hai rắn sát nhau, đầu đối đầu:** A ở (3,5) đi phải, B ở (4,5) đi trái. Sau một `Tick()`:
   - cả hai phải chết;
   - kiểu va chạm ghi được phải là `HeadOn`;
   - `GhiVaCham` là một rule giả, chỉ ghi lại các va chạm engine báo.
4. **`ModeSets` sinh mọi tập con của 7 chế độ bằng bitmask:** từ `0` tới `2^7 − 1`, bit thứ i bật nghĩa là chọn chế độ thứ i. Sau đó bỏ các tập có cặp xung đột, còn đúng 52 tập.
5. **`[Theory]` cùng `[MemberData]` chạy một test cho mỗi tập:**
   - Mỗi tập chạy với 1, 2 và 4 rắn bot, trên bàn Nhỏ và bàn Vừa, tối đa 1.000 tick.
   - Sau mỗi tick kiểm tra các bất biến: rắn không ra ngoài bàn, mồi không nằm trên thân, tối đa một mồi đặc biệt…
   - Cứ 25 tick lại chuyển trạng thái qua JSON rồi dựng lại như máy khách LAN, và so sánh phải giống hệt.
6. **Mô phỏng chỉnh độ khó boss:**
   - Đá ban đầu nhắm đúng chỗ đầu rắn, nên gần như không trúng, vì rắn không đứng yên.
   - `Lead = 0,7` nghĩa là đá rơi quanh chỗ đầu rắn sẽ tới sau 70% thời gian báo trước.
   - Nhóm chạy 200 ván bằng bot, so mỗi giá trị `Lead`, rồi chọn 0,7. Kết quả: rắn không né bị trúng nhiều hơn khoảng 2,5 lần, còn bot biết né vẫn thắng 98–100%.

   Chạy được hàng nghìn ván trong vài giây là nhờ Core tách khỏi giao diện.

### Nếu thầy hỏi

- **Hỏi:** Chạy test thế nào?
  - **Đáp:** `dotnet test game/SnakeGame.sln`, hoặc Test Explorer trong Visual Studio. Kết quả hiện tại là 535 ca qua, 1 ca bỏ qua. Ca bỏ qua là ca lấy số liệu báo cáo, chỉ chạy khi cần.
- **Hỏi:** Vì sao test truy cập được lớp `internal`?
  - **Đáp:** Project test tên `SnakeGame.Tests`, được project game cho phép thấy phần `internal` (InternalsVisibleTo).
