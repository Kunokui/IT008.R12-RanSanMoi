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

            foreach (ModeInfo info in ModeCatalog.All)
            {
                cboMode.Items.Add(info.Ten);
            }

            // Tùy chọn mặc định combobox khi chơi
            cboMapSize.SelectedIndex = 1;
            cboSpeed.SelectedIndex = 1;
            cboMode.SelectedIndex = 0;
            cboPlayers.SelectedIndex = 0;
            cboBotNumber.SelectedIndex = 0;
            cboBotLevel.SelectedIndex = 0;

            // Nút "Chơi LAN" Doanh đặt sẵn trong Designer (đang ẩn); Phước nối vào sảnh LAN (#24).
            LANbtt.Visible = true;
            LANbtt.Click += LANbtt_Click;
        }

        private void LANbtt_Click(object? sender, EventArgs e)
        {
            using LanLobbyForm lobby = new LanLobbyForm();
            this.Hide();
            lobby.ShowDialog();
            this.Show();
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }

        private void Playbtt_Click(object sender, EventArgs e)
        {
            GameSettings settings = TaoGameSetting();
            this.Hide();

            bool choilai = true;
            bool nhieunguoi = settings.IsMultiplayer;

            while (choilai)
            {
                using GameForm game = new GameForm(settings);
                DialogResult KQGame = game.ShowDialog();

                if (KQGame == DialogResult.OK && nhieunguoi)
                {
                    // Ván nhiều rắn: màn kết quả của Đức (ai còn sống thắng, điểm từng người), không lưu điểm cao.
                    using MultiplayerGameOverForm ketqua = new MultiplayerGameOverForm(game.Scores, game.Winner?.Id);
                    choilai = (ketqua.ShowDialog() == DialogResult.OK);
                }
                else if (KQGame == DialogResult.OK)
                {
                    using GameOverForm gameOVer = new GameOverForm(game.FinalScore, cboMode.Text);
                    DialogResult KQThua = gameOVer.ShowDialog();

                    choilai = (KQThua == DialogResult.OK);
                }
                else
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

        private GameSettings TaoGameSetting()
        {
            GameSettings settings = GameSettings.Create(
                (MapSize)cboMapSize.SelectedIndex,
                (GameSpeed)cboSpeed.SelectedIndex
            );

            GameMode mode = ModeCatalog.All[cboMode.SelectedIndex].Mode;
            ModeCatalog.Apply(settings, new[] { mode });

            var players = new List<PlayerKind> { PlayerKind.Arrows };

            if (cboPlayers.SelectedIndex == 1)
            {
                players.Add(PlayerKind.Wasd);
            }
            
            PlayerKind botKind = PlayerKind.BotEasy;

            switch (cboBotLevel.SelectedIndex)
            {
                case 0:
                    botKind = PlayerKind.BotEasy;
                    break;
                case 1:
                    botKind = PlayerKind.BotMedium;
                    break;
                case 2:
                    botKind = PlayerKind.BotHard;
                    break;
            }

            int botCount = cboBotNumber.SelectedIndex;
            for (int i = 0; i < botCount && players.Count < GameSettings.MaxPlayers; i++)
            {
                players.Add(botKind);
            }

            settings.Players = players;

            return settings;
        }

    }
}
