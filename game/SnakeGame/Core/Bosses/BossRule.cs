using SnakeGame.Core.Modes;

namespace SnakeGame.Core.Bosses;

/// <summary>Giai đoạn trong máy trạng thái của boss.</summary>
public enum BossPhase
{
    /// <summary>Chờ: đầu ván (cho người chơi làm quen), hoặc boss không có đòn nào.</summary>
    Idle,

    /// <summary>Báo trước: <see cref="BossRule.WarningCells"/> nhấp nháy, chưa gây sát thương.</summary>
    Warning,

    /// <summary>Tấn công: <see cref="BossRule.DangerCells"/> đang gây sát thương.</summary>
    Attacking,

    /// <summary>Hồi chiêu: nghỉ giữa hai đòn.</summary>
    Cooldown,
}

/// <summary>
/// Chế độ Đánh boss: một boss 2 × 2 ô đứng trên bàn, lần lượt ra các đòn trong <see cref="Attacks"/>.
/// Mỗi đòn đi qua máy trạng thái <b>Chờ → Báo trước → Tấn công → Hồi chiêu</b>, nên người chơi luôn thấy trước
/// ô sắp bị đánh.
/// </summary>
/// <remarks>
/// <para>Giao diện lấy rule này bằng <c>game.Rules.OfType&lt;BossRule&gt;().FirstOrDefault()</c>; không có thì ván
/// không phải chế độ boss. Đọc <see cref="Boss"/>, <see cref="WarningCells"/>, <see cref="DangerCells"/> để vẽ,
/// nghe <see cref="AttackWarning"/>, <see cref="BossDamaged"/>… để phát âm thanh.</para>
/// <para>Phần 1 (#37) mới có khung: đặt boss, máy trạng thái, trừ máu. Sát thương lên rắn, đâm vào boss, mồi đạn
/// và đạn bay làm ở phần 2.</para>
/// </remarks>
public sealed class BossRule : IGameRule
{
    private static readonly HashSet<Point> NoCells = new();

    private readonly List<IBossAttack> _attacks;
    private HashSet<Point> _warningCells = NoCells;
    private HashSet<Point> _dangerCells = NoCells;
    private int _nextAttack;

    public BossRule()
        : this(BossAttacks.CreateDefault())
    {
    }

    public BossRule(IEnumerable<IBossAttack> attacks)
    {
        ArgumentNullException.ThrowIfNull(attacks);
        _attacks = attacks.ToList();
    }

    public string Ten => "Đánh boss";

    /// <summary>Máu của boss lúc đầu ván. Mặc định 10.</summary>
    public int MaxHealth { get; init; } = 10;

    /// <summary>Thời gian chờ trước đòn đầu tiên. Mặc định 3 giây.</summary>
    public double StartDelaySeconds { get; init; } = 3;

    /// <summary>Thời gian nghỉ giữa hai đòn. Mặc định 2 giây.</summary>
    public double CooldownSeconds { get; init; } = 2;

    /// <summary>Không đặt boss gần đầu rắn hơn ngần này ô (tính cả đường chéo), để rắn không đâm vào ngay. Mặc định 3.</summary>
    public int SafeRadius { get; init; } = 3;

    /// <summary>Các đòn, boss dùng lần lượt rồi quay lại đòn đầu.</summary>
    public IReadOnlyList<IBossAttack> Attacks => _attacks;

    /// <summary>Boss của ván, có từ lúc bắt đầu ván (<see cref="OnStart"/>); trước đó là null.</summary>
    public Boss? Boss { get; private set; }

    /// <summary>Giai đoạn hiện tại của máy trạng thái.</summary>
    public BossPhase Phase { get; private set; } = BossPhase.Idle;

    /// <summary>Số tick còn lại của giai đoạn hiện tại.</summary>
    public int PhaseTicksLeft { get; private set; }

    /// <summary>Đòn đang báo trước hoặc đang đánh; null khi chờ hoặc hồi chiêu.</summary>
    public IBossAttack? CurrentAttack { get; private set; }

    /// <summary>Các ô đang báo trước (sắp bị đánh). Rỗng khi không ở giai đoạn <see cref="BossPhase.Warning"/>.</summary>
    public IReadOnlySet<Point> WarningCells => _warningCells;

