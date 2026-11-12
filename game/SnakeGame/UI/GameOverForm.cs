using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SnakeGame.UI
{
    public partial class GameOverForm : Form
    {
        public int Score = 0;
        int SoLanLuu = 1;
        public GameOverForm(int score = 0)
        {
            InitializeComponent();
            Score = score;
            ScoreNumber.Text = Score.ToString();
        }

        private void GoiLaiMenuForm() 
        {
            foreach (Form from in Application.OpenForms)
            {
                if (from is MainMenuForm)
                {
                    from.Show();
                    break;
                }
            }
        }
        private void GameOverForm_Load(object sender, EventArgs e)
        {

        }

        private void Savebtt_Click(object sender, EventArgs e)
        {
            if (SoLanLuu <= 0)
            {
                MessageBox.Show("Bạn đã lưu điểm cho ván này rồi!", "Thông báo");
                return;
            }

            // Kiểm tra tên bằng regex
            string name = InputName.Text;

            if (!Regex.IsMatch(name, @"^[\p{L}\p{N}_\s]{1,20}$"))
            {
                errorProvider1.SetError(InputName, "Tên từ 1-20 ký tự, không chứa ký tự đặc biệt!");
                return;
            }

            errorProvider1.SetError(InputName, "");

            //Lưu điểm
            HighScoreManager.AddScore(name, Score, "Cổ Điển");
            SoLanLuu--;

        }

        private void PlayAgainbtt_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            GoiLaiMenuForm();
            this.Close();

        }

        private void Menubtt_Click(object sender, EventArgs e)
        {
            GoiLaiMenuForm();

            this.Close();
        }
    }
}
