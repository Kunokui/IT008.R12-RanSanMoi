using SnakeGame.AI;
using SnakeGame.Core;
using SnakeGame.Core.Foods;
namespace SnakeGame.Tests
{
    public class BfsBotTests
    {
        private static AiController CreateBfsBot() => new AiController(new BfsBot());
        private static AiController CreateGreedyBot() => new AiController(new GreedyBot());
        [Fact]
        public void ChooseDirection_CoTuongChan_DiToiMoiBangDuongNganNhat()
        {
            // Bàn 10x10, rắn ở (2, 5) đi sang Phải, mồi ở (6, 4).
            // Tường chắn dọc ở cột X = 4: (4, 4), (4, 5), (4, 6).
            // Đi vòng qua đầu trên của tường (4, 3) ngắn hơn đi vòng qua đầu dưới (4, 7): đúng 6 bước.
            var game = TestHelpers.CreateEngine(10, 10);
            var bot = CreateBfsBot();
            var snake = game.AddSnake(0, Direction.Right, bot, new Point(2, 5), new Point(1, 5));
            game.Walls.Add(new Point(4, 4));
            game.Walls.Add(new Point(4, 5));
            game.Walls.Add(new Point(4, 6));
            game.Foods.Add(new Food(new Point(6, 4)));
            // Bước 1: Kiểm tra PlannedPath lúc đầu tìm ra đúng đường ngắn nhất 7 bước tới (6, 4)
            game.Tick(1);
            Assert.Equal(7, bot.PlannedPath.Count);
            Assert.Equal(new Point(6, 4), bot.PlannedPath[^1]);
            // Đi nốt 6 bước còn lại (tổng cộng 1 + 6 = 7 bước) là tới đúng ô mồi (6, 4)
            game.Tick(6);
            Assert.True(snake.IsAlive);
            Assert.Equal(new Point(6, 4), snake.Head);
            Assert.Equal(1, snake.Score);
        }
        [Fact]
        public void ChooseDirection_NgoCutChuU_GreedyChuiVaoChetConBfsDiVongSongSot()
        {
            // Dựng tường hình chữ U bịt kín ô (4, 5) ở 3 phía (Trên, Dưới, Phải), chỉ mở cửa bên Trái.
            // Mồi đặt ở (7, 5) phía sau lưng chữ U.
            static GameEngine SetupTrapBoard(IController controller)
            {
                var g = TestHelpers.CreateEngine(10, 10);
                g.AddSnake(0, Direction.Right, controller, new Point(3, 5), new Point(2, 5));
                // Tường chữ U quanh ô (4, 5)
                g.Walls.Add(new Point(4, 4));
                g.Walls.Add(new Point(5, 4));
                g.Walls.Add(new Point(5, 5));
                g.Walls.Add(new Point(5, 6));
                g.Walls.Add(new Point(4, 6));
                g.Foods.Add(new Food(new Point(7, 5)));
                return g;
            }
            // 1. GreedyBot thấy ô (4, 5) gần mồi (7, 5) nhất nên chui thẳng vào đáy chữ U (4, 5) rồi chết ở tick thứ 2
            var greedyGame = SetupTrapBoard(CreateGreedyBot());
            greedyGame.Tick(1);
            Assert.Equal(new Point(4, 5), greedyGame.Snakes[0].Head); // Chui vào bẫy
            greedyGame.Tick(1);
            Assert.False(greedyGame.Snakes[0].IsAlive);              // Hết đường thoát -> Chết
            // 2. BfsBot biết (4, 5) là ngõ cụt nên rẽ Lên/Xuống ngay từ đầu, đi vòng qua chữ U và ăn được mồi
            var bfsGame = SetupTrapBoard(CreateBfsBot());
            bfsGame.Tick(1);
            Assert.NotEqual(new Point(4, 5), bfsGame.Snakes[0].Head); // Không chui vào bẫy (4, 5)
            // Cho chạy tiếp tới khi ăn xong quả mồi ở (7, 5)
            bfsGame.Tick(7);
            Assert.True(bfsGame.Snakes[0].IsAlive);
            Assert.Equal(1, bfsGame.Snakes[0].Score);
        }
        [Fact]
        public void ChooseDirection_MoiNamTrongHangCut_AnXongBiNhotThiDiTheoDuoi()
        {
            // Bàn 8x8. Đầu rắn ở (3, 2) đang đi Lên, thân dài 6 đốt, đuôi ở (1, 5).
            // Ô (4, 2) ngay bên Phải đầu rắn có quả mồi, nhưng (4, 2) bị tường bít kín cả 3 phía Trên (4, 1), Dưới (4, 3), Phải (5, 2).
            // Nếu rẽ Phải vào (4, 2) ăn mồi ngay thì thân rắn ở (3, 2) sẽ bịt kín lối ra duy nhất -> chết chắc ở bước sau!
            var game = TestHelpers.CreateEngine(8, 8);
            var snake = game.AddSnake(
                0,
                Direction.Up,
                CreateBfsBot(),
                new Point(3, 2), // Đầu
                new Point(3, 3),
                new Point(3, 4),
                new Point(3, 5),
                new Point(2, 5),
                new Point(1, 5)); // Đuôi
            // Tường bít 3 mặt quanh ô mồi (4, 2)
            game.Walls.Add(new Point(4, 1));
            game.Walls.Add(new Point(4, 3));
            game.Walls.Add(new Point(5, 2));
            game.Foods.Add(new Food(new Point(4, 2)));
            // Dù mồi nằm ngay sát bên Phải (4, 2), BfsBot giả lập thấy ăn xong mất đường về đuôi (1, 5)
            // nên bỏ qua không rẽ Phải mà đi tiếp theo hướng còn thấy đuôi!
            Direction? chosen = snake.Controller!.GetDirection(game, snake);
            Assert.NotEqual(Direction.Right, chosen);
            // Chạy tiếp vài bước, rắn vẫn sống khoẻ nhờ đi theo hướng về đuôi
            game.Tick(3);
            Assert.True(snake.IsAlive);
            Assert.Equal(0, snake.Score); // Chưa ăn quả mồi trong bẫy
        }
    }
}