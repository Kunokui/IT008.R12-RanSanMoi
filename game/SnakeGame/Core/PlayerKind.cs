namespace SnakeGame.Core;

/// <summary>
/// Ai điều khiển một con rắn. Menu chọn danh sách này vào <see cref="GameSettings.Players"/>,
/// <c>GameForm</c> đọc lại để tạo rắn và controller tương ứng (bàn phím hoặc bot).
/// </summary>
/// <remarks>
/// Core chỉ giữ lựa chọn, không tạo controller: <c>KeyboardController</c> nằm bên giao diện, bot nằm trong <c>AI/</c>.
/// Thêm loại mới (bot Trung bình, người chơi qua LAN…) thì thêm giá trị vào cuối enum.
/// </remarks>
public enum PlayerKind
{
    /// <summary>Người chơi dùng phím mũi tên.</summary>
    Arrows,

    /// <summary>Người chơi dùng W/A/S/D.</summary>
    Wasd,

    /// <summary>Máy chơi, AI Dễ (<c>GreedyBot</c>).</summary>
    BotEasy,

    /// <summary>Máy chơi, AI Trung bình (<c>BfsBot</c>, Doanh làm ở #26).</summary>
    BotMedium,

    /// <summary>Máy chơi, AI Khó (<c>HamiltonBot</c>, Đạt làm ở #23).</summary>
    BotHard,
}
