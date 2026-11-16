namespace SnakeGame.Core.Foods;

/// <summary>
/// Sinh mồi trên bàn. Luôn chọn ngẫu nhiên từ <b>danh sách ô trống</b> chứ không random thử lại mãi,
/// nên khi bàn gần kín vẫn nhanh, và khi bàn kín hết thì không sinh nữa.
/// </summary>
public static class FoodSpawner
{
    /// <summary>
    /// Các ô trống: nằm trong bàn, không có thân rắn còn sống, không có mồi, và không bị <paramref name="isBlocked"/> chặn
    /// (rule Mọc tường, chướng ngại, boss… truyền hàm này vào sau).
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

        var cells = new List<Point>(game.Grid.Width * game.Grid.Height - occupied.Count);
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
    /// Đặt một mồi vào một ô trống ngẫu nhiên (dùng <see cref="GameEngine.Random"/> để test lặp lại được)
    /// và thêm vào <see cref="GameEngine.Foods"/>. Loại mồi chọn bằng <see cref="FoodFactory.PickType"/>.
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
        var food = FoodFactory.Create(FoodFactory.PickType(game.Settings, game.Random), position, game.Settings);
        game.Foods.Add(food);
        return food;
    }

    /// <summary>Sinh thêm mồi cho tới khi trên bàn có đủ <paramref name="count"/> mồi, hoặc hết ô trống.</summary>
    public static void Refill(GameEngine game, int count, Func<Point, bool>? isBlocked = null)
    {
        ArgumentNullException.ThrowIfNull(game);
        while (game.Foods.Count < count)
        {
            if (SpawnFood(game, isBlocked) is null)
            {
                return;
            }
        }
    }
}
