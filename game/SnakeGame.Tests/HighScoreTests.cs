using System;
using System.Collections.Generic;
using System.Text;
using SnakeGame.UI;

namespace SnakeGame.Tests
{
    public class HighScoreTests : IDisposable
    {
        // Tạo một đường dẫn file JSON tạm riêng biệt cho mỗi lần chạy test
        private readonly string _tempFile = Path.Combine(Path.GetTempPath(), $"highscore_test_{Guid.NewGuid()}.json");
        // Tự động xoá file tạm sau khi mỗi test chạy xong
        public void Dispose()
        {
            if (File.Exists(_tempFile))
            {
                File.Delete(_tempFile);
            }
        }
        [Fact]
        public void AddScore_LuuVaDocLai_DungDuLieu()
        {
            HighScoreManager.AddScore("Doanh", 150, "Cổ Điển", _tempFile);
            var list = HighScoreManager.Load(_tempFile);
            Assert.Single(list);
            Assert.Equal("Doanh", list[0].PlayerName);
            Assert.Equal(150, list[0].Score);
            Assert.Equal("Cổ Điển", list[0].Mode);
        }
        [Fact]
        public void AddScore_NhieuNguoiChoi_TuDongSapXepGiamDan()
        {
            HighScoreManager.AddScore("Nguoi1", 50, "Cổ Điển", _tempFile);
            HighScoreManager.AddScore("Nguoi2", 200, "Không Viền", _tempFile);
            HighScoreManager.AddScore("Nguoi3", 120, "Cổ Điển", _tempFile);
            var list = HighScoreManager.Load(_tempFile);
            Assert.Equal(3, list.Count);
            Assert.Equal(200, list[0].Score);
            Assert.Equal(120, list[1].Score);
            Assert.Equal(50, list[2].Score);
        }
        [Fact]
        public void AddScore_Qua10KetQua_ChiGiuTop10()
        {
            for (int i = 1; i <= 12; i++)
            {
                HighScoreManager.AddScore($"Player{i}", i * 10, "Cổ Điển", _tempFile);
            }
            var list = HighScoreManager.Load(_tempFile);
            Assert.Equal(10, list.Count);
            Assert.Equal(120, list[0].Score); 
            Assert.Equal(30, list[9].Score); 
        }
        [Fact]
        public void Load_FileHong_TraVeDanhSachRong()
        {
            File.WriteAllText(_tempFile, "{ dữ liệu bị lỗi ]]]");

            var list = HighScoreManager.Load(_tempFile);

            Assert.NotNull(list);
            Assert.Empty(list);
        }
        [Fact]
        public void Load_FileKhongTonTai_TraVeDanhSachRong()
        {
            var list = HighScoreManager.Load(_tempFile);
            Assert.NotNull(list);
            Assert.Empty(list);
        }
    }
}
