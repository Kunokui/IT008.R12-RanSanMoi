# Ghi chú báo cáo cuối kỳ — sản phẩm cần nộp, cấu trúc hệ thống, thuật toán, demo

> File sống: mỗi khi đọc hoặc viết code mới, bổ sung vào mục 3 (thuật toán hay), mục 4 (kỹ thuật khác), mục 8 (câu hỏi) và ghi nhật ký ở mục 9.
> Trạng thái ghi theo nhánh `main` ngày **30/11/2026**: xong tuần 5. Đã merge mồi đặc biệt, 3 mức AI, màn chọn chế độ, vẽ đường đi bot, chơi LAN. **347 test chạy qua hết** (`dotnet test game/SnakeGame.sln`), kể cả bộ ghép thử mọi tổ hợp (mục 4).
> **Nộp code, video, file báo cáo và buổi báo cáo: 25/12/2026.** Nhóm chốt ngày 30/11: **giữ LAN, làm boss bản tối thiểu**, nên dời hạn ngừng tính năng sang **13/12**; khoảng 14/12 – 24/12 để dự phòng, chỉnh sản phẩm, quay video và tập nói (mục 1).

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

**Danh sách nộp thầy nhắn 13/12** (thay cho cách hiểu cũ ở bảng dưới khi khác nhau):

| Thầy yêu cầu | Nhóm nộp gì | Ghi chú |
|---|---|---|
| Source code nén `.zip` | `git archive --format=zip v1.0`: đúng bản đã gắn tag, không kèm `bin/`, `obj/` | Nén từ tag chứ không nén thư mục đang làm |
| File báo cáo **cả `.docx` lẫn `.pdf`** | Cuốn báo cáo Word và bản xuất PDF | Hai file cùng một nội dung |
| Slide thuyết trình | File slide | |
| File readme | `README.md`: giới thiệu nhóm, thông tin đồ án, hướng dẫn cài đặt, **link GitHub** | Repo đang để riêng tư: phải công khai hoặc mời thầy vào thì link mới mở được |
| Video demo | Video hậu kiểm (mục 6.1) | Vẫn phải báo cáo và demo trực tiếp tại buổi vấn đáp |

Thầy yêu cầu nhóm chuẩn bị: **cuốn báo cáo, slide, sản phẩm, source code, video demo** (dùng để hậu kiểm), và tại buổi báo cáo là **demo trực tiếp** theo kịch bản và **vấn đáp**.

Năm thứ đầu nộp, hai thứ sau diễn ra tại buổi báo cáo. Chúng phải **khớp với nhau**: chức năng nào ghi trong cuốn báo cáo thì có trong slide, chạy được trong sản phẩm, có trong video và trả lời được khi vấn đáp. Chức năng chưa xong thì bỏ khỏi cả năm thứ, không để chỗ này có, chỗ kia không.

| # | Sản phẩm | Nội dung tối thiểu | Người chính | Bản nháp | Bản chốt |
|---|---|---|---|---|---|
| 1 | **Cuốn báo cáo** (Word, xuất PDF) | Theo dàn chương bên dưới; lấy nội dung từ mục 2–5 của file này. Mỗi người viết chương về phần mình | Đạt ghép và soát | 16/12 | 21/12 |
| 2 | **Slide** | Bám dàn ý nói ở mục 7, khoảng 15–18 trang; mỗi bài toán ở mục 3 một trang có hình. Một mẫu slide chung | Mỗi người làm trang phần mình, Đức thống nhất giao diện | 16/12 | 21/12 |
| 3 | **Sản phẩm** (bản chạy được) | Bản build bằng `dotnet publish` chạy được trên máy **không cài Visual Studio**, kèm hướng dẫn chạy ngắn. Đã thử trên ít nhất 2 máy khác nhau, kể cả LAN | Phước build, cả nhóm thử | 13/12 | 21/12 |
| 4 | **Source code** | `main` sạch: build không lỗi, test qua hết, README có hướng dẫn build/chạy/test, bỏ file và project thử nghiệm không dùng (ví dụ `game/LanTest` nếu không còn cần). Gắn tag `v1.0` cho bản nộp | Đạt | 13/12 | 21/12 |
| 5 | **Video demo hậu kiểm** | Mục 6.1. Quay trên **đúng bản code đã gắn tag** | Đức quay, mỗi người dẫn phần mình | 16/12 | 21/12 |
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

## 1. Chiến lược các tuần còn lại (30/11 – 25/12)

**Nhóm đi theo hướng "nhiều chức năng"**, nên điều quyết định điểm là **liên kết**: mọi thứ Core làm được phải chọn được trên giao diện, nhìn thấy khi chơi, và kết hợp được với nhau (trộn chế độ + mồi đặc biệt + 2 người + AI + LAN).

Tới hết tuần 5 (30/11) phần liên kết đã xong:

