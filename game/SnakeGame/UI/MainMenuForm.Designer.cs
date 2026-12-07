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
            Playbtt.Location = new Point(344, 128);
            Playbtt.Margin = new Padding(2, 2, 2, 2);
            Playbtt.Name = "Playbtt";
            Playbtt.Size = new Size(214, 62);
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
            TieuDetxt.Location = new Point(306, 34);
            TieuDetxt.Margin = new Padding(2, 0, 2, 0);
            TieuDetxt.Name = "TieuDetxt";
            TieuDetxt.Size = new Size(306, 67);
            TieuDetxt.TabIndex = 2;
            TieuDetxt.Text = "Rắn Săn Mồi";
            // 
            // HighScorebtt
            // 
            HighScorebtt.Anchor = AnchorStyles.None;
            HighScorebtt.Font = new Font("Segoe UI", 16F);
            HighScorebtt.Location = new Point(344, 262);
            HighScorebtt.Margin = new Padding(2, 2, 2, 2);
            HighScorebtt.Name = "HighScorebtt";
            HighScorebtt.Size = new Size(214, 62);
            HighScorebtt.TabIndex = 3;
            HighScorebtt.Text = "Điểm Cao";
            HighScorebtt.UseVisualStyleBackColor = true;
            HighScorebtt.Click += HighScorebtt_Click;
            // 
            // Guidebtt
            // 
            Guidebtt.Anchor = AnchorStyles.None;
            Guidebtt.Font = new Font("Segoe UI", 16F);
            Guidebtt.Location = new Point(344, 329);
            Guidebtt.Margin = new Padding(2, 2, 2, 2);
            Guidebtt.Name = "Guidebtt";
            Guidebtt.Size = new Size(214, 62);
            Guidebtt.TabIndex = 4;
            Guidebtt.Text = "Hướng Dẫn";
            Guidebtt.UseVisualStyleBackColor = true;
            Guidebtt.Click += Guidebtt_Click;
            // 
            // Exitbtt
            // 
            Exitbtt.Anchor = AnchorStyles.None;
            Exitbtt.Font = new Font("Segoe UI", 16F);
            Exitbtt.Location = new Point(344, 396);
            Exitbtt.Margin = new Padding(2, 2, 2, 2);
            Exitbtt.Name = "Exitbtt";
            Exitbtt.Size = new Size(214, 62);
            Exitbtt.TabIndex = 5;
            Exitbtt.Text = "Thoát";
            Exitbtt.UseVisualStyleBackColor = true;
            Exitbtt.Click += Exitbtt_Click;
            // 
            // lbPlayers
            // 
            lbPlayers.Anchor = AnchorStyles.None;
            lbPlayers.AutoSize = true;
            lbPlayers.Font = new Font("Segoe UI", 12F);
            lbPlayers.Location = new Point(650, 234);
            lbPlayers.Margin = new Padding(2, 0, 2, 0);
            lbPlayers.Name = "lbPlayers";
            lbPlayers.Size = new Size(134, 28);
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
            cboPlayers.Location = new Point(611, 262);
            cboPlayers.Margin = new Padding(2, 2, 2, 2);
            cboPlayers.Name = "cboPlayers";
            cboPlayers.Size = new Size(207, 39);
            cboPlayers.TabIndex = 12;
            // 
            // LANbtt
            // 
            LANbtt.Anchor = AnchorStyles.None;
            LANbtt.Font = new Font("Segoe UI", 16F);
            LANbtt.Location = new Point(344, 195);
            LANbtt.Margin = new Padding(2, 2, 2, 2);
            LANbtt.Name = "LANbtt";
            LANbtt.Size = new Size(214, 62);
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
            lbBotNumber.Location = new Point(659, 116);
            lbBotNumber.Margin = new Padding(2, 0, 2, 0);
            lbBotNumber.Name = "lbBotNumber";
            lbBotNumber.Size = new Size(128, 28);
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
            cboBotNumber.Location = new Point(611, 143);
            cboBotNumber.Margin = new Padding(2, 2, 2, 2);
            cboBotNumber.Name = "cboBotNumber";
            cboBotNumber.Size = new Size(207, 39);
            cboBotNumber.TabIndex = 15;
            // 
            // lbBotLevel
            // 
            lbBotLevel.Anchor = AnchorStyles.None;
            lbBotLevel.AutoSize = true;
            lbBotLevel.Font = new Font("Segoe UI", 12F);
            lbBotLevel.Location = new Point(664, 349);
            lbBotLevel.Margin = new Padding(2, 0, 2, 0);
            lbBotLevel.Name = "lbBotLevel";
            lbBotLevel.Size = new Size(112, 28);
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
            cboBotLevel.Location = new Point(611, 377);
            cboBotLevel.Margin = new Padding(2, 2, 2, 2);
            cboBotLevel.Name = "cboBotLevel";
            cboBotLevel.Size = new Size(207, 39);
            cboBotLevel.TabIndex = 17;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(902, 515);
            Controls.Add(lbBotLevel);
            Controls.Add(cboBotLevel);
            Controls.Add(lbBotNumber);
            Controls.Add(cboBotNumber);
            Controls.Add(LANbtt);
            Controls.Add(lbPlayers);
            Controls.Add(cboPlayers);
            Controls.Add(Exitbtt);
            Controls.Add(Guidebtt);
            Controls.Add(HighScorebtt);
            Controls.Add(TieuDetxt);
            Controls.Add(Playbtt);
            Margin = new Padding(2, 2, 2, 2);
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
        private Label lbPlayers;
        private ComboBox cboPlayers;
        private Button LANbtt;
        private Label lbBotNumber;
        private ComboBox cboBotNumber;
        private Label lbBotLevel;
        private ComboBox cboBotLevel;
    }
}