using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SnakeGame.UI
{
    public partial class HighScoreForm : RetroForm
    {
        public HighScoreForm()
        {
            InitializeComponent();
        }

        private void listHighScore_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void HighScoreForm_Load(object sender, EventArgs e)
        {
            var list = HighScoreManager.Load();

            for (int i = 0; i < list.Count; i++)
            {
                string[] data = {
                    (i + 1).ToString(),
                    list[i].PlayerName,
                    list[i].Score.ToString(),
                    list[i].Mode,
                    list[i].Date.ToString("dd/MM/yyyy HH:mm:ss")
                };
                ListViewItem item = new ListViewItem(data);
                listHighScore.Items.Add(item);
            }
        }

        private void Exitbtt_Click(object sender, EventArgs e)
        {

            this.Close();
        }
    }
}
