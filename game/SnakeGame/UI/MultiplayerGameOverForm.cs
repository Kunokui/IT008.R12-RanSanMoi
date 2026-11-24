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
    public partial class MultiplayerGameOverForm : Form
    {
        public MultiplayerGameOverForm(IReadOnlyList<int> scores, int? winnerID)
        { 
            InitializeComponent();
            string winnerText = "";
            if (winnerID == null)
                winnerText = "Hòa";
            else if (winnerID == 0)
                winnerText = "Người chiến thắng: Người 1";
            else winnerText = "Người chiến thắng: Người 2";

            this.lbWinner.Text = winnerText;

            // Làm tạm 2 người trước.
            string scoreText1 = "Người 1: " + scores[0].ToString();
            string scoreText2 = "Người 2: " + scores[1].ToString();

            this.lbSnake1.Text = scoreText1;
            this.lbSnake2.Text = scoreText2;
            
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
