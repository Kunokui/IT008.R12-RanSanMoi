using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Core.Bosses;

/// <summary>Giai đoạn trong máy trạng thái của boss.</summary>
public enum BossPhase
{
    /// <summary>Chờ: đầu ván (cho người chơi làm quen), hoặc boss không có đòn nào.</summary>
    Idle,

    /// <summary>Báo trước: <see cref="BossRule.WarningCells"/> nhấp nháy, chưa gây sát thương.</summary>
    Warning,

    /// <summary>Tấn công: rắn có đầu nằm trong <see cref="BossRule.DangerCells"/> thì chết (khiên đỡ được).</summary>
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
/// <para><b>Mồi đạn:</b> trên bàn luôn có <see cref="BulletFoodTarget"/> mồi đạn (<see cref="FoodType.Bullet"/>, không đè
/// lên boss; mặc định nửa số mồi người chơi chọn, từ 1 tới <see cref="MaxBulletFood"/>). Rắn ăn vào
/// thì dài thêm 1 đốt, +1 điểm như mồi thường, và đầu rắn tự bắn một viên đạn (<see cref="Bullets"/>) theo hướng
/// đang đi, không cần phím riêng nên bot cũng chơi được. Đạn tự bay về phía boss nên viên nào cũng trúng.</para>
/// <para><b>Di chuyển:</b> boss đi chéo, mỗi <see cref="MoveSeconds"/> giây một ô; sắp đụng cạnh bàn, tường hay thân
/// rắn thì bật lại như logo DVD (đổi dấu hướng theo trục bị chặn) và tăng <see cref="Bosses.Boss.Bounces"/>.
/// Mồi nằm dưới boss bị bỏ, engine và rule tự sinh lại chỗ khác.</para>
/// <para><b>Đâm vào boss:</b> ô boss là vật cản (<see cref="IsObstacle"/>): đầu rắn đi vào thì chết như đâm tường,
/// khiên đỡ được (rắn đứng lại một tick), bóng ma không đi xuyên. Mồi, tường của Mọc tường, cổng không sinh vào ô boss.</para>
/// <para><b>Nổi giận:</b> boss còn dưới một nửa máu (<see cref="Bosses.Boss.IsEnraged"/>) thì đi nhanh gấp
/// <see cref="EnragedMoveSpeedup"/> lần, đạn chỉ còn <see cref="EnragedBulletDamagePercent"/> phần trăm sát thương, nghỉ giữa hai đòn chia cho <see cref="EnragedCooldownSpeedup"/>, báo trước chia
/// cho <see cref="EnragedSpeedup"/> (còn 0,8 giây, không dưới <see cref="MinWarningTicks"/> tick); thời gian đòn gây sát thương giữ nguyên. Các đòn tự đọc
/// <see cref="Bosses.Boss.IsEnraged"/> để đánh to hơn và chặn trước mặt người chơi (xem từng đòn).</para>
/// <para><b>Trúng đòn:</b> suốt giai đoạn Tấn công, rắn còn sống có <b>đầu</b> nằm trong <see cref="DangerCells"/>
/// thì chết (thân nằm trong vùng thì không sao). Rắn có khiên thì khiên vỡ thay, và được che suốt đòn đó (đứng yên trong vùng cũng không chết ở các tick
/// sau của cùng đòn). Bóng ma không che được: bóng ma chỉ đi xuyên vật cản, không né được đòn đánh trúng ô.</para>
/// <para><b>LAN:</b> boss, ô cảnh báo, ô nguy hiểm, đạn nằm trong <see cref="GameSnapshot.Boss"/>.</para>
/// </remarks>
public sealed class BossRule : IGameRule
{
    private static readonly HashSet<Point> NoCells = new();

