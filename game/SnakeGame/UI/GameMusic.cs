using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using SnakeGame.Core;

namespace SnakeGame.UI;

/// <summary>Bài nhạc nền. <see cref="None"/>: im lặng.</summary>
internal enum MusicTrack
{
    None,
    Menu,
    Normal,
    Boss,
    BossEnraged,
}

/// <summary>
/// Nhạc nền lặp lại: màn chờ (menu, chọn chế độ, hướng dẫn, điểm cao, sảnh LAN), ván thường, ván boss, boss nổi giận.
/// Tạm dừng thì nhạc dừng tại chỗ, chơi tiếp thì phát tiếp; rắn chết hết ván thì tắt hẳn.
/// </summary>
/// <remarks>
/// <para><see cref="System.Media.SoundPlayer"/> (tiếng hiệu ứng, <see cref="GameAudio"/>) chỉ phát một âm một lúc, âm sau
/// cắt âm trước, nên nhạc nền phát bằng MCI của Windows (<c>mciSendString</c> trong <c>winmm.dll</c>, gọi qua P/Invoke):
/// chạy song song với <c>SoundPlayer</c>, phát được MP3, lặp được (<c>play … repeat</c>), không cần thư viện ngoài.</para>
/// <para>Mọi hàm gọi trên luồng giao diện. Phím M (<see cref="GameAudio.Enabled"/>) tắt cả nhạc lẫn tiếng.
/// Thiếu file hoặc MCI báo lỗi thì im lặng, game vẫn chạy.</para>
/// </remarks>
internal static class GameMusic
{
    /// <summary>Âm lượng nhạc MCI (0–1000): nhỏ hơn tiếng hiệu ứng để không lấn tiếng ăn mồi, tiếng boss.</summary>
    public const int Volume = 450;

    private static readonly Dictionary<MusicTrack, string> Files = new()
    {
        [MusicTrack.Menu] = "music-menu.mp3",
        [MusicTrack.Normal] = "music-normal.wav", // Bài 13 giây: để WAV cho chỗ lặp lại liền, MP3 có đoạn lặng ở đầu.
        [MusicTrack.Boss] = "music-boss.mp3",
        [MusicTrack.BossEnraged] = "music-boss-enraged.mp3",
    };

    private static readonly HashSet<MusicTrack> Opened = [];
    private static MusicTrack _wanted = MusicTrack.None;
    private static bool _paused;
    private static MusicTrack _playing = MusicTrack.None; // Bài đang phát thật (không tính lúc tạm dừng hay tắt tiếng).
    private static MusicTrack _pausedTrack = MusicTrack.None; // Bài đang dừng tại chỗ, chờ phát tiếp.

    /// <summary>Bài đang muốn phát (kể cả khi đang tạm dừng hoặc đã tắt tiếng bằng phím M).</summary>
    public static MusicTrack Current => _wanted;

    /// <summary>
    /// Bài nhạc cho ván đang chơi: hết ván hoặc đã chốt kết quả (rắn chết, đang nhấp nháy chờ màn kết quả) thì im;
    /// có boss thì nhạc boss, boss dưới nửa máu thì nhạc nổi giận; còn lại nhạc ván thường.
    /// Tạm dừng không đổi bài (xem <see cref="Play"/> với <c>paused</c>).
    /// </summary>
    public static MusicTrack ForGame(GameState state, bool ending, bool hasBoss, bool bossEnraged) =>
        state == GameState.GameOver || ending ? MusicTrack.None
        : !hasBoss ? MusicTrack.Normal
        : bossEnraged ? MusicTrack.BossEnraged
        : MusicTrack.Boss;