| Có trong Core (có test) | Trên giao diện |
|---|---|
| 6 chế độ, trộn chế độ, bảng xung đột | ✅ Màn chọn chế độ (`ModeSelectForm`, PR #32): bật nhiều chế độ, làm mờ chế độ xung đột, tooltip mô tả |
| Tường trong bàn, mồi độc, cổng | ✅ `BoardControl` vẽ tường, mỗi loại mồi một màu/hình, hai đầu cổng cùng màu |
| 2–4 rắn, WASD | ✅ Menu chọn số người và số bot; màn kết quả nhiều người (ai thắng) |
| Mồi đặc biệt, hiệu ứng có thời hạn | ✅ HUD hiện hiệu ứng và số giây còn lại; viền khiên, rắn bóng ma vẽ mờ |
| AI ba mức | ✅ Chọn Dễ / Trung bình / Khó ở menu; phím **V** vẽ đường đi dự tính |
| `GameSnapshot`, `NetworkController` | ✅ Nút "Chơi LAN" → sảnh tạo/vào phòng → chơi 2 máy (PR #34) |

Bằng chứng liên kết: bộ test ghép thử chạy **mọi cách trộn chế độ** × mồi đặc biệt × 1, 2, 4 rắn × 2 cỡ bàn, kèm gửi trạng thái qua JSON như LAN (mục 4).

**Quyết định của nhóm (chốt 30/11):**

1. **Chức năng xuất sắc làm điểm nhấn thuật toán: AI BFS + Hamilton có vẽ đường đi lên bàn** (bài 5). Thầy chấm thuật toán, AI là phần có nội dung thuật toán rõ nhất, người xem *thấy* thuật toán chạy.
2. **Giữ LAN**, là bài phụ (bài 6), với hai điều kiện trước **6/12**: Phước thử trên 2 máy thật, ghi kết quả vào #24 và quay một đoạn video; Phước giải thích được cho cả nhóm 4 ý chính của bài 6. Quá 6/12 chưa có thì ẩn nút "Chơi LAN", chỉ nhắc trong báo cáo.
3. **Làm boss bản tối thiểu** (đổi so với dự kiến bỏ boss từ 9/11): một boss 2 × 2 ô đi chậm quanh bàn; đòn tấn công **luôn báo trước** (ô nhấp nháy khoảng 1 giây rồi mới gây sát thương) và luôn chừa lối né; rắn ăn mồi "đạn" thì boss mất máu; thanh máu trên HUD; màn thắng/thua. Không làm lính, không nhiều màn. Boss làm thành một `IGameRule` mới để chứng minh engine mở rộng được mà không sửa lõi.
4. **Ngừng thêm tính năng 13/12** (dời từ 6/12 để có 2 tuần cho boss). Sau đó chỉ sửa lỗi, quay video, viết báo cáo, tập nói.

**Mốc thời gian** (hạn thật 25/12):

| Mốc | Ngày | Việc |
|---|---|---|
| Điều kiện giữ LAN | 6/12 | Kết quả thử 2 máy thật trong #24, đoạn video LAN, Phước giải thích được bài 6 |
| Ngừng thêm tính năng, xong sản phẩm | 13/12 | Boss bản tối thiểu chơi được từ menu; sau ngày này chỉ sửa lỗi và làm cho chức năng đã có hoàn thiện hơn |
| Video và báo cáo bản nháp | 16/12 | Quay **bản video đầu tiên**, bản nháp cuốn báo cáo và slide |
| Dự phòng, chỉnh sản phẩm | 14/12 – 20/12 | Chơi thử chéo, sửa lỗi phát hiện khi quay, quay lại cảnh nào chưa đẹp; ghép và soát file báo cáo |
| Chốt bản nộp | 21/12 | Đóng băng code (chỉ sửa lỗi nghiêm trọng), video bản cuối, file báo cáo bản cuối |
| Tập nói | 22/12 – 24/12 | Tập đủ cả buổi ít nhất 2 lần, bấm giờ; tập hỏi đáp theo mục 8; thử máy chiếu và bản demo dự phòng |
| **Nộp và báo cáo** | **25/12** | |

Khoảng dự phòng 14/12 – 24/12 là để **chỉnh**, không phải để làm tính năng mới: thầy chấm "hoàn thiện và liên kết tốt", một tính năng mới thêm vào phút cuối dễ làm hỏng phần đã ổn. Boss chưa chơi được trọn vẹn tới 13/12 thì bỏ khỏi video, slide và báo cáo (mục 0.1: năm thứ phải khớp nhau).

## 2. Cấu trúc hệ thống

### 2.1. Các tầng

Bốn tầng, mũi tên chỉ hướng phụ thuộc: tầng trên biết tầng dưới, **tầng dưới không biết tầng trên**. Core nằm dưới cùng và không tham chiếu WinForms; AI và Network chỉ dùng Core; UI ghép tất cả lại.

```mermaid
flowchart TB
    subgraph UI["UI — WinForms: chỉ vẽ, nhận phím, ghép các phần"]
        Menu[MainMenuForm<br/>số người, số bot, mức bot] --> Mode[ModeSelectForm<br/>trộn chế độ, cỡ bàn, tốc độ]
        Mode --> GF[GameForm<br/>Timer + ProcessCmdKey + HUD]
        GF --> Board[BoardControl<br/>GDI+, DoubleBuffered]
        GF --> Over["GameOverForm / MultiplayerGameOverForm"] --> HS[HighScoreManager<br/>JSON]
        Menu --> Lobby[LanLobbyForm<br/>tạo / vào phòng] --> LGF[LanGameForm] --> Board
    end
    subgraph AI["AI — chỉ dùng Core"]
        AiC[AiController : IController] --> Bot["IBotStrategy<br/>GreedyBot, BfsBot, HamiltonBot"]
    end
    subgraph Net["Network — chỉ dùng Core"]
        Sess["LanHostSession / LanClientSession<br/>Ping, timeout, SnapshotBuffer"] --> Conn["LineConnection<br/>TCP, luồng nền + hàng đợi lock"]
        NC[NetworkController : IController]
    end
    subgraph Core["Core — không tham chiếu WinForms"]
        Engine[GameEngine<br/>Tick, va chạm, event]
        Rules["IGameRule<br/>Cổ điển, Không viền, Thư giãn,<br/>Cổng, Mọc tường, Mồi độc"]
        Ctrl["IController<br/>KeyboardController"]
        Foods["Foods<br/>FoodSpawner, IFoodEffect, TimedEffect"]
        Cat[ModeCatalog<br/>thứ tự + xung đột]
        Snap[GameSnapshot<br/>JSON]
    end
    Mode -- GameSettings --> Engine
    Cat -- tạo danh sách rule --> Rules
    GF -- "Tick() mỗi lần Timer chạy" --> Engine
    Engine -. event ScoreChanged, FoodEaten, SnakeDied, GameOver .-> GF
    GF -- "tạo bot theo PlayerKind" --> AiC
    LGF --> Sess
    Engine --> Rules
    Engine --> Ctrl
    Engine --> Foods
    Engine --> Snap
    AiC -. cài .-> Ctrl
    NC -. cài .-> Ctrl
    Sess --> Snap
```

**Ý chính khi trình bày:**

- **Core không biết WinForms tồn tại.** UI gọi xuống (`Tick()`), Core báo ngược lên bằng **event** (mẫu `EventHandler<TEventArgs>` chương 2). Nhờ vậy Core test được không cần mở cửa sổ (456 test), và AI, LAN dùng lại đúng một engine.
- **Sáu điểm mở rộng**, mỗi chức năng mới là một lớp mới, không sửa engine:

| Điểm mở rộng | Ý nghĩa | Các lớp cài |
|---|---|---|
| `IGameRule` | Một chế độ chơi, cắm vào 7 điểm móc của tick (`IsObstacle` thêm 4/12, `IsCooperative` thêm 9/12 cho boss, `WrapEdge` thêm 13/12) | 7 chế độ (Đánh boss là chế độ thứ 7, thêm ngày 30/11) |
| `IController` | Ai điều khiển rắn | `KeyboardController` (mũi tên, WASD), `AiController` (bot), `NetworkController` (người ở máy khách LAN) |
| `IBotStrategy` | Cách bot chọn hướng (mẫu Strategy) | `GreedyBot`, `BfsBot`, `HamiltonBot` |
| `IFoodEffect` | Tác dụng khi ăn mồi đặc biệt | `GrantEffect` (gắn một hiệu ứng: Tia chớp, Khiên, Bóng ma), `IceFoodEffect`. Mồi Vàng chỉ là dữ liệu (điểm, thời gian tồn tại), không cần lớp |
| `TimedEffect` (lớp trừu tượng) | Hiệu ứng có thời hạn gắn trên rắn | Tia chớp, Băng, Đóng băng, Khiên, Bóng ma, Bất tử |
| `IBossAttack` | Một đòn của boss: chỉ chọn ô sẽ bị đánh, `BossRule` lo báo trước và gây sát thương | Các đòn của Phước (#38) |

- **`GameSettings`** là thứ duy nhất đi từ màn hình chọn xuống engine: cỡ bàn, tốc độ, số mồi, người chơi, danh sách rule.
- **Ví dụ "liên kết tốt" để nói:** chơi qua LAN không cần sửa engine. Rắn của máy khách chỉ là một `IController` khác (`NetworkController`); trạng thái gửi đi là `GameSnapshot` đã có từ tuần 4; máy khách vẽ bằng đúng `BoardControl`. Tương tự, bot chỉ là một `IController` nữa nên chơi được ở mọi chế độ, kể cả trộn chế độ.

### 2.2. Thư mục và người phụ trách

| Thư mục | Nội dung | Người |
|---|---|---|
| `Core/` | `GameEngine`, `Snake`, `Point`, `Grid`, va chạm, `GameSnapshot` | Đạt |
| `Core/Modes/` | `IGameRule`, 6 chế độ, `ModeCatalog` | Đạt |
| `Core/Foods/` | `FoodSpawner`, `GameSettings`, mồi đặc biệt, hiệu ứng | Phước |
| `Core/Bosses/` | `Boss`, `BossRule` (máy trạng thái, mồi đạn), `Bullet`, `IBossAttack`; các đòn cụ thể | Đạt (khung), Phước (đòn) |
| `Network/`, `UI/LanLobbyForm`, `UI/LanGameForm` | Chơi LAN: kết nối TCP, phiên máy chủ/máy khách, bộ đệm snapshot, sảnh | Phước |
| `UI/GameForm`, `UI/BoardControl`, `UI/ModeSelectForm`, `UI/MultiplayerGameOverForm` | Game loop, phím, vẽ bàn, HUD, chọn chế độ, vẽ đường đi bot, kết quả nhiều người | Đức |
| `UI/MainMenuForm`, `GameOverForm`, `HighScoreForm` | Menu, màn thua, điểm cao | Doanh |
| `UI/RetroForm`, `RetroTheme`, `RetroPainter`, `RetroLayout`, `RetroFonts`, `RetroSound`, `BoardPalette`; `Assets/Fonts/` | Giao diện retro dùng chung cho mọi form: màu, font Chakra Petch nhúng, nút pixel tự vẽ, tiêu đề phát sáng, khung, bố cục từng màn, tiếng bíp khi bấm, màu neon của bàn chơi | Đạt |
| `AI/` | `AiController`, `GreedyBot`, `BfsBot` (Doanh); `HamiltonBot` (Đạt) | Doanh, Đạt |
| `SnakeGame.Tests/` | 456 test xUnit, kể cả ghép thử mọi tổ hợp | mỗi người test phần mình |

### 2.3. Sơ đồ lớp chính

Chỉ vẽ các lớp và quan hệ cần để hiểu engine; dùng cho chương 3 của cuốn báo cáo.

```mermaid
classDiagram
    class GameEngine {
        +Snakes : IReadOnlyList~Snake~
        +Foods : List~Food~
        +Walls : HashSet~Point~
        +Rules : List~IGameRule~
        +State : GameState
        +Tick()
        +CreateSnapshot() GameSnapshot
        +ApplySnapshot(GameSnapshot)
        +event ScoreChanged
        +event FoodEaten
        +event SnakeDied
        +event GameOver
    }
    class Snake {
        +Id : int
        +Body : IReadOnlyList~Point~
        +Direction
        +Effects : IReadOnlyList~TimedEffect~
        +Controller : IController
        +IsAlive : bool
    }
    class IController {
        <<interface>>
        +GetDirection(game, snake) Direction?
    }
    class IGameRule {
        <<interface>>
        +OnStart(game)
        +OnTick(game)
        +OnFoodEaten(game, snake, food)
        +OnCollision(game, snake, collision) bool
        +IsObstacle(game, point) bool
    }
    class TimedEffect {
        <<abstract>>
        +RemainingTicks : int
        +SpeedMultiplier : double
        +ScoreMultiplier : int
        +Freezes : bool
        +OnCollision(game, snake, collision) bool
    }
    class IFoodEffect {
        <<interface>>
        +Apply(game, snake, food)
    }
    class IBotStrategy {
        <<interface>>
        +ChooseDirection(game, snake) Direction?
        +PlannedPath : IReadOnlyList~Point~
    }
    GameEngine "1" *-- "1..4" Snake
    GameEngine o-- IGameRule
    GameEngine o-- Food
    Snake --> IController
    Snake o-- TimedEffect
    Food --> IFoodEffect
    IController <|.. KeyboardController
    IController <|.. AiController
    IController <|.. NetworkController
    AiController --> IBotStrategy
    IBotStrategy <|.. GreedyBot
    IBotStrategy <|.. BfsBot
    IBotStrategy <|.. HamiltonBot
    IGameRule <|.. ClassicRule
    IGameRule <|.. PortalRule
    IGameRule <|.. WallGrowRule
    TimedEffect <|-- ShieldEffect
    TimedEffect <|-- LightningEffect
    TimedEffect <|-- GhostEffect
```

(Sơ đồ chỉ vẽ đại diện: `IGameRule` còn Không viền, Thư giãn, Mồi độc; `TimedEffect` còn Băng, Đóng băng.)

### 2.4. Luồng một tick (sơ đồ nên có trong báo cáo)

```mermaid
flowchart LR
    T[Timer.Tick] --> A[1. Hỏi IController<br/>bỏ lệnh 180°]
    A --> B[2. Ra ngoài bàn?<br/>hỏi hiệu ứng → rule]
    B --> C[3. Vào ô tường?<br/>Vào ô boss?]
    C --> D[4. Ai sắp ăn mồi<br/>→ đuôi có đứng yên?]
    D --> E[5. TÌM hết va chạm<br/>rồi mới XỬ LÝ]
    E --> F[6. Di chuyển, ăn mồi,<br/>hiệu ứng, OnFoodEaten]
    F --> G[7. Bù mồi, OnTick,<br/>kiểm tra hết ván]
    G --> H[Invalidate → OnPaint]
```

## 3. Năm bài toán hay nhất + LAN (trọng tâm báo cáo)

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
  - Mỗi chế độ là một lớp cài `IGameRule` với 7 điểm móc (`OnStart`, `OnTick`, `OnFoodEaten`, `OnCollision`, `IsObstacle` thêm 4/12 cho boss: ô nào rule chặn như vật cản, `IsCooperative` thêm 9/12: ván chơi chung, không phân thắng thua giữa các rắn, và `WrapEdge` thêm 13/12: đi qua mép bàn sang ô nào, để xuyên cạnh không bị coi là va chạm). Interface có **cài đặt mặc định** nên rule chỉ viết hàm cần dùng. → [IGameRule.cs](../game/SnakeGame/Core/Modes/IGameRule.cs)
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

### Bài 4. Hiệu ứng có thời hạn và tốc độ game (mồi đặc biệt, Phước)

- **Vấn đề:** 5 loại mồi đặc biệt, mỗi loại đổi luật theo một kiểu, có thời hạn, chồng lên nhau được, trong khi cả ván chỉ có **một Timer**:

| Mồi | Tác dụng | Thời hạn |
|---|---|---|
| Vàng | +5 điểm; không ai ăn thì tự biến mất | Mồi tồn tại 5 giây |
| Tia chớp | Ván nhanh hơn (mỗi tick còn 0,6 lần) và điểm x2 | 5 giây |
| Băng | Chơi một mình: ván chậm lại 1,5 lần. Nhiều người: **đóng băng các đối thủ** (đứng yên, bỏ qua phím, vẫn là chướng ngại) | 5 giây / 2 giây |
| Khiên | Đỡ đúng một lần va chạm: rắn đứng yên ở tick đó thay vì chết, rồi được **bất tử 2 giây** (nhấp nháy) để kịp đổi hướng | Tới khi dùng |
| Bất tử *(sau khi vỡ khiên)* | Không chết vì va chạm (đụng thì đứng yên) và không chết vì đòn boss | 2 giây, đổi ra tick theo tốc độ ván |
| Bóng ma | Đi xuyên thân mình, thân rắn khác, tường trong bàn; ra khỏi cạnh thì sang cạnh đối diện | 5 giây |

- **Cách ngây thơ:** dùng đồng hồ thật (`DateTime`, `Stopwatch`) để đếm 5 giây, và `if (snake.HasShield)`, `if (snake.IsGhost)`… rải trong engine. Sai khi tạm dừng (hiệu ứng vẫn trôi), khi chơi LAN (hai máy lệch đồng hồ), không test được, và mỗi mồi mới lại phải sửa engine.
- **Giải pháp:**
  - Thời hạn tính bằng **số tick**. Mỗi tick engine trừ `RemainingTicks` của mọi hiệu ứng, về 0 thì gỡ và gọi `OnExpired`. Tạm dừng thì tick không chạy nên hiệu ứng tự dừng theo; LAN chỉ cần gửi số tick còn lại. → [TimedEffect.cs](../game/SnakeGame/Core/Foods/TimedEffect.cs)
  - Lớp trừu tượng `TimedEffect` khai báo các "núm" mà engine đọc: `SpeedMultiplier`, `ScoreMultiplier`, `Freezes`, `OnCollision`. Mỗi hiệu ứng chỉ `override` núm của mình (đa hình), engine không biết có bao nhiêu loại hiệu ứng.
  - Engine **nhân dồn** hệ số tốc độ của mọi rắn còn sống vào `Interval` chung, giới hạn dưới 20 ms (`MinTickInterval`); rắn chết thì hiệu ứng của nó thôi ảnh hưởng.
  - Tia chớp và Băng đổi độ dài một tick, nên số tick được tính lại để **thời gian thật** vẫn đúng 5 giây: Băng làm tick dài 1,5 lần nên số tick = 5 ÷ 1,5 giây quy ra tick.
  - Ăn lại cùng loại khi đang có hiệu ứng thì **làm mới thời hạn** (lấy cái dài hơn), không cộng dồn hai bản.
  - Khiên và Bóng ma đỡ va chạm qua cùng **chuỗi trách nhiệm** với các rule (bài 2): engine hỏi hiệu ứng của rắn **trước**, rồi mới hỏi rule. Khiên đặt `NextHead = Head` (đứng yên một tick) rồi tự vỡ; Bóng ma nhận luôn va chạm nên đầu đi xuyên. Nhờ vậy khiên đỡ được cả va chạm của chế độ Mọc tường mà không cần code riêng.
  - Tác dụng **khi ăn** tách riêng khỏi hiệu ứng **trên rắn**: `IFoodEffect` (ăn vào thì làm gì) và `TimedEffect` (đang có gì). Tia chớp, Khiên, Bóng ma dùng chung `GrantEffect` (ăn vào thì gắn một `TimedEffect` mới, truyền vào bằng `Func<TimedEffect>`); Băng cần lớp riêng vì tác dụng khác nhau khi chơi một mình và nhiều người; Vàng chỉ đổi số điểm và thời gian tồn tại của mồi. → [FoodFactory.cs](../game/SnakeGame/Core/Foods/FoodFactory.cs)
  - Mỗi lúc **tối đa một mồi đặc biệt** trên bàn (23/11): khi đã có một mồi đặc biệt thì không rút số ngẫu nhiên cho loại mồi nữa, nên ván không bật mồi đặc biệt vẫn lặp lại y hệt theo seed.
- **Bằng chứng:** `TimedEffectTests`, `GoldFoodTests`, `LightningFoodTests`, `IceFoodTests`, `ShieldFoodTests`, `GhostFoodTests`, `SpecialFoodLimitTests`; bộ ghép thử (mục 4) chạy mọi chế độ với tỉ lệ mồi đặc biệt 50% mà không lỗi.
- **Câu hỏi hay:** *rắn bóng ma hết hạn khi đang nằm đè lên thân rắn khác thì sao?* → Chỉ ô đầu sắp đi vào mới bị xét va chạm, phần thân đang đè không sao; rắn khác đâm vào rắn bóng ma vẫn chết vì bóng ma chỉ bảo vệ chủ của nó.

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

### Bài 6 (phụ). Chơi qua LAN: giữ hai máy giống hệt nhau (Phước)

Nhóm giữ LAN (chốt 30/11) với điều kiện ở mục 1. Đây là bài phụ: trình bày ngắn, nhấn vào chỗ **không phải sửa engine** (mục 2.1) và 4 ý dưới đây. TCP socket và JSON là **kiến thức ngoài slide**, phải nói rõ; luồng, `lock`, producer–consumer là slide chương 8.

| # | Vấn đề | Cách ngây thơ sai ở đâu | Cách nhóm làm |
|---|---|---|---|
| 1 | Hai máy phải thấy cùng một ván | Mỗi máy tự chạy engine rồi gửi phím cho nhau: chỉ cần lệch một số ngẫu nhiên (mồi sinh chỗ khác) hay một gói tới trễ là hai ván tách hẳn | **Máy chủ là nguồn sự thật duy nhất**: chỉ máy chủ chạy `GameEngine`. Máy khách gửi phím lên (rắn của khách là `NetworkController`), mỗi tick máy chủ gửi toàn bộ `GameSnapshot` (JSON một dòng, khoảng 640 byte). Máy khách áp snapshot vào một engine chỉ để vẽ, không bao giờ gọi `Tick()` |
| 2 | Đọc mạng mà giao diện không đơ | Đọc socket ngay trong Timer: chưa có dữ liệu là treo cả form. Đọc ở luồng khác rồi sửa control: lỗi cross-thread | **Producer–consumer** (chương 8): mỗi kết nối có một luồng nền chỉ đọc từng dòng, đẩy vào hàng đợi có `lock`; Timer trên luồng giao diện lấy hết ra mỗi tick. Luồng nền không bao giờ chạm vào control. → [LineConnection.cs](../game/SnakeGame/Network/LineConnection.cs) |
| 3 | Biết khi máy kia mất kết nối | Chờ TCP báo lỗi: rút dây mạng, tắt Wi-Fi thì TCP không báo gì trong nhiều phút, game treo chờ mãi | Hai máy gửi **Ping mỗi giây** (đo luôn độ trễ, hiện trên HUD); **5 giây không nhận được gì** thì coi là mất kết nối, báo lý do rồi về menu. Thời gian truyền từ ngoài vào nên test giả lập được việc hết giờ. → [LanSession.cs](../game/SnakeGame/Network/LanSession.cs) |
| 4 | Mạng chập chờn (điểm phát điện thoại) làm rắn ở máy khách giật | Gói nào tới thì vẽ ngay: gói tới dồn 2–3 cái rồi khựng vài trăm ms, rắn nhảy vài ô rồi đứng yên | **Bộ đệm phát đều nhịp** (`SnapshotBuffer`, kiểu *jitter buffer*): giữ sẵn 1–4 gói, nhả mỗi gói đúng một khoảng `Interval`. Hết gói giữa chừng thì tăng độ đệm một nấc; chạy êm 5 giây thì giảm lại; gói dồn nhiều thì phát nhanh hơn (mỗi gói 3/4 interval) để đuổi kịp mà rắn không nhảy ô, chỉ bỏ gói cũ khi dồn quá 5 gói. Đổi lại máy khách thấy trễ hơn máy chủ vài tick. → [SnapshotBuffer.cs](../game/SnakeGame/Network/SnapshotBuffer.cs) |

- **Bằng chứng:** `NetworkTests` (gửi nhận TCP thật qua 127.0.0.1), `LanSessionTests` (kết nối giả trong bộ nhớ qua `ILanConnection`: mất kết nối, hết giờ, chơi lại), `SnapshotBufferTests` (gói tới dồn, khựng, tạm dừng), bộ ghép thử (mục 4) kiểm tra snapshot của mọi tổ hợp dựng lại y hệt. Chạy thử 2 cửa sổ trên một máy (30/11): vào phòng, chơi, hết ván, màn kết quả đều đúng; ping 16–32 ms. **Còn thiếu kết quả trên 2 máy thật** (#24).
- **Ý để Phước tập nói (1 phút):** "Chỉ máy chủ chạy game. Máy khách gửi phím, nhận ảnh chụp trạng thái mỗi tick rồi vẽ. Một luồng riêng đọc mạng, bỏ vào hàng đợi có khoá, Timer lấy ra. Ping mỗi giây, 5 giây im lặng là mất kết nối. Mạng giật thì máy khách giữ vài gói rồi phát đều."

**Snapshot, phần Core (Đạt):** → [GameSnapshot.cs](../game/SnakeGame/Core/GameSnapshot.cs)

- **Snapshot phiên bản 2 (23/11):** có thêm hiệu ứng của rắn và thời gian còn lại của mồi. Hiệu ứng là *đối tượng có code*, không gửi qua mạng được, nên gửi **tên lớp + số tick**, máy nhận tạo lại đúng lớp bằng `switch` trên tên. Tác dụng khi ăn của mồi đặc biệt cũng là code, nên lấy lại từ `FoodFactory` theo loại mồi. Có test duyệt mọi lớp con của `TimedEffect` bằng reflection, quên đăng ký lớp mới là test báo ngay.
- **Áp snapshot lỗi không làm hỏng ván:** dựng danh sách rắn mới xong mới thay, gặp hiệu ứng lạ thì báo lỗi trước khi đụng vào trạng thái cũ (tính nguyên tử, như transaction).
- **Snapshot phiên bản 3 (4/12):** thêm boss (vị trí, máu, số lần bật, giai đoạn, tên đòn), ô cảnh báo, ô nguy hiểm, đạn (rắn bắn ghi bằng `Id`). Boss nằm trong `BossRule` chứ không trong engine, nên engine hỏi `BossRule` khi chụp; engine chỉ để vẽ của máy khách không có rule nào thì tự thêm một `BossRule` để `BoardControl` tìm thấy boss như ván trên máy. Ô xếp theo hàng rồi cột để chụp lại ra đúng chuỗi JSON cũ. Hai máy khác phiên bản thì báo lỗi rõ ràng như trước.

### Bài 7 (phụ). Boss: thêm chế độ khó mà không sửa lõi, và vẫn công bằng (Đạt; đòn: Phước)

Boss là chế độ thứ 7, làm thành **một `IGameRule`**. Bài này nói tiếp ý "mở rộng không sửa engine" của bài 2 và bài 6, và cách giữ cho người chơi luôn kịp phản ứng.

| # | Vấn đề | Cách ngây thơ sai ở đâu | Cách nhóm làm |
|---|---|---|---|
| 1 | Đòn của boss phải né được | Đánh ngay vào ô ngẫu nhiên: chết mà không kịp thấy. Đếm thời gian báo trước bằng tick: ván nhanh lên thì 15 tick chỉ còn chưa tới 1 giây | **Máy trạng thái** *Chờ → Báo trước → Tấn công → Hồi chiêu*: ô nhấp nháy trước rồi mới đánh. Đòn khai thời gian bằng **giây**, đổi ra tick theo tốc độ **lúc ra đòn**. Đòn phải chừa lối né, và chỉ tính **đầu** rắn (rắn dài không kịp kéo cả thân ra). → [BossRule.cs](../game/SnakeGame/Core/Bosses/BossRule.cs) |
| 2 | Thêm boss mà không rải `if (boss)` khắp engine | Viết thẳng vào `GameEngine.Tick`: đâm boss, khiên đỡ boss, mồi không sinh vào boss, tường không mọc lên boss… mỗi chỗ một nhánh riêng, trộn chế độ rối | `BossRule` lo hết qua các điểm móc sẵn có. Engine chỉ thêm **một điểm móc chung** `IsObstacle` (ô nào rule chặn): đầu đi vào thì engine báo va chạm `RuleObstacle` qua **đúng đường va chạm cũ** (hỏi hiệu ứng trước, rule sau), nên khiên tự đỡ được mà không viết thêm dòng nào; mồi, tường của Mọc tường, cổng đều chọn chỗ từ `GetEmptyCells` nên một chỗ sửa là cả ba tránh ô boss |
| 3 | Boss di chuyển mà không đè rắn, không kẹt | Đi ngẫu nhiên: đè lên rắn, kẹt ở góc, người chơi không đoán được | Kiểu **logo DVD**: đi chéo; ô kế tiếp bị chặn thì xét riêng từng trục, trục nào bị chặn thì đổi dấu trục đó; vẫn kẹt thì đứng yên một lượt. Trong một tick rắn đi trước boss, nên boss luôn thấy thân rắn mới mà né |
| 4 | Bắn trúng boss đang chạy | Đạn bay thẳng theo hướng rắn: boss đi chéo nên rất khó trúng. Bay 2 ô một lần: vọt qua boss | Đạn **tự bay về ô gần nhất của boss**, đi từng ô một; boss đè lên đạn cũng tính trúng. Người chơi chỉ cần lo ăn mồi đạn và né đòn |
| 5 | Càng về cuối càng phải khó hơn | Tăng sát thương hay đánh không báo trước: chết oan, mất công bằng ở mục 1 | Dưới một nửa máu boss **nổi giận** (9/12, theo yêu cầu "còn dễ quá"): đi nhanh **đúng 1,7 lần** (tính tốc độ bằng thời gian cộng dồn, không đếm tick làm tròn; 13/12 tăng lên **2,55 lần** = 1,7 × 1,5), **đạn chỉ còn nửa sát thương** (13/12; máu là số nguyên nên phần lẻ cộng dồn, cứ 2 viên trúng mất 1 máu, viên chưa đủ vẫn có tiếng trúng), nghỉ giữa hai đòn chia 2,5 (1,5 giây còn 0,6 giây), đòn **to hơn và chặn trước mặt**: Rơi đá 5 khối 3 × 3, khối đầu tiên rơi đúng chỗ đầu rắn sẽ tới lúc đá xuống; Quét đánh cả hai hàng (cột) của boss và thêm một đường cắt ngang trước mặt mỗi rắn. Báo trước chia 1,875 (1,5 giây còn 0,8 giây) nhưng **không dưới 6 tick**: né cần cả thời gian nhìn (giây) lẫn số bước rắn đi được (tick), ván Chậm 200 ms thì 0,8 giây chỉ có 4 bước. Rắn sắp đụng mép bàn thì không chặn trước mặt (đằng nào cũng phải rẽ, chặn ở chân tường thành bẫy). Một đòn nổi giận được đánh tới 1/3 bàn thay vì 1/5 |
| 6 | Nhiều người đánh boss mà một người chết là hết ván | Luật cũ: nhiều rắn thì còn một con sống là con đó thắng, ván hết. Thêm `if (có boss)` vào `CheckGameOver` | Thêm điểm móc **`IsCooperative`** (mặc định `false`, `BossRule` trả `true`). Ván chơi chung: còn người sống thì chơi tiếp; mọi người chơi chết thì cả đội thua, không ai thắng; hạ được boss thì người bắn phát cuối được ghi tên. Engine hỏi "có rule nào chơi chung không", không biết gì về boss |
| 7 | Đòn phải thực sự đe dọa, không chỉ để trang trí | Rơi đá nhắm đúng chỗ đầu rắn lúc báo trước ("đứng yên là trúng"). Nhưng rắn không đứng yên được: 1,5 giây sau đầu rắn đã cách đó cả chục ô. Mô phỏng: rắn **không hề né** vẫn chỉ bị mỗi đòn trúng khoảng 2,6% số lần | **Nhắm trước** (`RockFallAttack.Lead` = 0,7): đá rơi quanh chỗ đầu rắn sẽ tới nếu cứ đi thẳng trong 0,7 × thời gian báo trước, dừng ở mép bàn hoặc tường. Người chơi phải rẽ để né. Số 0,7 chọn bằng mô phỏng (bảng dưới): đòn trúng rắn không né gấp khoảng 2,5 lần, mà bot né với phản xạ 0,6 giây vẫn thắng 98–100% |


**Chỉnh độ khó bằng mô phỏng (9/12).** Chơi tay 10 ván thì ít và mỗi người chơi một khác, nên nhóm viết chương trình chạy ván Đánh boss bằng bot, không giao diện, 200 ván mỗi cấu hình (seed 0–199), cỡ Vừa, tốc độ Thường, máu 10 trừ khi ghi khác. Hai kiểu bot:
- **Không né:** bot Dễ (`GreedyBot`) chỉ chạy tới mồi, không biết có boss. Đo xem đòn nguy hiểm tới đâu.
- **Biết né, phản xạ 0,6 giây:** bot Trung bình (`BfsBot`) coi ô báo trước như tường. Bot thấy ô ngay lập tức, nên rút thời gian báo trước đi 0,6 giây để giống người phải nhìn rồi mới bấm. Đo xem đòn có còn né được không.

| Cỡ bàn | Nhắm trước | Không né: thắng | Không né: mỗi đòn trúng | Biết né: thắng | Biết né: thời gian hạ boss |
|---|---|---|---|---|---|
| Nhỏ 15 × 10 | 0 (cũ) | 41% | 6,6% | 96% | 15,5 giây |
| Nhỏ 15 × 10 | 0,7 | 33% | 7,6% | 98% | 15,4 giây |
| Vừa 26 × 17 | 0 (cũ) | 58% | 2,6% | 99% | 24,7 giây |
| Vừa 26 × 17 | 0,7 | 41% | 6,7% | 98% | 25,5 giây |
| Lớn 35 × 24 | 0 (cũ) | 55% | 2,7% | 100% | 33,5 giây |
| Lớn 35 × 24 | 0,7 | 33% | 5,9% | 99% | 33,7 giây |

"Mỗi đòn trúng" = số lần chết vì đòn chia tổng số đòn. Lượt thử 100 ván trên cỡ Vừa: rắn không né thắng 54% với Lead 0,2, 43% với 0,5, **37% với 0,7**, 43% với 1 và 47% với 2, nên chọn 0,7. Nhắm xa quá thì rắn đã rẽ theo mồi trước khi tới chỗ đá rơi. Các thông số khác **giữ nguyên** vì mô phỏng cho thấy chúng gần như không đổi tỉ lệ thắng của bot biết né:
- Nghỉ giữa hai đòn 1–3 giây, đi một ô 0,25–0,6 giây, nổi giận chia 1–2: bot biết né vẫn thắng 99–100%. Tức là chỉ nhanh hơn thì chưa đủ khó: phải đổi **chỗ** đòn đánh (xem bảng nổi giận dưới).
- Máu chỉ đổi độ dài trận. Bot biết né hạ boss trong 15,8 giây với máu 6, 20,5 giây với máu 8, 25 giây với máu 10, 29 giây với máu 12. Lúc đầu giữ máu 10; sau khi chơi thử thấy trận quá ngắn và quá dễ thì tăng lên 20 (bảng cuối).

**Nổi giận mạnh hơn (9/12, chơi thử thấy "còn dễ quá").** Đổi cách mô phỏng phản xạ cho đúng hơn: không rút ngắn thời gian báo trước nữa (rút ngắn thì đòn đánh xuống sớm hơn chỗ nó nhắm), mà trong 0,6 giây đầu của mỗi lần báo trước bot **chưa nhìn thấy** ô cảnh báo. 200 ván mỗi dòng, tốc độ Thường.

| Cỡ bàn | Nổi giận | Biết né: thắng | Biết né: chết vì đòn | Không né: thắng | Thời gian hạ boss (biết né) |
|---|---|---|---|---|---|
| Nhỏ | cũ (chia 1,5) | 98% | 2 | 34% | 14,6 giây |
| Nhỏ | mới | 88% | 23 | 20% | 14,8 giây |
| Vừa | cũ | 100% | 0 | 45% | 24,1 giây |
| Vừa | mới | 88% | 23 | 17% | 25,2 giây |
| Lớn | cũ | 99% | 0 | 36% | 33,1 giây |
| Lớn | mới | 90% | 20 | 8% | 35,1 giây |

- Gần như mọi lần chết của bot biết né đều rơi vào lúc boss nổi giận (24/24 ở cỡ Vừa): nửa sau trận đúng là khó hơn hẳn nửa đầu.
- Phản xạ càng chậm càng dễ thua (cỡ Vừa, nổi giận mới): 0,4 giây thắng 96%, 0,6 giây thắng 88%, 0,8 giây thắng 79%. Kiểu cũ thì cả ba mức đều thắng 100%.
- Tốc độ Nhanh: boss chết trong khoảng 16 giây, nổi giận chỉ khoảng 6 giây nên vẫn thắng 99%. Chơi Nhanh thì khó nằm ở điều khiển rắn chứ không ở boss.

**Máu 20 và khó hơn nữa (9/12, chơi thử vẫn thấy "còn dễ quá").** Đổi mặc định: máu 10 → **20**, nghỉ giữa hai đòn 2 → **1,5 giây**, nổi giận thì nghỉ chia **2,5** (còn 0,6 giây) và báo trước chia **1,875** (còn 0,8 giây), báo trước không dưới **6 tick**. Cùng cách đo "mắt chậm", 200 ván mỗi dòng:

| Cỡ bàn, tốc độ | Biết né, phản xạ 0,4 giây | Biết né, phản xạ 0,6 giây | Không né | Thời gian hạ boss (0,6 giây) |
|---|---|---|---|---|
| Nhỏ, Thường | 37% | 43% | 1% | 31 giây |
| Vừa, Thường | 54% | 48% | 1% | 50 giây |
| Lớn, Thường | 61% | 47% | 0% | 66 giây |
| Vừa, Chậm | | 27% | | 71 giây |
| Vừa, Nhanh | | 81% | | 28 giây |

- So với nổi giận lần trước (máu 10): bot biết né từ 88–90% xuống còn khoảng một nửa; bot không né gần như không bao giờ thắng.
- Sàn 6 tick: thử trước khi có sàn, ván Chậm chỉ thắng 12% vì 0,8 giây chỉ đủ 4 bước. Có sàn thì tỉ lệ chết mỗi đòn ở ván Chậm (3,3%) ngang ván Thường (3,1%); ván Chậm vẫn khó hơn chỉ vì trận dài hơn (rắn chậm thì ăn mồi đạn chậm, phải sống qua nhiều đòn hơn).
- Bot đi đường tối ưu, không bao giờ bấm nhầm, nên người chơi thật sẽ thấy khó hơn các số này.
- **Máu hiện tại là 50, không phải 20** (10/12, `BossRule.MaxHealth`): đạn mạnh lên theo độ dài rắn nên 20 máu hết quá nhanh; nổi giận khi còn dưới 25 máu. Bảng trên đo với máu 20, chưa chạy lại mô phỏng với máu 50: máu chỉ làm trận dài hơn, tỉ lệ thắng sẽ thấp hơn các số trên.
- **Số mồi chọn ở màn chọn chế độ cũng là số mồi đạn** (`BossRule.BulletFoodCount`, mặc định theo `GameSettings.FoodCount`, ít nhất 1). Nhiều mồi đạn thì bắn boss nhanh hơn, trận ngắn hơn, nên số mồi thành nút chỉnh độ khó cho chế độ boss. Cỡ Lớn, tốc độ Thường, 200 ván:

| Số mồi | Biết né (0,6 giây): thắng | Không né: thắng | Thời gian hạ boss (biết né) |
|---|---|---|---|
| 1 | 47% | 0% | 66 giây |
| 3 | 60% | 2% | 42 giây |
| 5 | 74% | 6% | 31 giây |
| 7 | 71% | 11% | 26 giây |
| 10 | 78% | 12% | 23 giây |
- **Sau đó (10/12) giới hạn số mồi đạn:** chọn 10 mồi mà 10 mồi đạn phủ kín bàn, cộng với đạn mạnh lên theo độ dài rắn thì boss chết quá nhanh. Giờ số mồi đạn = nửa số mồi đã chọn (làm tròn lên), từ 1 tới 3 (`BossRule.BulletFoodTarget`, `MaxBulletFood`): chọn 1, 3, 5, 7, 10 mồi thì có 1, 2, 3, 3, 3 mồi đạn. Bảng trên đo trước thay đổi này và trước sát thương theo độ dài, chưa chạy lại.
- Còn thiếu: chơi tay 10 ván trước khi quay video để xác nhận cảm giác. Mô phỏng chỉ đo được độ nguy hiểm và độ công bằng của đòn, không đo được người chơi bị rối khi vừa né vừa săn mồi.

- **Bằng chứng:** `BossRuleTests` (máy trạng thái, đổi giây ra tick), `BossDamageTests` (đầu trong ô đỏ thì chết, khiên che một đòn), `BossAttackTests` (đòn công bằng, Rơi đá nhắm trước và dừng ở mép bàn, nổi giận thì đòn to hơn, chặn trước mặt, tối đa 1/3 bàn), `BossEnrageTests` (nổi giận: nghỉ chia 2, đi nhanh đúng 2,55 lần cả ở ván 150 ms), `BossEnragedDamageTests` (nổi giận: đạn nửa sát thương, phần lẻ cộng dồn), `BossCoopTests` (một người chết đồng đội chơi tiếp, cả đội chết thì không ai thắng, hạ boss thì người bắn thắng, bot không được tính thắng), `BossMoveTests` (bật tường, không đè rắn, 4 seed), `BossBulletTests` (đạn tự bay, bay qua tường), `BossObstacleTests` (đâm boss thì chết, khiên đỡ, bóng ma không xuyên, mồi và tường không sinh vào ô boss), `BossEnrageTests` (đúng nửa máu chưa nổi giận, số tick ngắn lại), `BossSnapshotTests` (máy khách dựng lại boss, đạn, ô); ghép thử 52 cách trộn (mục 4) kiểm thêm rắn, tường, mồi không bao giờ nằm trong boss.
- **Ý tập nói (1 phút):** "Boss là một rule mới. Mỗi đòn đi qua bốn giai đoạn, ô đỏ nhấp nháy trước rồi mới đánh, thời gian tính bằng giây nên ván nhanh vẫn kịp né. Engine chỉ thêm một câu hỏi chung: ô này có bị rule chặn không. Nhờ vậy đâm boss đi đúng đường va chạm cũ, khiên tự đỡ được, mồi và tường tự tránh boss. Boss đi chéo bật tường như logo DVD, dưới nửa máu thì ra đòn nhanh hơn."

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
- **Ghép thử mọi tổ hợp (bằng chứng cho "liên kết tốt"):** một bộ test sinh **mọi cách trộn chế độ bật được trên màn chọn** (duyệt mọi tập con của các chế độ rồi bỏ tập có cặp xung đột: 28 cách với 6 chế độ, 52 cách từ khi thêm Đánh boss), mỗi cách chạy với 1, 2, 4 rắn bot × bàn Nhỏ, Vừa × mồi đặc biệt 50%, tổng 312 ván, tới 1.000 tick mỗi ván. Sau mỗi tick kiểm tra các **bất biến**: tối đa một mồi đặc biệt, mồi không đè tường/thân/mồi khác, thân không ra ngoài bàn, thân không tự chồng hay nằm trên tường (trừ Thư giãn và rắn vừa hết bóng ma, là hai trường hợp được phép; khoảng miễn của bóng ma tính theo **số bước rắn đã đi**, vì rắn vừa hết bóng ma mà bị đóng băng thì thân kẹt trên tường lâu hơn). Chế độ boss kiểm thêm: tối đa một mồi đạn, mồi đạn và đạn không nằm trong boss; từ 4/12 thêm rắn, tường, mọi mồi không nằm trong boss, và snapshot có cả boss. Cứ 25 tick gửi trạng thái qua JSON và dựng lại như máy khách LAN, phải ra đúng chuỗi JSON cũ. Lần chạy 30/11: không lỗi, không vi phạm. → [CombinationTests.cs](../game/SnakeGame.Tests/CombinationTests.cs)
- **Máy trạng thái của boss:** `BossRule` đi vòng *Chờ → Báo trước → Tấn công → Hồi chiêu*, mỗi giai đoạn đếm ngược số tick. Đòn (`IBossAttack`) khai báo thời gian bằng **giây**, `BossRule` đổi ra tick theo `GameEngine.Interval` **ngay lúc ra đòn**: ván đã nhanh lên thì số tick báo trước nhiều hơn, người chơi vẫn có đúng khoảng thời gian thật để né. Mỗi đòn chỉ chọn ô; ô ngoài bàn hay ô của boss bị bỏ, đòn không chọn được ô nào thì bỏ lượt. Chỗ đặt boss: khối 2 × 2 gần giữa bàn nhất, không đè tường, thân rắn, và cách đầu rắn hơn 3 ô. **Mồi đạn:** ăn vào thì đầu rắn bắn một viên (không cần phím riêng nên bot cũng chơi được); từ 3/12 đạn **tự bay về boss**: mỗi ô chọn trục còn cách ô gần nhất của boss xa hơn, bay qua tường và thân rắn, 2 ô mỗi tick nhưng xét **từng ô một** để không bay vọt qua boss, nên viên nào cũng trúng (boss đi chậm hơn đạn); mồi đạn do rule quản lý như mồi độc, cổng nên không làm bớt mồi thường và không tính là mồi đặc biệt. **Boss di chuyển kiểu logo DVD:** đi chéo một ô mỗi 0,4 giây (khai bằng giây như đòn); ô kế tiếp đụng cạnh bàn, tường hay thân rắn thì xét riêng từng trục: trục nào bị chặn thì đổi dấu hướng trên trục đó, chỉ vướng đúng ô chéo thì quay ngược cả hai; đổi rồi vẫn kẹt thì đứng yên lượt đó. Mỗi lần bật tăng `Boss.Bounces`, giao diện dùng số này để đổi màu boss. Mồi nằm dưới chỗ boss vừa đi tới bị bỏ, engine và rule tự sinh lại chỗ khác. **Trúng đòn:** nhóm chốt 3/12 là rắn có **đầu** trong ô đang bị đánh thì chết, thân đi qua thì không sao (bỏ ý "mất 3 đốt" ở `Y_TUONG.md`, cho dễ hiểu khi nhìn: đầu vào ô đỏ là chết). Xét ở mọi tick của giai đoạn Tấn công, sau khi đổi giai đoạn, nên tick đòn vừa bắt đầu đã đánh, tick đòn vừa hết thì không; rắn bò vào ô giữa lúc đòn đang đánh cũng chết. Khiên vỡ thay và **che hết đòn đó** (nếu không, rắn đứng trong vùng sẽ chết ngay tick sau, khiên thành vô dụng); bóng ma không che, vì bóng ma là đi xuyên vật cản chứ không phải né đòn. Sự kiện `SnakeHit` cho âm thanh. **Đâm vào boss (4/12):** `BossRule.IsObstacle` trả lời "ô này là boss"; engine xét ở bước 2c, sau tường trong bàn, và báo `CollisionType.RuleObstacle` cho hiệu ứng rồi rule như mọi va chạm, không ai nhận thì rắn chết. Khiên đỡ (rắn đứng lại một tick); **bóng ma không đi xuyên boss** (trả về false cho kiểu va chạm này), vì đi xuyên thì đầu rắn nằm trong boss, đạn và đường đi của boss đều phải xử lý thêm. `FoodSpawner.GetEmptyCells` bỏ ô vật cản của rule, nên mồi, tường Mọc tường, cổng không sinh vào ô boss. Boss hết máu thì không chặn nữa. **Nổi giận (4/12):** `Boss.IsEnraged` khi máu dưới một nửa (đúng một nửa thì chưa); mọi khoảng chờ (báo trước, nghỉ, đi một ô) qua một hàm `Faster` chia cho `EnragedSpeedup` = 1,5, riêng thời gian đánh giữ nguyên để không khó né hơn; sự kiện `BossEnraged` phát một lần, ngay sau `BossDamaged`. → [BossRule.cs](../game/SnakeGame/Core/Bosses/BossRule.cs)
- **Giao diện retro dùng chung (7–8/12), theo bản thiết kế web nhóm chọn:** mọi form kế thừa `RetroForm : Form` thay vì `Form` (kế thừa + ghi đè phương thức ảo). `RetroForm.OnLoad` chạy ba bước trước khi form hiện: `RetroLayout.Prepare` (cỡ chữ, chữ hiển thị, control phụ), `RetroTheme.Apply` (hàm đệ quy đi qua cây control, `switch` theo kiểu control để tô từng loại), `RetroLayout.Arrange` (đặt lại vị trí cho giống bản thiết kế). Làm ở `OnLoad` chứ không ở hàm dựng vì lúc đó control tạo bằng code trong hàm dựng của form con đã có; không làm khi `DesignMode` nên không có gì bị ghi vào file Designer. **Không sửa file `.Designer.cs` nào**: control được tìm theo tên (`Controls.Find`), không thấy thì bỏ qua.
  - **Font:** Chakra Petch (giấy phép SIL OFL, có đủ dấu tiếng Việt) nhúng vào exe dạng `EmbeddedResource`. WinForms vẽ chữ bằng hai bộ: GDI+ (`PrivateFontCollection.AddMemoryFont`) và GDI (`AddFontMemResourceEx`), phải báo font cho cả hai. Không đổi font của form vì form dùng `AutoScaleMode.Font`: đổi font thì form tự co giãn mọi control. Gặp lỗi: gán font nạp từ bộ nhớ cho `ListView` thì Windows thôi gửi sự kiện tự vẽ hàng tiêu đề, nên bảng giữ Segoe UI và chỉ vẽ chữ bằng Chakra Petch.
  - **Nút tự vẽ** (`RetroPainter`): vẫn là `Button` của Designer, chỉ nghe sự kiện `Paint` và vẽ đè: nền chuyển màu, viền 2 điểm ảnh, vát cạnh (trên trái sáng, dưới phải tối), chữ in hoa đậm có bóng; rê chuột thì tô kín, bấm giữ thì lún xuống. Trạng thái rê/bấm lưu trong `ConditionalWeakTable` (gắn dữ liệu vào control mà không sửa lớp). Bốn kiểu: thường, chính (có mũi tên ►, tự vẽ vì font không có ký tự này), nguy hiểm (đỏ), vàng. Chữ không vừa nút thì thu nhỏ dần.
  - **Tiêu đề phát sáng:** vẽ chữ thành `GraphicsPath`, tô viền path bằng nét dày mờ rồi mỏng dần làm quầng sáng, một `Timer` 60 ms đổi độ sáng theo hình sin chu kỳ 2,5 giây. Muốn xoá chữ gốc của nhãn thì vẽ lại phần nền form phía sau nhãn (`PaintBackgroundBehind`) và bật đệm đôi cho nhãn để không nháy.
  - **Nền và khung:** `OnPaintBackground` của form vẽ lưới 24 điểm ảnh, khung pixel (viền 3 điểm ảnh cách nội dung 4 điểm ảnh, quầng sáng, ô vuông ở hai góc), khung phụ (`RetroBox`: khung "[ CÀI ĐẶT NHANH ]" có chấm nhấp nháy, khung đỏ màn thua/màn thoát, viền phát sáng quanh bàn chơi), quầng sáng quanh nút, cuối cùng vạch quét ngang mờ mỗi 4 điểm ảnh như màn CRT. Nhãn, panel nền trong suốt tự vẽ lại phần nền đó nên thấy trang trí phía sau. Viền ô nhập cũng vẽ trên nền form (ô nhập bỏ viền Windows).
  - **Chỗ Windows tự vẽ:** ô chọn tự vẽ từng dòng (`DrawMode.OwnerDrawFixed`) và một `NativeWindow` nghe `WM_PAINT` để vẽ đè viền xanh, nút mũi tên; thanh cuộn tối bằng `SetWindowTheme("DarkMode_Explorer")`; thanh tiêu đề cửa sổ tối, viền xanh bằng `DwmSetWindowAttribute` (P/Invoke, có sẵn trong Windows, không cần NuGet).
  - **DPI:** form co giãn theo cỡ font chứ không theo DPI màn hình, nên kích thước trang trí đổi theo `CurrentAutoScaleDimensions` (`RetroTheme.Px`), toạ độ bố cục viết theo hệ toạ độ Designer của từng form rồi nhân tỉ lệ cỡ thật / cỡ thiết kế.
  - **Toàn màn hình (10/12, phím F11):** `RetroFullScreen` bỏ viền cửa sổ và phủ kín màn hình. Màn có bố cục cố định (menu, chọn chế độ, kết quả, điểm cao, hướng dẫn) được phóng **đều** theo k = min(rộng màn hình / rộng cũ, cao màn hình / cao cũ) rồi đặt giữa: vị trí, cỡ, lề, chữ của mọi control nhân k, `RetroForm.Zoom` làm khung neon và viền to theo, khung hướng dẫn phóng bằng `ZoomFactor` để giữ màu chữ. Bàn chơi và sảnh LAN tự giãn theo Dock nên chỉ cần to ra. Lưu lại mọi thứ đã đổi để tắt là trả về y nguyên; bật ở một màn thì các màn sau cũng toàn màn hình; hộp thoại nhỏ vẫn là cửa sổ. → [RetroFullScreen.cs](../game/SnakeGame/UI/RetroFullScreen.cs)
  - **Hộp thoại retro (10/12):** `RetroMessageBox` thay `MessageBox` của Windows (đang dùng cho khuyến nghị cỡ bản đồ khi đánh boss). Form tạo hoàn toàn bằng code, `AutoScaleMode.Dpi`; khung neon tính theo tỉ lệ cỡ thật / cỡ thiết kế như `RetroLayout`, nên khớp ở mọi DPI. → [RetroMessageBox.cs](../game/SnakeGame/UI/RetroMessageBox.cs)
  - **Bàn chơi neon (8/12):** màu bàn chơi gom vào `BoardPalette` (một chỗ, `BoardControl` chỉ gọi tên màu). Nền trong bàn sáng hơn nền ngoài (ghi đè `OnPaintBackground`), lưới xanh rất mờ. Rắn vẽ hai lượt: lượt 1 quầng sáng cả con, lượt 2 từng đốt thụt vào một chút, mép trên sáng mép dưới tối như nút; vẽ từ đuôi lên để đầu nằm trên. Đầu pha thân với trắng nên sáng hơn thân. Bốn rắn bốn màu khác hẳn nhau (xanh lá, xanh lơ, hồng, vàng); rắn chết xám, không sáng. Mồi có quầng sáng theo loại; mồi độc tím (không xanh cho khỏi lẫn với rắn), cổng không dùng tím. "Tạm dừng" phủ tối cả bàn rồi vẽ chữ phát sáng. GDI+ không có bộ lọc làm mờ nên quầng sáng giả bằng 3 lớp trong suốt to dần, mờ dần. Chỉ đổi những dòng màu, không đụng chỗ Đức thêm vẽ boss (#51) nên gộp không xung đột (đã thử `git merge-tree`). Sau khi #51 merge: boss thành quái vật pixel tím neon (khối vát góc, mắt vuông, hàm răng cưa), nổi giận thì đỏ, quầng sáng đập theo tick, lông mày xếch; ô cảnh báo viền đỏ nhấp nháy, ô đang đánh đỏ đặc có quầng; đạn và mồi đạn xanh lơ. Màn kết quả "Hạ được Boss!" chữ vàng, khung vàng.
  - **Thanh máu boss tự vẽ (`RetroBar`):** `ProgressBar` do Windows vẽ, không có sự kiện `Paint`. Gắn một `NativeWindow` vào cửa sổ của thanh, tự xử lý `WM_PAINT` (`BeginPaint`, vẽ các khối đỏ, `EndPaint`), bỏ qua `WM_ERASEBKGND` cho khỏi nháy, xử lý thêm `WM_PRINTCLIENT` để chụp màn hình cũng ra đúng. Code của Đức vẫn đặt `Value` như cũ.
  - **Sảnh LAN hai cột (8/12):** sảnh của Phước dựng bằng code, control không có tên, nên `RetroLayout` tìm theo ô trong bảng gốc (`GetControlFromPosition`) rồi chuyển sang bảng hai cột: trái Tạo phòng, phải Vào phòng, tiêu đề "KẾT NỐI MẠNG LAN" ở trên, nút Về menu ở giữa. Chỉ chuyển chỗ control, không tạo lại, nên sự kiện và luồng mạng của sảnh giữ nguyên.
  - **Tiếng bíp khi bấm (8/12):** `RetroSound` tự sinh file WAV trong bộ nhớ: 44 byte đầu (RIFF, fmt, data) rồi các mẫu 8 bit; sóng vuông hai nốt 880 Hz → 1320 Hz, nhỏ dần ở cuối. Phát bằng `SoundPlayer` (có sẵn trong .NET), không cần file âm thanh. Kêu lúc nhấn chuột xuống chứ không theo `Click`: nút mở form con bằng `ShowDialog` thì `Click` của form chạy trước và chặn tới khi form con đóng.
  → [RetroForm.cs](../game/SnakeGame/UI/RetroForm.cs), [RetroTheme.cs](../game/SnakeGame/UI/RetroTheme.cs), [RetroPainter.cs](../game/SnakeGame/UI/RetroPainter.cs), [RetroLayout.cs](../game/SnakeGame/UI/RetroLayout.cs), [RetroFonts.cs](../game/SnakeGame/UI/RetroFonts.cs), [RetroSound.cs](../game/SnakeGame/UI/RetroSound.cs), [BoardPalette.cs](../game/SnakeGame/UI/BoardPalette.cs), [RetroBar.cs](../game/SnakeGame/UI/RetroBar.cs)
- **Làm nhóm:** chốt interface trước (10/11) rồi chia việc; nhánh riêng + Pull Request + review; mỗi Form chỉ một người sửa `.Designer.cs`.
- **Sự kiện rắn chết (7/12):** mọi cách chết (tường, thân, đâm đầu, boss, trúng đòn) đều đi qua **một hàm** `GameEngine.KillSnake`, nên chỉ cần phát `SnakeDied` ở đó là giao diện biết hết, không phải sửa từng chỗ va chạm. Rắn đã chết thì không báo lần hai. Event phát giữa tick, trước `GameOver` nếu cái chết làm hết ván; giao diện chỉ phát âm thanh trong handler, không sửa ván (Core vẫn không gọi âm thanh). → [GameEngine.cs](../game/SnakeGame/Core/GameEngine.cs)
- **Âm thanh (Đức, #52, 9/12):** `GameAudio` nạp sẵn mỗi file `.wav` vào một `System.Media.SoundPlayer` (có trong .NET, không thêm thư viện) lúc mở game, thiếu file nào thì bỏ âm đó chứ không làm sập game. `GameForm` chỉ **nghe event** rồi gọi `GameAudio.PlaySound`: `FoodEaten` (mồi thường hay đặc biệt), `SnakeDied`, `BossDamaged`, `AttackStarted`, `BossEnraged`, `GameOver`. Core không biết có âm thanh, đúng kiểu Observer như phần vẽ. `SoundPlayer` chỉ phát **một âm mỗi lúc**, âm mới cắt âm cũ, nên âm thua không phát ngay khi hết ván (sẽ cắt tiếng rắn chết cùng tick) mà phát lúc rời bàn chơi sau 2 giây chờ; thắng là hạ được boss hoặc rắn thắng do người điều khiển, bot thắng thì tính là thua. Phím **M** bật/tắt. Nguồn âm: Mixkit, giấy phép Mixkit Sound Effects Free License. → [GameAudio.cs](../game/SnakeGame/UI/GameAudio.cs)
- **Nhạc nền (Đạt, 13/12):** 4 bài lặp lại: màn chờ (menu, chọn chế độ, hướng dẫn, điểm cao, sảnh LAN), ván thường, ván boss, boss nổi giận. `SoundPlayer` chỉ một kênh nên nhạc phát bằng **MCI của Windows** (`mciSendString` trong `winmm.dll`, gọi qua **P/Invoke**, không thêm thư viện): chạy song song với tiếng hiệu ứng, phát MP3, `play … repeat` để lặp. Bài chọn bằng hàm thuần `GameMusic.ForGame(trạng thái, đã chốt kết quả, có boss, boss nổi giận)` nên test được không cần loa (`GameMusicTests`). Tạm dừng thì `pause` dừng tại chỗ, chơi tiếp phát từ đó; rắn chết đã chốt kết quả (`GameEngine.IsEnding`, lúc rắn nhấp nháy) thì tắt, màn kết quả chỉ có tiếng thắng/thua. Bài boss và bài nổi giận cùng dài 1:30 nên lúc boss nổi giận đổi bài ở **đúng vị trí đang phát** (`status … position` rồi `seek`), nghe như cùng một bài chuyển sang gấp hơn. Ván LAN: hai máy tự chọn bài theo snapshot; rắn của máy mình chết thì máy mình tắt nhạc. Phím M tắt cả nhạc. File gốc OGG đổi sang MP3 (bài ván thường 13 giây để WAV cho chỗ lặp liền), chỉnh về cùng độ to khoảng −15 dB. Nguồn nhạc (đối chiếu dung lượng file và độ dài với trang gốc ngày 13/12):
  - **Menu** (`music-menu.mp3`): "Gravy" của Pro Sensory (Alex McCulloch), bản `gravy_jazz_slash_synth.mp3`, **CC0**; tác giả xin ghi tên trong phần credits. https://opengameart.org/content/gravy
  - **Ván thường** (`music-normal.wav`): bài "Interlude Normal" trong "Chiptune Interlude Pack" của 3xBlast (Harm-Jan Wiechers, tên ghi trong file), **CC-BY 3.0, bắt buộc ghi tên tác giả**. https://opengameart.org/content/chiptune-interlude-pack
  - **Boss và boss nổi giận** (`music-boss.mp3`, `music-boss-enraged.mp3`): hai bản 5,2 MB của "As fast as you can" của Centurion_of_war, **CC0**. https://opengameart.org/content/as-fast-as-you-can
  
  → [GameMusic.cs](../game/SnakeGame/UI/GameMusic.cs)

## 5. Hạn chế hiện tại

Ghi theo `main` ngày 21/11, cập nhật 30/11 (sau khi ghép thử mọi tổ hợp) và 13/12 (ngừng thêm tính năng). Sửa xong mục nào thì gạch mục đó.

- ~~Menu chỉ chọn Cổ điển / Không viền; chưa chọn số người chơi (WASD có trong `GameForm` nhưng chưa bật được từ menu).~~ (đã sửa)
- ~~`BoardControl` chưa vẽ tường; mọi mồi cùng một màu; hai rắn cùng màu.~~ (đã sửa)
- ~~`GameForm` bỏ qua `PlayerKind.BotEasy` (chưa có bot).~~ (đã sửa)
- ~~Ván 2 người: `FinalScore` cộng điểm hai rắn, chưa có màn hình ai thắng.~~ (đã sửa)
- ~~`HighScoreManager.AddScore` bỏ qua lỗi ghi file mà không báo (nhánh `doanh/greedy-bot` đang sửa).~~ (đã sửa)
- **BFS ở chế độ Cổng vẫn tự nhốt mình** (20/20 ván, nhưng sau trung bình hơn 1.300 tick): đi qua cổng làm thân rắn tách làm hai đoạn, nên chiến thuật "đi theo đuôi" (dựa vào thân liền một dải) không còn bảo đảm. Thử chặn ô cổng khi đi theo đuôi chỉ bớt còn 18/20. Nếu bị hỏi: cần BFS hiểu cổng là cạnh nối hai ô, và kiểm tra đường về đuôi trên thân đã tách.
- ~~**Hamilton chỉ đi chu trình khi chơi một mình:** có rắn khác, tường trong, mồi độc hoặc cổng thì nhường BFS. Menu chưa có "Xem máy chơi" (chỉ bot, không người), nên muốn quay video Hamilton lấp kín bàn phải thêm lựa chọn này.~~ (đã có "Xem máy chơi", PR #49; Hamilton vẫn chỉ đi chu trình khi chơi một mình)
- ~~Đấu với máy mà người chơi chết hết thì ván vẫn chạy tới khi chỉ còn một rắn (hai BFS né nhau trung bình ~850 tick, hơn 2 phút). Nên cho engine kết thúc ván khi không còn rắn nào do người điều khiển.~~ (đã sửa, PR #49: mọi rắn người chết thì hết ván)
- Thân rắn dùng `List.Insert(0)` là O(n) mỗi bước; không đáng kể với 840 ô. Nếu bị hỏi: tối ưu bằng hàng đợi hai đầu + `HashSet` ô thân để kiểm tra va chạm O(1).
- ~~**Đầu của mọi rắn vẽ cùng một màu xanh lá** (`BoardControl`), ván 3–4 rắn khó biết đầu nào của rắn nào; tiêu đề cửa sổ ván chơi vẫn là "Snake game". Thấy khi ghép thử giao diện 30/11, đã ghi thành issue #35 (Đức).~~ (đã sửa, PR #48)
- ~~**Bot chưa tránh ô boss:** bot coi `Walls` là vật cản nhưng chưa hỏi `GameEngine.IsRuleObstacle`, nên ở chế độ boss bot hay đâm vào boss. Thuộc #40 (Doanh), chỉ cần thêm điều kiện đó vào chỗ bot kiểm tra ô an toàn.~~ (đã sửa, PR #49: BFS coi ô boss, ô cảnh báo, ô đang đánh là ô cấm)
- ~~**Khiên vỡ khi đi qua mép bàn ở chế độ Không viền:** engine hỏi hiệu ứng của rắn trước rule, nên khiên nhận va chạm `Wall` (đỡ rồi cho rắn đứng yên) trước khi rule Không viền kịp đưa đầu sang mép bên kia. Thấy 3/12 khi viết test khiên đỡ đòn boss.~~ (đã sửa 13/12: `IGameRule.WrapEdge`, qua mép ở Không viền / Thư giãn không còn là va chạm; `WrapEdgeTests`)
- **Giao diện retro còn thiếu (8/12):** ~~chưa có chữ "GAME OVER" / "HẠ ĐƯỢC BOSS!" đè lên bàn trong 2 giây chờ~~ (đã có, PR #62; ván LAN có từ PR #64); ~~ô tốc độ ở màn chọn chế độ cắt "Nhanh" thành "Nha..."~~ (đã sửa 13/12: ô chọn rộng theo chữ dài nhất). Còn lại: thanh điểm 4 rắn kèm hiệu ứng dài quá thì bị cắt (một `Label` trong `GameForm`); bố cục đặt lúc chạy nên mở Designer vẫn thấy bố cục cũ; toàn màn hình (F11) thì chữ trên bàn chơi vẫn nhỏ.
- **Âm thanh chỉ một kênh:** `SoundPlayer` không phát chồng hai âm, âm sau cắt âm trước (ví dụ ăn mồi ngay lúc boss ra đòn thì mất tiếng boss). Đã cắt các file còn dưới 1 giây cho đỡ; muốn phát chồng phải dùng thư viện âm thanh (NAudio) hoặc `MediaPlayer` của WPF, nhóm chọn không thêm. Nhạc nền (13/12) đi kênh riêng qua MCI nên không bị tiếng hiệu ứng cắt; chỗ bài 13 giây lặp lại có khoảng lặng rất ngắn (khoảng 0,1 giây) do MCI quay về đầu bài.
- **LAN:** ~~ván bắt đầu ngay khi khách vừa vào, chưa đếm ngược; sảnh chủ phòng ghi "Chờ Khách bấm Chơi lại…" cả ở ván đầu~~ (đã sửa: đếm ngược, ván đầu ghi "Chờ khách sẵn sàng…"). Đạt chơi trên 2 máy thật 11/12: chạy được, nhưng máy khách thấy trễ → PR #64 giảm bộ đệm từ 2 xuống 1 gói và phát nhanh hơn khi gói dồn. **Bản đã sửa trễ chưa thử lại trên 2 máy thật**, và chưa có kết quả ghi trong #55 (Phước). Máy khách vẫn trễ ít nhất ping + 1 nhịp, vì chỉ máy chủ chạy engine (không đoán trước nước đi ở máy khách).

## 6. Video demo và demo trực tiếp

Hai thứ khác nhau: **video** là bằng chứng đầy đủ để thầy xem lại sau buổi báo cáo; **demo trực tiếp** là vài phút chạy thật trước mặt thầy, chỉ gồm những gì chắc chắn chạy.

### 6.1. Video demo để thầy hậu kiểm

**Mục đích:** thầy xem lại để kiểm tra **mọi chức năng ghi trong báo cáo đều chạy thật**. Nên video phải bám đúng danh sách chức năng và 5 bài toán ở mục 3, không chỉ là chơi cho vui.

**Định dạng:** 6–8 phút, 1080p, có thuyết minh (hoặc chữ chú thích). Quay bằng Xbox Game Bar (Win + G) hoặc OBS. Mỗi cảnh hiện tiêu đề nhỏ ở góc, ví dụ "Bài 1 — đổi chỗ đầu". Người quay chính: Đức.

| # | Cảnh | Thời lượng | Chứng minh điều gì |
|---|---|---|---|
| 1 | Mở đầu: tên nhóm, đề tài, sơ đồ cấu trúc (mục 2.1) | 0:30 | Cấu trúc hệ thống |
| 2 | Menu → số người, số bot, mức bot → màn chọn chế độ (cỡ bàn, tốc độ, trộn chế độ) | 0:30 | Liên kết menu ↔ engine |
| 3 | Cổ điển: ăn mồi dài ra, nhanh dần, tạm dừng P, bấm nhanh 2 phím không tự cắn | 0:45 | Game loop, hàng đợi phím |
| 4 | **Bài 1:** đi vào ô đuôi không chết; 2 người đâm đầu, đổi chỗ đầu → cả hai chết | 1:00 | Va chạm đồng thời |
| 5 | **Bài 2:** từng chế độ (Không viền, Thư giãn, Cổng, Mọc tường, Mồi độc) rồi trộn 4 chế độ; màn chọn làm mờ chế độ xung đột | 1:30 | Rule cắm và trộn chế độ |
| 6 | **Bài 3:** chơi bàn nhỏ đến gần kín, mồi vẫn sinh đúng; tường không mọc sát đầu | 0:30 | Sinh mồi từ ô trống |
| 7 | **Bài 4:** Vàng, Tia chớp (nhanh, x2), Băng (1 người chậm / 2 người đóng băng), Khiên đỡ đòn, Bóng ma đi xuyên; HUD đếm ngược | 1:00 | Hiệu ứng theo tick |
| 8 | **Bài 5:** 3 bot chạy, bật vẽ đường đi; Greedy tự nhốt, Hamilton lấp kín bàn | 1:00 | Thuật toán AI |
| 9 | Thua → nhập tên sai (ErrorProvider) → tên đúng → bảng điểm cao | 0:30 | Lưu dữ liệu |
| 10 | `dotnet test` chạy, hiện số test qua hết | 0:20 | Kiểm thử |
| 11 | **Bài 6:** LAN trên 2 máy thật (quay trước 6/12, mục 1): tạo phòng, vào phòng, chơi, rút Wi-Fi một máy → báo mất kết nối | 0:45 | LAN |
| 12 | (Nếu boss xong trước 13/12) Đánh boss: đòn báo trước, ăn mồi đạn, thanh máu, thắng | 0:45 | Boss là một rule mới |

**Mẹo quay:**

- Các cảnh khó tái hiện bằng tay (đổi chỗ đầu, bàn gần kín) thì **dựng sẵn bằng seed cố định** hoặc bàn nhỏ, quay nhiều lần lấy lần đẹp nhất.
- Cảnh nào có chức năng chưa xong thì **bỏ khỏi video và khỏi báo cáo**. Không quay thứ dở.
- Quay bản đầu tiên trước 16/12 (cảnh LAN quay trước 6/12) để còn thời gian sửa lỗi phát hiện khi quay; quay lại trong 14/12 – 20/12; bản cuối chốt 21/12 (mục 1).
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
| 4 | **Bài 3 + Bài 4 + Bài 6**: sinh mồi, hiệu ứng theo tick, LAN (4 ý ở bài 6) | Phước | 2:30 |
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

- Mỗi người trả lời được câu hỏi về phần mình **và** về luồng một tick (mục 2.4), vì thầy có thể hỏi bất kỳ ai.
- Câu trả lời nên chỉ được vào code: "ở `GameEngine.Tick`, bước 5…" rồi mở ra cho thầy xem.
- Tập hỏi chéo 22–24/12: người này đọc câu hỏi bên dưới cho người kia trả lời, bấm giờ mỗi câu dưới 1 phút.
- Câu không biết thì nói thật là chưa làm hoặc chưa tìm hiểu, kèm hướng sẽ làm; đừng đoán.

**Cấu trúc**
- *Vì sao rắn không chạy ngay khi mở ván?* → Đầu ván `GameForm` gọi `_engine.Start()` để sinh mồi và boss nhưng chưa bật timer; chờ mọi người chơi bàn phím bấm phím của mình (một người thì Space cũng được) rồi mới `_timer.Start()`. Engine không cần biết gì: chưa tick thì bàn đứng yên.
- *Máy thầy không cài .NET thì chạy thế nào?* → Bản phát hành self-contained: `dotnet publish -r win-x64 --self-contained true -p:PublishSingleFile=true` gói runtime .NET vào chính file exe (nén còn khoảng 50 MB), âm thanh để cạnh exe trong `Resources\Audio\`. Đã thử chạy với PATH không có .NET: tiến trình chỉ nạp exe và DLL của Windows.
- *Máy khách LAN không chạy engine, sao biết lúc nào phát tiếng ăn, tiếng chết?* → So snapshot vừa vẽ với snapshot trước: rắn từ sống thành chết là tiếng chết; điểm tăng là tiếng ăn, mồi cũ nằm đúng ô đầu rắn mới mà không phải mồi thường thì tiếng mồi đặc biệt. Bộ đệm có thể bỏ qua vài snapshot nên đầu rắn có khi đã đi qua ô mồi: điểm vẫn tăng nên vẫn có tiếng ăn. Hàm thuần, test được không cần mạng.
- *Màn 100% và 125% khác nhau thế nào?* → Form trong Designer dùng `AutoScaleMode.Font`: WinForms lấy cỡ chữ đo ở màn hiện tại chia cho cỡ lúc thiết kế. Cỡ chữ không đổi đều hai chiều (8×20 ở 125%, 7×15 ở 100%), nên form thiết kế ở 125% mở ở 100% bị bẹt. `RetroForm` ghi lại tỉ lệ thật qua `ScaleControl` rồi giãn chiều co nhiều hơn, không phải sửa file `.Designer.cs`.
- *Máy khách LAN trễ bao nhiêu, giảm thế nào?* → Trễ = ping + số gói bộ đệm giữ × interval. Bộ đệm (jitter buffer) để rắn đi đều khi mạng Wi-Fi dồn gói. Giữ ít gói thì trễ ít nhưng dễ khựng, nên độ đệm tự chỉnh: khựng thì tăng, êm thì giảm. Gói dồn thì phát nhanh hơn một chút cho kịp (giống video bắt kịp livestream), không bỏ gói.
- *Sao chuyển màn hình lại loé trắng, sửa thế nào?* → Windows hiện cửa sổ trước khi form kịp vẽ, chỗ chưa vẽ là nền trắng. Che cửa sổ bằng `DwmSetWindowAttribute(DWMWA_CLOAK)`, gọi `Update()` cho form và mọi control con để vẽ ngay, rồi bỏ che.
- *Tắt tiếng rồi mở lại game thì sao?* → `GameAudio.Enabled` đọc và ghi qua `UserSettings`, lưu thành `settings.json` cạnh exe như `highscore.json`. Đọc lỗi (file hỏng) hay ghi lỗi (thư mục chỉ đọc) thì bắt đúng loại ngoại lệ `IOException`, `UnauthorizedAccessException`, `JsonException` rồi dùng mặc định: không đáng làm gián đoạn ván.
- *Toàn màn hình làm thế nào khi bố cục tính theo cỡ cố định?* → Không xếp lại bố cục: lưu cỡ, chữ, lề của mọi control, nhân hết theo một tỉ lệ k (lấy min của hai chiều để không méo) rồi dời cả khối vào giữa. Khung neon vẽ bằng `Px` nên chỉ cần `Px` nhân thêm `Zoom`. Tắt thì gán lại đúng giá trị đã lưu.
- *Rắn chết rồi sao ván không dừng ngay?* → Engine có `GameOverDelayMs`: điều kiện hết ván xảy ra thì chốt người thắng, ván chạy thêm 2 giây rồi mới phát `GameOver`, để bàn chơi kịp cho rắn chết nhấp nháy rồi biến mất. Mặc định 0 nên test và LAN không đổi; chỉ `GameForm` bật 2000 ms.
- *Khiên vỡ rồi mà người chơi vẫn đâm tường thì sao?* → Khiên vỡ thì gắn `InvincibleEffect` 2 giây; hiệu ứng này cũng trả `true` ở `OnCollision` (chuỗi trách nhiệm, bài 2) nên rắn đứng yên thay vì chết, và `BossRule` bỏ qua rắn đang bất tử. Hết 2 giây mà vẫn đâm thì chết.
- *Sát thương đạn tính thế nào?* → `BulletDamage × max(1, độ dài / 3)`, tính **lúc bắn** và lưu trong viên đạn, nên rắn ăn thêm trong lúc đạn bay không đổi sát thương viên đó.
- *Vì sao tách Core khỏi giao diện?* → Test được không cần form; AI/LAN dùng lại engine; 4 người làm song song.
- *Thêm một chế độ / một loại mồi mới thì sửa những đâu?* → Chế độ: 1 lớp `IGameRule` + 1 dòng `ModeCatalog`. Mồi: 1 lớp hiệu ứng + 1 nhánh trong `FoodFactory`. Không sửa `GameEngine`.
- *Interface, kế thừa, đa hình ở đâu?* → `IGameRule`, `IController`, `IFoodEffect`, lớp trừu tượng `TimedEffect` với các `override`; `BoardControl : Panel` override `OnPaint`; `HighScoreEntry : IComparable`.
- *Event/delegate ở đâu?* → `ScoreChanged`, `FoodEaten`, `SnakeDied`, `GameOver` (và các event của `BossRule`); `Func<Point,bool>` chặn ô; `Func<IGameRule>` làm factory trong `ModeCatalog`.
- *Các chức năng liên kết với nhau thế nào?* → Mọi lựa chọn gom vào `GameSettings`; mọi luật đi qua cùng một `Tick()`; hiệu ứng và rule cùng nằm trong một chuỗi trách nhiệm nên khiên đỡ được cả va chạm của chế độ Mọc tường.

**Thuật toán**
- *Ô đuôi, đâm đầu, đổi chỗ đầu?* → Bài 1.
- *Hai chế độ mâu thuẫn?* → Bảng xung đột, thứ tự gọi cố định, giao diện làm mờ.
- *Sinh mồi khi bàn gần kín?* → Danh sách ô trống, O(W·H), không treo.
- *Vì sao thời hạn hiệu ứng tính theo tick?* → Tạm dừng, LAN, test đều đúng; đồng hồ thật thì không.
- *Độ phức tạp một tick?* → O(k²·n), sinh mồi O(W·H) ≤ 840 ô.
- *(AI)* BFS O(W·H) mỗi lần; vì sao kiểm tra đường về đuôi; Hamilton dựng thế nào, cần cạnh chẵn, vì sao không thua.
- *Làm sao biết các chức năng trộn với nhau không lỗi?* → Bộ ghép thử: 28 cách trộn chế độ × 1/2/4 rắn × 2 cỡ bàn, kiểm tra bất biến sau mỗi tick (mục 4).

**LAN (Phước trả lời chính, cả nhóm nắm ý)**
- *Hai máy có thể lệch nhau không?* → Không, chỉ máy chủ chạy engine; máy khách chỉ vẽ snapshot nhận được.
- *Sao giao diện không đơ khi chờ mạng?* → Luồng nền đọc socket, hàng đợi có `lock`, Timer lấy ra (producer–consumer chương 8); luồng nền không chạm control.
- *Rút dây mạng thì sao?* → TCP không báo ngay, nên Ping mỗi giây, 5 giây im lặng thì báo mất kết nối và về menu.
- *Gửi gì qua mạng, bao nhiêu?* → JSON một dòng mỗi tick, khoảng 640 byte; có số phiên bản, hai máy khác bản game thì báo lỗi rõ ràng thay vì văng.
- *Sao rắn ở máy khách không giật?* → `SnapshotBuffer`: giữ vài gói rồi phát đều nhịp, độ đệm tự tăng giảm.
- *Vì sao không cho mỗi máy tự chạy engine rồi chỉ gửi phím?* → Chỉ cần lệch một số ngẫu nhiên hay một gói trễ là hai ván tách hẳn; cách đó cần đồng bộ từng tick, khó hơn nhiều.

**Boss (nếu làm xong)**
- *Thêm boss có phải sửa engine không?* → Gần như không. Boss là một `IGameRule` mới: `OnStart` đặt boss, `OnTick` di chuyển và ra đòn, `OnFoodEaten` bắn đạn. Engine chỉ thêm một điểm móc chung `IsObstacle` ("ô này có bị rule chặn không"); đâm boss đi qua đúng đường va chạm cũ nên khiên tự đỡ được, còn mồi, tường, cổng tự tránh ô boss. Đây là ví dụ điểm mở rộng ở mục 2.1 (bài 7).
- *Hai người đánh boss, một người chết thì sao?* → Người kia chơi tiếp. `BossRule` bật điểm móc `IsCooperative`, nên `CheckGameOver` bỏ luật "còn một con sống là thắng": hết ván khi mọi người chơi đều chết (cả đội thua) hoặc khi hạ được boss. Điểm móc có cài đặt mặc định trong interface (`bool IsCooperative => false;`) nên 6 rule cũ không phải sửa.
- *Thông số boss chọn thế nào?* → Bằng mô phỏng chứ không đoán. Chạy 200 ván bằng bot cho mỗi cấu hình. Bot không né cho biết đòn có đáng sợ không; bot biết né (cộng 0,6 giây phản xạ) cho biết đòn có công bằng không. Mô phỏng tìm ra Rơi đá cũ gần như vô hại, vì đá rơi đúng chỗ đầu rắn lúc báo trước mà rắn thì không đứng yên. Sửa thành nhắm trước 0,7: đòn trúng rắn không né gấp khoảng 2,5 lần, bot biết né vẫn thắng 98–100% (bài 7, hàng 7).
- *Bóng ma có đi xuyên boss không?* → Không. Bóng ma xuyên thân và tường, nhưng xuyên boss thì đầu rắn nằm trong boss, đạn và đường đi của boss phải xử lý thêm nhiều trường hợp; nhóm chọn luật đơn giản: boss không đi qua được, chỉ khiên đỡ được.
- *Boss mạnh lên thế nào?* → Dưới một nửa máu (boss có 50 máu, nổi giận khi còn dưới 25) thì nổi giận: đi nhanh gấp 2,55 lần, đạn chỉ còn nửa sát thương, nghỉ giữa hai đòn còn 0,6 giây, báo trước còn 0,8 giây, đá to và nhiều hơn, và đòn **chặn ngay trước mặt** (tính chỗ đầu rắn sẽ tới đúng lúc đòn đánh xuống). Nhưng vẫn luôn báo trước ít nhất 6 bước rắn và luôn chừa lối né, nên khó mà không chết oan. Mô phỏng: bot né với phản xạ 0,6 giây chỉ thắng khoảng một nửa, bot không né gần như luôn thua.
- *Sao báo trước có sàn 6 tick?* → Né cần hai thứ: thời gian để mắt thấy (tính bằng giây) và số bước để rắn đi ra khỏi vùng (tính bằng tick). Ván Chậm 200 ms thì 0,8 giây chỉ có 4 bước, chưa thoát được khối đá 3 × 3; mô phỏng cho thấy ván Chậm lại khó nhất (thắng 12%). Lấy số lớn hơn trong hai cách tính thì tỉ lệ chết mỗi đòn ở mọi tốc độ ngang nhau.
- *Sao boss "nhanh 2,55 lần" mà không đếm tick?* → Ván 150 ms một tick: 0,4 giây làm tròn lên là 3 tick, chia 2,55 thành 2 tick, tức 2,55 lần trên giấy nhưng thực tế chỉ 1,5. Nên boss cộng dồn thời gian đã trôi (nổi giận thì cộng 2,55 lần), đủ 0,4 giây thì đi một ô: trung bình đúng 2,55 lần (test `NoiGian_DiNhanhDung255Lan_KeCaKhiVan150ms`).
- *Máu là số nguyên, nửa sát thương của viên 1 máu là bao nhiêu?* → Cộng dồn phần lẻ theo phần trăm: viên đầu 50 (chưa đủ 100, không trừ máu nhưng vẫn báo trúng để có tiếng), viên sau 100 → trừ 1 máu. Không làm tròn lên (thì nửa sát thương vẫn là 1) hay xuống (thì đạn vô dụng). Máy khách LAN không thấy máu giảm nên lấy "số đạn đang bay giảm" làm dấu hiệu trúng.
- *Trúng đòn thì sao?* → Đầu rắn ở ô đang bị đánh thì chết, khiên đỡ được một đòn. Ban đầu định mất 3 đốt (độ dài là máu), nhóm đổi thành chết cho người chơi nhìn là hiểu: đưa đầu ra khỏi ô đỏ. Chỉ tính đầu vì rắn dài không kịp kéo cả thân ra trong 1,5 giây báo trước.
- *Boss di chuyển thế nào?* → Như logo DVD: đi chéo, đụng cạnh hay tường thì đổi dấu hướng trên trục bị chặn, mỗi lần bật đổi màu. Đạn tự bay về boss nên người chơi chỉ cần lo ăn mồi đạn và né đòn.
- *Làm sao để boss công bằng?* → Đòn luôn báo trước (ô nhấp nháy) và luôn chừa lối né. Thời gian báo trước khai bằng giây và đổi ra tick theo tốc độ hiện tại của ván, nên ván nhanh lên thì người chơi vẫn có đủ thời gian thật để né.
- *Vì sao tách đòn ra `IBossAttack`?* → Đòn chỉ trả lời "đánh ô nào", còn báo trước, gây sát thương, hồi chiêu do `BossRule` lo chung. Thêm đòn mới là thêm một lớp nhỏ, test riêng được (ô trong bàn, luôn còn ô an toàn), và hai người làm song song không đụng file nhau.

**WinForms**
- *Vì sao không nháy?* → `DoubleBuffered` trên lớp kế thừa `Panel`, vẽ trong `OnPaint`, không dùng `CreateGraphics()`.
- *Vì sao `ProcessCmdKey`?* → Phím mũi tên không tới `KeyDown` khi control khác có focus.
- *Timer có cần đồng bộ luồng không?* → Không, chạy trên luồng UI. Chỉ LAN mới cần luồng nền + `lock`.
- *Đóng form có rò tài nguyên?* → `OnFormClosed` dừng, `Dispose` Timer, hủy đăng ký event; GDI bọc `using`.
- *Đổi giao diện cả game có phải sửa từng form không?* → Không. Mọi form kế thừa `RetroForm`; `RetroForm` ghi đè `OnLoad` để tô cả cây control một lần. Đây là kế thừa + đa hình (ghi đè phương thức ảo của `Form`). Muốn đổi màu cả game chỉ sửa hằng số trong `RetroTheme`.
- *Sao không chỉnh màu trong Designer?* → Mỗi form một người sửa Designer; chỉnh màu ở đó thì 4 người phải sửa 10 form và dễ lệch màu nhau. Tô lúc chạy thì một chỗ, không xung đột file.
- *Viền ô chọn, thanh tiêu đề do Windows vẽ, đổi kiểu gì?* → Ô chọn: lớp con `NativeWindow` nhận thông điệp `WM_PAINT` của ô chọn, để Windows vẽ xong rồi vẽ đè viền. Thanh tiêu đề: gọi hàm `DwmSetWindowAttribute` của Windows qua `DllImport`; Windows cũ không hỗ trợ thì hàm trả mã lỗi, giao diện vẫn chạy.
- *Quầng sáng trên bàn chơi làm thế nào, có chậm không?* → GDI+ không làm mờ được, nên vẽ 3 hình chữ nhật trong suốt to dần, mờ dần dưới mỗi ô. Bàn lớn nhất 35 × 24 ô, mỗi khung hình vài trăm ô, vẫn nhẹ; `DoubleBuffered` nên không nháy.
- *Control Windows tự vẽ (thanh tiến trình) thì đổi kiểu sao?* → Lớp `NativeWindow` gắn vào handle của control, ghi đè `WndProc`: gặp `WM_PAINT` thì tự vẽ thay Windows. Đây là cách WinForms cho "chen" vào vòng thông điệp của một cửa sổ có sẵn mà không cần kế thừa control.
- *Tiếng bíp lấy từ đâu?* → Tự sinh: ghi phần đầu WAV (RIFF, fmt, data) rồi các byte mẫu sóng vuông vào `MemoryStream`, đưa cho `SoundPlayer`. Không có file âm thanh nào.
- *Sao font gán cho control phải tạo mới, không dùng chung?* → Đã gặp lỗi: `GameForm`, `LanGameForm` lúc đóng gọi `Font.Dispose()` cho nhãn điểm. Nhãn đó đang dùng font chung của `RetroFonts.Get`, nên font chung bị huỷ, ván sau mở form khác gán lại font đó thì báo "Parameter is not valid". Sửa: `RetroFonts.Create` tạo font riêng cho từng control; font chung chỉ để vẽ chữ. Bài học: ai tạo đối tượng `IDisposable` thì người đó huỷ, không đưa đối tượng dùng chung cho chỗ có thể huỷ nó.
- *Font không cài trên máy chấm thì sao?* → Font nhúng trong exe, nạp từ bộ nhớ lúc chạy (cho cả GDI và GDI+); nạp lỗi thì dùng Segoe UI, game vẫn chạy.
- *Tiêu đề phát sáng làm thế nào?* → Chữ thành `GraphicsPath`, tô viền path nhiều lớp mờ dần, `Timer` đổi độ sáng theo hình sin. Nút vẫn là `Button` chuẩn, chỉ vẽ đè ở sự kiện `Paint`, nên code bấm nút của các bạn không đổi.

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
| 30/11/2026 | PR #32 (`ModeSelectForm`, vẽ đường đi bot), PR #34 (LAN: sảnh, phiên, `SnapshotBuffer`); ghép thử mọi tổ hợp (`CombinationTests`) và chạy thử giao diện ván trộn chế độ + 2 người + 2 bot; nhóm chốt giữ LAN, làm boss bản tối thiểu, ngừng tính năng 13/12 | Mục 1 quyết định và mốc mới; mục 2 vẽ lại sơ đồ tầng (AI, Network), thêm sơ đồ lớp chính 2.3; bài 4 viết theo code đã merge; bài 6 LAN; mục 4 ghép thử; mục 5 lỗi giao diện và LAN; mục 6.1 cảnh LAN, boss; mục 8 câu hỏi LAN, boss |
| 30/11/2026 | Phần 1 của #37: `Core/Bosses/` (`Boss`, `BossRule` máy trạng thái, `IBossAttack`), `GameMode.Boss` xung đột Thư giãn | Mục 2.1 điểm mở rộng `IBossAttack`, 7 chế độ; 2.2 thư mục `Core/Bosses/`; mục 4 máy trạng thái boss, ghép thử 52 cách; mục 8 câu hỏi boss |
| 2/12/2026 | Mồi đạn (#37 phần 2): `FoodType.Bullet`, `Bullet`, đạn bay trong `BossRule`; `HamiltonBot` nhường BFS khi có boss; ghép thử báo rắn nằm trên tường (hết bóng ma rồi bị đóng băng), sửa cách miễn trong test | Mục 2.2; mục 4 mồi đạn, ghép thử (miễn theo số bước, bất biến của boss) |
| 3/12/2026 | Trúng đòn boss (#37 phần 2): chốt đứng trong ô bị đánh thì chết (không mất 3 đốt), khiên che hết một đòn, sự kiện `SnakeHit`; phát hiện khiên vỡ khi qua mép bàn ở Không viền | Mục 4 trúng đòn; mục 5 lỗi khiên; mục 8 câu hỏi trúng đòn |
| 3/12/2026 | Chơi thử bản boss (nhánh thử, có đòn và phần vẽ tạm), nhóm chốt thêm: chỉ đầu rắn tính trúng đòn, đạn tự bay về boss, boss đi chéo bật tường đổi màu kiểu logo DVD | Mục 4 mồi đạn, di chuyển, trúng đòn; mục 8 câu hỏi boss |
| 4/12/2026 | Hết phần 2 của #37: đâm boss (điểm móc `IsObstacle`, va chạm `RuleObstacle`, khiên đỡ, bóng ma không xuyên), mồi/tường/cổng không sinh vào ô boss, nổi giận dưới nửa máu, snapshot phiên bản 3 có boss | Mục 2.1, 2.3, 2.4 điểm móc thứ 5; bài 2; bài 6 snapshot v3; **bài 7 boss**; mục 4 boss, ghép thử; mục 5 bot chưa tránh boss; mục 8 câu hỏi boss |
| 7/12/2026 | Sự kiện `GameEngine.SnakeDied` (phát trong `KillSnake`), cho âm thanh rắn chết của Đức (#39); hết ván thì `GameForm`, `LanGameForm` dừng 2 giây (timer một lần, không `Thread.Sleep`) rồi mới hiện màn kết quả | Mục 2.1, 2.3 event; mục 4 sự kiện rắn chết; mục 8 câu event |
| 7/12/2026 | Giao diện retro theo bản thiết kế web (nền đen, xanh neon): `RetroForm`, `RetroTheme`, mọi form kế thừa `RetroForm`; chưa đổi bàn chơi | Mục 2.2 thêm dòng; mục 4 giao diện retro; mục 5 phần chưa làm; mục 8 câu hỏi WinForms |
| 8/12/2026 | Giao diện retro bản đủ hiệu ứng: font Chakra Petch nhúng, nút pixel tự vẽ, tiêu đề phát sáng nhấp nháy, khung pixel, vạch quét, khung phụ, bố cục từng màn như bản thiết kế (`RetroPainter`, `RetroLayout`, `RetroFonts`); lỗi `ListView` với font nạp từ bộ nhớ | Mục 2.2; mục 4 giao diện retro (chia ý nhỏ); mục 5 phần chưa làm; mục 8 câu hỏi font, phát sáng |
| 8/12/2026 | Sau khi #51 merge: boss, đạn, ô cảnh báo, mồi đạn sang tông neon; thanh máu boss tự vẽ (`RetroBar`, `NativeWindow` + `WM_PAINT`); màn "Hạ được Boss!" màu vàng | Mục 4 bàn chơi neon, thanh máu; mục 5; mục 8 câu `NativeWindow` |
| 8/12/2026 | Phần đầu #53: bàn chơi neon (`BoardPalette`, quầng sáng, rắn pixel, 4 màu rắn), sảnh LAN hai cột, tiếng bíp sóng vuông tự sinh khi bấm nút (`RetroSound`) | Mục 2.2; mục 4 ba ý mới trong giao diện retro; mục 5 sửa phần còn thiếu; mục 8 câu quầng sáng, tiếng bíp |
| 9/12/2026 | Merge vẽ boss (#51) và âm thanh (#52) của Đức. Sửa thêm trong #52: copy `boss-enraged.wav` ra thư mục build, bot thắng thì phát âm thua, bấm bỏ qua lúc chờ vẫn có âm thua | Mục 4 âm thanh; mục 5 âm một kênh, gạch lỗi màu đầu rắn |
| 9/12/2026 | Merge "Xem máy chơi" của Doanh (#49): chỉ bot, `+`/`-` đổi tốc độ khi xem; mọi rắn người chết thì hết ván (`GameEngine.AllHumansDead`); BFS né boss và ưu tiên mồi đạn. Trước khi merge: gỡ conflict `GameForm.cs` với #51, #52; đưa `MainMenuForm.Designer.cs` về tỉ lệ 100% (Designer mở trên màn hình 125% đã nhân mọi kích thước lên 1,25) | Mục 5 gạch 3 hạn chế (Xem máy chơi, người chết hết, bot né boss) |
| 9/12/2026 | Gộp main vào giao diện retro (#57): menu thêm nút "Xem máy chơi" của Doanh vào cột nút retro, ô Số người chơi lên trên ô Số lượng bot như #49, cỡ thiết kế menu 902 × 550 theo Designer mới; tiếng bíp tắt theo phím M (`GameAudio.Enabled`) | Mục 5 bỏ ý tiếng bíp chưa theo phím M |
| 9/12/2026 | Sửa lỗi "Parameter is not valid" khi mở ván thứ hai: form đóng ván huỷ font chung của giao diện retro; thêm `RetroFonts.Create` (font riêng cho control) | Mục 8 câu font riêng |
| 9/12/2026 | Boss chơi chung (#53 phần 4): điểm móc thứ 6 `IGameRule.IsCooperative`, `CheckGameOver` không hết ván khi còn đồng đội sống; màn kết quả nhiều người báo "Boss thắng, cả đội thua" / "Đội thắng, Người X hạ boss"; màn Xem máy chơi cũng báo hạ boss | Mục 2.1 bảng, bài 2 điểm móc; bài 7 hàng 6, bằng chứng; mục 8 câu boss chơi chung |
| 9/12/2026 | Chỉnh độ khó boss (#53): chương trình mô phỏng ván boss bằng bot (200 ván mỗi cấu hình); Rơi đá nhắm trước `Lead` = 0,7; các thông số khác giữ nguyên, có số liệu | Bài 7 hàng 7 và bảng mô phỏng; mục 8 câu chọn thông số |
| 9/12/2026 | Boss nổi giận mạnh hơn: đi nhanh 1,7 lần (cộng dồn thời gian), nghỉ chia 2, Rơi đá 5 khối 3 × 3 có khối chặn trước mặt, Quét hai hàng và đường cắt trước mặt; đòn nổi giận tối đa 1/3 bàn; mô phỏng phản xạ bằng "mắt chậm" | Bài 7 hàng 5 và bảng nổi giận; mục 8 hai câu boss |
| 9/12/2026 | Boss máu 20, nghỉ 1,5 giây; nổi giận nghỉ 0,6 giây, báo trước 0,8 giây với sàn 6 tick (`MinWarningTicks`). Màn chọn chế độ thêm ô **Số mồi** 1/3/5/7/10 (`GameSettings.AllowedFoodCounts`, ô chọn tạo bằng code trong `ModeSelectForm.cs`) | Bài 7 hàng 5, bảng máu 20; mục 8 hai câu boss |
| 10/12/2026 | Số mồi đạn theo số mồi đã chọn (`BossRule.BulletFoodCount`): chọn 10 mồi thì có 10 mồi đạn; mô phỏng cho thấy số mồi thành nút chỉnh độ khó của chế độ boss | Bài 7, bảng số mồi |
| 10/12/2026 | Hộp khuyến nghị cỡ bản đồ (chọn Đánh boss mà không phải cỡ Lớn) đổi từ `MessageBox` của Windows sang `RetroMessageBox`: hộp thoại retro dùng chung, tạo bằng code, khung neon vàng, tiêu đề phát sáng, nút "Giữ cỡ …" / "Đổi sang Lớn" (Enter đổi, Esc giữ) | Mục giao diện retro |
| 10/12/2026 | Đầu ván chờ sẵn sàng: bàn chơi, mồi, boss hiện sẵn nhưng chưa chạy; một người nhấn Space hoặc phím di chuyển, hai người chung máy mỗi người nhấn phím di chuyển của mình, bàn hiện "SẴN SÀNG 1/2", đủ 2/2 mới chạy. Xem bot thì chạy luôn. LAN giữ nút Sẵn sàng ở sảnh và đếm ngược 3 giây như cũ | Mục giao diện, câu hỏi vấn đáp |
| 10/12/2026 | Khiên vỡ (đâm tường, thân, boss, trúng đòn boss) thì rắn được `InvincibleEffect` 2 giây, vẽ nhấp nháy: tránh cảnh khiên vừa vỡ mà tick sau vẫn đâm tiếp và chết | Bảng hiệu ứng mồi |
| 10/12/2026 | Sát thương đạn theo độ dài rắn: cứ 3 đốt thêm 1 (dài 3–5 bắn 1, 6–8 bắn 2, 9–11 bắn 3…), tính lúc bắn (`BossRule.DamageFor`, `LengthPerDamage`) | Bài 7 |
| 10/12/2026 | Rắn chết không làm bàn đứng hình nữa: rắn chết nhấp nháy xám 2 giây rồi biến mất (`BoardControl.DeathBlinkMs`); rắn cuối chết thì ván vẫn chạy thêm 2 giây (`GameEngine.GameOverDelayMs`, người thắng chốt ngay lúc đó) rồi mới hiện màn kết quả. Hai người: một rắn chết thì rắn đó nhấp nháy rồi biến mất, người kia chơi tiếp | Câu hỏi vấn đáp |
| 10/12/2026 | Giới hạn số mồi đạn: nửa số mồi đã chọn (làm tròn lên), từ 1 tới 3 (`BossRule.BulletFoodTarget`, `MaxBulletFood`); chọn 10 mồi chỉ còn 3 mồi đạn thay vì 10 | Bài 7, sau bảng số mồi |
| 10/12/2026 | Máu boss 20 → 50 (thử 30 trước, vẫn nhanh), vì đạn giờ mạnh lên theo độ dài rắn nên 20 máu hết quá nhanh; nổi giận khi còn dưới 25 máu. Chưa chạy lại mô phỏng | Bài 7, câu hỏi vấn đáp |
| 10/12/2026 | Toàn màn hình bằng F11 cho menu, chọn chế độ, bàn chơi, kết quả, điểm cao, hướng dẫn, sảnh LAN; màn cố định phóng đều rồi đặt giữa, tắt thì trả về y nguyên | Mục giao diện retro, câu hỏi vấn đáp |
| 11/12/2026 | Hết ván thì bàn hiện chữ phát sáng "GAME OVER" (đỏ) hoặc "HẠ ĐƯỢC BOSS!" (vàng) trong 1,5 giây (hạ boss 2 giây) trước màn kết quả; hai người đối kháng thì ghi rắn nào thắng; Enter để xem ngay. Dùng chung chữ phủ bàn với màn chờ đầu ván (`BoardControl.OverlayTitle`) | Mục giao diện retro |
| 11/12/2026 | Phím M nhớ lựa chọn sau khi tắt game: `UserSettings` lưu `settings.json` cạnh exe (cùng chỗ `highscore.json`); file hỏng hoặc không ghi được thì dùng mặc định, không báo lỗi | Câu hỏi vấn đáp |
| 11/12/2026 | Bản phát hành self-contained win-x64 một file (`phat-hanh.ps1`, lệnh ghi ở mục 6 `HUONG_DAN.md`): exe 52 MB có sẵn .NET 10 bên trong + `Resources\Audio\`; zip 45 MB. Thử chạy với PATH không có .NET: mở được menu, không nạp gì từ `C:\Program Files\dotnet` | Mục bản phát hành, câu hỏi vấn đáp |
| 11/12/2026 | Ván LAN giống ván thường: đếm ngược 3-2-1 bằng chữ phủ bàn (kèm "Bạn là rắn N"), rắn chết nhấp nháy 2 giây (máy chủ đặt `GameOverDelayMs`), chữ "BẠN THẮNG!" / "GAME OVER" khi hết ván, có âm thanh, phím M. Máy khách không có sự kiện engine nên lấy tiếng bằng cách so hai snapshot liên tiếp (`LanGameForm.SoundsBetween`, 5 test). Phước đồng ý qua Đạt | Mục LAN, câu hỏi vấn đáp |
| 11/12/2026 | Thử màn hình 100% (chạy ở 96 DPI): màn "HẠ ĐƯỢC BOSS!" bị dòng tên đè lên số điểm, mọi form bẹt theo chiều dọc. Nguyên nhân: `AutoScaleMode.Font` đo chữ Segoe UI 9 (125%: 8×20, 100%: 7×15) nên ngang co 0,875 mà dọc co 0,75. Sửa ở `RetroForm.EvenOutAutoScale`: nhớ tỉ lệ qua `ScaleControl`, lệch thì giãn chiều dọc cho bằng; ở 125% không đổi gì | Mục giao diện, câu hỏi vấn đáp |
| 11/12/2026 | Máy khách LAN trễ: bộ đệm snapshot luôn giữ 2 gói (khoảng 0,3 giây ở tốc độ Bình thường) cộng ping. Đổi: bắt đầu 1 gói, êm 5 giây thì hạ (trước 10 giây); gói dồn thì phát nhanh hơn (mỗi gói 3/4 interval) để đuổi kịp thay vì bỏ gói (rắn không nhảy ô), chỉ bỏ khi dồn quá 5 gói. 2 test mới | Mục LAN, câu hỏi vấn đáp |
| 11/12/2026 | Sảnh LAN chọn chế độ bằng màn chọn chế độ của chơi đơn (mọi chế độ, cỡ bàn, tốc độ, số mồi); ván LAN đánh boss chơi chung: HUD có máu boss, tiếng boss ở hai máy, cùng "HẠ ĐƯỢC BOSS!" hoặc "GAME OVER" | Mục LAN |
| 11/12/2026 | Chuyển form không còn loé trắng: `RetroForm.SetVisibleCore` che cửa sổ bằng DWM cloak, ép vẽ xong cả cây control rồi mới bỏ che. Đo bằng chụp màn hình ngay khi hiện: trước 92–97% điểm ảnh trắng, sau dưới 4% | Mục giao diện, câu hỏi vấn đáp |
| 13/12/2026 | Khiên vỡ khi qua mép bàn ở Không viền: chuỗi trách nhiệm hỏi hiệu ứng (khiên) trước rule, mà đi xuyên cạnh vốn không phải va chạm. Thêm điểm móc `IGameRule.WrapEdge`: engine hỏi rule trước khi coi là va chạm tường; rule đầu tiên trả lời quyết định (Cổ điển trả lại ô ngoài bàn = cạnh là tường, nên thứ tự rule vẫn có nghĩa). 3 test `WrapEdgeTests` | Bài 2 (điểm móc thứ 7), câu hỏi vấn đáp |
| 13/12/2026 | Ô tốc độ ở màn chọn chế độ cắt "Nhanh" thành "Nha...": bề rộng cố định theo thiết kế, font retro đậm rộng hơn. `RetroLayout` đo chữ dài nhất bằng `TextRenderer.MeasureText` cộng nút mũi tên và lề, không lấn sang nhãn. Chụp lại ở 100% và 125% | Mục giao diện |
| 13/12/2026 | Nhạc nền 4 bài (menu, ván thường, boss, boss nổi giận) bằng MCI `winmm.dll` qua P/Invoke, chạy song song với `SoundPlayer`. Tạm dừng thì nhạc dừng tại chỗ, rắn chết chốt kết quả thì tắt; nổi giận đổi bài ở đúng vị trí đang phát. Thử thật bằng chương trình nhỏ gọi MCI: menu không quay về đầu khi qua màn khác, đổi bài ở 2,5 s, tạm dừng giữ 2,74 s, bài 13 s lặp lại. 7 test `GameMusicTests` | Mục kỹ thuật âm thanh, kiến thức ngoài slide, câu hỏi vấn đáp |
| 13/12/2026 | Boss nổi giận khó hơn theo yêu cầu: đi nhanh 2,55 lần (trước 1,7, tăng thêm 1,5 lần), đạn chỉ còn nửa sát thương (`EnragedBulletDamagePercent` = 50, phần lẻ cộng dồn). Máy khách LAN tính tiếng trúng cả khi số đạn giảm mà máu chưa giảm. 3 test `BossEnragedDamageTests`, 1 test tiếng LAN | Bài 7 hàng 5, câu hỏi vấn đáp |
| 13/12/2026 | Bỏ hết `MessageBox` trắng của Windows: lưu điểm (thành công / đã lưu / thất bại), mất kết nối LAN, hết ván xem máy chơi đều dùng `RetroMessageBox` (khung neon xanh, vàng hoặc đỏ theo loại tin) | Mục giao diện |
| 13/12/2026 | Chốt game: tag `v1.0` trên `main` (d456e3f). Đóng issue tuần 7 (#54–#56), chuyển sang chuẩn bị báo cáo, slide, video. Ghi nguồn 4 bài nhạc OpenGameArt; bài ván thường CC-BY 3.0 phải ghi tên 3xBlast | Phụ lục nguồn âm thanh |
| 13/12/2026 | Thầy nhắn danh sách nộp: source `.zip`, báo cáo `.docx` + `.pdf`, slide, readme (giới thiệu nhóm, thông tin đồ án, cài đặt, link GitHub), video hậu kiểm; vẫn báo cáo và demo trực tiếp | Mục 0.1 |
| 13/12/2026 | Viết lại README theo yêu cầu readme của thầy: link GitHub và tag `v1.0`, bảng thông tin đồ án, thành viên lên đầu, cài đặt cho người chơi (bản zip, cảnh báo SmartScreen) tách khỏi chạy từ mã nguồn; bỏ phần hạn nội bộ và lời nhắc thành viên mới | Mục 0.1 (file readme) |
| 13/12/2026 | Bản nháp cuốn báo cáo: `docs/bao-cao/BaoCao_IT008_RanSanMoi.docx` + `.pdf` (44 trang, 9 chương theo dàn ở mục 0.1, 9 sơ đồ vẽ lại từ mục 2–3, 17 ảnh chụp từ bản v1.0). Đối chiếu code: không dùng MDI, `Region`, `RotateTransform` như dự kiến ở `Y_TUONG.md` 11.1 nên chương 8 ghi đúng chỗ thật dùng; số test 536 ca. Chương trình sinh lại hình và file ở `docs/bao-cao/cong-cu/` | Mục 0.1 (cuốn báo cáo) |
| 13/12/2026 | Nội dung slide: `docs/bao-cao/NOI_DUNG_SLIDE.md`. Thầy dặn **chỉ 6–10 slide, nêu cái tốt nhất**, nên còn 9 slide (khoảng 9 phút nói + 3 phút demo): bìa, sản phẩm, cấu trúc hệ thống, bài 1 va chạm, bài 2 trộn chế độ, bài 5 AI (điểm nhấn), bài 6 LAN, kiểm thử và mô phỏng, demo. Luồng tick, sinh mồi, hiệu ứng, giao diện, hạn chế bỏ khỏi slide nhưng vẫn chuẩn bị cho vấn đáp; dàn ý 17 phút ở mục 7 không còn dùng | Mục 0.1 (slide), mục 7 |
| 13/12/2026 | Bản Word của nội dung slide: `docs/bao-cao/NoiDungSlide_IT008_RanSanMoi.docx` + `.pdf` (11 trang, mỗi slide một trang kèm ảnh thu nhỏ), sinh từ `NOI_DUNG_SLIDE.md` bằng `cong-cu/slide_doc.py`; sửa file .md rồi chạy lại script là có bản mới | Mục 0.1 (slide) |
| 15/12/2026 | File slide thuyết trình: `docs/bao-cao/Slide_IT008_RanSanMoi.pptx` + `.pdf` (9 slide, có lời nói trong ghi chú người nói), theo `NOI_DUNG_SLIDE.md`. Theme lấy màu và font của game, font Chakra Petch có nhúng trong file nhưng mở thử ở máy chưa cài font thì tiêu đề vẫn ra Arial, nên máy trình chiếu phải cài hai file .ttf trong `game/SnakeGame/Assets/Fonts` trước; sơ đồ vẽ bằng shape nên sửa được trong PowerPoint. Sinh bằng `cong-cu/slide_pptx.py` rồi `cong-cu/slide_finish.py`. Số test ghi đúng kết quả chạy lại: 536 ca, 535 qua, 1 bỏ qua có chủ ý | Mục 0.1 (slide) |
| 15/12/2026 | Hai tài liệu code cho vấn đáp: `docs/bao-cao/CODE_SLIDE.md` (code trích kèm số dòng và giải thích cho slide 3–8, bản Word 23 trang) và `docs/bao-cao/GIAI_THICH_CODE.md` (giải thích từng file của 86 file, câu hỏi vấn đáp mỗi phần, bản Word 122 trang). Đối chiếu tự động 138 đoạn trích với file thật. Phụ lục ghi các chú thích lệch code: HelpForm.resx cũ, màn kết quả nhiều người chỉ hiện 2 người, ghi chú này còn "êm 10 giây" (code 5 giây) và máu boss 20 (code 50) | Mục 0.1, mục 8 |
| 15/12/2026 | Sửa theo phụ lục của tài liệu giải thích code: màn Hướng dẫn viết lại đủ 7 chế độ, 5 mồi đặc biệt, phím M/V/F11/+/-, bot, LAN, cỡ bàn đúng 26 × 17 (`HelpForm.resx`); màn kết quả nhiều người hiện đủ 3–4 rắn, gọi "Rắn N" khi có hơn 2 rắn, lưới 2 × 2 (`MultiplayerGameOverForm.cs`, `RetroLayout.cs`); ghi chú: bộ đệm LAN êm 5 giây (trước ghi 10), máu boss hiện là 50 | Mục 4 bài 6, bài 7 |
| 19/12/2026 | Nhóm chọn giữ tên tag `v1.0` nhưng dời sang bản mới (trước trỏ d456e3f, bản chốt game 13/12): gồm màn Hướng dẫn đầy đủ, màn kết quả 3–4 rắn, báo cáo, slide, tài liệu code. Sửa số liệu theo bản nộp: slide 2 và báo cáo ghi 47 PR, 315 commit; báo cáo ghi ngừng thêm tính năng 13/12, gắn tag bản nộp 19/12. Bộ nộp (zip mã nguồn từ tag, bản phát hành, báo cáo, slide, README) dựng ở `publish/nop-bai/`, chưa có video và PDF báo cáo | Mục 1, chương 6 |
| 19/12/2026 | Trang sơ đồ lớp `docs/bao-cao/SoDoLop_IT008_RanSanMoi.html` (mở bằng trình duyệt, không cần mạng): 116 kiểu, quan hệ kế thừa, cài đặt interface, chứa, tạo (`new`), dùng, lớp lồng; bấm một lớp để xem trường, thuộc tính, hàm kèm chú thích và code có số dòng; tìm theo tên hàm. Dựng lại bằng `python docs/bao-cao/cong-cu/so_do_lop.py game/SnakeGame docs/bao-cao/SoDoLop_IT008_RanSanMoi.html` khi code đổi. Quan hệ suy ra tự động từ chữ trong code nên mục "Dùng" có thể thừa vài cạnh khi tên thuộc tính trùng tên lớp | Vấn đáp: mở trang này để chỉ cấu trúc hệ thống |
| 19/12/2026 | Trang sơ đồ lớp thêm chế độ **Hoạt hình giải thích** (nút vàng trên thanh đầu trang): 8 bài, 66 bước, đi theo đúng đường chạy của code. Mỗi bước sáng lớp đang chạy trên sơ đồ, vẽ mũi tên lời gọi từ lớp trước, hiện code thật của hàm với các dòng liên quan tô vàng, kèm khung mô phỏng bàn chơi. Các bài: khởi động (Main → menu → ModeSelect → GameForm → Start → Timer → kết quả), một tick của `GameEngine.Tick` qua 7 bước, bàn phím và `IController`, ba bot (mô phỏng chạy bằng bản dịch sang JS đúng luật Greedy, BFS kiểm tra đường về đuôi, Hamilton đi tắt), mồi và hiệu ứng, chế độ chơi `IGameRule`, boss, LAN. Code bài học nằm ở `docs/bao-cao/cong-cu/so_do_lop_hoat_hinh.js` (lõi vẽ, mô phỏng) và `so_do_lop_bai_hoc.js` (nội dung bài); `so_do_lop.py` chèn cả hai vào trang khi dựng. Mỗi bước trỏ tới lớp, hàm và dòng code theo tên, đã kiểm tra tự động là khớp code hiện tại; code đổi thì dựng lại trang và kiểm lại | Tự học trước vấn đáp; demo giải thích thuật toán bot và vòng tick |
| 20/12/2026 | Kịch bản thuyết trình `docs/bao-cao/KICH_BAN_THUYET_TRINH.md` (và bản Word; chỉ để trên máy, không đưa lên GitHub): lời nói từng slide, câu chuyển người, Đức ngồi máy bấm slide và demo, kịch bản demo 6 bước, phân vai vấn đáp. Thêm thông số kỹ thuật đo thật trên Ryzen 7 7435HS, bản Release: một tick 0,04–0,46 ms kể cả bot (nặng nhất bàn Lớn, 4 bot BFS, có boss); vẽ một khung 13–15 ms ở cửa sổ thường, 27 ms ở Full HD; gói `GameSnapshot` khoảng 3 KB mỗi tick. Game không có FPS cố định: mỗi tick vẽ một khung, nên khung/giây bằng tick/giây (6,7 ở mặc định 150 ms, tối đa 50 ở 20 ms) | Vấn đáp: câu hỏi FPS, hiệu năng, mạng |
| 20/12/2026 | Kịch bản quay video hậu kiểm `docs/bao-cao/KICH_BAN_VIDEO_DEMO.md` (chỉ để trên máy, không đưa lên GitHub), viết lại theo bản v1.0 thay cho bảng cảnh ở mục 6.1: 11 cảnh khoảng 8 phút theo thứ tự slide (menu, lối chơi, trộn chế độ, mồi đặc biệt, va chạm nhiều rắn, AI ba mức, boss, LAN, cấu trúc và `dotnet test`). Quay từng cảnh không lời bằng Snipping Tool (Win + Shift + R), ghép và thu thuyết minh trong Clipchamp; quay trên `publish/RanSanMoi-win-x64` (bản nộp) | Mục 6.1, phụ lục link video |
| 21/12/2026 | Có video demo hậu kiểm trên Google Drive (https://drive.google.com/file/d/1hK_4yIzpY5lUZRJ1ZbcgykFgTpcMrJhp/view?usp=sharing). Thêm link vào README, phụ lục B của báo cáo (xuất lại PDF báo cáo) và slide 9: mã QR thứ hai mở video, đặt cạnh mã QR repo | Mục 6.1, phụ lục |
| 21/12/2026 | Phân công tài liệu nộp: Đạt và Phước soạn slide thuyết trình, Doanh và Đức soạn file báo cáo. Sửa bảng thành viên trong README và bảng Phân công thành viên trong báo cáo và `baocao.py` (bỏ "ghép báo cáo" ở Đạt), xuất lại PDF báo cáo | Mục 0.1 |
