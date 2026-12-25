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
        /// <param name="hasBot">Ván có máy chơi: gọi là "Rắn N" vì không phải rắn nào cũng là người.</param>
        public MultiplayerGameOverForm(IReadOnlyList<int> scores, int? winnerID, bool bossDefeated = false, bool cooperative = false, bool hasBot = false)
        { 
            InitializeComponent();

            // Ván 3–4 rắn có bot: gọi là "Rắn N" giống thanh thông tin trong ván, vì không phải rắn nào cũng là người.
            bool goiLaRan = scores.Count > 2 || hasBot;
            string ten = goiLaRan ? "Rắn " : "Người ";
            string winnerText = "";
            if (cooperative)
                // Hạ được boss: người bắn phát cuối là winnerID. Không hạ được: mọi người chơi đã chết.
                winnerText = !bossDefeated ? "Boss thắng, cả đội thua"
                    : winnerID is null ? "Cả đội thắng!"
                    : "Đội thắng, " + ten + (winnerID + 1) + " hạ boss";
            else if (winnerID == null)
                winnerText = "Hòa";
            else if (goiLaRan)
                winnerText = ten + (winnerID + 1) + " chiến thắng";
            else
                winnerText = "Người chiến thắng: Người " + (winnerID + 1);

            this.lbWinner.Text = winnerText;

            // Điểm từng rắn. Designer có sẵn nhãn cho 2 rắn; rắn 3, 4 thì tạo thêm nhãn cùng kiểu,
            // RetroLayout xếp các nhãn thành lưới 2 × 2.
            var labels = new List<Label> { lbSnake1, lbSnake2 };
            for (int i = labels.Count; i < scores.Count; i++)
            {
                var label = new Label
                {
                    Name = "lbSnake" + (i + 1),
                    AutoSize = lbSnake1.AutoSize,
                    Font = lbSnake1.Font,
                    ForeColor = lbSnake1.ForeColor,
                    BackColor = lbSnake1.BackColor,
                };
                Controls.Add(label);
                labels.Add(label);
            }

            for (int i = 0; i < labels.Count; i++)
                labels[i].Text = i < scores.Count ? ten + (i + 1) + ": " + scores[i] : "";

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
