using SnakeGame.Core;
using SnakeGame.Core.Modes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SnakeGame.UI
{
    /// <summary>
    /// Form cho phép người chơi lựa chọn các chế độ chơi trước khi bắt đầu trò chơi.
    /// Lấy các mode, cỡ, tốc độ qua thuộc tính Settings.
    /// </summary>
    public partial class ModeSelectForm : RetroForm
    {
        /// <summary>
        /// Ánh xạ tương ứng GameMode và CheckBox của nó tren Form
        /// </summary>
        private readonly Dictionary<GameMode, CheckBox> _modeCheckBoxes = new();
        public string ModeName { get; private set; }
        private readonly ToolTip _modeToolTip = new();
        /// <summary>
        /// The game modes that are unavailable for selection.
        /// </summary>
        private HashSet<GameMode> _blockedModes = new();
        public GameSettings? Settings { get; private set; }

        /// <summary>
        /// Các chế độ đã chọn khi bấm nút xác nhận. Sảnh LAN dùng để tạo <see cref="GameSettings"/> mới cho từng ván
        /// (rule như <c>BossRule</c> giữ trạng thái nên không dùng lại được giữa hai ván).
        /// </summary>
        public IReadOnlyList<GameMode> SelectedModes { get; private set; } = [GameMode.Classic];

        /// <summary>Chữ trên nút xác nhận (mặc định "BẮT ĐẦU"; sảnh LAN đổi thành "CHỌN" vì chưa vào ván ngay).</summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ConfirmText
        {
            get => btnBatDau.Text;
            set => btnBatDau.Text = value;
        }

        /// <summary>Chọn sẵn chế độ, cỡ bàn, tốc độ, số mồi (mở lại form để đổi lựa chọn trước đó).</summary>
        public void Preselect(IReadOnlyCollection<GameMode> modes, MapSize map, GameSpeed speed, int foodCount)
        {
            foreach (var (mode, checkBox) in _modeCheckBoxes)
            {
                checkBox.Checked = modes.Contains(mode);
            }

            cboMapSize.SelectedIndex = (int)map;
            cboSpeed.SelectedIndex = (int)speed;
            int food = cboFoodCount.Items.IndexOf(foodCount);
            if (food >= 0)
            {
                cboFoodCount.SelectedIndex = food;
            }

            ModeName = ModeCatalog.Describe(modes.ToList());
            RefreshModeStates();
        }

        /// <summary>Chọn số mồi cùng lúc trên bàn (<see cref="GameSettings.AllowedFoodCounts"/>). Tạo bằng code, không qua Designer.</summary>
        private readonly ComboBox cboFoodCount = new()
        {
            Name = "cboFoodCount",
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 14F),
            Size = new Size(120, 39),
        };

        private readonly Label lbFoodCount = new()
        {
            Name = "lbFoodCount",
            AutoSize = true,
            Font = new Font("Segoe UI", 12F),
            Text = "Số mồi",
        };

        /// <summary>Về màn trước (menu hoặc sảnh LAN) mà không đổi lựa chọn; phím Esc cũng vậy. Tạo bằng code, không qua Designer.</summary>
        private readonly Button btnQuayLai = new()
        {
            Name = "btnQuayLai",
            Anchor = AnchorStyles.None,
            DialogResult = DialogResult.Cancel,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Size = new Size(130, 40),
            TabIndex = 6,
            Text = "QUAY LẠI",
        };

        public ModeSelectForm()
        {
            InitializeComponent();
            foreach (int count in GameSettings.AllowedFoodCounts)
            {
                cboFoodCount.Items.Add(count);
            }
            cboFoodCount.SelectedIndex = 0;
            panel2.Controls.Add(lbFoodCount);
            panel2.Controls.Add(cboFoodCount);
            panel3.Controls.Add(btnQuayLai);
            CancelButton = btnQuayLai;
            CreateCheckBox();
            // Tùy chọn mặc định combobox khi chơi
            ModeName = ModeCatalog.Describe([GameMode.Classic]);
            cboMapSize.SelectedIndex = 1;
            cboSpeed.SelectedIndex = 1;
        }
        /// <summary>
        /// Lấy các Mode trong game (ModeCatalog.All) và tạo CheckBox.
        /// </summary>
        private void CreateCheckBox()
        {
            _modeToolTip.InitialDelay = 400;
            _modeToolTip.ReshowDelay = 100;
            _modeToolTip.AutoPopDelay = 8000;

            foreach (var modeInfo in ModeCatalog.All)
            {
                var checkBox = new CheckBox
                {
                    Text = modeInfo.Ten,
                    Font = new Font(Font.FontFamily, 12),
                    Appearance = Appearance.Button,
                    // Tự xử lý trạng thái Checked vì có thể xung đột
                    AutoCheck = false,
                    AutoSize = false,
                    Size = new Size(250, 70),
                    Margin = new Padding(25, 5, 5, 25),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Tag = modeInfo
                };


                _modeToolTip.SetToolTip(checkBox, modeInfo.MoTa);

                // Tự xử lý trạng thái Checked vì có thể xung đột
                checkBox.Click += ModeCheckBox_Click;

                _modeCheckBoxes.Add(modeInfo.Mode, checkBox);
                GameModeFlowPanel.Controls.Add(checkBox);

            }
            // Cập nhật lại toàn bộ modeInfo và xung đột
            RefreshModeStates();
        }

        /// <summary>
        /// Cập nhật thủ công khi click vào CheckBox.
        /// Vì cần kiểm tra xung đột.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ModeCheckBox_Click(object? sender, EventArgs e)
        {
            if (sender is not CheckBox cb ||
                cb.Tag is not ModeInfo modeInfo)
                return;

            // Không cho chọn modeInfo đang bị chặn
            if (!cb.Checked && _blockedModes.Contains(modeInfo.Mode))
                return;

            // Đảo trạng thái
            cb.Checked = !cb.Checked;

            // Cập nhật lại toàn bộ modeInfo và xung đột
            RefreshModeStates();
        }
        /// <summary>
        /// Vẽ lại các CheckBox.
        /// </summary>
        private void RefreshModeStates()
        {
            // Lấy danh sách mode đang được chọn
            var selectedModes = _modeCheckBoxes
                .Where(x => x.Value.Checked)
                .Select(x => x.Key)
                .ToList();

            // Xác định các mode bị chặn
            _blockedModes = new HashSet<GameMode>(
                ModeCatalog.GetBlocked(selectedModes)
            );

            ReDrawCheckBox();
        }
        private void ReDrawCheckBox()
        {
            foreach (var (mode, cb) in _modeCheckBoxes)
            {
                bool isBlocked =
                    !cb.Checked && _blockedModes.Contains(mode);

                // Màu lấy từ giao diện retro chung: đang chọn tô kín xanh, bị khoá thì mờ.
                RetroTheme.StyleToggle(cb, cb.Checked, isBlocked);

                cb.Cursor = isBlocked ? Cursors.No : Cursors.Hand;
                cb.TabStop = !isBlocked;
            }
        }

        private void btnBatDau_Click(object sender, EventArgs e)
        {

            var selectedModes = _modeCheckBoxes
                .Where(x => x.Value.Checked)
                .Select(x => x.Key)
                .ToList();

            // Nhắc nhở chọn cỡ Lớn khi chơi chế độ Boss
            if (selectedModes.Contains(GameMode.Boss) && (MapSize)cboMapSize.SelectedIndex != MapSize.Large)
            {
                string current = cboMapSize.Text;
                var result = RetroMessageBox.Ask(
                    this,
                    "Khuyến nghị cỡ bản đồ",
                    "Đánh boss",
                    "Chế độ Đánh boss nên chơi ở cỡ bản đồ Lớn:\nboss to, đòn đánh rộng, bàn nhỏ rất khó né.\nĐổi sang cỡ Lớn?",
                    "Đổi sang Lớn",
                    "Giữ cỡ " + current,
                    RetroTheme.Yellow);

                if (result == DialogResult.Yes)
                    cboMapSize.SelectedIndex = (int)MapSize.Large;
            }

            GameSettings settings = GameSettings.Create(
                (MapSize)cboMapSize.SelectedIndex,
                (GameSpeed)cboSpeed.SelectedIndex,
                (int)cboFoodCount.SelectedItem!
            );


            ModeCatalog.Apply(settings, selectedModes);
            ModeName = ModeCatalog.Describe(selectedModes);
            SelectedModes = selectedModes;

            Settings = settings;
            DialogResult = DialogResult.OK;
        }

    }
}

