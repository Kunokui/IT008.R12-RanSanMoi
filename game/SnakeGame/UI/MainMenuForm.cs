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
    public partial class MainMenuForm : RetroForm
    {

        public MainMenuForm()
        {
            InitializeComponent();

            // Tùy chọn mặc định combobox khi chơi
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
            using var modeForm = new ModeSelectForm();

            if (modeForm.ShowDialog(this) != DialogResult.OK || modeForm.Settings is not GameSettings settings)
            {
                return;
            }


            settings.Players = TaoPlayers();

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
                    using MultiplayerGameOverForm ketqua = new MultiplayerGameOverForm(game.Scores, game.Winner?.Id, game.BossDefeated, game.IsCooperative,
                        hasBot: settings.Players.Any(p => p is not (PlayerKind.Arrows or PlayerKind.Wasd)));
                    choilai = (ketqua.ShowDialog() == DialogResult.OK);
                }
                else if (KQGame == DialogResult.OK)
                {
                    using GameOverForm gameOVer = new GameOverForm(game.FinalScore, modeForm.ModeName, game.BossDefeated);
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

        private IReadOnlyList<PlayerKind> TaoPlayers()
        {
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

            return players;
        }

        private IReadOnlyList<PlayerKind> TaoBotXem()
        {
            PlayerKind botKind = cboBotLevel.SelectedIndex switch
            {
                0 => PlayerKind.BotEasy,
                1 => PlayerKind.BotMedium,
                _ => PlayerKind.BotHard,
            };
            // Nếu người dùng đang để cboBotNumber = 0 thì mặc định cho xem 1 bot
            int botCount = Math.Clamp(cboBotNumber.SelectedIndex, 1, GameSettings.MaxPlayers);
            return Enumerable.Repeat(botKind, botCount).ToList();
        }

        private void BotWatchbtt_Click(object sender, EventArgs e)
        {
            using var modeForm = new ModeSelectForm();
            if (modeForm.ShowDialog(this) != DialogResult.OK || modeForm.Settings is not GameSettings settings)
            {
                return;
            }

            settings.Players = TaoBotXem();
            this.Hide();
            bool xemLai = true;
            while (xemLai)
            {
                using var game = new GameForm(settings);
                DialogResult kq = game.ShowDialog(this);
                if (kq == DialogResult.OK && settings.IsMultiplayer)
                {
                    using var ketqua = new MultiplayerGameOverForm(game.Scores, game.Winner?.Id, game.BossDefeated, game.IsCooperative,
                        hasBot: settings.Players.Any(p => p is not (PlayerKind.Arrows or PlayerKind.Wasd)));
                    xemLai = (ketqua.ShowDialog(this) == DialogResult.OK);
                }
                else if (kq == DialogResult.OK)
                {
                    DialogResult hoi = RetroMessageBox.Ask(
                        this,
                        "Kết thúc",
                        "HẾT VÁN",
                        $"Bot đạt {game.FinalScore} điểm!\nBạn có muốn xem lại không?",
                        "Xem lại",
                        "Về menu");
                    xemLai = (hoi == DialogResult.Yes);
                }
                else
                {
                    xemLai = false;
                }
            }
            this.Show();
        }
    }
}
