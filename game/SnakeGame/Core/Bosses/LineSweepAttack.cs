namespace SnakeGame.Core.Bosses;

/// <summary>
/// Đòn <b>Quét hàng/cột</b>: boss đánh trọn một hàng ngang hoặc một cột dọc đi qua boss.
/// </summary>
/// <remarks>
/// Chọn ngẫu nhiên hàng hay cột, và một trong hai hàng (hoặc hai cột) mà boss đang đứng.
/// Né bằng cách rẽ ra khỏi hàng hoặc cột đang nhấp nháy. Ô tường không bị đánh, để ô cảnh báo không đè lên tường.
/// </remarks>
public sealed class LineSweepAttack : IBossAttack
{
    public string Ten => "Quét hàng/cột";

    public IReadOnlyCollection<Point> ChooseCells(GameEngine game, Boss boss)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(boss);

        bool horizontal = game.Random.Next(2) == 0;
        int offset = game.Random.Next(Boss.Size); // Hàng (cột) thứ mấy của boss.
        var cells = new List<Point>();
        if (horizontal)
        {
            int y = boss.Position.Y + offset;
            for (int x = 0; x < game.Grid.Width; x++)
            {
                cells.Add(new Point(x, y));
            }
        }
        else
        {
            int x = boss.Position.X + offset;
            for (int y = 0; y < game.Grid.Height; y++)
            {
                cells.Add(new Point(x, y));
            }
        }

        cells.RemoveAll(c => game.Walls.Contains(c) || boss.Contains(c));
        return BossAttackSafety.KeepEscape(game, boss, cells);
    }
}