    private readonly List<IBossAttack> _attacks;
    private readonly List<Bullet> _bullets = new();
    private readonly HashSet<Snake> _shieldedThisAttack = new();
    private HashSet<Point> _warningCells = NoCells;
    private HashSet<Point> _dangerCells = NoCells;
    private int _nextAttack;
    private double _moveProgressMs;
    private int _damageCarry; // Phần sát thương lẻ (tính theo phần trăm) khi đạn bị giảm lúc nổi giận, chờ đủ 100 thì trừ 1 máu.
    private int _dx = 1;
    private int _dy = 1;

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

    /// <summary>Mọi rắn cùng đánh boss: rắn chết thì đồng đội chơi tiếp, không phân thắng thua giữa các rắn.</summary>
    public bool IsCooperative => true;

    /// <summary>
    /// Máu của boss lúc đầu ván. Mặc định 50: 10 thì trận quá ngắn (bài 7 trong ghi chú báo cáo); 20, 30 vẫn hết nhanh
    /// khi đạn mạnh lên theo độ dài rắn (<see cref="DamageFor"/>).
    /// </summary>
    public int MaxHealth { get; init; } = 50;

    /// <summary>Thời gian chờ trước đòn đầu tiên. Mặc định 3 giây.</summary>
    public double StartDelaySeconds { get; init; } = 3;

    /// <summary>Thời gian nghỉ giữa hai đòn. Mặc định 1,5 giây.</summary>
    public double CooldownSeconds { get; init; } = 1.5;

    /// <summary>Không đặt boss gần đầu rắn hơn ngần này ô (tính cả đường chéo), để rắn không đâm vào ngay. Mặc định 3.</summary>
    public int SafeRadius { get; init; } = 3;

    /// <summary>Số ô đạn bay mỗi tick. Mặc định 2, nhanh hơn rắn nên rắn không đuổi kịp đạn của mình.</summary>
    public int BulletSpeed { get; init; } = 2;

    /// <summary>
    /// Số mồi đạn luôn có trên bàn, ghi đè cách tính mặc định. Mặc định <c>null</c>: xem <see cref="BulletFoodTarget"/>.
    /// </summary>
    public int? BulletFoodCount { get; init; }

    /// <summary>
    /// Số mồi đạn nhiều nhất khi tính theo số mồi đã chọn. Mặc định 3: chọn 10 mồi không thành 10 mồi đạn phủ kín bàn
    /// (đạn giờ còn mạnh lên theo độ dài rắn, nhiều mồi đạn quá thì boss chết quá nhanh).
    /// </summary>
    public int MaxBulletFood { get; init; } = 3;

    /// <summary>
    /// Số mồi đạn trên bàn của ván này: <see cref="BulletFoodCount"/> nếu có, không thì nửa số mồi đã chọn (làm tròn lên),
    /// ít nhất 1, nhiều nhất <see cref="MaxBulletFood"/>. Chọn 1, 3, 5, 7, 10 mồi thì có 1, 2, 3, 3, 3 mồi đạn.
    /// </summary>
    public int BulletFoodTarget(GameSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return BulletFoodCount ?? Math.Clamp((settings.FoodCount + 1) / 2, 1, Math.Max(1, MaxBulletFood));
    }

    /// <summary>Sát thương gốc của một viên đạn, nhân với bậc độ dài (<see cref="DamageFor"/>). Mặc định 1.</summary>
    public int BulletDamage { get; init; } = 1;

    /// <summary>
    /// Cứ mỗi bấy nhiêu đốt rắn thì đạn mạnh thêm một bậc. Mặc định 3: rắn dài 3–5 bắn 1 sát thương, 6–8 bắn 2,
    /// 9–11 bắn 3… Rắn càng dài càng khó né đòn, nên bù lại bằng đạn mạnh hơn. 0 thì đạn luôn bằng <see cref="BulletDamage"/>.
    /// </summary>
    public int LengthPerDamage { get; init; } = 3;

