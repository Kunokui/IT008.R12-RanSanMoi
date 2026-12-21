# Nội dung slide thuyết trình – Game Rắn săn mồi (IT008.R12)

Thầy dặn ngày 13/12/2026: **chỉ làm 6–10 slide và nêu những gì tốt nhất**. Bộ này gồm **9 slide**, khoảng **9 phút nói và 3 phút demo**.

Nhóm chọn ba thứ thầy chấm nhiều nhất:

1. **Cấu trúc hệ thống.**
2. **Bốn bài toán hay nhất:**
   - va chạm đồng thời;
   - trộn chế độ;
   - AI (điểm nhấn);
   - LAN.
3. **Bằng chứng:** kiểm thử và mô phỏng.

Các phần bỏ khỏi slide vẫn có đầy đủ trong cuốn báo cáo và **vẫn phải trả lời được khi vấn đáp**, xem mục 8 của [GHI_CHU_BAO_CAO.md](../GHI_CHU_BAO_CAO.md):

- luồng một tick;
- sinh mồi;
- hiệu ứng mồi đặc biệt;
- giao diện retro, âm thanh;
- hạn chế.

Mỗi slide ghi sẵn:

- **chữ đưa lên slide:** tối đa 4–5 dòng ngắn;
- **hình:** trong thư mục [hinh/](hinh/); tên bắt đầu bằng `h-` là sơ đồ, tên bắt đầu bằng `s-` là ảnh chụp game;
- **người nói** và **thời gian**;
- **lời nói:** ý chính, không đọc nguyên văn.

| Người | Slide | Thời gian nói |
|---|---|---|
| Đạt | 1, 3, 4, 5, 8 | 4:55 |
| Đức | 2, điều khiển demo (slide 9) | 1:00 + demo |
| Doanh | 6 | 2:00 |
| Phước | 7 | 1:15 |

**Mẫu thiết kế (Đức làm):**

- **Màu:** lấy theo game. Nền `#060906`, xanh neon `#00FF66`, chữ `#E6FFE6`. Đỏ `#FF2A55` dùng cho "cách ngây thơ"; vàng `#FFCC00` cho kết quả và con số.
- **Font:** Chakra Petch, có sẵn trong `game/SnakeGame/Assets/Fonts`.
- **Bố cục trang bài toán:** chữ bên trái, hình to bên phải.

---

## Slide 1 – Bìa và đề tài
- **Người nói:** Đạt · **Thời gian:** 0:20
- **Trên slide:**
  - GAME RẮN SĂN MỒI
  - Đồ án Lập trình trực quan – IT008.R12 · GVHD: Nguyễn Tấn Toàn
  - Nhóm: Nguyễn Hoàng Đạt, Trần Công Phước, Huỳnh Phúc Đức, Hồ Huy Doanh
- **Hình:** `s-menu.png` làm nền mờ.
- **Lời nói:** *"Rắn săn mồi là đề tài quen thuộc, nên nhóm em không dừng ở 'ăn mồi, đụng tường thì thua'. Nhóm chọn hướng nhiều chức năng nhưng liên kết tốt với nhau, và chọn AI làm điểm nhấn thuật toán."*

## Slide 2 – Sản phẩm
- **Người nói:** Đức · **Thời gian:** 1:00
- **Trên slide:** lưới 6 ảnh nhỏ, mỗi ảnh một dòng chữ:
  - 7 chế độ trộn được (`s-mode-select.png`);
  - 5 mồi đặc biệt (`s-special-food.png`);
  - 1–4 rắn, người và bot (`s-multi-snake.png`);
  - AI ba mức (`s-ai-path.png`);
  - chơi LAN (`s-lan-lobby.png`);
  - đánh boss (`s-boss.png`).
- **Dải số liệu màu vàng ở chân trang:** C# WinForms .NET 10 · 13.000 dòng code · 536 ca test · 47 Pull Request
- **Lời nói:** mọi chức năng đều chọn được trên giao diện và kết hợp được với nhau. Ví dụ: trộn 4 chế độ, có mồi đặc biệt, đấu với bot, chơi qua LAN đều được. Giao diện tự vẽ bằng GDI+ (`DoubleBuffered`, không nháy), chỉ dùng thư viện có sẵn của .NET.

