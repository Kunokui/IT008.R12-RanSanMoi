using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;
using SnakeGame.Core.Bosses;
using Point = SnakeGame.Core.Point;

namespace SnakeGame.AI
{
    public class BfsBot : IBotStrategy
    {
        public IReadOnlyList<Point> PlannedPath { get; private set; } = Array.Empty<Point>();
        private static readonly Direction[] AllDirections =
        {
            Direction.Up,
            Direction.Down,
            Direction.Left,
            Direction.Right,
        };

        // Bàn gần kín thì bot hay bám đuôi theo đúng một vòng cũ mà không dám ăn mồi, ván kéo dài mãi.
        // Đếm số bước chưa ăn được gì: quá một vòng bàn thì đổi đường bám đuôi, quá RiskLaps vòng thì liều ăn.
        private const int RiskLaps = 2;
        private readonly Random _random = new(1);
        private int _lastLength;
        private int _stepsWithoutFood;

        public Direction? ChooseDirection(GameEngine game, Snake snake)
        {
            PlannedPath = Array.Empty<Point>();

            _stepsWithoutFood = snake.Length == _lastLength ? _stepsWithoutFood + 1 : 0;
            _lastLength = snake.Length;
            int cells = game.Grid.Width * game.Grid.Height;
            bool changeRoute = _stepsWithoutFood > cells;
            bool takeRisk = _stepsWithoutFood > cells * RiskLaps;

            // Tập hợp các ô ngay trước đầu rắn đối thủ 
            HashSet<Point> enemyHeadZones = GetEnemyHeadZones(game, snake);

            // Tập hợp các ô vật cản trên bàn 
            HashSet<Point> blockedWithEnemy = BuildBlockedCells(game, snake, enemyHeadZones);

            // --- CHẾ ĐỘ BOSS: ưu tiên tìm đường ăn mồi đạn trước ---
            bool isBossMode = game.Rules.Any(r => r is BossRule);
            if (isBossMode)
            {
                
                HashSet<Point> bulletPositions = game.Foods
                    .Where(f => f.Type == FoodType.Bullet)
                    .Select(f => f.Position)
                    .ToHashSet();
                if (bulletPositions.Count > 0)
                {
                    List<Point>? pathToBullet = FindShortestPath(game, snake.Head, snake.Direction, bulletPositions, blockedWithEnemy);
                    if (pathToBullet is not null && pathToBullet.Count > 0)
                    {
                        if (CanReachTailAfterPath(game, snake, pathToBullet, enemyHeadZones))
                        {
                            PlannedPath = pathToBullet;
                            return GetDirectionToNeighbor(game, snake.Head, pathToBullet[0]);
                        }
                        else
                        {
                            blockedWithEnemy.Add(pathToBullet[^1]);
                        }
                    }
                }
            }

            // Lấy danh sách các ô có mồi ăn được 
            HashSet<Point> foodPositions = game.Foods
                .Where(f => f.Type != FoodType.Poison)
                .Select(f => f.Position)
                .ToHashSet();

            // Tìm đường BFS ngắn nhất tới mồi và kiểm tra sau khi ăn còn thấy đuôi không
            if (foodPositions.Count > 0)
            {
                List<Point>? pathToFood = FindShortestPath(game, snake.Head, snake.Direction, foodPositions, blockedWithEnemy);
                if (pathToFood is not null && pathToFood.Count > 0)
                {
                    // Quả cuối cùng: ăn xong là kín bàn, hết ván ngay nên không cần đường về đuôi
                    if (takeRisk || IsLastFood(game) || CanReachTailAfterPath(game, snake, pathToFood, enemyHeadZones))
                    {
                        PlannedPath = pathToFood;
                        return GetDirectionToNeighbor(game, snake.Head, pathToFood[0]);
                    }
                }
            }

            // Nếu ăn mồi sẽ bị tự nhốt
            Direction? tailDir = ChooseDirectionTowardsTail(game, snake, blockedWithEnemy, changeRoute ? _random : null);
            if (tailDir is not null)
            {
                PlannedPath = new List<Point> { AiController.GetNextPosition(game, snake, tailDir.Value) };
                return tailDir;
            }

            // Không còn đường về đuôi 
            // (Thử tránh vùng trước đầu đối thủ trước; nếu bí quá thì bỏ qua vùng đầu đối thủ miễn là IsSafe)
            Direction? mostOpenDir = ChooseMostOpenDirection(game, snake, blockedWithEnemy, avoidCells: enemyHeadZones)
                                  ?? ChooseMostOpenDirection(game, snake, BuildBlockedCells(game, snake, null), avoidCells: null)
                                  ?? ChooseMostOpenDirection(game, snake, BuildBlockedCells(game, snake, null, includeWarning: false), avoidCells: null);
            Direction finalDir = mostOpenDir ?? snake.Direction;
            PlannedPath = new List<Point> { AiController.GetNextPosition(game, snake, finalDir) };
            return finalDir;
        }