    /// <summary>
    /// Phát <paramref name="track"/> lặp lại. Đang phát đúng bài đó thì phát tiếp, không quay về đầu (đi qua các màn chờ
    /// nhạc menu không bị ngắt). <paramref name="paused"/>: dừng tại chỗ, lần sau gọi với <c>false</c> thì phát tiếp.
    /// Từ nhạc boss sang nhạc nổi giận (hai bài cùng độ dài) thì bắt đầu ở đúng chỗ đang phát.
    /// </summary>
    public static void Play(MusicTrack track, bool paused = false)
    {
        _wanted = track;
        _paused = paused;
        Refresh();
    }

    /// <summary>Tắt nhạc của ván (thường, boss) khi rời bàn chơi; nhạc menu đã bật lại thì để yên.</summary>
    public static void StopGameMusic()
    {
        if (_wanted is MusicTrack.Normal or MusicTrack.Boss or MusicTrack.BossEnraged)
        {
            Play(MusicTrack.None);
        }
    }

    /// <summary>Đưa nhạc về đúng <see cref="Current"/>, tạm dừng và phím M. Gọi lại khi bật/tắt âm thanh.</summary>
    public static void Refresh()
    {
        // Tạm dừng ván: dừng tại chỗ (MCI "pause"), bỏ tạm dừng thì phát tiếp từ đó.
        if (_paused && _playing != MusicTrack.None && _playing == _wanted)
        {
            Send($"pause {Alias(_playing)}");
            _pausedTrack = _playing;
            _playing = MusicTrack.None;
            return;
        }

        MusicTrack target = GameAudio.Enabled && !_paused ? _wanted : MusicTrack.None;
        if (target == _playing)
        {
            return;
        }

        bool resume = target != MusicTrack.None && target == _pausedTrack;
        long startAt = 0;
        if (_playing == MusicTrack.Boss && target == MusicTrack.BossEnraged && TryGetPosition(_playing, out long position))
        {
            startAt = position; // Hai bài cùng độ dài: nghe như cùng một bài chuyển sang gấp hơn.
        }

        if (_playing != MusicTrack.None)
        {
            Send($"stop {Alias(_playing)}");
        }

        if (_pausedTrack != MusicTrack.None && _pausedTrack != target)
        {
            Send($"stop {Alias(_pausedTrack)}");
        }

        _pausedTrack = MusicTrack.None;
        _playing = MusicTrack.None;
        if (target == MusicTrack.None || !EnsureOpen(target))
        {
            return;
        }

        string alias = Alias(target);
        if (!resume)
        {
            Send($"seek {alias} to {startAt}");
        }

        Send($"setaudio {alias} volume to {Volume}");
        if (Send($"play {alias} repeat"))
        {
            _playing = target;
        }
    }

    private static bool EnsureOpen(MusicTrack track)
    {
        if (Opened.Contains(track))
        {
            return true;
        }

        string path = Path.Combine(AppContext.BaseDirectory, "Resources", "Audio", Files[track]);
        if (!File.Exists(path))
        {
            Debug.WriteLine($"Không có nhạc nền '{path}'");
            return false;
        }

        // mpegvideo (DirectShow) phát được cả MP3 lẫn WAV và hỗ trợ "repeat"; thời gian tính bằng mili giây.
        if (!Send($"open \"{path}\" type mpegvideo alias {Alias(track)}"))
        {
            return false;
        }

        Send($"set {Alias(track)} time format milliseconds");
        Opened.Add(track);
        return true;
    }

    private static bool TryGetPosition(MusicTrack track, out long position)
    {
        var buffer = new StringBuilder(32);
        position = 0;
        return mciSendString($"status {Alias(track)} position", buffer, buffer.Capacity, IntPtr.Zero) == 0
            && long.TryParse(buffer.ToString(), out position);
    }

    private static string Alias(MusicTrack track) => "snake_music_" + track.ToString().ToLowerInvariant();

    private static bool Send(string command)
    {
        int error = mciSendString(command, null, 0, IntPtr.Zero);
        if (error != 0)
        {
            Debug.WriteLine($"MCI lỗi {error}: {command}");
        }

        return error == 0;
    }

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int mciSendString(string command, StringBuilder? returnValue, int returnLength, IntPtr callback);
}
