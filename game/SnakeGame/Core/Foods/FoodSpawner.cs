namespace SnakeGame.Core.Foods;

/// <summary>
/// Sinh mồi trên bàn. Luôn chọn ngẫu nhiên từ <b>danh sách ô trống</b> chứ không random thử lại mãi,
/// nên khi bàn gần kín vẫn nhanh, và khi bàn kín hết thì không sinh nữa.
/// </summary>
public static class FoodSpawner
{
    /// <summary>
    /// Các ô trống: nằm trong bàn, không có thân rắn còn sống, không có mồi, không phải tường
    /// (<see cref="GameEngine.Walls"/>), và không bị <paramref name="isBlocked"/> chặn (dùng cho trường hợp riêng,
    /// ví dụ không sinh mồi sát đầu rắn).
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
                if (!occupied.Contains(point) && (isBlocked is null || !isBlocked(point)))
                {
                    cells.Add(point);
                }
            }
        }

        return cells;
    }

    /// <summary>
    /// Đặt một mồi thường vào một ô trống ngẫu nhiên (dùng <see cref="GameEngine.Random"/> để test lặp lại được)
    /// và thêm vào <see cref="GameEngine.Foods"/>. Trả về null nếu bàn đã kín.
    /// </summary>
    public static Food? SpawnFood(GameEngine game, Func<Point, bool>? isBlocked = null)
    {
        var cells = GetEmptyCells(game, isBlocked);
        if (cells.Count == 0)
        {
            return null;
        }

        var food = new Food(cells[game.Random.Next(cells.Count)]);
        game.Foods.Add(food);
        return food;
    }

    /// <summary>
    /// Sinh thêm mồi cho tới khi trên bàn có đủ <paramref name="count"/> mồi, hoặc hết ô trống.
    /// Mồi độc không được tính, để chế độ Mồi độc không làm bớt mồi ăn được.
    /// </summary>
    public static void Refill(GameEngine game, int count, Func<Point, bool>? isBlocked = null)
    {
        ArgumentNullException.ThrowIfNull(game);
        int edible = game.Foods.Count(f => f.Type != FoodType.Poison);
        for (; edible < count; edible++)
        {
            if (SpawnFood(game, isBlocked) is null)
            {
                return;
            }
        }
    }
}
