using SnakeGame.AI;
using SnakeGame.Core;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests
{
    public class GreedyBotTests
    {
        private static AiController CreateBot() => new AiController(new GreedyBot());

        [Fact]
        public void ChooseDirection_DiVePhiaMoi_VaAnDuocMoi()
        {
            // Rắn ở (2, 5) đang đi sang Phải, mồi nằm ở phía trên (4, 3)
            var game = TestHelpers.CreateEngine(10, 10);
            var snake = game.AddSnake(0, Direction.Right, CreateBot(), new Point(2, 5), new Point(1, 5));
            game.Foods.Add(new Food(new Point(4, 3)));

            // Sau 4 bước (2 bước ngang + 2 bước lên), rắn phải tự tìm tới đúng ô mồi (4, 3) và ăn được mồi
            game.Tick(4);

            Assert.True(snake.IsAlive);
            Assert.Equal(new Point(4, 3), snake.Head);
            Assert.Equal(1, snake.Score);
        }

        [Fact]
        public void ChooseDirection_SapDamCanhBanVaTuongTrongBan_TuDongReTranh()
        {
            // 1. Tránh cạnh bàn: Rắn ở sát mép phải (4, 2) của bàn 5x5, đang đi sang Phải
            var game1 = TestHelpers.CreateEngine(5, 5);
            var snake1 = game1.AddSnake(0, Direction.Right, CreateBot(), new Point(4, 2), new Point(3, 2));

            game1.Tick();
            Assert.True(snake1.IsAlive); // Không đâm vào cạnh phải (x = 5)

            // 2. Tránh tường mọc trong bàn (game.Walls): Rắn ở (3, 5) đi sang Phải, मồi ở (6, 5), nhưng ô (4, 5) có tường chặn
            var game2 = TestHelpers.CreateEngine(10, 10);
            var snake2 = game2.AddSnake(0, Direction.Right, CreateBot(), new Point(3, 5), new Point(2, 5));
            game2.Walls.Add(new Point(4, 5));
            game2.Foods.Add(new Food(new Point(6, 5)));

            game2.Tick();
            Assert.True(snake2.IsAlive);
            Assert.NotEqual(new Point(4, 5), snake2.Head); // Phải rẽ Lên hoặc Xuống để né ô tường (4, 5)
        }

        [Fact]
        public void ChooseDirection_ThanMinhChanTruocMat_ReTranhThanMinh()
        {
            var game = TestHelpers.CreateEngine(10, 10);
            // Đầu rắn ở (3, 3) đang đi Lên, nhưng ô ngay phía trên (3, 2) là thân của chính mình
            var snake = game.AddSnake(
                0,
                Direction.Up,
                CreateBot(),
                new Point(3, 3), // Đầu
                new Point(2, 3),
                new Point(2, 2),
                new Point(3, 2), // Đốt thân chặn ngay trước mặt (3, 2)
                new Point(4, 2),
                new Point(4, 1));
            game.Foods.Add(new Food(new Point(3, 0))); // Mồi nằm ở phía trên (3, 0)

            game.Tick();

            // Dù mồi ở phía trên nhưng ô (3, 2) có thân mình nên bot phải rẽ sang Phải (4, 3) chứ không đi Lên
            Assert.True(snake.IsAlive);
            Assert.Equal(new Point(4, 3), snake.Head);
        }

        [Fact]
        public void ChooseDirection_RanKhacChanTruocMat_ReTranhRanKhac()
        {
            var game = TestHelpers.CreateEngine(10, 10);
            // Rắn AI ở (3, 5) đi sang Phải, mồi ở (6, 5)
            var botSnake = game.AddSnake(0, Direction.Right, CreateBot(), new Point(3, 5), new Point(2, 5));
            // Rắn thứ 2 nằm chắn ngang ở cột X = 4: (4, 4), (4, 5), (4, 6)
            game.AddSnake(1, Direction.Down, null, new Point(4, 6), new Point(4, 5), new Point(4, 4));
            game.Foods.Add(new Food(new Point(6, 5)));

            Direction? chosen = botSnake.Controller!.GetDirection(game, botSnake);

            // Đi thẳng sang Phải (4, 5) sẽ đâm vào thân rắn 2, nên bot phải rẽ Lên hoặc Xuống
            Assert.NotEqual(Direction.Right, chosen);
        }

        [Fact]
        public void ChooseDirection_MoiOPhiaSauLung_KhongQuayDau180Do()
        {
            var game = TestHelpers.CreateEngine(10, 10);
            // Rắn đang đi sang Phải, đầu ở (5, 5), nhưng mồi nằm ngay phía sau lưng ở bên Trái (1, 5)
            var snake = game.AddSnake(0, Direction.Right, CreateBot(), new Point(5, 5), new Point(4, 5), new Point(3, 5));
            game.Foods.Add(new Food(new Point(1, 5)));

            Direction? chosen = snake.Controller!.GetDirection(game, snake);

            // Không được chọn hướng Left (ngược 180° với Right)
            Assert.NotEqual(Direction.Left, chosen);

            game.Tick();
            Assert.True(snake.IsAlive);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public void PlannedPath_KetThucOMoi_VaRanDiDungDuongDaTinh(int seed)
        {
            // Bàn trống, một mồi: đường dự tính phải trùng từng bước rắn đi thật cho tới khi ăn mồi
            var random = new Random(seed);
            var bot = new GreedyBot();
            var game = TestHelpers.CreateEngine(15, 10);
            var snake = game.AddSnake(0, Direction.Right, new AiController(bot),
                new Point(5, 5), new Point(4, 5), new Point(3, 5));
            var food = new Point(random.Next(15), random.Next(5));
            game.Foods.Add(new Food(food));

            bot.ChooseDirection(game, snake);
            var path = bot.PlannedPath.ToList();

            Assert.Equal(food, path[^1]);
            foreach (Point step in path)
            {
                game.Tick();
                Assert.Equal(step, snake.Head);
            }
            Assert.Equal(1, snake.Score);
        }

        [Fact]
        public void PlannedPath_MoiBiTuongBaoKin_VanDungLaiKhongLapVoHan()
        {
            var bot = new GreedyBot();
            var game = TestHelpers.CreateEngine(10, 10);
            var snake = game.AddSnake(0, Direction.Right, new AiController(bot), new Point(2, 5), new Point(1, 5));
            game.Foods.Add(new Food(new Point(7, 5)));
            game.Walls.UnionWith([new Point(6, 5), new Point(8, 5), new Point(7, 4), new Point(7, 6)]);

            bot.ChooseDirection(game, snake);

            Assert.NotEmpty(bot.PlannedPath);
            Assert.Equal(bot.PlannedPath.Count, bot.PlannedPath.Distinct().Count());
            Assert.DoesNotContain(bot.PlannedPath, game.Walls.Contains);
        }

        [Fact]
        public void ChooseDirection_KhongConDuongAnToan_KhongBaoLoi()
        {
            var game = TestHelpers.CreateEngine(5, 5);
            // Đầu rắn ở góc trên-trái (0, 0) đang đi Lên, xung quanh (1, 0) và (0, 1) đều bị tường bít kín
            var snake = game.AddSnake(0, Direction.Up, CreateBot(), new Point(0, 0), new Point(0, 1));
            game.Walls.Add(new Point(1, 0));

            // Khi không còn đường nào an toàn, gọi GetDirection và Tick không được quăng Exception
            Direction? chosen = Record.Exception(() =>
            {
                var dir = snake.Controller!.GetDirection(game, snake);
                Assert.NotNull(dir);
                game.Tick();
            }) is var ex ? null : Direction.Up;

            Assert.Null(ex);
        }
    }
}