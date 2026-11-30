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
| 25520276 | Nguyễn Hoàng Đạt (nhóm trưởng) | **Người 1 – Core:** `GameEngine`, `Snake`, va chạm, các chế độ chơi (`IGameRule`), unit test, review PR |
| 25521464 | Trần Công Phước | **Người 2 – Mồi + LAN:** sinh mồi, `GameSettings`, mồi đặc biệt (`IFoodEffect`), chơi qua LAN, boss (nếu làm) |
| 25520330 | Huỳnh Phúc Đức | **Người 3 – Bàn chơi + UI:** `GameForm`, `BoardControl` (GDI+), HUD, màn hình chọn chế độ, hiệu ứng, âm thanh |
| 25520313 | Hồ Huy Doanh | **Người 4 – Menu + AI:** menu chính, màn hình thua, bảng điểm cao, AI (Greedy, BFS, Hamilton), đấu với máy |

**Hạn nộp và buổi báo cáo:** 25/12/2026 (code, video demo, file báo cáo). Hạn nội bộ: **ngừng thêm tính năng và xong sản phẩm 13/12** (dời từ 6/12 ngày 30/11 để làm boss bản tối thiểu); thời gian còn lại để chỉnh sản phẩm, quay video và tập nói. Hạn của mọi issue là cuối tuần (chủ nhật).

Chi tiết từng tuần và việc cụ thể tuần này: xem mục 9 trong [docs/Y_TUONG.md](docs/Y_TUONG.md#9-lộ-trình-7-tuần-xong-sản-phẩm-1312-nộp-2512).
