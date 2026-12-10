namespace SnakeGame.Core.Bosses;

/// <summary>
/// Đòn <b>Rơi đá</b>: vài khối đá 2 × 2 rơi xuống, ưu tiên gần chỗ rắn sắp tới.
/// </summary>
/// <remarks>
/// Mỗi khối nhắm vào một rắn còn sống (lần lượt từng rắn), lệch ngẫu nhiên tối đa <see cref="Spread"/> ô.
/// Rắn không đứng yên được: báo trước 1,5 giây là rắn đã đi thêm chục ô, nên nhắm đúng chỗ đầu rắn lúc báo trước
/// thì gần như không bao giờ trúng. Vì vậy đá <b>nhắm trước</b> (<see cref="Lead"/>): rơi quanh chỗ đầu rắn sẽ tới
/// nếu cứ đi thẳng, người chơi phải rẽ để né. Không còn rắn nào thì đá rơi ngẫu nhiên trên bàn.
/// <para><b>Boss nổi giận:</b> <see cref="EnragedRocks"/> khối <see cref="EnragedRockSize"/> × <see cref="EnragedRockSize"/>,
/// và khối đầu tiên của mỗi rắn rơi <b>ngay trước mặt</b>: đúng chỗ đầu rắn sẽ tới lúc đá rơi xuống
/// (<see cref="BossAttackSafety.InFront"/>). Đi thẳng là trúng, phải rẽ.</para>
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

    /// <summary>
    /// Nhắm trước bao xa, tính theo phần của thời gian báo trước: đá rơi quanh chỗ đầu rắn sẽ tới nếu cứ đi thẳng
    /// trong <c>Lead × WarningSeconds</c> giây (dừng ở mép bàn hoặc tường). 0 là nhắm đúng chỗ đầu rắn lúc báo trước.
    /// Mặc định 0,7: chọn bằng mô phỏng (xem docs/GHI_CHU_BAO_CAO.md, bài 7).
    /// </summary>
    public double Lead { get; init; } = 0.7;

    /// <summary>Số khối đá mỗi lần khi boss nổi giận. Mặc định 5.</summary>
    public int EnragedRocks { get; init; } = 5;

    /// <summary>Cạnh của khối đá khi boss nổi giận. Mặc định 3.</summary>
    public int EnragedRockSize { get; init; } = 3;

    public IReadOnlyCollection<Point> ChooseCells(GameEngine game, Boss boss)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(boss);

        bool enraged = boss.IsEnraged;
        int rocks = enraged ? EnragedRocks : Rocks;
        int size = enraged ? EnragedRockSize : RockSize;
        var alive = game.Snakes.Where(s => s.IsAlive).ToList();
        var heads = alive.Select(s => AimPoint(game, s)).ToList();
        var cells = new HashSet<Point>();
        int first = 0;
        if (enraged)
        {
            // Mỗi rắn một khối chặn ngay trước mặt, tâm khối đúng chỗ đầu rắn sẽ tới.
            foreach (var snake in alive)
            {
                if (first < rocks && BossAttackSafety.InFront(game, snake, this) is Point front)
                {
                    AddRock(game, cells, front.X - size / 2, front.Y - size / 2, size);
                    first++;
                }
            }
        }

        for (int i = first; i < rocks; i++)
        {
            Point target = heads.Count > 0
                ? heads[i % heads.Count]
                : new Point(game.Random.Next(game.Grid.Width), game.Random.Next(game.Grid.Height));

            AddRock(game, cells,
                target.X + game.Random.Next(-Spread, Spread + 1),
                target.Y + game.Random.Next(-Spread, Spread + 1),
                size);
        }

        cells.RemoveWhere(c => !game.Grid.Contains(c) || game.Walls.Contains(c) || boss.Contains(c));
        return BossAttackSafety.KeepEscape(game, boss, cells);
    }

    /// <summary>Chỗ đầu rắn sẽ tới nếu cứ đi thẳng trong <see cref="Lead"/> × thời gian báo trước.</summary>
    public Point AimPoint(GameEngine game, Snake snake)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(snake);

        int steps = (int)Math.Round(Lead * BossAttackSafety.WarningTicks(game, this));
        return BossAttackSafety.Ahead(game, snake, steps);
    }

    // Khối đá size × size, góc trên bên trái (x, y), kẹp lại cho khối nằm trọn trong bàn.
    private static void AddRock(GameEngine game, HashSet<Point> cells, int x, int y, int size)
    {
        x = Math.Clamp(x, 0, Math.Max(0, game.Grid.Width - size));
        y = Math.Clamp(y, 0, Math.Max(0, game.Grid.Height - size));
        for (int dy = 0; dy < size; dy++)
        {
            for (int dx = 0; dx < size; dx++)
            {
                cells.Add(new Point(x + dx, y + dy));
            }
        }
    }
}
