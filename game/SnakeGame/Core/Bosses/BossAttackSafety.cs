namespace SnakeGame.Core.Bosses;

/// <summary>
/// Hàm dùng chung cho các đòn boss: luôn chừa lối né cho rắn.
/// </summary>
public static class BossAttackSafety
{
    /// <summary>
    /// Ô <paramref name="cell"/> có phải ô an toàn để rắn né vào không: nằm trong bàn, không phải tường, không phải boss,
    /// và không bị đòn đánh.
    /// </summary>
    public static bool IsSafe(GameEngine game, Boss boss, ISet<Point> attacked, Point cell) =>
        game.Grid.Contains(cell) && !game.Walls.Contains(cell) && !boss.Contains(cell) && !attacked.Contains(cell);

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