## Slide 3 – Cấu trúc hệ thống
- **Người nói:** Đạt · **Thời gian:** 1:15
- **Trên slide:**
  - Core **không biết** WinForms tồn tại: UI gọi `Tick()`, Core báo lại bằng **event**
  - AI, LAN, test, mô phỏng đều dùng **cùng một `GameEngine`**
  - **6 điểm mở rộng** (`IGameRule`, `IController`, `IBotStrategy`…)
  - Thêm chức năng = **thêm một lớp, không sửa engine**
- **Hình:** `h-kien-truc.png`, chiếm phần lớn trang.
- **Lời nói:** mũi tên chỉ hướng phụ thuộc, tầng dưới không biết tầng trên. Ví dụ liên kết tốt:
  - bot chỉ là một `IController`, giống bàn phím, nên chơi được ở mọi chế độ;
  - rắn của máy khách LAN cũng chỉ là một `IController` khác;
  - cả trận boss nằm trong **một** lớp `IGameRule`.

## Slide 4 – Bài toán 1: Va chạm khi nhiều rắn đi cùng lúc
- **Người nói:** Đạt · **Thời gian:** 1:00
- **Trên slide:**
  - (đỏ) Cho từng rắn đi rồi kiểm tra ngay → kết quả **phụ thuộc thứ tự**
  - (xanh) **Hai pha:** tính hết đầu mới → **tìm hết** va chạm → mới xử lý
  - (xanh) So với **thân sau khi đi** (đuôi đã dời)
  - (vàng) Vào ô đuôi: sống · Đổi chỗ đầu: cả hai chết
- **Hình:** `h-va-cham.png`
- **Lời nói:**
  - Mở bằng câu hỏi: *"Rắn đi vào đúng ô đuôi của chính nó thì có thua không?"* Không, vì đuôi dời đi cùng lúc.
  - Ca khó: hai rắn đổi chỗ đầu. Nếu chỉ so ô đích thì bỏ sót, vì hai đầu "đi xuyên qua nhau".
  - Bằng chứng: `MultiSnakeTests` dựng đúng từng ca.

## Slide 5 – Bài toán 2: Trộn nhiều chế độ chơi
- **Người nói:** Đạt · **Thời gian:** 1:00
- **Trên slide:**
  - (đỏ) `if (mode == …)` khắp engine → tổ hợp bùng nổ
  - (xanh) Mỗi chế độ = **một lớp `IGameRule`**; trộn = danh sách rule
  - (xanh) Va chạm theo **chuỗi trách nhiệm**: hiệu ứng → rule → chết
  - (vàng) Boss thêm sau cùng mà gần như không sửa engine
- **Hình:** `h-chuoi-trach-nhiem.png` ở trên; `s-mode-select.png` ở dưới (chế độ xung đột bị làm mờ).
- **Lời nói:** `ModeCatalog` giữ thứ tự gọi rule và bảng xung đột. Khiên của mồi đặc biệt đỡ va chạm qua cùng chuỗi, nên tự đỡ được cả tường của Mọc tường lẫn đòn boss, không cần viết code riêng.
- **Câu chuyển:** *"Phần điểm nhấn thuật toán là AI, mời bạn Doanh."*

## Slide 6 – Bài toán 3 (điểm nhấn): AI ba mức
- **Người nói:** Doanh · **Thời gian:** 2:00
- **Trên slide:**
  - **Dễ – Greedy:** đi gần mồi nhất → tự chui ngõ cụt
  - **Trung bình – BFS:** ăn xong còn đường về **đuôi** không? Không thì **đi theo đuôi**
  - **Khó – chu trình Hamilton:** qua mọi ô đúng một lần → **không bao giờ tự cắn**
  - Bảng số liệu màu vàng (bàn Nhỏ, 20 ván):

    | | Greedy | BFS | Hamilton |
    |---|---|---|---|
    | Lấp kín bàn | 0/20 | 2/20 | **20/20** |
    | Tự chết | 20/20 | 0/20 | **0/20** |
- **Hình:** `h-hamilton.png` và `s-hamilton-full.png`; có thể thêm `s-ai-path.png` (phím V vẽ đường đi).
- **Lời nói:**
  - Mỗi mức sửa điểm yếu của mức trước. BFS giả lập thân rắn sau khi ăn rồi tìm đường về đuôi; đuôi luôn dời đi nên đi theo đuôi không kẹt.
  - Câu hỏi hay: *"Vì sao bàn Vừa phải đổi từ 25 × 17 thành 26 × 17?"* Tô bàn như bàn cờ thì mỗi bước đổi màu, nên chu trình cần số ô chẵn; 425 ô là số lẻ.
  - Có đường tắt thì bàn Nhỏ lấp kín sau khoảng 3.100 tick thay vì 5.400.
