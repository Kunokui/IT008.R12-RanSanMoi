# Ghi chú báo cáo cuối kỳ — sản phẩm cần nộp, cấu trúc hệ thống, thuật toán, demo

> File sống: mỗi khi đọc hoặc viết code mới, bổ sung vào mục 3 (thuật toán hay), mục 4 (kỹ thuật khác), mục 8 (câu hỏi) và ghi nhật ký ở mục 9.
> Trạng thái ghi theo nhánh `main` ngày **21/11/2026**: mốc 1, Core tuần 4–5 và điều khiển WASD đã merge; **132 test chạy qua hết** (`dotnet test game/SnakeGame.sln`). Mồi đặc biệt đang ở nhánh `phuoc/moi-dac-biet`, chưa merge.
> **Nộp code, video, file báo cáo và buổi báo cáo: 25/12/2026.** Nhóm vẫn giữ hạn nội bộ cũ (ngừng tính năng 6/12, xong sản phẩm 13/12); khoảng 14/12 – 24/12 để dự phòng, chỉnh sản phẩm, quay lại video và tập nói (mục 1).

## 0. Thầy chấm gì

| Thầy yêu cầu | Trong file này |
|---|---|
| **Cấu trúc hệ thống** | Mục 2 |
| **Thuật toán, giải pháp cho các bài toán (chọn cái hay nhất)** | Mục 3 (5 bài toán chính), mục 4 (kỹ thuật phụ) |
| **Video demo để thầy hậu kiểm** | Mục 6.1 |
| **Bảy thứ phải chuẩn bị** (báo cáo, slide, sản phẩm, code, video, demo trực tiếp, vấn đáp) | Mục 0.1, 6.2, 8 |

Thầy chấm chủ yếu **code và cách giải quyết vấn đề**. Thầy chấp nhận một trong hai kiểu đồ án:

- **Ít chức năng nhưng thật xuất sắc**, hoặc
- **Nhiều chức năng, chức năng nào cũng hoàn thiện và liên kết tốt với nhau.**

Không đạt kiểu nào khi: nhiều tính năng nhưng mỗi cái làm dở, hoặc có trong code mà không dùng được trên giao diện.

### 0.1. Bảy thứ phải chuẩn bị (thầy dặn 30/11)

Thầy yêu cầu nhóm chuẩn bị: **cuốn báo cáo, slide, sản phẩm, source code, video demo** (dùng để hậu kiểm), và tại buổi báo cáo là **demo trực tiếp** theo kịch bản và **vấn đáp**.

Năm thứ đầu nộp, hai thứ sau diễn ra tại buổi báo cáo. Chúng phải **khớp với nhau**: chức năng nào ghi trong cuốn báo cáo thì có trong slide, chạy được trong sản phẩm, có trong video và trả lời được khi vấn đáp. Chức năng chưa xong thì bỏ khỏi cả năm thứ, không để chỗ này có, chỗ kia không.

| # | Sản phẩm | Nội dung tối thiểu | Người chính | Bản nháp | Bản chốt |
|---|---|---|---|---|---|
| 1 | **Cuốn báo cáo** (Word, xuất PDF) | Theo dàn chương bên dưới; lấy nội dung từ mục 2–5 của file này. Mỗi người viết chương về phần mình | Đạt ghép và soát | 13/12 | 21/12 |
| 2 | **Slide** | Bám dàn ý nói ở mục 7, khoảng 15–18 trang; mỗi bài toán ở mục 3 một trang có hình. Một mẫu slide chung | Mỗi người làm trang phần mình, Đức thống nhất giao diện | 16/12 | 21/12 |
| 3 | **Sản phẩm** (bản chạy được) | Bản build bằng `dotnet publish` chạy được trên máy **không cài Visual Studio**, kèm hướng dẫn chạy ngắn. Đã thử trên ít nhất 2 máy khác nhau, kể cả LAN | Phước build, cả nhóm thử | 13/12 | 21/12 |
| 4 | **Source code** | `main` sạch: build không lỗi, test qua hết, README có hướng dẫn build/chạy/test, bỏ file và project thử nghiệm không dùng (ví dụ `game/LanTest` nếu không còn cần). Gắn tag `v1.0` cho bản nộp | Đạt | 13/12 | 21/12 |
| 5 | **Video demo hậu kiểm** | Mục 6.1. Quay trên **đúng bản code đã gắn tag** | Đức quay, mỗi người dẫn phần mình | 13/12 | 21/12 |
| 6 | **Kịch bản demo trực tiếp** | Mục 6.2: ngắn hơn video, chỉ gồm thao tác chắc chắn tái hiện được, có phương án dự phòng | Đức điều khiển | 18/12 | 24/12 (tập xong) |
| 7 | **Vấn đáp** | Mục 8. Mỗi người trả lời được phần mình, giải thích được luồng một tick, mở nhanh được code của mình | Cả nhóm | — | Tập hỏi chéo 22–24/12 |

**Dàn chương gợi ý cho cuốn báo cáo:**

1. Giới thiệu: đề tài, mục tiêu, phân công thành viên.
2. Phân tích bài toán: luật chơi, các chức năng, các thách thức kỹ thuật (va chạm đồng thời, trộn chế độ, sinh mồi, hiệu ứng, AI — phần "vấn đề" của mỗi bài ở mục 3).
3. **Cấu trúc hệ thống:** sơ đồ tầng, các interface mở rộng, luồng một tick, sơ đồ lớp chính (mục 2).
4. **Giải pháp và thuật toán:** năm bài toán theo khuôn *vấn đề → cách ngây thơ → giải pháp → test* (mục 3), kèm hình.
5. Giao diện và cách các chức năng liên kết: các màn hình, luồng form, ảnh chụp.
6. Kiểm thử: số test, cách test thứ ngẫu nhiên, bảng số liệu so sánh 3 mức AI.
7. Kết quả, hạn chế (mục 5), hướng phát triển.
8. Đối chiếu kiến thức môn học và kiến thức ngoài slide (mục 11 của `Y_TUONG.md`).
9. Phụ lục: hướng dẫn cài đặt và chạy, đường dẫn repo, đường dẫn video.

## 1. Chiến lược 3 tuần còn lại (21/11 – 13/12)

