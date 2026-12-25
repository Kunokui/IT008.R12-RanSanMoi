using System;
using System.Collections.Generic;
using System.Text;
using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;
using Point = SnakeGame.Core.Point;

namespace SnakeGame.AI
{
    public interface IBotStrategy
    {
        Direction? ChooseDirection(GameEngine game, Snake snake);
        
        // Lưu trữ đường đi dự kiến của bot, để hiển thị trên màn hình
        IReadOnlyList<Point> PlannedPath => Array.Empty<Point>();
    }
    public class AiController : IController
    {
        private IBotStrategy LoaiBot;
        public AiController(IBotStrategy bot)
        {
            LoaiBot = bot;
        }
        public IReadOnlyList<Point> PlannedPath => LoaiBot.PlannedPath;
        public Direction? GetDirection(GameEngine game, Snake snake)
        {
            return LoaiBot.ChooseDirection(game, snake);
        }

        public static bool CanWrapWall(GameEngine game)
        {
            return game.Rules.Any(r => r is BorderlessRule || r is RelaxRule);
        }
        private static readonly Direction[] AllDirections =
        {
            Direction.Up,
            Direction.Down,
            Direction.Left,
            Direction.Right,
        };
        // Lấy các hướng không bị ngược 180° so với hướng hiện tại
        public static IEnumerable<Direction> GetValidDirections(Snake snake) => GetValidDirections(snake.Direction);

        public static IEnumerable<Direction> GetValidDirections(Direction current)
        {
            Direction opposite = current.Opposite();
            foreach (Direction dir in AllDirections)
            {
                if (dir != opposite)
                {
                    yield return dir;
                }
            }
        }

        public static Point GetNextPosition(GameEngine game, Snake snake, Direction dir) => GetNextPosition(game, snake.Head, dir);

        public static Point GetNextPosition(GameEngine game, Point head, Direction dir)
        {
            Point next = head.Move(dir);
            // Nếu đang bật chế độ Không viền/Thư giãn và bước ra ngoài biên -> xuyên sang cạnh đối diện
            bool isBorderless = game.Rules.Any(r => r is BorderlessRule or RelaxRule);
            if (isBorderless && !game.Grid.Contains(next))
            {
                next = BorderlessRule.Wrap(next, game.Grid);
            }
            return next;
        }

        // ownBody: thân giả định của chính con rắn này khi tính trước nhiều bước; bỏ trống thì lấy thân thật
        public static bool IsSafe(GameEngine game, Snake snake, Point next, IReadOnlyList<Point>? ownBody = null)
        {
            // 1. Ra ngoài biên bàn chơi
            if (!game.Grid.Contains(next))
            {
                return false;
            }
            // 2. Đâm vào tường chướng ngại vật trong bàn (chế độ Mọc tường)
            if (game.Walls.Contains(next))
            {
                return false;
            }

            // 3. Đâm vào ô nguy hiểm của Boss
            BossRule? bossRule = game.Rules.OfType<BossRule>().FirstOrDefault();
            if (bossRule is not null)
            {
                if (bossRule.IsObstacle(game, next) || bossRule.DangerCells.Contains(next))
                {
                    return false;
                }
            }

            Food? foodAtNext = game.FoodAt(next);
            // 4. Ăn mồi độc (chế độ Mọc mồi độc)
            if (foodAtNext is not null && foodAtNext.Type == FoodType.Poison)
            {
                return false;
            }
            // 5. Kiểm tra va chạm với thân của tất cả các rắn đang sống (kể cả chính mình)
            bool snakeWillGrow = snake.PendingGrowth > 0 || (foodAtNext is not null && foodAtNext.Growth > 0);
            foreach (Snake other in game.Snakes)
            {
                if (!other.IsAlive)
                {
                    continue;
                }
                // Nếu là chính mình thì xem bước này có ăn mồi mọc dài không; nếu là rắn khác thì xem PendingGrowth
                bool keepsTail = (other == snake) ? snakeWillGrow : (other.PendingGrowth > 0);
                // Nếu giữ đuôi thì xét hết Length đốt; nếu đuôi dời đi thì bỏ qua đốt cuối (Length - 1)
                IReadOnlyList<Point> body = (other == snake && ownBody is not null) ? ownBody : other.Body;
                int count = keepsTail ? body.Count : body.Count - 1;
                for (int i = 0; i < count; i++)
                {
                    if (body[i] == next)
                    {
                        return false; // Đâm vào thân rắn -> Không an toàn
                    }
                }
            }
            return true; // Vượt qua hết 4 kiểm tra -> Ô này AN TOÀN!
        }


    }
}
