# IT008.R12 - Game Rắn Săn Mồi (Snake)

Đồ án môn **Lập trình trực quan (IT008)** — game Rắn săn mồi viết bằng **C# WinForms**.

## Yêu cầu

- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download) trở lên
- Visual Studio 2022 (workload *.NET desktop development*) hoặc VS Code / Rider

## Chạy game

Mở `game/SnakeGame.sln` bằng Visual Studio rồi nhấn **F5**, hoặc dùng dòng lệnh:

```bash
dotnet run --project game/SnakeGame
```

## Cách chơi

| Phím | Chức năng |
|---|---|
| Mũi tên / W A S D | Di chuyển (nhấn để bắt đầu) |
| P / Space | Tạm dừng / tiếp tục |
| Enter | Chơi lại khi thua |

Ăn mồi đỏ để được +10 điểm và dài thêm; rắn tăng tốc sau mỗi lần ăn. Thua khi đâm tường hoặc cắn vào thân.

## Cấu trúc thư mục

```
game/
├── SnakeGame.sln
└── SnakeGame/
    ├── Program.cs              # Điểm khởi chạy
    ├── MainForm.cs             # Giao diện: vẽ, xử lý phím, Timer
    ├── MainForm.Designer.cs    # Code do Designer sinh ra
    ├── GameEngine.cs           # Luật chơi: di chuyển, va chạm, điểm
    └── Models/
        ├── Direction.cs        # Hướng di chuyển
        └── Snake.cs            # Con rắn
```

## Thành viên nhóm

| MSSV | Họ tên | Nhiệm vụ |
|---|---|---|
| | | |