**Nhóm đang đi theo hướng "nhiều chức năng"**, nên điều quyết định điểm là **liên kết**: mọi thứ Core làm được phải chọn được trên giao diện, nhìn thấy khi chơi, và kết hợp được với nhau (trộn chế độ + mồi đặc biệt + 2 người + AI).

Hiện tại phần liên kết là chỗ yếu nhất:

| Đã có trong Core (có test) | Trên giao diện | Việc cần làm |
|---|---|---|
| 6 chế độ, trộn chế độ, bảng xung đột | Menu chỉ chọn Cổ điển / Không viền | Màn chọn chế độ dùng `ModeCatalog` (đang làm ở nhánh `doanh/greedy-bot`) |
| Tường trong bàn, mồi độc, cổng | `BoardControl` không vẽ tường, mọi mồi cùng một màu | Vẽ tường; mỗi loại mồi một màu/hình; hai đầu cổng cùng màu |
| 2–4 rắn, WASD | `GameForm` đã nhận WASD, nhưng menu chưa cho chọn số người | Menu gán `settings.Players`; màn kết quả 2 người (ai thắng) |
| Mồi đặc biệt, hiệu ứng có thời hạn | Chưa merge | Merge; HUD hiện hiệu ứng và thời gian còn lại; viền khiên |
| AI | Chưa có | Bot nào xong thì chọn được ở menu |

**Đề xuất thứ tự ưu tiên** (để nhóm chốt):

1. **Tuần 5 (đến 29/11): ngừng thêm luật mới, làm liên kết.** Mỗi chức năng Core ở bảng trên phải chơi được từ menu. Đây là điều kiện để đạt kiểu "nhiều chức năng liên kết tốt".
2. **Chọn một "chức năng xuất sắc" để làm điểm nhấn thuật toán: AI BFS + Hamilton có vẽ đường đi lên bàn.** Lý do: thầy chấm thuật toán, AI là phần có nội dung thuật toán rõ nhất, quay video dễ (người xem *thấy* thuật toán chạy), không phụ thuộc mạng.
3. **LAN chỉ giữ nếu cuối tuần 5 đã gửi nhận được trên 2 máy thật.** Nếu không, cắt LAN và dồn người vào AI + liên kết. Một tính năng LAN chập chờn trong video sẽ làm mất điểm "hoàn thiện".
4. Boss: bỏ (đúng với dự kiến từ 9/11).
5. **Tuần 6 cuối tuần ngừng tính năng**; tuần 7 chỉ sửa lỗi, quay video, viết báo cáo.

**Mốc thời gian** (hạn thật 25/12, nhưng làm theo hạn nội bộ cũ để có thời gian chỉnh):

| Mốc | Ngày | Việc |
|---|---|---|
| Ngừng thêm tính năng | 6/12 | Sau ngày này chỉ sửa lỗi và làm cho chức năng đã có hoàn thiện hơn |
| Xong sản phẩm (hạn nội bộ) | 13/12 | Bản chạy được đủ chức năng, quay **bản video đầu tiên**, bản nháp file báo cáo |
| Dự phòng, chỉnh sản phẩm | 14/12 – 20/12 | Chơi thử chéo, sửa lỗi phát hiện khi quay, quay lại cảnh nào chưa đẹp; ghép và soát file báo cáo |
| Chốt bản nộp | 21/12 | Đóng băng code (chỉ sửa lỗi nghiêm trọng), video bản cuối, file báo cáo bản cuối |
| Tập nói | 22/12 – 24/12 | Tập đủ cả buổi ít nhất 2 lần, bấm giờ; tập hỏi đáp theo mục 8; thử máy chiếu và bản demo dự phòng |
| **Nộp và báo cáo** | **25/12** | |

Khoảng dự phòng 14/12 – 24/12 là để **chỉnh**, không phải để làm tính năng mới: thầy chấm "hoàn thiện và liên kết tốt", một tính năng mới thêm vào phút cuối dễ làm hỏng phần đã ổn.

## 2. Cấu trúc hệ thống

### 2.1. Các tầng

```mermaid
flowchart TB
    subgraph UI["UI — WinForms (chỉ vẽ và nhận phím)"]
        Menu[MainMenuForm] --> GF[GameForm<br/>Timer + ProcessCmdKey]
        GF --> Board[BoardControl<br/>GDI+, DoubleBuffered]
        GF --> Over[GameOverForm] --> HS[HighScoreManager<br/>JSON]
    end
    subgraph Core["Core — không tham chiếu WinForms"]
        Engine[GameEngine<br/>Tick, va chạm, event]
        Rules["IGameRule<br/>Cổ điển, Không viền, Thư giãn,<br/>Cổng, Mọc tường, Mồi độc"]
        Ctrl["IController<br/>KeyboardController, bot AI"]
        Foods["Foods<br/>FoodSpawner, IFoodEffect, TimedEffect"]
        Cat[ModeCatalog<br/>thứ tự + xung đột]
        Snap[GameSnapshot<br/>JSON cho LAN]
    end
    Menu -- GameSettings --> Engine
    Cat -- tạo danh sách rule --> Rules
    GF -- "Tick() mỗi lần Timer chạy" --> Engine
    Engine -- "event ScoreChanged / FoodEaten / GameOver" --> GF
    Engine --> Rules
    Engine --> Ctrl
    Engine --> Foods
    Engine --> Snap
```

**Ý chính khi trình bày:**

- **Core không biết WinForms tồn tại.** UI gọi xuống (`Tick()`), Core báo ngược lên bằng **event** (mẫu `EventHandler<TEventArgs>` chương 2). Nhờ vậy Core test được không cần mở cửa sổ, và AI/LAN dùng lại cùng một engine.
- **Bốn điểm mở rộng là bốn interface**, mỗi chức năng mới là một lớp mới, không sửa engine:

| Interface | Ý nghĩa | Các lớp cài |
|---|---|---|
| `IGameRule` | Một chế độ chơi, cắm vào 4 điểm móc của tick | 6 chế độ |
| `IController` | Ai điều khiển rắn | Bàn phím, bot (sắp có), máy qua LAN (dự kiến) |
| `IFoodEffect` | Tác dụng khi ăn mồi đặc biệt | Vàng, Tia chớp, Băng, Khiên (nhánh Phước) |
| `TimedEffect` (lớp trừu tượng) | Hiệu ứng có thời hạn gắn trên rắn | Tia chớp, Băng, Đóng băng, Khiên |

