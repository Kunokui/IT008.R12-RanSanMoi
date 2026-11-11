using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SnakeGame.UI
{
    public partial class GameOverForm : Form
    {
        public int Score = 0;


        public GameOverForm(int score = 0)
        {
            InitializeComponent();
            Score = score;
            ScoreNumber.Text = Score.ToString();
        }

        private void GameOverForm_Load(object sender, EventArgs e)
        {

        }
    }
}