        // Trên bàn chỉ còn một quả mồi và không còn ô trống nào khác
        private static bool IsLastFood(GameEngine game) =>
            game.Foods.Count == 1 && FoodSpawner.GetEmptyCells(game).Count == 0;

        private static HashSet<Point> GetEnemyHeadZones(GameEngine game, Snake self)
        {
            var danger = new HashSet<Point>();
            foreach (Snake other in game.Snakes)
            {
                if (other == self || !other.IsAlive)
                {
                    continue;
                }

                // Các ô mà đầu đối thủ có thể bước tới ngay ở tick này
                foreach (Direction dir in AiController.GetValidDirections(other))
                {
                    Point enemyNext = AiController.GetNextPosition(game, other, dir);
                    if (game.Grid.Contains(enemyNext))
                    {
                        danger.Add(enemyNext);
                    }
                }
            }
            return danger;
        }


        private static HashSet<Point> BuildBlockedCells(GameEngine game, Snake self, HashSet<Point>? extraBlocked, bool includeWarning = true)
        {
            var blocked = new HashSet<Point>(game.Walls);

            // Các ô nguy hiểm do Boss tạo ra
            BossRule? bossRule = game.Rules.OfType<BossRule>().FirstOrDefault();
            if (bossRule is not null)
            {
                if (bossRule.Boss is { IsDefeated: false } boss)
                {
                    blocked.UnionWith(boss.Cells);
                }
                blocked.UnionWith(bossRule.DangerCells);
                if (includeWarning)
                {
                    blocked.UnionWith(bossRule.WarningCells);
                }
            }

            // Mồi độc coi như tường
            foreach (Food food in game.Foods)
            {
                if (food.Type == FoodType.Poison)
                {
                    blocked.Add(food.Position);
                }
            }

            // Thân các rắn đang sống (trừ đốt đuôi cuối nếu rắn đó không đang mọc dài)
            foreach (Snake s in game.Snakes)
            {
                if (!s.IsAlive)
                {
                    continue;
                }

                int count = s.PendingGrowth > 0 ? s.Length : s.Length - 1;
                for (int i = 0; i < count; i++)
                {
                    blocked.Add(s.Body[i]);
                }
            }

            // Cộng thêm các ô ngay trước đầu đối thủ
            if (extraBlocked is not null)
            {
                foreach (Point p in extraBlocked)
                {
                    blocked.Add(p);
                }
            }

            return blocked;
        }