    /// <summary>Sát thương của viên đạn <paramref name="snake"/> bắn ra lúc này: <c>BulletDamage × max(1, độ dài / LengthPerDamage)</c>.</summary>
    public int DamageFor(Snake snake)
    {
        ArgumentNullException.ThrowIfNull(snake);
        int level = LengthPerDamage > 0 ? Math.Max(1, snake.Length / LengthPerDamage) : 1;
        return BulletDamage * level;
    }

    /// <summary>Mỗi bao nhiêu giây boss đi một ô (chéo). Mặc định 0,4 giây; 0 thì boss đứng yên.</summary>
    public double MoveSeconds { get; init; } = 0.4;

    /// <summary>
    /// Khi boss nổi giận (dưới một nửa máu), thời gian báo trước chia cho số này. Mặc định 1,875 (báo trước 1,5 giây
    /// còn 0,8 giây). Thời gian đòn gây sát thương không đổi. Ván chậm vẫn có ít nhất <see cref="MinWarningTicks"/> tick.
    /// </summary>
    public double EnragedSpeedup { get; init; } = 1.875;

    /// <summary>
    /// Báo trước ít nhất bao nhiêu tick, dù thời gian báo trước tính ra ít hơn. Mặc định 6. Né cần cả thời gian nhìn
    /// (tính bằng giây) lẫn số bước rắn đi được (tính bằng tick): ván Chậm 200 ms thì 0,8 giây chỉ có 4 bước, chưa đủ
    /// thoát khỏi khối đá 3 × 3 rồi rẽ, nên ván chậm lại khó hơn ván nhanh. Sàn 6 tick giữ cho ván Chậm không khó hơn.
    /// </summary>
    public int MinWarningTicks { get; init; } = 6;

    /// <summary>
    /// Khi boss nổi giận, boss đi nhanh gấp bao nhiêu lần. Mặc định 2,55: lúc đầu 1,7, ngày 13/12 tăng thêm 1,5 lần
    /// (1,7 × 1,5) cho nửa sau trận gấp hơn.
    /// </summary>
    public double EnragedMoveSpeedup { get; init; } = 2.55;

    /// <summary>
    /// Khi boss nổi giận, đạn trúng boss chỉ gây bao nhiêu phần trăm sát thương. Mặc định 50 (một nửa).
    /// Máu là số nguyên nên phần lẻ được cộng dồn: đạn 1 sát thương thì cứ 2 viên trúng boss mất 1 máu.
    /// </summary>
    public int EnragedBulletDamagePercent { get; init; } = 50;

    /// <summary>Khi boss nổi giận, thời gian nghỉ giữa hai đòn chia cho số này. Mặc định 2,5 (nghỉ 1,5 giây còn 0,6 giây).</summary>
    public double EnragedCooldownSpeedup { get; init; } = 2.5;

    /// <summary>Các viên đạn đang bay.</summary>
    public IReadOnlyList<Bullet> Bullets => _bullets;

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

    /// <summary>Boss vừa nổi giận: máu tụt xuống dưới một nửa (gọi một lần, sau <see cref="BossDamaged"/>).</summary>
    public event EventHandler<BossDamagedEventArgs>? BossEnraged;

    /// <summary>Boss hết máu. Gọi trước khi engine báo hết ván.</summary>
    public event EventHandler<BossDamagedEventArgs>? BossDefeated;

    /// <summary>Rắn vừa ăn mồi đạn và bắn ra một viên.</summary>
    public event EventHandler<BulletFiredEventArgs>? BulletFired;

    /// <summary>Rắn trúng đòn của boss: chết, hoặc khiên vỡ thay (<see cref="SnakeHitEventArgs.Blocked"/>).</summary>
    public event EventHandler<SnakeHitEventArgs>? SnakeHit;

    /// <summary>Tạo một mồi đạn ở ô <paramref name="position"/>: +1 điểm, +1 đốt như mồi thường.</summary>
    public static Food CreateBulletFood(Point position) => new(position, FoodType.Bullet);

