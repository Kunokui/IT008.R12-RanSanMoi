using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SnakeGame.Core.Modes;
using SnakeGame.Core;

namespace SnakeGame.UI
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
            // Tùy chọn mặc định combobox khi chơi
            cboMapSize.SelectedIndex = 1;
            cboSpeed.SelectedIndex = 1;
            cboMode.SelectedIndex = 0;
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }

        private void Playbtt_Click(object sender, EventArgs e)
        {
            // Đợi Phước và Đức làm xong hàm GameSetting và GameForm
            this.Hide();

            GameOverForm gameover = new GameOverForm(120);
            DialogResult KQ = gameover.ShowDialog();

            if (KQ == DialogResult.OK)
            {
                MessageBox.Show("Chơi lại");
            }
        }

        private void HighScorebtt_Click(object sender, EventArgs e)
        {
            HighScoreForm FormDC = new HighScoreForm();
            this.Hide();
            FormDC.ShowDialog();
            this.Show();
        }

        private void Exitbtt_Click(object sender, EventArgs e)
        {
            ClosingForm closingForm = new ClosingForm();
            DialogResult result = closingForm.ShowDialog();

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Guidebtt_Click(object sender, EventArgs e)
        {
            HelpForm helpForm = new HelpForm();
            helpForm.ShowDialog();
        }
    }
}
