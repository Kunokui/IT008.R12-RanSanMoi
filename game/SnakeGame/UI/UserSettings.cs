using System.Text.Json;

namespace SnakeGame.UI;

/// <summary>
/// Lựa chọn của người chơi cần nhớ sau khi tắt game (hiện có: bật/tắt âm thanh bằng phím M). Lưu thành
/// <c>settings.json</c> cạnh file exe, cùng chỗ với <c>highscore.json</c>.
/// </summary>
/// <remarks>
/// File hỏng, thiếu hoặc không ghi được (thư mục chỉ đọc) thì dùng mặc định và chơi tiếp, không báo lỗi:
/// mất một lựa chọn âm thanh không đáng làm gián đoạn ván.
/// </remarks>
internal sealed class UserSettings
{
    /// <summary>Đường dẫn file mặc định: <c>settings.json</c> cạnh file exe.</summary>
    public static string DefaultPath { get; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json");

    private static UserSettings? _current;

    /// <summary>Bản đang dùng, đọc từ <see cref="DefaultPath"/> lần đầu được hỏi.</summary>
    public static UserSettings Current => _current ??= Load(DefaultPath);

    /// <summary>Có âm thanh không. Mặc định bật.</summary>
    public bool SoundEnabled { get; set; } = true;

    /// <summary>File đã đọc ra bản này, <see cref="Save"/> ghi lại vào đó.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public string FilePath { get; private set; } = DefaultPath;

    /// <summary>Đọc từ <paramref name="path"/>; không có file hoặc file hỏng thì trả về mặc định.</summary>
    public static UserSettings Load(string path)
    {
        UserSettings settings;
        try
        {
            settings = File.Exists(path)
                ? JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(path)) ?? new UserSettings()
                : new UserSettings();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            settings = new UserSettings();
        }

        settings.FilePath = path;
        return settings;
    }

    /// <summary>Ghi ra file. Không ghi được thì bỏ qua (lựa chọn vẫn đúng tới khi tắt game).</summary>
    public void Save()
    {
        try
        {
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
        }
    }
}
