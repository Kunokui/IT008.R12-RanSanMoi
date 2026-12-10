using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;

namespace SnakeGame.Core;

// Phần xuất / áp trạng thái ván cho LAN, tách riêng file cho GameEngine.cs đỡ dài.
public partial class GameEngine
{
    /// <summary>Chụp trạng thái hiện tại của ván thành <see cref="GameSnapshot"/>.</summary>
    public GameSnapshot CreateSnapshot()
    {
        var snakes = _snakes
            .Select(s => new SnakeSnapshot(
                s.Id, s.Body.ToArray(), s.Direction, s.IsAlive, s.Score, s.PendingGrowth,
                s.Effects.Select(e => new EffectSnapshot(e.GetType().Name, e.RemainingTicks, e.DurationTicks)).ToArray()))
            .ToArray();
        var foods = Foods
            .Select(f => new FoodSnapshot(f.Position, f.Type, f.Points, f.Growth, f.PairId, f.RemainingTicks))
            .ToArray();
        var walls = Walls.OrderBy(p => p.Y).ThenBy(p => p.X).ToArray();
        var boss = Rules.OfType<BossRule>().FirstOrDefault()?.CreateSnapshot();

        return new GameSnapshot(
            GameSnapshot.CurrentVersion, TickCount, State, Grid.Width, Grid.Height, Interval, FoodsEaten,
            snakes, foods, walls, boss);
    }

    /// <summary>
    /// Thay toàn bộ trạng thái ván bằng <paramref name="snapshot"/> (rắn, hiệu ứng, mồi, tường, boss, tick, trạng thái).
    /// Snapshot có boss mà engine chưa có <see cref="BossRule"/> (engine chỉ để vẽ của máy khách) thì thêm một
    /// <see cref="BossRule"/> vào <see cref="Rules"/> để giao diện tìm thấy boss như ván chơi trên máy.
    /// Rắn cùng <see cref="Snake.Id"/> giữ lại <see cref="Snake.Controller"/> cũ. Sau khi áp, <see cref="Start"/>
    /// không còn sinh mồi hay gọi <c>OnStart</c> nữa. Không phát event và không gọi <c>OnApplied</c> của hiệu ứng;
    /// giao diện tự vẽ lại và đọc điểm.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// Snapshot khác phiên bản, khác kích thước bàn, hoặc có hiệu ứng engine không biết.
    /// </exception>
    public void ApplySnapshot(GameSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.Version != GameSnapshot.CurrentVersion)
        {
            throw new ArgumentException(
                $"Snapshot phiên bản {snapshot.Version}, engine cần phiên bản {GameSnapshot.CurrentVersion}.",
                nameof(snapshot));
        }

        if (snapshot.Width != Grid.Width || snapshot.Height != Grid.Height)
        {
            throw new ArgumentException(
                $"Snapshot bàn {snapshot.Width}×{snapshot.Height}, engine bàn {Grid.Width}×{Grid.Height}.",
                nameof(snapshot));
        }

        var controllers = new Dictionary<int, IController?>();
        foreach (var snake in _snakes)
        {
            controllers.TryAdd(snake.Id, snake.Controller);
        }

        // Dựng danh sách rắn mới trước rồi mới thay, để snapshot lỗi (hiệu ứng lạ) không làm hỏng ván đang có.
        var snakes = new List<Snake>();
        foreach (var s in snapshot.Snakes)
        {
            var snake = new Snake(s.Id, s.Body, s.Direction)
            {
                Controller = controllers.GetValueOrDefault(s.Id),
                IsAlive = s.IsAlive,
                Score = s.Score,
            };
            if (s.PendingGrowth > 0)
            {
                snake.Grow(s.PendingGrowth);
            }

            foreach (var e in s.Effects ?? [])
            {
                snake.AddEffect(RestoreEffect(e));
            }

            snakes.Add(snake);
        }

        _snakes.Clear();
        _snakes.AddRange(snakes);

        // Boss nằm trong BossRule; áp sau rắn vì đạn nhớ rắn bắn theo Id.
        var bossRule = Rules.OfType<BossRule>().FirstOrDefault();
        if (bossRule is null && snapshot.Boss is not null)
        {
            bossRule = new BossRule();
            Rules.Add(bossRule);
        }

        bossRule?.ApplySnapshot(this, snapshot.Boss);

        Foods.Clear();
        foreach (var f in snapshot.Foods)
        {
            Foods.Add(new Food(f.Position, f.Type)
            {
                Points = f.Points,
                Growth = f.Growth,
                PairId = f.PairId,
                RemainingTicks = f.RemainingTicks,
                Effect = RestoreFoodEffect(f.Type, f.Position),
            });
        }

        Walls.Clear();
        Walls.UnionWith(snapshot.Walls);

        TickCount = snapshot.TickCount;
        State = snapshot.State;
        Interval = snapshot.Interval;
        FoodsEaten = snapshot.FoodsEaten;
        _started = true;
    }

    // Tạo lại hiệu ứng từ tên lớp. Thêm lớp hiệu ứng mới thì thêm một dòng ở đây
    // (test Snapshot_MoiLopHieuUng_DeuTaoLaiDuoc sẽ báo nếu quên).
    private static TimedEffect RestoreEffect(EffectSnapshot e)
    {
        TimedEffect effect = e.Type switch
        {
            nameof(LightningEffect) => new LightningEffect(e.DurationTicks),
            nameof(IceEffect) => new IceEffect(e.DurationTicks),
            nameof(FrozenEffect) => new FrozenEffect(e.DurationTicks),
            nameof(GhostEffect) => new GhostEffect(e.DurationTicks),
            nameof(ShieldEffect) => new ShieldEffect(),
            nameof(InvincibleEffect) => new InvincibleEffect(e.DurationTicks),
            _ => throw new ArgumentException($"Snapshot có hiệu ứng lạ: {e.Type}.", nameof(e)),
        };
        effect.DurationTicks = e.DurationTicks;
        effect.RemainingTicks = e.RemainingTicks;
        return effect;
    }

    // Tác dụng khi ăn của mồi đặc biệt không nằm trong snapshot (là code, không phải dữ liệu):
    // lấy lại từ FoodFactory theo loại mồi. Mồi độc và cổng do rule xử lý nên không có.
    private IFoodEffect? RestoreFoodEffect(FoodType type, Point position) =>
        type is FoodType.Normal || FoodSpawner.IsRuleManaged(type)
            ? null
            : FoodFactory.Create(type, position, Settings).Effect;
}
