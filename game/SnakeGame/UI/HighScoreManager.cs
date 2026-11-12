using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.Generic;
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
        private static string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "highscore.json");

        public static List<HighScoreEntry> Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    return new List<HighScoreEntry>();
                }
                string json = File.ReadAllText(FilePath);
                var list = JsonSerializer.Deserialize<List<HighScoreEntry>>(json);
                return list ?? new List<HighScoreEntry>();
            }
            catch
            {
                // Nếu file bị lỗi hoặc trống thì trả về danh sách rỗng để không văng game
                return new List<HighScoreEntry>();
            }
        }

        public static void AddScore(string playerName, int score, string mode)
        {
            List<HighScoreEntry> list = Load();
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
            File.WriteAllText(FilePath, json);
        }
    }
}