- **`GameSettings`** là thứ duy nhất đi từ menu xuống engine: cỡ bàn, tốc độ, số mồi, người chơi, danh sách rule.

### 2.2. Thư mục và người phụ trách

| Thư mục | Nội dung | Người |
|---|---|---|
| `Core/` | `GameEngine`, `Snake`, `Point`, `Grid`, va chạm, `GameSnapshot` | Đạt |
| `Core/Modes/` | `IGameRule`, 6 chế độ, `ModeCatalog` | Đạt |
| `Core/Foods/` | `FoodSpawner`, `GameSettings`, mồi đặc biệt, hiệu ứng | Phước |
| `UI/GameForm`, `UI/BoardControl` | Game loop, phím, vẽ bàn, HUD | Đức |
| `UI/MainMenuForm`, `GameOverForm`, `HighScoreForm`, `AI/` | Menu, điểm cao, bot | Doanh |
| `SnakeGame.Tests/` | 132 test xUnit | mỗi người test phần mình |

### 2.3. Luồng một tick (sơ đồ nên có trong báo cáo)

```mermaid
flowchart LR
    T[Timer.Tick] --> A[1. Hỏi IController<br/>bỏ lệnh 180°]
    A --> B[2. Ra ngoài bàn?<br/>hỏi hiệu ứng → rule]
    B --> C[3. Vào ô tường?]
    C --> D[4. Ai sắp ăn mồi<br/>→ đuôi có đứng yên?]
    D --> E[5. TÌM hết va chạm<br/>rồi mới XỬ LÝ]
    E --> F[6. Di chuyển, ăn mồi,<br/>hiệu ứng, OnFoodEaten]
    F --> G[7. Bù mồi, OnTick,<br/>kiểm tra hết ván]
    G --> H[Invalidate → OnPaint]
```

## 3. Năm bài toán hay nhất (trọng tâm báo cáo)

Mỗi bài trình bày theo cùng một khuôn: **vấn đề → cách làm ngây thơ sai ở đâu → giải pháp → bằng chứng (test)**. Đây là phần thầy chấm nhiều nhất, nên mỗi bài cần một hình minh hoạ (ô lưới vẽ tay hoặc chụp màn hình) trong báo cáo và một cảnh trong video.

### Bài 1. Va chạm khi nhiều rắn di chuyển cùng lúc

