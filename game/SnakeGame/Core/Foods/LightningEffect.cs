namespace SnakeGame.Core.Foods;

/// <summary>
/// Hiệu ứng tia chớp: ván chạy nhanh hơn (<see cref="SpeedFactor"/>) và mồi rắn ăn được tính điểm x2 cho tới khi hết hạn.
/// Vừa thưởng vừa thử thách: điểm cao hơn nhưng khó điều khiển hơn.
/// </summary>
public sealed class LightningEffect : TimedEffect
{
    /// <summary>Hệ số nhân với Interval khi có tia chớp (0,6 ⇒ nhanh hơn khoảng 1,7 lần).</summary>
    public const double SpeedFactor = 0.6;

    /// <summary>Hệ số nhân điểm khi có tia chớp.</summary>
    public const int PointsFactor = 2;

    /// <summary>Thời gian tia chớp kéo dài (giây, tính theo tốc độ lúc đã tăng).</summary>
    public const double DurationSeconds = 5;

    public LightningEffect(int durationTicks)
        : base(durationTicks)
    {
    }

    public override string Ten => "Tia chớp";

    public override double SpeedMultiplier => SpeedFactor;

    public override int ScoreMultiplier => PointsFactor;

    /// <summary>
    /// Số tick để tia chớp kéo dài khoảng <see cref="DurationSeconds"/> giây thật. Vì mỗi tick đã ngắn lại theo
    /// <see cref="SpeedFactor"/> nên cần nhiều tick hơn so với <see cref="GameSettings.SecondsToTicks"/>.
    /// </summary>
    public static int DurationTicksFor(GameSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return settings.SecondsToTicks(DurationSeconds / SpeedFactor);
    }
}
