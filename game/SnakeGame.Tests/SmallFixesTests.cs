using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;
using SnakeGame.UI;

namespace SnakeGame.Tests;

// Các lỗi nhỏ sửa ngày 25/12: cổng sinh sát cạnh bàn, điểm không lọt bảng vẫn báo đã lưu.
public class SmallFixesTests
{
    [Fact]
    public void Cong_KhongSinhSatCanhBan()
    {
        for (int seed = 0; seed < 300; seed++)
        {
            var settings = GameSettings.Create((MapSize)(seed % 3), GameSpeed.Normal);
            ModeCatalog.Apply(settings, [GameMode.Portal]);
            var game = new GameEngine(settings, new Random(seed));
            game.AddSnake(controller: null);
            game.Start();

            var portals = game.Foods.FindAll(f => f.Type == FoodType.Portal);
            Assert.Equal(2, portals.Count);
            Assert.All(portals, f =>
            {
                Assert.InRange(f.Position.X, 1, game.Grid.Width - 2);
                Assert.InRange(f.Position.Y, 1, game.Grid.Height - 2);
            });
        }
    }

    [Fact]
    public void IsTopScore_BangDu10_ChiNhanDiemCaoHonHang10()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
        try
        {
            Assert.True(HighScoreManager.IsTopScore(0, path));
            for (int i = 1; i <= 10; i++)
            {
                HighScoreManager.AddScore("A", i * 10, "Cổ điển", path);
            }

            Assert.False(HighScoreManager.IsTopScore(10, path));
            Assert.True(HighScoreManager.IsTopScore(11, path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
