namespace SnakeGame.Core.Foods;

/// <summary>
/// Hiệu ứng băng khi chơi một mình: ván chạy chậm lại (<see cref="SpeedFactor"/>) trong khoảng 5 giây,
/// giúp người chơi thở khi rắn đã dài và nhanh.
/// </summary>
public sealed class IceEffect : TimedEffect
{
    /// <summary>Hệ số nhân với Interval khi có băng (1,5 ⇒ chậm hơn 1,5 lần).</summary>
    public const double SpeedFactor = 1.5;

    /// <summary>Thời gian làm chậm (giây, tính theo tốc độ lúc đã chậm lại).</summary>
    public const double DurationSeconds = 5;

    public IceEffect(int durationTicks)
        : base(durationTicks)
    {
    }

    public override string Ten => "Băng";

    public override double SpeedMultiplier => SpeedFactor;

    /// <summary>Số tick để băng kéo dài khoảng <see cref="DurationSeconds"/> giây thật (mỗi tick đã dài ra).</summary>
    public static int DurationTicksFor(GameSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return settings.SecondsToTicks(DurationSeconds / SpeedFactor);
    }
}

/// <summary>
/// Hiệu ứng đóng băng khi chơi nhiều người: rắn đứng yên trong khoảng 2 giây, bỏ qua phím bấm,
/// nhưng vẫn là chướng ngại nên rắn khác đâm vào vẫn chết.
/// </summary>
public sealed class FrozenEffect : TimedEffect
{
    /// <summary>Thời gian bị đóng băng (giây).</summary>
    public const double DurationSeconds = 2;

    public FrozenEffect(int durationTicks)
        : base(durationTicks)
    {
    }

    public override string Ten => "Đóng băng";

    public override bool Freezes => true;

    /// <summary>Số tick đóng băng ứng với <see cref="DurationSeconds"/> giây.</summary>
    public static int DurationTicksFor(GameSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return settings.SecondsToTicks(DurationSeconds);
    }
}

/// <summary>
/// Tác dụng của mồi băng. Còn đối thủ sống thì đóng băng tất cả đối thủ (<see cref="FrozenEffect"/>);
/// chơi một mình (hoặc đối thủ đã chết hết) thì làm chậm ván (<see cref="IceEffect"/>).
/// </summary>
public sealed class IceFoodEffect : IFoodEffect
{
    public string Ten => "Băng";

    public void Apply(GameEngine game, Snake snake, Food food)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(snake);

        var opponents = game.Snakes.Where(s => s != snake && s.IsAlive).ToList();
        if (opponents.Count == 0)
        {
            game.AddEffect(snake, new IceEffect(IceEffect.DurationTicksFor(game.Settings)));
            return;
        }

        foreach (var opponent in opponents)
        {
            game.AddEffect(opponent, new FrozenEffect(FrozenEffect.DurationTicksFor(game.Settings)));
        }
    }
}
