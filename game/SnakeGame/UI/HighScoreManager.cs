using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Text.Json;

namespace SnakeGame.UI
{
    public class HighScoreEntry : IComparable<HighScoreEntry>
    {
        public string PlayerName { get; set; } = "";
        public int Score { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string Mode { get; set; } = "";

        // Sắp xếp điểm từ cao xuống thấp (nếu bằng điểm thì ai đạt trước xếp trên)
        public int CompareTo(HighScoreEntry? other)
        {
            if (other == null) return -1;
            int scoreCompare = other.Score.CompareTo(this.Score);
            return scoreCompare != 0 ? scoreCompare : this.Date.CompareTo(other.Date);
        }
    }
    public static class HighScoreManager
    {
        private static string DefaultFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "highscore.json");

        public static List<HighScoreEntry> Load(string? FilePath = null)
        {
            string path = FilePath ?? DefaultFilePath;
            try
            {
                if (!File.Exists(path))
                {
                    return new List<HighScoreEntry>();
                }
                string json = File.ReadAllText(path);
                var list = JsonSerializer.Deserialize<List<HighScoreEntry>>(json);
                return list ?? new List<HighScoreEntry>();
            }
            catch (Exception)
            {
                // Nếu file bị lỗi hoặc trống thì trả về danh sách rỗng để không văng game
                return new List<HighScoreEntry>();
            }
        }

        /// <summary>Điểm này có lọt vào 10 điểm cao nhất không. Bằng điểm hạng 10 thì không, vì ai đạt trước xếp trên.</summary>
        public static bool IsTopScore(int score, string? FilePath = null)
        {
            List<HighScoreEntry> list = Load(FilePath);
            list.Sort();
            return list.Count < 10 || score > list[9].Score;
        }

        public static bool AddScore(string playerName, int score, string mode, string? FilePath = null)
        {
            string path = FilePath ?? DefaultFilePath;
            List<HighScoreEntry> list = Load(path);
            list.Add(new HighScoreEntry
            {
                PlayerName = playerName.Trim(),
                Score = score,
                Date = DateTime.Now,
                Mode = mode
            });

            list.Sort();

            // Giữ lại 10 điểm cao nhất
            if (list.Count > 10)
            {
                list.RemoveRange(10, list.Count - 10);
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(list, options);

            try
            {
                File.WriteAllText(path, json);
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }
    }
}
