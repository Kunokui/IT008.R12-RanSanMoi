namespace SnakeGame.Core.Bosses;

/// <summary>
/// Hàm dùng chung cho các đòn boss: luôn chừa lối né cho rắn.
/// </summary>
public static class BossAttackSafety
{
    /// <summary>Một đòn thường đánh tối đa 1/5 bàn (yêu cầu trong #38).</summary>
    public const int MaxShare = 5;

    /// <summary>Boss nổi giận thì một đòn được đánh tới 1/3 bàn: đòn to hơn nhưng vẫn chừa phần lớn bàn để né.</summary>
    public const int EnragedMaxShare = 3;

    /// <summary>
    /// Ô <paramref name="cell"/> có phải ô an toàn để rắn né vào không: nằm trong bàn, không phải tường, không phải boss,
    /// và không bị đòn đánh.
    /// </summary>
    public static bool IsSafe(GameEngine game, Boss boss, ISet<Point> attacked, Point cell) =>
        game.Grid.Contains(cell) && !game.Walls.Contains(cell) && !boss.Contains(cell) && !attacked.Contains(cell);

    /// <summary>
    /// Chỗ đầu <paramref name="snake"/> sẽ tới nếu cứ đi thẳng thêm <paramref name="steps"/> ô; gặp mép bàn hoặc tường
    /// thì dừng ở ô cuối còn đi được.
    /// </summary>
    public static Point Ahead(GameEngine game, Snake snake, int steps)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(snake);

        Point aim = snake.Head;
        for (int i = 0; i < steps; i++)
        {
            Point next = aim.Move(snake.Direction);
            if (!game.Grid.Contains(next) || game.Walls.Contains(next))
            {
                break;
            }

            aim = next;
        }

        return aim;
    }

    /// <summary>
    /// Ô chặn ngay trước mặt <paramref name="snake"/>: chỗ đầu rắn sẽ tới đúng lúc đòn <paramref name="attack"/> đánh
    /// xuống nếu cứ đi thẳng. Trả về <c>null</c> nếu rắn sẽ đụng mép bàn hoặc tường trước lúc đó: rắn đằng nào cũng phải
    /// rẽ, chặn thêm ở chân tường thì dễ thành bẫy không lối thoát.
    /// </summary>
    public static Point? InFront(GameEngine game, Snake snake, IBossAttack attack)
    {
        int steps = WarningTicks(game, attack);
        Point aim = Ahead(game, snake, steps);
        int moved = Math.Abs(aim.X - snake.Head.X) + Math.Abs(aim.Y - snake.Head.Y);
        return moved == steps ? aim : null;
    }

    /// <summary>
    /// Đòn <paramref name="attack"/> báo trước bao nhiêu tick nếu bắt đầu bây giờ: hỏi <see cref="BossRule"/> của ván
    /// (đã tính nổi giận); ván không có BossRule thì đổi thẳng <see cref="IBossAttack.WarningSeconds"/> ra tick.
    /// </summary>
    public static int WarningTicks(GameEngine game, IBossAttack attack)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(attack);
        var rule = game.Rules.OfType<BossRule>().FirstOrDefault();
        return rule?.WarningTicksFor(game, attack) ?? BossRule.TicksFor(game, attack.WarningSeconds);
    }

    /// <summary>
    /// Bỏ bớt ô bị đánh để mỗi rắn còn sống luôn có ít nhất một ô an toàn ngay cạnh đầu (trên, dưới, trái, phải).
    /// Rắn nào bị vây kín 4 phía thì không đánh 4 ô quanh đầu nó nữa.
    /// </summary>
    public static HashSet<Point> KeepEscape(GameEngine game, Boss boss, IEnumerable<Point> cells)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(boss);
        ArgumentNullException.ThrowIfNull(cells);

        var attacked = cells.ToHashSet();
        foreach (var snake in game.Snakes.Where(s => s.IsAlive))
        {
            var around = Neighbors(snake.Head).ToList();
            if (!around.Any(c => IsSafe(game, boss, attacked, c)))
            {
                attacked.ExceptWith(around);
            }
        }

        return attacked;
    }

    /// <summary>Bốn ô kề <paramref name="cell"/>.</summary>
    public static IEnumerable<Point> Neighbors(Point cell)
    {
        yield return cell.Move(Direction.Up);
        yield return cell.Move(Direction.Down);
        yield return cell.Move(Direction.Left);
        yield return cell.Move(Direction.Right);
    }
}
