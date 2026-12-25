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
            Direction? bestDir = ChonHuong(game, snake, snake.Head, snake.Direction, snake.Body, goodFoods);

            // Trả về hướng tốt nhất còn không thì đi thẳng
            Direction finalDir = bestDir ?? snake.Direction;
            PlannedPath = DuDoanDuongDi(game, snake, finalDir, goodFoods);
            return finalDir;
        }

        // Hướng an toàn đưa đầu rắn lại gần mồi nhất, xét từ ô head với thân body. Không còn hướng an toàn thì null
        private static Direction? ChonHuong(
            GameEngine game, Snake snake, Point head, Direction current, IReadOnlyList<Point> body, List<Food> goodFoods)
        {
            Direction? bestDir = null;
            int minDistance = int.MaxValue;

            // Duyệt các hướng an toàn
            foreach (Direction dir in AiController.GetValidDirections(current))
            {
                Point nextPos = AiController.GetNextPosition(game, head, dir);

                if (!AiController.IsSafe(game, snake, nextPos, body))
                {
                    continue;
                }

                if (goodFoods.Count == 0)
                {
                    // Ưu tiên giữ hướng đang đi nếu nó an toàn
                    if (dir == current || bestDir == null)
                    {
                        bestDir = dir;
                    }
                    continue;
                }
                // Tính khoảng cách từ ô kế tới quả mồi gần nó nhất
                foreach (Food food in goodFoods)
                {
                    int dist = TinhKhoangCach(game, nextPos, food.Position);

                    if (dist < minDistance || (dist == minDistance && dir == current))
                    {
                        minDistance = dist;
                        bestDir = dir;
                    }
                }
            }

            return bestDir;
        }

        // Đường đi dự tính (phím V): lặp lại cách chọn từng bước của bot cho tới khi gặp mồi, coi như bàn đứng yên.
        // Bot chỉ nhìn trước một bước nên có thể đi vòng hoặc bí đường: lúc đó dừng ở chỗ đã tính tới
        private static List<Point> DuDoanDuongDi(GameEngine game, Snake snake, Direction first, List<Food> goodFoods)
        {
            Direction dir = first;
            Point head = AiController.GetNextPosition(game, snake.Head, dir);
            var path = new List<Point> { head };
            if (goodFoods.Count == 0 || !AiController.IsSafe(game, snake, head))
            {
                return path;
            }

            var visited = new HashSet<Point> { snake.Head, head };
            var body = new List<Point>(snake.Body);
            while (!goodFoods.Any(f => f.Position == head))
            {
                body.Insert(0, head);
                body.RemoveAt(body.Count - 1);

                Direction? next = ChonHuong(game, snake, head, dir, body, goodFoods);
                if (next is null)
                {
                    break;
                }

                dir = next.Value;
                head = AiController.GetNextPosition(game, head, dir);
                if (!visited.Add(head))
                {
                    break;
                }

                path.Add(head);
            }

            return path;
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
