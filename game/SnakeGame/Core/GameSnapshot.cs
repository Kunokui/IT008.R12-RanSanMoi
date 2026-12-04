using System.Text.Json;
using System.Text.Json.Serialization;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;

namespace SnakeGame.Core;

/// <summary>
/// Trạng thái một ván tại một tick, chỉ gồm dữ liệu thuần nên serialize được bằng <c>System.Text.Json</c>.
/// Dùng cho LAN: máy chủ chạy <see cref="GameEngine.Tick"/> rồi gửi snapshot, máy khách áp vào engine của mình để vẽ.
/// </summary>
/// <remarks>
/// Tạo bằng <see cref="GameEngine.CreateSnapshot"/>, áp bằng <see cref="GameEngine.ApplySnapshot"/>.
/// Gửi qua mạng thì dùng <see cref="ToJson"/> (một dòng, enum ghi bằng tên) và <see cref="FromJson"/>.
/// Từ phiên bản 2 có thêm hiệu ứng có thời hạn của rắn (<see cref="SnakeSnapshot.Effects"/>) và thời gian còn lại
/// của mồi (<see cref="FoodSnapshot.RemainingTicks"/>), để máy khách vẽ được khiên, bóng ma, HUD và mồi sắp biến mất.
/// Từ phiên bản 3 có boss (<see cref="Boss"/>, null nếu ván không phải chế độ Đánh boss).
/// </remarks>
public sealed record GameSnapshot(
    int Version,
    long TickCount,
    GameState State,
    int Width,
    int Height,
    int Interval,
    int FoodsEaten,
    IReadOnlyList<SnakeSnapshot> Snakes,
    IReadOnlyList<FoodSnapshot> Foods,
    IReadOnlyList<Point> Walls,
    BossSnapshot? Boss = null)
{
    /// <summary>
    /// Phiên bản định dạng. Tăng lên khi đổi cấu trúc, để hai máy khác phiên bản nhận ra nhau.
    /// 1: bản đầu. 2: thêm hiệu ứng của rắn và thời gian còn lại của mồi. 3: thêm boss, ô cảnh báo, ô nguy hiểm, đạn.
    /// </summary>
    public const int CurrentVersion = 3;

    /// <summary>Tuỳ chọn JSON dùng chung: enum ghi bằng tên cho dễ đọc khi gỡ lỗi.</summary>
    public static JsonSerializerOptions JsonOptions { get; } = new()
    {
        Converters = { new JsonStringEnumConverter() },
    };

    /// <summary>JSON một dòng, gửi qua mạng mỗi dòng một thông điệp.</summary>
    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);

    /// <summary>Đọc snapshot từ JSON do <see cref="ToJson"/> tạo ra. JSON sai định dạng thì báo <see cref="JsonException"/>.</summary>
    public static GameSnapshot FromJson(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        return JsonSerializer.Deserialize<GameSnapshot>(json, JsonOptions)
            ?? throw new JsonException("Snapshot rỗng.");
    }
}

/// <summary>
/// Trạng thái một rắn trong <see cref="GameSnapshot"/>. <see cref="Body"/> tính từ đầu tới đuôi.
/// <see cref="Effects"/> là các hiệu ứng có thời hạn đang có (null hoặc rỗng nếu không có).
/// </summary>
public sealed record SnakeSnapshot(
    int Id,
    IReadOnlyList<Point> Body,
    Direction Direction,
    bool IsAlive,
    int Score,
    int PendingGrowth,
    IReadOnlyList<EffectSnapshot>? Effects = null);

/// <summary>
/// Một hiệu ứng có thời hạn của rắn. <see cref="Type"/> là tên lớp hiệu ứng (ví dụ <c>"ShieldEffect"</c>),
/// <see cref="GameEngine.ApplySnapshot"/> dựa vào đó để tạo lại đúng lớp.
/// </summary>
public sealed record EffectSnapshot(string Type, int RemainingTicks, int DurationTicks);

/// <summary>
/// Một quả mồi trong <see cref="GameSnapshot"/>. <see cref="RemainingTicks"/> là số tick còn lại trước khi mồi
/// tự biến mất (null là mồi không biến mất).
/// </summary>
public sealed record FoodSnapshot(
    Point Position,
    FoodType Type,
    int Points,
    int Growth,
    int? PairId,
    int? RemainingTicks = null);

/// <summary>
/// Boss trong <see cref="GameSnapshot"/>: vị trí, máu, giai đoạn, ô cảnh báo, ô nguy hiểm và đạn đang bay, đủ để máy
/// khách vẽ. <see cref="AttackName"/> là tên đòn đang báo trước hoặc đang đánh (null khi chờ, hồi chiêu).
/// Các ô xếp theo hàng rồi cột để hai lần chụp cùng trạng thái ra cùng một JSON.
/// </summary>
public sealed record BossSnapshot(
    Point Position,
    int Health,
    int MaxHealth,
    int Bounces,
    BossPhase Phase,
    int PhaseTicksLeft,
    string? AttackName,
    IReadOnlyList<Point> WarningCells,
    IReadOnlyList<Point> DangerCells,
    IReadOnlyList<BulletSnapshot> Bullets);

/// <summary>Một viên đạn trong <see cref="BossSnapshot"/>. <see cref="OwnerId"/> là <see cref="Snake.Id"/> của rắn bắn.</summary>
public sealed record BulletSnapshot(Point Position, Direction Direction, int? OwnerId);
