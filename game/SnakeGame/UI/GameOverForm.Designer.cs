namespace SnakeGame.UI
{
    partial class GameOverForm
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
            lbGameOver = new Label();
            lbScore = new Label();
            lbNamePlayer = new Label();
            textBox1 = new TextBox();
            PlayAgainbtt = new Button();
            Menubtt = new Button();
            SuspendLayout();
            // 
            // lbGameOver
            // 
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
            lbNamePlayer.AutoSize = true;
            lbNamePlayer.Font = new Font("Segoe UI", 16F);
            lbNamePlayer.Location = new Point(12, 211);
            lbNamePlayer.Name = "lbNamePlayer";
            lbNamePlayer.Size = new Size(230, 45);
            lbNamePlayer.TabIndex = 2;
            lbNamePlayer.Text = "Tên người chơi";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 16F);
            textBox1.Location = new Point(275, 208);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(459, 50);
            textBox1.TabIndex = 3;
            // 
            // PlayAgainbtt
            // 
            PlayAgainbtt.Font = new Font("Segoe UI", 16F);
            PlayAgainbtt.Location = new Point(423, 314);
            PlayAgainbtt.Name = "PlayAgainbtt";
            PlayAgainbtt.Size = new Size(226, 73);
            PlayAgainbtt.TabIndex = 4;
            PlayAgainbtt.Text = "Chơi lại";
            PlayAgainbtt.UseVisualStyleBackColor = true;
            // 
            // Menubtt
            // 
            Menubtt.Font = new Font("Segoe UI", 16F);
            Menubtt.Location = new Point(167, 314);
            Menubtt.Name = "Menubtt";
            Menubtt.Size = new Size(226, 73);
            Menubtt.TabIndex = 5;
            Menubtt.Text = "Về Menu";
            Menubtt.UseVisualStyleBackColor = true;
            // 
            // GameOverForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Menubtt);
            Controls.Add(PlayAgainbtt);
            Controls.Add(textBox1);
            Controls.Add(lbNamePlayer);
            Controls.Add(lbScore);
            Controls.Add(lbGameOver);
            Name = "GameOverForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GameOverForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbGameOver;
        private Label lbScore;
        private Label lbNamePlayer;
        private TextBox textBox1;
        private Button PlayAgainbtt;
        private Button Menubtt;
    }
}