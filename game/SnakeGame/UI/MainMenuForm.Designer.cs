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
            SuspendLayout();
            // 
            // Playbtt
            // 
            Playbtt.Font = new Font("Segoe UI", 16F);
            Playbtt.Location = new Point(414, 154);
            Playbtt.Name = "Playbtt";
            Playbtt.Size = new Size(268, 78);
            Playbtt.TabIndex = 0;
            Playbtt.Text = "Chơi";
            Playbtt.UseVisualStyleBackColor = true;
            // 
            // TieuDetxt
            // 
            TieuDetxt.AutoSize = true;
            TieuDetxt.Font = new Font("Segoe UI", 30F);
            TieuDetxt.Location = new Point(365, 44);
            TieuDetxt.Name = "TieuDetxt";
            TieuDetxt.Size = new Size(369, 81);
            TieuDetxt.TabIndex = 2;
            TieuDetxt.Text = "Rắn Săn Mồi";
            // 
            // HighScorebtt
            // 
            HighScorebtt.Font = new Font("Segoe UI", 16F);
            HighScorebtt.Location = new Point(414, 238);
            HighScorebtt.Name = "HighScorebtt";
            HighScorebtt.Size = new Size(268, 78);
            HighScorebtt.TabIndex = 3;
            HighScorebtt.Text = "Điểm Cao";
            HighScorebtt.UseVisualStyleBackColor = true;
            // 
            // Guidebtt
            // 
            Guidebtt.Font = new Font("Segoe UI", 16F);
            Guidebtt.Location = new Point(414, 322);
            Guidebtt.Name = "Guidebtt";
            Guidebtt.Size = new Size(268, 78);
            Guidebtt.TabIndex = 4;
            Guidebtt.Text = "Hướng Dẫn";
            Guidebtt.UseVisualStyleBackColor = true;
            // 
            // Exitbtt
            // 
            Exitbtt.Font = new Font("Segoe UI", 16F);
            Exitbtt.Location = new Point(414, 406);
            Exitbtt.Name = "Exitbtt";
            Exitbtt.Size = new Size(268, 78);
            Exitbtt.TabIndex = 5;
            Exitbtt.Text = "Thoát";
            Exitbtt.UseVisualStyleBackColor = true;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 594);
            Controls.Add(Exitbtt);
            Controls.Add(Guidebtt);
            Controls.Add(HighScorebtt);
            Controls.Add(TieuDetxt);
            Controls.Add(Playbtt);
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainMenuForm";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Playbtt;
        private Label TieuDetxt;
        private Button HighScorebtt;
        private Button Guidebtt;
        private Button Exitbtt;
    }
}