    public void OnStart(GameEngine game)
    {
        Boss = new Boss(ChoosePosition(game), MaxHealth);
        _nextAttack = 0;
        _bullets.Clear();
        _damageCarry = 0;
        _shieldedThisAttack.Clear();
        ClearCells();
        CurrentAttack = null;
        Phase = BossPhase.Idle;
        PhaseTicksLeft = TicksFor(game, StartDelaySeconds);
        if (MoveSeconds > 0)
        {
            _dx = game.Random.Next(2) == 0 ? -1 : 1;
            _dy = game.Random.Next(2) == 0 ? -1 : 1;
            _moveProgressMs = 0;
        }

        EnsureBulletFood(game);
    }

    public void OnFoodEaten(GameEngine game, Snake snake, Food food)
    {
        if (food.Type != FoodType.Bullet || Boss is null || Boss.IsDefeated)
        {
            return;
        }

        // Đạn ra từ đầu rắn (ô vừa ăn mồi); cuối tick này đã bay BulletSpeed ô, nên luôn đi trước đầu rắn.
        var bullet = new Bullet(snake.Head, snake.Direction, snake) { Damage = DamageFor(snake) };
        _bullets.Add(bullet);
        BulletFired?.Invoke(this, new BulletFiredEventArgs(bullet));
    }

