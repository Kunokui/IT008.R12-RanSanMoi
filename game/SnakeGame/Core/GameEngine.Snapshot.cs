using SnakeGame.Core.Foods;

namespace SnakeGame.Core;

// Phần xuất / áp trạng thái ván cho LAN, tách riêng file cho GameEngine.cs đỡ dài.
public partial class GameEngine
{
    /// <summary>Chụp trạng thái hiện tại của ván thành <see cref="GameSnapshot"/>.</summary>
    public GameSnapshot CreateSnapshot()
    {
        var snakes = _snakes
            .Select(s => new SnakeSnapshot(s.Id, s.Body.ToArray(), s.Direction, s.IsAlive, s.Score, s.PendingGrowth))
            .ToArray();
        var foods = Foods
            .Select(f => new FoodSnapshot(f.Position, f.Type, f.Points, f.Growth, f.PairId))
            .ToArray();
        var walls = Walls.OrderBy(p => p.Y).ThenBy(p => p.X).ToArray();

        return new GameSnapshot(
            GameSnapshot.CurrentVersion, TickCount, State, Grid.Width, Grid.Height, Interval, FoodsEaten,
            snakes, foods, walls);
    }

    /// <summary>
    /// Thay toàn bộ trạng thái ván bằng <paramref name="snapshot"/> (rắn, mồi, tường, tick, trạng thái).
    /// Rắn cùng <see cref="Snake.Id"/> giữ lại <see cref="Snake.Controller"/> cũ. Sau khi áp, <see cref="Start"/>
    /// không còn sinh mồi hay gọi <c>OnStart</c> nữa. Không phát event; giao diện tự vẽ lại và đọc điểm.
    /// </summary>
    /// <exception cref="ArgumentException">Snapshot khác phiên bản hoặc khác kích thước bàn.</exception>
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

        _snakes.Clear();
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

            _snakes.Add(snake);
        }

        Foods.Clear();
        foreach (var f in snapshot.Foods)
        {
            Foods.Add(new Food(f.Position, f.Type) { Points = f.Points, Growth = f.Growth, PairId = f.PairId });
        }

        Walls.Clear();
        Walls.UnionWith(snapshot.Walls);

        TickCount = snapshot.TickCount;
        State = snapshot.State;
        Interval = snapshot.Interval;
        FoodsEaten = snapshot.FoodsEaten;
        _started = true;
    }
}
