# Giải thích toàn bộ code game Rắn săn mồi

Tài liệu này giải thích từng file trong project `game/SnakeGame`, theo bản `v1.0`: 86 file C#, khoảng 13.000 dòng. Mục đích là để mỗi thành viên hiểu cả những phần mình không viết, và trả lời được khi thầy mở một file bất kỳ ra hỏi.

**Cách đọc:**

- Mỗi phần ứng với một thư mục.
- Mỗi mục `TênFile.cs` gồm **Vai trò**, **Thành phần chính**, đoạn code quan trọng trích nguyên văn (có số dòng để mở đúng chỗ trong Visual Studio bằng Ctrl+G), **Liên kết** với các lớp khác, và **Kiến thức môn học** nếu có.
- Cuối mỗi phần có câu hỏi vấn đáp thường gặp.
- Trong đoạn code trích, dòng `// ...` là phần đã lược. Dòng quá dài được ngắt xuống dòng, nội dung giữ nguyên.
- Code đi kèm từng slide nằm ở tài liệu riêng: `CODE_SLIDE.md` (bản Word `CodeSlide_IT008_RanSanMoi.docx`).

## Tổng quan cấu trúc

Project chia bốn tầng. Mũi tên phụ thuộc chỉ đi một chiều: tầng trên biết tầng dưới, tầng dưới không biết tầng trên.

| Thư mục | Nội dung | Số file | Người phụ trách chính |
|---|---|---|---|
| `Core/` | `GameEngine`, `Snake`, `Point`, va chạm, cài đặt, snapshot | 14 | Đạt |
| `Core/Modes/` | `IGameRule`, 6 chế độ, `ModeCatalog` | 8 | Đạt |
| `Core/Foods/` | Mồi, sinh mồi, hiệu ứng có thời hạn | 12 | Phước |
| `Core/Bosses/` | Boss, đòn đánh, đạn | 7 | Đạt (khung), Phước (đòn) |
| `AI/` | `AiController`, `GreedyBot`, `BfsBot`, `HamiltonBot` | 4 | Doanh, Đạt |
| `Network/` | Kết nối TCP, phiên máy chủ và máy khách, bộ đệm snapshot | 7 | Phước |
| `UI/` | Các form, `BoardControl`, âm thanh, giao diện retro | 33 | Đức, Doanh, Phước, Đạt |
| (gốc) | `Program.cs`: điểm vào chương trình | 1 | |

**Một ván chơi chạy như sau:**

1. `MainMenuForm` mở `ModeSelectForm`. Người chơi chọn cỡ bàn, tốc độ và chế độ; kết quả là một `GameSettings`.
2. `GameForm` tạo `GameEngine`, thêm rắn kèm `IController` (bàn phím hoặc bot), rồi bật `Timer`.
3. Mỗi lần Timer chạy, form gọi `engine.Tick()`, rồi gọi `Invalidate()` để `BoardControl` vẽ lại trong `OnPaint`.
4. Engine báo `FoodEaten`, `SnakeDied`, `GameOver` bằng event. Form nghe các event này để phát âm thanh và đổi nhạc.
5. Hết ván, `GameForm` đóng với `DialogResult.OK`. `MainMenuForm` mở `GameOverForm` (một người) hoặc `MultiplayerGameOverForm`.

## Phần 1 – Lõi game (Core)

Thư mục `Core` chứa toàn bộ luật chơi. Không file nào trong `Core` dùng `System.Windows.Forms` hay `System.Drawing`. Vì vậy lõi game chạy được cả khi không có giao diện: test, mô phỏng bằng bot, máy chủ LAN đều dùng chung một `GameEngine`.

Cách lõi game nói chuyện với giao diện rất đơn giản. `GameForm` có một `Timer`; mỗi lần Timer chạy, form gọi `_engine.Tick()`, rồi vẽ lại bàn theo `Snakes`, `Foods`, `Walls`, rồi gán lại `Timer.Interval` theo `engine.Interval`. Chiều ngược lại, lõi game không gọi thẳng giao diện. Nó báo lại bằng event: `ScoreChanged`, `FoodEaten`, `SnakeDied`, `GameOver`. Các chế độ chơi nằm trong `Core/Modes`, mỗi chế độ là một lớp cài interface `IGameRule` và "cắm" vào các điểm móc của `Tick()`.

### GameEngine.cs (722 dòng)

**Vai trò:** Lớp quan trọng nhất của game. Giữ trạng thái một ván (rắn, mồi, tường, chế độ) và chạy luật chơi qua hàm `Tick()`: mỗi lần gọi là rắn đi một ô.

**Thành phần chính:**

- `GameEngine(GameSettings settings, Random random)`: constructor. Nhận cài đặt và nguồn số ngẫu nhiên. Tạo `Grid`, chép danh sách rule từ `settings.Rules`, đặt `Interval` ban đầu.
- `Settings`, `Random`, `Grid`: cài đặt ván, nguồn ngẫu nhiên duy nhất, bàn chơi.
- `Snakes`: tất cả rắn, kể cả rắn đã chết. Kiểu `IReadOnlyList<Snake>` nên bên ngoài chỉ đọc được; danh sách thật là `_snakes` (private).
- `Foods`: các mồi đang có trên bàn (`List<Food>`).
- `Walls`: tập ô tường trong bàn (`HashSet<Point>`). Chế độ Mọc tường thêm ô vào đây. Cạnh bàn không nằm trong tập này.
- `Rules`: các chế độ đang bật (`List<IGameRule>`), gọi theo đúng thứ tự trong danh sách.
- `IsCooperative`: ván chơi chung, đúng khi có rule nào bật `IsCooperative` (dùng LINQ `Rules.Any(...)`).
- `State`: trạng thái ván (`Playing`, `Paused`, `GameOver`). Chỉ engine được đổi (`private set`).
- `TickCount`: số tick đã chạy. Hiệu ứng có thời hạn tính theo tick, không theo đồng hồ.
- `Interval`: khoảng cách hiện tại giữa hai tick (ms). `GameForm` gán giá trị này cho Timer sau mỗi tick.
- `FoodsEaten`: tổng số mồi mọi rắn đã ăn trong ván, dùng để tăng tốc.
- `GameOverDelayMs`, `IsEnding`: hoãn hết ván một khoảng ms để giao diện kịp cho rắn chết nhấp nháy.
- `AddSnake(IController? controller, int length = 3)`: thêm rắn ở vị trí xuất phát mặc định (lấy từ `GetSpawn`). Có bản nạp chồng `AddSnake(Snake snake)` để test tự đặt rắn.
- `Start()`: gọi `OnStart` của mọi rule rồi sinh mồi. Chỉ chạy một lần (cờ `_started`). Không gọi thì `Tick()` đầu tiên tự gọi.
- `Pause()`, `Resume()`, `TogglePause()`: tạm dừng và chơi tiếp.
- `Tick()`: chạy một bước của ván (giải thích kỹ bên dưới).
- `IsRuleObstacle(Point)`: hỏi các rule xem ô có bị chặn không (ví dụ ô của boss).
- `FoodAt(Point)`: mồi ở ô đó, hoặc `null`.
- `AddScore(Snake, int)`: cộng điểm rồi phát `ScoreChanged`.
- `KillSnake(Snake)`: cho rắn chết, tính lại tốc độ, phát `SnakeDied`. Rắn đã chết thì không làm gì, nên mỗi rắn chỉ báo chết một lần.
- `EndGame(Snake? winner = null)`: kết thúc ván ngay, phát `GameOver`. Rule có thể gọi (ví dụ hạ được boss).
- `AddEffect(Snake, TimedEffect)`, `RemoveEffect(...)`: gắn và gỡ hiệu ứng có thời hạn. Rắn đã có hiệu ứng cùng loại thì chỉ làm mới thời hạn, không cộng dồn.
- `IsFrozen(Snake)`: rắn có hiệu ứng nào `Freezes = true` không (bị đóng băng).
- `GetScoreMultiplier(Snake)`: hệ số nhân điểm, bằng tích `ScoreMultiplier` của các hiệu ứng đang có.
- `MinTickInterval = 20`: Interval nhỏ nhất engine cho phép.
- Hàm private: `UpdateEffects`, `UpdateFoods`, `WrapEdge`, `HandleCollision`, `FindBodyCollision`, `BodyAfterMoveContains`, `CheckGameOver`, `Finish`, `AllHumansDead`, `RefillFoods`, `UpdateInterval`, `RecalculateInterval`, `GetSpawn`.

**Luồng `Tick()` từng bước (dòng 164–352):**

| Bước | Dòng | Việc làm |
|---|---|---|
| 0 | 166–178 | Không ở `Playing` thì thoát. Gọi `Start()`, tăng `TickCount`. Chia rắn còn sống thành `frozen` (đóng băng) và `moving` (sẽ đi). |
| 1 | 190–207 | Hỏi controller của từng rắn. Bỏ lệnh quay đầu 180°. Tính `NextHead` (ô đầu sắp tới). |
| 2 | 209–234 | Đầu ra ngoài bàn: hỏi `WrapEdge` trước (Không viền, Thư giãn cho đi xuyên). Không ai cho xuyên thì là va chạm `Wall`. |
| 2b | 236–247 | Đầu đi vào ô trong `Walls`: va chạm `Obstacle`. |
| 2c | 249–259 | Đầu đi vào ô rule chặn (ô boss): va chạm `RuleObstacle`. |
| 3 | 261–273 | Ghi lại rắn nào sắp ăn mồi (từ điển `eaten`). Hàm cục bộ `KeepsTail` cho biết đuôi rắn có đứng yên không. |
| 4 | 275–291 | Va chạm thân và đầu: tìm hết rồi mới xử lý (hai pha). |
| 5 | 293–313 | Rắn còn sống thì mọc dài (nếu ăn) và di chuyển (`MoveTo`). |
| – | 317 | `UpdateEffects()`: gọi `OnTick` của hiệu ứng, trừ thời hạn, gỡ hiệu ứng hết hạn. |
| 6 | 319–339 | Ăn mồi: bỏ mồi khỏi bàn, cộng điểm, tăng tốc, áp tác dụng mồi, phát `FoodEaten`, gọi `OnFoodEaten` của rule. |
| – | 341–347 | `UpdateFoods()` (mồi hết hạn biến mất), `RefillFoods()` (sinh bù mồi), rồi `OnTick` của mọi rule. |
| 7 | 351 | `CheckGameOver()`: xét hết ván. |

Trích `Core/GameEngine.cs` dòng 190–207:

```csharp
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
```

- Mỗi rắn còn sống được hỏi controller đúng một lần. Controller có thể là bàn phím, bot hay máy khác qua LAN; engine không cần biết là loại nào.
- `?.` nghĩa là rắn không có controller (`null`) thì `wanted` là `null`, rắn cứ đi thẳng.
- Rắn bị đóng băng vẫn được hỏi controller (comment ghi: hỏi đúng một lần mỗi tick), nhưng lệnh bị bỏ. `NextHead = Head` nghĩa là đứng yên.
- `wanted is Direction direction` vừa kiểm tra khác `null` vừa lấy giá trị (pattern matching).
- Hướng ngược 180° so với hướng hiện tại bị bỏ qua, nên rắn không tự cắn cổ mình.
- Chưa dời rắn ở bước này. Chỉ tính `NextHead`. Rắn chỉ thật sự đi ở bước 5.

**Bước 2 – đụng cạnh bàn và `WrapEdge`.** Nếu `NextHead` nằm ngoài bàn, engine gọi `WrapEdge` (dòng 482–493). Hàm này hỏi các rule theo thứ tự. Rule đầu tiên trả về khác `null` sẽ quyết định. Nếu ô trả về nằm trong bàn thì rắn đi xuyên sang đó, **không tính là va chạm**, nên khiên không bị vỡ. Nếu ô trả về nằm ngoài bàn (như `ClassicRule` trả về chính ô đó) thì cạnh là tường. Khi cạnh là tường, engine gọi `HandleCollision` với `CollisionType.Wall`. Sau đó nếu rắn vẫn sống mà đầu vẫn ở ngoài bàn thì cũng cho chết (dòng 226–230).

Sau mỗi bước 2, 2b, 2c, engine bỏ rắn đã chết khỏi `moving` và gọi hàm cục bộ `MoveStoppedToFrozen()`. Lý do: hiệu ứng khiên đỡ va chạm bằng cách đặt `NextHead = Head`. Rắn đó đứng yên ở tick này nên được chuyển sang nhóm đứng yên, và vẫn là chướng ngại cho rắn khác.

Trích `Core/GameEngine.cs` dòng 275–291:

```csharp
// 4. Va chạm thân và đầu. Tìm hết trước rồi mới xử lý,
//    để mọi rắn được xét như di chuyển cùng lúc.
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
```

- Đây là ý "hai pha". Pha 1: vòng `foreach` đầu chỉ **tìm** va chạm của mọi rắn và ghi vào danh sách `collisions`. Pha 2: vòng sau mới **xử lý** (có thể giết rắn).
- Nếu vừa tìm vừa giết, rắn xét trước chết rồi thì rắn xét sau sẽ không còn đâm vào nó. Kết quả phụ thuộc thứ tự rắn trong danh sách, không công bằng. Hai pha làm mọi rắn được xét như di chuyển cùng lúc.
- `obstacles` gồm rắn đang đi và rắn đứng yên. Rắn đứng yên giữ nguyên cả đuôi.
- `collisions` là danh sách tuple có tên (`Snake`, `Collision`); vòng sau tách tuple bằng `var (snake, collision)`.
- `KeepsTail` được truyền như một hàm (`Func<Snake, bool>`). Rắn đứng yên, còn đốt chờ mọc, hoặc sắp ăn mồi có `Growth > 0` thì đuôi không dời đi.

`FindBodyCollision` (dòng 518–551) xét theo thứ tự:

- `HeadOn`: hai đầu cùng vào một ô, hoặc hai rắn đổi chỗ đầu cho nhau (`other.NextHead == snake.Head && head == other.Head`). Rắn đứng yên không tính đối đầu.
- `Self`: đầu mới nằm trong thân mình **sau khi di chuyển**.
- `OtherBody`: đầu mới nằm trong thân rắn khác sau khi di chuyển.

`BodyAfterMoveContains` (dòng 555–567) chỉ xét `Length - 1` đốt đầu nếu đuôi dời đi, xét đủ `Length` đốt nếu đuôi đứng yên. Nhờ vậy đi vào ô đuôi cũ ở tick không ăn mồi là hợp lệ, vì lúc đó đuôi đã dời đi.

Trích `Core/GameEngine.cs` dòng 495–515:

```csharp
// Hỏi hiệu ứng của rắn trước (khiên, bóng ma…), rồi tới các rule theo thứ tự;
// không ai nhận xử lý thì rắn chết.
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

- Mọi loại va chạm (tường, tường trong bàn, ô boss, thân, đối đầu) đều đi qua một hàm này.
- Hỏi hiệu ứng của rắn trước. Ví dụ khiên trả `true` là đã đỡ, dừng luôn.
- Không hiệu ứng nào nhận thì hỏi các rule theo thứ tự. Rule nào trả `true` là đã tự xử lý, các rule sau không được hỏi.
- Không ai nhận thì mặc định rắn chết (`KillSnake`).
- `ToList()` tạo bản sao danh sách hiệu ứng, vì hiệu ứng có thể tự gỡ mình trong lúc duyệt.

**Bước 5 và 6 – di chuyển và ăn mồi.** Ở bước 5 (dòng 294–313), rắn đứng yên vì khiên vừa đỡ thì bị bỏ khỏi `eaten`, không được ăn mồi định ăn. Rắn ăn mồi thì gọi `snake.Grow(food.Growth)` rồi `snake.MoveTo(snake.NextHead)`. Ở bước 6 (dòng 320–339), với từng cặp (rắn, mồi):

- `Foods.Remove(food)` trả `false` thì bỏ qua (mồi đã bị lấy).
- `food.Points != 0` thì `AddScore(snake, food.Points * GetScoreMultiplier(snake))`.
- `UpdateInterval()`: tăng `FoodsEaten` và tính lại tốc độ.
- `food.Effect?.Apply(this, snake, food)`: tác dụng của mồi đặc biệt (phần `Core/Foods`).
- Phát event `FoodEaten`, rồi gọi `rule.OnFoodEaten` của từng rule.

Comment dòng 319 giải thích vì sao không lo hai rắn cùng ăn một mồi: hai đầu cùng vào một ô thì đã bị bắt là `HeadOn` ở bước 4.

**Các event:** engine khai báo bốn event kiểu `EventHandler<T>` (dòng 29–42). Mỗi event có một hàm `protected virtual void OnXxx(...)` (dòng 400–406) gọi `Xxx?.Invoke(this, e)`. Dấu `?.` để không lỗi khi chưa ai đăng ký. `SnakeDied` phát giữa tick, trước `GameOver`. Comment dặn giao diện chỉ phát âm thanh, hiệu ứng trong handler, không sửa ván.

**Sinh mồi:** engine không tự chọn ô. `RefillFoods()` (dòng 648) chỉ một dòng: `FoodSpawner.Refill(this, Settings.FoodCount)`. `FoodSpawner` (phần `Core/Foods`) sinh thêm mồi tới khi đủ `FoodCount`, chọn từ danh sách ô trống. `RefillFoods()` được gọi trong `Start()` và cuối mỗi tick.

**Tốc độ (Interval):** `RecalculateInterval()` (dòng 684–702) tính:

- `Settings.GetInterval(FoodsEaten)`: mức tăng tốc theo số mồi cả ván đã ăn (xem `GameSettings.cs`).
- Nhân với tích `SpeedMultiplier` của mọi hiệu ứng trên các rắn **còn sống** (ví dụ mồi sét làm nhanh, mồi băng làm chậm).
- Làm tròn, không nhỏ hơn `MinTickInterval = 20`.

Hàm này được gọi khi ăn mồi, khi thêm/gỡ hiệu ứng, và khi rắn chết (hiệu ứng của rắn chết không còn ảnh hưởng tốc độ).

**Random qua constructor:** engine không tự `new Random()`. Constructor nhận `Random random` và kiểm tra khác `null`. Comment dòng 16 ghi rõ: test truyền `new Random(seed)` để kết quả luôn giống nhau. `GameForm` truyền `new Random()`. Rule (Mọc tường, Mồi độc, Cổng) cũng rút số từ `game.Random`, nên cả ván lặp lại được theo seed.

**Kết thúc ván:** `CheckGameOver()` (dòng 569–609) xét theo thứ tự:

- Không còn rắn nào sống: hết ván, không ai thắng.
- Ván chơi chung (`IsCooperative`, ví dụ đánh boss): chỉ hết khi mọi người chơi (không tính bot) đều chết, không ai thắng. Thắng chỉ khi rule tự gọi `EndGame`.
- Nhiều rắn mà chỉ còn một con sống: con đó thắng.
- Mọi người chơi đã chết, chỉ còn bot: bot điểm cao nhất thắng.

`Finish()` (dòng 612–622) hết ván ngay nếu `GameOverDelayMs <= 0`. Nếu không, chốt người thắng vào `_pendingWinner` và hẹn tick kết thúc `_endAtTick = TickCount + max(1, ceil(GameOverDelayMs / Interval))`. Trong thời gian chờ, ván vẫn chạy. `AllHumansDead()` coi `PlayerKind.Arrows` và `PlayerKind.Wasd` là người chơi.

**Vị trí xuất phát:** `GetSpawn` (dòng 708–721) đặt mỗi rắn một hàng riêng theo `index % 4`: rắn 1 ở một phần ba phía trên đi sang phải, rắn 2 ở một phần ba phía dưới đi sang trái, rắn 3 sát cạnh trên, rắn 4 sát cạnh dưới. Ví dụ bàn 26 × 17, rắn dài 3: rắn 1 đầu ở (4, 5), rắn 2 đầu ở (21, 11).

**Liên kết:**

- Được gọi bởi: `GameForm` và `LanGameForm` (tạo engine, gọi `Tick()`, nghe event), `LanSession` (phần Network), bot trong `AI/` (đọc `Snakes`, `Foods`, `Walls`, `IsRuleObstacle`).
- Gọi tới: `IController.GetDirection`, các `IGameRule` (`OnStart`, `OnTick`, `OnFoodEaten`, `OnCollision`, `WrapEdge`, `IsObstacle`, `IsCooperative`), `TimedEffect` và `FoodSpawner` (phần `Core/Foods`), `GameSettings.GetInterval`.
- `GameEngine` là `partial class`, phần còn lại ở `GameEngine.Snapshot.cs`.

**Kiến thức môn học:** delegate và event (`EventHandler<T>`, `?.Invoke`), phương thức `protected virtual` theo mẫu `OnXxx` của .NET, `partial class`, nạp chồng phương thức (`AddSnake`), thuộc tính chỉ đọc và `private set`, `IReadOnlyList<T>`, `List<T>`, `Dictionary<K,V>`, `HashSet<T>`, LINQ (`Any`, `Concat`, `FirstOrDefault`, `OrderByDescending`), lambda và `Func<Snake, bool>`, hàm cục bộ (`MoveStoppedToFrozen`, `KeepsTail`), tuple có tên, pattern matching (`is Direction direction`, `is long endAt`), biểu thức `switch`, kiểu nullable (`long?`, `Snake?`).

### GameEngine.Snapshot.cs (146 dòng)

**Vai trò:** Nửa còn lại của `partial class GameEngine`. Chụp trạng thái ván thành `GameSnapshot` và áp snapshot vào engine. Dùng cho chơi LAN: máy chủ chạy ván, máy khách chỉ vẽ.

**Thành phần chính:**

- `CreateSnapshot()`: chuyển rắn, hiệu ứng, mồi, tường, boss thành các record dữ liệu thuần.
- `ApplySnapshot(GameSnapshot snapshot)`: thay toàn bộ trạng thái ván bằng snapshot. Báo `ArgumentException` nếu khác phiên bản hoặc khác kích thước bàn.
- `RestoreEffect(EffectSnapshot e)`: tạo lại hiệu ứng từ tên lớp (chuỗi), ví dụ `"ShieldEffect"`.
- `RestoreFoodEffect(FoodType type, Point position)`: lấy lại tác dụng của mồi đặc biệt từ `FoodFactory`, vì tác dụng là code, không gửi qua mạng được.

Trích `Core/GameEngine.Snapshot.cs` dòng 10–26:

```csharp
public GameSnapshot CreateSnapshot()
{
    var snakes = _snakes
        .Select(s => new SnakeSnapshot(
            s.Id, s.Body.ToArray(), s.Direction, s.IsAlive, s.Score, s.PendingGrowth,
            s.Effects.Select(e => new EffectSnapshot(
                e.GetType().Name, e.RemainingTicks, e.DurationTicks)).ToArray()))
        .ToArray();
    var foods = Foods
        .Select(f => new FoodSnapshot(
            f.Position, f.Type, f.Points, f.Growth, f.PairId, f.RemainingTicks))
        .ToArray();
    var walls = Walls.OrderBy(p => p.Y).ThenBy(p => p.X).ToArray();
    var boss = Rules.OfType<BossRule>().FirstOrDefault()?.CreateSnapshot();

    return new GameSnapshot(
        GameSnapshot.CurrentVersion, TickCount, State, Grid.Width, Grid.Height,
        Interval, FoodsEaten,
        snakes, foods, walls, boss);
}
```

- Dùng LINQ `Select` để biến mỗi `Snake` thành một `SnakeSnapshot`, mỗi `Food` thành một `FoodSnapshot`.
- Hiệu ứng chỉ lưu tên lớp (`e.GetType().Name`) và thời hạn.
- Tường được sắp theo hàng rồi cột, để hai lần chụp cùng trạng thái ra cùng một JSON.
- Boss nằm trong `BossRule` (phần `Core/Bosses`). `OfType<BossRule>()` lọc ra rule boss nếu có; không có thì `boss` là `null`.

Trích `Core/GameEngine.Snapshot.cs` dòng 123–138:

```csharp
private static TimedEffect RestoreEffect(EffectSnapshot e)
{
    TimedEffect effect = e.Type switch
    {
        nameof(LightningEffect) => new LightningEffect(e.DurationTicks),
        nameof(IceEffect) => new IceEffect(e.DurationTicks),
        nameof(FrozenEffect) => new FrozenEffect(e.DurationTicks),
        nameof(GhostEffect) => new GhostEffect(e.DurationTicks),
        nameof(ShieldEffect) => new ShieldEffect(),
        nameof(InvincibleEffect) => new InvincibleEffect(e.DurationTicks),
        _ => throw new ArgumentException(
            $"Snapshot có hiệu ứng lạ: {e.Type}.", nameof(e)),
    };
    effect.DurationTicks = e.DurationTicks;
    effect.RemainingTicks = e.RemainingTicks;
    return effect;
}
```

- Biểu thức `switch` trên chuỗi tên lớp. `nameof(...)` lấy tên lớp lúc biên dịch, đổi tên lớp thì trình biên dịch báo lỗi ngay.
- Tên lạ thì ném `ArgumentException`.
- Comment dòng 121–122 nhắc: thêm lớp hiệu ứng mới thì thêm một dòng ở đây, test `Snapshot_MoiLopHieuUng_DeuTaoLaiDuoc` sẽ báo nếu quên.

Một số chi tiết của `ApplySnapshot` (dòng 39–119):

- Giữ lại controller cũ theo `Snake.Id`, để máy khách vẫn điều khiển đúng rắn của mình.
- Dựng danh sách rắn mới xong mới thay `_snakes`. Snapshot lỗi (hiệu ứng lạ) sẽ ném lỗi trước khi làm hỏng ván đang có.
- Snapshot có boss mà engine chưa có `BossRule` thì thêm một `BossRule` vào `Rules`.
- Đặt `_started = true`, nên `Start()` sau đó không sinh mồi hay gọi `OnStart` nữa.
- Không phát event, không gọi `OnApplied` của hiệu ứng.

**Liên kết:** `GameSnapshot` và các record con (file `GameSnapshot.cs`); `BossRule` (phần `Core/Bosses`); `FoodFactory`, `FoodSpawner.IsRuleManaged` và các lớp hiệu ứng (phần `Core/Foods`); được phần Network gọi khi chơi LAN.

**Kiến thức môn học:** `partial class` (một lớp chia hai file), LINQ (`Select`, `OrderBy`, `ThenBy`, `OfType`, `FirstOrDefault`), biểu thức `switch`, `nameof`, ném ngoại lệ (`ArgumentException`), `Dictionary<int, IController?>`, object initializer (`new Snake(...) { Controller = ..., IsAlive = ... }`).

### Snake.cs (126 dòng)

**Vai trò:** Một con rắn trên bàn. Comment đầu file ghi rõ: lớp này chỉ giữ dữ liệu; di chuyển và va chạm do `GameEngine` quyết định.

**Thành phần chính:**

- `_body`: danh sách đốt, `_body[0]` là đầu, `_body[^1]` là đuôi.
- Hai constructor: `Snake(int id, IEnumerable<Point> body, Direction direction)` tạo từ danh sách đốt có sẵn; `Snake(int id, Point head, Direction direction, int length = 3)` tạo rắn thẳng hàng, gọi constructor kia qua `: this(...)`.
- `Id`: số thứ tự rắn trong ván (0 là người chơi 1).
- `Body`, `Head`, `Tail`, `Length`: thân (chỉ đọc), đầu, đuôi, độ dài.
- `Direction`: hướng đi. `internal set` nên chỉ code trong project (engine) được đổi.
- `NextHead`: ô đầu sẽ tới ở tick đang xử lý. Rule và hiệu ứng được sửa giá trị này (khiên đặt `NextHead = Head` để đứng yên).
- `IsAlive`, `Score`: còn sống không, điểm. Đều `internal set`. Muốn cộng điểm phải gọi `GameEngine.AddScore` để giao diện nhận được event.
- `PendingGrowth`: số đốt còn chờ mọc. Mỗi tick mọc một đốt.
- `Controller`: người hoặc máy điều khiển. Để `null` thì rắn đi thẳng.
- `Effects`, `GetEffect<T>()`, `HasEffect<T>()`: các hiệu ứng có thời hạn đang có, tìm hiệu ứng theo kiểu (generic có ràng buộc `where T : TimedEffect`).
- `Grow(int segments = 1)`: cộng vào `PendingGrowth`, không mọc ngay.
- `MoveTo(Point newHead)`: đi một bước.
- `TeleportHead(Point point)`: đặt đầu sang ô khác mà không dời các đốt khác (cổng dịch chuyển).
- `BuildStraightBody(...)`: dựng thân thẳng hàng, các đốt sau nằm theo hướng ngược với hướng đi.

Trích `Core/Snake.cs` dòng 91–102:

```csharp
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
```

- Thêm đầu mới vào vị trí 0 của danh sách.
- Nếu còn đốt chờ mọc thì giữ đuôi, giảm `PendingGrowth` đi 1. Rắn dài thêm một đốt.
- Nếu không thì bỏ đốt cuối. Độ dài giữ nguyên.
- Nhờ vậy ăn mồi `Growth = 3` thì rắn dài dần trong 3 tick, không nhảy dài ngay.

**Liên kết:** `GameEngine` tạo và di chuyển rắn; `PortalRule` gọi `TeleportHead`; `TimedEffect` (phần `Core/Foods`) được giữ trong `Effects`; giao diện và bot đọc `Body`, `Head`, `Effects`.

**Kiến thức môn học:** đóng gói (field `private`, thuộc tính chỉ đọc, `internal set`), `sealed class`, nạp chồng constructor và gọi nối `: this(...)`, tham số mặc định, generic method có ràng buộc (`where T : TimedEffect`), toán tử chỉ số từ cuối `^1`, kiểm tra tham số bằng `ArgumentNullException.ThrowIfNull`.

### Point.cs, Grid.cs, Direction.cs, GameState.cs (21 + 21 + 23 + 9 dòng)

**Vai trò:** Các kiểu dữ liệu nhỏ dùng khắp game: ô trên lưới, bàn chơi, hướng đi, trạng thái ván.

**Thành phần chính:**

- `Point(int X, int Y)` (`Point.cs`): một ô trên lưới, tính theo ô chứ không theo pixel. X tăng sang phải, Y tăng xuống dưới, (0, 0) ở góc trên bên trái. Hàm `Move(Direction)` trả về ô kế bên.
- Comment trong `Point.cs` lưu ý: trùng tên với `System.Drawing.Point` của WinForms; file giao diện cần cả hai thì thêm `using Point = SnakeGame.Core.Point;`.
- `Grid` (`Grid.cs`): bàn `Width` × `Height` ô. Constructor báo lỗi nếu cạnh ≤ 0. `Contains(Point)` cho biết ô có nằm trong bàn không.
- `Direction` (`Direction.cs`): enum `Up`, `Down`, `Left`, `Right`.
- `DirectionExtensions.Opposite()`: phương thức mở rộng, trả về hướng ngược lại. Engine dùng để chặn quay đầu 180°.
- `GameState` (`GameState.cs`): enum `Playing`, `Paused`, `GameOver`.

Trích `Core/Point.cs` dòng 10–21:

```csharp
public readonly record struct Point(int X, int Y)
{
    /// <summary>Ô kế bên theo hướng <paramref name="direction"/>.</summary>
    public Point Move(Direction direction) => direction switch
    {
        Direction.Up => new Point(X, Y - 1),
        Direction.Down => new Point(X, Y + 1),
        Direction.Left => new Point(X - 1, Y),
        Direction.Right => new Point(X + 1, Y),
        _ => throw new ArgumentOutOfRangeException(nameof(direction)),
    };
}
```

- `record struct`: kiểu giá trị, trình biên dịch tự sinh so sánh bằng theo giá trị. Vì vậy `a == b` đúng khi cùng X và Y, dùng được làm khoá trong `HashSet<Point>` (tập `Walls`).
- `readonly`: tạo xong không đổi được X, Y. `Move` không sửa ô cũ mà trả về ô mới.
- `Move` dùng biểu thức `switch`. Đi lên thì Y giảm 1 vì Y tăng xuống dưới.

**Liên kết:** `Point` và `Direction` dùng ở mọi lớp Core, AI, UI, Network. `Grid` do `GameEngine` tạo từ `Settings.Width/Height`. `BorderlessRule.Wrap` nhận `Grid`. `GameState` là kiểu của `GameEngine.State`.

**Kiến thức môn học:** `record struct` (kiểu giá trị, so sánh theo giá trị), `readonly`, enum, phương thức mở rộng (lớp `static`, tham số `this Direction`), biểu thức `switch`, ném `ArgumentOutOfRangeException`.

### Collision.cs (34 dòng)

**Vai trò:** Mô tả một va chạm: kiểu gì, ở ô nào, đâm vào rắn nào.

**Thành phần chính:**

- `CollisionType`: enum 6 kiểu va chạm:
  - `Wall`: đầu đi ra ngoài bàn.
  - `Self`: cắn vào thân mình.
  - `OtherBody`: đâm vào thân rắn khác.
  - `HeadOn`: hai đầu đâm nhau (cùng vào một ô, hoặc đổi chỗ cho nhau).
  - `Obstacle`: đâm vào ô tường trong bàn (`GameEngine.Walls`).
  - `RuleObstacle`: đâm vào ô một rule chặn (ví dụ ô boss).
- `Collision(CollisionType Type, Point Position, Snake? Other = null)`: `sealed record` một dòng (dòng 34). `Other` là rắn bị đâm vào, nếu có.

**Liên kết:** `GameEngine` tạo `Collision` ở bước 2, 2b, 2c, 4 của `Tick()` rồi đưa vào `HandleCollision`. `TimedEffect.OnCollision` (phần `Core/Foods`) và `IGameRule.OnCollision` nhận đối tượng này để quyết định.

**Kiến thức môn học:** enum, `record` khai báo bằng constructor chính (positional record), tham số mặc định, kiểu tham chiếu nullable (`Snake?`).

### GameEventArgs.cs (56 dòng)

**Vai trò:** Bốn lớp chứa dữ liệu gửi kèm bốn event của `GameEngine`.

**Thành phần chính:**

- `ScoreChangedEventArgs`: `Snake` và `Score` (điểm mới).
- `FoodEatenEventArgs`: `Snake` và `Food` vừa ăn.
- `SnakeDiedEventArgs`: `Snake` vừa chết.
- `GameOverEventArgs`: `Winner` (có thể `null`).
- Cả bốn lớp kế thừa `EventArgs`, thuộc tính chỉ có `get`, gán trong constructor.

Trích `Core/GameEngine.cs` dòng 400–406:

```csharp
protected virtual void OnScoreChanged(ScoreChangedEventArgs e) =>
    ScoreChanged?.Invoke(this, e);

protected virtual void OnFoodEaten(FoodEatenEventArgs e) => FoodEaten?.Invoke(this, e);

protected virtual void OnSnakeDied(SnakeDiedEventArgs e) => SnakeDied?.Invoke(this, e);

protected virtual void OnGameOver(GameOverEventArgs e) => GameOver?.Invoke(this, e);
```

- Đây là mẫu event chuẩn của .NET: event khai báo kiểu `EventHandler<XxxEventArgs>`, phát qua hàm `OnXxx`.
- `this` là người gửi (`sender`), `e` là dữ liệu.
- `?.Invoke` để không lỗi khi chưa có handler nào đăng ký.
- `protected virtual` để lớp con có thể ghi đè cách phát event.

**Liên kết:** `GameEngine` tạo các đối tượng này; `GameForm` đăng ký handler (`+=`) để phát âm thanh, cập nhật điểm, hiện màn hình hết ván.

**Kiến thức môn học:** kế thừa (`: EventArgs`), delegate và event, `EventHandler<T>`, mẫu `OnXxx` `protected virtual`.

### GameSettings.cs (206 dòng)

**Vai trò:** Các lựa chọn của một ván. Màn hình chọn chế độ tạo đối tượng này rồi truyền cho `GameEngine`.

**Thành phần chính:**

- `MapSize`: enum `Small` (15 × 10), `Medium` (26 × 17), `Large` (35 × 24). Comment ghi cạnh 26 chẵn để AI Khó dựng được chu trình Hamilton.
- `GameSpeed`: enum `Slow`, `Normal`, `Fast`.
- `AllowedFoodCounts = { 1, 3, 5, 7, 10 }`: các số mồi cùng lúc được phép chọn.
- `MaxPlayers = 4`: số rắn tối đa (engine có 4 vị trí xuất phát).
- `Width`, `Height`, `Interval`: mặc định 26, 17, 150 ms. Engine chỉ đọc ba giá trị này.
- `FoodCount`: số mồi luôn có trên bàn, mặc định 1. Bằng 0 thì không sinh mồi (dùng trong test).
- `Players`: danh sách `PlayerKind`. Setter gọi `ValidatePlayers`: phải có 1–4 người, giá trị enum hợp lệ, mỗi kiểu bàn phím (`Arrows`, `Wasd`) chỉ cho một rắn.
- `IsMultiplayer`: có từ hai rắn trở lên.
- `Map`, `Speed`: setter tự quy ra `Width/Height` và `Interval`.
- `SpeedUpEvery = 5`, `SpeedUpStep = 10`, `MinInterval = 50`: cứ ăn 5 mồi thì nhanh thêm 10 ms, không nhanh hơn 50 ms.
- `Rules`: các chế độ đang bật, engine gọi theo đúng thứ tự này.
- `SpecialFoodChance = 0.15`, `SpecialFoods`: xác suất ra mồi đặc biệt và các loại được phép (`Gold`, `Lightning`, `Ice`, `Shield`, `Ghost`).
- `SecondsToTicks(double seconds)`: đổi giây ra số tick theo `Interval` lúc đầu ván, làm tròn lên, ít nhất 1.
- `Create(MapSize, GameSpeed, int foodCount = 1)`: cách tạo nhanh từ lựa chọn ở menu.
- `GetMapDimensions(MapSize)`, `GetBaseInterval(GameSpeed)`: bảng tra cỡ bàn và tốc độ (200 / 150 / 100 ms).
- `GetInterval(int foodsEaten)`: Interval sau khi ăn bấy nhiêu mồi.

Trích `Core/GameSettings.cs` dòng 169–179:

```csharp
public int GetInterval(int foodsEaten)
{
    if (SpeedUpEvery <= 0 || SpeedUpStep <= 0 || foodsEaten <= 0)
    {
        return Interval;
    }

    int steps = foodsEaten / SpeedUpEvery;
    int interval = Interval - steps * SpeedUpStep;
    return Math.Max(interval, Math.Min(MinInterval, Interval));
}
```

- Tắt tăng tốc (một trong hai số ≤ 0) hoặc chưa ăn mồi nào thì giữ nguyên `Interval`.
- `steps` là số nấc đã lên, chia nguyên. Ví dụ tốc độ Thường (150 ms), ăn 12 mồi: `steps = 2`, Interval = 130 ms.
- Không xuống dưới `MinInterval`. `Math.Min(MinInterval, Interval)` lo trường hợp Interval ban đầu đã nhỏ hơn 50 thì không bị chậm lại.
- Engine nhân kết quả này với hệ số tốc độ của hiệu ứng, xem `RecalculateInterval` trong `GameEngine.cs`.

**Liên kết:** màn hình chọn chế độ và menu (phần UI) tạo `GameSettings`; `ModeCatalog.Apply` đổ rule vào `Rules`; `GameEngine` đọc cỡ bàn, `Interval`, `FoodCount`, `Players`, `GetInterval`; `FoodSpawner`, `FoodFactory` (phần `Core/Foods`) đọc `SpecialFoodChance`, `SpecialFoods`.

**Kiến thức môn học:** thuộc tính có setter tự viết (kiểm tra dữ liệu, tính giá trị phụ thuộc), auto-property có giá trị mặc định, `const` và `static readonly`, phương thức `static` (factory `Create`), biểu thức `switch`, gán tuple `(Width, Height) = ...`, pattern `is < 1 or > MaxPlayers`, `Enum.IsDefined`, LINQ `Count`, ném ngoại lệ.

### GameSnapshot.cs (105 dòng)

**Vai trò:** Trạng thái một ván tại một tick, chỉ gồm dữ liệu thuần nên đổi được sang JSON. Dùng cho LAN: máy chủ gửi snapshot, máy khách áp vào engine của mình để vẽ.

**Thành phần chính:**

- `GameSnapshot`: `sealed record` gồm phiên bản, `TickCount`, `State`, kích thước bàn, `Interval`, `FoodsEaten`, danh sách rắn, mồi, tường, boss.
- `CurrentVersion = 3`: phiên bản định dạng. 1 là bản đầu, 2 thêm hiệu ứng và thời gian còn lại của mồi, 3 thêm boss.
- `JsonOptions`: tuỳ chọn JSON, có `JsonStringEnumConverter` để enum ghi bằng tên.
- `ToJson()`, `FromJson(string)`: đổi qua lại với JSON một dòng.
- `SnakeSnapshot`, `EffectSnapshot`, `FoodSnapshot`, `BossSnapshot`, `BulletSnapshot`: các record con.

Trích `Core/GameSnapshot.cs` dòng 36–53:

```csharp
public const int CurrentVersion = 3;
// ...
public static JsonSerializerOptions JsonOptions { get; } = new()
{
    Converters = { new JsonStringEnumConverter() },
};
// ...
public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);
// ...
public static GameSnapshot FromJson(string json)
{
    ArgumentNullException.ThrowIfNull(json);
    return JsonSerializer.Deserialize<GameSnapshot>(json, JsonOptions)
        ?? throw new JsonException("Snapshot rỗng.");
}
```

- Hai máy khác phiên bản sẽ nhận ra nhau nhờ `CurrentVersion` (`ApplySnapshot` kiểm tra).
- `JsonSerializer` của `System.Text.Json` tự đổi record sang JSON và ngược lại.
- `??` : nếu đọc ra `null` thì ném `JsonException`.
- JSON một dòng để gửi qua mạng mỗi dòng một thông điệp.

**Liên kết:** `GameEngine.CreateSnapshot` và `ApplySnapshot`; phần Network gửi/nhận chuỗi JSON; `BossSnapshot` do `BossRule` (phần `Core/Bosses`) tạo.

**Kiến thức môn học:** `record` (kiểu dữ liệu bất biến, so sánh theo giá trị), tham số mặc định trong record, `const`, thuộc tính `static`, serialize JSON với `System.Text.Json`, toán tử `??` và `throw` trong biểu thức.

### IController.cs, KeyboardController.cs, PlayerKind.cs (13 + 34 + 27 dòng)

**Vai trò:** Tách "ai điều khiển rắn" ra khỏi engine. Engine chỉ biết interface `IController`; bàn phím, bot, máy khác qua LAN đều cài interface này.

**Thành phần chính:**

- `IController.GetDirection(GameEngine game, Snake snake)`: engine gọi đúng một lần đầu mỗi tick. Trả về hướng muốn đi, hoặc `null` để giữ hướng cũ.
- `KeyboardController`: cài `IController` bằng một hàng đợi `Queue<Direction>`.
  - `Enqueue(Direction)`: `GameForm` gọi khi người chơi bấm phím. Hàng đợi tối đa 3 lệnh. Lệnh trùng với lệnh cuối trong hàng thì bỏ.
  - `GetDirection(...)`: lấy một lệnh ra khỏi hàng; hàng rỗng thì trả `null`.
- `PlayerKind`: enum `Arrows`, `Wasd`, `BotEasy`, `BotMedium`, `BotHard`. Menu chọn vào `GameSettings.Players`, `GameForm` đọc lại để tạo rắn và controller tương ứng. Engine dùng nó trong `AllHumansDead()` để phân biệt người và bot.

Trích `Core/KeyboardController.cs` dòng 8–32:

```csharp
private readonly Queue<Direction> _directions = new();

public void Enqueue(Direction direction)
{

    // Giới hạn số lượng trong hàng đợi 
    if (_directions.Count >= 3)
    {
        return;
    }

    // Nếu hướng mới giống hướng cuối cùng thì không thêm vào.
    if (_directions.Count > 0)
    {
        if (direction == _directions.Last())
        {
            return;
        }
    }
    _directions.Enqueue(direction);

}

public Direction? GetDirection(GameEngine game, Snake snake) =>
    _directions.TryDequeue(out Direction direction) ? direction : null;
```

- Mỗi tick engine chỉ lấy một lệnh. Người chơi bấm hai phím nhanh trong một tick (ví dụ lên rồi trái) thì hai lệnh được dùng ở hai tick liên tiếp, không bị mất.
- Hàng đợi đã có 3 lệnh thì phím bấm thêm bị bỏ qua.
- `TryDequeue(out ...)` lấy lệnh nếu có; toán tử `? :` trả `null` khi hàng rỗng.
- Lớp này không chặn quay đầu 180°. Việc đó engine làm ở bước 1 của `Tick()`.

**Liên kết:** `GameEngine.Tick` gọi `GetDirection`; `GameForm` và `LanGameForm` tạo `KeyboardController` và gọi `Enqueue`; bot trong `AI/` và `NetworkController` (phần Network) cũng cài `IController`.

**Kiến thức môn học:** interface và đa hình (một biến `IController` trỏ tới nhiều loại đối tượng), `Queue<T>`, tham số `out`, kiểu nullable `Direction?`, enum.

### Modes/IGameRule.cs (48 dòng)

**Vai trò:** Interface của một chế độ chơi. Mỗi chế độ cắm vào các "điểm móc" của `GameEngine`. Engine gọi các rule theo thứ tự trong `GameEngine.Rules`.

**Thành phần chính:**

- `Ten`: tên chế độ. Đây là thành viên duy nhất bắt buộc phải viết.
- `OnStart(game)`: gọi một lần trước tick đầu tiên.
- `OnTick(game)`: gọi cuối mỗi tick, sau khi rắn đã di chuyển và ăn mồi.
- `OnFoodEaten(game, snake, food)`: gọi khi một rắn ăn mồi.
- `IsObstacle(game, point)`: ô có phải vật cản do rule đặt không (ví dụ ô boss). Mặc định `false`.
- `IsCooperative`: ván chơi chung. Mặc định `false`.
- `WrapEdge(game, outside)`: đầu sắp ra ngoài bàn thì đi sang ô nào. Mặc định `null` (để rule sau quyết định).
- `OnCollision(game, snake, collision)`: trả `true` nếu rule đã tự xử lý va chạm. Mặc định `false`.

Trích `Core/Modes/IGameRule.cs` dòng 9–48:

```csharp
public interface IGameRule
{
    string Ten { get; }
    // ...
    void OnStart(GameEngine game) { }
    // ...
    void OnTick(GameEngine game) { }

    void OnFoodEaten(GameEngine game, Snake snake, Food food) { }
    // ...
    bool IsObstacle(GameEngine game, Point point) => false;
    // ...
    bool IsCooperative => false;
    // ...
    Point? WrapEdge(GameEngine game, Point outside) => null;
    // ...
    bool OnCollision(GameEngine game, Snake snake, Collision collision) => false;
}
```

- Các hàm đều có thân sẵn (`{ }` hoặc `=> false`). Đây là cài đặt mặc định trong interface. Rule chỉ cần viết lại hàm mình dùng.
- Ví dụ `ClassicRule` chỉ viết `Ten`, `WrapEdge`, `OnCollision`; `WallGrowRule` chỉ viết `Ten`, `OnFoodEaten`.
- Khi thêm điểm móc mới (`IsObstacle`, `IsCooperative`, `WrapEdge` được thêm sau), các rule cũ không phải sửa dòng nào.

Bảng điểm móc và chỗ engine gọi:

| Điểm móc | Engine gọi ở đâu |
|---|---|
| `OnStart` | `Start()`, một lần đầu ván |
| `WrapEdge` | Bước 2 của `Tick()`, khi đầu ra ngoài bàn |
| `IsObstacle` | Bước 2c, qua `IsRuleObstacle` |
| `OnCollision` | `HandleCollision`, sau khi hỏi hiệu ứng |
| `OnFoodEaten` | Bước 6, sau khi phát event `FoodEaten` |
| `OnTick` | Cuối `Tick()`, sau khi sinh bù mồi |
| `IsCooperative` | `CheckGameOver`, qua thuộc tính `IsCooperative` của engine |

**Liên kết:** cài bởi 6 rule trong `Core/Modes` và `BossRule` (phần `Core/Bosses`); `ModeCatalog` tạo rule; `GameEngine` gọi.

**Kiến thức môn học:** interface, cài đặt mặc định trong interface (default interface method, C# 8 trở lên), đa hình qua `List<IGameRule>`.

### Modes/ModeCatalog.cs (136 dòng)

**Vai trò:** Danh sách các chế độ người chơi chọn được và luật trộn chế độ. Màn hình chọn chế độ dùng lớp này để hiện danh sách, làm mờ chế độ xung đột và tạo `GameSettings.Rules` đúng thứ tự.

**Thành phần chính:**

- `GameMode`: enum 7 chế độ `Classic`, `Borderless`, `Relax`, `Portal`, `WallGrow`, `Poison`, `Boss`.
- `ModeInfo(GameMode Mode, string Ten, string MoTa, Func<IGameRule> CreateRule)`: record thông tin một chế độ. `CreateRule` là một hàm tạo rule mới.
- `ConflictPairs`: 5 cặp chế độ không bật chung được.
- `All`: tất cả chế độ, **theo đúng thứ tự engine gọi rule**: chế độ xử lý cạnh bàn trước, rồi Cổng, Mọc tường, Mồi độc, Đánh boss đứng cuối.
- `Get(GameMode)`: lấy thông tin một chế độ.
- `Conflicts(a, b)`, `GetConflicts(mode)`: hai chế độ có xung đột không; các chế độ xung đột với một chế độ.
- `GetBlocked(selected)`: các chế độ phải làm mờ khi đã chọn một số chế độ.
- `CreateRules(modes)`: tạo danh sách rule, báo lỗi nếu có xung đột.
- `Apply(settings, modes)`: thay `settings.Rules` bằng rule mới.
- `Describe(modes)`: tên tổ hợp, ví dụ "Không viền + Mọc tường". Không chọn gì thì là "Cổ điển".
- `Normalize(modes)`: bỏ trùng và sắp theo thứ tự trong `All`.

Trích `Core/Modes/ModeCatalog.cs` dòng 37–44:

```csharp
private static readonly (GameMode A, GameMode B)[] ConflictPairs =
{
    (GameMode.Classic, GameMode.Borderless),
    (GameMode.Classic, GameMode.Relax),
    (GameMode.Borderless, GameMode.Relax),
    (GameMode.Relax, GameMode.Poison),
    (GameMode.Relax, GameMode.Boss),
};
```

- Ba chế độ Cổ điển, Không viền, Thư giãn loại trừ nhau vì cùng xử lý cạnh bàn.
- Thư giãn còn xung đột với Mồi độc và Đánh boss, vì Thư giãn hứa không thể thua.
- Lưu bằng mảng tuple có tên (`A`, `B`). `Conflicts` kiểm tra cả hai chiều.

Trích `Core/Modes/ModeCatalog.cs` dòng 87–103:

```csharp
public static List<IGameRule> CreateRules(IEnumerable<GameMode> modes)
{
    var chosen = Normalize(modes);
    for (int i = 0; i < chosen.Count; i++)
    {
        for (int j = i + 1; j < chosen.Count; j++)
        {
            if (Conflicts(chosen[i], chosen[j]))
            {
                throw new ArgumentException(
        $"Không bật chung được \"{Get(chosen[i]).Ten}\" và \"{Get(chosen[j]).Ten}\".",
                    nameof(modes));
            }
        }
    }

    return chosen.Select(m => Get(m).CreateRule()).ToList();
}
```

- `Normalize` bỏ chế độ chọn trùng và sắp lại theo thứ tự chuẩn. Người chơi tích chế độ theo thứ tự nào thì rule vẫn được gọi đúng thứ tự.
- Hai vòng `for` xét mọi cặp. Có cặp xung đột thì ném `ArgumentException` kèm tên hai chế độ.
- `Get(m).CreateRule()` gọi hàm tạo (lambda như `() => new ClassicRule()`), nên mỗi ván có đối tượng rule mới.

**Liên kết:** màn hình chọn chế độ, sảnh LAN (phần UI) gọi `GetBlocked`, `Apply`, `Describe`; tạo `ClassicRule`, `BorderlessRule`, `RelaxRule`, `PortalRule`, `WallGrowRule`, `PoisonRule`, `BossRule`.

**Kiến thức môn học:** lớp `static`, delegate `Func<IGameRule>` và lambda, `record`, tuple có tên, LINQ (`Select`, `Where`, `Any`, `FirstOrDefault`, `ToHashSet`, `ToList`), `HashSet<T>` để bỏ trùng, ném ngoại lệ, chuỗi nội suy `$"..."`.

### Modes/ClassicRule.cs, BorderlessRule.cs, RelaxRule.cs (27 + 33 + 27 dòng)

**Vai trò:** Ba chế độ quyết định chuyện gì xảy ra ở cạnh bàn. Chỉ được chọn tối đa một.

**Thành phần chính:**

- `ClassicRule` (Cổ điển): đụng tường là thua.
  - `WrapEdge` trả về chính ô ngoài bàn: cạnh là tường, rule sau không được hỏi.
  - `OnCollision`: va chạm `Wall` thì `game.KillSnake(snake)` và trả `true`. Va chạm khác trả `false` (engine mặc định cho chết).
- `BorderlessRule` (Không viền): đi ra khỏi một cạnh thì hiện ở cạnh đối diện. Đụng thân vẫn thua.
  - `WrapEdge` trả về `Wrap(outside, game.Grid)`.
  - `OnCollision`: va chạm `Wall` thì sửa `NextHead` bằng `Wrap` và trả `true`.
  - `Wrap(Point, Grid)`: hàm `static`, `RelaxRule` dùng lại.
- `RelaxRule` (Thư giãn): không thể thua.
  - `WrapEdge` dùng `BorderlessRule.Wrap`.
  - `OnCollision` luôn trả `true`: đụng thân, tường trong bàn, đâm đầu đều đi xuyên qua.

Trích `Core/Modes/BorderlessRule.cs` dòng 26–32:

```csharp
public Point? WrapEdge(GameEngine game, Point outside) => Wrap(outside, game.Grid);

/// <summary>Đưa ô ở ngoài bàn về ô tương ứng ở cạnh đối diện.</summary>
public static Point Wrap(Point point, Grid grid) =>
    new(Mod(point.X, grid.Width), Mod(point.Y, grid.Height));

private static int Mod(int value, int size) => ((value % size) + size) % size;
```

- Ra khỏi cạnh phải (X = Width) thì `Mod` cho X = 0, sang cạnh trái.
- Ra khỏi cạnh trái (X = -1): phép `%` của C# với số âm cho kết quả âm (-1). Cộng thêm `size` rồi `%` lần nữa thì được `Width - 1`, đúng cạnh phải.
- Vì `WrapEdge` trả về ô trong bàn, engine coi đi qua mép không phải va chạm, khiên không bị vỡ.

**Liên kết:** `ModeCatalog` tạo; `GameEngine.WrapEdge` và `HandleCollision` gọi. Không chọn chế độ cạnh bàn nào thì không rule nào trả lời `WrapEdge`, engine coi là va chạm `Wall`, không rule nào nhận nên rắn chết, giống Cổ điển.

**Kiến thức môn học:** cài interface (`: IGameRule`) chỉ với các hàm cần dùng, `sealed class`, phương thức `static` dùng chung giữa hai lớp, phép chia lấy dư với số âm.

### Modes/PortalRule.cs (84 dòng)

**Vai trò:** Chế độ Cổng dịch chuyển. Trên bàn luôn có `PairCount` cặp mồi cổng (`FoodType.Portal`, hai quả cùng `PairId`). Ăn một quả thì đầu rắn hiện ra ở quả còn lại và đi tiếp theo hướng cũ.

**Thành phần chính:**

- `PairCount`: số cặp cổng, mặc định 1 (`init`, chỉ gán lúc tạo).
- `OnStart`, `OnTick`: đều gọi `RefillPairs` để giữ đủ số cặp.
- `OnFoodEaten`: xử lý khi ăn quả cổng.
- `FindPartner(game, food)`: tìm quả còn lại cùng `PairId`.
- `IsOtherHeadAt(...)`: có đầu rắn khác ở ô đó không.
- `RefillPairs(game)`: bỏ quả cổng mất bạn, rồi sinh thêm cặp. Hai ô chọn từ `FoodSpawner.GetEmptyCells`, tránh ô sát đầu rắn (bán kính 1).
- `NextPairId(game)`: mã cặp mới bằng mã lớn nhất đang có cộng 1. Rule không giữ trạng thái riêng.

Trích `Core/Modes/PortalRule.cs` dòng 26–46:

```csharp
public void OnFoodEaten(GameEngine game, Snake snake, Food food)
{
    if (food.Type != FoodType.Portal)
    {
        return;
    }

    var partner = FindPartner(game, food);
    if (partner is null)
    {
        return;
    }

    game.Foods.Remove(partner);

    // Rắn khác vừa lao vào đầu kia của cổng thì không dịch chuyển,
    // tránh hai đầu chồng lên nhau.
    if (snake.IsAlive && !IsOtherHeadAt(game, snake, partner.Position))
    {
        snake.TeleportHead(partner.Position);
    }
}
```

- Engine đã bỏ quả cổng rắn vừa ăn ở bước 6. Rule bỏ nốt quả còn lại.
- Hàm này chạy sau khi rắn đã di chuyển, nên đầu đang ở ô cổng thứ nhất. `TeleportHead` đặt đầu sang ô cổng thứ hai; thân phía sau vẫn ở chỗ cũ và đi theo ở các tick sau.
- Nếu rắn khác vừa tới đúng ô cổng kia thì không dịch chuyển, tránh hai đầu chồng lên nhau.
- Cuối tick, `OnTick` gọi `RefillPairs` sinh một cặp mới.

**Liên kết:** `GameEngine` gọi qua `IGameRule`; dùng `FoodSpawner.GetEmptyCells` và `Food` (phần `Core/Foods`), `WallGrowRule.IsNearHead`, `Snake.TeleportHead`, `game.Random`.

**Kiến thức môn học:** cài interface, thuộc tính `init`, LINQ (`Find`, `RemoveAll`, `Count`, `Where`, `Select`, `DefaultIfEmpty`, `Max`), lambda, `int?` và `!` (null-forgiving).

### Modes/WallGrowRule.cs, PoisonRule.cs (49 + 46 dòng)

**Vai trò:** Hai chế độ thêm vật cản mỗi lần rắn ăn mồi. Mọc tường thêm một ô tường. Mồi độc thêm một mồi độc, ăn phải là thua.

**Thành phần chính:**

- `WallGrowRule.SafeRadius`: mặc định 2. Tường mới không nằm trong vòng 2 ô quanh đầu rắn còn sống nào (tính cả đường chéo).
- `WallGrowRule.OnFoodEaten`: ăn mồi không phải mồi độc thì thêm một ô vào `game.Walls`.
- `WallGrowRule.IsNearHead(game, point, radius)`: `internal static`, ô có nằm trong vòng `radius` ô quanh đầu một rắn còn sống không. `PoisonRule` và `PortalRule` dùng lại.
- `PoisonRule.MaxPoison`: tối đa 5 mồi độc cùng lúc, để bàn không bị lấp kín.
- `PoisonRule.SafeRadius`: mặc định 2, cùng cách tính như Mọc tường (dùng `IsNearHead`).
- `PoisonRule.CreatePoison(Point)`: tạo mồi độc với `Points = 0`, `Growth = 0`.
- `PoisonRule.OnFoodEaten`: ăn mồi độc thì `game.KillSnake(snake)`. Ăn mồi khác thì thêm một mồi độc nếu chưa đủ `MaxPoison`.

Trích `Core/Modes/WallGrowRule.cs` dòng 20–32:

```csharp
public void OnFoodEaten(GameEngine game, Snake snake, Food food)
{
    if (food.Type == FoodType.Poison)
    {
        return;
    }

    var cells = FoodSpawner.GetEmptyCells(game, p => IsNearHead(game, p, SafeRadius));
    if (cells.Count > 0)
    {
        game.Walls.Add(cells[game.Random.Next(cells.Count)]);
    }
}
```

- Ăn mồi độc thì không mọc tường (rắn đó sẽ chết do `PoisonRule`).
- `GetEmptyCells` trả về danh sách ô trống. Lambda `p => IsNearHead(...)` loại thêm các ô sát đầu rắn, để người chơi kịp né.
- Chọn một ô bằng `game.Random`. Vì dùng chung nguồn ngẫu nhiên của engine, cùng seed thì tường mọc cùng chỗ.
- Không còn ô hợp lệ thì thôi, không mọc, không treo game.

**Liên kết:** `ModeCatalog` tạo; `GameEngine` gọi `OnFoodEaten` ở bước 6 của `Tick()`; tường mới nằm trong `game.Walls` nên engine báo va chạm `Obstacle` ở bước 2b; dùng `FoodSpawner`, `Food`, `FoodType` (phần `Core/Foods`). Mồi độc là loại "rule tự quản lý" nên `FoodSpawner.Refill` không tính nó vào `FoodCount`.

**Kiến thức môn học:** cài interface với cài đặt mặc định, thuộc tính `init`, `internal static` dùng chung giữa các lớp, lambda làm tham số (`Func<Point, bool>`), LINQ `Count` có điều kiện.

### Câu hỏi vấn đáp có thể gặp

- **Hỏi:** Vì sao `GameEngine` không dùng `Timer` của WinForms mà để giao diện gọi `Tick()`?
  - **Đáp:** Để lõi game không phụ thuộc WinForms. Thư mục `Core` không dùng `System.Windows.Forms`. Nhờ vậy test và mô phỏng bot gọi `Tick()` liên tục không cần cửa sổ, máy chủ LAN cũng dùng lại được. Engine báo ngược lên giao diện bằng event `ScoreChanged`, `FoodEaten`, `SnakeDied`, `GameOver`.
- **Hỏi:** Hai rắn cùng di chuyển, ai đâm ai trước? Xử lý thế nào cho công bằng?
  - **Đáp:** Dùng hai pha ở bước 4 của `Tick()`. Pha 1 tính `NextHead` của mọi rắn và tìm hết va chạm, so với thân sau khi di chuyển của mọi rắn. Pha 2 mới xử lý (giết rắn). Không phụ thuộc thứ tự rắn trong danh sách. Hai đầu cùng vào một ô, hoặc đổi chỗ đầu cho nhau, đều là `HeadOn`.
- **Hỏi:** Vì sao rắn đi vào ô đuôi của chính nó mà không chết?
  - **Đáp:** `BodyAfterMoveContains` chỉ xét `Length - 1` đốt khi đuôi dời đi. Ở tick không ăn mồi và không còn đốt chờ mọc, đuôi sẽ dời đi nên ô đó trống. Nếu rắn sắp ăn mồi có `Growth > 0` hoặc còn `PendingGrowth`, đuôi đứng yên và đi vào ô đó là cắn thân.
- **Hỏi:** Thêm một chế độ chơi mới thì phải sửa engine không?
  - **Đáp:** Không. Viết một lớp cài `IGameRule`, chỉ viết các điểm móc cần dùng vì interface có cài đặt mặc định. Rồi thêm một dòng vào `ModeCatalog.All` và cặp xung đột nếu có. Ví dụ `WallGrowRule` chỉ viết `Ten` và `OnFoodEaten`.
- **Hỏi:** Khiên đỡ va chạm như thế nào, và rule với hiệu ứng ai được hỏi trước?
  - **Đáp:** Mọi va chạm đi qua `HandleCollision`. Hỏi hiệu ứng của rắn trước (khiên, bóng ma), rồi tới rule theo thứ tự. Ai trả `true` là đã xử lý, dừng. Không ai nhận thì rắn chết. Khiên đỡ bằng cách đặt `NextHead = Head`, rắn đứng yên tick đó và được chuyển sang nhóm đứng yên.
- **Hỏi:** Làm sao test được khi mồi, tường sinh ngẫu nhiên?
  - **Đáp:** `GameEngine` nhận `Random` qua constructor, không tự tạo. Test truyền `new Random(seed)` nên cùng seed thì mồi, tường, mồi độc, cổng luôn ra cùng chỗ. Các rule Mọc tường, Mồi độc, Cổng dịch chuyển cũng rút số từ `game.Random`, không tự tạo `Random` riêng.

## Phần 2 – Mồi và hiệu ứng (Core/Foods)

Thư mục `Core/Foods` chứa mọi thứ liên quan tới mồi: loại mồi, cách tạo một quả mồi, cách chọn ô để sinh mồi, và các hiệu ứng mà rắn nhận được sau khi ăn mồi đặc biệt. Thư mục này không dùng WinForms. Nó chỉ làm việc với `GameEngine`, `Snake`, `Point`, `GameSettings` ở Core gốc.

Có hai ý tách bạch cần nhớ. Một là tác dụng **lúc ăn** (`IFoodEffect`: ăn vào thì làm gì). Hai là hiệu ứng **đang gắn trên rắn** (`TimedEffect`: rắn đang có gì, còn bao nhiêu tick). Mồi tia chớp, khiên, bóng ma dùng chung một lớp `GrantEffect` để nối hai ý này: ăn vào thì gắn một `TimedEffect` mới lên rắn.

### FoodType.cs (57 dòng)

**Vai trò:** Kiểu liệt kê (`enum`) các loại mồi trong game.

**Thành phần chính:**
- `Normal`: mồi thường, +1 điểm, +1 đốt.
- `Poison`: mồi độc của chế độ Mồi độc, ăn phải là thua. Rule Mồi độc tự sinh và tự xử lý.
- `Portal`: cổng dịch chuyển, đi theo cặp cùng `Food.PairId`. Rule Cổng dịch chuyển tự sinh và tự xử lý.
- `Gold`: mồi vàng, +5 điểm, tự biến mất sau 5 giây.
- `Lightning`: mồi tia chớp, rắn nhận `LightningEffect`.
- `Ice`: mồi băng, chơi một mình thì ván chậm lại, nhiều người thì đối thủ bị đóng băng.
- `Shield`: mồi khiên, rắn nhận `ShieldEffect`.
- `Ghost`: mồi bóng ma, rắn nhận `GhostEffect`.
- `Bullet`: mồi đạn của chế độ Đánh boss, `BossRule` tự sinh và tự xử lý.

**Liên kết:** Dùng ở `Food`, `FoodFactory`, `FoodSpawner`, `BossRule`, các bot AI (bỏ qua mồi độc), và phần vẽ ở UI.

### Food.cs (43 dòng)

**Vai trò:** Lớp dữ liệu của một quả mồi trên bàn. Khi rắn ăn, engine cộng `Points` điểm, cho rắn dài thêm `Growth` đốt, rồi gọi `Effect` nếu có.

**Thành phần chính:**
- `Position`: ô mồi đang nằm.
- `Type`: loại mồi (`FoodType`), chỉ đọc.
- `PairId`: mã cặp cho cổng dịch chuyển. Hai mồi cùng mã là hai đầu của một cổng. `null` là mồi lẻ.
- `Points` (mặc định 1), `Growth` (mặc định 1): khai báo `init`, chỉ gán được lúc tạo.
- `Effect`: kiểu `IFoodEffect?`, mồi thường để `null`.
- `RemainingTicks`: số tick mồi còn nằm trên bàn. `null` là không bao giờ biến mất. Engine trừ 1 mỗi tick.
- `IsExpired`: viết `RemainingTicks is <= 0`, tức đã hết thời gian tồn tại.

**Liên kết:** Tạo bởi `FoodFactory.Create` và `BossRule.CreateBulletFood`. `GameEngine` giữ danh sách `Foods`, gọi `food.Effect?.Apply(...)` lúc rắn ăn, và trừ `RemainingTicks` trong hàm `UpdateFoods`.

**Kiến thức môn học:** `sealed class`; thuộc tính `init` (khởi tạo bằng object initializer `new Food(...) { Points = 5 }`); kiểu nullable `int?`; pattern matching `is <= 0`.

### FoodFactory.cs (69 dòng)

**Vai trò:** Lớp tĩnh tạo mồi theo loại và chọn loại mồi cho lần sinh tiếp theo. Thêm một loại mồi đặc biệt mới chỉ cần thêm một nhánh ở `Create`.

**Thành phần chính:**
- `GoldPoints = 5`: điểm của mồi vàng.
- `GoldLifetimeSeconds = 5`: mồi vàng nằm trên bàn bao nhiêu giây.
- `Create(type, position, settings)`: dùng biểu thức `switch` để tạo đúng quả mồi, gắn điểm, số đốt, hiệu ứng, thời gian tồn tại.
- `PickType(settings, random, allowSpecial)`: với xác suất `settings.SpecialFoodChance` thì lấy ngẫu nhiên một loại trong `settings.SpecialFoods`, còn lại là mồi thường.

Trích `Core/Foods/FoodFactory.cs` dòng 16–43:

```csharp
public static Food Create(FoodType type, Point position, GameSettings settings)
{
    ArgumentNullException.ThrowIfNull(settings);
    return type switch
    {
        FoodType.Normal => new Food(position),
        FoodType.Gold => new Food(position, FoodType.Gold)
        {
            Points = GoldPoints,
            Growth = 1,
            RemainingTicks = settings.SecondsToTicks(GoldLifetimeSeconds),
        },
        FoodType.Lightning => new Food(position, FoodType.Lightning)
        {
            Effect = new GrantEffect("Tia chớp",
                () => new LightningEffect(LightningEffect.DurationTicksFor(settings))),
        },
        FoodType.Ice => new Food(position, FoodType.Ice) { Effect = new IceFoodEffect() },
        // ... (Shield và Ghost viết giống Lightning, cũng dùng GrantEffect)
        _ => throw new NotSupportedException($"Chưa hỗ trợ loại mồi {type}."),
    };
}
```

- Mồi thường chỉ cần `new Food(position)`, dùng giá trị mặc định 1 điểm, 1 đốt.
- Mồi vàng đổi `Points` thành 5 và đặt `RemainingTicks` bằng 5 giây đổi ra tick (`SecondsToTicks`).
- Mồi tia chớp gắn `GrantEffect` với một hàm lambda. Lambda này chỉ chạy khi rắn ăn, nên mỗi lần ăn tạo ra một `LightningEffect` mới.
- Mồi băng dùng lớp riêng `IceFoodEffect` vì tác dụng khác nhau khi chơi một mình và nhiều người.
- Loại không có nhánh (ví dụ `Poison`, `Portal`, `Bullet`) thì ném `NotSupportedException`, vì các loại đó do rule tự tạo.

Về `PickType` (dòng 53–68):
- Nếu `allowSpecial` là `false`, hoặc không bật mồi đặc biệt nào, hoặc xác suất `<= 0` thì trả về `Normal` ngay, **không rút số ngẫu nhiên**. Nhờ vậy ván không có mồi đặc biệt vẫn lặp lại y hệt theo seed.
- Ngược lại rút `random.NextDouble()`. Nhỏ hơn `SpecialFoodChance` (mặc định 0,15 trong `GameSettings`) thì chọn một loại trong `SpecialFoods`.

**Liên kết:** `FoodSpawner.SpawnFood` gọi cả `PickType` và `Create`. Phần chụp trạng thái LAN (`GameEngine.Snapshot`) gọi `Create(...).Effect` để lấy lại tác dụng của mồi đặc biệt.

**Kiến thức môn học:** Mẫu Factory (một chỗ duy nhất tạo đối tượng); biểu thức `switch`; lambda và delegate `Func<TimedEffect>`; lớp `static`.

### FoodSpawner.cs (103 dòng)

**Vai trò:** Chọn ô để sinh mồi. Luôn chọn ngẫu nhiên từ **danh sách ô trống**, không random rồi thử lại. Bàn gần kín vẫn nhanh, bàn kín hẳn thì không sinh nữa, không bị treo.

**Thành phần chính:**
- `GetEmptyCells(game, isBlocked)`: trả về các ô trống. Ô trống là ô trong bàn, không có thân rắn còn sống, không có mồi, không phải tường (`game.Walls`), không phải vật cản của rule (`game.IsRuleObstacle`, ví dụ ô boss), và không bị hàm `isBlocked` chặn.
- `SpawnFood(game, isBlocked)`: đặt một mồi vào một ô trống ngẫu nhiên. Bàn kín thì trả về `null`.
- `IsRuleManaged(type)`: `true` với `Poison`, `Portal`, `Bullet`, là mồi do rule tự quản lý.
- `IsSpecial(type)`: mồi không phải thường và không do rule quản lý (vàng, tia chớp, băng, khiên, bóng ma).
- `Refill(game, count, isBlocked)`: sinh thêm cho tới khi đủ `count` mồi. Mồi do rule quản lý không được đếm.

Trích `Core/Foods/FoodSpawner.cs` dòng 15–54:

```csharp
public static List<Point> GetEmptyCells(GameEngine game,
    Func<Point, bool>? isBlocked = null)
{
    ArgumentNullException.ThrowIfNull(game);

    var occupied = new HashSet<Point>();
    // ... (thêm mọi đốt của rắn còn sống và vị trí mọi mồi vào occupied)
    occupied.UnionWith(game.Walls);

    var cells = new List<Point>(
        Math.Max(0, game.Grid.Width * game.Grid.Height - occupied.Count));
    for (int y = 0; y < game.Grid.Height; y++)
    {
        for (int x = 0; x < game.Grid.Width; x++)
        {
            var point = new Point(x, y);
            if (!occupied.Contains(point) && (isBlocked is null || !isBlocked(point))
                && !game.IsRuleObstacle(point))
            {
                cells.Add(point);
            }
        }
    }

    return cells;
}
```

- Bước 1: gom mọi ô bị chiếm (thân rắn sống, mồi, tường) vào một `HashSet<Point>`. Tra cứu trong `HashSet` mất O(1).
- Bước 2: duyệt hết bàn theo hàng, ô nào không bị chiếm, không bị `isBlocked` chặn, không phải ô boss thì cho vào danh sách.
- Độ phức tạp O(W·H), luôn kết thúc. Danh sách rỗng nghĩa là bàn kín.
- `isBlocked` là tham số kiểu `Func<Point, bool>`: rule truyền điều kiện riêng. Ví dụ `PoisonRule`, `PortalRule`, `WallGrowRule` truyền hàm "không sinh sát đầu rắn" (`WallGrowRule.IsNearHead`).

Trích `Core/Foods/FoodSpawner.cs` dòng 62–76:

```csharp
public static Food? SpawnFood(GameEngine game, Func<Point, bool>? isBlocked = null)
{
    var cells = GetEmptyCells(game, isBlocked);
    if (cells.Count == 0)
    {
        return null;
    }

    var position = cells[game.Random.Next(cells.Count)];
    bool allowSpecial = !game.Foods.Any(f => IsSpecial(f.Type));
    var type = FoodFactory.PickType(game.Settings, game.Random, allowSpecial);
    var food = FoodFactory.Create(type, position, game.Settings);
    game.Foods.Add(food);
    return food;
}
```

- Chọn một chỉ số ngẫu nhiên trong danh sách ô trống bằng `game.Random`. Cả ván dùng chung một `Random`, test truyền `new Random(seed)` nên kết quả lặp lại được.
- `allowSpecial`: trên bàn đã có mồi đặc biệt thì mồi mới luôn là mồi thường. Mỗi lúc tối đa một mồi đặc biệt.
- Gọi `FoodFactory` để chọn loại và tạo mồi, rồi thêm vào `game.Foods`.

**Liên kết:** `GameEngine.RefillFoods` gọi `FoodSpawner.Refill(this, Settings.FoodCount)` lúc bắt đầu ván và cuối mỗi tick. `BossRule.EnsureBulletFood`, `PoisonRule`, `PortalRule`, `WallGrowRule` gọi `GetEmptyCells` để chọn chỗ.

**Kiến thức môn học:** `HashSet<T>` (tra cứu O(1)); `List<T>`; LINQ (`Any`, `Count`); delegate `Func<Point, bool>` làm tham số; tham số mặc định `= null`; `Point` là `readonly record struct` nên so sánh theo giá trị và dùng làm khoá `HashSet` được.

### IFoodEffect.cs (12 dòng) và GrantEffect.cs (22 dòng)

**Vai trò:** `IFoodEffect` là interface cho tác dụng **lúc ăn** của mồi đặc biệt. `GrantEffect` là cài đặt dùng chung: ăn vào thì gắn một `TimedEffect` mới lên rắn.

**Thành phần chính:**
- `IFoodEffect.Ten`: tên tác dụng.
- `IFoodEffect.Apply(game, snake, food)`: engine gọi ngay sau khi rắn ăn mồi (đã cộng điểm và mọc đốt).
- `GrantEffect(string ten, Func<TimedEffect> create)`: nhận tên và một hàm tạo hiệu ứng. Hai tham số đều kiểm tra `null`.
- `GrantEffect.Apply`: chỉ một dòng `game.AddEffect(snake, _create())`.

Trích `Core/Foods/GrantEffect.cs` dòng 7–21:

```csharp
public sealed class GrantEffect : IFoodEffect
{
    private readonly Func<TimedEffect> _create;

    public GrantEffect(string ten, Func<TimedEffect> create)
    {
        ArgumentNullException.ThrowIfNull(ten);
        ArgumentNullException.ThrowIfNull(create);
        Ten = ten;
        _create = create;
    }

    public string Ten { get; }

    public void Apply(GameEngine game, Snake snake, Food food) =>
        game.AddEffect(snake, _create());
}
```

- Lưu hàm tạo `_create` chứ không lưu sẵn một hiệu ứng. Mỗi lần có rắn ăn thì gọi `_create()` để có một đối tượng hiệu ứng mới, không dùng chung giữa các rắn.
- Ba loại mồi tia chớp, khiên, bóng ma dùng chung lớp này, chỉ khác hàm tạo truyền vào.

**Liên kết:** `FoodFactory.Create` tạo `GrantEffect`. `GameEngine.Tick` (bước 6, ăn mồi) gọi `food.Effect?.Apply(this, snake, food)`. `GameEngine.AddEffect` gắn hiệu ứng.

**Kiến thức môn học:** Interface; delegate `Func<T>` và lambda; mẫu Strategy nhẹ (mỗi mồi giữ một đối tượng tác dụng khác nhau, engine chỉ gọi `Apply`).

### TimedEffect.cs (64 dòng)

**Vai trò:** Lớp trừu tượng cho mọi hiệu ứng có thời hạn trên rắn. Thời hạn tính bằng **số tick**, không bằng đồng hồ, nên tạm dừng hay chơi LAN đều không bị lệch.

**Thành phần chính:**
- Constructor `protected TimedEffect(int durationTicks)`: không cho số tick `<= 0`, gán `DurationTicks` và `RemainingTicks`.
- `Ten` (`abstract`): tên hiện trên HUD, lớp con bắt buộc viết.
- `DurationTicks`: tổng thời hạn lúc mới nhận, để HUD vẽ thanh thời gian.
- `RemainingTicks`: số tick còn lại. Có `internal set` để chỉ engine sửa được.
- `SpeedMultiplier` (`virtual`, mặc định 1.0): nhân với khoảng cách giữa hai tick. Nhỏ hơn 1 là nhanh hơn, lớn hơn 1 là chậm hơn.
- `ScoreMultiplier` (`virtual`, mặc định 1): nhân với điểm mồi.
- `Freezes` (`virtual`, mặc định `false`): `true` thì rắn đứng yên, bỏ qua phím.
- `OnApplied`, `OnTick`, `OnExpired` (`virtual`, rỗng): gọi khi nhận, mỗi tick, khi hết hạn.
- `OnCollision` (`virtual`, mặc định `false`): engine hỏi hiệu ứng **trước** các rule. Trả `true` là hiệu ứng đã xử lý va chạm, rắn không chết.

Trích `Core/Foods/TimedEffect.cs` dòng 12–64:

```csharp
public abstract class TimedEffect
{
    protected TimedEffect(int durationTicks)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(durationTicks);
        DurationTicks = durationTicks;
        RemainingTicks = durationTicks;
    }
    // ...
    public virtual double SpeedMultiplier => 1.0;
    // ...
    public virtual int ScoreMultiplier => 1;
    // ...
    public virtual bool Freezes => false;
    // ...
    public virtual bool OnCollision(GameEngine game, Snake snake,
        Collision collision) => false;
}
```

- Lớp cha khai báo sẵn các "núm" mà engine đọc. Giá trị mặc định là "không làm gì" (nhân 1, không đóng băng, không đỡ va chạm).
- Mỗi lớp con chỉ `override` núm của mình. Engine không cần biết có bao nhiêu loại hiệu ứng.
- Cách engine dùng các núm này (trong `GameEngine`):
  - `RecalculateInterval` nhân dồn `SpeedMultiplier` của mọi hiệu ứng trên mọi rắn còn sống vào `Interval`, không nhỏ hơn `MinTickInterval = 20` ms.
  - `GetScoreMultiplier` nhân dồn `ScoreMultiplier`.
  - `IsFrozen` kiểm tra có hiệu ứng nào `Freezes`.
  - `HandleCollision` hỏi `OnCollision` của từng hiệu ứng trước, rồi mới hỏi các rule.
  - `UpdateEffects` mỗi tick gọi `OnTick`, trừ `RemainingTicks` đi 1, về 0 thì `RemoveEffect` (gỡ và gọi `OnExpired`).
  - `AddEffect`: rắn đã có hiệu ứng cùng lớp thì chỉ làm mới thời hạn (lấy `Math.Max` của số tick còn lại), không cộng dồn hai bản.

**Liên kết:** Lớp cha của `LightningEffect`, `IceEffect`, `FrozenEffect`, `ShieldEffect`, `InvincibleEffect`, `GhostEffect`. `Snake.Effects` giữ danh sách hiệu ứng, `Snake.HasEffect<T>()` để UI vẽ. Chụp trạng thái LAN gửi tên lớp và số tick.

**Kiến thức môn học:** `abstract class`, `abstract`/`virtual`/`override` (đa hình); constructor `protected`; `internal set`; chuỗi trách nhiệm (hiệu ứng rồi tới rule, ai nhận thì dừng).

### LightningEffect.cs (38 dòng)

**Vai trò:** Hiệu ứng tia chớp: ván chạy nhanh hơn và điểm mồi x2 cho tới khi hết hạn. Vừa thưởng vừa thử thách.

**Thành phần chính:**
- `SpeedFactor = 0.6`: mỗi tick chỉ còn 0,6 lần, tức nhanh hơn khoảng 1,7 lần.
- `PointsFactor = 2`: điểm x2.
- `DurationSeconds = 5`.
- `override SpeedMultiplier => SpeedFactor`, `override ScoreMultiplier => PointsFactor`.
- `DurationTicksFor(settings)`: trả về `settings.SecondsToTicks(DurationSeconds / SpeedFactor)`. Mỗi tick đã ngắn lại nên cần nhiều tick hơn để vẫn đúng khoảng 5 giây thật.

**Liên kết:** Tạo trong `FoodFactory.Create` qua `GrantEffect`. Engine đọc hai hệ số khi tính `Interval` và điểm.

**Kiến thức môn học:** `override` thuộc tính; hằng `const`; gọi constructor lớp cha bằng `: base(durationTicks)`.

### IceEffect.cs (83 dòng)

**Vai trò:** File chứa ba lớp của mồi băng: hiệu ứng làm chậm khi chơi một mình (`IceEffect`), hiệu ứng đóng băng đối thủ khi chơi nhiều người (`FrozenEffect`), và tác dụng lúc ăn chọn giữa hai cái đó (`IceFoodEffect`).

**Thành phần chính:**
- `IceEffect`: `SpeedFactor = 1.5` (chậm hơn 1,5 lần), `DurationSeconds = 5`, `override SpeedMultiplier => SpeedFactor`. `DurationTicksFor` tính `SecondsToTicks(DurationSeconds / SpeedFactor)` vì mỗi tick đã dài ra.
- `FrozenEffect`: `DurationSeconds = 2`, `override Freezes => true`. Rắn đứng yên, bỏ qua phím, nhưng vẫn là chướng ngại cho rắn khác.
- `IceFoodEffect : IFoodEffect`: lúc ăn, còn đối thủ sống thì đóng băng tất cả đối thủ; không còn ai thì tự làm chậm ván.

Trích `Core/Foods/IceEffect.cs` dòng 66–82:

```csharp
public void Apply(GameEngine game, Snake snake, Food food)
{
    ArgumentNullException.ThrowIfNull(game);
    ArgumentNullException.ThrowIfNull(snake);

    var opponents = game.Snakes.Where(s => s != snake && s.IsAlive).ToList();
    if (opponents.Count == 0)
    {
        game.AddEffect(snake, new IceEffect(IceEffect.DurationTicksFor(game.Settings)));
        return;
    }

    foreach (var opponent in opponents)
    {
        game.AddEffect(opponent,
            new FrozenEffect(FrozenEffect.DurationTicksFor(game.Settings)));
    }
}
```

- Dùng LINQ lọc các rắn khác còn sống.
- Không có đối thủ: rắn ăn mồi nhận `IceEffect` (ván chậm lại).
- Có đối thủ: mỗi đối thủ nhận `FrozenEffect`. Engine thấy `Freezes = true` thì cho rắn đó đứng yên (`NextHead = Head`) và coi nó như chướng ngại đứng yên.

**Liên kết:** `FoodFactory.Create` gắn `IceFoodEffect` cho mồi băng. `GameEngine.IsFrozen` và bước 1 của `GameEngine.Tick` xử lý rắn bị đóng băng.

**Kiến thức môn học:** Một lớp cài interface (`IFoodEffect`), hai lớp kế thừa lớp trừu tượng (`TimedEffect`); LINQ `Where`, `ToList`.

### ShieldEffect.cs (38 dòng) và InvincibleEffect.cs (33 dòng)

**Vai trò:** Khiên đỡ được **một** lần va chạm. Khi đỡ, khiên vỡ, rắn đứng yên ở tick đó, rồi được bất tử ngắn (`InvincibleEffect`) để kịp đổi hướng.

**Thành phần chính:**
- `ShieldEffect.UntilUsed = int.MaxValue`: thời hạn "vô tận". Khiên không tự hết theo thời gian, chỉ mất khi đã đỡ.
- `ShieldEffect.OnCollision`: đặt `snake.NextHead = snake.Head` (đứng yên), gọi `Break`, trả `true`.
- `ShieldEffect.Break(game, snake, shield)`: hàm tĩnh, gỡ khiên và gắn `InvincibleEffect.For(game)`. `BossRule` cũng gọi hàm này khi rắn có khiên trúng đòn boss.
- `InvincibleEffect.Seconds = 2`.
- `InvincibleEffect.For(game)`: số tick là `Math.Max(1, (int)Math.Ceiling(Seconds * 1000 / game.Interval))`, tính theo tốc độ **hiện tại** của ván.
- `InvincibleEffect.OnCollision`: đụng gì cũng đặt `NextHead = Head` và trả `true`, rắn đứng yên thay vì chết.

Trích `Core/Foods/ShieldEffect.cs` dòng 23–37:

```csharp
public override bool OnCollision(GameEngine game, Snake snake, Collision collision)
{
    snake.NextHead = snake.Head;
    Break(game, snake, this);
    return true;
}
// ...
public static void Break(GameEngine game, Snake snake, ShieldEffect shield)
{
    ArgumentNullException.ThrowIfNull(game);
    ArgumentNullException.ThrowIfNull(snake);
    game.RemoveEffect(snake, shield);
    game.AddEffect(snake, InvincibleEffect.For(game));
}
```

- `NextHead = Head` nghĩa là ô đầu sắp tới chính là ô hiện tại. Engine nhận ra rắn "đứng yên" (`IsStanding`) và chuyển nó sang nhóm đứng yên ở tick đó, không di chuyển, không ăn mồi định ăn.
- Trả `true` báo cho engine: va chạm đã được xử lý, không hỏi rule, không giết rắn.
- `Break` tách riêng để `BossRule.HitSnakesInDanger` dùng lại khi rắn có khiên trúng đòn.
- Ăn thêm mồi khiên khi đang có khiên thì không cộng dồn, vì `GameEngine.AddEffect` chỉ làm mới hiệu ứng cùng lớp.

**Liên kết:** `GameEngine.HandleCollision` gọi `OnCollision`. `BossRule.HitSnakesInDanger` gọi `ShieldEffect.Break` và bỏ qua rắn đang có `InvincibleEffect`. UI vẽ viền khi `snake.HasEffect<ShieldEffect>()` và vẽ nhấp nháy khi `snake.HasEffect<InvincibleEffect>()`.

**Kiến thức môn học:** `override` phương thức ảo; phương thức `static` dùng chung; chuỗi trách nhiệm (hiệu ứng trả `true` là chặn chuỗi).

### GhostEffect.cs (49 dòng)

**Vai trò:** Hiệu ứng bóng ma: trong khoảng 5 giây rắn đi xuyên thân mình, thân rắn khác, tường trong bàn; ra khỏi cạnh bàn thì hiện ở cạnh đối diện. Không đi xuyên boss.

**Thành phần chính:**
- `DurationSeconds = 5`, `DurationTicksFor(settings)` đổi thẳng ra tick.
- `OnCollision`: xử lý theo loại va chạm.

Trích `Core/Foods/GhostEffect.cs` dòng 33–48:

```csharp
public override bool OnCollision(GameEngine game, Snake snake, Collision collision)
{
    // Boss không phải tường: đâm vào vẫn chết (khiên đỡ được), như trúng đòn boss.
    if (collision.Type == CollisionType.RuleObstacle)
    {
        return false;
    }

    if (collision.Type == CollisionType.Wall)
    {
        snake.NextHead = BorderlessRule.Wrap(snake.NextHead, game.Grid);
    }

    // Thân, tường trong bàn, đối đầu: đi xuyên, giữ nguyên NextHead.
    return true;
}
```

- Va chạm `RuleObstacle` (ô boss): trả `false`, để hiệu ứng khác (khiên) hoặc rule xử lý; không ai nhận thì rắn chết.
- Va chạm `Wall` (ra ngoài cạnh bàn): dùng `BorderlessRule.Wrap` đưa đầu sang cạnh đối diện, rồi trả `true`.
- Các va chạm còn lại (thân mình, thân rắn khác, tường trong bàn, đối đầu): trả `true` và giữ nguyên `NextHead`, tức đi xuyên.
- Bóng ma chỉ bảo vệ chủ của nó: rắn khác đâm vào rắn bóng ma vẫn chết, vì rắn bóng ma vẫn chiếm ô.

**Liên kết:** `GameEngine.HandleCollision` gọi `OnCollision`; dùng `BorderlessRule.Wrap` của chế độ Không viền. UI vẽ rắn mờ khi `snake.HasEffect<GhostEffect>()`.

**Kiến thức môn học:** `override`; kiểm tra `enum` (`CollisionType`); tái sử dụng hàm tĩnh của lớp khác.

### Câu hỏi vấn đáp có thể gặp

- **Hỏi:** Sao không random một ô rồi thử lại nếu ô đó bị chiếm?
  - **Đáp:** Bàn gần kín thì thử rất lâu, bàn kín hẳn thì vòng lặp không bao giờ dừng. Nhóm gom ô bị chiếm vào `HashSet`, duyệt bàn lấy danh sách ô trống rồi random một chỉ số. O(W·H), luôn kết thúc, danh sách rỗng thì `SpawnFood` trả `null`.
- **Hỏi:** Vì sao thời hạn hiệu ứng tính bằng tick mà không bằng giây đồng hồ?
  - **Đáp:** Tạm dừng thì tick không chạy nên hiệu ứng tự dừng theo. Chơi LAN chỉ cần gửi số tick còn lại, hai máy không lệch đồng hồ. Test cũng chỉ cần gọi `Tick()` đủ số lần. Giây chỉ dùng lúc tạo hiệu ứng, đổi ra tick bằng `SecondsToTicks`.
- **Hỏi:** Tia chớp làm ván nhanh hơn, vậy 5 giây có còn đúng 5 giây không?
  - **Đáp:** `LightningEffect.DurationTicksFor` lấy `DurationSeconds / SpeedFactor` (5 / 0,6) rồi mới đổi ra tick. Mỗi tick ngắn còn 0,6 lần nên cần nhiều tick hơn, thời gian thật vẫn khoảng 5 giây. Băng làm ngược lại, chia cho 1,5.
- **Hỏi:** Khiên đỡ va chạm như thế nào mà không phải sửa engine?
  - **Đáp:** Engine hỏi `OnCollision` của các hiệu ứng trên rắn trước, rồi mới hỏi rule (chuỗi trách nhiệm). `ShieldEffect` đặt `NextHead = Head` để rắn đứng yên, gỡ khiên, cho `InvincibleEffect` 2 giây, rồi trả `true`. Nhờ vậy khiên đỡ được mọi loại va chạm, kể cả đâm boss.
- **Hỏi:** `IFoodEffect` và `TimedEffect` khác nhau chỗ nào?
  - **Đáp:** `IFoodEffect` là tác dụng chạy một lần lúc ăn mồi. `TimedEffect` là trạng thái gắn trên rắn trong một số tick. `GrantEffect` nối hai cái: lúc ăn thì tạo một `TimedEffect` mới bằng `Func<TimedEffect>` và gắn lên rắn. Mồi băng cần lớp riêng `IceFoodEffect` vì chơi một mình và nhiều người cho hiệu ứng khác nhau.
- **Hỏi:** Ăn hai mồi tia chớp liên tiếp thì điểm x4 à?
  - **Đáp:** Không. `GameEngine.AddEffect` thấy rắn đã có hiệu ứng cùng lớp thì chỉ làm mới thời hạn (lấy số tick còn lại lớn hơn), không thêm bản thứ hai. Điểm vẫn x2.

## Phần 3 – Chế độ đánh boss (Core/Bosses)

Thư mục `Core/Bosses` chứa chế độ Đánh boss. Một boss 2 × 2 ô đi chéo trên bàn, lần lượt ra đòn. Rắn ăn mồi đạn thì bắn một viên đạn tự bay về phía boss. Hạ được boss là thắng. Cả đội rắn cùng một phe.

Điểm quan trọng nhất: cả chế độ này là **một `IGameRule`** tên `BossRule`. Engine không có dòng `if (boss)` nào. `BossRule` cắm vào các điểm móc sẵn có của `GameEngine`: `OnStart`, `OnTick`, `OnFoodEaten`, `IsObstacle`, `IsCooperative`. Các đòn đánh tách thành lớp riêng cài interface `IBossAttack`, nên thêm đòn mới không phải sửa `BossRule`.

### Boss.cs (60 dòng)

**Vai trò:** Lớp dữ liệu của boss: chỉ giữ vị trí và máu. Mọi luật chơi nằm ở `BossRule`.

**Thành phần chính:**
- `Size = 2`: boss chiếm 2 × 2 ô.
- `Position`: ô góc trên bên trái. `internal set` nên chỉ code trong project sửa được.
- `Health`, `MaxHealth`: máu còn lại và máu lúc đầu ván (để vẽ thanh máu).
- `Bounces`: số lần boss đã bật lại khi đụng cạnh bàn, tường hay rắn. UI dùng để đổi màu boss.
- `IsDefeated`: `Health <= 0`.
- `IsEnraged`: boss nổi giận, còn **dưới** một nửa máu và chưa chết.
- `Cells`: các ô boss đang chiếm. `CellsAt(position)`: các ô boss sẽ chiếm nếu đứng ở `position`, viết bằng `yield return`.
- `Contains(point)`: ô có thuộc boss không, so sánh toạ độ trực tiếp.

Trích `Core/Bosses/Boss.cs` dòng 39–47:

```csharp
public bool IsEnraged => !IsDefeated && Health * 2 < MaxHealth;

/// <summary>Các ô boss đang chiếm, theo thứ tự từng hàng từ trên xuống.</summary>
public IEnumerable<Point> Cells => CellsAt(Position);

/// <summary>Ô <paramref name="point"/> có thuộc boss không.</summary>
public bool Contains(Point point) =>
    point.X >= Position.X && point.X < Position.X + Size
    && point.Y >= Position.Y && point.Y < Position.Y + Size;
```

- `Health * 2 < MaxHealth` thay cho `Health < MaxHealth / 2` để không bị chia nguyên làm tròn. Đúng một nửa máu thì **chưa** nổi giận.
- `Contains` kiểm tra điểm nằm trong hình vuông, không cần duyệt 4 ô.

**Liên kết:** `BossRule` tạo boss trong `OnStart` (qua `ChoosePosition`) và sửa `Health`, `Position`, `Bounces`. Các đòn (`LineSweepAttack`, `RockFallAttack`) đọc `IsEnraged`, `Position`. UI vẽ boss và thanh máu.

**Kiến thức môn học:** Thuộc tính chỉ đọc tính toán (expression-bodied `=>`); iterator `yield return`; `internal set`.

### Bullet.cs (39 dòng)

**Vai trò:** Dữ liệu của một viên đạn đang bay, và lớp dữ liệu sự kiện `BulletFiredEventArgs`.

**Thành phần chính:**
- `Position`: ô đạn đang ở.
- `Direction`: hướng của bước bay gần nhất. Lúc mới bắn là hướng đầu rắn.
- `Owner`: rắn đã bắn. Nếu đây là viên cuối hạ boss thì rắn này được ghi là người thắng.
- `Damage` (mặc định 1, `init`): số máu boss mất khi trúng, tính lúc bắn bằng `BossRule.DamageFor`.
- `BulletFiredEventArgs`: kế thừa `EventArgs`, mang theo viên đạn vừa bắn.

**Liên kết:** `BossRule.OnFoodEaten` tạo đạn, `BossRule.MoveBullets` cho đạn bay, `BossRule.CreateSnapshot` chụp đạn gửi qua LAN.

**Kiến thức môn học:** Lớp `sealed`; `EventArgs` tự định nghĩa cho sự kiện.

### IBossAttack.cs (44 dòng)

**Vai trò:** Interface của một đòn boss, và lớp tĩnh `BossAttacks` trả về danh sách đòn mặc định. Đòn chỉ cần **chọn ô sẽ bị đánh**. `BossRule` lo báo trước, gây sát thương, hồi chiêu.

**Thành phần chính:**
- `Ten`: tên đòn, dùng cho HUD hoặc âm thanh.
- `WarningSeconds` (mặc định `1.5`): thời gian báo trước, ô cảnh báo nhấp nháy.
- `ActiveSeconds` (mặc định `0.5`): thời gian các ô gây sát thương.
- `ChooseCells(game, boss)`: chọn các ô sẽ bị đánh, gọi một lần lúc bắt đầu báo trước. Trả về rỗng thì bỏ lượt đòn. Phải chừa lối né quanh đầu rắn.
- `BossAttacks.CreateDefault()`: danh sách `LineSweepAttack`, rồi `RockFallAttack`. Boss dùng lần lượt theo thứ tự này.

Thời gian khai báo bằng **giây** chứ không bằng tick, vì tốc độ ván thay đổi (chọn ở menu, ăn mồi thì nhanh dần). `BossRule` đổi giây ra tick theo `GameEngine.Interval` ngay lúc bắt đầu mỗi giai đoạn.

**Liên kết:** Cài bởi `LineSweepAttack`, `RockFallAttack`, và lớp lồng `NamedAttack` trong `BossRule` (dùng cho máy khách LAN). `BossRule` gọi `ChooseCells` trong `BeginWarning`.

**Kiến thức môn học:** Interface có **cài đặt mặc định** (default interface member: `double WarningSeconds => 1.5;`); mẫu Strategy (mỗi đòn là một chiến lược chọn ô, `BossRule` không biết đòn cụ thể); khởi tạo collection `new() { ... }`.

### BossRule.cs (750 dòng)

**Vai trò:** Toàn bộ luật chế độ Đánh boss: đặt boss, máy trạng thái của đòn, boss di chuyển, mồi đạn và đạn, trừ máu, nổi giận, giết rắn trúng đòn, chụp trạng thái cho LAN. File cũng chứa `enum BossPhase` và ba lớp dữ liệu sự kiện ở cuối.

**Thành phần chính:**
- `enum BossPhase`: `Idle` (chờ), `Warning` (báo trước), `Attacking` (tấn công), `Cooldown` (hồi chiêu).
- `IsCooperative => true`: ván chơi chung. Một rắn chết thì đồng đội chơi tiếp; mọi người chơi chết thì cả đội thua.
- Thông số (đều là thuộc tính `init`, có giá trị mặc định):
  - `MaxHealth = 50`, `StartDelaySeconds = 3`, `CooldownSeconds = 1.5`, `SafeRadius = 3`.
  - `BulletSpeed = 2` (ô mỗi tick), `BulletDamage = 1`, `LengthPerDamage = 3`, `MaxBulletFood = 3`, `BulletFoodCount` (mặc định `null`).
  - `MoveSeconds = 0.4` (mỗi 0,4 giây boss đi một ô chéo).
  - Nổi giận: `EnragedSpeedup = 1.875` (chia thời gian báo trước), `MinWarningTicks = 6`, `EnragedMoveSpeedup = 2.55`, `EnragedBulletDamagePercent = 50`, `EnragedCooldownSpeedup = 2.5`.
- Trạng thái để UI đọc: `Boss`, `Phase`, `PhaseTicksLeft`, `CurrentAttack`, `WarningCells`, `DangerCells`, `Bullets`, `Attacks`.
- Sự kiện: `AttackWarning`, `AttackStarted`, `BossDamaged`, `BossEnraged`, `BossDefeated`, `BulletFired`, `SnakeHit`. UI nghe để phát âm thanh.
- Điểm móc của `IGameRule`:
  - `OnStart`: tạo `Boss` ở chỗ do `ChoosePosition` chọn, đặt `Phase = Idle` với `PhaseTicksLeft = TicksFor(game, StartDelaySeconds)`, chọn hướng chéo ngẫu nhiên `_dx`, `_dy`, sinh mồi đạn.
  - `OnFoodEaten`: rắn ăn mồi `FoodType.Bullet` thì tạo `Bullet` tại `snake.Head`, hướng `snake.Direction`, `Damage = DamageFor(snake)`.
  - `OnTick`: chạy mỗi tick, xem dưới.
  - `IsObstacle`: ô thuộc boss còn sống là vật cản. Đầu rắn đi vào thì engine báo va chạm `RuleObstacle`.
- `TicksFor(game, seconds)`: `Math.Max(1, (int)Math.Ceiling(seconds * 1000 / game.Interval))`, đổi giây ra tick theo tốc độ hiện tại.
- `DamageFor(snake)`: `BulletDamage × max(1, snake.Length / LengthPerDamage)`. Rắn dài 3–5 bắn 1, 6–8 bắn 2, 9–11 bắn 3.
- `BulletFoodTarget(settings)`: số mồi đạn trên bàn, bằng `BulletFoodCount` nếu có, không thì `Math.Clamp((FoodCount + 1) / 2, 1, MaxBulletFood)`.
- `DamageBoss(game, damage, attacker)`: trừ máu; vừa qua ngưỡng nổi giận thì phát `BossEnraged`; hết máu thì xoá ô, xoá đạn, phát `BossDefeated` rồi gọi `game.EndGame(attacker)`.
- `CreateSnapshot`, `ApplySnapshot`: chụp và áp trạng thái boss cho chơi LAN (`internal`).

**Thứ tự việc trong `OnTick`** (engine gọi cuối mỗi tick, sau khi rắn đã đi và ăn mồi):
1. `MoveBoss`: boss đi chéo.
2. `MoveBullets`: đạn bay, trúng thì trừ máu. Boss chết thì dừng.
3. Bỏ mồi nằm dưới boss, `EnsureBulletFood` sinh bù mồi đạn.
4. Trừ `PhaseTicksLeft`, hết thì chuyển giai đoạn.
5. `HitSnakesInDanger`: giết rắn có đầu trong ô nguy hiểm.

**Máy trạng thái của đòn.** Trích `Core/Bosses/BossRule.cs` dòng 266–285:

```csharp
PhaseTicksLeft--;
if (PhaseTicksLeft <= 0)
{
    switch (Phase)
    {
        case BossPhase.Idle:
        case BossPhase.Cooldown:
            BeginWarning(game);
            break;
        case BossPhase.Warning:
            BeginAttack(game);
            break;
        case BossPhase.Attacking:
            EndAttack(game);
            break;
    }
}

// Xét sau khi đổi giai đoạn: tick đòn vừa bắt đầu đã đánh trúng,
// tick đòn vừa kết thúc thì không.
HitSnakesInDanger(game);
```

- Mỗi tick trừ 1 vào số tick còn lại của giai đoạn. Về 0 thì chuyển sang giai đoạn kế.
- `Idle` hoặc `Cooldown` hết giờ → `BeginWarning`: lấy đòn `_attacks[_nextAttack]`, tăng `_nextAttack` vòng tròn (`% _attacks.Count`), gọi `ChooseCells`, bỏ ô ngoài bàn và ô boss. Không còn ô nào thì bỏ lượt, sang `Cooldown`. Có ô thì lưu vào `_warningCells`, phát `AttackWarning`. Danh sách đòn rỗng thì đứng ở `Idle`.
- `Warning` hết giờ → `BeginAttack`: chuyển `_warningCells` sang `_dangerCells`, xoá danh sách rắn đã được khiên che (`_shieldedThisAttack`), phát `AttackStarted`.
- `Attacking` hết giờ → `EndAttack`: xoá ô, `CurrentAttack = null`, sang `Cooldown`.
- `HitSnakesInDanger` gọi **sau** khi đổi giai đoạn, nên tick đầu của đòn đã đánh trúng.

Thời gian từng giai đoạn (đổi ra tick bằng `TicksFor` lúc giai đoạn bắt đầu):

| Giai đoạn | Thời gian thường | Khi boss nổi giận |
|---|---|---|
| Chờ đầu ván (`Idle`) | `StartDelaySeconds` = 3 giây | không áp dụng |
| Báo trước (`Warning`) | `WarningSeconds` = 1,5 giây, ít nhất 6 tick | 1,5 / 1,875 = 0,8 giây, ít nhất 6 tick |
| Tấn công (`Attacking`) | `ActiveSeconds` = 0,5 giây | giữ nguyên 0,5 giây |
| Hồi chiêu (`Cooldown`) | `CooldownSeconds` = 1,5 giây | 1,5 / 2,5 = 0,6 giây |

Ví dụ ván có `Interval` 150 ms: báo trước 1,5 giây là `ceil(1500 / 150)` = 10 tick.

**Nổi giận làm đòn nhanh hơn.** Trích `Core/Bosses/BossRule.cs` dòng 569–577:

```csharp
// Số tick báo trước: theo giây (nổi giận thì ngắn lại), nhưng không dưới MinWarningTicks.
private int WarningTicks(GameEngine game, IBossAttack attack) =>
    Math.Max(MinWarningTicks, TicksFor(game, Faster(attack.WarningSeconds)));

// Boss nổi giận thì báo trước ngắn lại.
private double Faster(double seconds) =>
    Boss is { IsEnraged: true } ? seconds / EnragedSpeedup : seconds;

// Boss nổi giận thì nghỉ giữa hai đòn ngắn hơn hẳn: đánh dồn dập hơn.
private double Cooldown() =>
    Boss is { IsEnraged: true }
        ? CooldownSeconds / EnragedCooldownSpeedup
        : CooldownSeconds;
```

- `Boss is { IsEnraged: true }` là property pattern: boss khác `null` và đang nổi giận.
- Báo trước có **sàn** `MinWarningTicks = 6`. Né cần cả thời gian nhìn (giây) lẫn số bước rắn đi được (tick). Ván chậm 200 ms thì 0,8 giây chỉ có 4 bước, chưa đủ thoát khối đá.
- Ngoài thời gian, nổi giận còn làm: boss đi nhanh gấp `EnragedMoveSpeedup = 2.55`; đạn chỉ gây `EnragedBulletDamagePercent = 50` phần trăm sát thương; các đòn tự đọc `boss.IsEnraged` để đánh to hơn (xem `LineSweepAttack`, `RockFallAttack`).

**Trúng đòn.** Trích `Core/Bosses/BossRule.cs` dòng 478–497:

```csharp
foreach (var snake in game.Snakes.Where(s => s.IsAlive).ToList())
{
    if (_shieldedThisAttack.Contains(snake) || !_dangerCells.Contains(snake.Head)
        || snake.Effects.OfType<InvincibleEffect>().Any())
    {
        continue;
    }

    var shield = snake.Effects.OfType<ShieldEffect>().FirstOrDefault();
    if (shield is not null)
    {
        ShieldEffect.Break(game, snake, shield);
        _shieldedThisAttack.Add(snake);
    }
    else
    {
        game.KillSnake(snake);
    }

    SnakeHit?.Invoke(this,
        new SnakeHitEventArgs(snake, CurrentAttack!, blocked: shield is not null));
}
```

- Chỉ xét **đầu** rắn (`snake.Head`). Thân nằm trong vùng đỏ thì không sao, vì rắn dài không kịp kéo cả thân ra.
- Bỏ qua rắn đã được khiên che trong đòn này (`_shieldedThisAttack` là `HashSet<Snake>`) và rắn đang `InvincibleEffect`.
- Có khiên: khiên vỡ (`ShieldEffect.Break` cho thêm bất tử 2 giây), rắn được che tới hết đòn. Không có khiên: `game.KillSnake`. Bóng ma không che được đòn.
- Mỗi lần trúng phát `SnakeHit`, `Blocked` cho biết khiên đã đỡ hay rắn chết.

**Boss di chuyển (`MoveBoss`, dòng 373–422).**
- Tốc độ tính bằng **thời gian cộng dồn**, không đếm tick: mỗi tick `_moveProgressMs += game.Interval * (boss.IsEnraged ? EnragedMoveSpeedup : 1)`. Đủ `MoveSeconds * 1000` (400 ms) thì đi một ô.
- Phần dư giữ lại nhưng không quá một bước (`Math.Min(_moveProgressMs - stepMs, stepMs)`), nên mỗi tick đi tối đa một ô.
- Vật chặn là tường và thân mọi rắn còn sống (`HashSet<Point> blocked`). Hàm cục bộ `CanGo(dx, dy)` kiểm tra cả 4 ô mới đều trong bàn và không bị chặn.
- Bật như logo DVD: ô chéo bị chặn thì xét riêng từng trục bằng `CanGo(_dx, 0)` và `CanGo(0, _dy)`. Trục nào bị chặn thì đổi dấu trục đó. Cả hai trục đều trống (chỉ vướng đúng ô chéo) thì quay ngược cả hai. Mỗi lần bật tăng `Bounces`. Đổi hướng rồi vẫn bị chặn thì đứng yên lượt này.

**Đạn (`MoveBullets`, `DirectionToBoss`, dòng 426–467).**
- Mỗi tick, mỗi viên đi `BulletSpeed` = 2 ô, **từng ô một**. Trước mỗi bước kiểm tra đã nằm trong boss chưa, nên không bay vọt qua boss. Boss đi đè lên đạn cũng tính trúng.
- Hướng bay: tìm ô gần nhất của boss theo khoảng cách Manhattan (`MinBy`), rồi đi theo trục còn cách xa hơn; bằng nhau thì đi ngang. Đạn bay qua tường và thân rắn.
- Trúng thì `HitBoss`. Boss không nổi giận: trừ đủ `bullet.Damage`. Boss nổi giận: `total = bullet.Damage * EnragedBulletDamagePercent + _damageCarry`, trừ `total / 100` máu, giữ `total % 100` cho viên sau. Đạn 1 sát thương thì cứ 2 viên trúng mất 1 máu. Viên chưa đủ 1 máu vẫn phát `BossDamaged` với sát thương 0 để có tiếng trúng.

**Mồi đạn (`EnsureBulletFood`, dòng 502–518).** Đếm số mồi `FoodType.Bullet` trên bàn, thiếu bao nhiêu thì lấy `FoodSpawner.GetEmptyCells(game)` và đặt ngẫu nhiên. Mồi đạn được `FoodSpawner.IsRuleManaged` loại ra khỏi số mồi thường, nên không làm bớt mồi thường.

**Đặt boss (`ChoosePosition`, `FindNearestCenter`, dòng 646–694).** Duyệt mọi góc trên bên trái hợp lệ, lấy khối có tâm gần tâm bàn nhất. So bằng toạ độ nhân đôi (`2 * x + Size - width`) để khỏi dùng số thực. Điều kiện: không đè tường hay thân rắn, và cách đầu mọi rắn quá `SafeRadius` = 3 ô (dùng `WallGrowRule.IsNearHead`). Bàn quá chật thì bỏ điều kiện cách đầu rắn; vẫn không được thì đặt giữa bàn.

**Liên kết:**
- Được tạo trong `ModeCatalog` (`() => new BossRule()`) và trong `GameEngine.Snapshot` (máy khách LAN).
- `GameEngine` gọi các điểm móc; `GameEngine.IsRuleObstacle` hỏi `IsObstacle`; `GameEngine.CheckGameOver` hỏi `IsCooperative`.
- Gọi `IBossAttack.ChooseCells`, `FoodSpawner.GetEmptyCells`, `ShieldEffect.Break`, `game.KillSnake`, `game.EndGame`, `WallGrowRule.IsNearHead`.
- `BossAttackSafety.WarningTicks` gọi `WarningTicksFor`. `BfsBot`, `AiController.IsSafe` đọc `Boss`, `DangerCells`, `WarningCells`.
- UI (`GameForm`, `BoardControl`, `LanGameForm`) lấy rule bằng `game.Rules.OfType<BossRule>().FirstOrDefault()` để vẽ và nghe sự kiện.

**Kiến thức môn học:** Cài interface `IGameRule` (mẫu Strategy cho chế độ chơi, chỉ viết lại hàm cần dùng); máy trạng thái bằng `enum` + `switch`; sự kiện `event EventHandler<T>` và `EventArgs` tự định nghĩa; `HashSet<T>`, `List<T>`; property pattern (`Boss is { IsEnraged: true }`); hàm cục bộ (`CanGo`, `Fits`); lớp lồng `private sealed class NamedAttack(string ten)` dùng primary constructor; thuộc tính `init`.

### BossAttackSafety.cs (101 dòng)

**Vai trò:** Lớp tĩnh chứa hàm dùng chung cho các đòn, mục tiêu là **luôn chừa lối né** cho rắn và nhắm vào chỗ rắn sắp tới.

**Thành phần chính:**
- `MaxShare = 5`: ghi chú một đòn thường đánh tối đa 1/5 bàn. Trong code hiện tại hằng này chỉ được khai báo, không có chỗ nào dùng.
- `EnragedMaxShare = 3`: boss nổi giận, một đòn được đánh tới 1/3 bàn. `LineSweepAttack` dùng hằng này.
- `IsSafe(game, boss, attacked, cell)`: ô trong bàn, không phải tường, không phải boss, không bị đánh.
- `Ahead(game, snake, steps)`: chỗ đầu rắn sẽ tới nếu cứ đi thẳng thêm `steps` ô; gặp mép bàn hay tường thì dừng ở ô cuối còn đi được.
- `InFront(game, snake, attack)`: ô ngay trước mặt rắn đúng lúc đòn đánh xuống. Trả `null` nếu rắn sẽ đụng mép hay tường trước lúc đó.
- `WarningTicks(game, attack)`: số tick báo trước, hỏi `BossRule.WarningTicksFor` (đã tính nổi giận); không có `BossRule` thì đổi thẳng `WarningSeconds`.
- `KeepEscape(game, boss, cells)`: bỏ bớt ô bị đánh để mỗi rắn còn sống luôn có ít nhất một ô an toàn kề đầu.
- `Neighbors(cell)`: bốn ô kề trên, dưới, trái, phải.

Trích `Core/Bosses/BossAttackSafety.cs` dòng 50–56:

```csharp
public static Point? InFront(GameEngine game, Snake snake, IBossAttack attack)
{
    int steps = WarningTicks(game, attack);
    Point aim = Ahead(game, snake, steps);
    int moved = Math.Abs(aim.X - snake.Head.X) + Math.Abs(aim.Y - snake.Head.Y);
    return moved == steps ? aim : null;
}
```

- Số tick báo trước cũng là số bước rắn đi được trước khi đòn đánh xuống (mỗi tick rắn đi một ô).
- `Ahead` đi thẳng tối đa ngần ấy bước. Nếu đi được đủ (`moved == steps`) thì trả về ô đó.
- Nếu bị mép bàn hay tường chặn sớm thì trả `null`: rắn đằng nào cũng phải rẽ, chặn thêm ở chân tường dễ thành bẫy không lối thoát.

Trích `Core/Bosses/BossAttackSafety.cs` dòng 74–91:

```csharp
public static HashSet<Point> KeepEscape(GameEngine game, Boss boss,
    IEnumerable<Point> cells)
{
    ArgumentNullException.ThrowIfNull(game);
    ArgumentNullException.ThrowIfNull(boss);
    ArgumentNullException.ThrowIfNull(cells);

    var attacked = cells.ToHashSet();
    foreach (var snake in game.Snakes.Where(s => s.IsAlive))
    {
        var around = Neighbors(snake.Head).ToList();
        if (!around.Any(c => IsSafe(game, boss, attacked, c)))
        {
            attacked.ExceptWith(around);
        }
    }

    return attacked;
}
```

- Chuyển các ô bị đánh sang `HashSet` để tra nhanh.
- Với từng rắn sống: nếu cả 4 ô quanh đầu đều không an toàn thì bỏ cả 4 ô đó khỏi đòn (`ExceptWith`).
- Kết quả: không rắn nào bị vây kín 4 phía bởi đòn đánh. Lưu ý `IsSafe` ở đây chỉ xét bàn, tường, boss và ô bị đánh, không xét thân rắn.

**Liên kết:** `LineSweepAttack` và `RockFallAttack` gọi `KeepEscape`, `InFront`, `Ahead`, `WarningTicks`. `WarningTicks` gọi ngược `BossRule.WarningTicksFor` hoặc `BossRule.TicksFor`.

**Kiến thức môn học:** Lớp `static` tiện ích; `HashSet<T>.ExceptWith`; iterator `yield return`; LINQ `Any`, `OfType`, `FirstOrDefault`; toán tử `?.` và `??`.

### LineSweepAttack.cs (72 dòng)

**Vai trò:** Đòn **Quét hàng/cột**: boss đánh trọn một hàng ngang hoặc một cột dọc đi qua boss. Né bằng cách rẽ ra khỏi hàng hoặc cột đang nhấp nháy.

**Thành phần chính:**
- `Ten => "Quét hàng/cột"`. Không viết lại `WarningSeconds`, `ActiveSeconds` nên dùng mặc định 1,5 giây và 0,5 giây.
- `ChooseCells`: chọn ngẫu nhiên hàng hay cột (`horizontal`), và hàng/cột thứ mấy của boss (`offset`).
- `AddLine(game, cells, horizontal, index)`: thêm trọn một hàng (tung độ `index`) hoặc một cột (hoành độ `index`).

Trích `Core/Bosses/LineSweepAttack.cs` dòng 25–44:

```csharp
if (boss.IsEnraged)
{
    for (int k = 0; k < Boss.Size; k++)
    {
        AddLine(game, cells, horizontal,
            horizontal ? boss.Position.Y + k : boss.Position.X + k);
    }

    // Đường cắt trước mặt: thêm từng rắn một, dừng khi đòn sắp quá 1/3 bàn
    // (nhiều người chơi trên bàn nhỏ).
    int max = game.Grid.Width * game.Grid.Height / BossAttackSafety.EnragedMaxShare;
    foreach (var snake in game.Snakes.Where(s => s.IsAlive))
    {
        bool snakeAcross = snake.Direction is Direction.Left or Direction.Right;
        int length = snakeAcross ? game.Grid.Height : game.Grid.Width;
        if (cells.Count + length <= max
            && BossAttackSafety.InFront(game, snake, this) is Point front)
        {
            // Rắn đi ngang thì cắt bằng một cột, đi dọc thì cắt bằng một hàng.
            AddLine(game, cells, !snakeAcross, snakeAcross ? front.X : front.Y);
        }
    }
}
```

- Boss thường: chỉ đánh một hàng (hoặc cột) trong hai hàng boss đang đứng (nhánh `else`, dòng 45–48).
- Boss nổi giận: đánh cả hai hàng (hoặc hai cột) của boss.
- Thêm một đường cắt **vuông góc** với hướng đi của mỗi rắn, qua chỗ đầu rắn sẽ tới lúc đòn đánh (`InFront`). Đi thẳng là trúng; rẽ 90 độ là đi song song với đường đó nên thoát.
- Không thêm đường nếu đòn sẽ vượt 1/3 bàn (`EnragedMaxShare`).
- Cuối hàm (dòng 50–51): bỏ ô tường và ô boss, rồi gọi `BossAttackSafety.KeepEscape`.

**Liên kết:** Có trong `BossAttacks.CreateDefault`. Gọi `BossAttackSafety.InFront`, `KeepEscape`. Dùng `game.Random` nên cùng seed thì cùng đòn.

**Kiến thức môn học:** Cài interface `IBossAttack`; pattern `is Direction.Left or Direction.Right`; pattern `is Point front` vừa kiểm tra khác `null` vừa gán biến.

### RockFallAttack.cs (105 dòng)

**Vai trò:** Đòn **Rơi đá**: vài khối đá vuông rơi xuống, ưu tiên quanh chỗ rắn **sắp tới** chứ không phải chỗ rắn đang đứng.

**Thành phần chính:**
- `RockSize = 2`: cạnh khối đá thường.
- `Rocks = 3`, `Spread = 3`: số khối mỗi lần, độ lệch ngẫu nhiên tối đa so với điểm nhắm.
- `Lead = 0.7`: nhắm trước bao xa, tính theo phần của thời gian báo trước.
- `EnragedRocks = 5`, `EnragedRockSize = 3`: khi nổi giận rơi 5 khối 3 × 3.
- `AimPoint(game, snake)`: số bước `steps = (int)Math.Round(Lead * BossAttackSafety.WarningTicks(game, this))`, rồi `BossAttackSafety.Ahead(game, snake, steps)`.
- `AddRock(game, cells, x, y, size)`: thêm khối `size × size`, góc trên trái được kẹp (`Math.Clamp`) để khối nằm trọn trong bàn.

Vì sao cần nhắm trước (`Lead`): báo trước 1,5 giây thì rắn đã đi thêm cả chục ô. Nhắm đúng chỗ đầu rắn lúc báo trước thì gần như không bao giờ trúng. Nên đá rơi quanh chỗ đầu rắn sẽ tới nếu cứ đi thẳng trong `Lead × WarningSeconds`, người chơi phải rẽ để né.

Trích `Core/Bosses/RockFallAttack.cs` dòng 53–76:

```csharp
if (enraged)
{
    // Mỗi rắn một khối chặn ngay trước mặt, tâm khối đúng chỗ đầu rắn sẽ tới.
    foreach (var snake in alive)
    {
        if (first < rocks && BossAttackSafety.InFront(game, snake, this) is Point front)
        {
            AddRock(game, cells, front.X - size / 2, front.Y - size / 2, size);
            first++;
        }
    }
}

for (int i = first; i < rocks; i++)
{
    Point target = heads.Count > 0
        ? heads[i % heads.Count]
        : new Point(game.Random.Next(game.Grid.Width),
            game.Random.Next(game.Grid.Height));

    AddRock(game, cells,
        target.X + game.Random.Next(-Spread, Spread + 1),
        target.Y + game.Random.Next(-Spread, Spread + 1),
        size);
}
```

- `heads` là danh sách `AimPoint` của các rắn còn sống (tính ở dòng 50).
- Nổi giận: mỗi rắn một khối đặt sao cho tâm khối đúng chỗ `InFront`. Biến `first` đếm số khối đã đặt.
- Các khối còn lại chia lần lượt cho từng rắn (`i % heads.Count`), lệch ngẫu nhiên trong `[-Spread, Spread]`.
- Không còn rắn sống thì đá rơi ngẫu nhiên trên bàn.
- Sau vòng lặp (dòng 78–79): bỏ ô ngoài bàn, ô tường, ô boss, rồi `KeepEscape`.

**Liên kết:** Có trong `BossAttacks.CreateDefault`. Gọi `BossAttackSafety.InFront`, `Ahead`, `WarningTicks`, `KeepEscape`.

**Kiến thức môn học:** Cài interface `IBossAttack`; thuộc tính `init` để test chỉnh thông số (`new RockFallAttack { Lead = 0 }`); `HashSet<Point>` tự bỏ ô trùng khi hai khối chồng nhau; toán tử ba ngôi.

### Câu hỏi vấn đáp có thể gặp

- **Hỏi:** Thêm cả một chế độ có boss mà không sửa engine bằng cách nào?
  - **Đáp:** `BossRule` cài `IGameRule` và chỉ dùng các điểm móc: `OnStart` tạo boss, `OnTick` chạy máy trạng thái và đạn, `OnFoodEaten` bắn đạn, `IsObstacle` biến ô boss thành vật cản, `IsCooperative` cho chơi chung. Đâm vào boss đi qua đường va chạm cũ của engine (hỏi hiệu ứng trước, rule sau) nên khiên tự đỡ được.
- **Hỏi:** Vì sao thời gian đòn khai bằng giây mà không bằng tick?
  - **Đáp:** Tốc độ ván thay đổi theo menu và tăng dần khi ăn mồi. Nếu khai 10 tick thì ván nhanh sẽ còn chưa tới 1 giây để né. `BossRule.TicksFor` đổi giây ra tick theo `game.Interval` ngay lúc bắt đầu giai đoạn, nên người chơi luôn có đúng khoảng thời gian thật. Riêng báo trước có sàn 6 tick để ván chậm vẫn đủ bước né.
- **Hỏi:** Máy trạng thái của đòn gồm những giai đoạn nào?
  - **Đáp:** Chờ → Báo trước → Tấn công → Hồi chiêu → Báo trước đòn kế. `PhaseTicksLeft` trừ 1 mỗi tick, về 0 thì `switch (Phase)` gọi `BeginWarning`, `BeginAttack` hoặc `EndAttack`. Thường: báo trước 1,5 giây, đánh 0,5 giây, nghỉ 1,5 giây; đầu ván chờ 3 giây.
- **Hỏi:** Boss nổi giận thay đổi những gì?
  - **Đáp:** Khi máu dưới một nửa (`Health * 2 < MaxHealth`): báo trước chia 1,875 (còn 0,8 giây, ít nhất 6 tick), nghỉ chia 2,5 (còn 0,6 giây), boss đi nhanh 2,55 lần, đạn còn 50% sát thương (phần lẻ cộng dồn). Đòn to hơn: Quét đánh cả hai hàng và thêm đường cắt trước mặt rắn; Rơi đá 5 khối 3 × 3, khối đầu rơi đúng chỗ rắn sắp tới.
- **Hỏi:** Làm sao bảo đảm đòn boss luôn né được?
  - **Đáp:** Có báo trước. Chỉ tính đầu rắn. `BossAttackSafety.KeepEscape` bỏ 4 ô quanh đầu rắn nào bị vây kín. `InFront` không chặn trước mặt khi rắn sắp đụng mép bàn. Đòn nổi giận của Quét không vượt 1/3 bàn.
- **Hỏi:** Đạn bay thế nào mà viên nào cũng trúng?
  - **Đáp:** Mỗi tick đạn đi 2 ô, từng ô một, mỗi ô chọn trục còn cách ô gần nhất của boss xa hơn. Đạn bay qua tường và thân rắn, kiểm tra trúng trước mỗi bước nên không vọt qua boss. Boss đi chậm hơn đạn nên đạn luôn đuổi kịp.

## Phần 4 – Trí tuệ nhân tạo (AI)

Thư mục `AI` chứa các con rắn do máy điều khiển, gọi chung là bot. Có ba mức: Dễ (`GreedyBot`), Trung bình (`BfsBot`), Khó (`HamiltonBot`). Mỗi mức sửa điểm yếu của mức trước.

Engine không biết rắn do người hay máy điều khiển. Mỗi rắn có một `IController`. Đầu mỗi tick, engine gọi `GetDirection` đúng một lần để lấy hướng. Bàn phím là `KeyboardController`, mạng LAN là `NetworkController`, còn bot là `AiController`. `AiController` lại giữ một "chiến lược" `IBotStrategy`, tức một trong ba bot. Đây là **mẫu Strategy**: đổi bot chỉ cần truyền đối tượng khác vào constructor.

| Mức | Lớp | Ý tưởng chính | Nhìn xa | Chi phí mỗi tick (suy ra từ code) |
|---|---|---|---|---|
| Dễ | `GreedyBot` | Chọn hướng an toàn làm khoảng cách Manhattan tới mồi nhỏ nhất | 1 bước | O(F + L), F là số mồi, L là tổng độ dài các rắn |
| Trung bình | `BfsBot` | BFS tìm đường ngắn nhất tới mồi, giả lập thân sau khi ăn, kiểm tra còn đường về đuôi | Cả đường đi | Vài lần BFS, mỗi lần O(W·H) |
| Khó | `HamiltonBot` | Đi theo chu trình Hamilton qua mọi ô, đi tắt khi an toàn | Cả bàn | O(L + F) thường, tệ nhất O(W·H) |

### AiController.cs (122 dòng)

**Vai trò:** Khai báo interface `IBotStrategy` và lớp `AiController` nối bot vào engine. Lớp này còn chứa các hàm tĩnh dùng chung cho cả ba bot: lấy hướng hợp lệ, tính ô kế tiếp, kiểm tra ô an toàn.

**Thành phần chính:**
- `IBotStrategy.ChooseDirection(game, snake)`: bot trả về hướng muốn đi.
- `IBotStrategy.PlannedPath`: đường đi dự kiến để vẽ lên bàn. Có cài đặt mặc định là mảng rỗng.
- `AiController(IBotStrategy bot)`: nhận bot qua constructor, lưu vào trường `LoaiBot`.
- `AiController.GetDirection`: cài `IController`, chỉ chuyển tiếp sang `LoaiBot.ChooseDirection`.
- `AiController.PlannedPath`: lấy `PlannedPath` của bot, để `BoardControl` vẽ.
- `CanWrapWall(game)`: có bật `BorderlessRule` (Không viền) hoặc `RelaxRule` (Thư giãn) không, tức đi qua mép bàn được.
- `GetValidDirections(snake)`: 3 hướng, bỏ hướng ngược 180° so với hướng đang đi (engine cũng bỏ qua lệnh quay đầu).
- `GetNextPosition(game, snake, dir)`: ô đầu sẽ tới. Chế độ xuyên mép thì dùng `BorderlessRule.Wrap` đưa sang cạnh đối diện.
- `IsSafe(game, snake, next)`: ô `next` có an toàn không, gồm 5 kiểm tra: (1) ra ngoài bàn; (2) tường trong bàn `game.Walls`; (3) ô boss hoặc ô đang gây sát thương `DangerCells` của `BossRule`; (4) mồi độc; (5) thân rắn còn sống.

Trích `AI/AiController.cs` dòng 12–30:

```csharp
public interface IBotStrategy
{
    Direction? ChooseDirection(GameEngine game, Snake snake);

    // Lưu trữ đường đi dự kiến của bot, để hiển thị trên màn hình
    IReadOnlyList<Point> PlannedPath => Array.Empty<Point>();
}
public class AiController : IController
{
    private IBotStrategy LoaiBot;
    public AiController(IBotStrategy bot)
    {
        LoaiBot = bot;
    }
    public IReadOnlyList<Point> PlannedPath => LoaiBot.PlannedPath;
    public Direction? GetDirection(GameEngine game, Snake snake)
    {
        return LoaiBot.ChooseDirection(game, snake);
    }
```

- `AiController` cài `IController` của engine, nên engine đối xử với bot như mọi bộ điều khiển khác.
- Bên trong nó giữ một `IBotStrategy`. `GameForm` tạo `new AiController(new GreedyBot())`, `new AiController(new BfsBot())` hoặc `new AiController(new HamiltonBot())` tuỳ mức bot người chơi chọn.

Trích `AI/AiController.cs` dòng 98–116 (kiểm tra thứ 5, thân rắn):

```csharp
bool snakeWillGrow = snake.PendingGrowth > 0
    || (foodAtNext is not null && foodAtNext.Growth > 0);
foreach (Snake other in game.Snakes)
{
    if (!other.IsAlive)
    {
        continue;
    }
    // Nếu là chính mình thì xem bước này có ăn mồi mọc dài không;
    // nếu là rắn khác thì xem PendingGrowth
    bool keepsTail = (other == snake) ? snakeWillGrow : (other.PendingGrowth > 0);
    // Nếu giữ đuôi thì xét hết Length đốt;
    // nếu đuôi dời đi thì bỏ qua đốt cuối (Length - 1)
    int count = keepsTail ? other.Length : other.Length - 1;
    for (int i = 0; i < count; i++)
    {
        if (other.Body[i] == next)
        {
            return false; // Đâm vào thân rắn -> Không an toàn
        }
    }
}
```

- Rắn chết không còn là chướng ngại nên bỏ qua.
- Ý quan trọng: ở tick không ăn mồi, đuôi dời đi, nên đi vào **ô đuôi cũ** là hợp lệ. Vì vậy chỉ xét `Length - 1` đốt.
- Nếu rắn sẽ dài ra (còn đốt chờ mọc, hoặc ô kế có mồi làm dài) thì đuôi đứng yên, phải xét đủ `Length` đốt.
- Cách tính này khớp với hàm `BodyAfterMoveContains` của engine.
- Chi phí O(L), L là tổng độ dài các rắn.

**Liên kết:** `GameForm` tạo `AiController` theo `PlayerKind.BotEasy`, `BotMedium`, `BotHard`. `GameEngine.Tick` gọi `GetDirection`. `BoardControl` đọc `PlannedPath` khi bật `ShowPlannedPath`. Ba bot gọi các hàm tĩnh ở đây. Đọc `BossRule`, `BorderlessRule`, `RelaxRule`, `FoodType.Poison`.

**Kiến thức môn học:** Interface và interface có cài đặt mặc định; mẫu Strategy; kế thừa interface (`AiController : IController`); iterator `yield return` trong `GetValidDirections`; kiểu nullable `Direction?`.

### GreedyBot.cs (72 dòng)

**Vai trò:** Bot Dễ. Mỗi tick xét 3 hướng, bỏ hướng không an toàn, chọn hướng làm khoảng cách Manhattan tới mồi gần nhất nhỏ nhất.

**Thành phần chính:**
- `PlannedPath`: chỉ gồm một ô, là ô sắp bước tới.
- `ChooseDirection`: vòng lặp chọn hướng (xem trích dưới).
- `TinhKhoangCach(game, a, b)`: khoảng cách Manhattan `|dx| + |dy|`. Chế độ xuyên mép thì mỗi trục lấy `Math.Min(d, kích thước - d)`, tức được đi vòng qua cạnh.

Trích `AI/GreedyBot.cs` dòng 21–49:

```csharp
foreach (Direction dir in AiController.GetValidDirections(snake))
{
    Point nextPos = AiController.GetNextPosition(game, snake, dir);

    if (!AiController.IsSafe(game, snake, nextPos))
    {
        continue;
    }
    // ... (không còn mồi nào thì ưu tiên giữ hướng đang đi)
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
```

- `goodFoods` là các mồi không phải mồi độc (dòng 16).
- Với mỗi hướng an toàn, tính khoảng cách từ ô kế tới từng mồi, giữ hướng có khoảng cách nhỏ nhất.
- Bằng nhau thì ưu tiên hướng đang đi (`dir == snake.Direction`), đỡ lượn qua lượn lại.
- Không hướng nào an toàn thì `bestDir` vẫn là `null`, bot đi thẳng (`bestDir ?? snake.Direction`, dòng 52) và chấp nhận chết.

Trích `AI/GreedyBot.cs` dòng 58–70:

```csharp
private static int TinhKhoangCach(GameEngine game, Point a, Point b)
{
    int dx = Math.Abs(a.X - b.X);
    int dy = Math.Abs(a.Y - b.Y);

    // Tính thêm khoảng cách xuyên tường
    if (AiController.CanWrapWall(game))
    {
        dx = Math.Min(dx, game.Grid.Width - dx);
        dy = Math.Min(dy, game.Grid.Height - dy);
    }
    return dx + dy;
}
```

- Khoảng cách Manhattan là số bước ít nhất nếu không có vật cản, vì rắn chỉ đi 4 hướng.
- Xuyên mép: đi từ cột 1 sang cột W-2 có thể đi vòng chỉ 3 bước, nên lấy số nhỏ hơn giữa `dx` và `Width - dx`.

**Điểm yếu:** Bot chỉ nhìn một bước. `GreedyBot` **không có** flood fill hay kiểm tra ngõ cụt, nên dễ tự chui vào chỗ bị thân mình vây kín. Đây là lý do cần `BfsBot`.

**Độ phức tạp:** 3 hướng, mỗi hướng `IsSafe` O(L) và duyệt F mồi, nên O(F + L) mỗi tick.

**Liên kết:** Dùng `AiController.GetValidDirections`, `GetNextPosition`, `IsSafe`, `CanWrapWall`. Được `GameForm` gắn cho rắn bot Dễ.

**Kiến thức môn học:** Cài interface `IBotStrategy`; LINQ `Where`, `ToList`; toán tử `??`; thuật toán tham lam (greedy).

### BfsBot.cs (424 dòng)

**Vai trò:** Bot Trung bình. Dùng BFS tìm đường ngắn nhất tới mồi, nhưng chỉ đi nếu **sau khi ăn vẫn còn đường về đuôi**. Không thì đi theo đuôi để câu giờ. Bí quá thì chọn hướng có nhiều ô trống đi tới được nhất.

**Thành phần chính:**
- `ChooseDirection`: luồng quyết định chính (bên dưới).
- `GetEnemyHeadZones`: các ô mà đầu đối thủ có thể bước tới ngay ở tick này (3 hướng của mỗi đối thủ). Né các ô này để tránh đâm đầu.
- `BuildBlockedCells(game, self, extraBlocked, includeWarning)`: tập ô không được đi: tường, ô boss, `DangerCells`, `WarningCells` (nếu `includeWarning`), mồi độc, thân các rắn sống (bỏ đốt đuôi nếu rắn đó không đang mọc), cộng thêm `extraBlocked`.
- `FindShortestPath(game, start, currentDir, targets, blocked)`: BFS từ `start` tới ô gần nhất trong `targets`. Bước đầu không được quay đầu 180°. Trả về đường đi, `path[0]` là ô kế tiếp.
- `ReconstructPath`: lần ngược bảng `parent` từ đích về đầu rồi đảo lại.
- `CanReachTailAfterPath`: giả lập thân rắn sau khi đi hết đường và ăn mồi, rồi BFS từ đầu mới tới đuôi mới.
- `ChooseDirectionTowardsTail`: chọn bước vẫn còn đường về đuôi, ưu tiên bước làm đường về đuôi **dài nhất**.
- `ChooseMostOpenDirection`: chọn hướng có nhiều ô trống liên thông nhất, đếm bằng `CountReachableCells`.
- `CountReachableCells`: flood fill bằng BFS, đếm số ô đi tới được từ một ô.
- `StepPosition`: như `Move` nhưng xuyên mép nếu chế độ cho phép.
- `GetDirectionToNeighbor`: tìm hướng đi từ ô này sang ô kề.

**Luồng quyết định trong `ChooseDirection` (dòng 20–93):**
1. Tính vùng trước đầu đối thủ và tập ô bị chặn.
2. Chế độ boss: BFS tới mồi đạn trước. Còn đường về đuôi thì đi. Không thì chặn ô mồi đạn đó (dòng 51) để bước sau tìm mồi khác.
3. BFS tới mồi gần nhất (mọi loại trừ mồi độc). Còn đường về đuôi thì đi.
4. Không thì `ChooseDirectionTowardsTail`: đi theo đuôi.
5. Không còn đường về đuôi: `ChooseMostOpenDirection`, thử lần lượt ba mức nới dần (dòng 87–89): tránh vùng đầu đối thủ; rồi bỏ vùng đầu đối thủ; rồi bỏ luôn ô báo trước của boss.
6. Không hướng nào được thì đi thẳng.

Trích `AI/BfsBot.cs` dòng 183–231 (BFS):

```csharp
var queue = new Queue<Point>();
var parent = new Dictionary<Point, Point>();
var visited = new HashSet<Point> { start };
// ... (bước đầu từ đầu rắn: giống vòng dưới nhưng bỏ hướng quay đầu 180°)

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

- `Queue<Point>`: hàng đợi vào trước ra trước. BFS lan ra theo từng lớp khoảng cách, nên ô mồi gặp **đầu tiên** là ô gần nhất, đường tìm được là ngắn nhất.
- `visited.Add(next)` trả `false` nếu ô đã thăm, vừa kiểm tra vừa đánh dấu trong một lệnh.
- `parent` ghi ô cha của mỗi ô để dựng lại đường.
- Gặp mồi là dừng sớm, không cần duyệt hết bàn.
- Độ phức tạp: mỗi ô vào hàng đợi tối đa một lần, mỗi ô xét 4 hướng, nên O(W·H).

Trích `AI/BfsBot.cs` dòng 255–306 (giả lập thân sau khi ăn):

```csharp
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
// ... (tính hướng ảo; mồi cổng thì đầu ảo đặt sang đầu cổng bên kia)
Point newHead = virtualBody[0];
Point newTail = virtualBody[^1];
// ... (virtualBlocked: bỏ thân cũ, thêm thân ảo, để trống ô đuôi mới)
var tailTarget = new HashSet<Point> { newTail };
List<Point>? pathToTail =
    FindShortestPath(game, newHead, virtualDir, tailTarget, virtualBlocked);
return pathToTail is not null;
```

- Ăn mồi thì rắn dài thêm 1, nên thân ảo dài `snake.Length + 1`.
- Thân ảo gồm: các ô trên đường đi, lấy từ ô mồi ngược về (ô mồi là đầu mới), rồi nối phần đầu của thân cũ cho đủ độ dài.
- Mồi cổng (`FoodType.Portal`): đầu ảo đặt ở đầu cổng bên kia, dùng `PortalRule.FindPartner`.
- Tập vật cản ảo: lấy `BuildBlockedCells`, gỡ các ô thân cũ, thêm các ô thân ảo trừ đốt cuối, rồi để trống ô đuôi mới làm đích.
- BFS từ đầu mới tới đuôi mới. Có đường thì an toàn: dù ăn xong, rắn luôn có thể đi theo đuôi mình, vì đuôi dời đi mỗi bước nên đi theo đuôi không bao giờ kẹt.

Trích `AI/BfsBot.cs` dòng 319–339 (đi theo đuôi để câu giờ):

```csharp
foreach (Direction dir in AiController.GetValidDirections(snake))
{
    Point next = AiController.GetNextPosition(game, snake, dir);
    if (!AiController.IsSafe(game, snake, next) || blocked.Contains(next))
    {
        continue;
    }

    // Kiểm tra từ ô next có đường về đuôi không
    var tailTarget = new HashSet<Point> { tail };

    int dist = next == tail
        ? 1
        : FindShortestPath(game, next, dir, tailTarget, blockedExceptTail)?.Count ?? -1;

    if (dist > maxDistToTail)
    {
        maxDistToTail = dist;
        bestDir = dir;
    }
}
```

- Với mỗi hướng an toàn, BFS từ ô kế tới đuôi hiện tại. `blockedExceptTail` là tập vật cản đã gỡ ô đuôi.
- Không có đường thì `dist = -1`. Vì `maxDistToTail` bắt đầu bằng -1 và so sánh `>`, hướng không có đường về đuôi không bao giờ được chọn.
- Chọn hướng có đường về đuôi **dài nhất**: rắn đi vòng xa, câu giờ chờ mồi xuất hiện ở chỗ dễ ăn hơn.

**Độ phức tạp:** Mỗi tick chạy một số lần cố định các BFS và flood fill: tối đa 2 BFS cho mồi đạn, 2 cho mồi thường, 3 cho đi theo đuôi, và tối đa 3 lần × 3 hướng flood fill ở bước bí. Mỗi lần O(W·H), nên tổng vẫn là O(W·H) mỗi tick.

**Liên kết:** Dùng hàm tĩnh của `AiController`; đọc `BossRule` (`Boss`, `DangerCells`, `WarningCells`), `PortalRule.FindPartner`, `BorderlessRule.Wrap`. `HamiltonBot` dùng `BfsBot` làm phương án dự phòng. `GameForm` gắn cho rắn bot Trung bình.

**Kiến thức môn học:** Thuật toán BFS; `Queue<T>`, `HashSet<T>`, `Dictionary<TKey, TValue>`, `List<T>`; chỉ số từ cuối `[^1]`; toán tử `?.` và `??`; LINQ (`Where`, `Select`, `ToHashSet`, `Any`); tham số mặc định (`includeWarning = true`) và tham số đặt tên (`avoidCells: null`).

### HamiltonBot.cs (273 dòng)

**Vai trò:** Bot Khó. Đi theo một **chu trình Hamilton**: đường khép kín đi qua mọi ô của bàn đúng một lần. Đi đúng chu trình thì rắn không bao giờ tự cắn mình và lấp kín được cả bàn. Thêm **đường tắt** khi an toàn để ăn mồi nhanh hơn. Khi chu trình không còn bảo đảm an toàn thì nhường cho `BfsBot`.

**Thành phần chính:**
- `_fallback = new BfsBot()`: bot dự phòng.
- `_cycle` (`Point[]`): thứ tự các ô trên chu trình. `_index` (`int[,]`): số thứ tự của từng ô trên chu trình, tra O(1).
- `UseShortcuts` (mặc định `true`): cho phép đi tắt. Tắt đi để so sánh trong test.
- `TailBuffer` (mặc định 3): số ô đệm giữa chỗ nhảy tới và đuôi khi đi tắt.
- `IsFollowingCycle`: tick vừa rồi đi theo chu trình hay đã nhường BFS.
- `BuildCycle(width, height)`: dựng chu trình, trả `null` nếu không dựng được.
- `BuildRowCycle(width, height)`: dựng chu trình khi số hàng chẵn.
- `CanUseCycle`: chỉ dùng chu trình khi không có tường trong, không bật `WallGrowRule`, `PoisonRule`, `PortalRule`, `BossRule`, không có mồi độc hay mồi cổng, và không còn rắn nào khác sống.
- `EnsureCycle`: dựng chu trình một lần, chỉ dựng lại khi cỡ bàn đổi.
- `AlignWithBody`, `IsBodyOrdered`: kiểm tra thân rắn có nằm đúng thứ tự trên chu trình không; không thì thử đảo chiều chu trình.
- `Distance(a, b, n)`: `((b - a) % n + n) % n`, số bước đi xuôi chu trình từ ô thứ `a` tới ô thứ `b`.
- `BuildPlannedPath`: đường dự tính, đi theo chu trình tới mồi gần nhất phía trước.

**Dựng chu trình và điều kiện cạnh chẵn.** `BuildCycle` (dòng 120–138) làm như sau:
- Bàn hẹp hơn 2 ô thì trả `null`.
- Số hàng chẵn (`height % 2 == 0`): gọi `BuildRowCycle(width, height)`.
- Số hàng lẻ mà số cột chẵn: gọi `BuildRowCycle(height, width)` rồi đổi `X` và `Y` của từng ô (đổi vai hàng và cột).
- Cả hai cạnh cùng lẻ: trả `null`. Lý do (ghi trong chú thích lớp): tô bàn như bàn cờ, mỗi bước đi đổi màu ô, nên chu trình phải có số ô đen bằng số ô trắng, tức tổng số ô chẵn. Hai cạnh lẻ thì số ô lẻ.

Trích `AI/HamiltonBot.cs` dòng 140–171:

```csharp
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
        // ... (hàng chẵn: x đi từ 1 tới width - 1)
    }

    for (int y = height - 1; y >= 1; y--)
    {
        cells.Add(new Point(0, y));
    }

    return cells.ToArray();
}
```

- Đi hết hàng 0 từ trái sang phải.
- Các hàng sau đi zíc zắc trong các cột 1..W-1: hàng lẻ đi từ phải sang trái, hàng chẵn đi từ trái sang phải.
- Vì số hàng chẵn nên hàng cuối là hàng lẻ, kết thúc ở cột 1. Từ đó đi ngược lên theo cột 0 về sát ô xuất phát (0, 0), khép kín vòng.
- Mỗi ô được thêm đúng một lần, tổng W·H ô. Độ phức tạp O(W·H), chỉ chạy một lần nhờ `EnsureCycle`.

**Bất biến an toàn.** Trích `AI/HamiltonBot.cs` dòng 215–235:

```csharp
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
```

- Đánh số các ô theo thứ tự trên chu trình. Đi từ đuôi (`Body[Length - 1]`) lên đầu (`Body[0]`), mỗi đốt phải ở **phía trước** đốt sau theo chiều chu trình (`d > 0`).
- Tổng quãng đường từ đuôi tới đầu (`span`) phải nhỏ hơn số ô `n`, tức thân không quấn quá một vòng.
- Khi đúng như vậy, mọi ô phía trước đầu, tới trước đuôi, đều trống. Đi tiếp theo chu trình thì không bao giờ đâm vào thân.
- `AlignWithBody` gọi hàm này. Không đúng thì đảo ngược mảng `_cycle` (`Array.Reverse`), dựng lại `_index` và thử lần nữa. Vẫn không đúng thì nhường `BfsBot`.
- Chi phí O(L) với L là độ dài rắn.

**Đường tắt và điều kiện an toàn.** Trích `AI/HamiltonBot.cs` dòng 74–100:

```csharp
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

- `limit` là số ô xa nhất được nhảy tới theo chu trình. Mặc định 1, tức đi đúng ô kế tiếp trên chu trình.
- Chỉ đi tắt khi rắn (cộng số đốt chờ mọc) còn ngắn, không quá nửa bàn (`<= n / 2`).
- Điều kiện an toàn của đường tắt:
  - Không nhảy quá gần đuôi: `distToTail - TailBuffer - snake.PendingGrowth`. Chừa 3 ô đệm và chỗ cho các đốt sắp mọc, nên bất biến vẫn giữ.
  - Không vượt qua mồi: không quá `distToFood` (mồi gần nhất phía trước theo chu trình, tính ở dòng 62–72).
- Trong 3 hướng, chọn ô an toàn (`IsSafe`) có số bước theo chu trình lớn nhất mà vẫn trong `[1, limit]`. Ô kề nằm ở phía trước trên chu trình chính là đường tắt.
- Không hướng nào thoả (ví dụ ô kế tiếp trên chu trình không an toàn) thì nhường `BfsBot` (dòng 102–105).

**Độ phức tạp:** Dựng chu trình O(W·H) một lần. Mỗi tick: `IsBodyOrdered` O(L), duyệt mồi O(F), 3 hướng × `IsSafe` O(L), `BuildPlannedPath` tối đa O(W·H) khi đường tới mồi dài. Đảo chiều chu trình cũng O(W·H). Tra số thứ tự của ô là O(1) nhờ mảng hai chiều `_index`.

**Liên kết:** Dùng `BfsBot` làm dự phòng; hàm tĩnh của `AiController`; đọc `WallGrowRule`, `PoisonRule`, `PortalRule`, `BossRule`, `game.Walls`, `game.Foods`, `game.Snakes`. `GameForm` gắn cho rắn bot Khó.

**Kiến thức môn học:** Cài interface `IBotStrategy`; composition (giữ một `BfsBot` bên trong); mảng một chiều `Point[]` và mảng hai chiều `int[,]`; thuộc tính `init`; pattern `r is WallGrowRule or PoisonRule or ...`; toán tử `!` (null-forgiving); `Array.Reverse`; lý thuyết đồ thị (chu trình Hamilton, tô màu bàn cờ).

### Câu hỏi vấn đáp có thể gặp

- **Hỏi:** Engine phân biệt rắn người chơi và rắn máy bằng cách nào?
  - **Đáp:** Không phân biệt. Mỗi rắn có một `IController`, engine chỉ gọi `GetDirection` mỗi tick. `AiController` cài `IController` và giữ một `IBotStrategy` (Greedy, BFS hoặc Hamilton). Đây là mẫu Strategy: đổi bot chỉ cần truyền đối tượng khác vào constructor.
- **Hỏi:** Vì sao bot Dễ hay chết?
  - **Đáp:** `GreedyBot` chỉ nhìn một bước: chọn hướng an toàn làm khoảng cách Manhattan tới mồi nhỏ nhất. Nó không kiểm tra ngõ cụt, nên hay đi vào chỗ bị thân mình vây kín rồi hết đường.
- **Hỏi:** BFS khác gì tham lam? Độ phức tạp bao nhiêu?
  - **Đáp:** BFS lan ra theo từng lớp khoảng cách bằng `Queue`, nên tìm được đường ngắn nhất thật sự, vòng qua vật cản. Mỗi ô vào hàng đợi tối đa một lần nên O(W·H) mỗi lần. Mỗi tick bot chạy một số lần cố định nên vẫn O(W·H).
- **Hỏi:** Sao biết ăn mồi xong không bị tự nhốt?
  - **Đáp:** `CanReachTailAfterPath` dựng thân ảo sau khi đi hết đường và dài thêm 1 đốt, rồi BFS từ đầu mới tới đuôi mới. Còn đường về đuôi thì an toàn, vì đuôi dời đi mỗi bước nên đi theo đuôi không bao giờ kẹt. Không còn đường thì bot không ăn mà đi theo đuôi hiện tại, chọn đường về đuôi dài nhất để câu giờ.
- **Hỏi:** Vì sao bàn có hai cạnh cùng lẻ thì không có chu trình Hamilton?
  - **Đáp:** Tô bàn như bàn cờ. Mỗi bước rắn đi đổi màu ô, nên một vòng khép kín qua mọi ô phải có số ô đen bằng số ô trắng, tức tổng số ô chẵn. Hai cạnh lẻ thì tích lẻ. `BuildCycle` trả `null` và bot nhường `BfsBot`.
- **Hỏi:** Đi tắt có làm mất an toàn của chu trình không?
  - **Đáp:** Không, vì chỉ nhảy tới ô vẫn nằm phía trước đầu và trước đuôi trên chu trình: không quá `distToTail - TailBuffer - PendingGrowth` và không vượt qua mồi gần nhất. Bất biến "từ đuôi tới đầu số thứ tự tăng dần" vẫn giữ. Rắn dài quá nửa bàn thì thôi đi tắt, chỉ đi đúng chu trình.

## Phần 5 – Chơi qua mạng LAN (Network)

Thư mục `Network/` cho hai máy cùng chơi một ván qua mạng LAN. Ý chính chỉ có một câu: **máy chủ là nguồn sự thật**. Chỉ máy chủ chạy `GameEngine` và gọi `Tick()`. Máy khách gửi phím bấm lên, máy chủ gửi lại toàn bộ trạng thái ván (`GameSnapshot`) sau mỗi tick. Máy khách chỉ áp trạng thái đó vào một engine "chỉ để vẽ" rồi vẽ bằng đúng `BoardControl` của ván thường. Nhờ vậy hai máy không bao giờ lệch nhau, và engine không phải sửa gì cho LAN.

Phần mạng dùng TCP (`TcpListener`, `TcpClient`), mỗi thông điệp là một dòng JSON (`System.Text.Json`). Việc đọc socket chạy trên một luồng nền theo mẫu producer–consumer (slide chương 8): luồng nền đọc và xếp vào hàng đợi có `lock`, còn Timer của form (luồng giao diện) lấy ra xử lý. Luồng nền không bao giờ chạm vào control WinForms. Thư mục này không có `using System.Windows.Forms`, nên test được mà không cần mở form.

### Tổng quan: một ván LAN chạy thế nào

| Bước | Máy khách | Máy chủ |
|---|---|---|
| 1. Vào phòng | `LineConnection.Connect(ip, port)` rồi tạo `LanClientSession`, gửi `Hello` (kèm tên máy) | `LanHost.AcceptPending()` nhận kết nối, tạo `LanHostSession`, gửi `Welcome` (khách là rắn 1) |
| 2. Bấm phím | `SendInput(hướng)` → gói `Input` | Nhận `Input`, đẩy vào `NetworkController` của rắn khách |
| 3. Mỗi tick | Nhận gói `State`, bỏ vào `SnapshotBuffer`, lấy ra đều nhịp rồi `ApplySnapshot` và vẽ | `GameEngine.Tick()` → `CreateSnapshot()` → gửi gói `State` |
| 4. Giữ kết nối | Mỗi giây gửi `Ping`, trả `Pong`; 5 giây không nhận được gì thì coi là mất kết nối | Như máy khách |
| 5. Hết ván | Nhận `Result`, hiện kết quả; bấm "Chơi lại" thì gửi `Ready` | Gửi `State` cuối rồi `Result`; chờ `Ready` mới mở ván mới |
| 6. Rời phòng | Gửi `Bye` rồi đóng socket | Như máy khách |

Đường đi của một gói tin khi nhận: socket → luồng nền `ReadLoop` (đọc một dòng, đổi JSON thành `LanMessage`) → hàng đợi `_inbox` có `lock` → Timer gọi `LanSession.Poll()` → `ReceiveAll()` lấy hết → xử lý từng thông điệp trên luồng giao diện.

### ILanConnection.cs (20 dòng)

**Vai trò:** Interface mô tả "một kết nối gửi/nhận `LanMessage`". Bản thật là `LineConnection` (TCP); unit test dùng bản giả trong bộ nhớ để kiểm tra `LanSession` mà không cần mạng.

**Thành phần chính:**
- `IsConnected` – còn kết nối hay không.
- `Send(LanMessage message)` – gửi một thông điệp, trả về `false` nếu kết nối đã đóng.
- `ReceiveAll()` – lấy hết thông điệp đang chờ theo thứ tự nhận, không chờ (không chặn luồng).
- `Close()` – đóng kết nối. Interface kế thừa `IDisposable`.

**Liên kết:** `LanSession` chỉ biết `ILanConnection`, không biết TCP. `LineConnection` cài đặt interface này. Đây là ví dụ của nguyên tắc "phụ thuộc vào interface, không phụ thuộc lớp cụ thể": thay mạng thật bằng bản giả là test được việc hết giờ, mất kết nối, chơi lại.

**Kiến thức môn học:** interface, kế thừa `IDisposable` (dùng được với `using`).

### LanMessage.cs (95 dòng)

**Vai trò:** Định nghĩa các loại thông điệp gửi qua mạng và cách đổi một thông điệp thành một dòng JSON và ngược lại.

**Thành phần chính:**
- `enum LanMessageType` – 9 loại thông điệp:
  - `Hello` – khách chào máy chủ ngay sau khi kết nối, kèm `Name`.
  - `Welcome` – máy chủ trả lời, cho biết khách điều khiển rắn nào (`PlayerId`).
  - `Input` – khách gửi phím bấm (`Move`).
  - `State` – máy chủ gửi toàn bộ trạng thái ván sau mỗi tick (`Snapshot`).
  - `Ping` / `Pong` – đo độ trễ: bên gửi ghi `Time`, bên kia trả lại nguyên giá trị.
  - `Bye` – báo rời phòng trước khi đóng kết nối.
  - `Result` – máy chủ báo hết ván, gửi ngay sau gói `State` cuối; `PlayerId` là rắn thắng, `null` là hoà.
  - `Ready` – khách đã bấm "Chơi lại".
- `record LanMessage(LanMessageType Type)` – một thông điệp. Các trường tuỳ chọn `Name`, `PlayerId`, `Move`, `Snapshot`, `Time` đều cho phép `null`; loại nào chỉ điền trường của loại đó.
- `JsonOptions` – lấy lại tuỳ chọn của `GameSnapshot.JsonOptions` (enum ghi bằng tên) và thêm `DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull` để không ghi trường `null`, gói tin gọn hơn.
- Các hàm tạo nhanh `Hello(name)`, `Welcome(playerId)`, `Input(move)`, `State(snapshot)`, `Ping(time)`, `Pong(time)`, `Bye()`, `Result(winnerId)`, `Ready()`.
- `ToJson()` – đổi thành JSON một dòng (không có ký tự xuống dòng bên trong).
- `FromJson(string json)` – đọc lại; sai định dạng thì ném `JsonException`.

Trích `Network/LanMessage.cs` dòng 44–50:

```csharp
public sealed record LanMessage(LanMessageType Type)
{
    /// <summary>Tuỳ chọn JSON: enum ghi bằng tên (giống <see cref="GameSnapshot"/>),
    /// bỏ các trường null cho gói tin gọn.</summary>
    public static JsonSerializerOptions JsonOptions { get; } = new(GameSnapshot.JsonOptions)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };
```

- `record` cho so sánh theo giá trị và cú pháp `with`/`init` gọn; thông điệp tạo xong không đổi nữa.
- `new(GameSnapshot.JsonOptions)` sao chép tuỳ chọn có sẵn (có `JsonStringEnumConverter`), nên hướng đi được ghi là `"Up"` chứ không phải số `0`, dễ đọc khi gỡ lỗi.
- `WhenWritingNull`: gói `Ping` chỉ có `Type` và `Time`, không kèm `Snapshot: null`, `Name: null`...

Định dạng trên dây (minh hoạ, theo đúng tuỳ chọn ở trên): mỗi thông điệp một dòng kết thúc bằng `\n`, ví dụ `{"Type":"Input","Move":"Up"}` hoặc `{"Type":"Ping","Time":123456}`. Gói `State` chứa nguyên `GameSnapshot` (rắn, mồi, tường, boss...) nên là gói lớn nhất.

**Liên kết:** `LineConnection` gọi `ToJson()` khi gửi và `FromJson()` khi nhận. `GameSnapshot` (Core) là dữ liệu bên trong gói `State`. `LanSession` xử lý thông điệp theo `Type`.

**Kiến thức môn học:** `enum`, `record`, thuộc tính `init`, kiểu cho phép null (`int?`, `Direction?`), `System.Text.Json` (`JsonSerializer.Serialize/Deserialize`, `JsonSerializerOptions`). JSON và TCP là kiến thức ngoài slide, cần nói rõ khi vấn đáp.

### LineConnection.cs (221 dòng)

**Vai trò:** Kết nối TCP thật, gửi và nhận `LanMessage`, mỗi thông điệp một dòng JSON. Đây là chỗ cài đặt mẫu producer–consumer: một luồng nền đọc socket, luồng giao diện lấy thông điệp ra.

**Thành phần chính:**
- Các trường: `_client` (`TcpClient`), `_reader` (`StreamReader`), `_writer` (`StreamWriter`), `_inbox` (`Queue<LanMessage>` – hàng đợi nhận), `_inboxSync` và `_sendSync` (hai đối tượng khoá riêng cho nhận và gửi), `_readThread` (luồng đọc), `volatile bool _closed`, bộ đếm `_bytesSent`, `_bytesReceived`, `_badLines`.
- Hàm khởi tạo `LineConnection(TcpClient client)` – bật `NoDelay`, tạo reader/writer UTF-8, khởi động luồng đọc nền.
- `static Connect(string host, int port, int timeoutMs = 3000)` – máy khách kết nối tới máy chủ; quá 3000 ms thì ném `TimeoutException`. Lỗi bên trong `AggregateException` được lấy ra và ném lại để form hiện đúng lỗi.
- `Send(LanMessage)` – đổi sang JSON, khoá `_sendSync`, `WriteLine` rồi cộng số byte bằng `Interlocked.Add`. Lỗi `IOException`, `ObjectDisposedException`, `InvalidOperationException` thì tự `Close()` và trả về `false`.
- `ReceiveAll()` – khoá `_inboxSync`, chép hết hàng đợi ra một `List`, xoá hàng đợi. Không bao giờ chờ.
- `Receive(int timeoutMs)` – chờ tối đa `timeoutMs` để lấy một thông điệp bằng `Monitor.Wait`. Không gọi trên luồng giao diện; trong repo chỉ test và chương trình thử `LanTest` dùng.
- `Close()` – đặt `_closed = true`, đóng socket, rồi `Monitor.PulseAll` để đánh thức ai đang chờ trong `Receive`.
- `ReadLoop()` – vòng lặp của luồng nền (producer).
- `RemoteEndPoint`, `IsConnected`, `BytesSent`, `BytesReceived`, `BadLines` – thông tin để hiển thị và đo đạc.

Trích `Network/LineConnection.cs` dòng 31–45:

```csharp
    public LineConnection(TcpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        _client = client;
        _client.NoDelay = true; // Gói nhỏ gửi ngay, không chờ gom (giảm trễ mỗi tick).

        var stream = client.GetStream();
        var utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        _reader = new StreamReader(stream, utf8);
        _writer = new StreamWriter(stream, utf8) { AutoFlush = true, NewLine = "\n" };
        RemoteEndPoint = client.Client.RemoteEndPoint?.ToString() ?? "?";

        _readThread = new Thread(ReadLoop)
            { IsBackground = true, Name = $"LAN đọc {RemoteEndPoint}" };
        _readThread.Start();
    }
```

- `NoDelay = true` tắt thuật toán Nagle: gói nhỏ (phím bấm, ping) gửi ngay, không chờ gom cho đầy.
- Dùng UTF-8 không có BOM, để dòng đầu tiên không bị dính ký tự lạ trước dấu `{`.
- `AutoFlush = true` nên mỗi `WriteLine` đi ra mạng luôn. `NewLine = "\n"` cố định ký tự xuống dòng, hai máy hiểu như nhau.
- Tạo `Thread` chạy `ReadLoop` với `IsBackground = true`: khi đóng game, luồng nền không giữ tiến trình sống.

Trích `Network/LineConnection.cs` dòng 176–209:

```csharp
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
                // ...
                lock (_inboxSync)
                {
                    _inbox.Enqueue(message);
                    Monitor.PulseAll(_inboxSync);
                }
            }
        }
```

- `ReadLine()` chặn luồng nền cho tới khi có một dòng. Chặn ở đây không sao, vì đây không phải luồng giao diện.
- `ReadLine()` trả về `null` nghĩa là bên kia đã đóng kết nối, thoát vòng lặp.
- Phần lược (dòng 188–203): cộng số byte nhận bằng `Interlocked.Add`, bỏ dòng trống, gọi `LanMessage.FromJson`; dòng hỏng thì `Interlocked.Increment(ref _badLines)` rồi bỏ qua, không làm sập kết nối.
- Thông điệp hợp lệ được `Enqueue` trong `lock (_inboxSync)`, rồi `PulseAll` để đánh thức `Receive` nếu có ai đang chờ.
- Sau vòng lặp (dòng 212–219): bắt `IOException`, `ObjectDisposedException`, `SocketException` (coi như mất kết nối), và `finally` luôn gọi `Close()`.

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

- Đây là phía consumer, chạy trên luồng giao diện (Timer gọi qua `LanSession.Poll`).
- Cùng khoá `_inboxSync` với `ReadLoop`, nên không bao giờ có cảnh luồng nền đang thêm mà luồng giao diện đang xoá.
- Giữ khoá rất ngắn (chỉ chép và xoá), luồng nền không phải chờ lâu.

**Liên kết:** `LanHost.AcceptPending()` tạo `LineConnection` ở máy chủ; `LanLobbyForm` gọi `LineConnection.Connect` ở máy khách (trong `Task.Run`). `LanSession` dùng nó qua `ILanConnection`. Code dừng luồng đọc bằng cách đóng socket, không dùng `Thread.Abort` (ghi chú trong code: .NET 10 không hỗ trợ).

**Kiến thức môn học:** `Thread`, `IsBackground`, `lock`, `Monitor.Wait`/`Monitor.PulseAll`, `volatile`, `Interlocked.Add/Increment/Read`, `Volatile.Read`, mẫu producer–consumer (chương 8); `StreamReader`/`StreamWriter`, `TcpClient`, bắt ngoại lệ có điều kiện `catch ... when`.

### LanHost.cs (81 dòng)

**Vai trò:** Máy chủ phòng: mở cổng TCP và nhận máy khách. Kèm các hàm liệt kê địa chỉ IP của máy để người chơi đọc cho máy kia nhập.

**Thành phần chính:**
- `DefaultPort = 5050` – cổng mặc định của game.
- `static Start(int port = DefaultPort)` – tạo `TcpListener(IPAddress.Any, port)` (nghe trên mọi card mạng) và `Start()`. Cổng đang bận thì ném `SocketException`.
- `Port` – cổng đang mở (mở bằng cổng 0 thì hệ điều hành tự chọn, dùng trong test).
- `AcceptPending()` – nếu có khách đang chờ (`_listener.Pending()`) thì nhận và bọc thành `LineConnection`, không thì trả về `null`. Không chặn, nên gọi được trong Timer tick.
- `GetLocalAddresses()` – liệt kê địa chỉ IPv4 kèm tên card mạng, bỏ loopback và card đang tắt; card ảo xếp sau.
- `IsVirtualAdapter(string)` – nhận ra card ảo theo tên: `VirtualBox`, `VMware`, `vEthernet`, `Hyper-V`, `WSL`, `Docker`, `Npcap Loopback`.
- `GetLocalIPv4Addresses()` – bản chỉ có địa chỉ, không có tên card (trong repo chỉ `LanTest` dùng).
- `record LocalAddress(string Address, string InterfaceName, bool IsVirtual)` – một địa chỉ để sảnh hiển thị.
- `Dispose()` – `_listener.Stop()`.

Trích `Network/LanHost.cs` dòng 29–38:

```csharp
    public static LanHost Start(int port = DefaultPort)
    {
        var listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        return new LanHost(listener);
    }

    /// <summary>Nhận một máy khách đang chờ, hoặc null nếu chưa có ai.
    /// Không chặn.</summary>
    public LineConnection? AcceptPending() =>
        _listener.Pending() ? new LineConnection(_listener.AcceptTcpClient()) : null;
```

- `IPAddress.Any`: máy khách vào qua Wi-Fi, Ethernet hay Radmin VPN đều được.
- `Pending()` hỏi trước, chỉ khi chắc chắn có khách mới gọi `AcceptTcpClient()`. Nhờ vậy giao diện không bị treo khi chờ người vào.

**Liên kết:** `LanLobbyForm.OnHostClick` gọi `Start`, `OnTimerTick` gọi `AcceptPending` mỗi tick; có khách rồi thì đóng cổng (phòng chỉ có 2 người) và tạo `LanHostSession`. Lần đầu mở cổng, Windows Firewall sẽ hỏi, phải bấm Allow (ghi trong `remarks` của lớp và trong lời nhắc của sảnh).

**Kiến thức môn học:** `TcpListener`, `IDisposable`, LINQ (`Where`, `SelectMany`, `DistinctBy`, `OrderBy`), `record`.

### LanSession.cs (327 dòng)

**Vai trò:** Phần logic của một phiên chơi LAN trên một kết nối đã mở. Lớp cha `LanSession` lo phần chung (Ping, Pong, hết giờ, rời phòng); `LanHostSession` là phía máy chủ, `LanClientSession` là phía máy khách. Không chạm vào WinForms.

**Thành phần chính:**
- `abstract class LanSession`:
  - `PingIntervalMs = 1000` – gửi Ping mỗi 1 giây.
  - `TimeoutMs = 5000` – 5 giây không nhận được thông điệp nào thì coi là mất kết nối.
  - `Poll(long nowMs)` – hàm trung tâm, gọi trong Timer: lấy hết thông điệp, tự xử lý `Ping`/`Pong`/`Bye`, chuyển phần còn lại cho `Handle`, rồi kiểm tra mất kết nối và gửi Ping khi tới lúc.
  - `PingMs` – độ trễ đi và về đo bằng Pong gần nhất (hiện trên HUD).
  - `DisconnectReason`, `IsConnected` – lý do mất kết nối (để hiện cho người chơi); còn kết nối khi lý do là `null`.
  - `Leave()` – gửi `Bye` rồi ngắt. `Dispose()` gọi `Leave()` rồi đóng kết nối.
  - `Disconnect(reason)` – ghi lý do (giữ lý do đầu tiên nhờ `??=`) và đóng socket. `SendOrDisconnect` – gửi lỗi thì coi như mất kết nối.
  - `abstract Handle(LanMessage)` – lớp con tự xử lý thông điệp riêng.
- `LanHostSession` (máy chủ):
  - `GuestPlayerId = 1` – máy chủ là rắn 0, khách là rắn 1. Hàm khởi tạo gửi `Welcome(1)` ngay.
  - `GuestName`, `GuestReady` – tên khách (từ `Hello`) và khách đã sẵn sàng chưa.
  - `GuestInput` – `NetworkController` của rắn khách.
  - `StartRound()` – mỗi ván tạo `NetworkController` mới (bỏ phím sót từ ván trước) và đặt `GuestReady = false`.
  - `SendState(snapshot)`, `SendResult(winnerId)` – gửi trạng thái và kết quả.
- `LanClientSession` (máy khách):
  - Hàm khởi tạo gửi `Hello(name)` ngay.
  - `PlayerId` – số rắn của máy này (lấy từ `Welcome`).
  - `Buffer` – `SnapshotBuffer` chứa các gói chờ phát đều nhịp.
  - `LatestSnapshot`, `TakeLatestSnapshot()` – gói mới nhất; sảnh dùng để biết ván mới đã bắt đầu.
  - `TryTakeResult(out int? winnerId)` – lấy kết quả ván nếu máy chủ vừa báo.
  - `ClearRound()` – bỏ snapshot, kết quả và bộ đệm của ván trước.
  - `SendInput(direction)`, `SendReady()` – gửi phím và báo "Chơi lại".
  - `static CreateViewEngine(snapshot)` – tạo engine chỉ để vẽ từ snapshot đầu tiên (`FoodCount = 0`, `new Random(0)`), rồi `ApplySnapshot`. Engine này không bao giờ gọi `Tick()`.
  - `TryApply(engine, snapshot)` – áp snapshot; nếu `ApplySnapshot` ném `ArgumentException` (hai máy chạy hai phiên bản game khác nhau) thì gửi `Bye` và ngắt với lý do rõ ràng, thay vì văng lỗi.

Trích `Network/LanSession.cs` dòng 55–83:

```csharp
        var messages = Connection.ReceiveAll();
        if (messages.Count > 0)
        {
            _lastReceivedMs = nowMs;
        }

        foreach (var message in messages)
        {
            switch (message.Type)
            {
                case LanMessageType.Ping:
                    Connection.Send(LanMessage.Pong(message.Time ?? 0));
                    break;
                case LanMessageType.Pong when message.Time is long sentAt:
                    PingMs = Math.Max(0, nowMs - sentAt);
                    break;
                case LanMessageType.Bye:
                    Disconnect("Người chơi bên kia đã rời phòng.");
                    return;
                default:
                    Handle(message);
                    break;
            }
            // ...
        }
```

- `ReceiveAll()` lấy hết gói luồng nền đã xếp sẵn. Có ít nhất một gói thì cập nhật `_lastReceivedMs` (mốc "lần cuối nghe thấy bên kia").
- Nhận `Ping` thì trả `Pong` với đúng giá trị `Time` nhận được.
- Nhận `Pong` thì độ trễ = thời điểm hiện tại trừ thời điểm mình đã gửi Ping (cả hai là đồng hồ của chính máy mình, nên không cần hai máy đồng bộ giờ).
- `Bye` thì ngắt với lý do "Người chơi bên kia đã rời phòng."
- Loại khác thì gọi `Handle` của lớp con (máy chủ hoặc máy khách). Phần lược: sau mỗi thông điệp, nếu đã ngắt thì thoát.

Trích `Network/LanSession.cs` dòng 85–101:

```csharp
        if (!Connection.IsConnected)
        {
            Disconnect("Mất kết nối với máy bên kia.");
            return;
        }

        if (nowMs - _lastReceivedMs > TimeoutMs)
        {
            Disconnect(
                $"Không nhận được dữ liệu từ máy bên kia trong {TimeoutMs / 1000} giây, "
                + "coi như mất kết nối.");
            return;
        }

        if (nowMs - _lastPingMs >= PingIntervalMs)
        {
            _lastPingMs = nowMs;
            Connection.Send(LanMessage.Ping(nowMs));
        }
```

- Socket đã đóng (luồng nền thấy lỗi hoặc bên kia đóng) thì báo mất kết nối ngay.
- Quá `TimeoutMs` (5000 ms) không nhận được gì thì cũng coi là mất kết nối. Cần bước này vì rút dây mạng, tắt Wi-Fi thì TCP không tự báo lỗi ngay.
- Đủ `PingIntervalMs` (1000 ms) thì gửi Ping kèm thời điểm hiện tại. Ping vừa đo độ trễ, vừa để bên kia biết mình còn sống (nên bên kia không bị hết giờ dù đang đứng yên ở sảnh).
- Hàm khởi tạo đặt `_lastPingMs = nowMs - PingIntervalMs`, nên lần `Poll` đầu tiên gửi Ping ngay.
- Thời gian `nowMs` truyền từ ngoài vào (thường là `Environment.TickCount64`), nên unit test giả lập được việc hết giờ mà không phải chờ thật 5 giây.

Trích `Network/LanSession.cs` dòng 187–202:

```csharp
    protected override void Handle(LanMessage message)
    {
        switch (message.Type)
        {
            case LanMessageType.Hello:
                GuestName = string.IsNullOrWhiteSpace(message.Name)
                    ? GuestName : message.Name.Trim();
                GuestReady = true;
                break;
            case LanMessageType.Ready:
                GuestReady = true;
                break;
            case LanMessageType.Input when message.Move is Direction move:
                GuestInput.Enqueue(move);
                break;
        }
    }
```

- Đây là `Handle` của máy chủ. `Hello` lưu tên khách và đánh dấu khách sẵn sàng cho ván đầu.
- `Ready` (khách bấm "Chơi lại") đánh dấu sẵn sàng cho ván sau.
- `Input` đẩy hướng vào `GuestInput`. Engine sẽ lấy hướng này ở tick kế tiếp như lấy phím của người ngồi máy chủ.
- `Handle` của máy khách (dòng 310–326) làm việc ngược lại: `Welcome` lưu `PlayerId`; `State` lưu vào `_latest` và `Buffer.Add`; `Result` bật cờ có kết quả và lưu rắn thắng.

**Liên kết:** `LanLobbyForm` tạo phiên và gọi `Poll` trong Timer suốt cả lúc đang chơi và lúc xem kết quả. `LanGameForm` cũng gọi `Poll` ngay trong tick của nó để bớt một nhịp trễ. `GameEngine.CreateSnapshot()`/`ApplySnapshot()` (Core) tạo và áp trạng thái. `NetworkController` là "tay điều khiển" của rắn khách trên máy chủ.

**Kiến thức môn học:** lớp trừu tượng và phương thức `abstract`/`override` (kế thừa, đa hình), `switch` có mẫu `when`, toán tử `??=`, `IDisposable`, `GC.SuppressFinalize`, `out` parameter.

### NetworkController.cs (51 dòng)

**Vai trò:** "Tay điều khiển" của rắn khách trên máy chủ. Cài `IController` giống như `KeyboardController` và các bot, nên engine không cần biết rắn đó được điều khiển qua mạng.

**Thành phần chính:**
- `MaxQueued = 3` – hàng đợi giữ tối đa 3 hướng; bấm quá nhanh thì bỏ bớt phím mới.
- `Enqueue(Direction)` – thêm hướng nhận từ khách; trùng hướng cuối trong hàng đợi thì bỏ qua.
- `Count` – số hướng đang chờ.
- `GetDirection(GameEngine, Snake)` – engine gọi đúng một lần đầu mỗi tick, lấy ra một hướng (hoặc `null` để giữ hướng cũ).
- `_sync` – khoá bảo vệ hàng đợi.

Trích `Network/NetworkController.cs` dòng 19–30:

```csharp
    public void Enqueue(Direction direction)
    {
        lock (_sync)
        {
            if (_queue.Count >= MaxQueued
                || (_queue.Count > 0 && _queue.Last() == direction))
            {
                return;
            }

            _queue.Enqueue(direction);
        }
    }
```

- Hàng đợi giúp hai phím bấm thật nhanh trong cùng một tick (ví dụ lên rồi trái) không bị mất phím: mỗi tick dùng một phím.
- Giới hạn 3 phím để rắn không "chạy theo" một loạt phím cũ quá lâu.
- Có `lock`, dù trong game hiện tại cả `Enqueue` (từ `Poll`) và `GetDirection` (từ `Tick`) đều chạy trên luồng giao diện; khoá giúp lớp an toàn nếu sau này gọi từ luồng khác.

**Liên kết:** `IController` (Core) – engine chỉ biết interface này. `LanHostSession.Handle` gọi `Enqueue`; `LanGameForm` (máy chủ) gắn `host.StartRound()` làm controller của rắn 1.

**Kiến thức môn học:** interface và đa hình, `Queue<T>`, `lock`.

### SnapshotBuffer.cs (159 dòng)

**Vai trò:** Bộ đệm phát snapshot đều nhịp ở máy khách (jitter buffer). Máy chủ gửi đều mỗi tick một gói, nhưng qua Wi-Fi (nhất là điểm phát điện thoại) gói tới không đều: lúc dồn 2–3 gói, lúc khựng vài trăm ms. Vẽ ngay gói mới nhất thì rắn nhảy vài ô rồi đứng yên. Bộ đệm giữ gói lại và nhả ra mỗi lần một gói, cách nhau đúng `Interval`, nên rắn đi đều như ở máy chủ. Đổi lại máy khách thấy chậm hơn máy chủ khoảng `Target` tick.

**Thành phần chính:**
- Hằng số: `MinTarget = 1`, `MaxTarget = 4` (độ đệm nhỏ nhất/lớn nhất, tính bằng số gói), `CatchUpPercent = 75` (khi đuổi kịp, mỗi gói chỉ giữ 75% interval), `CalmMs = 5_000` (chạy êm 5 giây thì giảm độ đệm một nấc).
- `Target` – số gói cần có sẵn trước khi bắt đầu (hoặc tiếp tục) phát. Bắt đầu ở `MinTarget`.
- `Count`, `Underruns` (số lần hết gói giữa chừng), `Dropped` (số gói đã bỏ).
- `Add(snapshot)` – thêm gói vừa nhận (gọi từ `LanClientSession.Handle`).
- `Next(long nowMs)` – lấy gói cần vẽ lúc này, hoặc `null` nếu chưa tới lúc hoặc đang chờ đủ gói.
- `TakeLast()` – bỏ hết, trả về gói cuối; dùng khi hết ván để vẽ đúng trạng thái cuối.
- `Clear()` – bỏ hết gói khi bắt đầu ván mới.

Trích `Network/SnapshotBuffer.cs` dòng 66–88:

```csharp
    public GameSnapshot? Next(long nowMs)
    {
        if (_queue.Count == 0)
        {
            if (!_buffering && nowMs >= _nextAtMs)
            {
                // Mạng khựng: tới lúc phát mà hết gói.
                // Đệm thêm một nấc rồi chờ đủ gói mới phát tiếp.
                _buffering = true;
                Underruns++;
                Target = Math.Min(MaxTarget, Target + 1);
                _calmSinceMs = nowMs;
            }

            return null;
        }

        if (_queue.Peek().State != GameState.Playing)
        {
            // ...
            _buffering = true;
            return _queue.Dequeue();
        }
```

- Hết gói đúng lúc phải phát nghĩa là mạng vừa khựng: chuyển về chế độ chờ (`_buffering = true`), tăng `Target` một nấc (tối đa 4), đếm `Underruns`.
- Gói đầu hàng không phải trạng thái "đang chơi" (tạm dừng, hết ván) thì nhả ngay, không cần đều nhịp; hết gói sau đó là bình thường nên không tăng độ đệm.

Trích `Network/SnapshotBuffer.cs` dòng 90–115:

```csharp
        if (_buffering)
        {
            if (_queue.Count < Target)
            {
                return null;
            }

            _buffering = false;
            _nextAtMs = nowMs;
            _calmSinceMs = nowMs;
        }

        if (nowMs < _nextAtMs)
        {
            return null;
        }

        // Gói dồn quá nhiều (máy khách bị treo một lúc…): bỏ gói cũ,
        // chỉ giữ đủ độ đệm, để không trễ mãi.
        if (_queue.Count > MaxTarget + 1)
        {
            while (_queue.Count > Target + 1)
            {
                _queue.Dequeue();
                Dropped++;
            }
        }
```

- Đang chờ thì phải có đủ `Target` gói mới bắt đầu phát; đủ rồi thì phát ngay gói đầu (`_nextAtMs = nowMs`).
- Chưa tới `_nextAtMs` thì chưa phát (giữ nhịp đều).
- **Khi nào bỏ gói cũ:** chỉ khi hàng đợi dồn quá `MaxTarget + 1` = 5 gói. Khi đó bỏ gói cũ nhất cho tới khi còn `Target + 1` gói, để máy khách không bị trễ mãi.

Trích `Network/SnapshotBuffer.cs` dòng 117–138:

```csharp
        var snapshot = _queue.Dequeue();

        // Còn nhiều gói chờ hơn độ đệm: phát gói này ngắn hơn để đuổi kịp máy chủ
        // mà không bỏ gói nào.
        int hold = Math.Max(1, snapshot.Interval);
        if (_queue.Count > Target)
        {
            hold = Math.Max(1, hold * CatchUpPercent / 100);
        }

        _nextAtMs += hold;
        if (_nextAtMs < nowMs - snapshot.Interval)
        {
            // Form bị treo một lúc (kéo cửa sổ…): không phát bù một loạt.
            _nextAtMs = nowMs + snapshot.Interval;
        }

        if (nowMs - _calmSinceMs >= CalmMs && Target > MinTarget)
        {
            Target--;
            _calmSinceMs = nowMs;
        }
```

- Mỗi gói được "giữ trên màn hình" một khoảng `hold` = `Interval` của snapshot (ví dụ 150 ms ở tốc độ Bình thường, theo chú thích trong code).
- Còn nhiều gói hơn `Target` (mạng vừa xả một loạt) thì `hold` chỉ còn 75% interval: rắn đi nhanh hơn một chút cho tới khi đuổi kịp, vẫn đi liền từng ô, không nhảy ô.
- Nếu form bị treo lâu (kéo cửa sổ) thì đặt lại mốc, không phát bù một loạt gói.
- Chạy êm liên tục `CalmMs` (5 giây) thì giảm `Target` một nấc để bớt trễ.

**Liên kết:** `LanClientSession.Buffer` chứa bộ đệm; `LanGameForm.OnClientTick` gọi `Buffer.Next(now)` mỗi 10 ms (Timer của form khách), gói lấy ra được áp bằng `TryApply` rồi vẽ. Hết ván thì `TakeLast()`. HUD máy khách hiện "đệm" bằng `Buffer.Target`. Thời gian `nowMs` truyền từ ngoài để test được (có `SnapshotBufferTests`).

**Kiến thức môn học:** `Queue<T>` (`Enqueue`, `Dequeue`, `Peek`), thuộc tính chỉ đọc từ ngoài (`private set`), thiết kế lớp thuần không phụ thuộc giao diện để unit test.

### Câu hỏi vấn đáp có thể gặp

- **Hỏi:** Sao hai máy luôn thấy cùng một ván, không bị lệch?
  - **Đáp:** Chỉ máy chủ chạy `GameEngine` và gọi `Tick()`, nên chỉ có một nguồn sự thật. Máy khách chỉ gửi phím lên và nhận `GameSnapshot` về, áp vào một engine chỉ để vẽ, không bao giờ tự tick. Số ngẫu nhiên (vị trí mồi) chỉ sinh ở máy chủ.
- **Hỏi:** Đọc socket bị chặn, sao giao diện không đơ? Sao không bị lỗi cross-thread?
  - **Đáp:** Mỗi `LineConnection` có một `Thread` nền (`IsBackground = true`) chỉ làm việc đọc từng dòng rồi `Enqueue` vào hàng đợi trong `lock`. Timer trên luồng giao diện gọi `Poll` → `ReceiveAll()` lấy hết ra. Luồng nền không bao giờ chạm control, nên không có lỗi cross-thread. Đây là producer–consumer của chương 8.
- **Hỏi:** Làm sao biết máy kia mất kết nối khi rút dây mạng?
  - **Đáp:** TCP không tự báo ngay, nên hai máy gửi `Ping` mỗi 1000 ms (`PingIntervalMs`). Trong `Poll`, nếu quá 5000 ms (`TimeoutMs`) không nhận được thông điệp nào thì coi là mất kết nối, ghi lý do và đóng socket. Sảnh hiện lý do rồi về menu.
- **Hỏi:** `SnapshotBuffer` để làm gì? Khi nào nó bỏ gói?
  - **Đáp:** Để rắn ở máy khách đi đều dù gói tới không đều. Bộ đệm giữ sẵn `Target` gói (1 đến 4), nhả mỗi gói cách nhau một `Interval`. Hết gói giữa chừng thì tăng `Target`; êm 5 giây thì giảm. Gói dồn nhiều hơn `Target` thì phát nhanh hơn (75% interval) để đuổi kịp. Chỉ khi dồn quá 5 gói (`MaxTarget + 1`) mới bỏ gói cũ.
- **Hỏi:** Một thông điệp trên mạng trông thế nào? Làm sao biết đâu là hết một thông điệp?
  - **Đáp:** Mỗi thông điệp là một `LanMessage` đổi thành JSON một dòng bằng `System.Text.Json`, enum ghi bằng tên, trường null không ghi. Gửi bằng `StreamWriter.WriteLine`, nhận bằng `StreamReader.ReadLine`, nên ký tự xuống dòng `\n` là dấu hết thông điệp.
- **Hỏi:** Hai máy chạy hai phiên bản game khác nhau thì sao?
  - **Đáp:** `GameSnapshot` có số `Version`. `ApplySnapshot` thấy khác phiên bản thì ném `ArgumentException`; `LanClientSession.TryApply` bắt lỗi, gửi `Bye` và ngắt với lý do rõ ràng ("hai máy có thể chạy hai phiên bản game khác nhau") thay vì văng chương trình.

## Phần 6 – Màn chơi, vẽ bàn chơi và âm thanh (UI)

Phần này là lớp giao diện của ván chơi: điểm vào chương trình (`Program.cs`), form ván chơi trên một máy (`GameForm`), control vẽ bàn chơi (`BoardControl` và bảng màu `BoardPalette`), hai form chơi LAN (`LanLobbyForm`, `LanGameForm`), tiếng hiệu ứng (`GameAudio`) và nhạc nền (`GameMusic`). Các form menu, chọn chế độ, kết quả, điểm cao và các lớp `Retro*` thuộc phần khác, ở đây chỉ nhắc tên khi có liên kết.

Nguyên tắc chung: giao diện không chứa luật chơi. Luật nằm hết trong `GameEngine` (Core). Form chỉ làm ba việc: nhận phím rồi đưa cho controller, gọi `engine.Tick()` theo nhịp `Timer`, rồi gọi `Invalidate()` để `BoardControl` vẽ lại theo trạng thái mới. Vòng lặp một tick: `Timer.Tick` → `GameEngine.Tick()` → engine phát sự kiện (ăn mồi, rắn chết, hết ván) → form phát tiếng, cập nhật điểm → `BoardControl.Invalidate()` → Windows gọi `OnPaint` vẽ lại.

### Program.cs (17 dòng)

**Vai trò:** Điểm vào của chương trình: khởi tạo cấu hình WinForms rồi mở menu chính.

**Thành phần chính:**
- `[STAThread] static void Main()` – hàm chạy đầu tiên. `STAThread` là yêu cầu của WinForms (luồng giao diện chạy kiểu single-threaded apartment).
- `ApplicationConfiguration.Initialize()` – bật cấu hình mặc định của dự án (DPI cao, font mặc định...).
- `Application.Run(new MainMenuForm())` – mở form menu chính và chạy vòng lặp thông điệp; đóng menu là thoát game.

Trích `Program.cs` dòng 10–17:

```csharp
    [STAThread]
    static void Main()
    {
        // ...
        ApplicationConfiguration.Initialize();
        Application.Run(new MainMenuForm());
    }    
```

- `Application.Run` giữ chương trình chạy cho tới khi form chính đóng.
- Mọi form khác (`GameForm`, `LanLobbyForm`...) được mở từ `MainMenuForm` bằng `ShowDialog()`.

**Liên kết:** `MainMenuForm` (phần khác) mở `GameForm` khi bấm Chơi và `LanLobbyForm` khi bấm Chơi LAN.

**Kiến thức môn học:** cấu trúc chương trình WinForms, `Application.Run`, thuộc tính `[STAThread]`.

### GameForm.cs (580 dòng) và GameForm.Designer.cs (45 dòng)

**Vai trò:** Form của một ván chơi trên một máy (một người, nhiều người cùng bàn phím, đấu với bot, xem bot chơi, đánh boss). Form tạo `GameEngine`, gắn controller cho từng rắn, chạy `Timer`, nhận phím, phát âm thanh, và khi hết ván thì đóng lại với `DialogResult.OK` để menu mở màn kết quả. File `GameForm.Designer.cs` do Visual Studio sinh: chỉ đặt `ClientSize = 782 × 553`, `Text = "Rắn Săn Mồi"`, `AutoScaleMode.Font`; mọi control còn lại tạo bằng code.

**Thành phần chính:**
- Kế thừa `RetroForm` (phần khác; lớp nền có `DoubleBuffered = true`, phím F11 toàn màn hình).
- Trường chính: `_engine` (`GameEngine`), `_board` (`BoardControl`), `_timer` (`System.Windows.Forms.Timer`), `_controllers` (`Dictionary<PlayerKind, KeyboardController>`), `_scoreLabel`, `_bossHpBar` (`ProgressBar`), `_bossHpLabel`, `_bossRule`.
- Hằng số: `GameOverDelayMs = 1500`, `BossDefeatedDelayMs = 2000` – hết ván thì dừng chừng ấy ms (hiện chữ "GAME OVER"/"HẠ ĐƯỢC BOSS!") rồi mới đóng form. `_closeTimer` là Timer đếm thời gian này.
- Kết quả cho menu đọc: `FinalScore`, `Scores`, `Winner`, `BossDefeated`, `IsCooperative`.
- Hàm khởi tạo `GameForm(GameSettings settings)`:
  - Tạo engine với `GameOverDelayMs = BoardControl.DeathBlinkMs` (2000 ms) để rắn chết kịp nhấp nháy trước khi hết ván.
  - Đăng ký sự kiện engine: `SnakeDied`, `FoodEaten`, `GameOver`, `ScoreChanged`; nếu có `BossRule` thì thêm `BossDamaged`, `AttackStarted`, `BossEnraged`.
  - Duyệt `settings.Players`: `Arrows`/`Wasd` → `KeyboardController`; `BotEasy` → `AiController(new GreedyBot())`; `BotMedium` → `BfsBot`; `BotHard` → `HamiltonBot`. Không có người chơi bàn phím nào thì là chế độ xem bot (`_isWatchMode`).
  - Gọi `_engine.Start()` sớm để lúc chờ sẵn sàng người chơi đã thấy mồi, boss.
  - Thêm `_board` (Dock Fill) rồi `_scoreLabel` (Dock Top, cao 36); có boss thì thêm thanh máu boss (`TableLayoutPanel` 3 cột, cột giữa là `FlowLayoutPanel` chứa nhãn, `ProgressBar` rộng 260 và số máu).
  - Tạo `_timer` với `Interval = _engine.Interval`, gắn `OnTimerTick`. Có người chơi thì chưa chạy Timer mà chờ sẵn sàng; xem bot thì chạy ngay.
- `OnTimerTick` – vòng lặp game (xem đoạn trích).
- `ProcessCmdKey` – xử lý mọi phím: M bật/tắt âm thanh, V hiện/ẩn đường đi bot, P tạm dừng, Esc thoát, `+`/`-` đổi tốc độ khi xem bot, mũi tên và WASD điều khiển rắn.
- Hàng đợi phím: mũi tên gọi `_controllers[PlayerKind.Arrows].Enqueue(hướng)`, WASD gọi `Enqueue` của `PlayerKind.Wasd`. `KeyboardController` (Core) giữ tối đa 3 hướng, bỏ hướng trùng hướng cuối; engine lấy một hướng mỗi tick. Bấm hai phím nhanh trong một tick không bị mất phím.
- `HandleStartKey`, `UpdateStartPrompt` – màn chờ đầu ván: một người thì hiện "NHẤN SPACE ĐỂ BẮT ĐẦU"; nhiều người thì "SẴN SÀNG x/y", mỗi người nhấn phím di chuyển của mình. Đủ người thì xoá chữ phủ và `_timer.Start()`.
- `UpdateScoreDisplay` – ghi "Rắn n: điểm" kèm hiệu ứng đang có và số giây còn lại (`RemainingTicks * Interval / 1000`); khiên chỉ ghi tên vì không có hạn; xem bot thì ghi thêm tốc độ xem; cập nhật thanh máu boss.
- Các handler âm thanh: `OnFoodEaten` (mồi thường → `GameSound.Eat`, mồi khác → `SpecialFood`), `OnSnakeDied` → `Death`, `OnBossDamaged` → `BossHit`, `OnBossAttackStarted` → `BossAttack`, `OnBossEnraged` → `BossEnraged`.
- `OnGameOver`, `ShowEndOverlay`, `CloseWithResult` – kết thúc ván (xem đoạn trích).
- `UpdateMusic` – chọn bài nhạc theo trạng thái ván qua `GameMusic.ForGame`, tạm dừng thì nhạc dừng tại chỗ.
- `ApplyTimerInterval` – ván thường: `_timer.Interval = _engine.Interval`. Xem bot: chia cho hệ số trong `_speedLevels = { 0.5, 1.0, 2.0, 4.0, 8.0, 16.0 }` và kẹp trong 5–1000 ms.
- `OnFormClosed` – dừng và giải phóng Timer, font, tắt nhạc ván (`GameMusic.StopGameMusic()`), huỷ đăng ký mọi sự kiện.

Trích `UI/GameForm.cs` dòng 219–234:

```csharp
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

- Mỗi lần Timer chạy: hết ván rồi thì thôi; không thì gọi `_engine.Tick()` – toàn bộ luật chơi nằm trong hàm này.
- Cập nhật nhạc và dòng điểm (hiệu ứng có thời gian đếm ngược nên cập nhật mỗi tick).
- `_board.Invalidate()` báo cho Windows là bàn cần vẽ lại; Windows sẽ gọi `OnPaint` của `BoardControl`.
- Ăn mồi làm game nhanh dần, engine giảm `Interval`, nên sau mỗi tick đặt lại `_timer.Interval`.

Trích `UI/GameForm.cs` dòng 275–295:

```csharp
                case Keys.P:
                    if (_engine.State != GameState.GameOver)
                    {
                        _engine.TogglePause();

                        if (_engine.State == GameState.Paused)
                            _timer.Stop();
                        else
                            _timer.Start();

                        UpdateMusic();

                        _board.Invalidate();
                    }
                    return true;

                case Keys.Escape:
                    _timer.Stop();
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return true;
```

- Đoạn này nằm trong `ProcessCmdKey`. Dùng `ProcessCmdKey` chứ không dùng `KeyDown` vì phím mũi tên thường bị control giữ lại để chuyển focus; `ProcessCmdKey` bắt phím trước khi điều đó xảy ra. Trả về `true` nghĩa là "đã xử lý xong phím này".
- P: engine đổi `Playing` ↔ `Paused`, đồng thời dừng hoặc chạy lại Timer, nhạc dừng tại chỗ. Vẽ lại để `BoardControl` hiện chữ "TẠM DỪNG".
- Esc: dừng Timer, đặt `DialogResult.Cancel` rồi đóng; menu hiểu là người chơi bỏ ván, không mở màn kết quả.
- Đầu hàm (dòng 249–262): nếu đang dừng sau khi hết ván (`_closeTimer` khác null) thì Esc/Enter/Space xem kết quả ngay; nếu đang chờ sẵn sàng thì chuyển phím cho `HandleStartKey`.

Trích `UI/GameForm.cs` dòng 476–498:

```csharp
        private void OnGameOver(object? sender, GameOverEventArgs e)
        {
            BossDefeated = _bossRule?.Boss?.IsDefeated ?? false;
            _playerWon = BossDefeated || e.Winner?.Controller is KeyboardController;
            // ...
            Winner = e.Winner;
            Scores = _engine.Snakes.Select(s => s.Score).ToList();
            FinalScore = _engine.Snakes.Sum(snake => snake.Score);
            _timer.Stop();
            UpdateMusic();
            UpdateScoreDisplay();
            ShowEndOverlay(e.Winner);
            _board.Invalidate();

            _closeTimer = new System.Windows.Forms.Timer
                { Interval = BossDefeated ? BossDefeatedDelayMs : GameOverDelayMs };
            _closeTimer.Tick += (_, _) => CloseWithResult();
            _closeTimer.Start();
        }
```

- Engine phát sự kiện `GameOver`; form ghi lại kết quả: hạ boss chưa, người chơi có thắng không (bot thắng thì tính là thua), điểm từng rắn, tổng điểm. Phần lược: người chơi thắng thì phát `GameSound.Win`.
- Dừng Timer chính, tắt nhạc, hiện chữ phủ bàn ("HẠ ĐƯỢC BOSS!" màu vàng hoặc "GAME OVER" màu đỏ; nhiều rắn thì ghi rắn nào thắng).
- Tạo `_closeTimer` chờ 2000 ms (hạ boss) hoặc 1500 ms rồi gọi `CloseWithResult()`.
- `CloseWithResult()` phát tiếng thua nếu không thắng (phát lúc rời bàn để không cắt tiếng rắn chết), đặt `DialogResult = DialogResult.OK` rồi `Close()`. `MainMenuForm` thấy `OK` thì mở `GameOverForm` (một người) hoặc `MultiplayerGameOverForm` (nhiều rắn).

**Liên kết:** `GameEngine`, `KeyboardController`, `AiController` + các bot (Core, AI); `BoardControl` để vẽ; `GameAudio`, `GameMusic` để phát tiếng và nhạc; `MainMenuForm` mở form này bằng `ShowDialog()` và đọc `DialogResult`, `Scores`, `Winner`, `FinalScore`, `BossDefeated`.

**Kiến thức môn học:** `Timer.Tick`, `Interval`, `Start/Stop`; sự kiện và `EventHandler<T>` (đăng ký `+=`, huỷ `-=`); ghi đè `ProcessCmdKey`; `ShowDialog`/`DialogResult`; `Dock`, `TableLayoutPanel`, `FlowLayoutPanel`, `ProgressBar`, `Label`; `Invalidate`; LINQ (`Select`, `Sum`, `string.Join`); partial class với file Designer.

### BoardControl.cs (728 dòng)

**Vai trò:** Control tự vẽ bàn chơi: lưới, rắn, mồi, tường, đường đi của bot, boss, đạn, ô boss sắp đánh, và chữ phủ bàn. Control chỉ đọc trạng thái của `GameEngine` rồi vẽ, không sửa gì trong ván. Ván thường và cả hai máy LAN đều dùng chung control này.

**Thành phần chính:**
- Kế thừa `Panel`. Hàm khởi tạo nhận `GameEngine`, bật `DoubleBuffered = true` (chống nhấp nháy), `ResizeRedraw = true` (đổi cỡ cửa sổ thì vẽ lại), `Dock = DockStyle.Fill`.
- `ShowPlannedPath` – bật/tắt vẽ đường đi dự kiến của rắn bot (phím V).
- `OverlayTitle`, `OverlayDetail`, `OverlayColor` – chữ lớn phủ bàn (màn chờ, đếm ngược LAN, "GAME OVER") và dòng phụ bên dưới; `null` thì không vẽ. Có `[DesignerSerializationVisibility(Hidden)]` để Designer không lưu các thuộc tính này.
- `DeathBlinkMs = 2000` – rắn chết nhấp nháy 2 giây rồi biến mất. `DeathBlinkStepMs = 150` – mỗi nhịp nhấp nháy. `_deathTimes` ghi lúc thấy từng rắn chết (theo `Id`). `_deathTimer` (50 ms) gọi `Invalidate()` để vẫn vẽ lại khi ván đã dừng tick.
- `OnPaintBackground` – tô nền ngoài bàn và tô phần trong bàn sáng hơn một chút để thấy mép bàn.
- `OnPaint` – tính kích thước ô rồi gọi các hàm vẽ theo thứ tự.
- Các hàm vẽ: `DrawBossRuleCells`, `DrawWall`, `DrawFood`, `DrawPlannedPaths`, `DrawSnake`, `DrawBullets`, `DrawBoss`, `DrawGrid`, `DrawPauseTitle`, `DrawOverlay`. `FoodGlowColor` chọn màu quầng sáng theo loại mồi.
- `Dispose(bool)` – giải phóng `_deathTimer`.

Trích `UI/BoardControl.cs` dòng 94–103:

```csharp
        Grid grid = _game.Grid;

        // Width và Height khác nhau nên ô hình chữ nhật. Dùng cellSize để vẽ ô vuông.
        float cellSize = Math.Min((float)ClientSize.Width / grid.Width,
            (float)ClientSize.Height / grid.Height);

        float boardWidth = cellSize * grid.Width;
        float boardHeight = cellSize * grid.Height;
        float offsetX = (ClientSize.Width - boardWidth) / 2f;
        float offsetY = (ClientSize.Height - boardHeight) / 2f;
        var boardBounds = new RectangleF(offsetX, offsetY, boardWidth, boardHeight);
```

- **Cách tính `cellSize`:** lấy chiều rộng control chia số cột, chiều cao chia số hàng, chọn số nhỏ hơn. Nhờ vậy ô luôn vuông và cả bàn luôn lọt trong control.
- Bàn thường không lấp kín control, nên tính `offsetX`, `offsetY` để đặt bàn ở giữa; phần thừa hai bên là nền.
- Đổi ô (x, y) sang pixel: `offsetX + x * cellSize`, `offsetY + y * cellSize`. Kích thước ô tính lại mỗi lần vẽ, nên phóng to cửa sổ hay toàn màn hình thì bàn tự to theo.

Trích `UI/BoardControl.cs` dòng 121–140:

```csharp
        // Vẽ sau che vẽ trước
        // Vẽ các ô đặc biệt trong BossRule
        if (bossRule is not null)
            DrawBossRuleCells(e, cellSize, offsetX, offsetY, bossRule);
        DrawWall(e, cellSize, offsetX, offsetY, wallBrush);
        DrawFood(e, cellSize, offsetX, offsetY, poisonFoodBrush, portalColors);
        DrawPlannedPaths(e, cellSize, offsetX, offsetY, snakeColors);
        DrawSnake(e, cellSize, offsetX, offsetY, shieldPen, snakeColors);


        // Vẽ đạn
        if (bossRule is not null)
            DrawBullets(e, cellSize, offsetX, offsetY, bossRule);

        // Vẽ Boss
        if (bossRule?.Boss is Boss boss)
            DrawBoss(e, cellSize, offsetX, offsetY, boss);

        // Vẽ các đường dọc và ngang
        DrawGrid(e, grid, cellSize, boardWidth, boardHeight, offsetX, offsetY, gridPen);
```

**Thứ tự vẽ trong `OnPaint`** (vẽ sau che vẽ trước):
1. Ô boss sắp đánh (viền đỏ, nhấp nháy theo `(TickCount / 3) % 2`) và ô boss đang đánh (đỏ đặc, có quầng sáng) – chỉ khi có `BossRule`.
2. Tường: khối xanh tối, viền xanh, có vạch chéo.
3. Mồi: mỗi loại một hình (mồi thường tròn đỏ có chấm sáng; độc tím có dấu X; cổng tròn theo màu cặp `PairId` viền trắng; vàng; tia chớp; băng; khiên; bóng ma; mồi đạn hình lục giác vàng). Dưới mỗi mồi có quầng sáng.
4. Đường đi dự kiến của bot (chỉ khi `ShowPlannedPath` bật, lấy từ `AiController.PlannedPath`).
5. Rắn.
6. Đạn (viên tròn xanh lơ lõi trắng).
7. Boss (khối tím neon vát góc, mắt vuông, hàm răng cưa; nổi giận thì đỏ, quầng sáng đập theo nhịp, có lông mày xếch).
8. Lưới.
9. Cuối cùng (dòng 143–150): đang tạm dừng thì phủ tối bàn và vẽ chữ "TẠM DỪNG"; nếu không và có `OverlayTitle` thì vẽ chữ phủ bàn.

Trích `UI/BoardControl.cs` dòng 348–363:

```csharp
            // Lượt 2: từng đốt, vẽ từ đuôi lên để đầu nằm trên cùng.
            for (int i = snake.Body.Count - 1; i >= 0; i--)
            {
                SnakeGame.Core.Point point = snake.Body[i];
                var cell = new RectangleF(
                    offsetX + point.X * cellSize + inset,
                    offsetY + point.Y * cellSize + inset,
                    cellSize - 2 * inset,
                    cellSize - 2 * inset);

                // Đầu rắn và thân rắn.
                BoardPalette.PixelCell(e.Graphics, cell,
                    Color.FromArgb(alpha, i == 0 ? headColor : bodyColor));

                if (hasShield)
                    e.Graphics.DrawRectangle(shieldPen,
                        cell.X, cell.Y, cell.Width, cell.Height);
            }
```

- Đây là lượt vẽ thứ hai trong `DrawSnake`; lượt một vẽ quầng sáng quanh cả con rắn (rắn chết không có quầng).
- Duyệt thân từ đuôi (`Count - 1`) về đầu (`0`), nên đầu vẽ sau cùng, nằm trên.
- Mỗi đốt thụt vào `inset` để thấy rõ từng ô kiểu pixel. Đầu (`i == 0`) dùng màu sáng hơn thân (`BoardPalette.HeadOf`).
- `alpha` quyết định độ trong: rắn chết nhấp nháy xám (nhịp lẻ alpha 40) trong `DeathBlinkMs` rồi không vẽ nữa; bóng ma alpha 100; bất tử sau khi vỡ khiên thì tick chẵn alpha 60 (nhấp nháy). Có khiên thì vẽ thêm viền khiên.
- Màu rắn theo `Id % 4` trong `BoardPalette.SnakeColors` (xanh lá, xanh lơ, hồng, vàng).

**Liên kết:** đọc `GameEngine` (`Grid`, `Snakes`, `Foods`, `Walls`, `Rules`, `State`, `TickCount`), `BossRule` và `Boss` (Core/Bosses), `AiController` (AI). Dùng màu và hàm vẽ của `BoardPalette`, font của `RetroFonts`, màu của `RetroTheme`. `GameForm` và `LanGameForm` tạo control này và gọi `Invalidate()` sau mỗi tick.

**Kiến thức môn học:** ghi đè `OnPaint`/`OnPaintBackground`, `Invalidate`, `DoubleBuffered`, `ResizeRedraw`; GDI+ (`Graphics`, `Pen`, `SolidBrush`, `FillRectangle`, `FillEllipse`, `FillPolygon`, `DrawLine`); `using var` để giải phóng bút và cọ; `Timer` phụ để vẽ hiệu ứng theo thời gian thật.

### BoardPalette.cs (146 dòng)

**Vai trò:** Gom toàn bộ màu và các hàm vẽ hiệu ứng neon của bàn chơi về một chỗ, để `BoardControl` chỉ cần gọi tên màu; đổi tông màu thì sửa ở đây.

**Thành phần chính:**
- Màu: `Background`, `BoardFill`, `GridLine` (xanh rất mờ), `Shield`, `Food` (đỏ), `PoisonFill`/`PoisonMark` (tím), `WallFill`/`WallEdge`, `Dead` (xám), `Boss` (tím neon), `BossEnraged` (đỏ), `Danger`, `Bullet` (xanh lơ).
- `SnakeColors` – 4 màu rắn theo id; `PortalColors` – 4 màu cặp cổng.
- `HeadOf(Color body)` – màu đầu rắn = pha màu thân với trắng 45%.
- `Blend(a, b, amount)` – pha hai màu theo tỉ lệ.
- `Glow(...)` – vẽ quầng sáng bằng 3 lớp trong suốt to dần, mờ dần.
- `PixelCell(...)` – vẽ một ô kiểu pixel: ruột màu, mép trên sáng, mép dưới tối.
- `GlowText(...)` – vẽ chữ giữa bàn có viền phát sáng (dùng `GraphicsPath`, 3 lớp viền rộng 14/8/4 với độ đậm 30/55/90, rồi tô chữ).

Trích `UI/BoardPalette.cs` dòng 91–104:

```csharp
    public static void Glow(Graphics g, RectangleF rect, Color color, float spread,
        int strength = 46, bool round = false)
    {
        const int layers = 3;
        for (int i = layers; i >= 1; i--)
        {
            float grow = spread * i / layers;
            RectangleF r = RectangleF.Inflate(rect, grow, grow);
            using var brush = new SolidBrush(Color.FromArgb(strength / i, color));
            if (round)
                g.FillEllipse(brush, r);
            else
                g.FillRectangle(brush, r);
        }
    }
```

- GDI+ không có bộ lọc làm mờ, nên giả quầng sáng bằng cách chồng 3 hình trong suốt.
- Lớp ngoài cùng (`i = 3`) to nhất và mờ nhất (độ đậm `strength / 3`), lớp trong cùng nhỏ nhất và đậm nhất.
- `round = true` thì vẽ hình tròn (mồi, đạn), không thì hình chữ nhật (đốt rắn, ô nguy hiểm). Chú thích trong code: cách này rẻ, vẽ trăm ô mỗi khung hình vẫn nhẹ.

**Liên kết:** `BoardControl` dùng mọi màu và hàm trong lớp này. Một số màu lấy từ `RetroTheme` (phần khác) để bàn chơi cùng tông với các form.

**Kiến thức môn học:** lớp `static`, `static readonly`, `Color.FromArgb` với kênh alpha, `GraphicsPath`, `SmoothingMode.AntiAlias`, `StringFormat`.

### GameAudio.cs (87 dòng)

**Vai trò:** Phát tiếng hiệu ứng `.wav` (ăn mồi, chết, boss, thắng, thua) và giữ công tắc bật/tắt âm thanh của cả game.

**Thành phần chính:**
- `enum GameSound` – 8 tiếng: `Eat`, `SpecialFood`, `Death`, `BossHit`, `BossAttack`, `BossEnraged`, `Win`, `Lose`.
- `Enabled` – bật/tắt âm thanh (phím M). Giá trị lưu trong `UserSettings.Current.SoundEnabled` và `Save()` ngay, nên mở lại game vẫn nhớ. Đổi giá trị thì gọi `GameMusic.Refresh()` để tắt/bật cả nhạc nền.
- `Players` – `Dictionary<GameSound, SoundPlayer>`, nạp một lần từ thư mục `Resources/Audio` cạnh file chạy (`eat.wav`, `special-food.wav`, `death.wav`, `boss-hit.wav`, `boss-attack.wav`, `boss-enraged.wav`, `win.wav`, `lose.wav`). File lỗi (`IOException`) thì chỉ ghi `Debug.WriteLine`, game vẫn chạy.
- `Preload()` – chạm vào `Players` để nạp sẵn file (lần đầu nạp mất vài chục ms); `LanGameForm` gọi khi mở để tiếng đầu tiên không làm khựng.
- `PlaySound(GameSound)` – phát nếu đang bật và có file.

Trích `UI/GameAudio.cs` dòng 27–38:

```csharp
        public static bool Enabled
        {
            get => UserSettings.Current.SoundEnabled;
            set
            {
                if (UserSettings.Current.SoundEnabled == value)
                    return;
                UserSettings.Current.SoundEnabled = value;
                UserSettings.Current.Save();
                GameMusic.Refresh();
            }
        }
```

Trích `UI/GameAudio.cs` dòng 79–85:

```csharp
        public static void PlaySound(GameSound sound)
        {
            if (Enabled && Players.TryGetValue(sound, out var player))
            {
                Players[sound].Play();
            }
        }
```

- `Enabled` là thuộc tính có `get`/`set` tự viết: đọc và ghi thẳng vào cài đặt người dùng, không có trường riêng.
- `SoundPlayer.Play()` phát không chặn (game không đứng chờ tiếng phát xong). `SoundPlayer` chỉ phát một âm một lúc, âm sau cắt âm trước, nên nhạc nền phải dùng cách khác (`GameMusic`).
- **Lưu ý:** `GameAudio` không tự đăng ký sự kiện của engine. Chính `GameForm` (và `LanGameForm` ở máy chủ) đăng ký `FoodEaten`, `SnakeDied`, `GameOver`, `BossDamaged`... rồi trong handler gọi `GameAudio.PlaySound(...)`. Máy khách LAN không có sự kiện, nên so hai snapshot liên tiếp để biết khi nào phát tiếng (`LanGameForm.SoundsBetween`).

**Liên kết:** `GameForm`, `LanGameForm` gọi `PlaySound`; `UserSettings` (phần khác) lưu lựa chọn; `GameMusic.Refresh()` được gọi khi bật/tắt.

**Kiến thức môn học:** `SoundPlayer` (`System.Media`), lớp `static`, thuộc tính có `get`/`set`, `Dictionary`, `enum`, bắt `IOException`, `Path.Combine` với `AppContext.BaseDirectory`.

### GameMusic.cs (186 dòng)

**Vai trò:** Phát nhạc nền lặp lại: màn chờ (menu, chọn chế độ, hướng dẫn, điểm cao, sảnh LAN), ván thường, ván boss, boss nổi giận. Dùng MCI của Windows qua P/Invoke vì `SoundPlayer` không phát song song được với tiếng hiệu ứng.

**Thành phần chính:**
- `enum MusicTrack` – `None` (im lặng), `Menu`, `Normal`, `Boss`, `BossEnraged`.
- `Volume = 450` – âm lượng MCI trong thang 0–1000, nhỏ hơn tiếng hiệu ứng.
- `Files` – `music-menu.mp3`, `music-normal.wav` (bài 13 giây, để WAV cho chỗ lặp liền), `music-boss.mp3`, `music-boss-enraged.mp3`.
- Trạng thái: `_wanted` (bài muốn phát), `_paused`, `_playing` (bài đang phát thật), `_pausedTrack` (bài đang dừng tại chỗ), `Opened` (các bài đã mở).
- `ForGame(state, ending, hasBoss, bossEnraged)` – chọn bài cho ván.
- `Play(track, paused)` – ghi bài muốn phát rồi `Refresh()`. Đang phát đúng bài đó thì phát tiếp, không quay về đầu.
- `StopGameMusic()` – tắt nhạc ván khi rời bàn chơi (nhạc menu đã bật lại thì để yên).
- `Refresh()` – đưa nhạc về đúng trạng thái mong muốn: tạm dừng thì gửi lệnh `pause`; phím M tắt thì dừng; đổi bài thì `stop` bài cũ, `seek`, `setaudio ... volume`, `play ... repeat`. Từ nhạc boss sang nhạc nổi giận thì bắt đầu ở đúng vị trí đang phát (hai bài cùng độ dài).
- `EnsureOpen(track)` – mở file một lần bằng lệnh `open "đường dẫn" type mpegvideo alias ...` rồi đặt đơn vị thời gian là mili giây. Thiếu file thì im lặng.
- `TryGetPosition` – hỏi vị trí đang phát bằng `status ... position`.
- `Alias(track)` – tên bí danh MCI, ví dụ `snake_music_boss`.
- `Send(command)` – gửi một lệnh MCI, lỗi thì ghi `Debug.WriteLine` và trả về `false`.
- `mciSendString` – hàm của `winmm.dll`, khai báo bằng `[DllImport]`.

Trích `UI/GameMusic.cs` dòng 56–60:

```csharp
    public static MusicTrack ForGame(GameState state, bool ending, bool hasBoss,
        bool bossEnraged) =>
        state == GameState.GameOver || ending ? MusicTrack.None
        : !hasBoss ? MusicTrack.Normal
        : bossEnraged ? MusicTrack.BossEnraged
        : MusicTrack.Boss;
```

- Hết ván hoặc đã chốt kết quả (rắn đang nhấp nháy chờ màn kết quả) thì im.
- Không có boss thì nhạc ván thường; có boss thì nhạc boss; boss nổi giận (dưới nửa máu) thì nhạc nổi giận.
- Tạm dừng không đổi bài: form gọi `Play(track, paused: true)` để nhạc dừng tại chỗ.

Trích `UI/GameMusic.cs` dòng 120–135:

```csharp
        if (target == MusicTrack.None || !EnsureOpen(target))
        {
            return;
        }

        string alias = Alias(target);
        if (!resume)
        {
            Send($"seek {alias} to {startAt}");
        }

        Send($"setaudio {alias} volume to {Volume}");
        if (Send($"play {alias} repeat"))
        {
            _playing = target;
        }
```

- Mở file nếu chưa mở. Không phải phát tiếp từ chỗ tạm dừng thì tua về `startAt` (0, hoặc vị trí của nhạc boss khi chuyển sang nhạc nổi giận).
- Đặt âm lượng rồi `play ... repeat` để lặp vô hạn. Lệnh thành công mới ghi `_playing`.

Trích `UI/GameMusic.cs` dòng 173–185:

```csharp
    private static bool Send(string command)
    {
        int error = mciSendString(command, null, 0, IntPtr.Zero);
        if (error != 0)
        {
            Debug.WriteLine($"MCI lỗi {error}: {command}");
        }

        return error == 0;
    }

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int mciSendString(string command, StringBuilder? returnValue,
        int returnLength, IntPtr callback);
```

- MCI điều khiển bằng chuỗi lệnh dạng chữ (`open`, `play`, `pause`, `stop`, `seek`, `status`). Trả về 0 là thành công.
- `[DllImport]` + `extern` là P/Invoke: gọi thẳng hàm C của Windows trong `winmm.dll`, không cần thư viện ngoài. `CharSet.Unicode` để đường dẫn có dấu tiếng Việt vẫn đúng.

**Liên kết:** `GameForm.UpdateMusic()` và `LanGameForm.UpdateMusic()` gọi `ForGame` rồi `Play`; `OnFormClosed` của hai form gọi `StopGameMusic()`. `RetroForm` (phần khác) gọi `Play(MusicTrack.Menu)` khi các màn chờ được kích hoạt. `GameAudio.Enabled` gọi `Refresh()`.

**Kiến thức môn học:** P/Invoke (`DllImport`, `extern`, `mciSendString`), lớp `static` giữ trạng thái, biểu thức điều kiện lồng nhau, `StringBuilder` nhận chuỗi trả về.

### LanLobbyForm.cs (489 dòng)

**Vai trò:** Sảnh chơi LAN. Một máy bấm Tạo phòng (hiện IP kèm tên card mạng, chờ người vào), máy kia nhập IP rồi bấm Vào phòng. Sảnh giữ kết nối suốt các ván, mở `LanGameForm` cho từng ván và màn kết quả sau mỗi ván. Timer của sảnh là nơi gọi `Poll` cho phiên mạng.

**Thành phần chính:**
- Lựa chọn của chủ phòng: `_modes` (mặc định `Classic`), `_map` (`Medium`), `_speed` (`Normal`), `_foodCount` (1). Nút "Chọn chế độ" mở `ModeSelectForm` (phần khác) để chọn như chơi đơn.
- Control: ô cổng `NumericUpDown` (1024–65535, mặc định 5050), nút Tạo phòng, ô chữ hiện danh sách IP, ô nhập IP, nút Vào phòng, nhãn trạng thái, nút Về menu. Bố cục bằng `TableLayoutPanel`, `GroupBox`, `FlowLayoutPanel`.
- `_timer` – `Timer` 15 ms, chạy suốt đời form.
- `_listener` (`LanHost`), `_host` (`LanHostSession`), `_client` (`LanClientSession`), cờ `_inRound`, `_hostWantsRound`, `_connecting`, `_roundsPlayed`.
- `OnHostClick` – mở cổng bằng `LanHost.Start`, liệt kê địa chỉ bằng `LanHost.GetLocalAddresses()` (card ảo ghi chú "thường không dùng được"), kèm lời nhắc tường lửa. Bấm lần nữa là Huỷ phòng.
- `OnJoinClick` (`async void`) – kết nối trong `Task.Run` để form không treo, tạo `LanClientSession` với tên `Environment.MachineName`.
- `DescribeConnectError` – đổi lỗi kết nối thành câu dễ hiểu (từ chối kết nối, sai địa chỉ, quá 3 giây...).
- `OnTimerTick` – vòng lặp mạng của sảnh.
- `StartRoundLater`, `RunHostRound`, `RunClientRound` – mở ván, màn kết quả, xử lý chơi lại.
- `CreateSettings()` – mỗi ván tạo `GameSettings` mới từ lựa chọn; đặt `Players = { Arrows, Wasd }` chỉ để ván được tính là nhiều người.
- `OnDisconnected` – dừng Timer, hiện hộp thoại "MẤT KẾT NỐI" kèm lý do (`RetroMessageBox`, phần khác) rồi đóng sảnh.
- `OnFormClosing` – đang kết nối thì không cho đóng (chờ tối đa 3 giây). `OnFormClosed` – giải phóng Timer, cổng, phiên.

Trích `UI/LanLobbyForm.cs` dòng 219–231:

```csharp
        try
        {
            // Kết nối chặn tới 3 giây, chạy ở luồng khác để form không bị treo.
            var connection = await Task.Run(() => LineConnection.Connect(ip, port));
            if (IsDisposed)
            {
                connection.Dispose();
                return;
            }

            _client = new LanClientSession(connection, Environment.TickCount64,
                Environment.MachineName);
            _btnJoin.Text = "Rời phòng";
            SetStatus($"Đã vào phòng {ip}:{port}. Chờ chủ phòng bắt đầu ván…");
```

- `LineConnection.Connect` có thể chặn tới 3000 ms. Chạy nó trong `Task.Run` và `await` thì luồng giao diện vẫn rảnh, form không bị "Not Responding".
- Sau `await`, code quay lại luồng giao diện nên sửa control (`_btnJoin.Text`) an toàn.
- Nếu người dùng đã đóng form trong lúc chờ (`IsDisposed`) thì bỏ kết nối vừa mở.

Trích `UI/LanLobbyForm.cs` dòng 264–282:

```csharp
    private void OnTimerTick(object? sender, EventArgs e)
    {
        long now = Environment.TickCount64;

        if (_listener is not null && _host is null)
        {
            var accepted = _listener.AcceptPending();
            if (accepted is not null)
            {
                _listener.Dispose(); // Phòng chỉ có 2 người: có khách rồi thì đóng cổng.
                _listener = null;
                _host = new LanHostSession(accepted, now);
                _hostWantsRound = true;
                SetStatus($"Đã có người vào từ {accepted.RemoteEndPoint}. Bắt đầu ván…");
            }
        }

        _host?.Poll(now);
        _client?.Poll(now);
```

- Đang mở phòng mà chưa có khách thì hỏi `AcceptPending()` (không chặn). Có khách thì đóng cổng và tạo `LanHostSession` (gửi `Welcome` ngay).
- Mỗi tick gọi `Poll` của phiên: lấy thông điệp, trả Ping, kiểm tra hết giờ. Timer này vẫn chạy khi form ván chơi hay màn kết quả đang mở, nên Ping và phát hiện mất kết nối không bị ngừng.
- Phần sau (dòng 284–309): đang trong ván thì thôi; mất kết nối thì `OnDisconnected`; máy chủ thấy khách sẵn sàng (`GuestReady`) thì mở ván; máy khách thấy snapshot mới chưa hết ván (`LatestSnapshot`) thì mở ván phía khách.

Trích `UI/LanLobbyForm.cs` dòng 313–327:

```csharp
    private void StartRoundLater(Action round)
    {
        _inRound = true;
        BeginInvoke(() =>
        {
            try
            {
                round();
            }
            finally
            {
                _inRound = false;
            }
        });
    }
```

- Ván được mở bằng `BeginInvoke` để `ShowDialog()` không chạy lồng bên trong Timer tick (chú thích trong code), mà chạy sau khi tick hiện tại xong.
- `_inRound` bật trong suốt ván và màn kết quả; `finally` đảm bảo luôn tắt cờ dù ván kết thúc kiểu gì.
- `RunHostRound`: `new LanGameForm(host, CreateSettings())` → `ShowDialog` → nếu `OK` thì mở `MultiplayerGameOverForm`; bấm Chơi lại thì chờ khách gửi `Ready`. `RunClientRound`: lấy snapshot đầu bằng `TakeLatestSnapshot()` → `new LanGameForm(client, first)` → kết quả → bấm Chơi lại thì `ClearRound()` và `SendReady()`. Không chơi tiếp thì `FinishRound` (rời phòng hoặc báo mất kết nối).

**Liên kết:** dùng `LanHost`, `LineConnection`, `LanHostSession`, `LanClientSession` (Network); mở `LanGameForm` cho từng ván; mở `ModeSelectForm`, `MultiplayerGameOverForm`, `RetroMessageBox` (phần khác). `MainMenuForm` mở sảnh bằng `ShowDialog()`.

**Kiến thức môn học:** `Timer.Tick`, `async`/`await` với `Task.Run`, `BeginInvoke`, `ShowDialog`/`DialogResult`, `try/finally`, `using`, `TableLayoutPanel`, `GroupBox`, `NumericUpDown`, `TextBox` nhiều dòng, sự kiện `KeyDown` (Enter trong ô IP bấm nút Vào phòng bằng `PerformClick`), ghi đè `OnFormClosing` với `e.Cancel`.

### LanGameForm.cs (562 dòng)

**Vai trò:** Một ván chơi LAN, dùng cho cả hai máy, vẽ bằng đúng `BoardControl` của ván thường. Máy chủ chạy engine thật và gửi snapshot mỗi tick; máy khách có engine chỉ để vẽ, lấy snapshot từ bộ đệm và áp vào.

**Thành phần chính:**
- `CountdownMs = 3000` – đếm ngược 3, 2, 1 trước mỗi ván, hiện bằng chữ phủ của `BoardControl`. Hai máy cùng đếm mà không cần thêm thông điệp: máy chủ gửi bàn ván mới rồi đếm, máy khách mở form khi nhận bàn đó rồi cũng đếm.
- Hai hàm khởi tạo:
  - Máy chủ `LanGameForm(LanHostSession host, GameSettings settings)` – tạo `GameEngine` (`GameOverDelayMs = BoardControl.DeathBlinkMs`), rắn 0 là `KeyboardController` của người ngồi máy chủ, rắn 1 là `host.StartRound()` (`NetworkController`); đăng ký sự kiện engine và boss; `_engine.Start()` rồi gửi ngay một snapshot để khách thấy bàn. Timer `Interval = _engine.Interval`.
  - Máy khách `LanGameForm(LanClientSession client, GameSnapshot first)` – `CreateViewEngine(first)`; Timer 10 ms.
  - Cả hai gọi hàm khởi tạo riêng: `ClientSize 900 × 640`, `MinimumSize 480 × 400`, `KeyPreview = true`, `GameAudio.Preload()`.
- `OnShown` – đặt mốc kết thúc đếm ngược, bật nhạc, chạy Timer.
- `OnHostTick` / `OnClientTick` – vòng lặp của từng phía.
- `OnHostGameOver` – dừng Timer, lưu điểm và rắn thắng, gửi snapshot cuối rồi `SendResult`, chờ đóng.
- `SoundsBetween(before, after)` – máy khách so hai snapshot để biết phát tiếng gì: rắn từ sống thành chết → `Death`; điểm tăng → `Eat` (mồi cũ ở đúng ô đầu rắn mới mà không phải mồi thường → `SpecialFood`); máu boss giảm hoặc số đạn giảm → `BossHit`; vừa xuống dưới nửa máu → `BossEnraged`; vừa vào giai đoạn `Attacking` → `BossAttack`. Mỗi loại tối đa một lần.
- `ProcessCmdKey` – Esc thoát (`Cancel`), M tắt tiếng máy mình, P chỉ chủ phòng tạm dừng được, mũi tên và WASD đều điều khiển rắn của mình.
- `UpdateHud` – "Rắn n (bạn/đối thủ): điểm [hiệu ứng]", máu boss, `ping ... ms`, máy khách thêm "đệm" (`Buffer.Target`).
- `CloseAfterDelay`, `ShowEndOverlay`, `CloseWith` – hết ván hiện "BẠN THẮNG!"/"GAME OVER" (đánh boss chung thì "HẠ ĐƯỢC BOSS!"/"GAME OVER"), chờ 1500 ms rồi đóng với `OK`. Mất kết nối thì đóng với `DialogResult.Abort`.
- Kết quả: `Scores`, `WinnerId` (null là hoà), `BossDefeated`, `IsCooperative`.

Trích `UI/LanGameForm.cs` dòng 201–222:

```csharp
        var host = _host!;
        long now = Environment.TickCount64;
        host.Poll(now); // Lấy phím mới nhất của khách ngay trước tick.
        if (!host.IsConnected)
        {
            CloseWith(DialogResult.Abort);
            return;
        }

        if (UpdateCountdown(now))
        {
            return; // Chưa hết đếm ngược: rắn đứng yên. Poll ở trên vẫn chạy nên Ping
                    // và mất kết nối vẫn được xử lý.
        }

        _engine.Tick(); // Đang tạm dừng thì engine tự bỏ qua.
        UpdateMusic();
        if (_engine.State != GameState.GameOver)
        {
            // Hết ván thì OnHostGameOver đã gửi gói cuối và kết quả.
            host.SendState(_engine.CreateSnapshot());
            _timer.Interval = _engine.Interval;
        }
```

- Máy chủ: trước mỗi tick gọi `Poll` để phím của khách vào `NetworkController` kịp tick này.
- Mất kết nối thì đóng form với `Abort`, sảnh hiện lý do.
- Đang đếm ngược thì chưa tick, rắn đứng yên.
- `Tick()` chạy luật chơi cho cả hai rắn, rồi `CreateSnapshot()` và gửi cho khách. Tốc độ đổi thì đặt lại `Interval`.

Trích `UI/LanGameForm.cs` dòng 257–274:

```csharp
        // Đọc mạng ngay tại đây thay vì chờ Timer của sảnh, bớt một nhịp trễ.
        client.Poll(now);
        UpdateCountdown(now); // Máy khách chỉ hiện số;
                              // rắn tự đứng yên vì máy chủ chưa tick.

        // Phát đều nhịp từ bộ đệm, không vẽ ngay gói mới nhất (xem SnapshotBuffer).
        if (client.Buffer.Next(now) is { } snapshot
            && client.TryApply(_engine, snapshot))
        {
            PlayClientSounds(snapshot);
            UpdateMusic();
            UpdateHud();
            _board.Invalidate();
        }

        if (!client.IsConnected)
        {
            CloseWith(DialogResult.Abort);
            return;
        }
```

- Máy khách: Timer 10 ms, mỗi lần đọc mạng rồi hỏi bộ đệm "đã tới lúc phát gói tiếp chưa".
- Có gói thì `TryApply` vào engine chỉ để vẽ, so với gói trước để phát tiếng, cập nhật nhạc, HUD và vẽ lại.
- Sau đó (dòng 276–288): nếu máy chủ đã báo `Result` thì lấy gói cuối bằng `Buffer.TakeLast()`, lưu điểm, rắn thắng và chờ đóng.

Trích `UI/LanGameForm.cs` dòng 409–440:

```csharp
        if (key == Keys.P && _host is not null
            && _engine.State != GameState.GameOver && !_counting)
        {
            // Chỉ chủ phòng tạm dừng được; máy khách thấy chữ TẠM DỪNG qua snapshot.
            _engine.TogglePause();
            _host.SendState(_engine.CreateSnapshot());
            // ...
        }
        // ...
        if (direction is Direction d)
        {
            if (_hostKeys is not null)
            {
                _hostKeys.Enqueue(d);
            }
            else
            {
                _client?.SendInput(d);
            }

            return true;
        }
```

- Tạm dừng chỉ ở máy chủ, vì chỉ máy chủ có engine thật. Gửi snapshot ngay để máy khách cũng hiện "TẠM DỪNG".
- Phím hướng: máy chủ đưa vào `KeyboardController` của rắn 0; máy khách gửi gói `Input` lên máy chủ. Máy khách không tự di chuyển rắn của mình.

**Liên kết:** `LanLobbyForm` tạo form này cho từng ván bằng `ShowDialog()` và đọc kết quả; dùng `LanHostSession`, `LanClientSession`, `SnapshotBuffer` (Network); `GameEngine.CreateSnapshot()`/`ApplySnapshot()` (Core); `BoardControl`, `GameAudio`, `GameMusic`.

**Kiến thức môn học:** `Timer.Tick`, ghi đè `OnShown`, `ProcessCmdKey`, `KeyPreview`, gọi hàm khởi tạo khác bằng `: this()`, `DialogResult` (`OK`, `Cancel`, `Abort`), LINQ (`ToDictionary`, `FirstOrDefault`, `Select`), pattern matching (`is { } snapshot`, `is { IsAlive: false }`).

### Câu hỏi vấn đáp có thể gặp

- **Hỏi:** Vòng lặp game chạy thế nào? Sao không dùng `while (true)`?
  - **Đáp:** Dùng `System.Windows.Forms.Timer`. Mỗi lần `Tick`, `GameForm` gọi `_engine.Tick()` rồi `_board.Invalidate()`. Timer chạy trên luồng giao diện nên sửa control an toàn và form không bị treo; `while (true)` sẽ chặn luồng giao diện. `Interval` lấy từ `_engine.Interval` và đặt lại sau mỗi tick vì ăn mồi làm game nhanh dần.
- **Hỏi:** Ô trên bàn tính kích thước thế nào khi đổi cỡ cửa sổ?
  - **Đáp:** Trong `OnPaint`, `cellSize = Math.Min(Width / số cột, Height / số hàng)`, nên ô luôn vuông và cả bàn lọt trong control; `offsetX`, `offsetY` căn bàn ra giữa. `ResizeRedraw = true` nên đổi cỡ là vẽ lại với `cellSize` mới.
- **Hỏi:** Sao bàn không bị nhấp nháy khi vẽ lại liên tục?
  - **Đáp:** `BoardControl` bật `DoubleBuffered = true`: vẽ vào bộ đệm trong bộ nhớ trước rồi mới đưa lên màn hình một lần. Form chỉ gọi `Invalidate()`, Windows tự gọi `OnPaint` khi rảnh.
- **Hỏi:** Sao dùng `ProcessCmdKey` mà không dùng sự kiện `KeyDown`? Bấm hai phím thật nhanh thì sao?
  - **Đáp:** Phím mũi tên thường bị control dùng để chuyển focus, `ProcessCmdKey` bắt phím trước bước đó. Phím không đổi hướng ngay mà vào hàng đợi của `KeyboardController` (tối đa 3 hướng, bỏ hướng trùng); engine lấy một hướng mỗi tick, nên bấm hai phím trong một tick không mất phím.
- **Hỏi:** Âm thanh nối với engine thế nào? Sao nhạc nền và tiếng hiệu ứng phát cùng lúc được?
  - **Đáp:** Engine phát sự kiện (`FoodEaten`, `SnakeDied`, `GameOver`, sự kiện của `BossRule`); `GameForm` đăng ký và gọi `GameAudio.PlaySound`, engine không biết gì về âm thanh. Tiếng hiệu ứng dùng `SoundPlayer`, nhưng `SoundPlayer` chỉ phát một âm một lúc, nên nhạc nền dùng MCI của Windows qua P/Invoke `mciSendString` trong `winmm.dll`, chạy song song và lặp được bằng `play ... repeat`.
- **Hỏi:** Hết ván thì màn kết quả mở ra như thế nào?
  - **Đáp:** Engine phát `GameOver`; `GameForm.OnGameOver` lưu điểm, dừng Timer, hiện chữ "GAME OVER" hoặc "HẠ ĐƯỢC BOSS!", rồi một Timer phụ chờ 1500 ms (hạ boss 2000 ms) mới đóng form với `DialogResult.OK`. `MainMenuForm` mở `GameForm` bằng `ShowDialog()`, thấy `OK` thì mở `GameOverForm` hoặc `MultiplayerGameOverForm`; Esc thì `DialogResult.Cancel`, không mở màn kết quả.

## Phần 7 – Các màn hình menu, kết quả, điểm cao

Phần này nói về các màn hình bao quanh ván chơi: menu chính, chọn chế độ, màn thua, màn kết quả nhiều người, bảng điểm cao, hướng dẫn, hộp hỏi thoát game. Kèm hai lớp lưu dữ liệu ra file JSON: `HighScoreManager` (bảng điểm cao) và `UserSettings` (nhớ bật/tắt âm thanh). Chương trình bắt đầu ở `Program.Main` bằng `Application.Run(new MainMenuForm())`. Từ menu, mọi màn khác được mở bằng `ShowDialog()`: menu đứng chờ tới khi màn con đóng, rồi đọc `DialogResult` để biết người chơi đã chọn gì (ví dụ `OK` là "Chơi lại", `Yes` là "Có, thoát").

Mọi form ở đây kế thừa `RetroForm` chứ không kế thừa thẳng `Form` (xem Phần 8). Vì vậy file `.Designer.cs` của các form vẫn là giao diện gốc do các thành viên kéo thả (nền trắng, font Segoe UI). Màu đen, chữ xanh neon, nút tự vẽ và vị trí mới đều được đặt lúc chạy, trong `RetroForm.OnLoad`. Khi đọc Designer cần nhớ: vị trí trong Designer không phải vị trí cuối cùng người chơi thấy.

### MainMenuForm.cs (207 dòng) và MainMenuForm.Designer.cs (254 dòng)

**Vai trò:** Màn hình đầu tiên của game. Là "trạm điều phối": mở màn chọn chế độ, chạy vòng lặp ván chơi, mở bảng điểm cao, hướng dẫn, sảnh LAN, và hỏi lại trước khi thoát.

**Thành phần chính:**
- `Playbtt` ("Chơi"), `LANbtt` ("Chơi LAN"), `BotWatchbtt` ("Xem bot chơi"), `HighScorebtt` ("Điểm Cao"), `Guidebtt` ("Hướng Dẫn"), `Exitbtt` ("Thoát"): sáu nút chính, mỗi nút gắn sự kiện `Click` trong Designer (riêng `LANbtt` gắn trong hàm dựng).
- `cboPlayers` (mục "1 người ", "2 người chung máy"), `cboBotNumber` ("0" đến "3"), `cboBotLevel` ("Dễ", "Trung bình", "Khó"): ba `ComboBox` kiểu `DropDownList` (chỉ chọn, không gõ). Hàm dựng đặt cả ba về `SelectedIndex = 0`.
- `TieuDetxt`: nhãn tiêu đề "Rắn Săn Mồi".
- Mọi control đặt `Anchor = AnchorStyles.None` nên nằm giữa khi form đổi cỡ.
- Sự kiện của form: `FormClosing += MainMenuForm_FormClosing`, `Load += MainMenuForm_Load` (hàm `Load` để trống).
- `LANbtt_Click`: mở `LanLobbyForm` bằng `ShowDialog`, trong lúc đó ẩn menu.
- `Playbtt_Click`: mở `ModeSelectForm`, nếu người chơi bấm "BẮT ĐẦU" thì lấy `Settings`, gán danh sách người chơi, rồi lặp ván chơi tới khi người chơi không chọn "Chơi lại".
- `TaoPlayers()`: dựng danh sách `PlayerKind`. Luôn có `PlayerKind.Arrows` (người 1, phím mũi tên); chọn "2 người" thì thêm `PlayerKind.Wasd`; sau đó thêm số bot theo `cboBotNumber`, mức theo `cboBotLevel`, không vượt `GameSettings.MaxPlayers`.
- `TaoBotXem()` và `BotWatchbtt_Click`: chế độ xem máy chơi. Chỉ có bot, ít nhất 1 bot (`Math.Clamp(cboBotNumber.SelectedIndex, 1, GameSettings.MaxPlayers)`). Hết ván một rắn thì hỏi bằng `RetroMessageBox.Ask` ("Xem lại" / "Về menu").
- `MainMenuForm_FormClosing`: hỏi lại bằng `ClosingForm` trước khi đóng game.

Trích `UI/MainMenuForm.cs` dòng 43–60:

```csharp
private void Playbtt_Click(object sender, EventArgs e)
{
    using var modeForm = new ModeSelectForm();

    if (modeForm.ShowDialog(this) != DialogResult.OK
        || modeForm.Settings is not GameSettings settings)
    {
        return;
    }


    settings.Players = TaoPlayers();

    this.Hide();

    bool choilai = true;
    bool nhieunguoi = settings.IsMultiplayer;

    while (choilai)
```

- `using var` bảo đảm form chọn chế độ được `Dispose` khi hàm kết thúc.
- `ShowDialog(this)` mở form chọn chế độ dạng hộp thoại, menu là chủ (owner).
- Kết quả khác `OK` (đóng cửa sổ bằng dấu X) hoặc `Settings` rỗng thì quay lại menu.
- Cú pháp `is not GameSettings settings` vừa kiểm tra khác null vừa đặt tên biến `settings`.
- `TaoPlayers()` đọc ba ô chọn trên menu để biết có mấy rắn, ai điều khiển.
- `this.Hide()` ẩn menu trong lúc chơi.

Trích `UI/MainMenuForm.cs` dòng 60–87:

```csharp
while (choilai)
{
    using GameForm game = new GameForm(settings);
    DialogResult KQGame = game.ShowDialog();

    if (KQGame == DialogResult.OK && nhieunguoi)
    {
        // ...
        using MultiplayerGameOverForm ketqua = new MultiplayerGameOverForm(
            game.Scores, game.Winner?.Id, game.BossDefeated, game.IsCooperative);
        choilai = (ketqua.ShowDialog() == DialogResult.OK);
    }
    else if (KQGame == DialogResult.OK)
    {
        using GameOverForm gameOVer = new GameOverForm(game.FinalScore,
            modeForm.ModeName, game.BossDefeated);
        DialogResult KQThua = gameOVer.ShowDialog();

        choilai = (KQThua == DialogResult.OK);
    }
    else
    {
        choilai = false;
    }

}
// ...
this.Show();
```

- Mỗi vòng tạo một `GameForm` mới với cùng `settings`, chờ ván kết thúc.
- `GameForm` trả `OK` khi ván kết thúc bình thường; trả kết quả khác (thoát bằng Esc) thì `choilai = false`, về menu.
- Ván nhiều rắn: mở `MultiplayerGameOverForm`, truyền điểm từng rắn, người thắng, có hạ boss không, có phải ván chơi chung không. Màn này không lưu điểm cao.
- Ván một rắn: mở `GameOverForm`, truyền điểm cuối, tên chế độ (`modeForm.ModeName`) và cờ hạ boss.
- Màn kết quả trả `OK` (bấm "Chơi lại") thì vòng lặp chạy tiếp với cùng cài đặt.
- Ra khỏi vòng lặp thì `this.Show()` hiện lại menu.

Trích `UI/MainMenuForm.cs` dòng 109–120:

```csharp
private void MainMenuForm_FormClosing(object sender, FormClosingEventArgs e)
{
    ClosingForm closingForm = new ClosingForm();
    if (e.CloseReason == CloseReason.UserClosing)
    {
        DialogResult kq = closingForm.ShowDialog();
        if (kq != DialogResult.Yes)
        {
            e.Cancel = true;
        }
    }
}
```

- Sự kiện `FormClosing` chạy trước khi form đóng, cả khi bấm "Thoát" (`this.Close()`) lẫn bấm dấu X.
- Chỉ hỏi khi người dùng tự đóng (`CloseReason.UserClosing`), không hỏi khi Windows tắt máy.
- Người chơi không chọn "Có" thì `e.Cancel = true` hủy việc đóng form, game chạy tiếp.

**Liên kết:** Mở `ModeSelectForm`, `GameForm` (Phần khác), `GameOverForm`, `MultiplayerGameOverForm`, `HighScoreForm`, `HelpForm`, `ClosingForm`, `LanLobbyForm` (Phần khác), `RetroMessageBox`. Dùng `GameSettings`, `PlayerKind` của tầng Core. Bố cục retro (cột nút trái, khung "[ CÀI ĐẶT NHANH ]" phải) do `RetroLayout.MainMenu` đặt lúc chạy.

**Kiến thức môn học:** `Form` và `ShowDialog`/`DialogResult`; `Hide`/`Show` để chuyển màn; sự kiện `FormClosing` với `FormClosingEventArgs.Cancel` và `CloseReason`; `ComboBox` với `DropDownStyle.DropDownList`, `Items.AddRange`, `SelectedIndex`; `Anchor`; câu lệnh `using` để giải phóng form.

### ModeSelectForm.cs (234 dòng) và ModeSelectForm.Designer.cs (190 dòng)

**Vai trò:** Cho người chơi chọn tổ hợp chế độ chơi, cỡ bản đồ, tốc độ và số mồi. Chế độ nào xung đột với chế độ đang chọn thì bị làm mờ, không bấm được. Kết quả trả ra qua thuộc tính `Settings`.

**Thành phần chính:**
- Designer: `panel1` (`Dock = Top`, chứa nhãn `label1` "CHỌN CHẾ ĐỘ CHƠI"), `panel2` (`Dock = Top`, chứa `lbMapSize` + `cboMapSize` "Nhỏ/Vừa/Lớn", `lbSpeed` + `cboSpeed` "Chậm/Vừa/Nhanh"), `GameModeFlowPanel` (`FlowLayoutPanel`, `Dock = Fill`, chỗ chứa các thẻ chế độ), `panel3` (`Dock = Bottom`, chứa nút `btnBatDau` "BẮT ĐẦU", gắn `btnBatDau_Click`). Form `FixedSingle`, `MaximizeBox = false`, `StartPosition = CenterParent`.
- `cboFoodCount` và `lbFoodCount`: ô chọn số mồi tạo bằng code, không qua Designer. Hàm dựng nạp `GameSettings.AllowedFoodCounts` vào ô rồi thêm cả hai vào `panel2`.
- `_modeCheckBoxes`: `Dictionary<GameMode, CheckBox>`, nối mỗi chế độ với thẻ của nó.
- `_blockedModes`: `HashSet<GameMode>`, các chế độ đang bị chặn.
- `_modeToolTip`: `ToolTip` hiện mô tả chế độ khi rê chuột (`InitialDelay = 400`, `AutoPopDelay = 8000`).
- `CreateCheckBox()`: duyệt `ModeCatalog.All`, mỗi chế độ tạo một `CheckBox` dạng nút (`Appearance.Button`), `AutoCheck = false`, lưu `ModeInfo` vào `Tag`, gắn `Click += ModeCheckBox_Click`, thêm vào `GameModeFlowPanel`.
- `ModeCheckBox_Click`, `RefreshModeStates()`, `ReDrawCheckBox()`: tự xử lý bật/tắt và tô lại thẻ (xem đoạn trích).
- `btnBatDau_Click`: tạo `GameSettings`, gắn luật chế độ, đặt `DialogResult = OK`.
- Thuộc tính công khai: `Settings` (cài đặt đã tạo), `ModeName` (tên tổ hợp chế độ, dùng ghi vào bảng điểm cao), `SelectedModes` (sảnh LAN dùng), `ConfirmText` (đổi chữ nút; sảnh LAN đổi thành "CHỌN"), `Preselect(...)` (chọn sẵn lựa chọn cũ khi mở lại).
- Mặc định: chế độ "Cổ điển" (`ModeCatalog.Describe([GameMode.Classic])`), cỡ bản đồ và tốc độ ở mục thứ hai (`SelectedIndex = 1`).

Trích `UI/ModeSelectForm.cs` dòng 143–158:

```csharp
private void ModeCheckBox_Click(object? sender, EventArgs e)
{
    if (sender is not CheckBox cb ||
        cb.Tag is not ModeInfo modeInfo)
        return;

    // Không cho chọn modeInfo đang bị chặn
    if (!cb.Checked && _blockedModes.Contains(modeInfo.Mode))
        return;

    // Đảo trạng thái
    cb.Checked = !cb.Checked;

    // Cập nhật lại toàn bộ modeInfo và xung đột
    RefreshModeStates();
}
```

- Thẻ đặt `AutoCheck = false` nên bấm vào không tự đổi trạng thái; code tự quyết định.
- Lấy lại `ModeInfo` từ `Tag` của thẻ được bấm.
- Thẻ đang tắt mà nằm trong danh sách bị chặn thì bỏ qua cú bấm.
- Còn lại thì đảo `Checked`, rồi tính lại toàn bộ xung đột.

Trích `UI/ModeSelectForm.cs` dòng 162–190:

```csharp
private void RefreshModeStates()
{
    // Lấy danh sách mode đang được chọn
    var selectedModes = _modeCheckBoxes
        .Where(x => x.Value.Checked)
        .Select(x => x.Key)
        .ToList();

    // Xác định các mode bị chặn
    _blockedModes = new HashSet<GameMode>(
        ModeCatalog.GetBlocked(selectedModes)
    );

    ReDrawCheckBox();
}
private void ReDrawCheckBox()
{
    foreach (var (mode, cb) in _modeCheckBoxes)
    {
        bool isBlocked =
            !cb.Checked && _blockedModes.Contains(mode);
        // ...
        RetroTheme.StyleToggle(cb, cb.Checked, isBlocked);

        cb.Cursor = isBlocked ? Cursors.No : Cursors.Hand;
        cb.TabStop = !isBlocked;
    }
}
```

- Dùng LINQ (`Where`, `Select`) lấy danh sách chế độ đang bật.
- `ModeCatalog.GetBlocked` (tầng Core) trả về các chế độ chưa chọn mà xung đột với ít nhất một chế độ đã chọn. Form không tự biết luật xung đột, chỉ hỏi Core.
- `ReDrawCheckBox` tô lại từng thẻ: đang chọn thì tô kín, bị chặn thì mờ (qua `RetroTheme.StyleToggle`).
- Thẻ bị chặn đổi con trỏ chuột thành hình cấm (`Cursors.No`) và không nhận Tab.

Trích `UI/ModeSelectForm.cs` dòng 192–230:

```csharp
private void btnBatDau_Click(object sender, EventArgs e)
{
    var selectedModes = _modeCheckBoxes
        .Where(x => x.Value.Checked)
        .Select(x => x.Key)
        .ToList();

    // Nhắc nhở chọn cỡ Lớn khi chơi chế độ Boss
    if (selectedModes.Contains(GameMode.Boss)
        && (MapSize)cboMapSize.SelectedIndex != MapSize.Large)
    {
        // ...
    }

    GameSettings settings = GameSettings.Create(
        (MapSize)cboMapSize.SelectedIndex,
        (GameSpeed)cboSpeed.SelectedIndex,
        (int)cboFoodCount.SelectedItem!
    );
    ModeCatalog.Apply(settings, selectedModes);
    ModeName = ModeCatalog.Describe(selectedModes);
    SelectedModes = selectedModes;
    Settings = settings;
    DialogResult = DialogResult.OK;
}
```

- Chọn chế độ Boss mà cỡ bản đồ không phải Lớn thì hỏi bằng `RetroMessageBox.Ask` (khung vàng, nút "Đổi sang Lớn" / "Giữ cỡ ..."). Chọn "Đổi sang Lớn" thì đặt `cboMapSize.SelectedIndex = (int)MapSize.Large`.
- Thứ tự mục trong ô chọn khớp thứ tự giá trị enum, nên ép kiểu thẳng `(MapSize)SelectedIndex`, `(GameSpeed)SelectedIndex`.
- `ModeCatalog.Apply` thêm luật (rule) của các chế độ đã chọn vào `settings`.
- `ModeCatalog.Describe` tạo tên như "Không viền + Mọc tường"; không chọn gì thì là "Cổ điển".
- Gán `DialogResult = OK` thì hộp thoại tự đóng và `ShowDialog` bên menu trả về `OK`.

**Liên kết:** Được mở bởi `MainMenuForm` (nút Chơi, Xem bot chơi) và sảnh LAN. Dùng `ModeCatalog`, `ModeInfo`, `GameMode`, `GameSettings`, `MapSize`, `GameSpeed` của tầng Core. Tô thẻ qua `RetroTheme.StyleToggle`; lưới 3 cột và khung quanh thanh cài đặt do `RetroLayout.ModeSelect` đặt.

**Kiến thức môn học:** `CheckBox` với `Appearance.Button` và `AutoCheck`; `Tag` để gắn dữ liệu vào control; tạo control bằng code (`new ComboBox`, `Controls.Add`); `FlowLayoutPanel`; `Dock` (Top/Fill/Bottom); `ToolTip`; `Dictionary`, `HashSet`, LINQ; `DialogResult`; thuộc tính có `[Browsable(false)]` để Designer không ghi vào file.

### GameOverForm.cs (80 dòng) và GameOverForm.Designer.cs (170 dòng)

**Vai trò:** Màn kết thúc ván một rắn. Hiện điểm, cho nhập tên để lưu vào bảng điểm cao, cho chọn "Chơi lại" hoặc "Về Menu". Tên được kiểm tra bằng biểu thức chính quy (Regex) và báo lỗi bằng `ErrorProvider`.

**Thành phần chính:**
- Designer: `lbGameOver` ("Game Over"), `lbScore` ("Điểm:"), `ScoreNumber` (số điểm), `lbNamePlayer` ("Tên người chơi"), `InputName` (`TextBox` nhập tên), ba nút `Menubtt` ("Về Menu"), `Savebtt` ("Lưu Điểm"), `PlayAgainbtt` ("Chơi lại"), mỗi nút gắn `Click`. `errorProvider1` là `ErrorProvider` với `ContainerControl = this`.
- Hàm dựng `GameOverForm(int score, string Mode, bool bossDefeated)`: lưu điểm và tên chế độ, ghi điểm vào `ScoreNumber`. Hạ được boss thì đổi tiêu đề thành "Hạ được Boss!" và đổi cả `Text` của cửa sổ.
- `SoLanLuu = 1`: mỗi ván chỉ được lưu điểm một lần.
- `Savebtt_Click`: kiểm tra tên, gọi `HighScoreManager.AddScore`, báo kết quả bằng `RetroMessageBox.Inform`.
- `PlayAgainbtt_Click`: đặt `DialogResult = OK` rồi đóng, menu hiểu là chơi lại.
- `Menubtt_Click`: chỉ `Close()`, `DialogResult` mặc định khác `OK`, menu hiểu là về menu.

Trích `UI/GameOverForm.cs` dòng 38–56:

```csharp
private void Savebtt_Click(object sender, EventArgs e)
{
    if (SoLanLuu <= 0)
    {
        RetroMessageBox.Inform(this, "Thông báo", "ĐÃ LƯU RỒI",
            "Bạn đã lưu điểm cho ván này rồi!", accent: RetroTheme.Yellow);
        return;
    }

    // Kiểm tra tên bằng regex
    string name = InputName.Text;

    if (!Regex.IsMatch(name, @"^[\p{L}\p{N}_\s]{1,20}$")
        || string.IsNullOrWhiteSpace(name))
    {
        errorProvider1.SetError(InputName,
            "Tên từ 1-20 ký tự, không chứa ký tự đặc biệt!");
        return;
    }


    errorProvider1.SetError(InputName, "");
```

- Đã lưu một lần (`SoLanLuu <= 0`) thì báo "ĐÃ LƯU RỒI" khung vàng và dừng.
- Mẫu Regex `^[\p{L}\p{N}_\s]{1,20}$` nghĩa là: từ đầu (`^`) tới cuối (`$`) chỉ gồm 1 đến 20 ký tự, mỗi ký tự là chữ cái bất kỳ ngôn ngữ (`\p{L}`, nhận cả chữ tiếng Việt có dấu), chữ số (`\p{N}`), dấu gạch dưới hoặc khoảng trắng (`\s`).
- Thêm `string.IsNullOrWhiteSpace` để chặn tên toàn dấu cách (mẫu Regex vẫn cho qua trường hợp này).
- Sai thì `errorProvider1.SetError` hiện biểu tượng chấm than đỏ cạnh ô nhập, rê chuột vào thấy câu báo lỗi. Không lưu.
- Đúng thì `SetError(InputName, "")` xóa biểu tượng lỗi.

Trích `UI/GameOverForm.cs` dòng 58–66:

```csharp
//Lưu điểm
if (HighScoreManager.AddScore(name, Score, chedo)) {
    SoLanLuu--;

    RetroMessageBox.Inform(this, "Thông báo", "LƯU THÀNH CÔNG",
        $"Đã lưu {Score} điểm cho {name.Trim()}.");
}else
{
    RetroMessageBox.Inform(this, "Thông báo", "LƯU THẤT BẠI",
        "Không ghi được bảng điểm cao.\nThử lại sau.", accent: RetroTheme.Red);
}
```

- `AddScore` trả `true` khi ghi file thành công: giảm `SoLanLuu` về 0, báo "LƯU THÀNH CÔNG".
- Trả `false` (không ghi được file) thì báo "LƯU THẤT BẠI" khung đỏ, `SoLanLuu` giữ nguyên nên người chơi thử lại được.

**Liên kết:** Được `MainMenuForm` mở sau ván một rắn. Ghi điểm qua `HighScoreManager`. Thông báo qua `RetroMessageBox`. Khung điểm (đỏ khi thua, vàng khi hạ boss) và ba nút một hàng do `RetroLayout.GameOver` đặt; tiêu đề phát sáng màu đỏ/vàng do `RetroPainter.PaintTitle` chọn theo chữ.

**Kiến thức môn học:** `ErrorProvider` (`SetError`, `ContainerControl`); `Regex.IsMatch` với lớp ký tự Unicode `\p{L}`, `\p{N}`; kiểm tra dữ liệu nhập (validation); `DialogResult`; chuỗi nội suy `$"..."`.

### MultiplayerGameOverForm.cs (82 dòng) và MultiplayerGameOverForm.Designer.cs (164 dòng)

**Vai trò:** Màn kết quả của ván nhiều rắn (2 người chung máy, có bot, hoặc chơi chung đánh boss). Ghi ai thắng và điểm của từng rắn, tối đa 4 rắn. Không lưu điểm cao.

**Thành phần chính:**
- Designer: `lbGameOver` ("Game Over"), `lbWinner` (dòng người thắng), `lbScore` ("Điểm:"), `lbSnake1`, `lbSnake2` (điểm rắn 1, rắn 2), nút `Menubtt` ("Về Menu") và `PlayAgainbtt` ("Chơi lại") có gắn `Click`. Có một `errorProvider1` trong Designer nhưng code không dùng.
- Hàm dựng `MultiplayerGameOverForm(IReadOnlyList<int> scores, int? winnerID, bool bossDefeated, bool cooperative)`: tạo chữ người thắng, tạo thêm nhãn cho rắn 3 và 4 nếu cần, ghi điểm, đổi tiêu đề nếu hạ boss.
- `PlayAgainbtt_Click` đặt `DialogResult = OK`; `Menubtt_Click` chỉ `Close()`.

Trích `UI/MultiplayerGameOverForm.cs` dòng 20–55:

```csharp
// Ván 3–4 rắn có bot: gọi là "Rắn N" giống thanh thông tin trong ván,
// vì không phải rắn nào cũng là người.
string ten = scores.Count > 2 ? "Rắn " : "Người ";
string winnerText = "";
if (cooperative)
    // Hạ được boss: người bắn phát cuối là winnerID.
    // Không hạ được: mọi người chơi đã chết.
    winnerText = !bossDefeated ? "Boss thắng, cả đội thua"
        : winnerID is null ? "Cả đội thắng!"
        : "Đội thắng, " + ten + (winnerID + 1) + " hạ boss";
else if (winnerID == null)
    winnerText = "Hòa";
else if (scores.Count > 2)
    winnerText = ten + (winnerID + 1) + " chiến thắng";
else
    winnerText = "Người chiến thắng: Người " + (winnerID + 1);

this.lbWinner.Text = winnerText;

// Điểm từng rắn. Designer có sẵn nhãn cho 2 rắn; rắn 3, 4 thì tạo thêm nhãn cùng kiểu,
// RetroLayout xếp các nhãn thành lưới 2 × 2.
var labels = new List<Label> { lbSnake1, lbSnake2 };
for (int i = labels.Count; i < scores.Count; i++)
{
    var label = new Label
    {
        Name = "lbSnake" + (i + 1),
        AutoSize = lbSnake1.AutoSize,
        Font = lbSnake1.Font,
        ForeColor = lbSnake1.ForeColor,
        BackColor = lbSnake1.BackColor,
    };
    Controls.Add(label);
    labels.Add(label);
}

for (int i = 0; i < labels.Count; i++)
    labels[i].Text = i < scores.Count ? ten + (i + 1) + ": " + scores[i] : "";
```

- `winnerID` kiểu `int?` (có thể null): null nghĩa là không có một người thắng riêng. Cộng 1 khi in vì Id đếm từ 0.
- Ván chơi chung (`cooperative`): không hạ boss thì cả đội thua; hạ boss thì cả đội thắng, có `winnerID` thì ghi thêm ai bắn phát cuối.
- Ván đối kháng: `winnerID` null là "Hòa". Hai rắn thì ghi "Người chiến thắng: Người N"; từ 3 rắn trở lên (có bot) thì gọi "Rắn N", giống thanh thông tin trong ván.
- Designer chỉ có sẵn hai nhãn điểm. Ván 3–4 rắn thì hàm dựng **tạo thêm nhãn bằng code** (`new Label`, `Controls.Add`), đặt tên `lbSnake3`, `lbSnake4`, chép kiểu chữ và màu của `lbSnake1`. Không phải sửa file Designer.
- `RetroLayout.MultiplayerGameOver` thấy có `lbSnake3` thì xếp các nhãn thành lưới 2 × 2 và dùng chữ nhỏ hơn (13 thay vì 16) để vừa khung.

**Liên kết:** Được `MainMenuForm` (và `LanLobbyForm` sau ván LAN) mở khi ván có nhiều rắn; dữ liệu lấy từ `GameForm.Scores`, `Winner`, `BossDefeated`, `IsCooperative`. Bố cục và khung đỏ/vàng do `RetroLayout.MultiplayerGameOver`.

**Kiến thức môn học:** Truyền dữ liệu giữa hai form qua tham số hàm dựng; tạo control lúc chạy (`new Label`, `Controls.Add`); kiểu nullable `int?`; toán tử ba ngôi lồng nhau; `DialogResult`.

### HighScoreForm.cs (47 dòng) và HighScoreForm.Designer.cs (129 dòng)

**Vai trò:** Hiện bảng 10 điểm cao nhất đọc từ file `highscore.json`.

**Thành phần chính:**
- Designer: `lbHighScore` ("Danh Sách Điểm Cao"), `listHighScore` (`ListView`, `View = View.Details`, `GridLines = true`), năm cột `ColumnHeader`: `Rank` ("Hạng"), `clName` ("Tên"), `Score` ("Điểm"), `Mode` ("Chế độ"), `Date` ("Ngày"). Nút `Exitbtt` ("Về Menu") gắn `Exitbtt_Click`. Form gắn `Load += HighScoreForm_Load`.
- `HighScoreForm_Load`: đọc danh sách và đổ vào bảng.
- `listHighScore_SelectedIndexChanged`: hàm rỗng (Designer tự sinh).
- `Exitbtt_Click`: đóng form.

Trích `UI/HighScoreForm.cs` dòng 23–39:

```csharp
private void HighScoreForm_Load(object sender, EventArgs e)
{
    var list = HighScoreManager.Load();

    for (int i = 0; i < list.Count; i++)
    {
        string[] data = {
            (i + 1).ToString(),
            list[i].PlayerName,
            list[i].Score.ToString(),
            list[i].Mode,
            list[i].Date.ToString("dd/MM/yyyy HH:mm:ss")
        };
        ListViewItem item = new ListViewItem(data);
        listHighScore.Items.Add(item);
    }
}
```

- Danh sách đọc ra đã được sắp sẵn lúc lưu, nên hạng chính là vị trí `i + 1`.
- Mỗi dòng là một mảng 5 chuỗi; `new ListViewItem(data)` lấy phần tử đầu làm cột 1, các phần tử sau thành cột con (sub-item).
- Ngày định dạng kiểu Việt Nam `dd/MM/yyyy HH:mm:ss`.

**Liên kết:** Được `MainMenuForm` mở. Đọc dữ liệu qua `HighScoreManager.Load`. Lúc chạy, `RetroTheme.StyleList` bật `OwnerDraw = true` để tự vẽ bảng (ba hạng đầu chữ vàng, tắt `GridLines` và tự kẻ đường mờ), `RetroLayout.HighScore` chia lại bề rộng cột theo tỉ lệ.

**Kiến thức môn học:** `ListView` chế độ `Details`, `ColumnHeader`, `ListViewItem` và sub-item; sự kiện `Load`; định dạng `DateTime.ToString`.

### HelpForm.cs (19 dòng) và HelpForm.Designer.cs (79 dòng)

**Vai trò:** Hiện hướng dẫn chơi.

**Thành phần chính:**
- Code chỉ có hàm dựng gọi `InitializeComponent()`.
- Designer: nhãn `lbGuide` ("Hướng Dẫn") và `Guidetxt` (`TextBox` với `Multiline = true`, `ReadOnly = true`, `TabStop = false`). Nội dung lấy từ file tài nguyên: `resources.GetString("Guidetxt.Text")` (nằm trong `HelpForm.resx`).
- Nội dung gồm 7 mục: mục tiêu, phím điều khiển (mũi tên, W A S D, P, Esc, M, V, F11, + và -), 7 chế độ chơi, 5 mồi đặc biệt, người chơi và bot, chơi LAN, cài đặt ván (cỡ bàn, tốc độ, số mồi).
- Lúc chạy, `RetroLayout` ẩn `Guidetxt` và thay bằng một `RichTextBox` tên `retroGuide` cùng nội dung, để tô màu từng dòng (dòng "1. ..." thành đề mục xanh in hoa, phần trước dấu hai chấm tô xanh).

**Liên kết:** Được `MainMenuForm` mở bằng `ShowDialog` (không ẩn menu). Định dạng chữ do `RetroLayout.Prepare` và `RetroLayout.Help`.

**Kiến thức môn học:** `TextBox` nhiều dòng, chỉ đọc; tài nguyên `.resx` và `ComponentResourceManager`.

### ClosingForm.cs (32 dòng) và ClosingForm.Designer.cs (91 dòng)

**Vai trò:** Hộp xác nhận "Bạn có chắc muốn thoát game" trước khi tắt game.

**Thành phần chính:**
- Designer: nhãn `lbExit`, nút `Yesbtt` ("Có") gắn `Yesbtt_Click`, nút `Nobtt` ("Không") gắn `Nobtt_Click`.
- Hàm dựng gọi `RetroTheme.MarkDanger(Yesbtt)` để nút "Có" vẽ màu đỏ (nút nguy hiểm).
- `Yesbtt_Click` đặt `DialogResult = DialogResult.Yes`; `Nobtt_Click` đặt `DialogResult.No`; cả hai rồi `Close()`.

Trích `UI/ClosingForm.cs` dòng 13–24:

```csharp
public ClosingForm()
{
    InitializeComponent();
    // Nút "Có" ở đây là thoát game nên tô đỏ.
    RetroTheme.MarkDanger(Yesbtt);
}

private void Yesbtt_Click(object sender, EventArgs e)
{
    this.DialogResult = DialogResult.Yes;
    this.Close();
}
```

- Hàm dựng đánh dấu kiểu nút trước khi form hiện; lúc `OnLoad` tô giao diện, bộ vẽ đọc kiểu này.
- Form trả `Yes` hoặc `No`; `MainMenuForm_FormClosing` đọc giá trị này để quyết định có hủy việc đóng không.

**Liên kết:** Chỉ được `MainMenuForm_FormClosing` mở. Lúc chạy `RetroLayout` thêm nhãn phụ "Mọi tiến trình trò chơi chưa lưu sẽ bị huỷ bỏ." và khung đỏ. `RetroFullScreen.CanUse` loại form này ra: nhấn F11 vẫn là cửa sổ nhỏ.

**Kiến thức môn học:** Hộp thoại tự làm thay `MessageBox`; `DialogResult.Yes/No`.

### HighScoreManager.cs (83 dòng)

**Vai trò:** Đọc và ghi bảng điểm cao vào file `highscore.json` cạnh file exe. Sắp xếp điểm, chỉ giữ 10 dòng cao nhất, không làm văng game khi file hỏng.

**Thành phần chính:**
- Lớp `HighScoreEntry : IComparable<HighScoreEntry>`: một dòng điểm gồm `PlayerName`, `Score`, `Date` (mặc định `DateTime.Now`), `Mode`.
- `HighScoreEntry.CompareTo`: luật so sánh dùng khi sắp xếp.
- Lớp tĩnh `HighScoreManager`, đường dẫn `DefaultFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "highscore.json")`.
- `Load(string? FilePath = null)`: đọc file, trả `List<HighScoreEntry>`. Tham số đường dẫn tùy chọn để kiểm thử dùng file riêng.
- `AddScore(playerName, score, mode, FilePath = null)`: thêm điểm, sắp xếp, cắt còn 10, ghi file, trả `bool` thành công hay không.

Trích `UI/HighScoreManager.cs` dòng 9–23:

```csharp
public class HighScoreEntry : IComparable<HighScoreEntry>
{
    public string PlayerName { get; set; } = "";
    public int Score { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string Mode { get; set; } = "";

    // Sắp xếp điểm từ cao xuống thấp (nếu bằng điểm thì ai đạt trước xếp trên)
    public int CompareTo(HighScoreEntry? other)
    {
        if (other == null) return -1;
        int scoreCompare = other.Score.CompareTo(this.Score);
        return scoreCompare != 0 ? scoreCompare : this.Date.CompareTo(other.Date);
    }
}
```

- Thuộc tính có `get; set;` công khai để `System.Text.Json` đọc ghi được.
- `CompareTo` trả số âm nghĩa là "this" đứng trước. Viết `other.Score.CompareTo(this.Score)` (đảo hai vế) nên điểm cao đứng trước, tức giảm dần.
- Bằng điểm thì so ngày theo chiều thuận: ai đạt trước (ngày nhỏ hơn) xếp trên.
- `other` null thì trả -1, dòng hiện tại đứng trước.

Trích `UI/HighScoreManager.cs` dòng 28–46:

```csharp
public static List<HighScoreEntry> Load(string? FilePath = null)
{
    string path = FilePath ?? DefaultFilePath;
    try
    {
        if (!File.Exists(path))
        {
            return new List<HighScoreEntry>();
        }
        string json = File.ReadAllText(path);
        var list = JsonSerializer.Deserialize<List<HighScoreEntry>>(json);
        return list ?? new List<HighScoreEntry>();
    }
    catch (Exception)
    {
        // Nếu file bị lỗi hoặc trống thì trả về danh sách rỗng để không văng game
        return new List<HighScoreEntry>();
    }
}
```

- `??` lấy đường dẫn truyền vào, không có thì dùng mặc định.
- Chưa có file (lần đầu chơi) thì trả danh sách rỗng.
- `JsonSerializer.Deserialize` đổi chuỗi JSON thành danh sách đối tượng; kết quả null (file ghi "null") cũng đổi thành danh sách rỗng.
- File hỏng (JSON sai) hoặc không đọc được thì `catch` trả danh sách rỗng, game không văng.

Trích `UI/HighScoreManager.cs` dòng 48–81:

```csharp
public static bool AddScore(string playerName, int score, string mode,
    string? FilePath = null)
{
    string path = FilePath ?? DefaultFilePath;
    List<HighScoreEntry> list = Load(path);
    list.Add(new HighScoreEntry
    {
        PlayerName = playerName.Trim(),
        // ...
    });

    list.Sort();

    // Giữ lại 10 điểm cao nhất
    if (list.Count > 10)
    {
        list.RemoveRange(10, list.Count - 10);
    }
    // ...
    try
    {
        File.WriteAllText(path, json);
    }
    catch (Exception)
    {
        return false;
    }
    // ...
```

- Đọc danh sách cũ, thêm dòng mới (tên đã cắt khoảng trắng hai đầu bằng `Trim()`, ngày là `DateTime.Now`).
- `list.Sort()` không cần truyền gì: nó tự gọi `CompareTo` của `HighScoreEntry`.
- Hơn 10 dòng thì `RemoveRange(10, ...)` xóa từ vị trí thứ 11 trở đi.
- Phần lược (dòng 68–69) ghi JSON có thụt dòng (`WriteIndented = true`) cho dễ đọc bằng mắt.
- Ghi file lỗi (thư mục chỉ đọc...) thì trả `false` để `GameOverForm` báo "LƯU THẤT BẠI"; ghi được thì trả `true` (dòng 80).

**Liên kết:** `GameOverForm` gọi `AddScore`; `HighScoreForm` gọi `Load`. Tên chế độ ghi vào cột `Mode` lấy từ `ModeSelectForm.ModeName`.

**Kiến thức môn học:** `System.Text.Json` (`JsonSerializer.Serialize/Deserialize`, `JsonSerializerOptions`); giao diện `IComparable<T>` và `List.Sort`; đọc ghi file `File.ReadAllText/WriteAllText`, `Path.Combine`; xử lý ngoại lệ `try/catch`; lớp tĩnh.

### UserSettings.cs (60 dòng)

**Vai trò:** Nhớ lựa chọn của người chơi sau khi tắt game. Hiện chỉ có một lựa chọn: bật hay tắt âm thanh (phím M). Lưu thành `settings.json` cạnh file exe, cùng chỗ với `highscore.json`.

**Thành phần chính:**
- `DefaultPath`: `settings.json` trong `AppDomain.CurrentDomain.BaseDirectory`.
- `Current`: bản đang dùng, chỉ đọc file lần đầu được hỏi (`_current ??= Load(DefaultPath)`).
- `SoundEnabled`: có âm thanh không, mặc định `true`.
- `FilePath`: file đã đọc ra bản này; gắn `[JsonIgnore]` nên không bị ghi vào JSON.
- `Load(path)`: đọc file, lỗi thì dùng mặc định.
- `Save()`: ghi ra file; không ghi được (`IOException`, `UnauthorizedAccessException`) thì bỏ qua.

Trích `UI/UserSettings.cs` dòng 31–47:

```csharp
public static UserSettings Load(string path)
{
    UserSettings settings;
    try
    {
        settings = File.Exists(path)
            ? JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(path))
                ?? new UserSettings()
            : new UserSettings();
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
        or JsonException)
    {
        settings = new UserSettings();
    }

    settings.FilePath = path;
    return settings;
}
```

- Có file thì đọc và đổi JSON thành đối tượng; không có file hoặc kết quả null thì tạo bản mặc định.
- `catch ... when` chỉ bắt ba loại lỗi đã biết (lỗi đọc file, không có quyền, JSON sai). Khác `HighScoreManager` bắt mọi `Exception`.
- Ghi nhớ đường dẫn để `Save()` ghi lại đúng chỗ.

**Liên kết:** `GameAudio.Enabled` (Phần khác) đọc và ghi `UserSettings.Current.SoundEnabled` rồi gọi `Save()`. `RetroSound.Click` kiểm tra `GameAudio.Enabled` nên tắt tiếng bằng phím M cũng tắt luôn tiếng bíp của nút.

**Kiến thức môn học:** `System.Text.Json`, `[JsonIgnore]`; thuộc tính tĩnh khởi tạo trễ bằng `??=`; lọc ngoại lệ `catch ... when`.

### Câu hỏi vấn đáp có thể gặp

- **Hỏi:** Làm sao menu biết người chơi bấm "Chơi lại" hay "Về Menu"?
  - **Đáp:** Màn kết quả mở bằng `ShowDialog()`. Nút "Chơi lại" đặt `DialogResult = DialogResult.OK` rồi đóng; nút "Về Menu" chỉ `Close()`. Bên menu, `ShowDialog()` trả về giá trị đó; bằng `OK` thì vòng `while (choilai)` tạo `GameForm` mới với cùng cài đặt.
- **Hỏi:** Regex kiểm tra tên là gì, sao gõ tiếng Việt có dấu vẫn được?
  - **Đáp:** Mẫu `^[\p{L}\p{N}_\s]{1,20}$`. `\p{L}` là mọi chữ cái Unicode nên nhận chữ có dấu; `\p{N}` là chữ số; thêm `_` và khoảng trắng; dài 1 đến 20. Thêm `IsNullOrWhiteSpace` để chặn tên toàn dấu cách. Sai thì `ErrorProvider.SetError` hiện chấm than đỏ cạnh ô nhập.
- **Hỏi:** Bảng điểm cao sắp xếp thế nào? Bằng điểm thì sao?
  - **Đáp:** `HighScoreEntry` cài `IComparable<HighScoreEntry>`. `CompareTo` so `other.Score` với `this.Score` (đảo vế) nên điểm giảm dần; bằng điểm thì so `Date` tăng dần, ai đạt trước xếp trên. `list.Sort()` tự dùng hàm này, rồi `RemoveRange(10, ...)` giữ 10 dòng.
- **Hỏi:** File `highscore.json` bị sửa hỏng thì game có văng không?
  - **Đáp:** Không. `Load` bọc trong `try/catch`, lỗi thì trả danh sách rỗng. Ghi file lỗi thì `AddScore` trả `false`, màn thua báo "LƯU THẤT BẠI" và cho thử lại. Lưu ý: file hỏng thì lần lưu kế tiếp sẽ ghi đè bằng danh sách mới, dữ liệu cũ trong file hỏng mất.
- **Hỏi:** Màn chọn chế độ làm mờ chế độ xung đột bằng cách nào?
  - **Đáp:** Thẻ là `CheckBox` dạng nút với `AutoCheck = false`, nên code tự xử lý cú bấm. Sau mỗi cú bấm, `RefreshModeStates` lấy các chế độ đang chọn và hỏi `ModeCatalog.GetBlocked` (tầng Core) chế độ nào bị chặn. `ReDrawCheckBox` tô mờ thẻ bị chặn, đổi con trỏ thành `Cursors.No`; bấm vào thẻ bị chặn thì `ModeCheckBox_Click` bỏ qua.
- **Hỏi:** Bấm dấu X ở menu thì sao? Sao không thoát luôn?
  - **Đáp:** Sự kiện `FormClosing` chạy trước khi form đóng. Khi `CloseReason.UserClosing`, menu mở `ClosingForm`; không trả `DialogResult.Yes` thì đặt `e.Cancel = true` để hủy việc đóng.

## Phần 8 – Giao diện retro dùng chung

Phần này giải thích bộ giao diện retro (nền đen, chữ và viền xanh neon, font Chakra Petch, nút pixel vát cạnh, tiêu đề phát sáng) dùng chung cho mọi form. Ý tưởng chính: mọi form kế thừa `RetroForm` thay vì `Form`. `RetroForm` ghi đè (override) `OnLoad`, và ngay trước khi form hiện lần đầu, nó chạy ba bước: `RetroLayout.Prepare` (đổi cỡ chữ, chữ hiển thị, thêm control phụ), `RetroTheme.Apply` (đi đệ quy qua cây control, tô từng loại control), `RetroLayout.Arrange` (đặt lại vị trí cho giống bản thiết kế, thêm khung trang trí).

Nhờ vậy không file `.Designer.cs` nào của thành viên bị sửa. Control được tìm theo `Name` đặt trong Designer; không tìm thấy thì bỏ qua, form vẫn chạy với bố cục cũ. Khi đang mở trong trình thiết kế (`DesignMode`) thì không tô gì, để màu retro không bị ghi ngược vào file Designer. Nút, nhãn, ô chọn vẫn là control chuẩn của WinForms; bộ giao diện chỉ nghe sự kiện `Paint` và vẽ đè, nên code xử lý `Click` của các form không đổi.

### RetroTheme.cs (391 dòng)

**Vai trò:** Nơi giữ bảng màu chung và hàm `Apply` tô giao diện cho một form cùng toàn bộ control con. Quyết định mỗi loại control được tô thế nào.

**Thành phần chính:**
- Hằng màu `static readonly Color`: `Background` (nền form), `Surface` (nền nút), `InputBackground` (nền ô nhập), `Green` (màu chính 0, 255, 102), `GreenDark`, `GreenDim`, `Text`, `Red` (nút thoát, chữ Game Over), `Yellow` (điểm, nút lưu), `GridLine`; `GridSize = 24` (khoảng cách lưới nền). Muốn đổi màu cả game chỉ sửa ở đây.
- `DangerTexts` (["Thoát"]), `PrimaryTexts` (["BẮT ĐẦU", "Chơi", "Chơi lại"]), `GoldTexts` (["Lưu Điểm"]): đoán kiểu nút theo chữ.
- `MarkDanger`, `MarkPrimary`, `Mark`: form tự chọn kiểu nút, ưu tiên hơn đoán theo chữ. Lưu trong `ConditionalWeakTable<ButtonBase, ...>` (gắn thêm dữ liệu vào control mà không sửa lớp control).
- `Px(control, logical)` và `ScaleOf(control)`: đổi kích thước thiết kế (ở 96 DPI) ra điểm ảnh thật. Form `AutoScaleMode.Font` thì lấy tỉ lệ `CurrentAutoScaleDimensions.Height / 20f`, nhân thêm `RetroForm.Zoom` khi toàn màn hình.
- `Apply(Control root)`: hàm đệ quy, `switch` theo kiểu control (xem đoạn trích). Bỏ qua `BoardControl` vì bàn chơi tự vẽ.
- `SetFont`: đổi sang Chakra Petch bằng `RetroFonts.Create`, giữ nguyên cỡ chữ để bố cục không xô lệch.
- `StyleToggle(CheckBox, selected, blocked)`: tô thẻ chế độ chơi (đang chọn, bị khóa). `ModeSelectForm` gọi hàm này.
- `StyleLabel`: nhãn từ 20pt thành tiêu đề phát sáng; nhãn chỉ có chữ số thì màu vàng; nhãn ngắn một dòng (không quá 40 ký tự, không xuống dòng) viết hoa.
- `StyleInput` và `FrameInForm`: ô nhập bỏ viền Windows (`BorderStyle.None`), xin form vẽ viền xanh quanh ô (một `RetroBox` có `FocusGlow`), sáng lên khi ô được chọn.
- `StyleCombo` và lớp lồng `ComboFrame : NativeWindow`: ô chọn đặt `DrawMode.OwnerDrawFixed`, tự vẽ từng dòng trong sự kiện `DrawItem` (dòng đang trỏ nền xanh chữ đen). Viền và nút mũi tên do Windows vẽ màu trắng nên `ComboFrame` nghe thông điệp `WM_PAINT` (0x000F), để Windows vẽ xong rồi vẽ đè viền xanh và mũi tên tam giác.
- `StyleList`: bảng điểm cao. Tắt `GridLines` (màu xám không đổi được), bật `OwnerDraw = true`, tự vẽ hàng tiêu đề (`DrawColumnHeader`, chữ in hoa xanh, gạch dưới xanh) và từng ô (`DrawSubItem`, cột hạng và ba hạng đầu chữ vàng, đường kẻ mờ). Không đổi font của `ListView` vì gán font nạp từ bộ nhớ thì Windows thôi gửi sự kiện vẽ hàng tiêu đề.
- `UseDarkScrollBars`: gọi hàm Windows `SetWindowTheme(handle, "DarkMode_Explorer", null)` qua `DllImport("uxtheme.dll")` để thanh cuộn màu tối.

Trích `UI/RetroTheme.cs` dòng 93–150:

```csharp
public static void Apply(Control root)
{
    ArgumentNullException.ThrowIfNull(root);
    if (root is BoardControl)
        return;

    switch (root)
    {
        case Form form:
            // ...
            form.BackColor = Background;
            form.ForeColor = Text;
            break;
        // ...
        case Button button:
            SetFont(button, FontStyle.Bold);
            RetroPainter.AttachButton(button, KindOf(button));
            break;
        // ...
        case Label label:
            StyleLabel(label);
            break;
        // ...
    }

    foreach (Control child in root.Controls)
        Apply(child);
}
```

- Gặp bàn chơi (`BoardControl`) thì dừng, không tô nó và control con của nó.
- `switch` theo kiểu (pattern matching): form chỉ đổi màu nền và màu chữ. Không đổi `Font` của form vì form dùng `AutoScaleMode.Font`, đổi font sẽ làm form tự co giãn mọi control.
- Nút: đổi font đậm, gắn bộ vẽ `RetroPainter.AttachButton` với kiểu do `KindOf` chọn.
- Các nhánh lược còn lại: `CheckBox` dạng nút (thẻ có chữ "boss" thành thẻ vàng), `ComboBox`, `ListView`, ô nhập (`TextBoxBase`, `NumericUpDown`), `GroupBox`, `ProgressBar` (gắn `RetroBar`), `Panel` (nền trong suốt).
- Cuối hàm gọi lại chính nó cho từng control con: đệ quy đi hết cây control.

Trích `UI/RetroTheme.cs` dòng 156–167:

```csharp
private static RetroButtonKind KindOf(Button button)
{
    if (RequestedKinds.TryGetValue(button, out var requested))
        return requested.Value;
    if (DangerTexts.Contains(button.Text))
        return RetroButtonKind.Danger;
    if (GoldTexts.Contains(button.Text))
        return RetroButtonKind.Gold;
    if (PrimaryTexts.Contains(button.Text))
        return RetroButtonKind.Primary;
    return RetroButtonKind.Normal;
}
```

- Ưu tiên kiểu form đã đặt bằng `Mark...` (ví dụ `ClosingForm` đánh dấu nút "Có" là nguy hiểm).
- Không có thì đoán theo chữ trên nút: "Thoát" đỏ, "Lưu Điểm" vàng, "Chơi"/"Chơi lại"/"BẮT ĐẦU" là nút chính.
- Còn lại là nút thường (viền xanh).

Trích `UI/RetroTheme.cs` dòng 191–204:

```csharp
private static void StyleLabel(Label label)
{
    label.BackColor = Color.Transparent;
    if (label.Font.SizeInPoints >= 20)
    {
        RetroPainter.AttachTitle(label);
        return;
    }

    SetFont(label, FontStyle.Bold);
    label.ForeColor = label.Text.Length > 0 && label.Text.All(char.IsDigit)
        ? Yellow : Text;
    UpperCaseShortText(label);
    label.TextChanged += (_, _) => UpperCaseShortText(label);
}
```

- Nền trong suốt để thấy lưới và khung vẽ trên nền form phía sau.
- Luật đơn giản: chữ từ 20pt trở lên là tiêu đề, giao cho `RetroPainter.AttachTitle` vẽ phát sáng.
- Nhãn toàn chữ số (như số điểm) tô vàng; nhãn khác chữ sáng.
- Viết hoa ngay, và viết hoa lại mỗi khi code của form đổi `Text`.

**Liên kết:** Được `RetroForm.OnLoad` gọi. Gọi `RetroPainter`, `RetroFonts`, `RetroBar`. `ModeSelectForm` gọi `StyleToggle`; `ClosingForm` gọi `MarkDanger`; `RetroLayout`, `RetroMessageBox` gọi `MarkPrimary`.

**Kiến thức môn học:** Hàm đệ quy duyệt cây `Controls`; `switch` theo kiểu; `ComboBox` tự vẽ (`DrawMode.OwnerDrawFixed`, `DrawItem`); `ListView` `OwnerDraw` (`DrawColumnHeader`, `DrawSubItem`); `NativeWindow` và `WndProc`; P/Invoke `DllImport`; `TextRenderer.DrawText`.

### RetroForm.cs (551 dòng)

**Vai trò:** Lớp cha của mọi form trong game (`public class RetroForm : Form`). Tô giao diện trước khi form hiện, vẽ nền retro (lưới, khung pixel, quầng sáng, vạch quét CRT), bắt phím F11, đổi màu thanh tiêu đề cửa sổ, và hiện form không bị lóe trắng.

**Thành phần chính:**
- Bản ghi `RetroBox` (đầu file): mô tả một khung vẽ trên nền form (`Bounds`, `Color`, `Thickness`, `Fill`, `Glow`, `FocusGlow`, `Header`, `BlinkDot`, `CornerSquares`). Hai hàm tạo nhanh `Around(control, pad, color)` và `AroundAll(...)`.
- Thuộc tính: `ShowFrame` (vẽ khung pixel quanh nội dung), `HeaderText` và `ShowSnakeFooter` (chỉ menu chính dùng), `Boxes` (danh sách `RetroBox`), `Zoom` và `ContentOffset` (dùng khi toàn màn hình), `FullScreenState`. Các thuộc tính gắn `[Browsable(false)]` và `DesignerSerializationVisibility.Hidden` để Designer không ghi vào file.
- Hàm dựng: bật `DoubleBuffered = true` (vẽ đệm đôi, nền không nháy); đồng hồ `_blink` (80 ms) vẽ lại chấm nhấp nháy.
- `OnLoad`: chạy ba bước tô giao diện (xem đoạn trích).
- `ScaleControl` và `EvenOutAutoScale`: ghi lại tỉ lệ WinForms đã co giãn form. Ở màn hình 100%, `AutoScaleMode.Font` co ngang 0,875 mà dọc 0,75 nên form bẹt; hàm này giãn chiều co nhiều hơn cho bằng chiều kia.
- `OnActivated`: đồng bộ toàn màn hình; nếu là menu, chọn chế độ, hướng dẫn, điểm cao, sảnh LAN thì phát nhạc menu (`GameMusic.Play(MusicTrack.Menu)`).
- `ProcessCmdKey`: bắt phím F11, gọi `RetroFullScreen.Toggle`.
- `OnHandleCreated`: gọi `DwmSetWindowAttribute` (`DllImport("dwmapi.dll")`) để bật thanh tiêu đề tối, đổi màu nền thanh tiêu đề, màu viền và màu chữ (Windows 11).
- `SetVisibleCore` và `PaintTree`: che cửa sổ bằng DWM cloak, hiện, ép vẽ xong cả cây control (`Update()`), rồi mới bỏ che.
- `OnPaintBackground` và `PaintRetroBackground`: vẽ nền theo thứ tự cố định.
- `PaintBackgroundBehind(control, g)`: vẽ lại phần nền form nằm sau một control lên `Graphics` của control đó (tiêu đề phát sáng dùng để xóa chữ gốc).
- Các hàm vẽ: `PaintGrid` (lưới 24 điểm ảnh), `PaintScanlines` (vạch tối mỗi 4 điểm ảnh), `PaintFrame` (viền xanh dày 3, quầng sáng 6 lớp, ô vuông ở góc), `PaintHeader` (bốn ô vuông như đầu rắn + chữ giãn cách), `PaintSnakeFooter` (thanh khúc rắn), `PaintBox`, `PaintGlow`, `PaintButtonGlows` (quầng sáng quanh nút đang rê chuột, nút chính, thẻ đang chọn).
- `Px`, `ToForm(control)` (đổi vùng control sang tọa độ form), `InvalidateAround` (vẽ lại vùng quanh control), `MapDesign` (đổi khung tính sẵn theo `Zoom`).

Trích `UI/RetroForm.cs` dòng 208–222:

```csharp
protected override void OnLoad(EventArgs e)
{
    _loaded = true;
    if (!DesignMode)
    {
        EvenOutAutoScale();
        RetroLayout.Prepare(this);
        RetroTheme.Apply(this);
        RetroLayout.Arrange(this);
        if (Boxes.Any(b => b.BlinkDot))
            _blink.Start();
        RetroFullScreen.Sync(this); // người chơi đã bật toàn màn hình ở màn trước
    }
    base.OnLoad(e);
}
```

- Ghi đè phương thức ảo `OnLoad` của `Form`: mọi form con tự động có bước này, không phải viết lại.
- Làm ở `OnLoad` chứ không ở hàm dựng: lúc này `InitializeComponent` và phần tạo control bằng code trong hàm dựng của form con (ví dụ `cboFoodCount` của `ModeSelectForm`) đã xong, nên control tạo bằng code cũng được tô.
- `!DesignMode`: mở trong Designer thì bỏ qua, không ghi màu retro vào file `.Designer.cs`.
- Thứ tự: cân lại tỉ lệ co giãn, chuẩn bị chữ và control phụ, tô, rồi đặt vị trí.
- Có khung chấm nhấp nháy thì chạy đồng hồ; màn trước đang toàn màn hình thì form này cũng vào toàn màn hình.
- Cuối cùng gọi `base.OnLoad(e)` để sự kiện `Load` của form con (như `HighScoreForm_Load`) vẫn chạy.

Trích `UI/RetroForm.cs` dòng 338–361:

```csharp
private void PaintRetroBackground(Graphics g, Rectangle clip)
{
    g.SmoothingMode = SmoothingMode.None;
    // ...
    using (var back = new SolidBrush(BackColor))
        g.FillRectangle(back, clip);

    if (ShowFrame)
    {
        using var fill = new SolidBrush(FrameFill);
        g.FillRectangle(fill, FrameBounds);
    }
    PaintGrid(g, ClientRectangle);
    if (ShowFrame)
        PaintFrame(g);
    if (HeaderText is not null)
        PaintHeader(g);
    if (ShowSnakeFooter)
        PaintSnakeFooter(g);
    foreach (var box in Boxes)
        PaintBox(g, box);
    PaintButtonGlows(g, this);
    PaintScanlines(g, clip);
}
```

- Mọi trang trí đều vẽ trên nền form, theo thứ tự lớp dưới trước: màu nền, nền khung, lưới, viền khung, dải đầu, thanh rắn, các khung phụ, quầng sáng nút, cuối cùng vạch quét CRT phủ lên trên.
- Tự tô màu nền thay vì gọi `base`, vì `base` có thể vẽ bằng GDI và bỏ qua phép dời tọa độ ở `PaintBackgroundBehind`.
- Nhãn, panel có nền trong suốt sẽ vẽ lại phần nền này phía sau chúng, nên vẫn thấy lưới và khung.

Trích `UI/RetroForm.cs` dòng 268–292:

```csharp
protected override void SetVisibleCore(bool value)
{
    bool reveal = value && !Visible && !DesignMode;
    if (!reveal)
    {
        base.SetVisibleCore(value);
        return;
    }

    _revealing = true;
    try
    {
        if (IsHandleCreated)
            SetWindowAttribute(DwmCloak, 1); // hiện lại form đã có cửa sổ
        base.SetVisibleCore(true);
        // chưa có cửa sổ thì tạo ở đây, OnHandleCreated che luôn
        if (IsHandleCreated)
            PaintTree(this);
    }
    finally
    {
        _revealing = false;
        if (IsHandleCreated)
            SetWindowAttribute(DwmCloak, 0);
    }
}
```

- Vấn đề: Windows đưa cửa sổ lên màn hình trước khi form kịp vẽ, nên mỗi lần chuyển form thấy nền trắng lóe lên.
- Chỉ xử lý khi form chuyển từ ẩn sang hiện.
- Bật "cloak" (thuộc tính DWM số 13): cửa sổ được coi là đang hiện nhưng không lên màn hình.
- `PaintTree` gọi `Update()` cho form và mọi control con để vẽ xong ngay.
- `finally` luôn bỏ che, kể cả khi có lỗi. (Dòng chú thích gốc 281 dài hơn, ở đây giữ phần đầu.)

**Liên kết:** Mọi form trong `UI/` kế thừa lớp này (Phần 7, cùng `GameForm`, `LanGameForm`, `LanLobbyForm` ở phần khác). Gọi `RetroLayout`, `RetroTheme`, `RetroFullScreen`, `RetroPainter`, `RetroFonts`, `GameMusic`.

**Kiến thức môn học:** Kế thừa `Form` và ghi đè phương thức ảo (`OnLoad`, `OnPaintBackground`, `OnActivated`, `ProcessCmdKey`, `OnHandleCreated`, `SetVisibleCore`, `Dispose`); thuộc tính `DesignMode`; `DoubleBuffered`; GDI+ (`SolidBrush`, `Pen`, `FillRectangle`, `DrawRectangle`, `GraphicsState`, `TranslateTransform`); `Timer`; P/Invoke `DllImport`; `record` với `init` và `required`.

### RetroLayout.cs (736 dòng)

**Vai trò:** Sắp lại bố cục từng màn lúc chạy cho giống bản thiết kế retro, không sửa file Designer. Mỗi form có một hàm riêng.

**Thành phần chính:**
- `DesignSizes`: cỡ của từng form trong Designer (ví dụ `MainMenuForm` 902 × 550, `HighScoreForm` 1078 × 594), dùng tính tỉ lệ.
- `HasFixedLayout(form)`: form có trong `DesignSizes` là form bố cục cố định; `RetroFullScreen` dùng để biết có phải phóng cả khối không.
- `Prepare(form)` (bước 1, trước khi tô): đổi cỡ chữ và chữ hiển thị (ví dụ nhãn "Tên người chơi:"), thêm control phụ: nhãn `retroExitNote` cho `ClosingForm`, `RichTextBox` `retroGuide` thay `Guidetxt` cho `HelpForm`. Sảnh LAN được dựng lại thành hai cột ở bước này.
- `Arrange(form)` (bước 2, sau khi tô): gọi hàm riêng `MainMenu`, `ModeSelect`, `GameOver`, `MultiplayerGameOver`, `Closing`, `HighScore`, `Help`, `Game`. Form bố cục cố định thì khóa cỡ: `MaximizeBox = false`, `MinimumSize = MaximumSize = Size`.
- `MainMenu`: tiêu đề có gạch dưới, cột 6 nút bên trái, khung "[ CÀI ĐẶT NHANH ]" có chấm nhấp nháy bên phải.
- `ModeSelect`: thanh cài đặt trong khung, ô chọn rộng đủ chữ dài nhất (đo bằng `TextRenderer.MeasureText`), lưới thẻ 3 cột, nút "BẮT ĐẦU" là nút chính.
- `GameOver`, `MultiplayerGameOver`: khung điểm phát sáng, màu do `ResultColor` chọn (tiêu đề có chữ "Boss" thì vàng, còn lại đỏ).
- `HighScore`: chia lại bề rộng 5 cột theo tỉ lệ 12%, 30%, 16%, 22%, 20%; chia lại lần nữa ở sự kiện `Shown`.
- `Help`: định dạng chữ hướng dẫn trong `RichTextBox` bằng Regex.
- `Game`, `LanLobby`, `LanHostColumn`, `LanJoinColumn`: bố cục cho ván chơi và sảnh LAN (phần người khác, chỉ nêu tên).
- Hàm phụ: `Find<T>`, `SetFont`, `SetText`, `Place`, cấu trúc `Design`.

Trích `UI/RetroLayout.cs` dòng 691–715:

```csharp
private static T? Find<T>(Control root, string name) where T : Control =>
    root.Controls.Find(name, true).OfType<T>().FirstOrDefault();
// ...
private static void Place(Control control, Rectangle bounds)
{
    if (control is Label label)
        label.AutoSize = false;
    control.Anchor = AnchorStyles.None;
    control.Bounds = bounds;
}
```

- `Controls.Find(name, true)` tìm control theo `Name` trong cả cây (tham số `true` là tìm sâu vào control con). Đây là cách nối với control trong Designer mà không sửa Designer.
- Hàm generic `Find<T>` lọc đúng kiểu; không thấy thì trả null, nơi gọi dùng `is { } x` nên tự bỏ qua.
- `Place` đặt vị trí và cỡ; nhãn tắt `AutoSize` để giữ đúng khung (tiêu đề cần chỗ cho quầng sáng); bỏ `Anchor` để vị trí không bị dịch theo neo.

Trích `UI/RetroLayout.cs` dòng 718–735:

```csharp
private readonly struct Design
{
    private readonly float _sx;
    private readonly float _sy;

    public Design(Form form)
    {
        Size design = DesignSizes.TryGetValue(form.GetType(), out var size)
            ? size : form.ClientSize;
        _sx = form.ClientSize.Width / (float)design.Width;
        _sy = form.ClientSize.Height / (float)design.Height;
    }

    public int W(float x) => (int)MathF.Round(x * _sx);
    public int H(float y) => (int)MathF.Round(y * _sy);
    public Point P(float x, float y) => new(W(x), H(y));
    public Size S(float w, float h) => new(W(w), H(h));
    public Rectangle R(float x, float y, float w, float h) => new(W(x), H(y), W(w), H(h));
}
```

- Tọa độ bố cục viết theo hệ tọa độ Designer của chính form đó (ví dụ menu rộng 902).
- Tỉ lệ = cỡ thật của form chia cỡ thiết kế, tính riêng chiều ngang và dọc.
- `W`, `H`, `P`, `S`, `R` nhân tọa độ thiết kế với tỉ lệ, nên bố cục đúng ở mọi DPI (100%, 125%...).
- Ví dụ `d.R(171, y, 260, 46)` là một nút trong cột nút menu.

Trích `UI/RetroLayout.cs` dòng 431–450:

```csharp
foreach (string raw in text.Replace("\r", "").Split('\n'))
{
    string line = raw.TrimEnd();
    if (Regex.IsMatch(line, @"^\d+\."))
    {
        Append(rich, (first ? "" : "\n") + RetroTheme.Upper(line) + "\n",
            heading, RetroTheme.Green);
        first = false;
        continue;
    }
    int colon = line.IndexOf(':');
    if (line.StartsWith('-') && colon > 0 && colon < 40)
    {
        Append(rich, line[..(colon + 1)], bold, RetroTheme.Green);
        Append(rich, line[(colon + 1)..] + "\n", normal, RetroTheme.Text);
    }
    else
    {
        Append(rich, line + "\n", normal, RetroTheme.Text);
    }
}
```

- Lấy nội dung hướng dẫn gốc (đã cất trong `Tag` của `RichTextBox`), tách từng dòng.
- Dòng bắt đầu bằng số và dấu chấm (Regex `^\d+\.`, ví dụ "1. MỤC TIÊU") thành đề mục xanh in hoa.
- Dòng bắt đầu bằng "-" có dấu hai chấm trong 40 ký tự đầu: phần trước dấu hai chấm đậm xanh, phần sau chữ thường.
- `Append` đặt `SelectionStart` về cuối, gán `SelectionFont`, `SelectionColor` rồi `SelectedText`: cách thêm chữ có màu riêng vào `RichTextBox`.
- `TextBox` thường không tô màu từng dòng được, nên mới thay bằng `RichTextBox`.

**Liên kết:** Được `RetroForm.OnLoad` gọi. Biết tên control của mọi form ở Phần 7; dùng `RetroTheme`, `RetroPainter`, `RetroFonts`, `RetroBox`. `RetroFullScreen` gọi `HasFixedLayout`.

**Kiến thức môn học:** `Controls.Find`; `Anchor`, `Dock`, `Padding`, `Margin`; `FlowLayoutPanel`, `TableLayoutPanel`; `RichTextBox` (`SelectionFont`, `SelectionColor`); `Regex`; sự kiện `Shown`; `ListView` `ColumnHeader.Width`; generic có ràng buộc `where T : Control`.

### RetroPainter.cs (358 dòng)

**Vai trò:** Tự vẽ nút, thẻ chế độ (CheckBox dạng nút), tiêu đề phát sáng và khung nhóm theo bản thiết kế. Control vẫn là control chuẩn; lớp này chỉ nghe `Paint` và vẽ đè toàn bộ.

**Thành phần chính:**
- `enum RetroButtonKind`: `Normal` (viền xanh, rê chuột thì tô kín), `Primary` (tô kín xanh sẵn, có quầng sáng và mũi tên ►), `Danger` (đỏ), `Gold` (vàng).
- `ButtonState`: trạng thái vẽ của một nút (`Kind`, `Hover`, `Pressed`, `Blocked`, `Upper`). Lưu trong `ConditionalWeakTable<ButtonBase, ButtonState>`; `StateOf(button)` lấy hoặc tạo mới.
- `IsGlowing(button)`: nút có tỏa sáng không (đang rê chuột, là nút chính, hoặc thẻ đang chọn). `RetroForm.PaintButtonGlows` dùng.
- `AccentOf(button)`: màu chính theo kiểu (đỏ, vàng, hoặc xanh).
- `AttachButton(button, kind)`: đặt `FlatStyle.Flat`, gắn các sự kiện `Paint`, `MouseEnter`, `MouseLeave`, `MouseDown`, `KeyDown`, `MouseUp`, `TextChanged`, `EnabledChanged`, `CheckedChanged`.
- `Changed(button)`: vẽ lại nút và vùng quanh nó (quầng sáng nằm trên nền form).
- `PaintButton`: vẽ nút pixel. `DrawLabel`: vẽ chữ in hoa căn giữa, nút chính có mũi tên tam giác vẽ bằng `FillPolygon`; chữ không vừa thì thu nhỏ dần, mỗi bước 5%, nhỏ nhất khoảng 55–60% cỡ gốc.
- `AttachTitle(label, underline)` và `PaintTitle`: tiêu đề phát sáng nhấp nháy chu kỳ 2,5 giây; đồng hồ 60 ms vẽ lại. Bật `DoubleBuffered` cho nhãn bằng reflection (thuộc tính này là `protected`).
- `AttachGroupBox`: khung nhóm (sảnh LAN) viền xanh, tên nhóm chữ đen trên nhãn xanh.

Trích `UI/RetroPainter.cs` dòng 69–82:

```csharp
button.Paint += (_, e) => PaintButton(button, e.Graphics);
button.MouseEnter += (_, _) => SetHover(button, true);
button.MouseLeave += (_, _) => { state.Pressed = false; SetHover(button, false); };
// Bíp lúc nhấn xuống chứ không đợi Click: nút mở form con bằng ShowDialog
// thì Click của form chạy trước
// và chặn tới khi form con đóng, bíp theo Click sẽ kêu trễ.
button.MouseDown += (_, e) =>
{
    if (e.Button != MouseButtons.Left)
        return;
    state.Pressed = true;
    button.Invalidate();
    if (button.Enabled)
        RetroSound.Click();
};
```

- Gắn sự kiện bằng biểu thức lambda, không sửa code của form.
- `Paint` là nơi vẽ đè toàn bộ nút.
- Rê chuột vào/ra đổi cờ `Hover` rồi vẽ lại.
- Nhấn chuột trái xuống: đặt `Pressed` (nút lún xuống), phát tiếng bíp ngay. Không đợi `Click` vì `Click` của form có thể gọi `ShowDialog` và chặn tới khi form con đóng, tiếng bíp sẽ trễ.

Trích `UI/RetroPainter.cs` dòng 133–170:

```csharp
bool filled = state.Hover || selected || state.Kind == RetroButtonKind.Primary;
Color fill = state.Hover && (selected || state.Kind == RetroButtonKind.Primary)
    ? Color.White : accent;
if (filled)
{
    using var back = new SolidBrush(fill);
    g.FillRectangle(back, r);
}
else
{
    using var back = new LinearGradientBrush(r, Color.FromArgb(20, 36, 20),
        Color.FromArgb(8, 16, 8), LinearGradientMode.Vertical);
    g.FillRectangle(back, r);
}
// ...
var inner = Rectangle.Inflate(r, -b, -b);
Color light = filled ? Color.White : accent;
Color dark = filled ? ControlPaint.Dark(fill, 0.2f) : Color.FromArgb(0, 85, 34);
// ...
Color text = filled ? Color.Black : accent;
DrawLabel(button, g, r, text, shadow: !filled,
    offsetY: state.Pressed ? 1 : (state.Hover ? -1 : 0));
```

- Nút "tô kín" khi đang rê chuột, là thẻ đang chọn, hoặc là nút chính. Nút chính đang rê chuột thì tô trắng.
- Nút không tô kín dùng `LinearGradientBrush` chuyển màu dọc từ xanh tối sang gần đen.
- Vát cạnh: hai cạnh trên trái tô màu sáng, hai cạnh dưới phải tô màu tối (`ControlPaint.Dark`), tạo cảm giác nổi như nút pixel. Bấm giữ thì đảo lại, nút như lún xuống.
- Phần lược còn vẽ viền bằng `Pen` có `PenAlignment.Inset`.
- Chữ đen trên nền tô kín, chữ màu chính (có bóng đen) trên nền tối; bấm thì chữ dịch xuống 1 điểm ảnh, rê chuột thì nhích lên.
- Trước đoạn này (dòng 123–131): nút bị khóa hoặc `Enabled = false` thì chỉ vẽ nền đen, viền và chữ xanh rất tối.

Trích `UI/RetroPainter.cs` dòng 280–307:

```csharp
using var format = new StringFormat { Alignment = StringAlignment.Center,
    LineAlignment = StringAlignment.Center };
using var path = new GraphicsPath();
path.AddString(text, family, (int)FontStyle.Bold, emPixels, r, format);

g.SmoothingMode = SmoothingMode.AntiAlias;
float pulse = 0.7f + 0.3f * MathF.Sin(state.PulsePhase * 2 * MathF.PI);

// Quầng sáng: tô viền chữ bằng nét dày mờ rồi mỏng dần đậm dần.
int[] widths = [RetroTheme.Px(label, 16), RetroTheme.Px(label, 10),
    RetroTheme.Px(label, 6)];
int[] alphas = [22, 38, 60];
for (int i = 0; i < widths.Length; i++)
{
    using var glow = new Pen(Color.FromArgb((int)(alphas[i] * pulse), color), widths[i])
        { LineJoin = LineJoin.Round };
    g.DrawPath(glow, path);
}
// ...
using (var fill = new SolidBrush(color))
    g.FillPath(fill, path);
```

- Chữ tiêu đề được đổi thành hình (`GraphicsPath.AddString`), để có thể vẽ viền chữ.
- `pulse` dao động từ 0,4 đến 1,0 theo hàm sin; `PulsePhase` lấy từ `Environment.TickCount64 % 2500`, nên quầng sáng nhấp nháy chu kỳ 2,5 giây.
- Quầng sáng: vẽ viền chữ ba lần, nét 16, 10, 6 điểm ảnh, độ trong suốt (alpha) 22, 38, 60, tức nét dày thì mờ, nét mỏng thì đậm.
- Phần lược vẽ bóng đổ: nhân bản path, dời 3 điểm ảnh bằng `Matrix.Translate`, tô màu tối.
- Cuối cùng tô kín chữ bằng màu chính. Màu chọn theo chữ: có "Game Over" thì đỏ, có "Boss" thì vàng, còn lại xanh.
- Trước đó `PaintBackgroundBehind` vẽ lại nền form sau nhãn để xóa chữ gốc mà nhãn vừa tự vẽ.

**Liên kết:** `RetroTheme.Apply` gọi `AttachButton`, `AttachTitle`, `AttachGroupBox`. `RetroLayout.MainMenu` gọi `AttachTitle(title, underline: true)`. `RetroForm` gọi `IsGlowing`, `AccentOf`. Phát tiếng qua `RetroSound`.

**Kiến thức môn học:** Tự vẽ control trong sự kiện `Paint`; GDI+ `LinearGradientBrush`, `GraphicsPath`, `Pen`, `Matrix`, `StringFormat`, `SmoothingMode.AntiAlias`, `FillPolygon`; `TextRenderer.MeasureText`; sự kiện chuột (`MouseEnter`, `MouseLeave`, `MouseDown`, `MouseUp`); `Timer`; enum; reflection.

### RetroFonts.cs (90 dòng)

**Vai trò:** Nạp font Chakra Petch nhúng trong file exe (giấy phép SIL OFL 1.1), để máy nào chạy game cũng có font, không cần cài vào Windows. Nạp lỗi thì dùng Segoe UI.

**Thành phần chính:**
- `Files`: hai file `ChakraPetch-Regular.ttf`, `ChakraPetch-Bold.ttf`. Trong `SnakeGame.csproj`, các file `Assets\Fonts\*.ttf` là `EmbeddedResource` với tên `SnakeGame.Fonts.<tên file>`.
- `Collection`: `PrivateFontCollection` chứa font nạp từ bộ nhớ.
- `AddFontMemResourceEx`: hàm của `gdi32.dll` gọi qua `DllImport`.
- `Family`: họ font Chakra Petch, hoặc null nếu nạp lỗi.
- Hàm dựng tĩnh `static RetroFonts()`: nạp hai file, bắt `IOException`, `ExternalException`, `ArgumentException`.
- `Get(size, style)`: font dùng chung để vẽ chữ, có bộ nhớ đệm `Cache` theo (cỡ, kiểu).
- `Create(size, style)`: font mới riêng cho một control.

Trích `UI/RetroFonts.cs` dòng 44–58:

```csharp
private static void Load(string file)
{
    using Stream? stream = typeof(RetroFonts).Assembly
        .GetManifestResourceStream("SnakeGame.Fonts." + file);
    if (stream is null)
        return;
    byte[] data = new byte[stream.Length];
    stream.ReadExactly(data);

    // GDI+ đọc font thẳng từ vùng nhớ này suốt lúc chạy
    // nên cấp phát một lần và không giải phóng.
    IntPtr memory = Marshal.AllocCoTaskMem(data.Length);
    Marshal.Copy(data, 0, memory, data.Length);
    Collection.AddMemoryFont(memory, data.Length);
    uint count = 0;
    AddFontMemResourceEx(memory, (uint)data.Length, IntPtr.Zero, ref count);
}
```

- `GetManifestResourceStream` mở file font đã nhúng trong exe như một luồng dữ liệu.
- Đọc toàn bộ vào mảng byte.
- `Marshal.AllocCoTaskMem` xin một vùng nhớ ngoài vùng quản lý của .NET, `Marshal.Copy` chép font vào đó. Vùng này không giải phóng vì GDI+ đọc font từ đây suốt lúc chạy.
- `AddMemoryFont` báo font cho GDI+ (dùng bởi `DrawString`, `GraphicsPath.AddString`).
- `AddFontMemResourceEx` báo font cho GDI (dùng bởi `TextRenderer`, nhãn và nút mặc định). WinForms vẽ chữ bằng cả hai bộ nên phải báo cho cả hai.

Trích `UI/RetroFonts.cs` dòng 69–89:

```csharp
public static Font Get(float size, FontStyle style = FontStyle.Regular)
{
    size = MathF.Round(size, 1);
    if (Cache.TryGetValue((size, style), out Font? font))
        return font;
    font = Create(size, style);
    Cache[(size, style)] = font;
    return font;
}
// ...
public static Font Create(float size, FontStyle style = FontStyle.Regular)
{
    size = MathF.Round(size, 1);
    return Family is { } family && family.IsStyleAvailable(style)
        ? new Font(family, size, style, GraphicsUnit.Point)
        : new Font(FallbackFamily, size, style, GraphicsUnit.Point);
}
```

- `Get` trả cùng một đối tượng `Font` cho cùng cỡ và kiểu, tránh tạo font mới mỗi lần vẽ. Khóa của `Dictionary` là một tuple `(Size, Style)`.
- `Create` luôn tạo font mới. Không có Chakra Petch hoặc thiếu kiểu chữ thì dùng "Segoe UI".
- Quy tắc: font của `Get` chỉ để vẽ chữ, không gán vào `Control.Font`. Lý do ghi trong code: `GameForm`, `LanGameForm` `Dispose` font của control lúc đóng; nếu đó là font dùng chung thì form mở sau báo lỗi "Parameter is not valid". Gán cho control thì dùng `Create`.

**Liên kết:** `RetroTheme.SetFont` dùng `Create`; `RetroPainter`, `RetroForm`, `RetroLayout` dùng `Get` và `Family`.

**Kiến thức môn học:** `PrivateFontCollection`; tài nguyên nhúng (`EmbeddedResource`, `GetManifestResourceStream`); P/Invoke `DllImport` và `Marshal`; hàm dựng tĩnh; `Dictionary` với khóa tuple; `IDisposable` và ai tạo thì người đó hủy.

### RetroBar.cs (124 dòng)

**Vai trò:** Vẽ lại `ProgressBar` (thanh máu boss) thành thanh pixel: các khối đỏ neon trên nền tối, viền đỏ. Code của form vẫn đặt `Value` như cũ.

**Thành phần chính:**
- Lớp `RetroBar : NativeWindow`: gắn vào cửa sổ (handle) của thanh để nhận thông điệp Windows.
- Hằng `WmPaint` (0x000F), `WmEraseBkgnd` (0x0014), `WmPrintClient` (0x0318).
- `Attach(ProgressBar)`: gắn kiểu vẽ; `RetroTheme.Apply` gọi khi gặp `ProgressBar`.
- `WndProc`: tự xử lý thông điệp vẽ thay Windows.
- `Paint(Graphics)`: tô nền, viền đỏ, chia thanh thành các khối bằng nhau, tô số khối theo `Value`; khối đầy có dải sáng ở 25% phía trên (màu pha bằng `BoardPalette.Blend`).
- `PaintStruct`, `BeginPaint`, `EndPaint`: khai báo hàm `user32.dll` qua `DllImport`, cấu trúc gắn `[StructLayout(LayoutKind.Sequential)]`.

Trích `UI/RetroBar.cs` dòng 41–70:

```csharp
protected override void WndProc(ref Message m)
{
    switch (m.Msg)
    {
        case WmEraseBkgnd:
            m.Result = 1;
            return;
        case WmPrintClient:
            // ...
            using (var g = Graphics.FromHdc(m.WParam))
                Paint(g);
            return;
        case WmPaint:
            var ps = new PaintStruct();
            IntPtr hdc = BeginPaint(Handle, ref ps);
            try
            {
                using var g = Graphics.FromHdc(hdc);
                Paint(g);
            }
            finally
            {
                EndPaint(Handle, ref ps);
            }
            return;
        default:
            base.WndProc(ref m);
            return;
// ...
```

- `ProgressBar` do Windows vẽ, không có sự kiện `Paint`, nên phải chặn ở mức thông điệp.
- `WM_ERASEBKGND`: trả 1 (coi như đã xóa nền) để nền không nháy.
- `WM_PRINTCLIENT`: khi chụp cửa sổ (`DrawToBitmap`), vẽ vào thiết bị vẽ được gửi kèm.
- `WM_PAINT`: gọi `BeginPaint`, vẽ bằng GDI+, rồi `EndPaint` trong `finally`. Không gọi `base`, nên Windows không vẽ thanh mặc định nữa.
- Thông điệp khác giao lại cho Windows (`base.WndProc`).

Trích `UI/RetroBar.cs` dòng 85–93:

```csharp
// Chia phần trong thành các khối bằng nhau, tô số khối theo tỉ lệ Value.
Rectangle inner = Rectangle.Inflate(box, -b - 1, -b - 1);
int gap = Math.Max(1, RetroTheme.Px(_bar, 2));
int block = Math.Max(3, RetroTheme.Px(_bar, 8));
int count = Math.Max(1, (inner.Width + gap) / (block + gap));
float width = (inner.Width - gap * (count - 1)) / (float)count;

int range = Math.Max(1, _bar.Maximum - _bar.Minimum);
int filled = (int)Math.Ceiling(count * (double)(_bar.Value - _bar.Minimum) / range);
```

- Mỗi khối khoảng 8 điểm ảnh, cách nhau 2 điểm ảnh (đã đổi theo DPI bằng `Px`).
- `count` là số khối vừa bề ngang; `width` chia đều phần dư cho các khối.
- `filled` là số khối tô đỏ, tỉ lệ với `Value` trong khoảng `Minimum`–`Maximum`, làm tròn lên để còn chút máu vẫn thấy một khối.

**Liên kết:** `RetroTheme.Apply` gọi `RetroBar.Attach`. Thanh máu boss nằm trong `GameForm` (phần khác). Dùng `BoardPalette.Blend` (phần bàn chơi).

**Kiến thức môn học:** `ProgressBar`; `NativeWindow`, `WndProc`, thông điệp Windows; P/Invoke `DllImport`, `StructLayout`; `try/finally`; GDI+ `Graphics.FromHdc`.

### RetroFullScreen.cs (206 dòng)

**Vai trò:** Chế độ toàn màn hình bằng phím F11 cho các màn chính: cửa sổ bỏ viền, phủ kín màn hình. Màn bố cục cố định được phóng đều rồi đặt giữa; tắt thì trả lại y nguyên.

**Thành phần chính:**
- `Preferred`: người chơi đang chọn toàn màn hình; màn mở sau cũng toàn màn hình tới khi nhấn F11 lần nữa.
- `CanUse(form)`: `ClosingForm` và `RetroMessageBox` không được toàn màn hình (hộp thoại nhỏ).
- `Toggle(form)`: đảo lựa chọn rồi `Sync`.
- `Sync(form)`: đưa form về đúng lựa chọn hiện tại; `RetroForm` gọi ở `OnLoad` và `OnActivated`.
- Lớp `State`: lưu mọi thứ trước khi vào toàn màn hình (`FormBorderStyle`, `Bounds`, `MinimumSize`, `MaximumSize`, `MaximizeBox`, `StartPosition`, `Padding`; cùng vị trí, font, lề của mọi control, bề rộng cột `ListView`, `ZoomFactor` của `RichTextBox`, `ItemHeight` của ô chọn tự vẽ).
- `Enter(form)`: chọn màn hình (theo form đang dùng), lưu trạng thái, đặt `FormBorderStyle.None`, `Bounds = screen`, phóng nội dung nếu là màn bố cục cố định (`RetroLayout.HasFixedLayout`).
- `Exit(form, state)`: trả lại mọi thứ đã lưu, đặt cửa sổ giữa màn hình hiện tại.
- `Save`, `ScaleContent`, `Descendants` (duyệt cây control bằng `yield return`).
- Màn tự giãn (bàn chơi, sảnh LAN) chỉ cần to ra, `Dock` lo phần còn lại.

Trích `UI/RetroFullScreen.cs` dòng 24–39:

```csharp
public static void Toggle(RetroForm form)
{
    Preferred = form.FullScreenState is null;
    Sync(form);
}
// ...
public static void Sync(RetroForm form)
{
    if (!CanUse(form))
        return;
    if (Preferred && form.FullScreenState is null)
        Enter(form);
    else if (!Preferred && form.FullScreenState is State state)
        Exit(form, state);
}
```

- `FullScreenState` null nghĩa là đang ở cửa sổ thường; nhấn F11 thì `Preferred` thành `true`, và ngược lại.
- `Preferred` là biến tĩnh dùng chung, nên các màn mở sau (hoặc quay lại) cũng theo lựa chọn này qua `Sync`.
- `Sync` chỉ đổi khi trạng thái form khác lựa chọn, gọi nhiều lần cũng không sao.

Trích `UI/RetroFullScreen.cs` dòng 153–186:

```csharp
Size client = form.ClientSize;
float k = Math.Min(client.Width / (float)oldClient.Width,
    client.Height / (float)oldClient.Height);
var offset = new Point((int)((client.Width - oldClient.Width * k) / 2),
    (int)((client.Height - oldClient.Height * k) / 2));
form.Zoom = k;
form.ContentOffset = offset;

int S(int v) => (int)MathF.Round(v * k);
// ...
foreach (var (control, rect, font, margin, pad) in state.Controls)
{
    if (control is not RichTextBox)
        control.Font = new Font(font.FontFamily, font.SizeInPoints * k, font.Style,
            GraphicsUnit.Point, font.GdiCharSet);
    // ...
    var scaled = new Rectangle(S(rect.X), S(rect.Y), S(rect.Width), S(rect.Height));
    if (control.Parent == form)
        scaled.Offset(offset);
    control.Bounds = scaled;
}
```

- `k` = min(rộng mới / rộng cũ, cao mới / cao cũ): phóng đều hai chiều, không méo, và vừa trong màn hình.
- `offset` là khoảng dời để cả khối nằm giữa màn hình (phần dư chia đôi hai bên).
- `form.Zoom = k` để khung neon, viền, quầng sáng vẽ to theo (vì `RetroTheme.Px` nhân `Zoom`).
- Mỗi control: cỡ chữ nhân `k`, vị trí và cỡ nhân `k`; control nằm trực tiếp trên form thì dời thêm `offset`.
- `RichTextBox` (hướng dẫn) không đổi `Font` vì sẽ mất màu từng đoạn; phóng bằng `ZoomFactor` ở phần sau.
- Phần lược: lề và padding nhân `k`; control có `Dock` chỉ đổi cỡ.

**Liên kết:** `RetroForm.ProcessCmdKey` gọi `Toggle`; `RetroForm.OnLoad`, `OnActivated` gọi `Sync`. Dùng `RetroLayout.HasFixedLayout`.

**Kiến thức môn học:** `FormBorderStyle`, `Bounds`, `WindowState`, `StartPosition`; lớp `Screen`; `SuspendLayout`/`ResumeLayout`; `Dock`, `Padding`, `Margin`; hàm cục bộ; tuple; iterator `yield return`.

### RetroMessageBox.cs (117 dòng)

**Vai trò:** Hộp thoại retro thay `MessageBox` trắng của Windows: nền tối, khung neon, tiêu đề phát sáng, nút kiểu game. Tạo hoàn toàn bằng code, không có file Designer.

**Thành phần chính:**
- `RetroMessageBox : RetroForm`, `internal sealed`, hàm dựng `private`: chỉ tạo được qua hai hàm tĩnh.
- Cỡ thiết kế `DesignWidth = 640`, `DesignHeight = 360`. Form dùng `AutoScaleMode.Dpi` nên tự co giãn theo màn hình. `FixedDialog`, không có nút phóng to/thu nhỏ, không hiện trên thanh tác vụ, `StartPosition = CenterParent`.
- `titleLabel` font 22pt: vì từ 20pt trở lên nên `RetroTheme.StyleLabel` tự biến thành tiêu đề phát sáng.
- `messageLabel`: nội dung 10pt.
- Nút `yes` (`DialogResult.Yes`, `MarkPrimary`, `AcceptButton`) và nút `no` (`DialogResult.No`, `CancelButton`) nếu có.
- `Boxes.Add(new RetroBox{...})`: khung neon có quầng sáng, ô vuông ở hai góc, màu theo tham số `accent`.
- `Ask(...)` trả `DialogResult.Yes` hoặc `No`; `Inform(...)` chỉ một nút (mặc định "OK").

Trích `UI/RetroMessageBox.cs` dòng 50–66:

```csharp
var yes = new Button
{
    Name = "retroYes",
    Text = yesText,
    DialogResult = DialogResult.Yes,
    Font = new Font("Segoe UI", 12F),
    Size = new Size(190, 50),
};
RetroTheme.MarkPrimary(yes);
Controls.Add(yes);
AcceptButton = yes;

if (noText is null)
{
    yes.Location = new Point((DesignWidth - yes.Width) / 2, 230);
    CancelButton = yes;
}
```

- Gán `DialogResult` cho nút: bấm nút thì form tự đóng và `ShowDialog` trả giá trị đó, không cần viết sự kiện `Click`.
- `AcceptButton = yes`: nhấn Enter là chọn nút chính.
- Chỉ có một nút (`noText` null) thì đặt nút giữa, và Esc cũng chọn nút đó (`CancelButton = yes`).
- Có hai nút thì nút "không" bên trái, nút chính bên phải, Esc chọn nút "không" (dòng 67–81).

Trích `UI/RetroMessageBox.cs` dòng 102–116:

```csharp
public static DialogResult Ask(IWin32Window? owner, string caption, string title,
    string message, string yesText, string noText, Color? accent = null)
{
    using var box = new RetroMessageBox(caption, title, message, yesText, noText,
        accent ?? RetroTheme.Green);
    var result = box.ShowDialog(owner);
    return result == DialogResult.Yes ? DialogResult.Yes : DialogResult.No;
}
// ...
public static void Inform(IWin32Window? owner, string caption, string title,
    string message, string okText = "OK", Color? accent = null)
{
    using var box = new RetroMessageBox(caption, title, message, okText, null,
        accent ?? RetroTheme.Green);
    box.ShowDialog(owner);
}
```

- Cách gọi giống `MessageBox.Show`: một dòng, chờ người dùng trả lời.
- Không truyền màu thì khung xanh; nơi gọi truyền `RetroTheme.Yellow` (cảnh báo) hoặc `RetroTheme.Red` (lỗi).
- `Ask` đổi mọi kết quả khác `Yes` (bấm "không", Esc, đóng cửa sổ) thành `No`, nơi gọi chỉ cần so một giá trị.
- `using` bảo đảm hộp thoại được giải phóng sau khi đóng.

**Liên kết:** Dùng ở `GameOverForm` (lưu điểm), `ModeSelectForm` (khuyến nghị cỡ Lớn khi đánh boss), `MainMenuForm` (hết ván xem bot chơi), `LanLobbyForm` (mất kết nối). `RetroFullScreen.CanUse` loại hộp thoại này ra.

**Kiến thức môn học:** Tạo form hoàn toàn bằng code; `ShowDialog(owner)`; `DialogResult` gán cho `Button`; `AcceptButton`, `CancelButton`; `AutoScaleMode.Dpi`; tham số tùy chọn và kiểu nullable `Color?`; hàm dựng `private` + hàm tạo tĩnh.

### RetroSound.cs (92 dòng)

**Vai trò:** Tiếng "bíp" kiểu máy chơi game cũ khi bấm nút. Âm thanh tự sinh trong bộ nhớ (sóng vuông), không cần file .wav.

**Thành phần chính:**
- `SampleRate = 22050` mẫu mỗi giây, 8 bit, một kênh; mỗi mẫu một byte, 128 là im lặng.
- `Enabled`: cờ tắt/bật riêng của tiếng bíp (mặc định `true`; trong code hiện chưa chỗ nào đổi cờ này).
- `ClickPlayer`: `Lazy<SoundPlayer?>`, chỉ tạo âm thanh lần đầu cần dùng.
- `Click()`: phát tiếng bíp; tắt nếu `Enabled` hoặc `GameAudio.Enabled` là `false`.
- `Click880To1320()`: hai nốt ngắn đi lên, 880 Hz trong 0,030 giây rồi 1320 Hz trong 0,040 giây, âm lượng 0,22.
- `AddSquare(...)`: sinh một nốt sóng vuông, 30% cuối nhỏ dần.
- `CreatePlayer(samples)`: ghi phần đầu WAV 44 byte (RIFF, fmt, data) và các mẫu vào `MemoryStream` bằng `BinaryWriter`, rồi tạo `SoundPlayer` và gọi `Load()`.

Trích `UI/RetroSound.cs` dòng 24–36:

```csharp
public static void Click()
{
    if (!Enabled || !GameAudio.Enabled)
        return;
    try
    {
        ClickPlayer.Value?.Play();
    }
    catch (InvalidOperationException)
    {
        // Không phát được thì thôi, nút vẫn chạy bình thường.
    }
}
```

- Phím M (tắt âm thanh trong ván) đổi `GameAudio.Enabled`, nên cũng tắt luôn tiếng bíp.
- `ClickPlayer.Value` tạo âm thanh ở lần gọi đầu; tạo lỗi thì là null, `?.` bỏ qua.
- `SoundPlayer.Play()` phát ở luồng khác, giao diện không bị khựng. Lỗi phát thì bỏ qua, nút vẫn hoạt động.

Trích `UI/RetroSound.cs` dòng 47–57:

```csharp
private static void AddSquare(List<byte> samples, double frequency, double seconds,
    double volume)
{
    int count = (int)(SampleRate * seconds);
    double period = SampleRate / frequency;
    for (int i = 0; i < count; i++)
    {
        double fade = Math.Min(1.0, (count - i) / (count * 0.3));
        double level = (i % period) < period / 2 ? 1 : -1;
        samples.Add((byte)(128 + 127 * volume * fade * level));
    }
}
```

- `count`: số mẫu của nốt (tần số lấy mẫu × thời gian).
- `period`: số mẫu trong một chu kỳ sóng (22050 / 880 ≈ 25 mẫu).
- Nửa đầu chu kỳ mức +1, nửa sau mức −1: đó là sóng vuông, tiếng đặc trưng của máy 8 bit.
- `fade` bằng 1 trong 70% đầu, giảm dần về 0 trong 30% cuối, để tiếng không bị "tách" khi dừng.
- Giá trị mẫu = 128 (im lặng) cộng hoặc trừ biên độ, ép về `byte`.

**Liên kết:** `RetroPainter.AttachButton` gọi `RetroSound.Click()` khi nhấn chuột trái hoặc nhấn Space/Enter trên nút. Kiểm tra `GameAudio.Enabled` (phần âm thanh, lưu qua `UserSettings` ở Phần 7).

**Kiến thức môn học:** `System.Media.SoundPlayer`; `MemoryStream`, `BinaryWriter`; cấu trúc file WAV; `Lazy<T>`; xử lý ngoại lệ.

### Câu hỏi vấn đáp có thể gặp

- **Hỏi:** Đổi giao diện cả game có phải sửa từng form, sửa file Designer không?
  - **Đáp:** Không. Mọi form kế thừa `RetroForm`. `RetroForm` ghi đè `OnLoad`, chạy `RetroLayout.Prepare`, `RetroTheme.Apply` (đệ quy qua cây control), `RetroLayout.Arrange` trước khi form hiện. Control tìm theo tên bằng `Controls.Find`. Trong `DesignMode` thì bỏ qua nên Designer không bị ghi màu. Đổi màu cả game chỉ sửa hằng số trong `RetroTheme`.
- **Hỏi:** Sao tô giao diện ở `OnLoad` mà không ở hàm dựng?
  - **Đáp:** Hàm dựng của `RetroForm` chạy trước hàm dựng của form con, lúc đó chưa có control nào. Đến `OnLoad` thì `InitializeComponent` và các control tạo bằng code (như `cboFoodCount`) đã có đủ, nên được tô hết.
- **Hỏi:** Nút retro vẽ thế nào? Có phải tự viết control nút mới không?
  - **Đáp:** Không. Vẫn là `Button` của Designer. `RetroPainter.AttachButton` gắn sự kiện `Paint` và vẽ đè: nền `LinearGradientBrush`, viền 2 điểm ảnh, vát cạnh sáng trên trái tối dưới phải, chữ in hoa. Trạng thái rê chuột, bấm giữ lưu trong `ConditionalWeakTable`. Sự kiện `Click` của form không đổi gì.
- **Hỏi:** Tiêu đề phát sáng làm bằng gì?
  - **Đáp:** Đổi chữ thành `GraphicsPath` bằng `AddString`, vẽ viền path ba lần bằng nét dày mờ dần (16, 10, 6 điểm ảnh, alpha 22, 38, 60), thêm bóng đổ dời 3 điểm ảnh, rồi tô kín chữ. Độ sáng nhân hệ số theo hàm sin chu kỳ 2,5 giây, một `Timer` 60 ms vẽ lại.
- **Hỏi:** Font Chakra Petch đâu ra, máy chưa cài font có chạy được không?
  - **Đáp:** Font nhúng trong exe (`EmbeddedResource`). `RetroFonts` đọc ra mảng byte, chép vào vùng nhớ bằng `Marshal`, rồi báo cho GDI+ bằng `PrivateFontCollection.AddMemoryFont` và cho GDI bằng `AddFontMemResourceEx` (gọi qua `DllImport`). Nạp lỗi thì dùng Segoe UI.
- **Hỏi:** Nhấn F11 thì các control to ra thế nào mà không lệch bố cục?
  - **Đáp:** `RetroFullScreen` lưu vị trí, font, lề của mọi control, bỏ viền cửa sổ, phủ kín màn hình. Tính `k` = min(rộng mới / rộng cũ, cao mới / cao cũ), nhân vị trí, cỡ, chữ của mọi control với `k`, dời cả khối vào giữa; `RetroForm.Zoom = k` để khung neon to theo. Nhấn F11 lần nữa thì trả lại đúng giá trị đã lưu.

## Phần 9 – Kiểm thử (SnakeGame.Tests)

Project `game/SnakeGame.Tests` dùng **xUnit**, gồm 44 file và 536 ca test. Lần chạy trên bản `v1.0`: 535 ca qua, 1 ca bỏ qua. Ca bỏ qua là ca lấy số liệu báo cáo trong `BfsBotTests`, chỉ chạy khi cần.

Project game cho phép project test thấy phần `internal` bằng dòng `<InternalsVisibleTo Include="SnakeGame.Tests" />` trong `SnakeGame.csproj`.

### TestHelpers.cs

**Vai trò:** công cụ dùng chung cho mọi test.

**Thành phần chính:**

- `ScriptedController`: một `IController` trả lần lượt các hướng cho sẵn, hết thì trả `null`. Dùng để điều khiển rắn chính xác từng tick.
- `TestHelpers.CreateEngine(width, height, rules)`: tạo engine bàn nhỏ, không tự sinh mồi, `Random(1)` cố định.
- `AddSnake(id, direction, controller, body)`: đặt rắn ở đúng các ô muốn thử.

### Các nhóm test

| Nhóm | File | Kiểm tra gì |
|---|---|---|
| Lõi game | `GameEngineTests`, `MultiSnakeTests`, `SnakeDiedTests`, `PlayersAndWallsTests`, `Week5CoreTests`, `GameOverDelayTests`, `HumanAndBotGameOverTest` | Di chuyển, va chạm hai pha, đổi chỗ đầu, đi vào ô đuôi, hết ván |
| Chế độ chơi | `ModeCatalogTests`, `Week4RulesTests`, `WrapEdgeTests` | Thứ tự rule, bảng xung đột, Không viền, Cổng, Mọc tường, Mồi độc |
| Mồi và hiệu ứng | `GoldFoodTests`, `LightningFoodTests`, `IceFoodTests`, `ShieldFoodTests`, `GhostFoodTests`, `TimedEffectTests`, `SpecialFoodLimitTests`, `FoodAndSettingsTests` | Thời hạn theo tick, cộng dồn, khiên đỡ một lần, tối đa một mồi đặc biệt |
| Boss | `BossRuleTests`, `BossAttackTests`, `BossDamageTests`, `BossEnrageTests`, `BossEnragedDamageTests`, `BossMoveTests`, `BossBulletTests`, `BossBulletFoodCountTests`, `BossCoopTests`, `BossObstacleTests`, `BossSnapshotTests`, `BfsBossTests` | Máy trạng thái đòn, báo trước đủ lâu, nổi giận, đạn, boss là vật cản |
| AI | `GreedyBotTests`, `BfsBotTests`, `HamiltonBotTests` | Không tự chết khi còn đường, chu trình Hamilton đúng, số liệu so sánh |
| Mạng | `NetworkTests`, `LanSessionTests`, `SnapshotBufferTests`, `SnapshotTests`, `LanSoundTests` | Gửi nhận qua 127.0.0.1, ping, hết giờ, bộ đệm, snapshot qua JSON |
| Giao diện và lưu file | `HighScoreTests`, `UserSettingsTests`, `KeyBoardControllerTests`, `GameMusicTests` | Bảng điểm cao, cài đặt, hàng đợi phím, chọn bản nhạc |
| Ghép tổ hợp | `CombinationTests` | 52 cách trộn chế độ × 1, 2, 4 rắn × 2 cỡ bàn, kiểm bất biến mỗi tick |

### CombinationTests.cs

**Vai trò:** bằng chứng cho "liên kết tốt": mọi chức năng chạy chung với nhau không lỗi.

**Cách làm:**

- `ModeSets()` sinh mọi tập con của 7 chế độ bằng bitmask, bỏ tập có cặp xung đột, còn 52 tập.
- Với mỗi tập, chạy ván bot tối đa 1.000 tick. Sau mỗi tick kiểm tra bất biến: rắn không ra ngoài bàn, mồi không nằm trên thân hay trên tường, tối đa một mồi đặc biệt, không vật gì nằm trong boss.
- Cứ 25 tick, chuyển trạng thái thành JSON rồi dựng lại như máy khách LAN; kết quả phải giống hệt.

Chi tiết code xem `CODE_SLIDE.md`, slide 8.

## Phụ lục – Những chỗ cần biết trước khi vấn đáp

Khi đọc toàn bộ code để viết tài liệu này, nhóm thấy một số chỗ chú thích không còn khớp với code, và vài lỗi nhỏ. Không chỗ nào làm game chạy sai, nhưng thầy mở đúng file ra hỏi thì cần biết trước. Chỗ nào sửa được trước buổi báo cáo thì nên sửa (game đã chốt `v1.0`; sửa thì làm bản vá nhỏ).

### Đã sửa ngày 15/12

Ba việc dưới đây được phát hiện khi viết tài liệu này và đã sửa ngay (sau bản `v1.0`):

- **Màn Hướng dẫn:** trước chỉ nói hai chế độ Cổ điển và Không viền. Nay `UI/HelpForm.resx` có đủ 7 chế độ, 5 mồi đặc biệt, các phím M, V, F11, + và -, bot, chơi LAN, cỡ bàn đúng (Vừa là 26 × 17).
- **Màn kết quả nhiều người:** trước chỉ in `scores[0]` và `scores[1]`. Nay hiện đủ 3–4 rắn (xem mục `MultiplayerGameOverForm.cs` ở Phần 7).
- **Ghi chú báo cáo:** bộ đệm LAN "êm 10 giây" sửa thành 5 giây đúng với `CalmMs = 5_000`; bài 7 thêm ghi chú máu boss hiện là 50 (`MaxHealth = 50`).

### Chú thích không khớp code

| File | Chú thích nói | Code thật |
|---|---|---|
| `Core/GameSettings.cs` dòng 59, 141 | Số mồi chỉ được 1, 3 hoặc 5 | `AllowedFoodCounts` là `{ 1, 3, 5, 7, 10 }` |
| `Core/Modes/RelaxRule.cs` dòng 8 | Xung đột với Cổ điển, Không viền, Mồi độc | `ModeCatalog` còn cặp Thư giãn – Đánh boss |
| `Core/Snake.cs` dòng 51–52 | Đi xuyên tường bằng `OnCollision` | Engine hỏi `WrapEdge` trước, nên nhánh tường trong `BorderlessRule.OnCollision` gần như không chạy tới |
| `Core/PlayerKind.cs` dòng 8 | `KeyboardController` nằm bên giao diện | Nằm ở `Core/KeyboardController.cs` |
| `Core/Bosses/Boss.cs` dòng 36–37 | Nổi giận thì đi nhanh hơn nhờ `EnragedSpeedup` | `EnragedSpeedup` rút ngắn thời gian báo trước; tốc độ đi dùng `EnragedMoveSpeedup = 2.55` |
| `Core/Bosses/BossAttackSafety.cs` dòng 9 | Đòn thường tối đa 1/5 bàn (`MaxShare = 5`) | Hằng này không được dùng ở đâu; chỉ `EnragedMaxShare = 3` được dùng |
| `AI/AiController.cs` dòng 117 | "Vượt qua hết 4 kiểm tra" | Hàm `IsSafe` có 5 kiểm tra (thứ 5 là thân rắn) |
| `AI/HamiltonBot.cs` (chú thích lớp) | Liệt kê các trường hợp nhường cho BFS | Thiếu chế độ boss, trong khi `CanUseCycle` có loại `BossRule` |
| `Core/Foods/TimedEffect.cs` (`OnTick`) | Gọi cuối mỗi tick | Gọi trong `UpdateEffects`: sau khi rắn đi, trước khi ăn mồi |
| `UI/RetroSound.cs` (`Enabled`) | Cờ tắt tiếng bíp | Không chỗ nào gán cờ này; chỉ `GameAudio.Enabled` (phím M) thật sự tắt tiếng |

### Lỗi nhỏ, không ảnh hưởng khi chơi

- `HighScoreManager.Load` bắt mọi `Exception` và trả danh sách rỗng. Nếu `highscore.json` hỏng, lần lưu sau ghi đè file và điểm cũ mất, không có cảnh báo.
- `MainMenuForm` tạo `HighScoreForm`, `HelpForm`, `ClosingForm` mà không có `using`, nên các form này không được `Dispose`.
- Code thừa: `LanLobbyForm.NewCombo` không ai gọi; `LineConnection.Receive` (dùng `Monitor.Wait`) và `LanHost.GetLocalIPv4Addresses` chỉ test dùng.
- `AiController.IsSafe` không tính ô báo trước của boss và không tính đâm đầu nhau; chỉ `BfsBot` xử lý hai việc này. `GreedyBot` không có kiểm tra ngõ cụt, đúng với vai trò mức Dễ.
