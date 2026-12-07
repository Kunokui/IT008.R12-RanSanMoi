namespace SnakeGame.Core.Bosses;

/// <summary>
/// Một đòn tấn công của boss. Đòn chỉ cần chọn các ô sẽ bị đánh; <see cref="BossRule"/> lo phần còn lại:
/// báo trước (ô cảnh báo), gây sát thương (ô nguy hiểm), rồi hồi chiêu.
/// </summary>
/// <remarks>
/// Thời gian tính bằng giây chứ không bằng tick, vì tốc độ ván thay đổi (chọn tốc độ ở menu, ăn mồi thì nhanh dần).
/// <see cref="BossRule"/> đổi sang số tick theo <see cref="GameEngine.Interval"/> ngay lúc ra đòn, nên người chơi
/// luôn có đúng khoảng thời gian thật đó để né. Thêm đòn mới thì viết một lớp cài interface này và thêm vào
/// <see cref="BossAttacks.CreateDefault"/>.
/// </remarks>
public interface IBossAttack
{
    /// <summary>Tên đòn, dùng cho HUD hoặc âm thanh.</summary>
    string Ten { get; }

    /// <summary>Thời gian báo trước (ô cảnh báo nhấp nháy) trước khi đòn gây sát thương. Mặc định 1,5 giây.</summary>
    double WarningSeconds => 1.5;

    /// <summary>Thời gian các ô gây sát thương. Mặc định 0,5 giây.</summary>
    double ActiveSeconds => 0.5;

    /// <summary>
    /// Chọn các ô sẽ bị đánh, gọi một lần lúc bắt đầu báo trước. Dùng <see cref="GameEngine.Random"/> nếu cần ngẫu nhiên
    /// để ván cùng seed lặp lại được. Ô ngoài bàn và ô của boss tự bị bỏ. Trả về rỗng thì bỏ lượt đòn này.
    /// </summary>
    /// <remarks>Phải luôn chừa lối né: không phủ kín các ô quanh đầu rắn.</remarks>
    IReadOnlyCollection<Point> ChooseCells(GameEngine game, Boss boss);
}

/// <summary>Danh sách đòn của boss trong chế độ Đánh boss.</summary>
public static class BossAttacks
{
    /// <summary>
    /// Các đòn boss dùng lần lượt, theo đúng thứ tự trong danh sách (Phước, #38).
    /// Danh sách rỗng thì boss chỉ đứng chờ, không đánh.
    /// </summary>
    public static List<IBossAttack> CreateDefault() => new()
    {
        new LineSweepAttack(),
        new RockFallAttack(),
    };
}
