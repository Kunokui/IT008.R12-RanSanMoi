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
    public partial class CuaSoChinh : Form
    {
        CuaSoKetThuc closingForm = new CuaSoKetThuc();
        DialogResult result = new DialogResult();
        public CuaSoChinh()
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

            CuaSoThuaGame gameover = new CuaSoThuaGame(120);
            DialogResult KQ = gameover.ShowDialog();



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

        private void MainMenuForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            if (e.CloseReason == CloseReason.UserClosing)
            {
                result = closingForm.ShowDialog();
            }
            

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else if (result == DialogResult.No)
            {
                e.Cancel = true;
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
