using System.Text.Json;
using System.Text.Json.Serialization;
using SnakeGame.Core;

namespace SnakeGame.Network;

/// <summary>Các loại thông điệp gửi qua LAN.</summary>
public enum LanMessageType
{
    /// <summary>Máy khách chào máy chủ ngay sau khi kết nối (kèm <see cref="LanMessage.Name"/>).</summary>
    Hello,

    /// <summary>Máy chủ trả lời Hello, cho biết máy khách điều khiển rắn nào (<see cref="LanMessage.PlayerId"/>).</summary>
    Welcome,

    /// <summary>Máy khách gửi phím bấm (<see cref="LanMessage.Move"/>).</summary>
    Input,

    /// <summary>Máy chủ gửi toàn bộ trạng thái ván sau mỗi tick (<see cref="LanMessage.Snapshot"/>).</summary>
    State,

    /// <summary>Đo độ trễ: gửi <see cref="LanMessage.Time"/>, bên kia trả lại nguyên giá trị bằng <see cref="Pong"/>.</summary>
    Ping,

    Pong,

    /// <summary>Báo rời phòng trước khi đóng kết nối.</summary>
    Bye,

    /// <summary>
    /// Máy chủ báo hết ván, ngay sau gói <see cref="State"/> cuối. <see cref="LanMessage.PlayerId"/> là rắn thắng,
    /// null là hoà.
    /// </summary>
    Result,

    /// <summary>Máy khách đã bấm "Chơi lại", máy chủ có thể bắt đầu ván mới.</summary>
    Ready,
}

/// <summary>
/// Một thông điệp LAN. Mỗi thông điệp là <b>một dòng JSON</b> (xem <see cref="ToJson"/>), gửi qua TCP bằng
/// <see cref="LineConnection"/>. Chỉ các trường dùng cho loại đó mới có giá trị, các trường khác để null và không ghi ra.
/// </summary>
public sealed record LanMessage(LanMessageType Type)
{
    /// <summary>Tuỳ chọn JSON: enum ghi bằng tên (giống <see cref="GameSnapshot"/>), bỏ các trường null cho gói tin gọn.</summary>
    public static JsonSerializerOptions JsonOptions { get; } = new(GameSnapshot.JsonOptions)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    /// <summary>Tên người chơi (Hello).</summary>
    public string? Name { get; init; }

    /// <summary>Số thứ tự rắn máy khách điều khiển (Welcome).</summary>
    public int? PlayerId { get; init; }

    /// <summary>Hướng muốn đi (Input).</summary>
    public Direction? Move { get; init; }

    /// <summary>Trạng thái ván (State).</summary>
    public GameSnapshot? Snapshot { get; init; }

    /// <summary>Mốc thời gian tính bằng mili giây của bên gửi Ping; Pong trả lại nguyên giá trị.</summary>
    public long? Time { get; init; }

    public static LanMessage Hello(string name) => new(LanMessageType.Hello) { Name = name };

    public static LanMessage Welcome(int playerId) => new(LanMessageType.Welcome) { PlayerId = playerId };

    public static LanMessage Input(Direction move) => new(LanMessageType.Input) { Move = move };

    public static LanMessage State(GameSnapshot snapshot) => new(LanMessageType.State) { Snapshot = snapshot };

    public static LanMessage Ping(long time) => new(LanMessageType.Ping) { Time = time };

    public static LanMessage Pong(long time) => new(LanMessageType.Pong) { Time = time };

    public static LanMessage Bye() => new(LanMessageType.Bye);

    public static LanMessage Result(int? winnerId) => new(LanMessageType.Result) { PlayerId = winnerId };

    public static LanMessage Ready() => new(LanMessageType.Ready);

    /// <summary>JSON một dòng (không có ký tự xuống dòng bên trong).</summary>
    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);

    /// <summary>Đọc thông điệp từ một dòng JSON. Sai định dạng thì báo <see cref="JsonException"/>.</summary>
    public static LanMessage FromJson(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        return JsonSerializer.Deserialize<LanMessage>(json, JsonOptions)
            ?? throw new JsonException("Thông điệp rỗng.");
    }
}
