namespace SnakeGame.Core.Foods;

/// <summary>
/// Tác dụng chung của các mồi gắn hiệu ứng có thời hạn: ăn mồi thì rắn nhận một <see cref="TimedEffect"/> mới.
/// Ví dụ mồi tia chớp: <c>new GrantEffect("Tia chớp", () =&gt; new LightningEffect(ticks))</c>.
/// </summary>
public sealed class GrantEffect : IFoodEffect
{
    private readonly Func<TimedEffect> _create;

    public GrantEffect(string ten, Func<TimedEffect> create)
    {
        ArgumentNullException.ThrowIfNull(ten);
        ArgumentNullException.ThrowIfNull(create);
        Ten = ten;
        _create = create;
    }

    public string Ten { get; }

    public void Apply(GameEngine game, Snake snake, Food food) => game.AddEffect(snake, _create());
}
