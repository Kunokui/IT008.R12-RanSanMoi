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
            GameSettings settings = TaoGameSetting();
            this.Hide();

            bool choilai = true;

            while (choilai)
            {
                GameForm game = new GameForm(settings);
                DialogResult KQGame = game.ShowDialog();

                if (KQGame == DialogResult.OK)
                {
                    using GameOverForm gameOVer = new GameOverForm(game.FinalScore, cboMode.Text);
                    DialogResult KQThua = gameOVer.ShowDialog();

                    choilai = (KQThua == DialogResult.OK);
                }else
                {
                    choilai = false;
                }

            }



            this.Show();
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
            this.Close();
        }

        private void Guidebtt_Click(object sender, EventArgs e)
        {
            HelpForm helpForm = new HelpForm();
            helpForm.ShowDialog();
        }

        private void MainMenuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            ClosingForm closingForm = new ClosingForm();
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult kq = closingForm.ShowDialog();
                if (kq != DialogResult.Yes)
                {
                    e.Cancel = true; 
                }
            }
        }

        private GameSettings TaoGameSetting ()
        {
            GameSettings settings = GameSettings.Create(
                (MapSize)cboMapSize.SelectedIndex,
                (GameSpeed)cboSpeed.SelectedIndex
            );

            switch (cboMode.SelectedIndex)
            {
                case 0:
                    settings.Rules.Add(new ClassicRule());
                    break;
                case 1:
                    settings.Rules.Add(new BorderlessRule());
                    break;
                default:
                    settings.Rules.Add(new ClassicRule());
                    break;
            }

            return settings;
        }
    }
}
