using Microsoft.VisualStudio.TestPlatform.Utilities;
using SnakeGame.AI;
using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;
using Xunit.Abstractions;
namespace SnakeGame.Tests
{
    public class BfsBotTests
    {
        private static AiController CreateBfsBot() => new AiController(new BfsBot());
        private static AiController CreateGreedyBot() => new AiController(new GreedyBot());
        private readonly ITestOutputHelper _output;
        // xUnit tự động truyền ITestOutputHelper vào constructor này
        public BfsBotTests(ITestOutputHelper output)
        {
            _output = output;
        }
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

        [Fact]
        public void ChooseDirection_CongDichChuyenCoDauKiaNamTrongNgoCut_KhongChuiVaoCong()
        {
            // Bàn 10x10 có bật PortalRule (PairCount = 0 để tự đặt cặp cổng cố định trong test)
            var game = TestHelpers.CreateEngine(10, 10, new PortalRule { PairCount = 0 });
            var snake = game.AddSnake(
                0,
                Direction.Right,
                CreateBfsBot(),
                new Point(3, 5), // Đầu
                new Point(2, 5),
                new Point(1, 5),
                new Point(1, 6)); // Đuôi
                                  // Cổng 1 ở ngay trước mặt đầu rắn (4, 5) - nhìn bề ngoài rất thông thoáng
            game.Foods.Add(new Food(new Point(4, 5), FoodType.Portal) { PairId = 1 });
            // Nhưng đầu cổng bên kia (8, 8) lại nằm trong ngõ cụt bị tường bít kín 4 hướng
            game.Foods.Add(new Food(new Point(8, 8), FoodType.Portal) { PairId = 1 });
            game.Walls.Add(new Point(8, 7));
            game.Walls.Add(new Point(8, 9));
            game.Walls.Add(new Point(7, 8));
            game.Walls.Add(new Point(9, 8));
            // BfsBot giả lập dịch chuyển sang (8, 8) thấy bị nhốt nên KHÔNG đi sang Phải vào cổng (4, 5)
            Direction? chosen = snake.Controller!.GetDirection(game, snake);
            Assert.NotEqual(Direction.Right, chosen);
            // Sau khi bước đi, rắn không chui vào cổng và vẫn sống
            game.Tick(1);
            Assert.True(snake.IsAlive);
            Assert.NotEqual(new Point(8, 8), snake.Head);
        }

        [Fact(Skip = "Chỉ chạy khi cần lấy số liệu báo cáo")]
        public void ThongKe50Van_SoSanhBfsVaGreedy_BfsDiemCaoVaSongLauHon()
        {
            const int soVan = 50;
            const int gioiHanTick = 2000; // Giới hạn tối đa mỗi ván 2000 bước để test chạy nhanh
            var greedyStats = ChayNhieuVan(() => new GreedyBot(), soVan, gioiHanTick);
            var bfsStats = ChayNhieuVan(() => new BfsBot(), soVan, gioiHanTick);
            // In bảng kết quả ra cửa sổ Test Explorer (bấm vào tên test trong Test Explorer sẽ thấy)
            _output.WriteLine($"=== KẾT QUẢ CHẠY {soVan} VÁN (Bàn 15x10, Cổ điển, Giới hạn {gioiHanTick} tick/ván) ===");
            _output.WriteLine($"1. GreedyBot (Dễ):");
            _output.WriteLine($"   - Điểm trung bình : {greedyStats.DiemTrungBinh:F2} (Cao nhất: {greedyStats.DiemCaoNhat})");
            _output.WriteLine($"   - Số tick sống TB : {greedyStats.TickTrungBinh:F1} ticks");
            _output.WriteLine($"   - Tỉ lệ tự chết   : {greedyStats.TiLeTuChet:F1}% ({greedyStats.SoVanChet}/{soVan} ván)");
            _output.WriteLine("");
            _output.WriteLine($"2. BfsBot (Trung bình):");
            _output.WriteLine($"   - Điểm trung bình : {bfsStats.DiemTrungBinh:F2} (Cao nhất: {bfsStats.DiemCaoNhat})");
            _output.WriteLine($"   - Số tick sống TB : {bfsStats.TickTrungBinh:F1} ticks");
            _output.WriteLine($"   - Tỉ lệ tự chết   : {bfsStats.TiLeTuChet:F1}% ({bfsStats.SoVanChet}/{soVan} ván)");
            // Khẳng định BFS đạt điểm trung bình và thời gian sống cao hơn hẳn Greedy
            Assert.True(bfsStats.DiemTrungBinh > greedyStats.DiemTrungBinh);
            Assert.True(bfsStats.TickTrungBinh > greedyStats.TickTrungBinh);
        }
        private static (double DiemTrungBinh, int DiemCaoNhat, double TickTrungBinh, int SoVanChet, double TiLeTuChet)
            ChayNhieuVan(Func<IBotStrategy> taoBot, int soVan, int gioiHanTick)
        {
            long tongDiem = 0;
            int diemCaoNhat = 0;
            long tongTick = 0;
            int soVanChet = 0;
            for (int seed = 1; seed <= soVan; seed++)
            {
                var settings = GameSettings.Create(MapSize.Small, GameSpeed.Normal, foodCount: 1);
                settings.Rules.Add(new ClassicRule());
                var game = new GameEngine(settings, new Random(seed));
                var snake = game.AddSnake(new AiController(taoBot()));
                while (game.State == GameState.Playing && game.TickCount < gioiHanTick)
                {
                    game.Tick();
                }
                tongDiem += snake.Score;
                if (snake.Score > diemCaoNhat)
                {
                    diemCaoNhat = snake.Score;
                }
                tongTick += game.TickCount;
                if (!snake.IsAlive)
                {
                    soVanChet++;
                }
            }
            double diemTB = (double)tongDiem / soVan;
            double tickTB = (double)tongTick / soVan;
            double tiLeChet = (double)soVanChet * 100.0 / soVan;
            return (diemTB, diemCaoNhat, tickTB, soVanChet, tiLeChet);
        }
    }
}