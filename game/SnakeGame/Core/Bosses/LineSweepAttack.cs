namespace SnakeGame.Core.Bosses;

/// <summary>
/// Đòn <b>Quét hàng/cột</b>: boss đánh trọn một hàng ngang hoặc một cột dọc đi qua boss.
/// </summary>
/// <remarks>
/// Chọn ngẫu nhiên hàng hay cột, và một trong hai hàng (hoặc hai cột) mà boss đang đứng.
/// Né bằng cách rẽ ra khỏi hàng hoặc cột đang nhấp nháy. Ô tường không bị đánh, để ô cảnh báo không đè lên tường.
/// <para><b>Boss nổi giận:</b> đánh cả hai hàng (hoặc hai cột) của boss, và mỗi rắn thêm một đường cắt ngang
/// <b>trước mặt</b>: vuông góc với hướng đi, qua chỗ đầu rắn sẽ tới lúc đòn đánh xuống
/// (<see cref="BossAttackSafety.InFront"/>). Đi thẳng là trúng; rẽ 90 độ là đi song song với đường đó nên thoát.</para>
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
        if (boss.IsEnraged)
        {
            for (int k = 0; k < Boss.Size; k++)
            {
                AddLine(game, cells, horizontal, horizontal ? boss.Position.Y + k : boss.Position.X + k);
            }

            // Đường cắt trước mặt: thêm từng rắn một, dừng khi đòn sắp quá 1/3 bàn (nhiều người chơi trên bàn nhỏ).
            int max = game.Grid.Width * game.Grid.Height / BossAttackSafety.EnragedMaxShare;
            foreach (var snake in game.Snakes.Where(s => s.IsAlive))
            {
                bool snakeAcross = snake.Direction is Direction.Left or Direction.Right;
                int length = snakeAcross ? game.Grid.Height : game.Grid.Width;
                if (cells.Count + length <= max && BossAttackSafety.InFront(game, snake, this) is Point front)
                {
                    // Rắn đi ngang thì cắt bằng một cột, đi dọc thì cắt bằng một hàng.
                    AddLine(game, cells, !snakeAcross, snakeAcross ? front.X : front.Y);
                }
            }
        }
        else
        {
            AddLine(game, cells, horizontal, horizontal ? boss.Position.Y + offset : boss.Position.X + offset);
        }

        cells.RemoveAll(c => game.Walls.Contains(c) || boss.Contains(c));
        return BossAttackSafety.KeepEscape(game, boss, cells);
    }

    // Trọn một hàng (horizontal) có tung độ index, hoặc trọn một cột có hoành độ index.
    private static void AddLine(GameEngine game, List<Point> cells, bool horizontal, int index)
    {
        if (horizontal)
        {
            for (int x = 0; x < game.Grid.Width; x++)
            {
                cells.Add(new Point(x, index));
            }
        }
        else
        {
            for (int y = 0; y < game.Grid.Height; y++)
            {
                cells.Add(new Point(index, y));
            }
        }
    }
}
