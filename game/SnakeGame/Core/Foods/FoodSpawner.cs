namespace SnakeGame.Core.Foods;

/// <summary>
/// Sinh mồi trên bàn. Luôn chọn ngẫu nhiên từ <b>danh sách ô trống</b> chứ không random thử lại mãi,
/// nên khi bàn gần kín vẫn nhanh, và khi bàn kín hết thì không sinh nữa.
/// </summary>
public static class FoodSpawner
{
    /// <summary>
    /// Các ô trống: nằm trong bàn, không có thân rắn còn sống, không có mồi, không phải tường
    /// (<see cref="GameEngine.Walls"/>), không phải vật cản của rule (<see cref="GameEngine.IsRuleObstacle"/>, ví dụ
    /// ô boss), và không bị <paramref name="isBlocked"/> chặn (dùng cho trường hợp riêng, ví dụ không sinh mồi sát đầu
    /// rắn). Mồi, tường của Mọc tường, cổng đều chọn chỗ từ đây nên không sinh vào ô boss.
    /// </summary>
    public static List<Point> GetEmptyCells(GameEngine game, Func<Point, bool>? isBlocked = null)
    {
        ArgumentNullException.ThrowIfNull(game);

        var occupied = new HashSet<Point>();
        foreach (var snake in game.Snakes)
        {
            if (!snake.IsAlive)
            {
                continue;
            }

            foreach (var segment in snake.Body)
            {
                occupied.Add(segment);
            }
        }

        foreach (var food in game.Foods)
        {
            occupied.Add(food.Position);
        }

        occupied.UnionWith(game.Walls);

        var cells = new List<Point>(Math.Max(0, game.Grid.Width * game.Grid.Height - occupied.Count));
        for (int y = 0; y < game.Grid.Height; y++)
        {
            for (int x = 0; x < game.Grid.Width; x++)
            {
                var point = new Point(x, y);
                if (!occupied.Contains(point) && (isBlocked is null || !isBlocked(point)) && !game.IsRuleObstacle(point))
                {
                    cells.Add(point);
                }
            }
        }

        return cells;
    }

    /// <summary>
    /// Đặt một mồi vào một ô trống ngẫu nhiên (dùng <see cref="GameEngine.Random"/> để test lặp lại được)
    /// và thêm vào <see cref="GameEngine.Foods"/>. Loại mồi chọn bằng <see cref="FoodFactory.PickType"/>.
    /// Mỗi lúc trên bàn chỉ có tối đa một mồi đặc biệt: đã có thì mồi mới luôn là mồi thường.
    /// Trả về null nếu bàn đã kín.
    /// </summary>
    public static Food? SpawnFood(GameEngine game, Func<Point, bool>? isBlocked = null)
    {
        var cells = GetEmptyCells(game, isBlocked);
        if (cells.Count == 0)
        {
            return null;
        }

        var position = cells[game.Random.Next(cells.Count)];
        bool allowSpecial = !game.Foods.Any(f => IsSpecial(f.Type));
        var type = FoodFactory.PickType(game.Settings, game.Random, allowSpecial);
        var food = FoodFactory.Create(type, position, game.Settings);
        game.Foods.Add(food);
        return food;
    }

    /// <summary>
    /// Loại mồi do rule tự sinh và tự xử lý (mồi độc, cổng dịch chuyển, mồi đạn), không thuộc số mồi
    /// <see cref="GameSettings.FoodCount"/>.
    /// </summary>
    public static bool IsRuleManaged(FoodType type) => type is FoodType.Poison or FoodType.Portal or FoodType.Bullet;

    /// <summary>Mồi đặc biệt do spawner sinh (vàng, tia chớp, băng, khiên, bóng ma): không phải mồi thường, không do rule quản lý.</summary>
    public static bool IsSpecial(FoodType type) => type != FoodType.Normal && !IsRuleManaged(type);

    /// <summary>
    /// Sinh thêm mồi cho tới khi trên bàn có đủ <paramref name="count"/> mồi, hoặc hết ô trống.
    /// Mồi do rule tự quản lý (mồi độc, cổng dịch chuyển, mồi đạn) không được tính, để các chế độ đó không làm bớt mồi thường.
    /// </summary>
    public static void Refill(GameEngine game, int count, Func<Point, bool>? isBlocked = null)
    {
        ArgumentNullException.ThrowIfNull(game);
        int edible = game.Foods.Count(f => !IsRuleManaged(f.Type));
        for (; edible < count; edible++)
        {
            if (SpawnFood(game, isBlocked) is null)
            {
                return;
            }
        }
    }
}
