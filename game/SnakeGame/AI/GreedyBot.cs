using System;
using System.Collections.Generic;
using System.Text;
using SnakeGame.Core;
using SnakeGame.Core.Foods;
using Point = SnakeGame.Core.Point;

namespace SnakeGame.AI
{
    public class GreedyBot : IBotStrategy
    {
        public IReadOnlyList<Point> PlannedPath { get; private set; } = Array.Empty<Point>();
        public Direction? ChooseDirection(GameEngine game, Snake snake)
        {
            // Lấy các quả mồi ăn được trên bàn (không ăn mồi độc)
            List<Food> goodFoods = game.Foods.Where(f => f.Type != FoodType.Poison).ToList();
            Direction? bestDir = null;
            int minDistance = int.MaxValue;

            // Duyệt các hướng an toàn
            foreach (Direction dir in AiController.GetValidDirections(snake))
            {
                Point nextPos = AiController.GetNextPosition(game, snake, dir);

                if (!AiController.IsSafe(game, snake, nextPos))
                {
                    continue;
                }

                if (goodFoods.Count == 0)
                {
                    // Ưu tiên giữ hướng đang đi nếu nó an toàn
                    if (dir == snake.Direction || bestDir == null)
                    {
                        bestDir = dir;
                    }
                    continue;
                }
                // Tính khoảng cách từ ô kế tới quả mồi gần nó nhất
                foreach (Food food in goodFoods)
                {
                    int dist = TinhKhoangCach(game, nextPos, food.Position);

                    if (dist < minDistance || (dist == minDistance && dir == snake.Direction))
                    {
                        minDistance = dist;
                        bestDir = dir;
                    }
                }
            }

            Direction finalDir = bestDir ?? snake.Direction;
            PlannedPath = new[] { AiController.GetNextPosition(game, snake, finalDir) };
            // Trả về hướng tốt nhất còn không thì đi thẳng
            return finalDir;
        }

        private static int TinhKhoangCach(GameEngine game, Point a, Point b)
        {
            int dx = Math.Abs(a.X - b.X);
            int dy = Math.Abs(a.Y - b.Y);

            // Tính thêm khoảng cách xuyên tường
            if (AiController.CanWrapWall(game))
            {
                dx = Math.Min(dx, game.Grid.Width - dx);
                dy = Math.Min(dy, game.Grid.Height - dy);
            }
            return dx + dy;
        }
    }
}
