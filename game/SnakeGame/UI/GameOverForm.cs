using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SnakeGame.UI
{
    public partial class GameOverForm : RetroForm
    {
        public int Score = 0;
        int SoLanLuu = 1;
        string chedo = "Lỗi";
        public GameOverForm(int score = 0, string Mode = "Lỗi", bool bossDefeated = false)
        {
            InitializeComponent();

            if (bossDefeated)
            {
                lbGameOver.Text = "Hạ được Boss!";
                lbGameOver.Location = new Point(lbGameOver.Location.X - 10, lbGameOver.Location.Y);
                this.Text = lbGameOver.Text;
            }

            Score = score;
            chedo = Mode;
            ScoreNumber.Text = Score.ToString();
        }

        private void GameOverForm_Load(object sender, EventArgs e)
        {

        }

        private void Savebtt_Click(object sender, EventArgs e)
        {
            if (SoLanLuu <= 0)
            {
                RetroMessageBox.Inform(this, "Thông báo", "ĐÃ LƯU RỒI", "Bạn đã lưu điểm cho ván này rồi!", accent: RetroTheme.Yellow);
                return;
            }

            // Kiểm tra tên bằng regex
            string name = InputName.Text;

            if (!Regex.IsMatch(name, @"^[\p{L}\p{N}_\s]{1,20}$") || string.IsNullOrWhiteSpace(name))
            {
                errorProvider1.SetError(InputName, "Tên từ 1-20 ký tự, không chứa ký tự đặc biệt!");
                return;
            }


            errorProvider1.SetError(InputName, "");

            // Bảng chỉ giữ 10 điểm cao nhất: không lọt bảng thì nói rõ, không báo "đã lưu".
            if (!HighScoreManager.IsTopScore(Score))
            {
                RetroMessageBox.Inform(this, "Thông báo", "CHƯA VÀO BẢNG", $"{Score} điểm chưa lọt vào 10 điểm cao nhất.", accent: RetroTheme.Yellow);
                return;
            }

            //Lưu điểm
            if (HighScoreManager.AddScore(name, Score, chedo)) {
                SoLanLuu--;

                RetroMessageBox.Inform(this, "Thông báo", "LƯU THÀNH CÔNG", $"Đã lưu {Score} điểm cho {name.Trim()}.");
            }else
            {
                RetroMessageBox.Inform(this, "Thông báo", "LƯU THẤT BẠI", "Không ghi được bảng điểm cao.\nThử lại sau.", accent: RetroTheme.Red);
            }
        }

        private void PlayAgainbtt_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void Menubtt_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
