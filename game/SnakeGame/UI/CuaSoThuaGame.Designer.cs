namespace SnakeGame.UI
{
    partial class CuaSoThuaGame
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
            components = new System.ComponentModel.Container();
            lbGameOver = new Label();
            lbScore = new Label();
            lbNamePlayer = new Label();
            InputName = new TextBox();
            PlayAgainbtt = new Button();
            Menubtt = new Button();
            ScoreNumber = new Label();
            errorProvider1 = new ErrorProvider(components);
            Savebtt = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lbGameOver
            // 
            lbGameOver.Anchor = AnchorStyles.None;
            lbGameOver.AutoSize = true;
            lbGameOver.Font = new Font("Segoe UI", 24F);
            lbGameOver.Location = new Point(262, 9);
            lbGameOver.Name = "lbGameOver";
            lbGameOver.Size = new Size(265, 65);
            lbGameOver.TabIndex = 0;
            lbGameOver.Text = "Game Over";
            // 
            // lbScore
            // 
            lbScore.Anchor = AnchorStyles.None;
            lbScore.AutoSize = true;
            lbScore.Font = new Font("Segoe UI", 16F);
            lbScore.Location = new Point(140, 111);
            lbScore.Name = "lbScore";
            lbScore.Size = new Size(102, 45);
            lbScore.TabIndex = 1;
            lbScore.Text = "Điểm:";
            // 
            // lbNamePlayer
            // 
            lbNamePlayer.Anchor = AnchorStyles.None;
            lbNamePlayer.AutoSize = true;
            lbNamePlayer.Font = new Font("Segoe UI", 16F);
            lbNamePlayer.Location = new Point(12, 211);
            lbNamePlayer.Name = "lbNamePlayer";
            lbNamePlayer.Size = new Size(230, 45);
            lbNamePlayer.TabIndex = 2;
            lbNamePlayer.Text = "Tên người chơi";
            // 
            // InputName
            // 
            InputName.Anchor = AnchorStyles.None;
            InputName.Font = new Font("Segoe UI", 16F);
            InputName.Location = new Point(275, 208);
            InputName.Name = "InputName";
            InputName.Size = new Size(459, 50);
            InputName.TabIndex = 3;
            // 
            // PlayAgainbtt
            // 
            PlayAgainbtt.Anchor = AnchorStyles.None;
            PlayAgainbtt.Font = new Font("Segoe UI", 16F);
            PlayAgainbtt.Location = new Point(524, 314);
            PlayAgainbtt.Name = "PlayAgainbtt";
            PlayAgainbtt.Size = new Size(226, 73);
            PlayAgainbtt.TabIndex = 4;
            PlayAgainbtt.Text = "Chơi lại";
            PlayAgainbtt.UseVisualStyleBackColor = true;
            PlayAgainbtt.Click += PlayAgainbtt_Click;
            // 
            // Menubtt
            // 
            Menubtt.Anchor = AnchorStyles.None;
            Menubtt.Font = new Font("Segoe UI", 16F);
            Menubtt.Location = new Point(60, 314);
            Menubtt.Name = "Menubtt";
            Menubtt.Size = new Size(226, 73);
            Menubtt.TabIndex = 5;
            Menubtt.Text = "Về Menu";
            Menubtt.UseVisualStyleBackColor = true;
            Menubtt.Click += Menubtt_Click;
            // 
            // ScoreNumber
            // 
            ScoreNumber.Anchor = AnchorStyles.None;
            ScoreNumber.AutoSize = true;
            ScoreNumber.Font = new Font("Segoe UI", 16F);
            ScoreNumber.Location = new Point(386, 111);
            ScoreNumber.Name = "ScoreNumber";
            ScoreNumber.Size = new Size(37, 45);
            ScoreNumber.TabIndex = 6;
            ScoreNumber.Text = "0";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Savebtt
            // 
            Savebtt.Anchor = AnchorStyles.None;
            Savebtt.Font = new Font("Segoe UI", 16F);
            Savebtt.Location = new Point(292, 314);
            Savebtt.Name = "Savebtt";
            Savebtt.Size = new Size(226, 73);
            Savebtt.TabIndex = 7;
            Savebtt.Text = "Lưu Điểm";
            Savebtt.UseVisualStyleBackColor = true;
            Savebtt.Click += Savebtt_Click;
            // 
            // GameOverForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Savebtt);
            Controls.Add(ScoreNumber);
            Controls.Add(Menubtt);
            Controls.Add(PlayAgainbtt);
            Controls.Add(InputName);
            Controls.Add(lbNamePlayer);
            Controls.Add(lbScore);
            Controls.Add(lbGameOver);
            Name = "GameOverForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GameOverForm";
            Load += GameOverForm_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbGameOver;
        private Label lbScore;
        private Label lbNamePlayer;
        private TextBox InputName;
        private Button PlayAgainbtt;
        private Button Menubtt;
        private Label ScoreNumber;
        private ErrorProvider errorProvider1;
        private Button Savebtt;
    }
}