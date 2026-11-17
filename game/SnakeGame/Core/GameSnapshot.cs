using System.Text.Json;
using System.Text.Json.Serialization;
using SnakeGame.Core.Foods;

namespace SnakeGame.Core;

/// <summary>
/// Trạng thái một ván tại một tick, chỉ gồm dữ liệu thuần nên serialize được bằng <c>System.Text.Json</c>.
/// Dùng cho LAN: máy chủ chạy <see cref="GameEngine.Tick"/> rồi gửi snapshot, máy khách áp vào engine của mình để vẽ.
/// </summary>
/// <remarks>
/// Tạo bằng <see cref="GameEngine.CreateSnapshot"/>, áp bằng <see cref="GameEngine.ApplySnapshot"/>.
/// Gửi qua mạng thì dùng <see cref="ToJson"/> (một dòng, enum ghi bằng tên) và <see cref="FromJson"/>.
/// Chưa có hiệu ứng có thời hạn của rắn và <see cref="Food.Effect"/>: máy khách chỉ vẽ, không tự chạy luật.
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
    IReadOnlyList<Point> Walls)
{
    /// <summary>Phiên bản định dạng. Tăng lên khi đổi cấu trúc, để hai máy khác phiên bản nhận ra nhau.</summary>
    public const int CurrentVersion = 1;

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

/// <summary>Trạng thái một rắn trong <see cref="GameSnapshot"/>. <see cref="Body"/> tính từ đầu tới đuôi.</summary>
public sealed record SnakeSnapshot(
    int Id,
    IReadOnlyList<Point> Body,
    Direction Direction,
    bool IsAlive,
    int Score,
    int PendingGrowth);

/// <summary>Một quả mồi trong <see cref="GameSnapshot"/>.</summary>
public sealed record FoodSnapshot(Point Position, FoodType Type, int Points, int Growth, int? PairId);
