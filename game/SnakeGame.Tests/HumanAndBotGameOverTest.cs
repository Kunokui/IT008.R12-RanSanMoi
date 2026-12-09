using SnakeGame.Core;
using SnakeGame.Core.Modes;
namespace SnakeGame.Tests
{
    public class HumanAndBotGameOverTests
    {
        private static GameEngine CreateEngineWithPlayers(params PlayerKind[] players)
        {
            var settings = new GameSettings
            {
                Width = 10,
                Height = 10,
                FoodCount = 0,
                Players = players,
            };
            settings.Rules.Add(new ClassicRule());
            return new GameEngine(settings, new Random(1));
        }
        [Fact]
        public void MotNguoiVaHaiBot_NguoiChet_HetVanNgayVaBotDiemCaoHonThang()
        {
            var game = CreateEngineWithPlayers(PlayerKind.Arrows, PlayerKind.BotEasy, PlayerKind.BotMedium);
            // Rắn người (id 0) ở sát mép phải (9, 2) đi sang Phải -> tick 1 đụng tường chết
            var human = game.AddSnake(0, Direction.Right, null, new Point(9, 2), new Point(8, 2));
            // Hai bot ở giữa bàn -> vẫn sống sau tick 1
            var bot1 = game.AddSnake(1, Direction.Right, null, new Point(4, 5), new Point(3, 5));
            var bot2 = game.AddSnake(2, Direction.Right, null, new Point(4, 8), new Point(3, 8));
            game.AddScore(bot2, 5); // bot2 có điểm cao hơn bot1
            GameOverEventArgs? ketThuc = null;
            game.GameOver += (_, e) => ketThuc = e;
            game.Tick();
            Assert.False(human.IsAlive);
            Assert.True(bot1.IsAlive);
            Assert.True(bot2.IsAlive);
            Assert.Equal(GameState.GameOver, game.State);
            Assert.Same(bot2, ketThuc?.Winner); // bot2 còn sống và điểm cao nhất -> thắng
        }
        [Fact]
        public void MotNguoiVaHaiBot_MotBotChet_VanVanTiepTuc()
        {
            var game = CreateEngineWithPlayers(PlayerKind.Arrows, PlayerKind.BotEasy, PlayerKind.BotMedium);
            var human = game.AddSnake(0, Direction.Right, null, new Point(4, 2), new Point(3, 2));
            // bot1 ở sát mép phải -> tick 1 chết
            var bot1 = game.AddSnake(1, Direction.Right, null, new Point(9, 5), new Point(8, 5));
            var bot2 = game.AddSnake(2, Direction.Right, null, new Point(4, 8), new Point(3, 8));
            game.Tick();
            Assert.True(human.IsAlive);
            Assert.False(bot1.IsAlive);
            Assert.True(bot2.IsAlive);
            Assert.Equal(GameState.Playing, game.State); // Rắn người vẫn sống -> chơi tiếp
        }
        [Fact]
        public void HaiNguoiVaHaiBot_ChiHetVanKhiCaHaiNguoiDeuChet()
        {
            var game = CreateEngineWithPlayers(PlayerKind.Arrows, PlayerKind.Wasd, PlayerKind.BotEasy, PlayerKind.BotMedium);
            // Người 1 chết ở tick 1; Người 2 chết ở tick 2
            var human1 = game.AddSnake(0, Direction.Right, null, new Point(9, 1), new Point(8, 1));
            var human2 = game.AddSnake(1, Direction.Right, null, new Point(8, 3), new Point(7, 3));
            var bot1 = game.AddSnake(2, Direction.Right, null, new Point(3, 6), new Point(2, 6));
            var bot2 = game.AddSnake(3, Direction.Right, null, new Point(3, 8), new Point(2, 8));
            // Tick 1: Người 1 chết, Người 2 vẫn còn sống -> chưa hết ván
            game.Tick();
            Assert.False(human1.IsAlive);
            Assert.True(human2.IsAlive);
            Assert.Equal(GameState.Playing, game.State);
            // Tick 2: Người 2 chết nốt -> mọi rắn người đã chết -> hết ván ngay dù còn 2 bot sống
            game.Tick();
            Assert.False(human2.IsAlive);
            Assert.True(bot1.IsAlive);
            Assert.True(bot2.IsAlive);
            Assert.Equal(GameState.GameOver, game.State);
        }
        [Fact]
        public void ChiCoBaBot_MotBotChetVanTiepTuc_DenKhiConMotBotCuoiCung()
        {
            var game = CreateEngineWithPlayers(PlayerKind.BotEasy, PlayerKind.BotMedium, PlayerKind.BotHard);
            // bot1 chết ở tick 1; bot2 chết ở tick 2; bot3 sống sót cuối cùng
            var bot1 = game.AddSnake(0, Direction.Right, null, new Point(9, 2), new Point(8, 2));
            var bot2 = game.AddSnake(1, Direction.Right, null, new Point(8, 5), new Point(7, 5));
            var bot3 = game.AddSnake(2, Direction.Right, null, new Point(3, 8), new Point(2, 8));
            GameOverEventArgs? ketThuc = null;
            game.GameOver += (_, e) => ketThuc = e;
            // Tick 1: bot1 chết, còn 2 bot -> chế độ Xem máy chơi vẫn tiếp tục
            game.Tick();
            Assert.False(bot1.IsAlive);
            Assert.Equal(GameState.Playing, game.State);
            // Tick 2: bot2 chết, chỉ còn bot3 -> kết thúc ván, bot3 thắng
            game.Tick();
            Assert.False(bot2.IsAlive);
            Assert.True(bot3.IsAlive);
            Assert.Equal(GameState.GameOver, game.State);
            Assert.Same(bot3, ketThuc?.Winner);
        }
    }
}