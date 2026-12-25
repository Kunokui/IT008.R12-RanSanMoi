using SnakeGame.Core.Foods;

namespace SnakeGame.Core.Modes;

/// <summary>
/// Chế độ Cổng dịch chuyển: trên bàn có thêm <see cref="PairCount"/> cặp mồi cổng (<see cref="FoodType.Portal"/>,
/// hai quả cùng <see cref="Food.PairId"/>). Ăn một quả thì được điểm như mồi thường, đầu rắn hiện ra ở quả còn lại
/// và đi tiếp theo hướng cũ; cả cặp biến mất và một cặp mới xuất hiện.
/// </summary>
/// <remarks>
/// Mồi thường vẫn sinh như bình thường theo <see cref="GameSettings.FoodCount"/>. Rule không giữ trạng thái riêng
/// (mã cặp tính từ các mồi đang có), nên dùng lại cùng một đối tượng rule cho ván mới vẫn đúng.
/// </remarks>
public sealed class PortalRule : IGameRule
{
    /// <summary>Số cặp cổng luôn có trên bàn. Mặc định 1.</summary>
    public int PairCount { get; init; } = 1;

    public string Ten => "Cổng dịch chuyển";

    public void OnStart(GameEngine game) => RefillPairs(game);

    // Gọi sau khi engine đã sinh mồi thường, nên cặp mới không đè lên mồi vừa sinh.
    public void OnTick(GameEngine game) => RefillPairs(game);

    public void OnFoodEaten(GameEngine game, Snake snake, Food food)
    {
        if (food.Type != FoodType.Portal)
        {
            return;
        }

        var partner = FindPartner(game, food);
        if (partner is null)
        {
            return;
        }

        game.Foods.Remove(partner);

        // Rắn khác vừa lao vào đầu kia của cổng thì không dịch chuyển, tránh hai đầu chồng lên nhau.
        if (snake.IsAlive && !IsOtherHeadAt(game, snake, partner.Position))
        {
            snake.TeleportHead(partner.Position);
        }
    }

    /// <summary>Quả còn lại của cặp cổng chứa <paramref name="food"/>, hoặc null nếu không còn.</summary>
    public static Food? FindPartner(GameEngine game, Food food) =>
        food.PairId is null
            ? null
            : game.Foods.Find(f => f != food && f.Type == FoodType.Portal && f.PairId == food.PairId);

    private static bool IsOtherHeadAt(GameEngine game, Snake snake, Point point) =>
        game.Snakes.Any(s => s != snake && s.IsAlive && s.Head == point);

    private void RefillPairs(GameEngine game)
    {
        // Quả cổng mất bạn (ví dụ bị rule khác xoá) thì bỏ luôn.
        game.Foods.RemoveAll(f => f.Type == FoodType.Portal && FindPartner(game, f) is null);

        int pairs = game.Foods.Count(f => f.Type == FoodType.Portal) / 2;
        for (; pairs < PairCount; pairs++)
        {
            var cells = FoodSpawner.GetEmptyCells(game, p => WallGrowRule.IsNearHead(game, p, 1));
            if (cells.Count < 2)
            {
                return;
            }

            // Tránh ô sát cạnh bàn hay sát tường, để vừa ra khỏi cổng không đâm ngay. Bàn quá chật thì đành dùng ô nào cũng được.
            var open = cells.FindAll(p => !IsBesideWall(game, p));
            if (open.Count >= 2)
            {
                cells = open;
            }

            int first = game.Random.Next(cells.Count);
            var a = cells[first];
            cells.RemoveAt(first);
            var b = cells[game.Random.Next(cells.Count)];

            int pairId = NextPairId(game);
            game.Foods.Add(new Food(a, FoodType.Portal) { PairId = pairId });
            game.Foods.Add(new Food(b, FoodType.Portal) { PairId = pairId });
        }
    }

    private static bool IsBesideWall(GameEngine game, Point point) =>
        Enum.GetValues<Direction>().Select(point.Move).Any(p => !game.Grid.Contains(p) || game.Walls.Contains(p));

    private static int NextPairId(GameEngine game) =>
        game.Foods.Where(f => f.PairId is not null).Select(f => f.PairId!.Value).DefaultIfEmpty(0).Max() + 1;
}