        // BFS tìm đường tới ô mồi gần nhất
        private static List<Point>? FindShortestPath(
            GameEngine game,
            Point start,
            Direction currentDir,
            HashSet<Point> targets,
            HashSet<Point> blocked)
        {
            var queue = new Queue<Point>();
            var parent = new Dictionary<Point, Point>();
            var visited = new HashSet<Point> { start };

            // Bước đầu tiên từ đầu rắn: không được quay đầu 180°
            Direction opposite = currentDir.Opposite();
            foreach (Direction dir in AllDirections)
            {
                if (dir == opposite)
                {
                    continue;
                }

                Point next = StepPosition(game, start, dir);
                if (!game.Grid.Contains(next) || blocked.Contains(next) || !visited.Add(next))
                {
                    continue;
                }

                parent[next] = start;
                if (targets.Contains(next))
                {
                    return ReconstructPath(parent, start, next);
                }
                queue.Enqueue(next);
            }

            // Các bước tiếp theo trong hàng đợi BFS
            while (queue.Count > 0)
            {
                Point current = queue.Dequeue();
                foreach (Direction dir in AllDirections)
                {
                    Point next = StepPosition(game, current, dir);
                    if (!game.Grid.Contains(next) || blocked.Contains(next) || !visited.Add(next))
                    {
                        continue;
                    }

                    parent[next] = current;
                    if (targets.Contains(next))
                    {
                        return ReconstructPath(parent, start, next);
                    }
                    queue.Enqueue(next);
                }
            }

            return null;
        }

        private static List<Point> ReconstructPath(Dictionary<Point, Point> parent, Point start, Point goal)
        {
            var path = new List<Point>();
            Point cur = goal;
            while (cur != start)
            {
                path.Add(cur);
                cur = parent[cur];
            }
            path.Reverse(); // Đảo lại để path[0] là ô kế tiếp ngay sau đầu rắn
            return path;
        }

        // Giả lập ăn mồi
        private static bool CanReachTailAfterPath(
            GameEngine game,
            Snake snake,
            List<Point> pathToFood,
            HashSet<Point> enemyHeadZones)
        {
            // Giả lập vị trí thân rắn sau khi đi hết pathToFood và ăn mồi (dài thêm 1 đốt)
            int newLength = snake.Length + 1;
            var virtualBody = new List<Point>(newLength);

            // Phần đầu của thân mới là các bước cuối của pathToFood (đảo ngược từ đích về đầu)
            for (int i = pathToFood.Count - 1; i >= 0 && virtualBody.Count < newLength; i--)
            {
                virtualBody.Add(pathToFood[i]);
            }

            // Nếu pathToFood ngắn hơn chiều dài rắn thì nối thêm phần thân cũ chưa kịp dời hết
            for (int i = 0; i < snake.Body.Count && virtualBody.Count < newLength; i++)
            {
                virtualBody.Add(snake.Body[i]);
            }

            Direction virtualDir = virtualBody.Count >= 2
                         ? GetDirectionToNeighbor(game, virtualBody[1], virtualBody[0])
                         : snake.Direction;

            // Nếu quả mồi vừa ăn là Cổng dịch chuyển -> Đầu rắn (virtualBody[0]) sẽ bay sang đầu cổng bên kia!
            Food? eatenFood = game.FoodAt(pathToFood[^1]);
            if (eatenFood is not null && eatenFood.Type == FoodType.Portal)
            {
                Food? partner = PortalRule.FindPartner(game, eatenFood);
                if (partner is not null)
                {
                    virtualBody[0] = partner.Position;
                }
            }

            Point newHead = virtualBody[0];
            Point newTail = virtualBody[^1];

            // Tạo tập vật cản sau khi ăn mồi (bỏ ô newTail ra để làm đích đến)
            HashSet<Point> virtualBlocked = BuildBlockedCells(game, snake, enemyHeadZones);
            
            // Xoá vị trí thân cũ của rắn (vì sau khi bò tới mồi, thân cũ đã dời đi)
            foreach (Point oldPart in snake.Body)
            {
                virtualBlocked.Remove(oldPart);
            }
            // Đưa vị trí thân mới sau khi ăn mồi vào
            for (int i = 0; i < virtualBody.Count - 1; i++)
            {
                virtualBlocked.Add(virtualBody[i]);
            }
            virtualBlocked.Remove(newTail);

            // Kiểm tra xem từ đầu mới (newHead) còn tìm được đường BFS về tới đuôi mới (newTail) không
            var tailTarget = new HashSet<Point> { newTail };
            List<Point>? pathToTail = FindShortestPath(game, newHead, virtualDir, tailTarget, virtualBlocked);
            return pathToTail is not null;
        }