    public void OnTick(GameEngine game)
    {
        if (Boss is null || Boss.IsDefeated || game.State != GameState.Playing)
        {
            return;
        }

        MoveBoss(game);
        MoveBullets(game);
        if (Boss.IsDefeated || game.State != GameState.Playing)
        {
            return;
        }

        game.Foods.RemoveAll(f => Boss.Contains(f.Position));
        EnsureBulletFood(game);

        PhaseTicksLeft--;
        if (PhaseTicksLeft <= 0)
        {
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

        // Xét sau khi đổi giai đoạn: tick đòn vừa bắt đầu đã đánh trúng, tick đòn vừa kết thúc thì không.
        HitSnakesInDanger(game);
    }

    /// <summary>
    /// Đạn trúng boss. Boss nổi giận thì chỉ tính <see cref="EnragedBulletDamagePercent"/> phần trăm sát thương, phần lẻ
    /// cộng dồn cho viên sau. Viên chưa đủ trừ 1 máu vẫn báo <see cref="BossDamaged"/> (sát thương 0) để có tiếng trúng.
    /// </summary>
    private void HitBoss(GameEngine game, Bullet bullet)
    {
        if (Boss is not { IsEnraged: true } boss)
        {
            DamageBoss(game, bullet.Damage, bullet.Owner);
            return;
        }

        int total = bullet.Damage * EnragedBulletDamagePercent + _damageCarry;
        int damage = total / 100;
        _damageCarry = total % 100;
        if (damage > 0)
        {
            DamageBoss(game, damage, bullet.Owner);
        }
        else
        {
            BossDamaged?.Invoke(this, new BossDamagedEventArgs(0, boss.Health, bullet.Owner));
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

        bool wasEnraged = Boss.IsEnraged;
        Boss.Health = Math.Max(0, Boss.Health - damage);
        var args = new BossDamagedEventArgs(damage, Boss.Health, attacker);
        BossDamaged?.Invoke(this, args);
        if (!wasEnraged && Boss.IsEnraged)
        {
            BossEnraged?.Invoke(this, args);
        }

        if (Boss.IsDefeated)
        {
            ClearCells();
            _bullets.Clear();
            CurrentAttack = null;
            Phase = BossPhase.Idle;
            PhaseTicksLeft = 0;
            BossDefeated?.Invoke(this, args);
            game.EndGame(attacker);
        }
    }

    /// <summary>Ô boss là vật cản: engine báo va chạm khi đầu rắn đi vào, mồi và tường mới không sinh vào.</summary>
    public bool IsObstacle(GameEngine game, Point point) => Boss is { IsDefeated: false } boss && boss.Contains(point);

    /// <summary>Đổi <paramref name="seconds"/> giây sang số tick theo tốc độ hiện tại của ván, tối thiểu 1 tick.</summary>
    public static int TicksFor(GameEngine game, double seconds)
    {
        ArgumentNullException.ThrowIfNull(game);
        return Math.Max(1, (int)Math.Ceiling(seconds * 1000 / game.Interval));
    }

    /// <summary>
    /// Đòn <paramref name="attack"/> báo trước bao nhiêu tick nếu bắt đầu ngay bây giờ (đã tính nổi giận). Đòn dùng số này
    /// để nhắm chỗ rắn sẽ tới đúng lúc đòn đánh xuống.
    /// </summary>
    public int WarningTicksFor(GameEngine game, IBossAttack attack)
    {
        ArgumentNullException.ThrowIfNull(attack);
        return WarningTicks(game, attack);
    }

    // Boss đi chéo một ô mỗi MoveSeconds giây. Trục nào bị chặn (cạnh bàn, tường, thân rắn) thì đổi dấu hướng trên trục
    // đó, như logo DVD; chỉ vướng đúng ô chéo thì quay ngược cả hai trục. Đổi hướng rồi vẫn bị chặn thì đứng yên lượt này.
    //
    // Tốc độ đi tính bằng thời gian chứ không đếm tick: mỗi tick cộng thời gian đã trôi (nổi giận thì nhân
    // EnragedMoveSpeedup), đủ MoveSeconds thì đi một ô. Nhờ vậy nhanh gấp 2,55 lần là đúng 2,55 lần; đếm tick rồi làm tròn
    // lên thì 0,4 giây ở ván 150 ms là 3 tick, chia 1,5 hay 1,7 đều ra 2 tick.
    private void MoveBoss(GameEngine game)
    {
        if (MoveSeconds <= 0)
        {
            return;
        }

        var boss = Boss!;
        double stepMs = MoveSeconds * 1000;
        _moveProgressMs += game.Interval * (boss.IsEnraged ? EnragedMoveSpeedup : 1);
        if (_moveProgressMs < stepMs)
        {
            return;
        }

        // Mỗi tick đi tối đa một ô; phần dư không dồn quá một ô để boss không đi liền mấy ô sau khi ván chậm lại.
        _moveProgressMs = Math.Min(_moveProgressMs - stepMs, stepMs);
        var blocked = new HashSet<Point>(game.Walls);
        foreach (var snake in game.Snakes.Where(s => s.IsAlive))
        {
            blocked.UnionWith(snake.Body);
        }

        bool CanGo(int dx, int dy) => Bosses.Boss.CellsAt(new Point(boss.Position.X + dx, boss.Position.Y + dy))
            .All(c => game.Grid.Contains(c) && !blocked.Contains(c));

        if (!CanGo(_dx, _dy))
        {
            bool xFree = CanGo(_dx, 0);
            bool yFree = CanGo(0, _dy);
            if (xFree && yFree)
            {
                _dx = -_dx;
                _dy = -_dy;
            }
            else
            {
                _dx = xFree ? _dx : -_dx;
                _dy = yFree ? _dy : -_dy;
            }

            boss.Bounces++;
            if (!CanGo(_dx, _dy))
            {
                return;
            }
        }

        boss.Position = new Point(boss.Position.X + _dx, boss.Position.Y + _dy);
    }

    // Đạn tự bay về phía boss, từng ô một (để không bay vọt qua boss), qua cả tường và thân rắn. Mỗi ô đi theo trục còn
    // cách boss xa hơn. Boss vừa đi đè lên đạn thì cũng tính là trúng.
    private void MoveBullets(GameEngine game)
    {
        foreach (var bullet in _bullets.ToList())
        {
            for (int step = 0; step <= BulletSpeed; step++)
            {
                if (Boss!.Contains(bullet.Position))
                {
                    _bullets.Remove(bullet);
                    HitBoss(game, bullet);
                    break;
                }

                if (step == BulletSpeed)
                {
                    break;
                }

                bullet.Direction = DirectionToBoss(bullet.Position);
                bullet.Position = bullet.Position.Move(bullet.Direction);
            }

            if (Boss!.IsDefeated)
            {
                return;
            }
        }
    }

    // Ô gần nhất của boss tính từ from, rồi chọn hướng theo trục còn cách xa hơn (bằng nhau thì đi ngang).
    private Direction DirectionToBoss(Point from)
    {
        var target = Boss!.Cells.MinBy(c => Math.Abs(c.X - from.X) + Math.Abs(c.Y - from.Y));
        int dx = target.X - from.X;
        int dy = target.Y - from.Y;
        if (Math.Abs(dx) >= Math.Abs(dy) && dx != 0)
        {
            return dx > 0 ? Direction.Right : Direction.Left;
        }

        return dy > 0 ? Direction.Down : Direction.Up;
    }

    // Rắn còn sống có đầu trong ô nguy hiểm thì chết; có khiên thì khiên vỡ thay và rắn được che tới hết đòn;
    // đang bất tử (vừa vỡ khiên) thì không sao.
    private void HitSnakesInDanger(GameEngine game)
    {
        if (_dangerCells.Count == 0)
        {
            return;
        }

        foreach (var snake in game.Snakes.Where(s => s.IsAlive).ToList())
        {
            if (_shieldedThisAttack.Contains(snake) || !_dangerCells.Contains(snake.Head)
                || snake.Effects.OfType<InvincibleEffect>().Any())
            {
                continue;
            }

            var shield = snake.Effects.OfType<ShieldEffect>().FirstOrDefault();
            if (shield is not null)
            {
                ShieldEffect.Break(game, snake, shield);
                _shieldedThisAttack.Add(snake);
            }
            else
            {
                game.KillSnake(snake);
            }

            SnakeHit?.Invoke(this, new SnakeHitEventArgs(snake, CurrentAttack!, blocked: shield is not null));
        }
    }

    // Trên bàn luôn đủ số mồi đạn, không đè lên boss. Bàn kín hết thì thôi.
    private void EnsureBulletFood(GameEngine game)
    {
        int target = BulletFoodTarget(game.Settings);
        int missing = target - game.Foods.Count(f => f.Type == FoodType.Bullet);
        if (missing <= 0)
        {
            return;
        }

        var cells = FoodSpawner.GetEmptyCells(game);
        for (int i = 0; i < missing && cells.Count > 0; i++)
        {
            int k = game.Random.Next(cells.Count);
            game.Foods.Add(CreateBulletFood(cells[k]));
            cells.RemoveAt(k);
        }
    }

    private void BeginWarning(GameEngine game)
    {
        if (_attacks.Count == 0)
        {
            Phase = BossPhase.Idle;
            PhaseTicksLeft = TicksFor(game, Cooldown());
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
            PhaseTicksLeft = TicksFor(game, Cooldown());
            return;
        }

        CurrentAttack = attack;
        _warningCells = cells;
        Phase = BossPhase.Warning;
        PhaseTicksLeft = WarningTicks(game, attack);
        AttackWarning?.Invoke(this, new BossAttackEventArgs(attack, _warningCells));
    }

    private void BeginAttack(GameEngine game)
    {
        var attack = CurrentAttack!;
        _shieldedThisAttack.Clear();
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
        PhaseTicksLeft = TicksFor(game, Cooldown());
    }

    // Số tick báo trước: theo giây (nổi giận thì ngắn lại), nhưng không dưới MinWarningTicks.
    private int WarningTicks(GameEngine game, IBossAttack attack) =>
        Math.Max(MinWarningTicks, TicksFor(game, Faster(attack.WarningSeconds)));

    // Boss nổi giận thì báo trước ngắn lại.
    private double Faster(double seconds) => Boss is { IsEnraged: true } ? seconds / EnragedSpeedup : seconds;

    // Boss nổi giận thì nghỉ giữa hai đòn ngắn hơn hẳn: đánh dồn dập hơn.
    private double Cooldown() => Boss is { IsEnraged: true } ? CooldownSeconds / EnragedCooldownSpeedup : CooldownSeconds;

    private void ClearCells()
    {
        _warningCells = NoCells;
        _dangerCells = NoCells;
    }

    /// <summary>Chụp trạng thái boss cho <see cref="GameSnapshot"/>; null nếu ván chưa có boss.</summary>
    internal BossSnapshot? CreateSnapshot()
    {
        if (Boss is null)
        {
            return null;
        }

        return new BossSnapshot(
            Boss.Position, Boss.Health, Boss.MaxHealth, Boss.Bounces, Phase, PhaseTicksLeft, CurrentAttack?.Ten,
            Sorted(_warningCells), Sorted(_dangerCells),
            _bullets.Select(b => new BulletSnapshot(b.Position, b.Direction, b.Owner?.Id)).ToArray());
    }

    /// <summary>
    /// Áp trạng thái boss từ snapshot, cho engine chỉ để vẽ của máy khách LAN. <paramref name="snapshot"/> null là ván
    /// không có boss: bỏ boss, đạn và các ô. Không phát event. Hướng đi, đòn kế tiếp, khiên đã đỡ đòn nào không nằm
    /// trong snapshot vì máy khách không chạy luật.
    /// </summary>
    internal void ApplySnapshot(GameEngine game, BossSnapshot? snapshot)
    {
        _bullets.Clear();
        _shieldedThisAttack.Clear();
        if (snapshot is null)
        {
            Boss = null;
            ClearCells();
            CurrentAttack = null;
            Phase = BossPhase.Idle;
            PhaseTicksLeft = 0;
            return;
        }

        Boss = new Boss(snapshot.Position, snapshot.MaxHealth) { Health = snapshot.Health, Bounces = snapshot.Bounces };
        Phase = snapshot.Phase;
        PhaseTicksLeft = snapshot.PhaseTicksLeft;
        CurrentAttack = snapshot.AttackName is null
            ? null
            : _attacks.FirstOrDefault(a => a.Ten == snapshot.AttackName) ?? new NamedAttack(snapshot.AttackName);
        _warningCells = snapshot.WarningCells.Count == 0 ? NoCells : snapshot.WarningCells.ToHashSet();
        _dangerCells = snapshot.DangerCells.Count == 0 ? NoCells : snapshot.DangerCells.ToHashSet();
        foreach (var b in snapshot.Bullets)
        {
            _bullets.Add(new Bullet(b.Position, b.Direction, game.Snakes.FirstOrDefault(s => s.Id == b.OwnerId)));
        }
    }

    private static Point[] Sorted(IEnumerable<Point> cells) => cells.OrderBy(p => p.Y).ThenBy(p => p.X).ToArray();

    // Đòn chỉ có tên, dùng khi snapshot nhắc tới một đòn máy này không có: máy khách chỉ cần tên để hiện.
    private sealed class NamedAttack(string ten) : IBossAttack
    {
        public string Ten { get; } = ten;

        public IReadOnlyCollection<Point> ChooseCells(GameEngine game, Boss boss) => [];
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

/// <summary>Dữ liệu của sự kiện <see cref="BossRule.SnakeHit"/>.</summary>
public class SnakeHitEventArgs : EventArgs
{
    public SnakeHitEventArgs(Snake snake, IBossAttack attack, bool blocked)
    {
        Snake = snake;
        Attack = attack;
        Blocked = blocked;
    }

    /// <summary>Rắn trúng đòn.</summary>
    public Snake Snake { get; }

    /// <summary>Đòn đánh trúng.</summary>
    public IBossAttack Attack { get; }

    /// <summary>true: khiên vỡ thay, rắn còn sống; false: rắn chết.</summary>
    public bool Blocked { get; }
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
