namespace SnakeGame.Core.Foods;

/// <summary>
/// Hiệu ứng khiên: đỡ được <b>một</b> lần va chạm (tường, chướng ngại, thân mình, thân rắn khác, đối đầu).
/// Khi đỡ, khiên vỡ, rắn đứng yên ở tick đó và được <see cref="InvincibleEffect"/> (bất tử 2 giây, nhấp nháy) để kịp đổi hướng.
/// </summary>
/// <remarks>
/// Khiên không tự hết hạn theo thời gian, chỉ mất khi đã đỡ một lần. Ăn thêm mồi khiên khi đang có khiên thì không cộng dồn.
/// Giao diện vẽ viền quanh rắn khi <c>snake.HasEffect&lt;ShieldEffect&gt;()</c>.
/// </remarks>
public sealed class ShieldEffect : TimedEffect
{
    /// <summary>Thời hạn "vô tận": khiên chỉ mất khi đã đỡ va chạm.</summary>
    public const int UntilUsed = int.MaxValue;

    public ShieldEffect()
        : base(UntilUsed)
    {
    }

    public override string Ten => "Khiên";

    public override bool OnCollision(GameEngine game, Snake snake, Collision collision)
    {
        snake.NextHead = snake.Head;
        Break(game, snake, this);
        return true;
    }

    /// <summary>Khiên vỡ: gỡ khiên rồi cho rắn bất tử <see cref="InvincibleEffect.Seconds"/> giây.</summary>
    public static void Break(GameEngine game, Snake snake, ShieldEffect shield)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(snake);
        game.RemoveEffect(snake, shield);
        game.AddEffect(snake, InvincibleEffect.For(game));
    }
}