        // Khi chưa ăn mồi được ngay: chọn bước đi vẫn nhìn thấy đuôi (ưu tiên bước kéo dài đường về đuôi để câu giờ)
        // Có random thì chọn ngẫu nhiên trong các bước còn thấy đuôi, để thoát khỏi vòng lặp cũ
        private static Direction? ChooseDirectionTowardsTail(GameEngine game, Snake snake, HashSet<Point> blocked, Random? random)
        {
            Point tail = snake.Tail;
            var blockedExceptTail = new HashSet<Point>(blocked);
            blockedExceptTail.Remove(tail);

            Direction? bestDir = null;
            int maxDistToTail = -1;

            foreach (Direction dir in AiController.GetValidDirections(snake))
            {
                Point next = AiController.GetNextPosition(game, snake, dir);
                if (!AiController.IsSafe(game, snake, next) || blocked.Contains(next))
                {
                    continue;
                }

                // Kiểm tra từ ô next có đường về đuôi không
                var tailTarget = new HashSet<Point> { tail };

                int dist = next == tail
                    ? 1
                    : FindShortestPath(game, next, dir, tailTarget, blockedExceptTail)?.Count ?? -1;

                if (random is not null && dist > 0)
                {
                    dist = random.Next(1, int.MaxValue);
                }

                if (dist > maxDistToTail)
                {
                    maxDistToTail = dist;
                    bestDir = dir;
                }
            }

            return bestDir;
        }

        // Chọn bước đi nhiều ô trống nhất
        private static Direction? ChooseMostOpenDirection(
            GameEngine game,
            Snake snake,
            HashSet<Point> blocked,
            HashSet<Point>? avoidCells)
        {
            Direction? bestDir = null;
            int maxOpenCells = -1;

            foreach (Direction dir in AiController.GetValidDirections(snake))
            {
                Point next = AiController.GetNextPosition(game, snake, dir);
                if (!AiController.IsSafe(game, snake, next))
                {
                    continue;
                }

                if (avoidCells is not null && avoidCells.Contains(next))
                {
                    continue;
                }

                int openCells = CountReachableCells(game, next, blocked);
                if (openCells > maxOpenCells || (openCells == maxOpenCells && dir == snake.Direction))
                {
                    maxOpenCells = openCells;
                    bestDir = dir;
                }
            }

            return bestDir;
        }

        // Dùng BFS đếm tổng số ô trống liên thông có thể đi tới được từ ô start
        private static int CountReachableCells(GameEngine game, Point start, HashSet<Point> blocked)
        {
            var queue = new Queue<Point>();
            var visited = new HashSet<Point> { start };
            queue.Enqueue(start);

            int maxCheck = game.Grid.Width * game.Grid.Height;
            while (queue.Count > 0 && visited.Count < maxCheck)
            {
                Point current = queue.Dequeue();
                foreach (Direction dir in AllDirections)
                {
                    Point next = StepPosition(game, current, dir);
                    if (game.Grid.Contains(next) && !blocked.Contains(next) && visited.Add(next))
                    {
                        queue.Enqueue(next);
                    }
                }
            }

            return visited.Count;
        }

        // Các hàm phụ trợ
        private static Point StepPosition(GameEngine game, Point from, Direction dir)
        {
            Point next = from.Move(dir);
            if (AiController.CanWrapWall(game) && !game.Grid.Contains(next))
            {
                next = BorderlessRule.Wrap(next, game.Grid);
            }
            return next;
        }

        private static Direction GetDirectionToNeighbor(GameEngine game, Point from, Point to)
        {
            foreach (Direction dir in AllDirections)
            {
                if (StepPosition(game, from, dir) == to)
                {
                    return dir;
                }
            }
            return Direction.Right;
        }
    }
}