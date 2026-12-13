using SnakeGame.Core;
using SnakeGame.UI;

namespace SnakeGame.Tests;

// Chọn bài nhạc nền theo trạng thái ván (GameMusic.ForGame). Phần phát thật (MCI) cần loa nên không test ở đây.
public class GameMusicTests
{
    [Fact]
    public void VanThuong_NhacVanThuong()
    {
        Assert.Equal(MusicTrack.Normal, GameMusic.ForGame(GameState.Playing, ending: false, hasBoss: false, bossEnraged: false));
    }

    [Fact]
    public void VanBoss_NhacBoss_NoiGian_NhacNoiGian()
    {
        Assert.Equal(MusicTrack.Boss, GameMusic.ForGame(GameState.Playing, false, hasBoss: true, bossEnraged: false));
        Assert.Equal(MusicTrack.BossEnraged, GameMusic.ForGame(GameState.Playing, false, hasBoss: true, bossEnraged: true));
    }

    [Fact]
    public void TamDung_GiuBai_DeDungTaiCho()
    {
        // Tạm dừng không đổi bài: GameMusic.Play(track, paused: true) dừng tại chỗ rồi phát tiếp.
        Assert.Equal(MusicTrack.Boss, GameMusic.ForGame(GameState.Paused, false, hasBoss: true, bossEnraged: false));
    }

    [Theory]
    [InlineData(GameState.Playing, true)]
    [InlineData(GameState.GameOver, false)]
    [InlineData(GameState.GameOver, true)]
    public void RanChetChotKetQua_HoacHetVan_KhongCoNhac(GameState state, bool ending)
    {
        Assert.Equal(MusicTrack.None, GameMusic.ForGame(state, ending, hasBoss: false, bossEnraged: false));
        Assert.Equal(MusicTrack.None, GameMusic.ForGame(state, ending, hasBoss: true, bossEnraged: true));
    }

    [Fact]
    public void RanChet_TrongVanThat_EngineBaoDangKetThuc()
    {
        // Một rắn đâm tường: engine chốt kết quả, chờ nhấp nháy (IsEnding) trước khi GameOver; lúc đó đã không còn nhạc.
        var game = TestHelpers.CreateEngine(5, 5, new SnakeGame.Core.Modes.ClassicRule());
        game.GameOverDelayMs = 2000;
        game.AddSnake(0, Direction.Right, null, new Point(4, 2));
        game.Tick();

        Assert.Equal(GameState.Playing, game.State);
        Assert.True(game.IsEnding);
        Assert.Equal(MusicTrack.None, GameMusic.ForGame(game.State, game.IsEnding, hasBoss: false, bossEnraged: false));
    }
}
