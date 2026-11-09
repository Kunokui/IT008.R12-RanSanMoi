# IT008.R12 - Game Rắn Săn Mồi (Snake)

Đồ án môn **Lập trình trực quan (IT008)** — game Rắn săn mồi viết bằng **C# WinForms**.

## Yêu cầu

- Windows
- .NET 10 SDK (cài sẵn cùng Visual Studio 2026)
- Visual Studio 2026 (workload *.NET desktop development*)

> 📘 **Thành viên mới:** đọc [HUONG_DAN.md](HUONG_DAN.md) để biết cách clone repo, tạo nhánh, commit, push và tạo Pull Request bằng Visual Studio.

## Chạy project

Mở `game/SnakeGame.sln` bằng Visual Studio rồi nhấn **F5**, hoặc dùng dòng lệnh:

```bash
dotnet run --project game/SnakeGame
```

## Thành viên nhóm

| MSSV | Họ tên | Nhiệm vụ |
|---|---|---|
| | | **Người 1 – Core:** `GameEngine`, `Snake`, va chạm, các chế độ chơi (`IGameRule`), unit test, review PR |
| | | **Người 2 – Mồi + LAN:** sinh mồi, `GameSettings`, mồi đặc biệt (`IFoodEffect`), chơi qua LAN, boss (nếu làm) |
| | | **Người 3 – Bàn chơi + UI:** `GameForm`, `BoardControl` (GDI+), HUD, màn hình chọn chế độ, hiệu ứng, âm thanh |
| | | **Người 4 – Menu + AI:** menu chính, màn hình thua, bảng điểm cao, AI (Greedy, BFS, Hamilton), đấu với máy |

**Mốc gần nhất:** thứ 4, 11/11 người 1 push khung `Core`; chủ nhật, 15/11 xong game cơ bản (mốc 1).

Chi tiết từng tuần và việc cụ thể tuần này: xem mục 9 trong [docs/Y_TUONG.md](docs/Y_TUONG.md#9-lộ-trình-7-tuần-nộp-khoảng-giữa-tháng-12).
