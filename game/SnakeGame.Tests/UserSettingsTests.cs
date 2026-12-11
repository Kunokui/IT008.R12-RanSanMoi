using SnakeGame.UI;

namespace SnakeGame.Tests;

// Lựa chọn âm thanh (phím M) được nhớ sau khi tắt game: ghi ra settings.json rồi đọc lại.
public class UserSettingsTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"snake-settings-{Guid.NewGuid():N}.json");

    public void Dispose()
    {
        if (File.Exists(_path))
            File.Delete(_path);
    }

    [Fact]
    public void ChuaCoFile_MacDinhBatAmThanh()
    {
        Assert.True(UserSettings.Load(_path).SoundEnabled);
    }

    [Fact]
    public void TatAmThanh_GhiRoiDocLai_VanTat()
    {
        var settings = UserSettings.Load(_path);
        settings.SoundEnabled = false;
        settings.Save();

        Assert.False(UserSettings.Load(_path).SoundEnabled);
    }

    [Fact]
    public void FileHong_DungMacDinh_KhongNemLoi()
    {
        File.WriteAllText(_path, "{ không phải json");

        Assert.True(UserSettings.Load(_path).SoundEnabled);
    }
}