    /// <summary>Các ô đang gây sát thương. Rỗng khi không ở giai đoạn <see cref="BossPhase.Attacking"/>.</summary>
    public IReadOnlySet<Point> DangerCells => _dangerCells;

    /// <summary>Boss bắt đầu báo trước một đòn (ô cảnh báo vừa hiện).</summary>
    public event EventHandler<BossAttackEventArgs>? AttackWarning;

    /// <summary>Đòn bắt đầu gây sát thương.</summary>
    public event EventHandler<BossAttackEventArgs>? AttackStarted;

    /// <summary>Boss bị trừ máu.</summary>
    public event EventHandler<BossDamagedEventArgs>? BossDamaged;

    /// <summary>Boss hết máu. Gọi trước khi engine báo hết ván.</summary>
    public event EventHandler<BossDamagedEventArgs>? BossDefeated;

    public void OnStart(GameEngine game)
    {
        Boss = new Boss(ChoosePosition(game), MaxHealth);
        _nextAttack = 0;
        ClearCells();
        CurrentAttack = null;
        Phase = BossPhase.Idle;
        PhaseTicksLeft = TicksFor(game, StartDelaySeconds);
    }

    public void OnTick(GameEngine game)
    {
        if (Boss is null || Boss.IsDefeated || game.State != GameState.Playing)
        {
            return;
        }

        PhaseTicksLeft--;
        if (PhaseTicksLeft > 0)
        {
            return;
        }

        switch (Phase)
        {
            case BossPhase.Idle:
            case BossPhase.Cooldown:
                BeginWarning(game);
                break;
            case BossPhase.Warning:
                BeginAttack(game);
                break;
            case BossPhase.Attacking:
                EndAttack(game);
                break;
        }
    }

