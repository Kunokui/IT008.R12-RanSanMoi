using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SnakeGame;
using SnakeGame.Core;

namespace SnakeGame.UI
{
    public partial class MultiplayerGameOverForm : RetroForm
    {
        /// <param name="cooperative">Ván chơi chung (đánh boss): cả đội cùng thắng hoặc cùng thua, không có "Hòa".</param>
        public MultiplayerGameOverForm(IReadOnlyList<int> scores, int? winnerID, bool bossDefeated = false, bool cooperative = false)
        { 
            InitializeComponent();
            string winnerText = "";
            if (cooperative)
                // Hạ được boss: người bắn phát cuối là winnerID. Không hạ được: mọi người chơi đã chết.
                winnerText = !bossDefeated ? "Boss thắng, cả đội thua"
                    : winnerID is null ? "Cả đội thắng!"
                    : "Đội thắng, Người " + (winnerID + 1) + " hạ boss";
            else if (winnerID == null)
                winnerText = "Hòa";
            else
                winnerText = "Người chiến thắng: Người " + (winnerID + 1);

            this.lbWinner.Text = winnerText;

            // Làm tạm 2 người trước.
            string scoreText1 = "Người 1: " + scores[0].ToString();
            string scoreText2 = "Người 2: " + scores[1].ToString();

            this.lbSnake1.Text = scoreText1;
            this.lbSnake2.Text = scoreText2;
            
            if (bossDefeated)
            {

                lbGameOver.Text = "Hạ được Boss!";
                lbGameOver.Location = new System.Drawing.Point(lbGameOver.Location.X - 30, lbGameOver.Location.Y);
                this.Text = lbGameOver.Text;
            }    
        }

        private void MultiplayerGameOverForm_Load(object sender, EventArgs e)
        {

        }

        private void Menubtt_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PlayAgainbtt_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
