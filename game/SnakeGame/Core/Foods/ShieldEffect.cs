namespace SnakeGame.Core.Foods;

/// <summary>
/// Hiệu ứng khiên: đỡ được <b>một</b> lần va chạm (tường, chướng ngại, thân mình, thân rắn khác, đối đầu).
/// Khi đỡ, khiên vỡ và rắn đứng yên ở tick đó; người chơi phải đổi hướng ở tick sau, nếu không sẽ đâm lại.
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
        game.RemoveEffect(snake, this);
        return true;
    }
}
