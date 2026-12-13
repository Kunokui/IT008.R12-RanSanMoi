# Ý tưởng mở rộng — Game Rắn Săn Mồi

> Bản nháp định hướng cho đồ án IT008 (C# WinForms, .NET 10). Nhóm 4 người, hạn nộp và buổi báo cáo **25/12/2026**; nhóm vẫn giữ hạn nội bộ xong sản phẩm **13/12** để có thời gian chỉnh (khoảng 7 tuần, tính từ 26/10; lịch đã xếp lại ngày 9/11 và 28/11, xem mục 9). Các câu hỏi đã chốt và còn mở nằm ở phần [Câu hỏi nhóm cần trả lời](#10-câu-hỏi-nhóm-cần-trả-lời). Kiến thức môn học áp dụng vào đâu xem [mục 11](#11-đối-chiếu-với-kiến-thức-môn-học).

## 1. Mục tiêu đồ án

Môn IT008 (Lập trình trực quan) thường chấm ba thứ:

- **Giao diện:** có thao tác chuột/bàn phím, có hiệu ứng.
- **Logic đúng, chơi mượt.**
- **Một điểm nhấn kỹ thuật:** AI, chơi qua mạng, hoặc lưu dữ liệu.

Rắn săn mồi là đề tài quen thuộc, nên bản "rắn ăn mồi, đụng tường thì thua" chỉ đủ điểm nền. Nhóm chọn hướng **nhiều chế độ chơi**:

- Các **chế độ biến thể** lấy cảm hứng từ game Snake của Google (mục 4.1).
- **Hai người chơi, đấu với máy, chơi qua LAN** (mục 4.3).
- **Mồi thường và mồi đặc biệt** có chức năng (mục 5).
- Chế độ **đánh boss** (mục 4.2): **bổ sung nếu còn thời gian**.

**Nguyên tắc:** làm ra **game cơ bản chơi được trước** (mục 9), rồi mới thêm dần các phần mở rộng. Kiến trúc ở mục 3 được thiết kế để mỗi chế độ, mỗi loại mồi, mỗi boss là **một lớp riêng**, nhờ đó 4 người làm song song được và có thể cắt bớt mà không ảnh hưởng phần còn lại.

## 2. Luật chơi chung

| Hạng mục | Đã chốt / đề xuất |
|---|---|
| Bản đồ | Lưới 3 cỡ: nhỏ (15×10), vừa (25×17), lớn (35×24). Chế độ boss dùng cỡ lớn |
| Tường | Tuỳ chế độ: *Cổ điển* đụng tường là thua, *Không viền* đi xuyên sang cạnh đối diện |
| Tốc độ | 3 mức (chậm / vừa / nhanh) chọn ở menu, giống Google Snake |
| Số mồi cùng lúc | Chọn 1, 3 hoặc 5 mồi trên bàn |
| Mồi | Mồi thường và mồi đặc biệt có chức năng (mục 5) |
| Thua | Đụng thân mình, thân rắn khác, tường, chướng ngại, đòn của boss (trừ khi có khiên) |
| Điều khiển | Người 1: phím mũi tên. Người 2: WASD. Tạm dừng: P, bắn (chế độ boss): Space, thoát: Esc |

👉 **Đề xuất:** gom các lựa chọn trên vào lớp `GameSettings` (cỡ bản đồ, tốc độ, số mồi, danh sách chế độ đang bật, màu rắn). Màn hình chọn chế độ chỉ việc tạo `GameSettings` rồi truyền cho `GameEngine`.

## 3. Kiến trúc (quan trọng khi làm nhóm)

Vì có 2 người chơi, AI và LAN, **`GameEngine` phải hỗ trợ nhiều rắn ngay từ đầu**. Sửa từ một rắn sang nhiều rắn về sau rất tốn công.

```
Core/        (không phụ thuộc WinForms)
  Point, Direction, Grid
  Snake                             ← danh sách đốt, di chuyển, mọc dài, các hiệu ứng đang có
  GameEngine                        ← nhiều rắn; một bước Tick(): đọc lệnh → di chuyển đồng thời
                                       → va chạm → ăn mồi → hiệu ứng → gọi các rule
  GameState                         ← máy trạng thái: Menu → Đang chơi → Tạm dừng → Thua / Thắng
  GameSettings
  Foods/
    Food, FoodType
    IFoodEffect → GoldEffect, SpeedEffect, ShieldEffect, GhostEffect…
  Modes/
    IGameRule → ClassicRule, BorderlessRule, WallRule, PortalRule, PoisonRule…
  Boss/
    Boss, BossDefinition            ← máu, các giai đoạn, danh sách đòn
    IBossAttack → LaserAttack, ProjectileAttack, RockfallAttack, SummonAttack
  IController → KeyboardController, AiController, NetworkController
AI/
  IBotStrategy → GreedyBot, BfsBot, HamiltonBot
Network/
  LanServer, LanClient, các message (JSON qua TCP)
UI/
  MainMenuForm, ModeSelectForm, SettingsForm, GameForm, HighScoreForm,
  các UserControl (BoardControl, HudControl, BossHealthBar…)
Tests/
  Unit test (xUnit) cho GameEngine, các rule, các hiệu ứng mồi, AI
```

**Mỗi chế độ chơi là một `IGameRule`** cắm vào các "điểm móc" của `GameEngine`:

```csharp
public interface IGameRule
{
    string Ten { get; }
    void OnStart(GameEngine game) { }
    void OnTick(GameEngine game) { }
    void OnFoodEaten(GameEngine game, Snake snake, Food food) { }
    // Trả về true nếu rule đã tự xử lý va chạm (ví dụ: đi xuyên tường)
    bool OnCollision(GameEngine game, Snake snake, Collision collision) => false;
    // Ô này có phải vật cản do rule đặt không (thêm 4/12 cho boss): đâm vào là va chạm, mồi và tường không sinh vào
    bool IsObstacle(GameEngine game, Point point) => false;
}
```

**Lý do:**

- **Trộn chế độ gần như miễn phí:** `GameEngine` giữ một danh sách `IGameRule`, nên bật cùng lúc *Không viền + Mọc tường + Mồi độc* chỉ là thêm 3 phần tử vào danh sách.
- **Làm song song không đụng nhau:** mỗi người viết rule, mồi hay boss của mình trong file riêng.
- **Unit test:** `GameEngine` không biết gì về giao diện, chỉ nhận lệnh và trả về trạng thái mới. Truyền `Random` có seed vào để vị trí mồi luôn giống nhau khi test.
- **Dễ thay người điều khiển:** rắn nhận hướng đi qua `IController`. Bàn phím, AI và máy khác qua LAN chỉ là ba lớp khác nhau.
- **Tránh conflict khi làm nhóm:** file `*.Designer.cs` rất hay bị conflict trên GitHub. Mỗi người nên phụ trách một UserControl hoặc Form riêng.

## 4. Các chế độ chơi

### 4.1. Chế độ biến thể (cảm hứng từ Google Snake)

Mỗi chế độ là một `IGameRule`. Người chơi chọn một hoặc nhiều chế độ ở màn hình chọn chế độ.

| Chế độ | Cách chơi | Độ khó code |
|---|---|---|
| **Cổ điển** | Đụng tường hoặc thân là thua | ⭐ |
| **Không viền** | Đi ra khỏi cạnh thì xuất hiện ở cạnh đối diện | ⭐ |
| **Thư giãn** | Không thể thua, dùng để luyện tập | ⭐ |
| **Mọc tường** | Mỗi lần ăn mồi, một ô tường mới xuất hiện ngẫu nhiên (không sát đầu rắn) | ⭐ |
| **Mồi độc** | Sau mỗi lần ăn có thêm mồi độc; ăn phải là thua | ⭐ |
| **Cổng dịch chuyển** | Mồi xuất hiện theo cặp; ăn một quả thì đầu rắn hiện ra ở quả còn lại | ⭐⭐ |
| **Đảo chiều** | Mỗi lần ăn, đầu và đuôi đổi chỗ, rắn đi theo hướng ngược lại | ⭐⭐ |
| **Thân thủng** | Thân rắn có các khoảng hở, đầu đi qua chỗ hở thì không chết | ⭐⭐ |
| **Chìa khoá** | Mồi nằm trong lồng, phải ăn chìa khoá trước để mở lồng | ⭐⭐ |
| **Bóng tối** | Chỉ nhìn thấy vùng quanh đầu rắn | ⭐⭐ |
| **Âm dương** | Điều khiển cùng lúc hai rắn chạy đối xứng nhau | ⭐⭐⭐ |
| **Trộn** | Chọn nhiều chế độ ở trên cùng một lúc | ⭐ (nếu kiến trúc đúng) |

👉 **Khuyến nghị:** làm trước 6 chế độ ⭐ và Cổng dịch chuyển, sau đó thêm các chế độ ⭐⭐ tuỳ thời gian.

> **Lưu ý bản quyền:** chỉ lấy cảm hứng cơ chế chơi. Không dùng tên "Google Snake", hình ảnh hay âm thanh của Google trong game. Hình và âm thanh tự làm hoặc lấy nguồn public domain.

### 4.2. Chế độ đánh boss (bổ sung nếu còn thời gian)

> Chỉ bắt đầu khi game cơ bản, các chế độ biến thể, hai người chơi và AI đã xong. Nhóm quyết định có làm boss hay không vào **cuối tuần 5 (29/11)**. Kiến trúc vẫn chừa sẵn chỗ (`Boss/`), nên làm sau không phải sửa code cũ.

Bàn chơi cỡ lớn, boss chiếm một khối nhiều ô (ví dụ 3×3) và có thanh máu.

**Cách gây sát thương:**

- Ăn **mồi năng lượng** để nạp đạn (thân rắn phát sáng, hiện số đạn trên HUD).
- Bấm **Space** để bắn một viên đạn từ đầu rắn theo hướng đang đi.
- Mở rộng nếu còn thời gian: rắn quấn trọn một vòng quanh boss thì boss bị choáng vài giây và nhận gấp đôi sát thương.

**Boss tấn công** (mỗi đòn **luôn báo trước 1–2 giây** bằng ô đỏ nhấp nháy, để người chơi kịp né):

- Bắn đạn thẳng theo hàng hoặc cột.
- Laser quét cả một hàng.
- Rơi đá, tạo tường tạm thời trên bàn.
- Gọi lính: các rắn nhỏ do AI điều khiển (dùng lại code ở mục 6).

**Bị trúng đòn:** đầu rắn nằm trong ô đang bị đánh thì chết (thân đi qua không sao); khiên đỡ được một đòn. (Chốt 3/12, thay cho ý cũ "mất 3 đốt, độ dài là máu": đầu vào ô đỏ là chết, người chơi nhìn là hiểu.)

**Boss di chuyển và mồi đạn (chốt 3/12):** boss đi chéo, đụng cạnh bàn, tường hay thân rắn thì bật lại và đổi màu như logo DVD. Ăn mồi đạn thì đầu rắn bắn một viên tự bay về boss.

**Giai đoạn:** máu boss dưới 50% thì boss đổi kiểu tấn công, ra đòn nhanh hơn.

**Gợi ý danh sách boss:**

| Boss | Đòn đặc trưng |
|---|---|
| Nhện | Bắn tơ, rắn dính tơ bị chậm lại vài giây |
| Golem đá | Rơi đá tạo tường, bàn chơi hẹp dần |
| Rồng lửa | Laser quét hàng/cột, phun lửa theo hình chữ thập |
| Rắn khổng lồ (boss cuối) | Một rắn rất dài do AI điều khiển, săn đuổi người chơi |

**Kỹ thuật:** mỗi boss là một máy trạng thái *Chờ → Báo trước → Tấn công → Hồi chiêu*. Thông số (máu, các giai đoạn, danh sách đòn) để trong `BossDefinition`, nên thêm boss mới chủ yếu là khai báo dữ liệu.

👉 **Khuyến nghị:** làm **một boss hoàn chỉnh** trước (ví dụ Golem đá), chơi thử và chỉnh độ khó, rồi mới làm boss thứ hai.

### 4.3. Nhiều người chơi

| Hướng | Mô tả | Độ khó |
|---|---|---|
| **Hai người chung máy** | WASD và phím mũi tên trên cùng bàn phím; tranh mồi, đụng nhau thì thua | ⭐⭐ |
| **Đấu với máy** | Người chơi tranh mồi với 1–3 rắn AI | ⭐⭐ (khi đã có AI) |
| **Chơi qua mạng LAN** | 2–4 máy cùng mạng; một máy làm chủ phòng | ⭐⭐⭐⭐ |

**Cách làm LAN cho đơn giản:**

- Máy chủ phòng chạy `GameEngine` duy nhất. Máy khách chỉ gửi phím bấm lên và vẽ lại trạng thái nhận về.
- Mỗi tick, máy chủ gửi **toàn bộ trạng thái** (vị trí rắn, mồi, điểm) cho các máy khách. Bàn chơi nhỏ nên mỗi gói chỉ vài trăm byte, đơn giản hơn nhiều so với đồng bộ từng thay đổi.
- Dùng `TcpListener`/`TcpClient`, mỗi message là một dòng JSON (`System.Text.Json`).
- Nhận dữ liệu theo mẫu **producer–consumer** của chương 8: một `Thread` nền (`IsBackground = true`) đọc gói tin và đẩy vào hàng đợi có `lock`; mỗi lần Timer tick thì lấy hết gói tin ra xử lý. Như vậy luồng mạng không bao giờ chạm vào giao diện.
- **Giới hạn phạm vi:** LAN chỉ hỗ trợ chế độ đối kháng (Cổ điển, Không viền), không cần hỗ trợ chế độ boss.

## 5. Mồi

| Mồi | Tác dụng | Ghi chú |
|---|---|---|
| **Thường** | +1 điểm, +1 đốt | Luôn có trên bàn |
| **Vàng** | +5 điểm | Biến mất sau 5 giây |
| **Tia chớp** | Tăng tốc 5 giây, điểm x2 trong lúc đó | Vừa thưởng vừa thử thách |
| **Băng** | Làm chậm 5 giây; chế độ 2 người: đóng băng đối thủ 2 giây | |
| **Khiên** | Chịu được 1 lần va chạm | Hiện viền quanh rắn |
| **Bóng ma** | Đi xuyên thân và tường trong 5 giây | |
| **Kéo** | Cắt bớt nửa thân | Cứu nguy khi rắn quá dài |
| **Nam châm** | Hút các mồi trong bán kính 3 ô | |
| **Năng lượng** | Nạp đạn | Chỉ có trong chế độ boss |
| **Độc** | Ăn phải là thua | Chỉ có trong chế độ Mồi độc |

**Kỹ thuật:**

- Mỗi loại mồi đặc biệt là một `IFoodEffect`. Hiệu ứng có thời hạn được lưu vào danh sách hiệu ứng của rắn và tự hết hạn.
- **Tính thời hạn theo số tick, không theo đồng hồ.** Như vậy tạm dừng game, chơi qua LAN hay xem lại (replay) đều không bị lệch.
- Mồi đặc biệt xuất hiện với tỉ lệ thấp (ví dụ 15%), cài đặt được.

## 6. AI rắn: ba mức độ

AI được dùng ở nhiều nơi: chế độ đấu với máy, lính của boss, boss cuối, và chế độ **"Xem máy chơi"**.

- **Dễ (tham lam):** mỗi bước chọn hướng làm khoảng cách tới mồi ngắn nhất, miễn là không đâm ngay vào tường hay thân. Hay tự nhốt mình vào ngõ cụt.
- **Trung bình (BFS / A\*):**
  - Tìm đường ngắn nhất tới mồi trên lưới.
  - Trước khi đi, giả lập xem sau khi ăn xong rắn còn đường tới đuôi mình không. Nếu không thì đi theo đuôi để câu giờ.
  - Khi đấu với người: tránh vùng ngay trước đầu rắn đối thủ.
- **Khó (chu trình Hamilton):**
  - Đi theo một đường qua mọi ô đúng một lần, nên **không bao giờ thua** và có thể lấp kín bản đồ.
  - Thêm "đường tắt" khi an toàn để ăn nhanh hơn. Đây là điểm kỹ thuật dễ thuyết trình.

Có thể vẽ đường đi AI dự tính lên bàn (bật/tắt bằng một phím) để minh hoạ khi demo.

Chế độ "Xem máy chơi" có thể làm bằng **MDI** (chương 7): mỗi bot chạy trong một cửa sổ con, xếp cạnh nhau để so sánh ba mức AI khi thuyết trình.

## 7. Giao diện WinForms

- **Cách vẽ:**
  - **Nên:** tự vẽ bằng GDI+ trên một Panel bật `DoubleBuffered`, xử lý trong `OnPaint`. Mượt, không nháy, dễ làm hiệu ứng. `DoubleBuffered` là thuộc tính protected, nên phải viết lớp kế thừa `Panel`.
  - **Không nên:** mỗi đốt rắn là một `PictureBox` hay `Label`. Cách này nháy và chậm khi rắn dài.
- **Vòng lặp game:**
  - `System.Windows.Forms.Timer` là đủ cho đồ án. Mỗi lần `Tick` gọi `GameEngine.Tick()` rồi `Invalidate()`.
  - Đổi tốc độ bằng cách đổi `Interval`.
- **Điều khiển:**
  - Xử lý phím trong `ProcessCmdKey` hoặc bật `KeyPreview`, vì phím mũi tên hay bị các control khác "ăn mất".
  - **Mỗi rắn có một hàng đợi phím riêng**, mỗi `Tick` chỉ lấy một hướng. Nếu không, bấm nhanh hai phím trong một tick sẽ làm rắn quay đầu 180° và tự cắn mình.
- **Màn hình chọn chế độ** (giống Google Snake): các ô biểu tượng cho từng chế độ, click để bật/tắt nhiều chế độ cùng lúc; chọn tốc độ, cỡ bản đồ, số mồi, màu rắn. Có hình minh hoạ ngắn khi rê chuột vào chế độ.
- **Hiệu ứng:** đầu rắn có mắt quay theo hướng, thân chuyển màu dần, mồi nhấp nháy, rung màn hình khi trúng đòn boss, hạt nổ khi boss mất máu.
- **Các màn hình:** menu chính, chọn chế độ, chọn boss, sảnh LAN (tạo phòng / vào phòng), cài đặt, bàn chơi, bảng điểm cao, hướng dẫn.
- **Trên bàn chơi:** điểm của từng người, độ dài rắn, hiệu ứng đang có và thời gian còn lại, thanh máu boss, số đạn.
- **Âm thanh:** chỉ dùng cái slide chương 5 đã dạy, không cần NAudio. `SoundPlayer` cho tiếng hiệu ứng (ăn mồi, thua), MCI (`mciSendString`) cho nhạc nền. Hai cách chạy độc lập nên phát được cùng lúc.
- **Tài nguyên:** dùng hình và âm thanh public domain hoặc tự làm. Ghi rõ nguồn để tránh vấn đề bản quyền.

## 8. Những chỗ dễ vướng

1. **Quay đầu 180°:** đang đi phải mà bấm trái thì phải bỏ qua. Kết hợp với hàng đợi phím ở mục 7.
2. **Va chạm với đuôi:** ở tick rắn không ăn mồi, đuôi sẽ dời đi, nên đầu đi vào ô đuôi cũ là **hợp lệ**. Hay bị code sai thành "thua".
3. **Sinh mồi:** không được rơi vào thân rắn, chướng ngại hay boss. Khi bàn gần kín, đừng random thử lại mãi mà hãy chọn từ danh sách ô trống.
4. **Nhiều rắn di chuyển cùng lúc:** hai rắn cùng vào một ô, hoặc đổi chỗ cho nhau trong cùng một tick. Phải tính vị trí mới của tất cả rắn trước, rồi mới kiểm tra va chạm.
5. **Trộn chế độ bị xung đột:** ví dụ *Không viền* cho đi xuyên tường nhưng *Cổ điển* bảo đụng tường là thua. Cần quy định thứ tự gọi các rule và chế độ nào không được bật chung (làm mờ ô đó trên giao diện).
6. **Boss không công bằng:** đòn đánh không báo trước hoặc lấp kín đường thoát làm người chơi ức chế. Luôn chừa lối né và chơi thử nhiều lần để chỉnh.
7. **Giao diện bị đơ:** không dùng `Thread.Sleep` trong game loop. Nếu AI tính lâu (BFS trên lưới lớn, nhiều rắn AI) thì giới hạn độ sâu hoặc tính trên luồng khác.
8. **LAN:** độ trễ mạng, mất kết nối giữa ván, tường lửa Windows chặn cổng. Nên thử LAN trên 2 máy thật **từ tuần 4**, đừng để tới tuần cuối.
9. **Làm nhóm trên GitHub:** chốt interface của `Core` (`GameEngine`, `IGameRule`, `IFoodEffect`, `IController`) trong tuần 1, rồi mới chia nhau code.

## 9. Lộ trình (7 tuần, xong sản phẩm 13/12, nộp 25/12)

> **Cập nhật 9/11:** tới 9/11 repo vẫn chỉ có khung WinForms rỗng, nên mốc 1 dời sang **15/11** (trễ 1 tuần). Lịch và bảng chia việc bên dưới đã xếp lại cho 5 tuần còn lại (9/11 – 13/12). Phần mở rộng mất 1 tuần, nên khả năng cao sẽ bỏ boss; nhóm vẫn chốt vào 29/11.
>
> **Cập nhật 18/11:** mốc 1 **xong ngày 17/11** (trễ 2 ngày so với hạn 15/11): PR cuối cùng (#7, menu và màn hình thua) merge tối 17/11. Ngày 18/11 đã chơi thử trên `main` trọn luồng menu → chơi → thua → lưu điểm cao → chơi lại → về menu → thoát. Phần Core của tuần 5 (Cổng dịch chuyển, trộn chế độ) đã **kéo lên làm xong trong tuần 4**, kèm `GameSnapshot` để phần LAN của tuần 5 nhẹ hơn (PR #15–#17). Bảng bên dưới đã ghi lại phần đã xong.
>
> **Cập nhật 28/11:** hạn nộp (code, video demo, file báo cáo) và buổi báo cáo chốt **25/12/2026**. Nhóm **giữ nguyên lịch bên dưới** (ngừng tính năng 6/12, xong sản phẩm 13/12); 14/12 – 24/12 dùng để chỉnh sản phẩm, quay lại video, soát báo cáo và tập nói, không thêm tính năng mới. Mốc chi tiết ở mục 1 của [GHI_CHU_BAO_CAO.md](GHI_CHU_BAO_CAO.md#1-chiến-lược-các-tuần-còn-lại-3011--2512).
>
> **Cập nhật 30/11 (chốt cuối tuần 5):** tuần 5 xong hết phần liên kết: màn chọn chế độ, 3 mức AI có vẽ đường đi, chơi LAN từ menu (PR #30–#34); ghép thử mọi tổ hợp không lỗi. Nhóm quyết định: **giữ LAN** (điều kiện: trước 6/12 Phước thử trên 2 máy thật, ghi kết quả vào #24, quay đoạn video và giải thích được cho cả nhóm), **làm boss bản tối thiểu**, và vì vậy **dời ngừng thêm tính năng sang 13/12**. Bảng lịch và chia việc tuần 6–7 bên dưới đã sửa theo quyết định này.

### Mốc 1: game cơ bản ✅ xong 17/11 (hạn ban đầu 15/11)

Đây là bản **có thể nộp được** nếu mọi thứ phía sau bị trễ. Gồm:

- Chế độ **Cổ điển** và **Không viền**, một người chơi.
- Menu chính, tạm dừng, màn hình thua và chơi lại.
- Mồi thường, tốc độ tăng dần, chọn tốc độ và cỡ bản đồ.
- Điểm số, bảng điểm cao lưu bằng JSON.
- Vẽ bằng GDI+, không nháy, điều khiển có hàng đợi phím.
- Unit test cho `GameEngine` (di chuyển, va chạm, ăn mồi).

Dù mốc 1 chỉ có một rắn, `GameEngine` vẫn viết theo kiểu **nhiều rắn** ngay từ đầu (mục 3), để các tuần sau thêm hai người, AI và LAN không phải sửa lại.

### Lịch theo tuần

| Tuần | Thời gian | Việc |
|---|---|---|
| 1–2 | 26/10 – 8/11 | ~~Chốt luật, khung `Core`, mốc 1~~ — chưa làm, dồn sang tuần 3 |
| 3 | 9/11 – 15/11 | **Chốt interface (càng sớm càng tốt) và hoàn thành mốc 1: game cơ bản.** Cả nhóm tập trung vào mốc này. ✅ Interface chốt 10/11; mốc 1 xong 17/11 (trễ 2 ngày) |
| 4 | 16/11 – 22/11 | Mồi đặc biệt. Thêm 3 chế độ ⭐. Hai người chung máy. AI Dễ. LAN: thử gửi nhận dữ liệu trên 2 máy thật. ✅ Core xong sớm (17/11): 3 chế độ ⭐, tường, danh sách người chơi, kèm việc Core của tuần 5 và `GameSnapshot` |
| 5 | 23/11 – 29/11 | ~~Cổng dịch chuyển, trộn chế độ~~ (đã xong ở tuần 4). AI Trung bình, đấu với máy. LAN chơi được chế độ Cổ điển. Màn hình chọn chế độ. **Cuối tuần: quyết định có làm boss không**. ✅ Xong hết, kèm AI Hamilton kéo lên từ tuần 6 và sảnh LAN; chốt 30/11: giữ LAN, làm boss |
| 6 | 30/11 – 6/12 | **Boss bản tối thiểu** (engine, đòn tấn công, vẽ). LAN: thử 2 máy thật, đếm ngược trước ván (**hạn điều kiện giữ LAN 6/12**). Âm thanh. "Xem máy chơi" cho video Hamilton. Bỏ các chế độ ⭐⭐ |
| 7 | 7/12 – 13/12 | Ghép và chỉnh boss cho công bằng (chơi thử nhiều lần), sửa lỗi, chơi thử chéo, viết phần báo cáo của mình. **Ngừng thêm tính năng và xong sản phẩm 13/12** (boss chưa xong thì bỏ) |
| Dự phòng | 14/12 – 24/12 | Quay video bản đầu (16/12), chỉnh sản phẩm, quay lại video, chốt bản nộp 21/12, tập nói 22–24/12. Không thêm tính năng mới |
| **Nộp** | **25/12** | Nộp code, video demo, file báo cáo và báo cáo trước thầy |

**Thứ tự ưu tiên** (nếu trễ hạn thì cắt từ dưới lên):

1. **Bắt buộc:** game cơ bản (mốc 1), mồi đặc biệt, 3–4 chế độ biến thể, hai người chung máy, AI Trung bình.
2. **Nên có:** LAN, đấu với máy, thêm chế độ, trộn chế độ.
3. **Có thì tốt:** chế độ đánh boss (bản tối thiểu, đang làm từ 30/11), ~~AI Hamilton~~ (xong 27/11), chế độ Âm dương / Bóng tối, replay, trình tạo màn, thành tích.

**Chia việc cho nhóm 4 người:**

Mỗi người phụ trách một mảng code riêng. Tuần 3 cả nhóm cùng làm mốc 1, mỗi người một phần:

| | **Người 1: Core** | **Người 2: Mồi + LAN** | **Người 3: Bàn chơi + UI** | **Người 4: Menu + AI** |
|---|---|---|---|---|
| **Phụ trách** | `Core/`, `Modes/`, `Tests/` | `Foods/`, `Network/`, sảnh LAN | `GameForm`, `BoardControl`, HUD, chọn chế độ, âm thanh | `MainMenuForm`, `HighScoreForm`, `AI/` |
| **Tuần 3** (mốc 1) | Tạo cấu trúc thư mục và project `Tests`. `Snake`, `Grid`, `GameEngine` hỗ trợ nhiều rắn, va chạm (đuôi, đối đầu), `ClassicRule`, unit test. **Push interface càng sớm càng tốt (gợi ý giữa tuần)** | `GameSettings`, sinh mồi từ danh sách ô trống, tốc độ tăng dần, `BorderlessRule` | `GameForm` + `BoardControl`: vẽ GDI+ có DoubleBuffered, game loop bằng Timer, `ProcessCmdKey` và hàng đợi phím cho từng rắn, tạm dừng | Menu chính (thay `Form1` trong `Program.cs`), màn hình thua/chơi lại, bảng điểm cao lưu JSON, màn hướng dẫn |
| **Tuần 4** | ✅ Rule Thư giãn, Mọc tường, Mồi độc. Engine cho 2 rắn: đụng nhau, đối đầu, cùng vào một ô. Thêm: `GameSettings.Players`, tường trong bàn, việc tuần 5 bên dưới, `GameSnapshot` cho LAN | `IFoodEffect`: Vàng, Tia chớp, Băng, Khiên, Bóng ma (tính thời hạn theo tick). Chương trình thử TCP gửi/nhận JSON, **chạy trên 2 máy thật** | HUD (điểm, hiệu ứng còn lại), điều khiển người 2 bằng WASD, màn kết quả 2 người | `AiController`, `GreedyBot` |
| **Tuần 5** | ✅ Cổng dịch chuyển, trộn chế độ, thứ tự gọi rule, danh sách chế độ xung đột (`ModeCatalog`), đã làm ở tuần 4 | `LanServer`/`LanClient` ghép với engine, chơi được Cổ điển qua 2 máy. Mồi Kéo, Nam châm | Màn hình chọn chế độ (bật/tắt nhiều chế độ, làm mờ chế độ xung đột), cài đặt | `BfsBot` (kiểm tra còn đường về đuôi), chế độ đấu với máy (1–3 bot) |
| **Tuần 6** | `BossRule : IGameRule`: boss 2 × 2 ô, máu, di chuyển chậm, rắn đâm boss thì chết, mồi "đạn" trừ máu boss, kết thúc ván khi boss hết máu; boss trong `GameSnapshot`; unit test | ✅ Sảnh LAN, mất kết nối (PR #34). Thử 2 máy thật + ghi #24 + đếm ngược trước ván. Đòn tấn công của boss: hàng ô nguy hiểm **báo trước** rồi mới gây sát thương, luôn chừa lối né | Vẽ boss, ô cảnh báo nhấp nháy, thanh máu trên HUD; mỗi rắn một màu đầu; âm thanh (`SoundPlayer`) | ✅ `HamiltonBot`, vẽ đường đi AI. Chế độ "Xem máy chơi" (chỉ bot), kết thúc ván khi người chơi chết hết; bot BFS né ô nguy hiểm của boss |
| **Tuần 7** (tới 13/12) | Ghép boss, chơi thử chỉnh độ khó, sửa lỗi, viết phần báo cáo của mình, ghép báo cáo | ← như bên trái | ← như bên trái, chuẩn bị quay video | ← như bên trái |

**Boss (chốt 30/11, bản tối thiểu):** không làm lính, không nhiều màn, không rung màn hình. Boss là một chế độ mới trong `ModeCatalog` (xung đột với Thư giãn vì Thư giãn không thể thua), chơi một người hoặc hai người chung máy; không cần chạy qua LAN. Việc cụ thể giao trong issue tuần 6.

👉 **Lý do chuyển LAN sang người 2:** AI và LAN là hai phần nặng và nhiều rủi ro nhất, không nên dồn cho một người. Người 2 làm mồi đặc biệt song song với bản thử TCP ở tuần 4, nên tuần 5–6 tập trung hoàn toàn cho LAN.

**Việc cụ thể tuần 3 (9/11 – 15/11):** đã xong hết, mốc 1 xong 17/11. Việc từ tuần 4 theo dõi trong các issue trên GitHub.

- [x] **Thứ 3, 10/11** — cả nhóm họp 30 phút: chọn ai là người 1–4, điền MSSV và họ tên vào `README.md`, chốt tên lớp và chữ ký interface theo mục 3.
- [x] **Càng sớm càng tốt (gợi ý thứ 4, 11/11)** — người 1 push khung `Core` lên `main` (PR #5, 10/11): `Point`, `Direction`, `Grid`, `Snake`, `GameEngine` (có `Tick()` và các event `ScoreChanged`/`FoodEaten`/`GameOver`), `GameState`, `IGameRule`, `IFoodEffect`, `IController`, `GameSettings` để trống cho người 2 điền. Code có thể chưa chạy, nhưng tên và chữ ký phải cố định.
- [x] **Từ 9/11, không cần chờ người 1:** người 3 vẽ bàn chơi bằng `List<Point>` giả, người 4 làm menu và điểm cao, người 2 viết sinh mồi trên `Grid`.
- [x] **Hết chủ nhật, 15/11** — hạn của các issue #1–#4: mỗi người mở Pull Request phần mốc 1 của mình (PR #5–#9).
- [x] **Thứ 2, 16/11** — người 1 duyệt và merge các PR, cả nhóm pull `main`, chơi thử trên máy mình. Chơi được Cổ điển và Không viền, thua thì chơi lại, điểm cao lưu được là **xong mốc 1**. Thực tế: PR cuối (#7) merge 17/11, chơi thử trên `main` 18/11.

**Chọn ai làm gì:**

- **Người 1:** người nắm kiến trúc tốt nhất, thường là trưởng nhóm. Kiêm review PR và giữ cho `main` luôn chạy được.
- **Người 2:** người chịu khó đọc tài liệu và gỡ lỗi mạng, vì LAN là phần rủi ro cao nhất.
- **Người 3:** người có mắt thẩm mỹ, vì ấn tượng khi demo phụ thuộc nhiều vào phần này.
- **Người 4:** người khá thuật toán (BFS, chu trình Hamilton). Đây cũng là phần dễ đem ra thuyết trình.

**Phụ thuộc trong tuần 3:** người 1 push khung interface (`GameEngine`, `IGameRule`, `IFoodEffect`, `IController`) càng sớm càng tốt (gợi ý giữa tuần). Trong lúc chờ:

- Người 3 vẽ bàn chơi bằng dữ liệu giả (một `List<Point>` cố định).
- Người 4 làm menu và điểm cao, phần này không cần engine.
- Người 2 viết phần sinh mồi trên `Grid`.

**Quy tắc tránh conflict:**

- Mỗi Form hoặc UserControl chỉ **người phụ trách** mới sửa file `.Designer.cs`.
- File dùng chung (`GameEngine`, `GameSettings`) chỉ sửa qua PR và có người 1 duyệt.
- Mỗi người tự viết unit test cho phần của mình. Tuần 7 chơi thử chéo: người này kiểm tra phần của người kia.
- Báo cáo: mỗi người viết chương về mảng mình làm, sau đó một người ghép lại. Người 3 quay video demo.

## 10. Câu hỏi nhóm cần trả lời

- [x] **Nhóm mấy người, hạn nộp khi nào?** 4 người, nộp khoảng giữa tháng 12/2026.
- [x] **Làm gì trước?** Game cơ bản trước (mốc 1, mục 9). Boss bổ sung nếu còn thời gian.
- [x] **Đụng tường thì thua hay đi xuyên?** Tuỳ chế độ: nhóm làm nhiều chế độ chơi (mục 4).
- [x] **Có những loại mồi nào?** Mồi thường và mồi đặc biệt có chức năng (mục 5).
- [x] **Chọn mở rộng nào?** AI, hai người chơi và LAN.
- [ ] **Điểm nhấn chính để thuyết trình là gì?** Chưa xác định. Gợi ý:
  - *Nhiều chế độ chơi + trộn chế độ:* chắc chắn có, demo nhanh và vui.
  - *AI Hamilton* có vẽ đường đi: dễ giải thích phần thuật toán.
  - *LAN:* thể hiện kỹ thuật mạng, nhưng rủi ro khi demo nếu mạng phòng thi chập chờn.
  - *Chế độ đánh boss:* ấn tượng nhất, nhưng phụ thuộc vào việc có kịp làm hay không.
- [ ] Chọn những chế độ biến thể nào trong bảng 4.1?
- [x] Có làm boss không? **Có, bản tối thiểu** (chốt 30/11): boss 2 × 2 ô, đòn báo trước, mồi đạn, thanh máu. Ngừng thêm tính năng dời sang 13/12. LAN vẫn giữ, kèm điều kiện trước 6/12 (mục 9).
- [x] Ngày nộp chính xác là ngày nào? **25/12/2026**: nộp code, video demo, file báo cáo và báo cáo cùng ngày (chốt 28/11). Nhóm vẫn giữ hạn nội bộ 13/12.

## 11. Đối chiếu với kiến thức môn học

Đồ án bám theo 8 chương slide của môn (thư mục `Tài liệu-20261009`). Chỉ dùng kiến thức ngoài khi slide không có, và ghi rõ trong báo cáo.

### 11.1. Kiến thức trong slide và chỗ dùng trong game

| Chương | Kiến thức chính | Dùng trong Snake |
|---|---|---|
| 1. Tổng quan | Lập trình hướng sự kiện, vòng lặp thông điệp, `Application.Run`, SDI/MDI/Dialog | Giải thích kiến trúc trong báo cáo |
| 2. C# | interface, abstract/virtual/override, delegate và event theo mẫu `Clock` với `EventArgs` tự tạo, `IComparable`/`IComparer`, `StreamReader`/`StreamWriter`, `Regex`, exception | `IGameRule`/`IFoodEffect`/`IController`; `GameEngine` phát sự kiện `ScoreChanged`/`FoodEaten`/`GameOver` cho form nhận; sắp xếp điểm cao; kiểm tra tên người chơi |
| 3. GUI | Vòng đời Form, các control chuẩn, `ShowDialog` + `DialogResult`, Anchor/Dock, `ListView` dạng Details, `ErrorProvider` | Màn chọn chế độ và cài đặt mở bằng `ShowDialog`; bảng điểm cao dùng `ListView`; `FormClosing` hỏi xác nhận thoát |
| 4. Bàn phím, chuột, Timer | `KeyDown`/`KeyEventArgs`, `MouseEventArgs`, `Timer.Tick`/`Interval`/`Start`/`Stop` | Game loop, điều khiển rắn, click ở màn chọn chế độ, tạm dừng |
| 5. GDI+ | Vẽ trong `OnPaint` rồi `Invalidate()`, double buffer, các loại Brush, `Region`, Transform/`Matrix`, sprite, `SoundPlayer`, MCI | Vẽ bàn chơi; `Region` để biết click vào ô chế độ nào; `RotateTransform` xoay đầu rắn; `LinearGradientBrush` cho thân rắn chuyển màu; âm thanh |
| 6. Font và String | `Font`, `StringFormat`, `MeasureString` | HUD, chữ "GAME OVER"/"TẠM DỪNG" đặt giữa bàn |
| 7. MDI | `IsMdiContainer`, `MdiParent`, `LayoutMdi` | Chế độ "Xem máy chơi": mỗi bot (Greedy, BFS, Hamilton) chạy trong một cửa sổ con, xếp cạnh nhau bằng `LayoutMdi(MdiLayout.TileVertical)` |
| 8. Đa tiến trình | `Thread`, `IsBackground`, `lock`, `Monitor.Wait/Pulse`, producer–consumer với bộ đệm vòng, `ThreadPool` | Luồng nhận dữ liệu LAN đẩy gói tin vào hàng đợi có `lock`, Timer tick lấy ra xử lý |

### 11.2. Kiến thức ngoài slide (ghi rõ trong báo cáo)

- `List<T>`, `Dictionary<K,V>`, lambda: slide chỉ dạy `ArrayList`, `Queue`, `Hashtable`.
- Lưu điểm cao bằng JSON (`System.Text.Json`): slide chỉ dạy đọc ghi file text bằng `StreamReader`/`StreamWriter`.
- Mạng: `TcpListener`/`TcpClient`. Slide chỉ nhắc tên namespace `System.Net`.
- Unit test (xUnit).
- `ProcessCmdKey`/`IsInputKey`: slide không nói về phím mũi tên. Khi form có control khác đang nhận focus, phím mũi tên sẽ không vào `KeyDown`.
- `UserControl` và truyền dữ liệu giữa các form (qua constructor hoặc thuộc tính public): slide chỉ nhắc qua.
- Gọi hàm Windows bằng P/Invoke (`[DllImport("winmm.dll")]` cho `mciSendString`) để phát nhạc nền MP3 lặp lại song song với `SoundPlayer`: slide không nói về P/Invoke.

### 11.3. Code mẫu trong slide không chạy được trên .NET 10

Slide soạn năm 2015 cho .NET Framework, nên một số code mẫu không chép nguyên được:

- `MainMenu`, `MenuItem`, `ContextMenu`, `ToolBar`, `StatusBar`, `DataGrid` đã bị gỡ khỏi WinForms. Thay bằng `MenuStrip`, `ContextMenuStrip`, `ToolStrip`, `StatusStrip`, `DataGridView`.
- `Thread.Abort`, `Suspend`/`Resume` và `BeginInvoke`/`EndInvoke` của delegate báo lỗi `PlatformNotSupportedException`. Dừng thread bằng cờ `volatile bool` hoặc đóng socket.
- Ví dụ ở chương 8 cập nhật TextBox thẳng từ luồng khác sẽ báo lỗi cross-thread. Dùng hàng đợi producer–consumer như mục 11.1, hoặc `Control.BeginInvoke`.
- Vẽ bằng `CreateGraphics()` (chương 4, phần sprite chương 5) làm mất hình khi form vẽ lại. Luôn vẽ trong `OnPaint`.
- `DoubleBuffered` của `Panel` là thuộc tính protected, nên phải viết lớp kế thừa `Panel` (ví dụ `BoardControl`). Slide chỉ minh hoạ trên Form.
- Project bật `ImplicitUsings`, nên phải ghi đầy đủ `System.Windows.Forms.Timer`, nếu không sẽ trùng tên với `System.Threading.Timer`.
- Pen/Brush tạo mới trong `OnPaint` phải bọc `using` hoặc dùng sẵn `Pens.X`/`Brushes.X`. Không được `Dispose` chính `e.Graphics`.
- Slide đặt tên event là `OnXxx`. Theo chuẩn .NET, event tên `ScoreChanged`, còn `OnScoreChanged` là phương thức `protected virtual` dùng để phát sự kiện. Nên dùng `EventHandler<TEventArgs>` và `?.Invoke(...)`.
- `lock(this)` nên đổi thành khoá trên một field riêng `private readonly object _sync = new();`.
