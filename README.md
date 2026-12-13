# IT008.R12 - Game Rắn Săn Mồi (Snake)

Đồ án môn **Lập trình trực quan (IT008)** — game Rắn săn mồi viết bằng **C# WinForms**.

## Yêu cầu

- Windows
- .NET 10 SDK (cài sẵn cùng Visual Studio 2026)
- Visual Studio 2026 (workload *.NET desktop development*)

> 📘 **Thành viên mới:** đọc [HUONG_DAN.md](HUONG_DAN.md) để biết cách clone repo, tạo nhánh, commit, push và tạo Pull Request bằng Visual Studio.

## Tính năng

- **7 chế độ trộn được với nhau:** Cổ điển, Không viền, Thư giãn, Cổng dịch chuyển, Mọc tường, Mồi độc, Đánh boss. Chế độ xung đột tự làm mờ.
- **Mồi đặc biệt:** vàng, tia chớp, băng, khiên, bóng ma (hiệu ứng có thời hạn, hiện trên thanh trên cùng); chế độ Đánh boss thêm mồi đạn.
- **Nhiều người chơi:** hai người chung máy (mũi tên và WASD), đấu với 1–3 máy, xem máy chơi, chơi qua LAN (hai máy cùng mạng; đánh boss qua LAN là chơi chung).
- **AI ba mức:** Dễ (`GreedyBot`), Trung bình (`BfsBot`), Khó (`HamiltonBot`); phím **V** vẽ đường đi dự tính.
- **Giao diện retro** vẽ bằng GDI+, âm thanh (phím **M** tắt/bật, nhớ sau khi tắt game), toàn màn hình **F11**, bảng điểm cao lưu JSON.

**Phím trong ván:** mũi tên / WASD di chuyển, **P** tạm dừng, **Esc** về menu, **+ / −** đổi tốc độ khi xem máy chơi.

## Chạy project

Mở `game/SnakeGame.sln` bằng Visual Studio rồi nhấn **F5**, hoặc dùng dòng lệnh:

```bash
dotnet run --project game/SnakeGame
```

## Chạy test

Trong Visual Studio: **Test → Run All Tests** (Test Explorer). Hoặc dòng lệnh:

```bash
dotnet test game/SnakeGame.sln
```

Project `SnakeGame.Tests` (xUnit) kiểm tra engine, va chạm, các chế độ, mồi đặc biệt, boss, AI, bộ đệm và âm thanh ván LAN. Test có yếu tố ngẫu nhiên dùng seed cố định nên lần nào chạy cũng ra một kết quả.

## Bản phát hành (máy không cài .NET)

```powershell
powershell -ExecutionPolicy Bypass -File .\phat-hanh.ps1
```

Tạo `publish\RanSanMoi-win-x64.zip`: một file `SnakeGame.exe` đã gói sẵn .NET 10 kèm thư mục `Resources\Audio\`. Giải nén rồi chạy `SnakeGame.exe`. Chi tiết ở mục 6 của [HUONG_DAN.md](HUONG_DAN.md#6-tạo-bản-phát-hành-chạy-trên-máy-không-cài-net).

**Chơi LAN:** hai máy cùng mạng (cùng Wi-Fi, điểm phát điện thoại hoặc Radmin VPN). Máy chủ chọn **Chơi LAN → Tạo phòng**, máy khách nhập IP máy chủ. Lần đầu Windows hỏi tường lửa thì bấm **Allow** cho mạng đang dùng.

## Cấu trúc thư mục

| Thư mục | Nội dung |
|---|---|
| `game/SnakeGame/Core/` | `GameEngine` (một tick), `Snake`, `Grid`, va chạm; `Modes/` các chế độ (`IGameRule`); `Foods/` mồi đặc biệt (`IFoodEffect`); `Bosses/` boss |
| `game/SnakeGame/AI/` | Ba bot (`IBotStrategy`) và `AiController` |
| `game/SnakeGame/Network/` | LAN: máy chủ chạy engine, gửi `GameSnapshot`; máy khách đệm và vẽ lại |
| `game/SnakeGame/UI/` | Các form WinForms, `BoardControl` (vẽ bàn), giao diện retro (`Retro*`), âm thanh |
| `game/SnakeGame.Tests/` | Unit test xUnit |
| `game/LanTest/` | Chương trình console thử gửi/nhận TCP giữa 2 máy (tuần 4), dùng khi gỡ lỗi mạng |
| `docs/` | Ý tưởng, lộ trình (`Y_TUONG.md`) và ghi chú cho báo cáo (`GHI_CHU_BAO_CAO.md`) |

## Nguồn âm thanh và nhạc

- **Tiếng hiệu ứng** (8 file `.wav` trong `game/SnakeGame/Resources/Audio/`): Mixkit, giấy phép Mixkit Sound Effects Free License.
- **Nhạc nền** (OpenGameArt.org):
  - Menu: [Gravy](https://opengameart.org/content/gravy) – Pro Sensory (Alex McCulloch), CC0.
  - Ván thường: "Interlude Normal" trong [Chiptune Interlude Pack](https://opengameart.org/content/chiptune-interlude-pack) – 3xBlast, [CC-BY 3.0](https://creativecommons.org/licenses/by/3.0/).
  - Boss: [As fast as you can](https://opengameart.org/content/as-fast-as-you-can) – Centurion_of_war, CC0.

## Thành viên nhóm

| MSSV | Họ tên | Nhiệm vụ |
|---|---|---|
| 25520276 | Nguyễn Hoàng Đạt (nhóm trưởng) | **Người 1 – Core:** `GameEngine`, `Snake`, va chạm, các chế độ chơi (`IGameRule`), boss, AI Hamilton, giao diện retro, unit test, review PR |
| 25521464 | Trần Công Phước | **Người 2 – Mồi + LAN:** sinh mồi, `GameSettings`, mồi đặc biệt (`IFoodEffect`), chơi qua LAN, đòn tấn công của boss |
| 25520330 | Huỳnh Phúc Đức | **Người 3 – Bàn chơi + UI:** `GameForm`, `BoardControl` (GDI+), HUD, màn hình chọn chế độ, hiệu ứng, âm thanh |
| 25520313 | Hồ Huy Doanh | **Người 4 – Menu + AI:** menu chính, màn hình thua, bảng điểm cao, AI (Greedy, BFS), đấu với máy, xem máy chơi |

**Hạn nộp và buổi báo cáo:** 25/12/2026 (code, video demo, file báo cáo). Hạn nội bộ: **ngừng thêm tính năng và xong sản phẩm 13/12** (dời từ 6/12 ngày 30/11 để làm boss bản tối thiểu); thời gian còn lại để chỉnh sản phẩm, quay video và tập nói. Hạn của mọi issue là cuối tuần (chủ nhật).

Chi tiết từng tuần và việc cụ thể tuần này: xem mục 9 trong [docs/Y_TUONG.md](docs/Y_TUONG.md#9-lộ-trình-7-tuần-xong-sản-phẩm-1312-nộp-2512).
