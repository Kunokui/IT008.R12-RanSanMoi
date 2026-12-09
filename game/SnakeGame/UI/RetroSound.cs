using System.Media;

namespace SnakeGame.UI;

/// <summary>
/// Tiếng "bíp" kiểu máy chơi game cũ khi bấm nút. Âm thanh tự sinh trong bộ nhớ (sóng vuông), không cần file .wav.
/// </summary>
/// <remarks>
/// File WAV = phần đầu 44 byte (RIFF, fmt, data) + các mẫu âm. Ở đây dùng 8 bit một kênh, 22050 mẫu/giây:
/// mỗi mẫu là một byte, 128 là im lặng. Sóng vuông là tiếng đặc trưng của máy 8 bit: mẫu nhảy qua lại giữa hai mức.
/// Tiếng bíp gồm hai nốt ngắn đi lên (880 Hz rồi 1320 Hz), nhỏ dần ở cuối để không bị "tách".
/// <see cref="SoundPlayer.Play"/> phát ở luồng khác nên không làm khựng giao diện.
/// </remarks>
internal static class RetroSound
{
    private const int SampleRate = 22050;

    /// <summary>Tắt/bật tiếng bíp. Phím M trong ván (<see cref="GameAudio.Enabled"/>) cũng tắt luôn tiếng bíp.</summary>
    public static bool Enabled { get; set; } = true;

    private static readonly Lazy<SoundPlayer?> ClickPlayer = new(() => CreatePlayer(Click880To1320()));

    /// <summary>Phát tiếng bíp khi bấm nút. Máy không có loa hoặc lỗi âm thanh thì bỏ qua.</summary>
    public static void Click()
    {
        if (!Enabled || !GameAudio.Enabled)
            return;
        try
        {
            ClickPlayer.Value?.Play();
        }
        catch (InvalidOperationException)
        {
            // Không phát được thì thôi, nút vẫn chạy bình thường.
        }
    }

    private static byte[] Click880To1320()
    {
        var samples = new List<byte>();
        AddSquare(samples, 880, 0.030, volume: 0.22);
        AddSquare(samples, 1320, 0.040, volume: 0.22);
        return samples.ToArray();
    }

    /// <summary>Thêm một nốt sóng vuông; 30% cuối nốt nhỏ dần về 0.</summary>
    private static void AddSquare(List<byte> samples, double frequency, double seconds, double volume)
    {
        int count = (int)(SampleRate * seconds);
        double period = SampleRate / frequency;
        for (int i = 0; i < count; i++)
        {
            double fade = Math.Min(1.0, (count - i) / (count * 0.3));
            double level = (i % period) < period / 2 ? 1 : -1;
            samples.Add((byte)(128 + 127 * volume * fade * level));
        }
    }

    private static SoundPlayer? CreatePlayer(byte[] samples)
    {
        try
        {
            var stream = new MemoryStream();
            using (var writer = new BinaryWriter(stream, System.Text.Encoding.ASCII, leaveOpen: true))
            {
                writer.Write("RIFF"u8);
                writer.Write(36 + samples.Length);
                writer.Write("WAVE"u8);
                writer.Write("fmt "u8);
                writer.Write(16);              // cỡ phần fmt
                writer.Write((short)1);        // PCM
                writer.Write((short)1);        // 1 kênh
                writer.Write(SampleRate);
                writer.Write(SampleRate);      // byte mỗi giây = mẫu/giây × 1 byte
                writer.Write((short)1);        // byte mỗi mẫu
                writer.Write((short)8);        // bit mỗi mẫu
                writer.Write("data"u8);
                writer.Write(samples.Length);
                writer.Write(samples);
            }

            stream.Position = 0;
            var player = new SoundPlayer(stream);
            player.Load();
            return player;
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }
}