    /// <summary>
    /// Trừ <paramref name="damage"/> máu của boss. Hết máu thì boss thua: xoá ô cảnh báo, ô nguy hiểm và kết thúc ván,
    /// người thắng là <paramref name="attacker"/> (rắn ra đòn cuối). Boss đã hết máu thì không làm gì.
    /// </summary>
    public void DamageBoss(GameEngine game, int damage, Snake? attacker = null)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage);
        if (Boss is null || Boss.IsDefeated)
        {
            return;
        }

        Boss.Health = Math.Max(0, Boss.Health - damage);
        var args = new BossDamagedEventArgs(damage, Boss.Health, attacker);
        BossDamaged?.Invoke(this, args);

        if (Boss.IsDefeated)
        {
            ClearCells();
            CurrentAttack = null;
            Phase = BossPhase.Idle;
            PhaseTicksLeft = 0;
            BossDefeated?.Invoke(this, args);
            game.EndGame(attacker);
        }
    }

    /// <summary>Đổi <paramref name="seconds"/> giây sang số tick theo tốc độ hiện tại của ván, tối thiểu 1 tick.</summary>
    public static int TicksFor(GameEngine game, double seconds)
    {
        ArgumentNullException.ThrowIfNull(game);
        return Math.Max(1, (int)Math.Ceiling(seconds * 1000 / game.Interval));
    }

    private void BeginWarning(GameEngine game)
    {
        if (_attacks.Count == 0)
        {
            Phase = BossPhase.Idle;
            PhaseTicksLeft = TicksFor(game, CooldownSeconds);
            return;
        }

        var attack = _attacks[_nextAttack];
        _nextAttack = (_nextAttack + 1) % _attacks.Count;

        var cells = attack.ChooseCells(game, Boss!)
            .Where(p => game.Grid.Contains(p) && !Boss!.Contains(p))
            .ToHashSet();
        if (cells.Count == 0)
        {
            // Đòn không chọn được ô nào: bỏ lượt, nghỉ rồi thử đòn kế tiếp.
            Phase = BossPhase.Cooldown;
            PhaseTicksLeft = TicksFor(game, CooldownSeconds);
            return;
        }

        CurrentAttack = attack;
        _warningCells = cells;
        Phase = BossPhase.Warning;
        PhaseTicksLeft = TicksFor(game, attack.WarningSeconds);
        AttackWarning?.Invoke(this, new BossAttackEventArgs(attack, _warningCells));
    }

    private void BeginAttack(GameEngine game)
    {
        var attack = CurrentAttack!;
        _dangerCells = _warningCells;
        _warningCells = NoCells;
        Phase = BossPhase.Attacking;
        PhaseTicksLeft = TicksFor(game, attack.ActiveSeconds);
        AttackStarted?.Invoke(this, new BossAttackEventArgs(attack, _dangerCells));
    }

    private void EndAttack(GameEngine game)
    {
        ClearCells();
        CurrentAttack = null;
        Phase = BossPhase.Cooldown;
        PhaseTicksLeft = TicksFor(game, CooldownSeconds);
    }

    private void ClearCells()
    {
        _warningCells = NoCells;
        _dangerCells = NoCells;
    }

    /// <summary>
    /// Chọn chỗ đặt boss: khối 2 × 2 gần giữa bàn nhất, nằm trọn trong bàn, không đè tường hay thân rắn,
    /// và cách đầu mọi rắn quá <see cref="SafeRadius"/> ô. Bàn quá chật thì bỏ điều kiện cách đầu rắn.
    /// </summary>
    private Point ChoosePosition(GameEngine game)
    {
        var occupied = new HashSet<Point>(game.Walls);
        foreach (var snake in game.Snakes.Where(s => s.IsAlive))
        {
            occupied.UnionWith(snake.Body);
        }

        return FindNearestCenter(game, p => !IsNearHead(game, p, SafeRadius) && Fits(p))
            ?? FindNearestCenter(game, Fits)
            ?? new Point(Math.Max(0, (game.Grid.Width - Bosses.Boss.Size) / 2), Math.Max(0, (game.Grid.Height - Bosses.Boss.Size) / 2));

        bool Fits(Point position) => Bosses.Boss.CellsAt(position).All(c => !occupied.Contains(c));
    }

    // Duyệt mọi góc trên bên trái hợp lệ, lấy khối có tâm gần tâm bàn nhất (so bằng toạ độ nhân đôi để khỏi dùng số thực).
    private static Point? FindNearestCenter(GameEngine game, Func<Point, bool> isValid)
    {
        int width = game.Grid.Width;
        int height = game.Grid.Height;
        Point? best = null;
        int bestDistance = int.MaxValue;
        for (int y = 0; y + Bosses.Boss.Size <= height; y++)
        {
            for (int x = 0; x + Bosses.Boss.Size <= width; x++)
            {
                var position = new Point(x, y);
                if (!isValid(position))
                {
                    continue;
                }

                int dx = 2 * x + Bosses.Boss.Size - width;
                int dy = 2 * y + Bosses.Boss.Size - height;
                int distance = dx * dx + dy * dy;
                if (distance < bestDistance)
                {
                    best = position;
                    bestDistance = distance;
                }
            }
        }

        return best;
    }

    // Khối boss đặt ở position có ô nào trong vòng radius ô quanh đầu một rắn còn sống không.
    private static bool IsNearHead(GameEngine game, Point position, int radius) =>
        Bosses.Boss.CellsAt(position).Any(c => WallGrowRule.IsNearHead(game, c, radius));
}

/// <summary>Dữ liệu của sự kiện <see cref="BossRule.AttackWarning"/> và <see cref="BossRule.AttackStarted"/>.</summary>
public class BossAttackEventArgs : EventArgs
{
    public BossAttackEventArgs(IBossAttack attack, IReadOnlySet<Point> cells)
    {
        Attack = attack;
        Cells = cells;
    }

    public IBossAttack Attack { get; }

    /// <summary>Các ô của đòn (ô cảnh báo hoặc ô nguy hiểm).</summary>
    public IReadOnlySet<Point> Cells { get; }
}

/// <summary>Dữ liệu của sự kiện <see cref="BossRule.BossDamaged"/> và <see cref="BossRule.BossDefeated"/>.</summary>
public class BossDamagedEventArgs : EventArgs
{
    public BossDamagedEventArgs(int damage, int health, Snake? attacker)
    {
        Damage = damage;
        Health = health;
        Attacker = attacker;
    }

    /// <summary>Số máu vừa bị trừ.</summary>
    public int Damage { get; }

    /// <summary>Máu còn lại sau khi trừ.</summary>
    public int Health { get; }

    /// <summary>Rắn gây sát thương, null nếu không rõ.</summary>
    public Snake? Attacker { get; }
}
