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
        Win,
        Lose
    }

    /// <summary>
    /// Audio Helper: Static method cho việc phát âm thanh *.wav trong game
    /// </summary>
    internal static class GameAudio
    {
        public static bool Enabled = true;
        private static readonly Dictionary<GameSound, SoundPlayer> Players = new Dictionary<GameSound, SoundPlayer>
        {
            [GameSound.Eat] = Load("eat.wav"),
            [GameSound.SpecialFood] = Load("special-food.wav"),
            [GameSound.Death] = Load("death.wav"),
            [GameSound.BossHit] = Load("boss-hit.wav"),
            [GameSound.BossAttack] = Load("boss-attack.wav"),
            [GameSound.Win] = Load("win.wav"),
            [GameSound.Lose] = Load("lose.wav")
        };

        private static SoundPlayer Load(string fileName)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Resources", "Audio", fileName);

            var player = new SoundPlayer(path);
            player.Load();
            return player;
        }

        public static void PlaySound(GameSound sound)
        {
            if (Enabled)
            {
                Players[sound].Play();
            }
        }
    }
}
