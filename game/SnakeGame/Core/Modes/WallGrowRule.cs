using SnakeGame.Core.Foods;

namespace SnakeGame.Core.Modes;

/// <summary>
/// Chế độ Mọc tường: mỗi lần rắn ăn mồi, một ô tường mới xuất hiện ngẫu nhiên trên bàn
/// (thêm vào <see cref="GameEngine.Walls"/>), không sát đầu rắn nào để người chơi kịp né.
/// </summary>
/// <remarks>
/// Chọn từ danh sách ô trống bằng <see cref="FoodSpawner.GetEmptyCells"/> và <see cref="GameEngine.Random"/>,
/// nên ván cùng seed luôn mọc tường ở cùng chỗ. Không còn ô hợp lệ thì thôi không mọc.
/// </remarks>
public sealed class WallGrowRule : IGameRule
{
    /// <summary>Tường mới cách đầu mọi rắn còn sống ít nhất ngần này ô (tính cả đường chéo). Mặc định 2.</summary>
    public int SafeRadius { get; init; } = 2;

    public string Ten => "Mọc tường";

    public void OnFoodEaten(GameEngine game, Snake snake, Food food)
    {
        if (food.Type == FoodType.Poison)
        {
            return;
        }

        var cells = FoodSpawner.GetEmptyCells(game, p => IsNearHead(game, p, SafeRadius));
        if (cells.Count > 0)
        {
            game.Walls.Add(cells[game.Random.Next(cells.Count)]);
        }
    }

    /// <summary>Ô <paramref name="point"/> có nằm trong vòng <paramref name="radius"/> ô quanh đầu một rắn còn sống không.</summary>
    internal static bool IsNearHead(GameEngine game, Point point, int radius)
    {
        foreach (var snake in game.Snakes)
        {
            if (snake.IsAlive
                && Math.Abs(snake.Head.X - point.X) <= radius
                && Math.Abs(snake.Head.Y - point.Y) <= radius)
            {
                return true;
            }
        }

        return false;
    }
}
