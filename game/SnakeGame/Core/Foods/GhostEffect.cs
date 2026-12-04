using SnakeGame.Core.Modes;

namespace SnakeGame.Core.Foods;

/// <summary>
/// Hiệu ứng bóng ma: trong khoảng 5 giây rắn đi xuyên thân mình, thân rắn khác, tường trong bàn,
/// và đi ra khỏi cạnh bàn thì hiện ở cạnh đối diện (như chế độ Không viền). Không đi xuyên boss.
/// </summary>
/// <remarks>
/// Chỉ bảo vệ chủ của nó: rắn khác đâm vào rắn bóng ma vẫn chết, vì rắn bóng ma vẫn chiếm ô trên bàn.
/// Khi hết hạn mà đầu đang nằm trong thân thì không sao, chỉ ô đầu sắp đi vào mới bị xét va chạm.
/// Giao diện vẽ rắn mờ đi khi <c>snake.HasEffect&lt;GhostEffect&gt;()</c>.
/// </remarks>
public sealed class GhostEffect : TimedEffect
{
    /// <summary>Thời gian bóng ma (giây).</summary>
    public const double DurationSeconds = 5;

    public GhostEffect(int durationTicks)
        : base(durationTicks)
    {
    }

    public override string Ten => "Bóng ma";

    /// <summary>Số tick ứng với <see cref="DurationSeconds"/> giây.</summary>
    public static int DurationTicksFor(GameSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return settings.SecondsToTicks(DurationSeconds);
    }

    public override bool OnCollision(GameEngine game, Snake snake, Collision collision)
    {
        // Boss không phải tường: đâm vào vẫn chết (khiên đỡ được), như trúng đòn boss.
        if (collision.Type == CollisionType.RuleObstacle)
        {
            return false;
        }

        if (collision.Type == CollisionType.Wall)
        {
            snake.NextHead = BorderlessRule.Wrap(snake.NextHead, game.Grid);
        }

        // Thân, tường trong bàn, đối đầu: đi xuyên, giữ nguyên NextHead.
        return true;
    }
}
