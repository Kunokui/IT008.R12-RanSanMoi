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
        public static bool Enabled = true;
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

        public static void PlaySound(GameSound sound)
        {
            if (Enabled && Players.TryGetValue(sound, out var player))
            {
                Players[sound].Play();
            }
        }
    }
}
