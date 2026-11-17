using SnakeGame.Core.Foods;

namespace SnakeGame.Core.Modes;

/// <summary>
/// Chế độ Mồi độc: sau mỗi lần ăn mồi, trên bàn có thêm một mồi độc (<see cref="FoodType.Poison"/>).
/// Ăn phải mồi độc là thua.
/// </summary>
/// <remarks>
/// Mồi độc không cộng điểm, không làm dài rắn và không tính vào <see cref="GameSettings.FoodCount"/>.
/// Trên bàn có tối đa <see cref="MaxPoison"/> mồi độc để bàn không bị lấp kín.
/// </remarks>
public sealed class PoisonRule : IGameRule
{
    /// <summary>Số mồi độc tối đa cùng lúc trên bàn. Mặc định 5.</summary>
    public int MaxPoison { get; init; } = 5;

    /// <summary>Mồi độc mới cách đầu mọi rắn còn sống ít nhất ngần này ô. Mặc định 2.</summary>
    public int SafeRadius { get; init; } = 2;

    public string Ten => "Mồi độc";

    /// <summary>Tạo một mồi độc ở ô <paramref name="position"/>.</summary>
    public static Food CreatePoison(Point position) =>
        new(position, FoodType.Poison) { Points = 0, Growth = 0 };

    public void OnFoodEaten(GameEngine game, Snake snake, Food food)
    {
        if (food.Type == FoodType.Poison)
        {
            game.KillSnake(snake);
            return;
        }

        if (game.Foods.Count(f => f.Type == FoodType.Poison) >= MaxPoison)
        {
            return;
        }

        var cells = FoodSpawner.GetEmptyCells(game, p => WallGrowRule.IsNearHead(game, p, SafeRadius));
        if (cells.Count > 0)
        {
            game.Foods.Add(CreatePoison(cells[game.Random.Next(cells.Count)]));
        }
    }
}
