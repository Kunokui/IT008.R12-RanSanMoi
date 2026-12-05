namespace SnakeGame.UI
{
    partial class ModeSelectForm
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
            Panel panel1;
            label1 = new Label();
            panel3 = new Panel();
            btnBatDau = new Button();
            GameModeFlowPanel = new FlowLayoutPanel();
            panel2 = new Panel();
            lbSpeed = new Label();
            cboSpeed = new ComboBox();
            lbMapSize = new Label();
            cboMapSize = new ComboBox();
            panel1 = new Panel();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(862, 78);
            label1.TabIndex = 0;
            label1.Text = "CHỌN CHẾ ĐỘ CHƠI";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnBatDau);
            panel3.Dock = DockStyle.Bottom;
            panel3.Location = new Point(0, 505);
            panel3.Name = "panel3";
            panel3.Size = new Size(862, 75);
            panel3.TabIndex = 4;
            // 
            // btnBatDau
            // 
            btnBatDau.Anchor = AnchorStyles.None;
            btnBatDau.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnBatDau.Location = new Point(366, 18);
            btnBatDau.Name = "btnBatDau";
            btnBatDau.Size = new Size(130, 40);
            btnBatDau.TabIndex = 5;
            btnBatDau.Text = "BẮT ĐẦU";
            btnBatDau.UseVisualStyleBackColor = true;
            btnBatDau.Click += btnBatDau_Click;
            // 
            // GameModeFlowPanel
            // 
            GameModeFlowPanel.Dock = DockStyle.Fill;
            GameModeFlowPanel.Location = new Point(0, 163);
            GameModeFlowPanel.Name = "GameModeFlowPanel";
            GameModeFlowPanel.Size = new Size(862, 342);
            GameModeFlowPanel.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.Controls.Add(lbSpeed);
            panel2.Controls.Add(cboSpeed);
            panel2.Controls.Add(lbMapSize);
            panel2.Controls.Add(cboMapSize);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 78);
            panel2.Name = "panel2";
            panel2.Size = new Size(862, 85);
            panel2.TabIndex = 3;
            // 
            // lbSpeed
            // 
            lbSpeed.Anchor = AnchorStyles.None;
            lbSpeed.AutoSize = true;
            lbSpeed.Font = new Font("Segoe UI", 12F);
            lbSpeed.Location = new Point(525, 33);
            lbSpeed.Margin = new Padding(2, 0, 2, 0);
            lbSpeed.Name = "lbSpeed";
            lbSpeed.Size = new Size(72, 28);
            lbSpeed.TabIndex = 13;
            lbSpeed.Text = "Tốc độ";
            // 
            // cboSpeed
            // 
            cboSpeed.Anchor = AnchorStyles.None;
            cboSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSpeed.Font = new Font("Segoe UI", 14F);
            cboSpeed.FormattingEnabled = true;
            cboSpeed.Items.AddRange(new object[] { "Chậm", "Vừa", "Nhanh" });
            cboSpeed.Location = new Point(601, 28);
            cboSpeed.Margin = new Padding(2);
            cboSpeed.Name = "cboSpeed";
            cboSpeed.Size = new Size(187, 39);
            cboSpeed.TabIndex = 12;
            // 
            // lbMapSize
            // 
            lbMapSize.Anchor = AnchorStyles.None;
            lbMapSize.AutoSize = true;
            lbMapSize.Font = new Font("Segoe UI", 12F);
            lbMapSize.Location = new Point(55, 33);
            lbMapSize.Margin = new Padding(2, 0, 2, 0);
            lbMapSize.Name = "lbMapSize";
            lbMapSize.Size = new Size(103, 28);
            lbMapSize.TabIndex = 11;
            lbMapSize.Text = "Cỡ bản đồ";
            // 
            // cboMapSize
            // 
            cboMapSize.Anchor = AnchorStyles.None;
            cboMapSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMapSize.Font = new Font("Segoe UI", 14F);
            cboMapSize.FormattingEnabled = true;
            cboMapSize.Items.AddRange(new object[] { "Nhỏ", "Vừa", "Lớn" });
            cboMapSize.Location = new Point(162, 28);
            cboMapSize.Margin = new Padding(2);
            cboMapSize.Name = "cboMapSize";
            cboMapSize.Size = new Size(207, 39);
            cboMapSize.TabIndex = 10;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(862, 78);
            panel1.TabIndex = 2;
            // 
            // ModeSelectForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(862, 580);
            Controls.Add(GameModeFlowPanel);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ModeSelectForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chọn chế độ";
            panel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Panel panel3;
        private Button btnBatDau;
        private FlowLayoutPanel GameModeFlowPanel;
        private Panel panel2;
        private Label lbSpeed;
        private ComboBox cboSpeed;
        private Label lbMapSize;
        private ComboBox cboMapSize;
    }
}