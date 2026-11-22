using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SnakeGame.UI
{
    public partial class MultiplayerGameOverForm : Form
    {
        public MultiplayerGameOverForm(int score1, int score2)
        {
            InitializeComponent();

            string winnerText = "Người chiến thắng: Người ";
            if (score1 > score2) winnerText += "1";
            if (score1 < score2) winnerText += "2";
            if (score1 == score2) winnerText = "Hòa";

            this.lbWinner.Text = winnerText;

            string scoreText1 = "Nguoi 1: " + score1.ToString();
            string scoreText2 = "Nguoi 2: " + score2.ToString();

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