- **Vấn đề:** mỗi tick tất cả rắn cùng bước một ô. Phải quyết định ai chết cho đúng.
- **Cách ngây thơ:** duyệt từng rắn, cho nó đi rồi kiểm tra ngay. Sai ở chỗ kết quả **phụ thuộc thứ tự** rắn trong danh sách: rắn A đi trước "nhìn thấy" vị trí mới của B nhưng B lại nhìn thấy vị trí cũ của A. Và báo thua oan khi đầu đi vào ô đuôi.
- **Giải pháp:** hai pha. Pha 1 tính `NextHead` của mọi rắn. Pha 2 **tìm hết va chạm** so với "thân sau khi di chuyển" của mọi rắn, **rồi mới xử lý**. → [GameEngine.cs:141](../game/SnakeGame/Core/GameEngine.cs#L141), [FindBodyCollision:326](../game/SnakeGame/Core/GameEngine.cs#L326)
- **Các ca đặc biệt đều xử lý được:**

| Ca | Kết quả | Lý do |
|---|---|---|
| Đầu đi vào ô đuôi cũ, tick đó không ăn | **Sống** | Đuôi dời đi cùng tick, nên "thân sau khi đi" bỏ đốt đuôi (`BodyAfterMoveContains`) |
| Như trên nhưng rắn đang mọc dài | Chết | Đuôi đứng yên (`keepsTail`) |
| Hai đầu vào cùng một ô | Cả hai chết | So `NextHead` với nhau |
| Hai rắn **đổi chỗ đầu** cho nhau | Cả hai chết | Chỉ so ô đích sẽ bỏ sót vì hai đầu "đi xuyên qua nhau"; kiểm tra thêm `A.Next == B.Head && B.Next == A.Head` |
| Hai rắn lao vào cùng một mồi | Đâm đầu, không ai được điểm, mồi còn | Bước ăn mồi bỏ qua rắn đã chết |
| Rắn bị đóng băng / khiên vừa đỡ đòn *(nhánh Phước)* | Đứng yên, vẫn là chướng ngại | `NextHead = Head`; đâm vào đầu rắn đứng yên tính là đâm thân, không phải đối đầu |

- **Bằng chứng:** `GameEngineTests`, `MultiSnakeTests` (cùng vào một ô, đổi chỗ đầu, vào ô đuôi rắn khác khi nó ăn/không ăn…).
- **Độ phức tạp:** k rắn dài n → O(k²·n) mỗi tick; bàn tối đa 840 ô nên luôn dưới 1 ms.

### Bài 2. Nhiều chế độ chơi trộn được với nhau

- **Vấn đề:** 6 chế độ, mỗi chế độ đổi luật ở một chỗ khác (va chạm tường, ăn mồi, mỗi tick…), người chơi bật nhiều cái cùng lúc.
- **Cách ngây thơ:** `if (mode == ...)` rải khắp engine. Trộn n chế độ thì số tổ hợp `if` bùng nổ, thêm chế độ phải sửa engine, 4 người sửa cùng một file.
- **Giải pháp:**
  - Mỗi chế độ là một lớp cài `IGameRule` với 4 điểm móc (`OnStart`, `OnTick`, `OnFoodEaten`, `OnCollision`). Interface có **cài đặt mặc định** nên rule chỉ viết hàm cần dùng. → [IGameRule.cs](../game/SnakeGame/Core/Modes/IGameRule.cs)
  - Va chạm xử lý theo **chuỗi trách nhiệm**: hỏi lần lượt hiệu ứng của rắn (khiên…) rồi các rule; ai trả `true` là đã nhận; không ai nhận thì rắn chết. → [HandleCollision:312](../game/SnakeGame/Core/GameEngine.cs#L312)
  - Trộn chế độ = nhiều rule trong một danh sách. [ModeCatalog](../game/SnakeGame/Core/Modes/ModeCatalog.cs) cố định **thứ tự gọi** (cạnh bàn → Cổng → Mọc tường → Mồi độc) và giữ **bảng cặp xung đột** (Cổ điển/Không viền/Thư giãn loại trừ nhau; Thư giãn ↔ Mồi độc). Giao diện gọi `GetBlocked` để làm mờ chế độ không bật được.
- **Kết quả:** thêm chế độ mới = 1 lớp + 1 dòng khai báo, không sửa engine (nguyên lý đóng/mở).
- **Bằng chứng:** `ModeCatalogTests`, `Week4RulesTests`, test trộn *Không viền + Mọc tường + Mồi độc + Cổng* chạy nhiều tick không lỗi.
- **Chi tiết nhỏ đáng nói:** Không viền dùng modulo dương `((v % n) + n) % n`, vì trong C# `-1 % 25 = -1`.

### Bài 3. Sinh mồi và tường ngẫu nhiên nhưng đúng và kiểm thử được

- **Vấn đề:** mồi/tường không được đè lên rắn, tường, mồi khác; tường mới không được mọc ngay trước mũi rắn; và test phải lặp lại được dù có ngẫu nhiên.
- **Cách ngây thơ:** random một ô, trúng chỗ có vật thì random lại. Bàn gần kín thì thử rất lâu, kín hẳn thì **treo game**.
- **Giải pháp:**
  - Gom các ô bị chiếm vào `HashSet<Point>`, duyệt bàn lấy **danh sách ô trống**, random một chỉ số. O(W·H), luôn kết thúc, bàn kín thì không sinh. → [FoodSpawner.cs:14](../game/SnakeGame/Core/Foods/FoodSpawner.cs#L14)
  - Tham số `Func<Point,bool> isBlocked` để rule thêm điều kiện: Mọc tường và Mồi độc chặn các ô trong **vùng an toàn bán kính 2 quanh đầu rắn** (khoảng cách Chebyshev, tính cả đường chéo).
  - Engine nhận `Random` qua constructor. Test truyền `new Random(seed)` → cùng seed thì mồi và tường xuất hiện đúng cùng chỗ. Mồi đặc biệt cũng vậy: không bật mồi đặc biệt thì không rút số ngẫu nhiên thêm, nên ván cũ vẫn lặp lại y hệt.
  - `Point` là `readonly record struct`: so sánh theo giá trị, dùng làm khoá `HashSet` được.
- **Bằng chứng:** test bàn gần kín chỉ sinh vào ô còn lại, bàn kín không treo, cùng seed cùng vị trí, tường không mọc sát đầu.

### Bài 4. Hiệu ứng có thời hạn và tốc độ game *(mồi đặc biệt — nhánh Phước, cập nhật khi merge)*

- **Vấn đề:** Tia chớp (nhanh + điểm x2 trong 5 giây), Băng (chơi một mình thì chậm lại, nhiều người thì đóng băng đối thủ 2 giây), Khiên (đỡ một lần va chạm). Nhiều hiệu ứng chồng nhau, cả ván chỉ có **một Timer**.
- **Cách ngây thơ:** dùng đồng hồ thật (`DateTime`, `Stopwatch`) để đếm 5 giây. Sai khi tạm dừng (hiệu ứng vẫn trôi), khi chơi LAN (hai máy lệch nhau), và không test được.
- **Giải pháp:**
  - Thời hạn tính bằng **số tick**. Mỗi tick engine gọi `OnTick`, trừ `RemainingTicks`, về 0 thì gỡ và gọi `OnExpired`. Tạm dừng thì tick không chạy nên hiệu ứng tự dừng theo.
  - `TimedEffect` khai báo `SpeedMultiplier`, `ScoreMultiplier`, `Freezes`, `OnCollision`. Engine **nhân dồn** hệ số tốc độ của mọi rắn còn sống vào `Interval` chung (giới hạn dưới 20 ms); rắn chết thì hiệu ứng của nó thôi ảnh hưởng.
  - Ăn lại cùng loại thì **làm mới thời hạn, không cộng dồn**.
  - Băng làm mỗi tick dài ra 1,5 lần, nên số tick = 5 giây ÷ 1,5 để thời gian thật vẫn khoảng 5 giây.
  - Khiên đỡ va chạm bằng cách đặt `NextHead = Head` (rắn đứng yên một tick) rồi tự vỡ; nó được hỏi **trước** các rule trong chuỗi trách nhiệm.
- **Bằng chứng:** `TimedEffectTests`, `ShieldFoodTests` (trên nhánh).

### Bài 5. AI rắn: ba mức, mỗi mức sửa điểm yếu của mức trước

Đây là "chức năng xuất sắc" (mục 1). Cả ba bot cài `IBotStrategy`, gắn vào rắn qua `AiController : IController` (mẫu Strategy), nên engine không biết rắn do người hay máy điều khiển. → [AI/](../game/SnakeGame/AI/)

- **Dễ, `GreedyBot` (Doanh):** mỗi tick chọn hướng làm khoảng cách Manhattan tới mồi nhỏ nhất mà không đâm ngay (chế độ xuyên cạnh thì tính khoảng cách vòng qua cạnh). Nhìn một bước nên **tự chui vào ngõ cụt** → ví dụ mở đầu cho "vì sao cần thuật toán tốt hơn".
- **Trung bình, `BfsBot` (Doanh):**
  - BFS tìm đường ngắn nhất tới mồi, O(W·H) mỗi tick (đo được 0,2–0,4 ms).
  - **Giả lập thân rắn sau khi ăn** rồi BFS lần nữa xem đầu còn đường tới đuôi không; không còn thì **đi theo đuôi để câu giờ** (đuôi luôn dời đi nên đi theo đuôi không bao giờ kẹt).
  - Không có đường cả hai thì chọn hướng có nhiều ô trống đi được nhất (flood fill). Có đối thủ thì tránh các ô ngay trước đầu đối thủ.
  - Mồi cổng: đầu ảo đặt ở đầu cổng bên kia (đúng như `TeleportHead`).
- **Khó, `HamiltonBot` (Đạt):**
  - **Chu trình Hamilton**: đường khép kín qua mọi ô đúng một lần. Dựng trực tiếp: số hàng chẵn thì đi hết hàng 0, các hàng sau đi zíc zắc trong cột 1..W-1, rồi theo cột 0 về chỗ cũ; số hàng lẻ mà số cột chẵn thì đổi vai hàng và cột.
  - **Vì sao cần cạnh chẵn (câu hỏi hay):** tô bàn như bàn cờ vua, mỗi bước đi đổi màu ô, nên chu trình qua mọi ô phải có số ô đen bằng số ô trắng, tức tổng số ô chẵn. Bàn Vừa cũ 25 × 17 = 425 ô (lẻ) nên **không thể** có chu trình; nhóm đổi thành 26 × 17 (23/11).
  - **Bất biến an toàn:** đánh số ô theo chu trình; từ đuôi tới đầu số thứ tự các đốt luôn tăng (vòng tròn). Khi đó mọi ô phía trước đầu, tới trước đuôi, đều trống, nên đi theo chu trình **không bao giờ tự cắn**.
  - **Đường tắt:** được nhảy sang ô kề có số thứ tự xa hơn, miễn là vẫn trước đuôi một khoảng đệm (3 ô + số đốt chờ mọc) và không vượt qua mồi; rắn dài quá nửa bàn thì thôi đi tắt. Bất biến vẫn giữ, nên vẫn an toàn mà nhanh hơn: bàn Nhỏ lấp kín sau ~3.100 tick thay vì ~5.400.
  - **Giới hạn:** chu trình chỉ an toàn khi trên bàn không có gì khác chặn đường. Có tường trong, mồi độc, cổng, rắn khác còn sống, hoặc thân chưa nằm đúng thứ tự → nhường cho `BfsBot`.
- **`PlannedPath`** (đường đi dự tính) có ở cả ba bot để vẽ lên bàn trong video (#25 của Đức).

**Số liệu** (chạy không giao diện, seed 1–20 cố định, bàn Nhỏ 15 × 10, Cổ điển, tối đa 10.000 tick):

| Mức | Độ dài cuối ván (% bàn) | Lấp kín bàn | Tự chết | Số tick TB | ms/tick |
|---|---|---|---|---|---|
| Dễ (Greedy) | 16,2% | 0/20 | 20/20 | 214 | 0,027 |
| Trung bình (BFS) | 98,1% | 2/20 | 0/20 | 9.343 | 0,047 |
| Khó (Hamilton) | 100% | 20/20 | 0/20 | 3.159 | 0,015 |

BFS theo chế độ (bàn Vừa, 20 ván, tối đa 3.000 tick), điểm trung bình Greedy → BFS: Cổ điển 38 → 152, Không viền 40 → 209, Mọc tường 31 → 73 (chết 2/20), Mồi độc 39 → 150, Cổng 55 → 152 (**chết 20/20**, xem mục 5).

Bằng chứng trong test: [BfsBotTests.cs](../game/SnakeGame.Tests/BfsBotTests.cs) (thế dựng sẵn mà Greedy chết còn BFS sống, cổng dẫn vào ngõ cụt), [HamiltonBotTests.cs](../game/SnakeGame.Tests/HamiltonBotTests.cs) (chu trình qua mọi ô một lần và khép kín ở cả 3 cỡ bàn, lấp kín bàn Nhỏ không chết, đường tắt nhanh hơn, nhường BFS đúng lúc).

### (Dự phòng) LAN

Nếu giữ LAN: máy chủ là **nguồn sự thật duy nhất**, chạy engine; máy khách chỉ gửi phím lên và áp `GameSnapshot` nhận về (JSON một dòng, có số phiên bản). Luồng nền đọc socket, đẩy vào hàng đợi có `lock`, Timer tick lấy ra (producer–consumer chương 8). → [GameSnapshot.cs](../game/SnakeGame/Core/GameSnapshot.cs)

- **Snapshot phiên bản 2 (23/11):** có thêm hiệu ứng của rắn và thời gian còn lại của mồi. Hiệu ứng là *đối tượng có code*, không gửi qua mạng được, nên gửi **tên lớp + số tick**, máy nhận tạo lại đúng lớp bằng `switch` trên tên. Tác dụng khi ăn của mồi đặc biệt cũng là code, nên lấy lại từ `FoodFactory` theo loại mồi. Có test duyệt mọi lớp con của `TimedEffect` bằng reflection, quên đăng ký lớp mới là test báo ngay.
- **Áp snapshot lỗi không làm hỏng ván:** dựng danh sách rắn mới xong mới thay, gặp hiệu ứng lạ thì báo lỗi trước khi đụng vào trạng thái cũ (tính nguyên tử, như transaction).

## 4. Các kỹ thuật khác (trả lời khi được hỏi)

- **Game loop:** `System.Windows.Forms.Timer` chạy trên luồng UI nên không cần `lock`, không lỗi cross-thread; mỗi tick gọi `engine.Tick()`, `Invalidate()`, gán lại `Interval`. Không dùng `Thread.Sleep`. → [GameForm.cs](../game/SnakeGame/UI/GameForm.cs)
- **Máy trạng thái** `Playing ⇄ Paused → GameOver`; `Tick()` không làm gì khi không ở `Playing`.
- **Nhận phím:** `ProcessCmdKey` vì phím mũi tên bị control đang focus dùng để chuyển focus. Mỗi kiểu phím (mũi tên, WASD) một `KeyboardController` riêng (lưu trong `Dictionary<PlayerKind, KeyboardController>`), mỗi cái có **hàng đợi phím**: mỗi tick lấy đúng một lệnh, nên bấm nhanh hai phím không làm rắn quay 180° tự cắn mình. Giới hạn 4 lệnh, bỏ lệnh trùng. → [KeyboardController.cs](../game/SnakeGame/Core/KeyboardController.cs)
- **Tốc độ tăng dần:** `Interval = max(Interval_đầu − ⌊mồi_đã_ăn / 5⌋ × 10, 50)` ms; 3 mức đầu 200/150/100 ms. → [GameSettings.cs:149](../game/SnakeGame/Core/GameSettings.cs#L149)
- **Vẽ GDI+:** `BoardControl : Panel` để bật `DoubleBuffered` (protected) → không nháy. Ô luôn vuông `cellSize = min(rộng/cột, cao/hàng)`, căn giữa bằng offset, `ResizeRedraw`. Pen/Brush/Font bọc `using`. → [BoardControl.cs](../game/SnakeGame/UI/BoardControl.cs)
- **Luồng form:** `ShowDialog` + `DialogResult`, vòng `while` chơi lại; dữ liệu truyền qua constructor và thuộc tính. `FormClosing` hỏi xác nhận thoát chỉ khi `CloseReason.UserClosing`.
- **Kiểm tra tên:** Regex `^[\p{L}\p{N}_\s]{1,20}$` (`\p{L}` nhận chữ tiếng Việt có dấu) + `ErrorProvider`.
- **Điểm cao:** JSON; `HighScoreEntry : IComparable` (điểm giảm dần, bằng điểm thì ai trước xếp trên); giữ top 10; file hỏng → danh sách rỗng; hiển thị `ListView` Details.
- **Kiểm thử:** xUnit; `ScriptedController` trả lần lượt các hướng cho sẵn để dựng đúng tình huống va chạm. → [TestHelpers.cs](../game/SnakeGame.Tests/TestHelpers.cs)
- **Làm nhóm:** chốt interface trước (10/11) rồi chia việc; nhánh riêng + Pull Request + review; mỗi Form chỉ một người sửa `.Designer.cs`.

## 5. Hạn chế hiện tại

Ghi theo `main` ngày 21/11, cập nhật 27/11. Sửa xong mục nào thì gạch mục đó.

- ~~Menu chỉ chọn Cổ điển / Không viền; chưa chọn số người chơi (WASD có trong `GameForm` nhưng chưa bật được từ menu).~~ (đã sửa)
- ~~`BoardControl` chưa vẽ tường; mọi mồi cùng một màu; hai rắn cùng màu.~~ (đã sửa)
- ~~`GameForm` bỏ qua `PlayerKind.BotEasy` (chưa có bot).~~ (đã sửa)
- ~~Ván 2 người: `FinalScore` cộng điểm hai rắn, chưa có màn hình ai thắng.~~ (đã sửa)
- ~~`HighScoreManager.AddScore` bỏ qua lỗi ghi file mà không báo (nhánh `doanh/greedy-bot` đang sửa).~~ (đã sửa)
- **BFS ở chế độ Cổng vẫn tự nhốt mình** (20/20 ván, nhưng sau trung bình hơn 1.300 tick): đi qua cổng làm thân rắn tách làm hai đoạn, nên chiến thuật "đi theo đuôi" (dựa vào thân liền một dải) không còn bảo đảm. Thử chặn ô cổng khi đi theo đuôi chỉ bớt còn 18/20. Nếu bị hỏi: cần BFS hiểu cổng là cạnh nối hai ô, và kiểm tra đường về đuôi trên thân đã tách.
- **Hamilton chỉ đi chu trình khi chơi một mình:** có rắn khác, tường trong, mồi độc hoặc cổng thì nhường BFS. Menu chưa có "Xem máy chơi" (chỉ bot, không người), nên muốn quay video Hamilton lấp kín bàn phải thêm lựa chọn này.
- Đấu với máy mà người chơi chết hết thì ván vẫn chạy tới khi chỉ còn một rắn (hai BFS né nhau trung bình ~850 tick, hơn 2 phút). Nên cho engine kết thúc ván khi không còn rắn nào do người điều khiển.
- Thân rắn dùng `List.Insert(0)` là O(n) mỗi bước; không đáng kể với 840 ô. Nếu bị hỏi: tối ưu bằng hàng đợi hai đầu + `HashSet` ô thân để kiểm tra va chạm O(1).

## 6. Video demo và demo trực tiếp

Hai thứ khác nhau: **video** là bằng chứng đầy đủ để thầy xem lại sau buổi báo cáo; **demo trực tiếp** là vài phút chạy thật trước mặt thầy, chỉ gồm những gì chắc chắn chạy.

### 6.1. Video demo để thầy hậu kiểm

**Mục đích:** thầy xem lại để kiểm tra **mọi chức năng ghi trong báo cáo đều chạy thật**. Nên video phải bám đúng danh sách chức năng và 5 bài toán ở mục 3, không chỉ là chơi cho vui.

**Định dạng:** 6–8 phút, 1080p, có thuyết minh (hoặc chữ chú thích). Quay bằng Xbox Game Bar (Win + G) hoặc OBS. Mỗi cảnh hiện tiêu đề nhỏ ở góc, ví dụ "Bài 1 — đổi chỗ đầu". Người quay chính: Đức.

| # | Cảnh | Thời lượng | Chứng minh điều gì |
|---|---|---|---|
| 1 | Mở đầu: tên nhóm, đề tài, sơ đồ cấu trúc (mục 2.1) | 0:30 | Cấu trúc hệ thống |
| 2 | Menu → chọn cỡ bàn, tốc độ, chế độ, số người | 0:30 | Liên kết menu ↔ engine |
| 3 | Cổ điển: ăn mồi dài ra, nhanh dần, tạm dừng P, bấm nhanh 2 phím không tự cắn | 0:45 | Game loop, hàng đợi phím |
| 4 | **Bài 1:** đi vào ô đuôi không chết; 2 người đâm đầu, đổi chỗ đầu → cả hai chết | 1:00 | Va chạm đồng thời |
| 5 | **Bài 2:** từng chế độ (Không viền, Thư giãn, Cổng, Mọc tường, Mồi độc) rồi trộn 4 chế độ; màn chọn làm mờ chế độ xung đột | 1:30 | Rule cắm và trộn chế độ |
| 6 | **Bài 3:** chơi bàn nhỏ đến gần kín, mồi vẫn sinh đúng; tường không mọc sát đầu | 0:30 | Sinh mồi từ ô trống |
| 7 | **Bài 4:** Tia chớp (nhanh, x2), Băng (1 người chậm / 2 người đóng băng), Khiên đỡ đòn; HUD đếm ngược | 1:00 | Hiệu ứng theo tick |
| 8 | **Bài 5:** 3 bot chạy, bật vẽ đường đi; Greedy tự nhốt, Hamilton lấp kín bàn | 1:00 | Thuật toán AI |
| 9 | Thua → nhập tên sai (ErrorProvider) → tên đúng → bảng điểm cao | 0:30 | Lưu dữ liệu |
| 10 | `dotnet test` chạy, hiện số test qua hết | 0:20 | Kiểm thử |
| 11 | (Nếu có LAN) 2 máy chơi cùng một ván | 0:45 | LAN |

**Mẹo quay:**

- Các cảnh khó tái hiện bằng tay (đổi chỗ đầu, bàn gần kín) thì **dựng sẵn bằng seed cố định** hoặc bàn nhỏ, quay nhiều lần lấy lần đẹp nhất.
- Cảnh nào có chức năng chưa xong thì **bỏ khỏi video và khỏi báo cáo**. Không quay thứ dở.
- Quay bản đầu tiên trước 13/12 để còn thời gian sửa lỗi phát hiện khi quay; quay lại trong 14/12 – 20/12; bản cuối chốt 21/12 (mục 1).
- Quay lại sau khi sửa code thì quay lại **cả cảnh** liên quan, để video luôn khớp với bản code nộp.

### 6.2. Kịch bản demo trực tiếp tại buổi báo cáo

**Nguyên tắc:** chỉ demo thao tác **tái hiện được lần nào cũng như lần nào**. Thứ phụ thuộc may rủi (mồi đặc biệt xuất hiện ngẫu nhiên, hai rắn đổi chỗ đầu đúng lúc, Hamilton lấp kín bàn mất vài phút) thì để video lo; khi cần thì mở đúng đoạn video đó.

**Chuẩn bị trước giờ báo cáo:**

- Laptop chính chạy **bản build đã chốt**, không chạy từ Visual Studio. Visual Studio mở sẵn solution ở cửa sổ khác để dùng khi vấn đáp.
- File điểm cao có sẵn vài dòng để bảng điểm cao không trống.
- Tắt thông báo Windows, tắt cập nhật tự động, cắm sạc; thử trước độ phân giải và chữ trên máy chiếu.
- LAN (nếu demo): máy thứ hai đã cài bản build, **điểm phát điện thoại** riêng (không dựa vào wifi phòng), đã mở cổng tường lửa và thử kết nối trước khi vào phòng.
- Video mở sẵn ở trình phát, tua sẵn tới từng cảnh, làm phương án dự phòng.

**Kịch bản (khoảng 3–4 phút, Đức điều khiển, người trình bày phần tương ứng nói):**

| # | Thao tác | Thời gian | Chứng minh | Ai nói |
|---|---|---|---|---|
| 1 | Menu → Cổ điển, cỡ vừa: ăn vài mồi, rắn dài và nhanh dần, bấm P tạm dừng | 0:20 | Game loop, liên kết menu ↔ engine | Đức |
| 2 | Màn chọn chế độ: chọn Không viền thì Cổ điển và Thư giãn bị làm mờ; trộn Không viền + Mọc tường + Mồi độc + Cổng rồi chơi | 0:45 | Bài 2 | Đạt |
| 3 | Cố ý cho đầu đi vào ô đuôi (rắn ngắn, quay vòng nhỏ) → không chết | 0:20 | Bài 1 | Đạt |
| 4 | Hai người (mũi tên + WASD), cố ý đâm đầu nhau → màn kết quả | 0:30 | Bài 1, nhiều rắn | Đạt |
| 5 | Đấu với máy (BFS, Hamilton), bấm **V** bật vẽ đường đi dự tính | 0:45 | Bài 5 | Doanh |
| 6 | (Nếu giữ LAN) hai máy chơi chung một ván qua điểm phát điện thoại | 0:30 | LAN | Phước |
| 7 | Thua → nhập tên sai (hiện `ErrorProvider`) → tên đúng → bảng điểm cao | 0:20 | Lưu dữ liệu | Doanh |

**Khi demo gặp lỗi:** không gỡ lỗi tại chỗ. Nói một câu *"Phần này nhóm em có quay trong video, em mở đoạn đó"* rồi chuyển sang video. Sau buổi báo cáo mới tìm nguyên nhân.

**Thầy có thể yêu cầu ngoài kịch bản** ("cho thầy xem chế độ X", "mở code chỗ Y"): mỗi người phải biết mở mọi chức năng từ menu và tìm nhanh code của mình trong Visual Studio (Ctrl + T tìm lớp, F12 đi tới định nghĩa). Nên tập thêm một bài nhỏ: **thêm một chế độ chơi đơn giản tại chỗ trong khoảng 5 phút** (một lớp `IGameRule` + một dòng `ModeCatalog`), vì đó là cách chứng minh kiến trúc dễ mở rộng thuyết phục nhất nếu thầy hỏi.

## 7. Dàn ý nói trong buổi báo cáo

Buổi báo cáo ngày **25/12/2026**. Giả định khoảng **15 phút + hỏi đáp**; đổi thời lượng thì co giãn theo tỉ lệ. Thứ tự bám đúng ba yêu cầu của thầy. Tập đủ cả buổi trong 22/12 – 24/12 (mục 1).

| # | Phần | Người | Thời gian |
|---|---|---|---|
| 1 | Mở đầu, mục tiêu, chọn hướng "nhiều chức năng liên kết tốt" | Đạt | 0:45 |
| 2 | **Cấu trúc hệ thống**: sơ đồ tầng, 4 điểm mở rộng, luồng một tick | Đạt | 2:30 |
| 3 | **Bài 1 + Bài 2**: va chạm đồng thời, rule cắm và trộn chế độ | Đạt | 3:00 |
| 4 | **Bài 3 + Bài 4**: sinh mồi, hiệu ứng theo tick (+ LAN nếu có) | Phước | 2:30 |
| 5 | Giao diện: vẽ GDI+, phím, HUD, liên kết các màn hình | Đức | 1:30 |
| 6 | **Bài 5**: AI ba mức | Doanh | 2:30 |
| 7 | Kiểm thử, làm nhóm, hạn chế, hướng phát triển | Đạt | 1:00 |
| 8 | **Demo trực tiếp** theo kịch bản mục 6.2 (lỗi thì chuyển sang video) | Đức điều khiển, mỗi người nói phần mình | 3:30 |

Thời lượng tổng khoảng 17 phút; nếu thầy cho ít thời gian hơn thì rút phần 2–6, giữ nguyên demo. Slide (mục 0.1) đi đúng thứ tự bảng này.

**Câu mở đầu gợi ý (Đạt):** *"Rắn săn mồi là đề tài quen thuộc, nên nhóm em không dừng ở 'ăn mồi, đụng tường thì thua'. Nhóm xây một engine cho phép nhiều chế độ chơi trộn với nhau, nhiều rắn cùng lúc, mồi có hiệu ứng và rắn do máy điều khiển, và mọi chức năng đều kết hợp được với nhau."*

**Câu mồi cho Bài 1:** *"Rắn đi vào đúng ô đuôi của chính nó thì có thua không? Nhiều bản Snake báo thua, nhưng thật ra đuôi đã dời đi cùng lúc nên đó là nước đi hợp lệ."*

**Mỗi bài toán nói đúng khuôn:** vấn đề → cách ngây thơ sai ở đâu → cách nhóm làm → test chứng minh. Mỗi người phải trả lời được phần mình **và** giải thích được luồng một tick.

## 8. Vấn đáp: câu hỏi thầy có thể hỏi + ý trả lời

**Cách chuẩn bị:**

- Mỗi người trả lời được câu hỏi về phần mình **và** về luồng một tick (mục 2.3), vì thầy có thể hỏi bất kỳ ai.
- Câu trả lời nên chỉ được vào code: "ở `GameEngine.Tick`, bước 5…" rồi mở ra cho thầy xem.
- Tập hỏi chéo 22–24/12: người này đọc câu hỏi bên dưới cho người kia trả lời, bấm giờ mỗi câu dưới 1 phút.
- Câu không biết thì nói thật là chưa làm hoặc chưa tìm hiểu, kèm hướng sẽ làm; đừng đoán.

**Cấu trúc**
- *Vì sao tách Core khỏi giao diện?* → Test được không cần form; AI/LAN dùng lại engine; 4 người làm song song.
- *Thêm một chế độ / một loại mồi mới thì sửa những đâu?* → Chế độ: 1 lớp `IGameRule` + 1 dòng `ModeCatalog`. Mồi: 1 lớp hiệu ứng + 1 nhánh trong `FoodFactory`. Không sửa `GameEngine`.
- *Interface, kế thừa, đa hình ở đâu?* → `IGameRule`, `IController`, `IFoodEffect`, lớp trừu tượng `TimedEffect` với các `override`; `BoardControl : Panel` override `OnPaint`; `HighScoreEntry : IComparable`.
- *Event/delegate ở đâu?* → `ScoreChanged`, `FoodEaten`, `GameOver`; `Func<Point,bool>` chặn ô; `Func<IGameRule>` làm factory trong `ModeCatalog`.
- *Các chức năng liên kết với nhau thế nào?* → Mọi lựa chọn gom vào `GameSettings`; mọi luật đi qua cùng một `Tick()`; hiệu ứng và rule cùng nằm trong một chuỗi trách nhiệm nên khiên đỡ được cả va chạm của chế độ Mọc tường.

**Thuật toán**
- *Ô đuôi, đâm đầu, đổi chỗ đầu?* → Bài 1.
- *Hai chế độ mâu thuẫn?* → Bảng xung đột, thứ tự gọi cố định, giao diện làm mờ.
- *Sinh mồi khi bàn gần kín?* → Danh sách ô trống, O(W·H), không treo.
- *Vì sao thời hạn hiệu ứng tính theo tick?* → Tạm dừng, LAN, test đều đúng; đồng hồ thật thì không.
- *Độ phức tạp một tick?* → O(k²·n), sinh mồi O(W·H) ≤ 840 ô.
- *(AI)* BFS O(W·H) mỗi lần; vì sao kiểm tra đường về đuôi; Hamilton dựng thế nào, cần cạnh chẵn, vì sao không thua.

**WinForms**
- *Vì sao không nháy?* → `DoubleBuffered` trên lớp kế thừa `Panel`, vẽ trong `OnPaint`, không dùng `CreateGraphics()`.
- *Vì sao `ProcessCmdKey`?* → Phím mũi tên không tới `KeyDown` khi control khác có focus.
- *Timer có cần đồng bộ luồng không?* → Không, chạy trên luồng UI. Chỉ LAN mới cần luồng nền + `lock`.
- *Đóng form có rò tài nguyên?* → `OnFormClosed` dừng, `Dispose` Timer, hủy đăng ký event; GDI bọc `using`.

**Dữ liệu, kiểm thử, làm nhóm**
- *Điểm cao lưu, sắp xếp, file hỏng?* → JSON, `IComparable`, top 10, file hỏng trả danh sách rỗng.
- *Test thứ ngẫu nhiên?* → `Random` có seed truyền qua constructor.
- *Kiến thức ngoài slide?* → `List<T>`/`Dictionary`/lambda/LINQ, JSON, xUnit, `ProcessCmdKey`, record, default interface method, (TCP). Nói rõ vì sao cần.
- *Tránh conflict khi làm nhóm?* → Nhánh riêng + PR + review; mỗi Form một người sửa `.Designer.cs`; chốt interface trước.

## 9. Nhật ký bổ sung

| Ngày | Đọc/viết gì | Ghi thêm |
|---|---|---|
| 18/11/2026 | Toàn bộ Core, UI, Tests trên `main` | Kỹ thuật, hạn chế, dàn ý, câu hỏi |
| 21/11/2026 | Yêu cầu của thầy; `GameForm` WASD (PR #18); nhánh `phuoc/moi-dac-biet` (TimedEffect, Băng, Khiên, Tia chớp); nhánh `doanh/greedy-bot` | Sắp lại theo 3 yêu cầu; mục 1 chiến lược; mục 2 sơ đồ; mục 3 năm bài toán; mục 6 video |
| 23/11/2026 | Phần 1 của #23: `PlayerKind.BotMedium/BotHard`, vị trí xuất phát mỗi rắn một hàng, snapshot phiên bản 2, cỡ Vừa 26 × 17; tối đa một mồi đặc biệt (PR #27) | Mục 3 LAN, bài 5 Hamilton |
| 27/11/2026 | PR #30 (`BfsBot`, chọn bot ở menu), nhánh `dat/hamilton-bot` (`HamiltonBot`) | Bài 5 đầy đủ + bảng số liệu 3 mức AI; mục 5 gạch mục đã sửa, thêm giới hạn AI |
| 28/11/2026 | Hạn nộp và buổi báo cáo chốt 25/12 | Mốc thời gian ở mục 1 (giữ hạn nội bộ 13/12, dự phòng đến 24/12); lịch quay video mục 6; ngày tập nói mục 7 |
| 30/11/2026 | Thầy dặn 7 thứ cần chuẩn bị: cuốn báo cáo, slide, sản phẩm, source code, video demo, demo trực tiếp, vấn đáp | Mục 0.1 bảng sản phẩm + dàn chương báo cáo; tách mục 6 thành video (6.1) và kịch bản demo trực tiếp (6.2); cách chuẩn bị vấn đáp mục 8 |
