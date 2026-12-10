namespace SnakeGame.Core.Foods;

/// <summary>
/// Bất tử ngắn sau khi khiên vỡ: trong <see cref="Seconds"/> giây rắn không chết vì va chạm (đụng gì thì đứng yên tại chỗ
/// như lúc khiên đỡ) và không chết vì đòn boss. Người chơi có thời gian đổi hướng, tránh cảnh khiên vừa vỡ vì đâm tường
/// mà tick sau vẫn đâm tiếp rồi chết luôn.
/// </summary>
/// <remarks>Giao diện vẽ rắn nhấp nháy khi <c>snake.HasEffect&lt;InvincibleEffect&gt;()</c>.</remarks>
public sealed class InvincibleEffect : TimedEffect
{
    /// <summary>Thời gian bất tử sau khi khiên vỡ.</summary>
    public const double Seconds = 2;

    public InvincibleEffect(int durationTicks)
        : base(durationTicks)
    {
    }

    public override string Ten => "Bất tử";

    /// <summary>Tạo hiệu ứng dài <see cref="Seconds"/> giây theo tốc độ hiện tại của ván.</summary>
    public static InvincibleEffect For(GameEngine game)
    {
        ArgumentNullException.ThrowIfNull(game);
        return new InvincibleEffect(Math.Max(1, (int)Math.Ceiling(Seconds * 1000 / game.Interval)));
    }

    public override bool OnCollision(GameEngine game, Snake snake, Collision collision)
    {
        snake.NextHead = snake.Head;
        return true;
    }
}
