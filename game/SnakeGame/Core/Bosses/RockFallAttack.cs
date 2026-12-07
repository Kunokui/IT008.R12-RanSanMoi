namespace SnakeGame.Core.Bosses;

/// <summary>
/// Đòn <b>Rơi đá</b>: vài khối đá 2 × 2 rơi xuống, ưu tiên gần đầu rắn.
/// </summary>
/// <remarks>
/// Mỗi khối nhắm vào đầu một rắn còn sống (lần lượt từng rắn), lệch ngẫu nhiên tối đa <see cref="Spread"/> ô,
/// nên đứng yên một chỗ là dễ bị trúng. Không còn rắn nào thì đá rơi ngẫu nhiên trên bàn.
/// </remarks>
public sealed class RockFallAttack : IBossAttack
{
    /// <summary>Cạnh của một khối đá.</summary>
    public const int RockSize = 2;

    public string Ten => "Rơi đá";

    /// <summary>Số khối đá mỗi lần. Mặc định 3.</summary>
    public int Rocks { get; init; } = 3;

    /// <summary>Đá rơi lệch khỏi đầu rắn tối đa bao nhiêu ô. Mặc định 3.</summary>
    public int Spread { get; init; } = 3;

    public IReadOnlyCollection<Point> ChooseCells(GameEngine game, Boss boss)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(boss);

        var heads = game.Snakes.Where(s => s.IsAlive).Select(s => s.Head).ToList();
        var cells = new HashSet<Point>();
        for (int i = 0; i < Rocks; i++)
        {
            Point target = heads.Count > 0
                ? heads[i % heads.Count]
                : new Point(game.Random.Next(game.Grid.Width), game.Random.Next(game.Grid.Height));

            // Góc trên bên trái của khối đá, kẹp lại cho khối nằm trọn trong bàn.
            int x = Math.Clamp(target.X + game.Random.Next(-Spread, Spread + 1), 0, Math.Max(0, game.Grid.Width - RockSize));
            int y = Math.Clamp(target.Y + game.Random.Next(-Spread, Spread + 1), 0, Math.Max(0, game.Grid.Height - RockSize));
            for (int dy = 0; dy < RockSize; dy++)
            {
                for (int dx = 0; dx < RockSize; dx++)
                {
                    cells.Add(new Point(x + dx, y + dy));
                }
            }
        }

        cells.RemoveWhere(c => !game.Grid.Contains(c) || game.Walls.Contains(c) || boss.Contains(c));
        return BossAttackSafety.KeepEscape(game, boss, cells);
    }
}