- **Câu chuyển:** *"Phần chơi qua LAN, mời bạn Phước."*

## Slide 7 – Bài toán 4: Chơi qua LAN
- **Người nói:** Phước · **Thời gian:** 1:15
- **Trên slide:**
  - **Máy chủ là nguồn sự thật:** chỉ máy chủ chạy engine
  - Máy khách gửi phím, nhận **snapshot** (JSON) mỗi tick
  - Luồng nền đọc mạng → **hàng đợi có `lock`** → Timer lấy ra
  - Ping mỗi giây · 5 giây im lặng = mất kết nối · bộ đệm chống giật
- **Hình:** `h-lan.png`
- **Lời nói:** *"Chỉ máy chủ chạy game. Máy khách gửi phím, nhận ảnh chụp trạng thái mỗi tick rồi vẽ. Một luồng riêng đọc mạng, bỏ vào hàng đợi có khoá, Timer lấy ra. Ping mỗi giây, 5 giây im lặng là mất kết nối. Mạng giật thì máy khách giữ vài gói rồi phát đều."* Nói rõ TCP và JSON là kiến thức ngoài slide bài giảng; luồng và `lock` là chương 8.

## Slide 8 – Bằng chứng: kiểm thử và mô phỏng
- **Người nói:** Đạt · **Thời gian:** 1:20
- **Trên slide:**
  - **536 ca test** xUnit, chạy không cần mở cửa sổ
  - **Ghép thử mọi tổ hợp:** 52 cách trộn chế độ × 1/2/4 rắn × 2 cỡ bàn, kiểm bất biến mỗi tick
  - **Chỉnh độ khó boss bằng mô phỏng 200 ván:** đòn trúng gấp 2,5 lần, bot biết né vẫn thắng 98%
- **Hình:** `s-boss.png` nhỏ, kèm ảnh chụp `dotnet test` báo số test qua (chụp lúc quay video).
- **Lời nói:**
  - Vì Core tách khỏi giao diện nên chạy được hàng nghìn ván trong vài giây. Nhóm có số liệu làm căn cứ thay vì cảm tính.
  - Ví dụ boss: đòn rơi đá ban đầu nhắm đúng chỗ đầu rắn nên gần như vô hại, vì rắn không đứng yên. Nhóm thêm hệ số nhắm trước 0,7, chọn bằng mô phỏng.
  - Chuyển sang demo.

## Slide 9 – Demo và hỏi đáp
- **Điều khiển:** Đức · **Thời gian:** 3:00 · **Người nói:** người phụ trách từng phần
- **Trên slide:**
  - DEMO
  - github.com/Kunokui/IT008.R12-RanSanMoi
  - Hai mã QR: repo GitHub và video demo (Google Drive)
- **Kịch bản:**

  | # | Thao tác | Ai nói |
  |---|---|---|
  | 1 | Màn chọn chế độ: chọn Không viền thì Cổ điển và Thư giãn bị làm mờ; trộn 4 chế độ rồi chơi | Đạt |
  | 2 | Hai người, cố ý đâm đầu nhau → màn kết quả | Đạt |
  | 3 | Đấu với bot BFS, bấm **V** xem đường đi | Doanh |
  | 4 | Đánh boss: ô báo trước, ăn mồi đạn bắn boss | Đạt |
  | 5 | (Nếu có 2 máy) LAN qua điểm phát điện thoại | Phước |
  | 6 | Thua → nhập tên sai (`ErrorProvider`) → tên đúng → bảng điểm cao | Doanh |

- **Khi demo lỗi:** nói *"Phần này nhóm em có quay trong video"* và mở đoạn video đã tua sẵn.
- **Vấn đáp:** Visual Studio mở sẵn solution. Mỗi người biết mở nhanh code của mình (Ctrl+T, F12) và giải thích được luồng một tick.

---

## Việc cần làm

- [ ] Đức làm mẫu slide theo màu ở trên, gửi nhóm trước **15/12**.
- [ ] Mỗi người làm trang của mình: bản nháp **16/12**, chốt **21/12**.
- [x] Chụp màn hình `dotnet test` cho slide 8; tạo mã QR khi có link video (21/12).
- [ ] Tập đủ cả buổi, bấm giờ, ít nhất 2 lần trong 22–24/12. Tập thêm phần hỏi đáp cho các mục bỏ khỏi slide.
