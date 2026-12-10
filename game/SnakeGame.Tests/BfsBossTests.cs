using SnakeGame.AI;
using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests
{
    public class BfsBossTests
    {
        private static AiController CreateBfsBot() => new AiController(new BfsBot());

        [Fact]
        public void ChooseDirection_CheDoBoss_NeOChiemCuaBoss()
        {
            // Bàn 12x12, boss đứng yên (MoveSeconds = 0) và chưa ra đòn (StartDelaySeconds = 100)
            var bossRule = new BossRule { MoveSeconds = 0, StartDelaySeconds = 100 };
            var game = TestHelpers.CreateEngine(12, 12, bossRule);
            game.Start(); // Sinh boss ở giữa bàn (khoảng ô 5,5 .. 6,6)
            game.Foods.Clear();

            Point bp = bossRule.Boss!.Position;
            // Đặt đầu rắn ngay sát bên trái boss, đang đi sang Phải; đặt mồi ở bên phải boss
            var snake = game.AddSnake(0, Direction.Right, CreateBfsBot(), new Point(bp.X - 1, bp.Y), new Point(bp.X - 2, bp.Y));
            game.Foods.Add(new Food(new Point(bp.X + Boss.Size, bp.Y), FoodType.Normal));

            game.Tick(1);

            // Rắn không được đi thẳng đâm vào boss mà phải rẽ Lên/Xuống và vẫn sống
            Assert.True(snake.IsAlive);
            Assert.False(bossRule.Boss.Contains(snake.Head));
        }

        [Fact]
        public void ChooseDirection_CheDoBoss_NeWarningCellsVaDangerCells()
        {
            // Tạo đòn đánh cố định đánh đúng vào ô (4, 1)
            var attack = new FixedAttack(new Point(4, 1));
            var bossRule = new BossRule(new[] { attack })
            {
                MoveSeconds = 0,
                MinWarningTicks = 1, // Đòn thử báo trước 0,01 giây: đúng 1 tick, không bị sàn 6 tick
                StartDelaySeconds = 0.01, // Sau 1 tick sẽ chuyển sang giai đoạn Warning
            };

            var game = TestHelpers.CreateEngine(12, 12, bossRule);
            // Thêm 1 rắn phụ ở góc dưới để ván chạy bình thường
            game.AddSnake(0, Direction.Right, null, new Point(1, 10), new Point(0, 10));

            // Tick 1: Boss chuyển sang pha Warning, ô (4, 1) nằm trong WarningCells
            game.Tick(1);
            Assert.Equal(BossPhase.Warning, bossRule.Phase);
            Assert.Contains(new Point(4, 1), bossRule.WarningCells);

            game.Foods.Clear();
            game.Foods.Add(new Food(new Point(6, 1), FoodType.Normal));

            // Dựng rắn thử ở (3, 1) đi sang Phải về phía mồi (6, 1) -> ô (4, 1) đang cảnh báo
            var bot = new BfsBot();
            var probeSnake = new Snake(99, new Point(3, 1), Direction.Right, 2);

            Direction? dirWhenWarning = bot.ChooseDirection(game, probeSnake);
            Assert.NotEqual(Direction.Right, dirWhenWarning); // Phải rẽ né WarningCells (4, 1)

            // Tick 2: Boss chuyển sang pha Attacking, ô (4, 1) nằm trong DangerCells
            game.Tick(1);
            Assert.Equal(BossPhase.Attacking, bossRule.Phase);
            Assert.Contains(new Point(4, 1), bossRule.DangerCells);

            Direction? dirWhenDanger = bot.ChooseDirection(game, probeSnake);
            Assert.NotEqual(Direction.Right, dirWhenDanger); // Phải rẽ né DangerCells (4, 1)
        }

        [Fact]
        public void ChooseDirection_CheDoBoss_UuTienMoiDanHonMoiThuong()
        {
            var bossRule = new BossRule { MoveSeconds = 0, StartDelaySeconds = 100 };
            var game = TestHelpers.CreateEngine(12, 12, bossRule);
            var bot = CreateBfsBot();
            var snake = game.AddSnake(0, Direction.Right, bot, new Point(3, 1), new Point(2, 1));

            game.Start();
            game.Foods.Clear();

            // Mồi thường ở ngay trước mặt (4, 1) cách chỉ 1 bước;
            // Mồi đạn ở phía dưới (3, 4) cách 3 bước
            game.Foods.Add(new Food(new Point(4, 1), FoodType.Normal));
            game.Foods.Add(BossRule.CreateBulletFood(new Point(3, 4)));

            Direction? chosen = bot.GetDirection(game, snake);

            // Trong chế độ boss, bot phải ưu tiên rẽ Xuống đi ăn mồi đạn (3, 4) thay vì ăn mồi thường (4, 1)
            Assert.Equal(Direction.Down, chosen);
            Assert.Equal(new Point(3, 4), bot.PlannedPath[^1]);
        }

        // Đòn tấn công giả dùng trong unit test: luôn đánh vào danh sách ô cố định
        private sealed class FixedAttack(params Point[] cells) : IBossAttack
        {
            public string Ten => "Đòn thử nghiệm";
            public double WarningSeconds => 0.01;
            public double ActiveSeconds => 1.0;

            public IReadOnlyCollection<Point> ChooseCells(GameEngine game, Boss boss) => cells;
        }
    }
}