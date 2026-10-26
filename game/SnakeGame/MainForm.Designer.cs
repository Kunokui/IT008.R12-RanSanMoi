namespace SnakeGame
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pbCanvas = new PictureBox();
            lblScore = new Label();
            lblHighScore = new Label();
            lblHint = new Label();
            gameTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pbCanvas).BeginInit();
            SuspendLayout();
            //
            // pbCanvas
            //
            pbCanvas.BackColor = Color.FromArgb(30, 30, 30);
            pbCanvas.Location = new Point(12, 48);
            pbCanvas.Name = "pbCanvas";
            pbCanvas.Size = new Size(600, 400);
            pbCanvas.TabIndex = 0;
            pbCanvas.TabStop = false;
            pbCanvas.Paint += pbCanvas_Paint;
            //
            // lblScore
            //
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblScore.ForeColor = Color.White;
            lblScore.Location = new Point(12, 12);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(77, 28);
            lblScore.TabIndex = 1;
            lblScore.Text = "Điểm: 0";
            //
            // lblHighScore
            //
            lblHighScore.AutoSize = true;
            lblHighScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHighScore.ForeColor = Color.Gold;
            lblHighScore.Location = new Point(180, 12);
            lblHighScore.Name = "lblHighScore";
            lblHighScore.Size = new Size(124, 28);
            lblHighScore.TabIndex = 2;
            lblHighScore.Text = "Kỷ lục: 0";
            //
            // lblHint
            //
            lblHint.AutoSize = true;
            lblHint.ForeColor = Color.Silver;
            lblHint.Location = new Point(340, 18);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(232, 20);
            lblHint.TabIndex = 3;
            lblHint.Text = "Mũi tên/WASD: di chuyển · P: tạm dừng";
            //
            // gameTimer
            //
            gameTimer.Interval = 120;
            gameTimer.Tick += gameTimer_Tick;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(45, 45, 48);
            ClientSize = new Size(624, 460);
            Controls.Add(lblHint);
            Controls.Add(lblHighScore);
            Controls.Add(lblScore);
            Controls.Add(pbCanvas);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rắn Săn Mồi - IT008";
            ((System.ComponentModel.ISupportInitialize)pbCanvas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbCanvas;
        private Label lblScore;
        private Label lblHighScore;
        private Label lblHint;
        private System.Windows.Forms.Timer gameTimer;
    }
}
