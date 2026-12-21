# IT008.R12 - Game Rắn Săn Mồi (Snake)

Game **Rắn săn mồi** viết bằng **C# WinForms** (.NET 10), đồ án cuối kỳ môn **Lập trình trực quan (IT008)**.

Mã nguồn: **https://github.com/Kunokui/IT008.R12-RanSanMoi** (bản nộp: tag [`v1.0`](https://github.com/Kunokui/IT008.R12-RanSanMoi/tree/v1.0))

Video demo: **[Google Drive](https://drive.google.com/file/d/1hK_4yIzpY5lUZRJ1ZbcgykFgTpcMrJhp/view?usp=sharing)**

## Thông tin đồ án

| | |
|---|---|
| Môn học | Lập trình trực quan – IT008 |
| Lớp | IT008.R12 |
| Giảng viên | Nguyễn Tấn Toàn |
| Học kỳ | Học kỳ 1, năm học 2026–2027 |
| Trường | Trường Đại học Công nghệ Thông tin – ĐHQG-HCM |
| Đề tài | Game Rắn săn mồi: nhiều chế độ chơi trộn được với nhau, nhiều rắn, AI, chơi qua LAN, đánh boss |
| Công nghệ | C# 14, .NET 10, Windows Forms, GDI+; unit test bằng xUnit |
| Ngày nộp | 25/12/2026 |

## Thành viên nhóm

| MSSV | Họ tên | Phụ trách |
|---|---|---|
| 25520276 | Nguyễn Hoàng Đạt (nhóm trưởng) | **Core:** `GameEngine`, `Snake`, va chạm, các chế độ chơi (`IGameRule`), boss, AI Hamilton, giao diện retro, nhạc nền, unit test; **soạn slide thuyết trình** |
| 25521464 | Trần Công Phước | **Mồi + LAN:** sinh mồi, `GameSettings`, mồi đặc biệt (`IFoodEffect`), chơi qua LAN, đòn tấn công của boss; **soạn slide thuyết trình** |
| 25520330 | Huỳnh Phúc Đức | **Bàn chơi + UI:** `GameForm`, `BoardControl` (GDI+), thanh thông tin, màn hình chọn chế độ, hiệu ứng, âm thanh; **soạn file báo cáo** |
| 25520313 | Hồ Huy Doanh | **Menu + AI:** menu chính, màn hình thua, bảng điểm cao, AI (Greedy, BFS), đấu với máy, xem máy chơi; **soạn file báo cáo** |

## Tính năng

- **7 chế độ trộn được với nhau:** Cổ điển, Không viền, Thư giãn, Cổng dịch chuyển, Mọc tường, Mồi độc, Đánh boss. Chế độ xung đột tự làm mờ.
- **Mồi đặc biệt:** vàng, tia chớp, băng, khiên, bóng ma (hiệu ứng có thời hạn, hiện trên thanh trên cùng); chế độ Đánh boss thêm mồi đạn.
- **Nhiều người chơi:** hai người chung máy (mũi tên và WASD), đấu với 1–3 máy, xem máy chơi, chơi qua LAN (hai máy cùng mạng; đánh boss qua LAN là chơi chung).
- **AI ba mức:** Dễ (`GreedyBot`), Trung bình (`BfsBot`), Khó (`HamiltonBot`); phím **V** vẽ đường đi dự tính.
- **Đánh boss:** đòn tấn công luôn báo trước, ăn mồi đạn để bắn boss; dưới nửa máu boss nổi giận (đi nhanh hơn, đòn dồn dập hơn).
- **Giao diện retro** vẽ bằng GDI+, tiếng hiệu ứng và nhạc nền riêng cho menu, ván thường, boss; bảng điểm cao lưu JSON.

**Phím:**

| Phím | Tác dụng |
|---|---|
| Mũi tên / WASD | Di chuyển (người 1 / người 2) |
| P | Tạm dừng |
| Esc | Về menu |
| V | Bật/tắt vẽ đường đi của bot |
| M | Tắt/bật âm thanh và nhạc (nhớ sau khi tắt game) |
| F11 | Toàn màn hình |
| + / − | Đổi tốc độ khi xem máy chơi |

## Cài đặt và chạy

### Cách 1: chạy bản phát hành (không cần cài .NET)

Yêu cầu: Windows 10 hoặc 11, 64-bit.

1. Lấy file `RanSanMoi-win-x64.zip` (nộp kèm, hoặc tự tạo theo mục [Tạo bản phát hành](#tạo-bản-phát-hành)).
2. Giải nén ra một thư mục bất kỳ. Giữ nguyên thư mục `Resources\Audio\` cạnh `SnakeGame.exe`, thiếu thì game vẫn chạy nhưng không có tiếng.
3. Chạy `SnakeGame.exe`. Nếu Windows hiện "Windows protected your PC" (file chưa ký số), bấm **More info → Run anyway**.

### Cách 2: chạy từ mã nguồn

Yêu cầu: Windows, **.NET 10 SDK**; muốn mở bằng IDE thì cài **Visual Studio 2026** (workload *.NET desktop development*).

```bash
git clone https://github.com/Kunokui/IT008.R12-RanSanMoi.git
cd IT008.R12-RanSanMoi
dotnet run --project game/SnakeGame
```

Hoặc mở `game/SnakeGame.sln` bằng Visual Studio rồi nhấn **F5**.

### Chạy test

```bash
dotnet test game/SnakeGame.sln
```

Hoặc trong Visual Studio: **Test → Run All Tests**. Project `SnakeGame.Tests` (xUnit) kiểm tra engine, va chạm, các chế độ, mồi đặc biệt, boss, AI, LAN và nhạc nền. Test có yếu tố ngẫu nhiên dùng seed cố định nên lần nào chạy cũng ra một kết quả.

### Tạo bản phát hành

```powershell
powershell -ExecutionPolicy Bypass -File .\phat-hanh.ps1
```

Tạo `publish\RanSanMoi-win-x64.zip`: một file `SnakeGame.exe` đã gói sẵn .NET 10, kèm thư mục `Resources\Audio\`.

### Chơi LAN

Hai máy cùng mạng (cùng Wi-Fi, điểm phát điện thoại hoặc Radmin VPN). Máy chủ chọn **Chơi LAN → Tạo phòng**, máy khách nhập IP máy chủ. Lần đầu Windows hỏi tường lửa thì bấm **Allow** cho mạng đang dùng.

## Cấu trúc thư mục

| Thư mục | Nội dung |
|---|---|
| `game/SnakeGame/Core/` | `GameEngine` (một tick), `Snake`, `Grid`, va chạm; `Modes/` các chế độ (`IGameRule`); `Foods/` mồi đặc biệt (`IFoodEffect`); `Bosses/` boss |
| `game/SnakeGame/AI/` | Ba bot (`IBotStrategy`) và `AiController` |
| `game/SnakeGame/Network/` | LAN: máy chủ chạy engine, gửi `GameSnapshot`; máy khách đệm và vẽ lại |
| `game/SnakeGame/UI/` | Các form WinForms, `BoardControl` (vẽ bàn), giao diện retro (`Retro*`), âm thanh, nhạc nền |
| `game/SnakeGame.Tests/` | Unit test xUnit |
| `game/LanTest/` | Chương trình console thử gửi/nhận TCP giữa 2 máy, dùng khi gỡ lỗi mạng |
| `docs/` | Ý tưởng, lộ trình (`Y_TUONG.md`) và ghi chú cho báo cáo (`GHI_CHU_BAO_CAO.md`) |
| `docs/bao-cao/` | Báo cáo, slide thuyết trình, tài liệu giải thích code; `SoDoLop_IT008_RanSanMoi.html` là trang sơ đồ lớp (mở bằng trình duyệt, không cần mạng) có chế độ hoạt hình giải thích từng bước game chạy; `cong-cu/` là các script dựng các file này |
| `HUONG_DAN.md` | Hướng dẫn làm việc nhóm bằng Git và Visual Studio |

## Nguồn âm thanh và nhạc

- **Tiếng hiệu ứng** (8 file `.wav` trong `game/SnakeGame/Resources/Audio/`): Mixkit, giấy phép Mixkit Sound Effects Free License.
- **Nhạc nền** (OpenGameArt.org):
  - Menu: [Gravy](https://opengameart.org/content/gravy) – Pro Sensory (Alex McCulloch), CC0.
  - Ván thường: "Interlude Normal" trong [Chiptune Interlude Pack](https://opengameart.org/content/chiptune-interlude-pack) – 3xBlast, [CC-BY 3.0](https://creativecommons.org/licenses/by/3.0/).
  - Boss: [As fast as you can](https://opengameart.org/content/as-fast-as-you-can) – Centurion_of_war, CC0.
