# Ghi chú báo cáo cuối kỳ — kỹ thuật, thuật toán, dàn ý nói

> File sống: mỗi khi đọc hoặc viết code mới (AI, LAN, mồi đặc biệt, màn chọn chế độ…), thêm kỹ thuật vào **mục 2** và câu hỏi vào **mục 5**.
> Trạng thái ghi theo nhánh `main` ngày **18/11/2026**: mốc 1 + Core tuần 4–5 đã merge, **132 test chạy qua hết** (`dotnet test game/SnakeGame.sln`).
> Buổi báo cáo gồm: trình bày bài toán → giải pháp kỹ thuật → giảng viên hỏi về đồ án.

## 1. Bài toán (nói trong 1–2 phút)

**Bề ngoài:** rắn đi trên lưới, ăn mồi thì dài ra, đụng tường hoặc thân thì thua.

**Bài toán thật nhóm phải giải** (đây là chỗ biến đề tài quen thuộc thành có nội dung kỹ thuật):

| # | Thách thức | Vì sao khó |
|---|---|---|
| 1 | Vòng lặp game chạy đều, không đơ, không nháy hình | WinForms là ứng dụng hướng sự kiện, không có sẵn "game loop" |
| 2 | Nhận phím chính xác | Phím mũi tên bị control khác "ăn mất"; bấm nhanh 2 phím trong 1 tick làm rắn quay đầu 180° tự cắn mình |
| 3 | Va chạm đúng khi **nhiều rắn đi cùng lúc** | Hai đầu vào cùng một ô, hai rắn đổi chỗ đầu cho nhau, đi vào ô đuôi vừa dời đi |
| 4 | **Nhiều chế độ chơi và trộn được với nhau** | Mỗi chế độ đổi luật ở một chỗ khác nhau; có cặp chế độ mâu thuẫn |
| 5 | Sinh mồi/tường đúng chỗ | Không đè lên rắn, tường, mồi khác; không treo khi bàn gần kín |
| 6 | Kiểm thử được thứ có yếu tố ngẫu nhiên | Vị trí mồi random thì test không lặp lại được |
| 7 | Mở rộng: 2 người, AI, LAN | Nếu engine chỉ viết cho 1 rắn thì về sau phải viết lại |

## 2. Giải pháp kỹ thuật (kho để nói và trả lời)

Mỗi mục: **làm gì → ở đâu → nói thế nào**.

### 2.1. Kiến trúc tách Core và UI

- `Core/` (engine, luật, mồi) **không tham chiếu WinForms**; `UI/` chỉ vẽ và nhận phím. → [GameEngine.cs](../game/SnakeGame/Core/GameEngine.cs)
- Core báo cho UI bằng **event** chuẩn .NET (`EventHandler<T>` + lớp `EventArgs` tự tạo, hàm `protected virtual OnXxx`): `ScoreChanged`, `FoodEaten`, `GameOver`. Đây đúng mẫu `Clock` ở chương 2 (mẫu Observer). → [GameEventArgs.cs](../game/SnakeGame/Core/GameEventArgs.cs)
- Lợi ích để nói: test được engine mà không mở cửa sổ; LAN/AI dùng lại engine; 4 người làm song song vì chốt interface trước (10/11).
- `GameEngine` là `partial class`: phần snapshot cho LAN tách sang [GameEngine.Snapshot.cs](../game/SnakeGame/Core/GameEngine.Snapshot.cs).

### 2.2. Game loop bằng Timer + máy trạng thái

