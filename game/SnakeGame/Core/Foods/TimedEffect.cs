namespace SnakeGame.Core.Foods;

/// <summary>
/// Một hiệu ứng có thời hạn đang gắn trên rắn (tia chớp, băng, khiên, bóng ma…).
/// Thời hạn tính theo <b>số tick</b>, không theo đồng hồ, nên tạm dừng hay chơi qua LAN đều không bị lệch.
/// </summary>
/// <remarks>
/// Thêm hiệu ứng bằng <see cref="GameEngine.AddEffect"/>. Mỗi tick engine gọi <see cref="OnTick"/> rồi trừ
/// <see cref="RemainingTicks"/> đi 1; về 0 thì gỡ khỏi rắn và gọi <see cref="OnExpired"/>.
/// Rắn chỉ có tối đa một hiệu ứng mỗi loại: ăn lại cùng loại thì được làm mới thời hạn.
/// </remarks>
public abstract class TimedEffect
{
    protected TimedEffect(int durationTicks)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(durationTicks);
        DurationTicks = durationTicks;
        RemainingTicks = durationTicks;
    }

    /// <summary>Tên hiển thị trên HUD.</summary>
    public abstract string Ten { get; }

    /// <summary>Tổng thời hạn lúc mới nhận, dùng để HUD vẽ thanh thời gian còn lại.</summary>
    public int DurationTicks { get; internal set; }

    /// <summary>Số tick còn lại.</summary>
    public int RemainingTicks { get; internal set; }

    /// <summary>
    /// Nhân với khoảng cách giữa hai tick khi hiệu ứng còn hạn: nhỏ hơn 1 là nhanh hơn (tia chớp), lớn hơn 1 là chậm hơn (băng).
    /// Cả ván dùng chung một Timer nên hệ số của mọi rắn còn sống được nhân dồn vào <see cref="GameEngine.Interval"/>.
    /// </summary>
    public virtual double SpeedMultiplier => 1.0;

    /// <summary>Nhân với điểm của mồi rắn ăn được khi hiệu ứng còn hạn (tia chớp: x2).</summary>
    public virtual int ScoreMultiplier => 1;

    /// <summary>
    /// <c>true</c> thì rắn bị đóng băng: đứng yên, bỏ qua lệnh điều khiển, nhưng vẫn là chướng ngại cho rắn khác.
    /// </summary>
    public virtual bool Freezes => false;

    /// <summary>Gọi một lần ngay khi rắn nhận hiệu ứng (hoặc được làm mới thời hạn).</summary>
    public virtual void OnApplied(GameEngine game, Snake snake)
    {
    }

    /// <summary>Gọi cuối mỗi tick khi hiệu ứng còn hạn.</summary>
    public virtual void OnTick(GameEngine game, Snake snake)
    {
    }

    /// <summary>Gọi khi hết hạn, sau khi đã gỡ khỏi rắn. Dùng để trả lại trạng thái cũ.</summary>
    public virtual void OnExpired(GameEngine game, Snake snake)
    {
    }

    /// <summary>
    /// Engine hỏi hiệu ứng trước các <c>IGameRule</c>. Trả về <c>true</c> nếu hiệu ứng đã xử lý va chạm
    /// (ví dụ khiên đỡ đòn, bóng ma đi xuyên), khi đó rắn không chết và rule không được gọi.
    /// </summary>
    public virtual bool OnCollision(GameEngine game, Snake snake, Collision collision) => false;
}
