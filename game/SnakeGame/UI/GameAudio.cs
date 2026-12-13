using System.Diagnostics;
using System.Media;

namespace SnakeGame.UI
{
    internal enum GameSound
    {
        Eat,
        SpecialFood,
        Death,
        BossHit,
        BossAttack,
        BossEnraged,
        Win,
        Lose
    }

    /// <summary>
    /// Audio Helper: Static method cho việc phát âm thanh *.wav trong game
    /// </summary>
    internal static class GameAudio
    {
        /// <summary>
        /// Bật/tắt âm thanh (phím M trong ván), gồm cả nhạc nền (<see cref="GameMusic"/>).
        /// Lựa chọn được lưu vào <see cref="UserSettings"/> nên mở lại game vẫn giữ.
        /// </summary>
        public static bool Enabled
        {
            get => UserSettings.Current.SoundEnabled;
            set
            {
                if (UserSettings.Current.SoundEnabled == value)
                    return;
                UserSettings.Current.SoundEnabled = value;
                UserSettings.Current.Save();
                GameMusic.Refresh();
            }
        }

        private static readonly Dictionary<GameSound, SoundPlayer> Players = LoadPlayers();
        private static Dictionary<GameSound, SoundPlayer> LoadPlayers()
        {
            var files = new Dictionary<GameSound, string>
            {
                [GameSound.Eat] = "eat.wav",
                [GameSound.SpecialFood] = "special-food.wav",
                [GameSound.Death] = "death.wav",
                [GameSound.BossHit] = "boss-hit.wav",
                [GameSound.BossAttack] = "boss-attack.wav",
                [GameSound.BossEnraged] = "boss-enraged.wav",
                [GameSound.Win] = "win.wav",
                [GameSound.Lose] = "lose.wav"
            };

            var players = new Dictionary<GameSound, SoundPlayer>();

            foreach (var (sound, fileName) in files)
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Resources", "Audio", fileName);

                try
                {
                    var player = new SoundPlayer(path);
                    player.Load();
                    players.Add(sound, player);
                }
                catch (IOException ex)
                {
                    Debug.WriteLine($"Không nạp được âm thanh '{path}': {ex.Message}");
                }
            }

            return players;
        }

        /// <summary>Nạp sẵn các file âm thanh (lần đầu gọi bất kỳ hàm nào của lớp này mới nạp, mất vài chục ms).</summary>
        public static void Preload() => _ = Players.Count;

        public static void PlaySound(GameSound sound)
        {
            if (Enabled && Players.TryGetValue(sound, out var player))
            {
                Players[sound].Play();
            }
        }
    }
}