- `System.Windows.Forms.Timer` mỗi lần `Tick` gọi `engine.Tick()` rồi `board.Invalidate()`; sau mỗi tick gán lại `Interval` để game nhanh dần. → [GameForm.cs:192](../game/SnakeGame/UI/GameForm.cs#L192)
- Vì Timer WinForms chạy **trên luồng giao diện** nên không cần `lock`, không lỗi cross-thread. Không dùng `Thread.Sleep` (sẽ đơ form).
- Tên đầy đủ `System.Windows.Forms.Timer` vì project bật ImplicitUsings, trùng tên với `System.Threading.Timer`.
- `GameState`: `Playing → Paused → Playing`, `Playing → GameOver`. `Tick()` không làm gì nếu không ở `Playing`. Phím **P** dừng/chạy cả engine lẫn Timer.
- **Thời gian tính theo số tick (`TickCount`), không theo đồng hồ** → tạm dừng, LAN, replay không bị lệch.

### 2.3. Một bước `Tick()` — thuật toán trung tâm

→ [GameEngine.cs:141](../game/SnakeGame/Core/GameEngine.cs#L141). Thứ tự xử lý:

1. Mỗi rắn hỏi `IController` hướng mới; **bỏ lệnh ngược 180°**; tính `NextHead`.
2. Đầu ra ngoài bàn → hỏi các rule (Không viền thì gói sang cạnh đối diện, Cổ điển thì chết).
3. Đầu vào ô tường trong bàn (`Walls`, kiểu `Obstacle`). Xét **sau** bước 2 để ô vừa xuyên cạnh mà trúng tường vẫn tính.
4. Xác định rắn nào sắp ăn mồi (để biết **đuôi có đứng yên không**).
5. **Tìm hết va chạm trước, xử lý sau** → mọi rắn được coi như di chuyển đồng thời, kết quả không phụ thuộc thứ tự rắn trong danh sách.
6. Rắn sống di chuyển; ăn mồi: cộng điểm, tăng tốc, áp hiệu ứng mồi, gọi `rule.OnFoodEaten`.
7. Bù mồi, gọi `rule.OnTick`, kiểm tra hết ván (1 người: rắn chết; nhiều rắn: còn ≤ 1 con, con còn lại thắng).

**Các ca va chạm khó** (đều có test):

| Ca | Xử lý | Ở đâu |
|---|---|---|
| Đi vào ô đuôi cũ khi **không** ăn mồi | **Hợp lệ** vì đuôi dời đi cùng tick. So với "thân sau khi đi" = các đốt cũ bỏ đuôi | `BodyAfterMoveContains` [GameEngine.cs:362](../game/SnakeGame/Core/GameEngine.cs#L362) |
| Đi vào ô đuôi khi rắn đang mọc dài | Chết, vì đuôi đứng yên | cùng hàm, tham số `keepsTail` |
| Hai đầu cùng vào một ô | Cả hai chết (`HeadOn`) | `FindBodyCollision` [GameEngine.cs:326](../game/SnakeGame/Core/GameEngine.cs#L326) |
| Hai rắn **đổi chỗ đầu** cho nhau | Cả hai chết. Nếu chỉ so ô đích sẽ bỏ sót vì hai đầu "đi xuyên qua nhau" | `other.NextHead == snake.Head && head == other.Head` |
| Hai rắn lao vào cùng một mồi | Đâm đầu, không ai được điểm, mồi còn nguyên | bước 6 bỏ qua rắn đã chết |
| Rắn đã chết | Không còn là chướng ngại, ô của nó được sinh mồi | chỉ xét danh sách `moving` |

Độ phức tạp một tick: k rắn, rắn dài n → khoảng O(k²·n). Bàn lớn nhất 35×24 = 840 ô nên luôn rất nhanh.

### 2.4. Rắn và tọa độ

- `Point` là `readonly record struct` → **so sánh theo giá trị**, dùng làm khóa trong `HashSet<Point>`/`Dictionary` được, không cấp phát heap. → [Point.cs](../game/SnakeGame/Core/Point.cs)
- Thân rắn là `List<Point>`, `[0]` là đầu. Đi một bước = chèn đầu mới, bỏ đuôi; đang mọc thì giữ đuôi (`PendingGrowth`, mồi nhiều đốt mọc dần qua các tick). → [Snake.cs:75](../game/SnakeGame/Core/Snake.cs#L75)
- `Direction.Opposite()` là extension method dùng để chặn quay đầu.

### 2.5. Nhận phím: `ProcessCmdKey` + hàng đợi phím

- Bắt phím trong `ProcessCmdKey` thay vì `KeyDown` vì phím mũi tên bị control đang focus (nút, label…) dùng để chuyển focus. → [GameForm.cs:206](../game/SnakeGame/UI/GameForm.cs#L206)
- **Hàng đợi phím** cho mỗi rắn ([KeyboardController.cs](../game/SnakeGame/Core/KeyboardController.cs)): mỗi tick engine lấy **đúng một** hướng. Bấm nhanh "lên rồi trái" khi đang đi phải → tick 1 lên, tick 2 trái, không bị quay 180° trong 1 tick. Giới hạn 4 lệnh, bỏ lệnh trùng lệnh cuối để không bị trễ khi giữ phím.
- `IController` là **Strategy**: bàn phím, AI, máy khác qua LAN chỉ là 3 lớp khác nhau, engine không cần biết.

### 2.6. Chế độ chơi: `IGameRule` (plugin) + `ModeCatalog` (trộn chế độ)

- Mỗi chế độ là **một lớp** cài `IGameRule` với 4 điểm móc: `OnStart`, `OnTick`, `OnFoodEaten`, `OnCollision`. Interface dùng **default interface method** (C# 8) nên rule chỉ viết hàm nó cần. → [IGameRule.cs](../game/SnakeGame/Core/Modes/IGameRule.cs)
- Xử lý va chạm theo kiểu **chuỗi trách nhiệm (Chain of Responsibility)**: engine hỏi từng rule theo thứ tự, rule nào trả `true` là đã nhận xử lý; không ai nhận thì rắn chết. → `HandleCollision` [GameEngine.cs:312](../game/SnakeGame/Core/GameEngine.cs#L312)
- Đã có 6 chế độ:

| Chế độ | Kỹ thuật |
|---|---|
| Cổ điển | Nhận va chạm tường → giết rắn |
| Không viền | Sửa `NextHead` bằng **modulo dương** `((v % n) + n) % n` (vì `-1 % 25 = -1` trong C#) → [BorderlessRule.cs](../game/SnakeGame/Core/Modes/BorderlessRule.cs) |
| Thư giãn | Nhận **mọi** va chạm (không bao giờ thua), tường thì gói như Không viền |
| Mọc tường | Ăn mồi → thêm 1 ô vào `Walls`, chọn từ ô trống **cách đầu rắn ≥ 2 ô** (khoảng cách Chebyshev, tính cả đường chéo) → [WallGrowRule.cs](../game/SnakeGame/Core/Modes/WallGrowRule.cs) |
| Mồi độc | Ăn mồi thường → thêm mồi độc (tối đa 5, xa đầu rắn); ăn mồi độc → chết |
| Cổng dịch chuyển | Mồi theo cặp cùng `PairId`; ăn một đầu thì đầu rắn **dịch chuyển** sang đầu kia, thân đi theo ở các tick sau. Rule **không giữ trạng thái** (mã cặp tính lại từ mồi đang có) → [PortalRule.cs](../game/SnakeGame/Core/Modes/PortalRule.cs) |

- **Trộn chế độ** = đưa nhiều rule vào danh sách. [ModeCatalog.cs](../game/SnakeGame/Core/Modes/ModeCatalog.cs) lo:
  - **Thứ tự gọi chuẩn**: xử lý cạnh bàn → Cổng → Mọc tường → Mồi độc (cổng đứng trước để tường/mồi độc mới tránh được đầu rắn vừa dịch chuyển).
  - **Bảng cặp xung đột**: Cổ điển/Không viền/Thư giãn loại trừ nhau; Thư giãn xung đột Mồi độc (hứa không thua). Có hàm `GetBlocked` để màn hình chọn chế độ làm mờ ô.
  - Mỗi chế độ lưu một **factory** `Func<IGameRule>` → mỗi ván tạo rule mới.
- Thêm chế độ mới = 1 lớp mới + 1 dòng trong `ModeCatalog`, **không sửa engine** (nguyên lý đóng/mở – Open/Closed).

### 2.7. Sinh mồi: chọn từ danh sách ô trống

- Không "random rồi thử lại nếu trúng rắn" (bàn gần kín sẽ thử rất lâu, kín hẳn thì treo). Thay vào đó: gom ô bị chiếm vào `HashSet`, duyệt bàn lấy **danh sách ô trống**, random một chỉ số. O(W·H), luôn kết thúc; bàn kín thì không sinh. → [FoodSpawner.cs:14](../game/SnakeGame/Core/Foods/FoodSpawner.cs#L14)
- Tham số `isBlocked` (một hàm `Func<Point,bool>`) cho rule thêm điều kiện riêng, ví dụ không sát đầu rắn. Tường và mồi độc dùng lại cùng hàm.
- Mồi độc và cổng **không tính** vào số mồi đã chọn (1/3/5), để các chế độ đó không làm mất mồi thường.

### 2.8. Ngẫu nhiên tất định để kiểm thử

- Engine nhận `Random` qua constructor (**dependency injection**). Test truyền `new Random(seed)` → cùng seed thì mồi, tường mọc đúng cùng chỗ, test lặp lại được. Mọi chỗ random trong Core đều dùng `game.Random`, không tự `new Random()`.

### 2.9. Tốc độ tăng dần

- `Interval = max(Interval_đầu − ⌊mồi_đã_ăn / 5⌋ × 10, 50)` ms. 3 mức đầu: chậm 200, vừa 150, nhanh 100 ms. → [GameSettings.cs:149](../game/SnakeGame/Core/GameSettings.cs#L149)
- Cỡ bàn: nhỏ 15×10, vừa 25×17, lớn 35×24. `GameSettings` kiểm tra hợp lệ (1–4 người, mỗi kiểu phím chỉ một rắn, số mồi 1/3/5).

### 2.10. Vẽ bằng GDI+

- `BoardControl` kế thừa `Panel` để bật `DoubleBuffered` (thuộc tính protected) → vẽ vào bộ đệm rồi mới đưa ra màn hình, **không nháy**. Tự vẽ trong `OnPaint`, không dùng `PictureBox` mỗi đốt (chậm, nháy khi rắn dài). → [BoardControl.cs:42](../game/SnakeGame/UI/BoardControl.cs#L42)
- **Co giãn theo cửa sổ**: `cellSize = min(rộng/số_cột, cao/số_hàng)` để ô luôn vuông, cộng `offset` để căn giữa bàn; `ResizeRedraw = true` vẽ lại khi đổi cỡ.
- Thứ tự vẽ: mồi → rắn (đầu màu khác) → lưới → chữ "TẠM DỪNG" căn giữa bằng `StringFormat` (chương 6).
- Pen/Brush/Font tạo trong `OnPaint` đều bọc `using` để giải phóng tài nguyên GDI.

### 2.11. Menu, màn hình thua, điểm cao

- Luồng form: `MainMenuForm` → `GameForm.ShowDialog()` → trả `DialogResult.OK` khi thua → `GameOverForm.ShowDialog()` → OK là chơi lại (vòng `while`), Cancel/Esc về menu. Truyền dữ liệu giữa form qua constructor (`GameSettings`, điểm, tên chế độ) và thuộc tính `FinalScore`. → [MainMenuForm.cs:30](../game/SnakeGame/UI/MainMenuForm.cs#L30)
- `FormClosing` + `ClosingForm` hỏi xác nhận thoát, chỉ hỏi khi `CloseReason.UserClosing`.
- **Kiểm tra tên bằng Regex** `^[\p{L}\p{N}_\s]{1,20}$` (`\p{L}` là mọi chữ cái Unicode → nhận tên tiếng Việt có dấu) + `ErrorProvider` báo lỗi cạnh ô nhập. → [GameOverForm.cs:156](../game/SnakeGame/UI/GameOverForm.cs#L156)
- **Bảng điểm cao**: lưu JSON (`System.Text.Json`), `HighScoreEntry : IComparable` sắp điểm giảm dần, bằng điểm thì ai đạt trước xếp trên; chỉ giữ **top 10**; file hỏng/không có → danh sách rỗng, game không văng. Hiển thị bằng `ListView` dạng Details. → [HighScoreManager.cs](../game/SnakeGame/UI/HighScoreManager.cs)

### 2.12. Snapshot trạng thái (chuẩn bị cho LAN)

- `CreateSnapshot()` chụp toàn bộ ván (rắn, mồi, tường, tick, trạng thái) thành `record` chỉ có dữ liệu → `ToJson()` ra **một dòng JSON**, enum ghi bằng tên. `ApplySnapshot()` áp ngược lại, giữ `Controller` của rắn cùng Id. Có **số phiên bản** để hai máy khác phiên bản nhận ra nhau. → [GameSnapshot.cs](../game/SnakeGame/Core/GameSnapshot.cs)
- Ý tưởng LAN: **máy chủ là nguồn sự thật duy nhất** (authoritative server); máy khách chỉ gửi phím lên và vẽ snapshot nhận về. Gửi toàn bộ trạng thái mỗi tick (vài trăm byte) đơn giản hơn đồng bộ từng thay đổi.

### 2.13. Kiểm thử và quy trình nhóm

- **xUnit, 132 test**: engine (di chuyển, va chạm, ăn mồi, tạm dừng), nhiều rắn, từng chế độ, trộn chế độ chạy nhiều tick, sinh mồi khi bàn gần kín/kín hẳn, settings, điểm cao (file hỏng, top 10), snapshot qua JSON rồi áp lại.
- `ScriptedController` trong test: controller trả lần lượt các hướng cho sẵn → dựng chính xác từng tình huống va chạm. → [TestHelpers.cs](../game/SnakeGame.Tests/TestHelpers.cs)
- GitHub: mỗi người một nhánh, mở Pull Request, nhóm trưởng review rồi merge; mỗi Form chỉ người phụ trách sửa `.Designer.cs` để tránh conflict.

### 2.14. Phần chưa có trên `main` — điền khi merge

- [ ] **Mồi đặc biệt** (`IFoodEffect`: Vàng, Tia chớp, Băng, Khiên, Bóng ma…), hiệu ứng có thời hạn theo tick — nhánh `phuoc/moi-dac-biet`.
- [ ] **AI**: Greedy (tham lam), BFS (+ kiểm tra còn đường về đuôi), Hamilton (+ đường tắt). Ghi: thuật toán, độ phức tạp, khi nào bot thua.
- [ ] **LAN**: `TcpListener`/`TcpClient`, luồng nền đọc gói tin + hàng đợi có `lock` (producer–consumer, chương 8), xử lý mất kết nối.
- [ ] **Màn hình chọn chế độ** dùng `ModeCatalog.GetBlocked` để làm mờ chế độ xung đột.
- [ ] **Hai người chung máy** (WASD), HUD, hiệu ứng, âm thanh (`SoundPlayer`, MCI).

## 3. Hạn chế hiện tại — biết trước để không bị bất ngờ

Ghi theo `main` ngày 18/11. Sửa xong mục nào thì gạch mục đó.

- Menu mới cho chọn **Cổ điển / Không viền**; 4 chế độ còn lại đã chạy trong engine và test nhưng **chưa chọn được trên giao diện** (menu chưa dùng `ModeCatalog`).
- `BoardControl` **chưa vẽ tường** (`Walls`) và vẽ mọi mồi cùng một màu → mồi độc, cổng chưa phân biệt được khi chơi. Phải xong trước buổi báo cáo, nếu không demo Mọc tường/Mồi độc/Cổng sẽ không xem được.
- `GameForm` mới tạo một rắn điều khiển bằng phím mũi tên, chưa đọc `GameSettings.Players`.
- `HighScoreManager.AddScore` bỏ qua lỗi ghi file mà không báo người chơi.
- Thân rắn dùng `List.Insert(0)` là O(n) mỗi bước. Với bàn tối đa 840 ô thì không đáng kể; nếu bị hỏi, cấu trúc tối ưu là hàng đợi hai đầu (`LinkedList<Point>` hoặc mảng vòng) + `HashSet` các ô thân để kiểm tra va chạm O(1).

## 4. Dàn ý / kịch bản nói (cuối kỳ)

Giả định khoảng **15 phút trình bày + hỏi đáp**; đổi thời lượng thì co giãn theo tỉ lệ. Câu in nghiêng là gợi ý câu nói.

| # | Phần | Người | Thời gian | Nội dung chính |
|---|---|---|---|---|
| 1 | Mở đầu | Đạt | 0:45 | Nhóm, đề tài, mục tiêu |
| 2 | Bài toán | Đạt | 1:30 | Bảng 7 thách thức (mục 1) |
| 3 | Kiến trúc + engine | Đạt | 3:00 | Core/UI, một tick, va chạm, rule |
| 4 | Mồi, cài đặt, LAN | Phước | 2:00 | Sinh mồi, tốc độ, mồi đặc biệt, LAN |
| 5 | Bàn chơi, giao diện | Đức | 1:30 | GDI+, double buffer, phím, HUD |
| 6 | Menu, điểm cao, AI | Doanh | 2:30 | Luồng form, JSON, 3 mức AI |
| 7 | Kiểm thử, làm nhóm | Đạt | 1:00 | xUnit, seed, GitHub PR |
| 8 | Demo | Đức điều khiển, Đạt dẫn | 2:30 | Kịch bản demo bên dưới |
| 9 | Kết luận | Đạt | 0:30 | Đạt được, hạn chế, hướng phát triển |

### Phần 1 — Mở đầu (Đạt)
*"Nhóm em làm game Rắn săn mồi bằng C# WinForms. Đề tài quen thuộc, nên nhóm đặt mục tiêu không dừng ở 'ăn mồi, đụng tường thì thua', mà làm một engine cho phép nhiều chế độ chơi trộn với nhau, nhiều rắn cùng lúc, đấu với máy và chơi qua mạng LAN."*

### Phần 2 — Bài toán (Đạt)
- Chiếu bảng 7 thách thức ở mục 1. Nhấn 3 cái chính: **va chạm khi nhiều rắn đi đồng thời**, **trộn chế độ**, **kiểm thử thứ ngẫu nhiên**.
- *"Ví dụ: rắn đi vào đúng ô đuôi của nó. Nhiều bản Snake báo thua, nhưng thật ra đuôi đã dời đi cùng lúc nên đó là nước đi hợp lệ."* (câu mồi tốt để giảng viên chú ý)

### Phần 3 — Kiến trúc và engine (Đạt)
- Sơ đồ: `UI (Form, BoardControl) ⇄ GameEngine ⇄ IGameRule / IController / FoodSpawner`. Core không biết WinForms; báo ngược lên UI bằng event.
- Đi qua 7 bước của `Tick()` (mục 2.3), dừng ở bước "**tìm hết va chạm trước rồi mới xử lý**" và ca **đổi chỗ đầu**.
- `IGameRule` + chuỗi trách nhiệm; trộn chế độ, thứ tự gọi, bảng xung đột. *"Thêm một chế độ mới chỉ là thêm một lớp và một dòng khai báo, không sửa engine."*

### Phần 4 — Mồi, cài đặt, LAN (Phước)
- Sinh mồi từ danh sách ô trống (so với random thử lại), công thức tăng tốc.
- Mồi đặc biệt: mỗi loại một `IFoodEffect`, thời hạn tính theo tick. *[điền khi xong]*
- LAN: máy chủ chạy engine duy nhất, gửi snapshot JSON mỗi tick; luồng nền nhận dữ liệu + hàng đợi có `lock`. *[điền khi xong: cổng, giao thức, xử lý mất kết nối]*

### Phần 5 — Bàn chơi và giao diện (Đức)
- Vì sao tự vẽ GDI+ thay vì `PictureBox`; `DoubleBuffered` phải kế thừa `Panel`; co giãn ô vuông theo cửa sổ.
- `ProcessCmdKey` và hàng đợi phím: *"bấm nhanh hai phím trong một tick mà không có hàng đợi thì rắn quay đầu tự cắn mình."*
- Timer WinForms chạy trên luồng UI nên không cần đồng bộ. *[điền: HUD, hiệu ứng, âm thanh, màn chọn chế độ]*

### Phần 6 — Menu, điểm cao, AI (Doanh)
- Luồng form bằng `ShowDialog` + `DialogResult`, vòng chơi lại.
- Kiểm tra tên bằng Regex + `ErrorProvider`; điểm cao JSON, `IComparable`, top 10, file hỏng không văng game.
- AI ba mức *[điền khi xong]*: Greedy (nhanh nhưng tự nhốt mình), BFS (đường ngắn nhất + kiểm tra còn đường về đuôi), Hamilton (đi qua mọi ô nên không bao giờ thua, thêm đường tắt khi an toàn). Nếu có: vẽ đường đi AI dự tính lên bàn.

### Phần 7 — Kiểm thử và làm nhóm (Đạt)
- 132 test xUnit; truyền `Random` có seed; `ScriptedController` dựng tình huống. *"Mỗi ca va chạm khó trong bảng đều có một test riêng."*
- GitHub: nhánh riêng, Pull Request, review; chốt interface trước rồi mới chia việc.

### Phần 8 — Kịch bản demo (2:30)
Chuẩn bị sẵn, **chạy thử demo trên máy chiếu ít nhất một lần trước buổi báo cáo**.
1. Menu → chơi Cổ điển cỡ vừa; ăn vài mồi cho thấy dài ra và nhanh dần; bấm P tạm dừng.
2. Cố tình đi vào ô đuôi → không chết (chứng minh mục 2.3).
3. Không viền: đi xuyên cạnh.
4. Trộn Không viền + Mọc tường + Mồi độc + Cổng *(cần UI chọn chế độ và vẽ tường xong)*.
5. Hai người chung máy hoặc đấu với máy *(khi có)*.
6. Thua → nhập tên (thử tên sai để hiện `ErrorProvider`) → bảng điểm cao.
7. LAN/AI Hamilton nếu đã ổn định; nếu mạng phòng thi không ổn thì **quay video sẵn** để dự phòng.

### Phần 9 — Kết luận (Đạt)
- Đạt được: liệt kê theo thực tế lúc đó.
- Hạn chế: lấy từ mục 3 phần còn lại.
- Hướng phát triển: chế độ đánh boss, replay (đã có nền là snapshot + random seed), thêm chế độ ⭐⭐.

## 5. Câu hỏi giảng viên có thể hỏi + ý trả lời

**Kiến trúc, OOP**
- *Vì sao tách Core khỏi giao diện?* → Test được không cần mở form; AI/LAN dùng lại engine; nhiều người làm song song.
- *Interface/kế thừa/đa hình dùng ở đâu?* → `IGameRule` (6 lớp), `IController` (bàn phím, test, sau là AI/LAN), `IFoodEffect`; `BoardControl : Panel` override `OnPaint`; `HighScoreEntry : IComparable`.
- *Event/delegate dùng ở đâu?* → `ScoreChanged`, `FoodEaten`, `GameOver` theo mẫu `EventHandler<TEventArgs>`; `Func<Point,bool>` cho điều kiện chặn ô; `Func<IGameRule>` làm factory.
- *Muốn thêm một chế độ mới thì sửa những đâu?* → Một lớp cài `IGameRule` + một dòng trong `ModeCatalog` (+ cặp xung đột nếu có). Không sửa `GameEngine`.
- *Hai chế độ mâu thuẫn thì sao?* → Bảng cặp xung đột; `CreateRules` báo lỗi; giao diện làm mờ bằng `GetBlocked`; thứ tự gọi rule cố định.

**Thuật toán**
- *Rắn đi vào ô đuôi của chính nó có chết không?* → Không, nếu tick đó không ăn mồi vì đuôi dời đi cùng lúc; có, nếu đang mọc dài. Có test cho cả hai.
- *Hai rắn đâm đầu xử lý thế nào?* → Cùng vào một ô hoặc đổi chỗ đầu cho nhau → cả hai chết. Tìm hết va chạm trước rồi mới xử lý nên không phụ thuộc thứ tự.
- *Sinh mồi sao để không rơi vào thân rắn? Bàn gần kín thì sao?* → Chọn ngẫu nhiên từ danh sách ô trống, O(W·H), không bao giờ treo; bàn kín thì không sinh.
- *Không viền tính tọa độ thế nào?* → Modulo dương `((v % n) + n) % n` vì `%` của C# ra số âm với số âm.
- *Bấm hai phím thật nhanh thì sao?* → Hàng đợi phím, mỗi tick lấy một lệnh; lệnh ngược 180° bị engine bỏ.
- *Độ phức tạp một tick?* → Khoảng O(k²·n), sinh mồi O(W·H) ≤ 840 ô, không đáng kể. Có thể tối ưu bằng `HashSet` ô thân + deque (mục 3).
- *(Khi có AI)* BFS độ phức tạp O(W·H) mỗi lần tìm; vì sao cần kiểm tra đường về đuôi; Hamilton dựng chu trình thế nào trên lưới (cần ít nhất một cạnh chẵn), vì sao không bao giờ thua.

**WinForms**
- *Vì sao không nháy?* → `DoubleBuffered` trên lớp kế thừa `Panel`, vẽ trong `OnPaint`, gọi `Invalidate()`; không dùng `CreateGraphics()`.
- *Vì sao dùng `ProcessCmdKey` chứ không `KeyDown`?* → Phím mũi tên bị control đang focus dùng để chuyển focus nên không tới `KeyDown` của form.
- *Timer WinForms khác `Thread` thế nào? Có lo đồng bộ không?* → Timer chạy trên luồng UI qua vòng lặp thông điệp nên không cần `lock`; độ chính xác vài chục ms, đủ cho game theo ô. LAN mới cần luồng nền + hàng đợi có `lock`.
- *Đóng form có rò tài nguyên không?* → `OnFormClosed` dừng và `Dispose` Timer, hủy đăng ký event; Pen/Brush/Font trong `OnPaint` bọc `using`.
- *Dữ liệu truyền giữa các form thế nào?* → Constructor (`GameSettings`, điểm), thuộc tính public (`FinalScore`), `DialogResult`.

**Dữ liệu, kiểm thử**
- *Điểm cao lưu ở đâu, sắp xếp ra sao?* → `highscore.json` cạnh file chạy; `IComparable` điểm giảm dần, bằng điểm thì ai trước xếp trên; giữ 10.
- *File điểm cao bị hỏng?* → Bắt `Exception`, trả danh sách rỗng, có test.
- *Regex kiểm tra tên?* → `\p{L}` chữ cái Unicode (có dấu tiếng Việt), `\p{N}` chữ số, `_`, khoảng trắng, 1–20 ký tự.
- *Test thứ ngẫu nhiên thế nào?* → Truyền `Random` có seed qua constructor.
- *Kiến thức nào ngoài slide?* → `List<T>`/`Dictionary`/lambda/LINQ, JSON, xUnit, `ProcessCmdKey`, record/default interface method, TCP. Giải thích vì sao cần.

**Làm nhóm**
- *Phân công thế nào? Mỗi người làm gì?* → Bảng 4 người trong README; mỗi người trả lời được phần của mình **và** biết luồng một tick.
- *Tránh conflict thế nào?* → Nhánh riêng + PR + review; mỗi Form chỉ một người sửa `.Designer.cs`; chốt interface trước.

## 6. Nhật ký bổ sung

| Ngày | Đọc/viết gì | Kỹ thuật ghi thêm |
|---|---|---|
| 18/11/2026 | Toàn bộ Core, UI, Tests trên `main` | Mục 2.1–2.13, hạn chế mục 3 |
