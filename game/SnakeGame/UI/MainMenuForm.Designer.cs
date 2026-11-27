namespace SnakeGame.UI
{
    partial class MainMenuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Playbtt = new Button();
            TieuDetxt = new Label();
            HighScorebtt = new Button();
            Guidebtt = new Button();
            Exitbtt = new Button();
            cboMapSize = new ComboBox();
            lbMapSize = new Label();
            lbSpeed = new Label();
            cboSpeed = new ComboBox();
            lbMode = new Label();
            cboMode = new ComboBox();
            lbPlayers = new Label();
            cboPlayers = new ComboBox();
            LANbtt = new Button();
            lbBotNumber = new Label();
            cboBotNumber = new ComboBox();
            lbBotLevel = new Label();
            cboBotLevel = new ComboBox();
            SuspendLayout();
            // 
            // Playbtt
            // 
            Playbtt.Anchor = AnchorStyles.None;
            Playbtt.Font = new Font("Segoe UI", 16F);
            Playbtt.Location = new Point(430, 160);
            Playbtt.Name = "Playbtt";
            Playbtt.Size = new Size(268, 78);
            Playbtt.TabIndex = 0;
            Playbtt.Text = "Chơi";
            Playbtt.UseVisualStyleBackColor = true;
            Playbtt.Click += Playbtt_Click;
            // 
            // TieuDetxt
            // 
            TieuDetxt.Anchor = AnchorStyles.None;
            TieuDetxt.AutoSize = true;
            TieuDetxt.Font = new Font("Segoe UI", 30F);
            TieuDetxt.Location = new Point(382, 43);
            TieuDetxt.Name = "TieuDetxt";
            TieuDetxt.Size = new Size(369, 81);
            TieuDetxt.TabIndex = 2;
            TieuDetxt.Text = "Rắn Săn Mồi";
            // 
            // HighScorebtt
            // 
            HighScorebtt.Anchor = AnchorStyles.None;
            HighScorebtt.Font = new Font("Segoe UI", 16F);
            HighScorebtt.Location = new Point(430, 327);
            HighScorebtt.Name = "HighScorebtt";
            HighScorebtt.Size = new Size(268, 78);
            HighScorebtt.TabIndex = 3;
            HighScorebtt.Text = "Điểm Cao";
            HighScorebtt.UseVisualStyleBackColor = true;
            HighScorebtt.Click += HighScorebtt_Click;
            // 
            // Guidebtt
            // 
            Guidebtt.Anchor = AnchorStyles.None;
            Guidebtt.Font = new Font("Segoe UI", 16F);
            Guidebtt.Location = new Point(430, 411);
            Guidebtt.Name = "Guidebtt";
            Guidebtt.Size = new Size(268, 78);
            Guidebtt.TabIndex = 4;
            Guidebtt.Text = "Hướng Dẫn";
            Guidebtt.UseVisualStyleBackColor = true;
            Guidebtt.Click += Guidebtt_Click;
            // 
            // Exitbtt
            // 
            Exitbtt.Anchor = AnchorStyles.None;
            Exitbtt.Font = new Font("Segoe UI", 16F);
            Exitbtt.Location = new Point(430, 495);
            Exitbtt.Name = "Exitbtt";
            Exitbtt.Size = new Size(268, 78);
            Exitbtt.TabIndex = 5;
            Exitbtt.Text = "Thoát";
            Exitbtt.UseVisualStyleBackColor = true;
            Exitbtt.Click += Exitbtt_Click;
            // 
            // cboMapSize
            // 
            cboMapSize.Anchor = AnchorStyles.None;
            cboMapSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMapSize.Font = new Font("Segoe UI", 14F);
            cboMapSize.FormattingEnabled = true;
            cboMapSize.Items.AddRange(new object[] { "Nhỏ", "Vừa", "Lớn" });
            cboMapSize.Location = new Point(96, 192);
            cboMapSize.Name = "cboMapSize";
            cboMapSize.Size = new Size(258, 46);
            cboMapSize.TabIndex = 6;
            // 
            // lbMapSize
            // 
            lbMapSize.Anchor = AnchorStyles.None;
            lbMapSize.AutoSize = true;
            lbMapSize.Font = new Font("Segoe UI", 12F);
            lbMapSize.Location = new Point(165, 157);
            lbMapSize.Name = "lbMapSize";
            lbMapSize.Size = new Size(125, 32);
            lbMapSize.TabIndex = 7;
            lbMapSize.Text = "Cỡ bản đồ";
            // 
            // lbSpeed
            // 
            lbSpeed.Anchor = AnchorStyles.None;
            lbSpeed.AutoSize = true;
            lbSpeed.Font = new Font("Segoe UI", 12F);
            lbSpeed.Location = new Point(187, 292);
            lbSpeed.Name = "lbSpeed";
            lbSpeed.Size = new Size(87, 32);
            lbSpeed.TabIndex = 9;
            lbSpeed.Text = "Tốc độ";
            // 
            // cboSpeed
            // 
            cboSpeed.Anchor = AnchorStyles.None;
            cboSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpeed.Font = new Font("Segoe UI", 14F);
            cboSpeed.FormattingEnabled = true;
            cboSpeed.Items.AddRange(new object[] { "Chậm", "Vừa", "Nhanh" });
            cboSpeed.Location = new Point(96, 327);
            cboSpeed.Name = "cboSpeed";
            cboSpeed.Size = new Size(258, 46);
            cboSpeed.TabIndex = 8;
            // 
            // lbMode
            // 
            lbMode.Anchor = AnchorStyles.None;
            lbMode.AutoSize = true;
            lbMode.Font = new Font("Segoe UI", 12F);
            lbMode.Location = new Point(847, 157);
            lbMode.Name = "lbMode";
            lbMode.Size = new Size(91, 32);
            lbMode.TabIndex = 11;
            lbMode.Text = "Chế độ";
            // 
            // cboMode
            // 
            cboMode.Anchor = AnchorStyles.None;
            cboMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMode.Font = new Font("Segoe UI", 14F);
            cboMode.FormattingEnabled = true;
            cboMode.Location = new Point(764, 192);
            cboMode.Name = "cboMode";
            cboMode.Size = new Size(258, 46);
            cboMode.TabIndex = 10;
            // 
            // lbPlayers
            // 
            lbPlayers.Anchor = AnchorStyles.None;
            lbPlayers.AutoSize = true;
            lbPlayers.Font = new Font("Segoe UI", 12F);
            lbPlayers.Location = new Point(812, 292);
            lbPlayers.Name = "lbPlayers";
            lbPlayers.Size = new Size(162, 32);
            lbPlayers.TabIndex = 13;
            lbPlayers.Text = "Số người chơi";
            // 
            // cboPlayers
            // 
            cboPlayers.Anchor = AnchorStyles.None;
            cboPlayers.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPlayers.Font = new Font("Segoe UI", 14F);
            cboPlayers.FormattingEnabled = true;
            cboPlayers.Items.AddRange(new object[] { "1 người ", "2 người chung máy" });
            cboPlayers.Location = new Point(764, 327);
            cboPlayers.Name = "cboPlayers";
            cboPlayers.Size = new Size(258, 46);
            cboPlayers.TabIndex = 12;
            // 
            // LANbtt
            // 
            LANbtt.Anchor = AnchorStyles.None;
            LANbtt.Font = new Font("Segoe UI", 16F);
            LANbtt.Location = new Point(430, 244);
            LANbtt.Name = "LANbtt";
            LANbtt.Size = new Size(268, 78);
            LANbtt.TabIndex = 14;
            LANbtt.Text = "Chơi LAN";
            LANbtt.UseVisualStyleBackColor = true;
            LANbtt.Visible = false;
            // 
            // lbBotNumber
            // 
            lbBotNumber.Anchor = AnchorStyles.None;
            lbBotNumber.AutoSize = true;
            lbBotNumber.Font = new Font("Segoe UI", 12F);
            lbBotNumber.Location = new Point(156, 438);
            lbBotNumber.Name = "lbBotNumber";
            lbBotNumber.Size = new Size(153, 32);
            lbBotNumber.TabIndex = 16;
            lbBotNumber.Text = "Số lượng bot";
            // 
            // cboBotNumber
            // 
            cboBotNumber.Anchor = AnchorStyles.None;
            cboBotNumber.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBotNumber.Font = new Font("Segoe UI", 14F);
            cboBotNumber.FormattingEnabled = true;
            cboBotNumber.Items.AddRange(new object[] { "0", "1", "2", "3" });
            cboBotNumber.Location = new Point(96, 471);
            cboBotNumber.Name = "cboBotNumber";
            cboBotNumber.Size = new Size(258, 46);
            cboBotNumber.TabIndex = 15;
            // 
            // lbBotLevel
            // 
            lbBotLevel.Anchor = AnchorStyles.None;
            lbBotLevel.AutoSize = true;
            lbBotLevel.Font = new Font("Segoe UI", 12F);
            lbBotLevel.Location = new Point(830, 436);
            lbBotLevel.Name = "lbBotLevel";
            lbBotLevel.Size = new Size(135, 32);
            lbBotLevel.TabIndex = 18;
            lbBotLevel.Text = "Độ khó bot";
            // 
            // cboBotLevel
            // 
            cboBotLevel.Anchor = AnchorStyles.None;
            cboBotLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBotLevel.Font = new Font("Segoe UI", 14F);
            cboBotLevel.FormattingEnabled = true;
            cboBotLevel.Items.AddRange(new object[] { "Dễ", "Trung bình", "Khó" });
            cboBotLevel.Location = new Point(764, 471);
            cboBotLevel.Name = "cboBotLevel";
            cboBotLevel.Size = new Size(258, 46);
            cboBotLevel.TabIndex = 17;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1128, 644);
            Controls.Add(lbBotLevel);
            Controls.Add(cboBotLevel);
            Controls.Add(lbBotNumber);
            Controls.Add(cboBotNumber);
            Controls.Add(LANbtt);
            Controls.Add(lbPlayers);
            Controls.Add(cboPlayers);
            Controls.Add(lbMode);
            Controls.Add(cboMode);
            Controls.Add(lbSpeed);
            Controls.Add(cboSpeed);
            Controls.Add(lbMapSize);
            Controls.Add(cboMapSize);
            Controls.Add(Exitbtt);
            Controls.Add(Guidebtt);
            Controls.Add(HighScorebtt);
            Controls.Add(TieuDetxt);
            Controls.Add(Playbtt);
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rắn Săn Mồi";
            FormClosing += MainMenuForm_FormClosing;
            Load += MainMenuForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Playbtt;
        private Label TieuDetxt;
        private Button HighScorebtt;
        private Button Guidebtt;
        private Button Exitbtt;
        private ComboBox cboMapSize;
        private Label lbMapSize;
        private Label lbSpeed;
        private ComboBox cboSpeed;
        private Label lbMode;
        private ComboBox cboMode;
        private Label lbPlayers;
        private ComboBox cboPlayers;
        private Button LANbtt;
        private Label lbBotNumber;
        private ComboBox cboBotNumber;
        private Label lbBotLevel;
        private ComboBox cboBotLevel;
    }
}