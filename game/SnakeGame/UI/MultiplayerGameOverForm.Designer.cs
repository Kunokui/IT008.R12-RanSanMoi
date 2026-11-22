namespace SnakeGame.UI
{
    partial class MultiplayerGameOverForm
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
            Menubtt = new Button();
            PlayAgainbtt = new Button();
            lbScore = new Label();
            lbGameOver = new Label();
            errorProvider1 = new ErrorProvider(components);
            lbWinner = new Label();
            lbSnake2 = new Label();
            lbSnake1 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // Menubtt
            // 
            Menubtt.Anchor = AnchorStyles.None;
            Menubtt.Font = new Font("Segoe UI", 16F);
            Menubtt.Location = new Point(123, 273);
            Menubtt.Margin = new Padding(2);
            Menubtt.Name = "Menubtt";
            Menubtt.Size = new Size(181, 58);
            Menubtt.TabIndex = 13;
            Menubtt.Text = "Về Menu";
            Menubtt.UseVisualStyleBackColor = true;
            Menubtt.Click += Menubtt_Click;
            // 
            // PlayAgainbtt
            // 
            PlayAgainbtt.Anchor = AnchorStyles.None;
            PlayAgainbtt.Font = new Font("Segoe UI", 16F);
            PlayAgainbtt.Location = new Point(337, 273);
            PlayAgainbtt.Margin = new Padding(2);
            PlayAgainbtt.Name = "PlayAgainbtt";
            PlayAgainbtt.Size = new Size(181, 58);
            PlayAgainbtt.TabIndex = 12;
            PlayAgainbtt.Text = "Chơi lại";
            PlayAgainbtt.UseVisualStyleBackColor = true;
            PlayAgainbtt.Click += PlayAgainbtt_Click;
            // 
            // lbScore
            // 
            lbScore.Anchor = AnchorStyles.None;
            lbScore.AutoSize = true;
            lbScore.Font = new Font("Segoe UI", 16F);
            lbScore.Location = new Point(63, 138);
            lbScore.Margin = new Padding(2, 0, 2, 0);
            lbScore.Name = "lbScore";
            lbScore.Size = new Size(86, 37);
            lbScore.TabIndex = 9;
            lbScore.Text = "Điểm:";
            // 
            // lbGameOver
            // 
            lbGameOver.Anchor = AnchorStyles.None;
            lbGameOver.AutoSize = true;
            lbGameOver.Font = new Font("Segoe UI", 24F);
            lbGameOver.Location = new Point(225, 29);
            lbGameOver.Margin = new Padding(2, 0, 2, 0);
            lbGameOver.Name = "lbGameOver";
            lbGameOver.Size = new Size(220, 54);
            lbGameOver.TabIndex = 8;
            lbGameOver.Text = "Game Over";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // lbWinner
            // 
            lbWinner.Anchor = AnchorStyles.None;
            lbWinner.AutoSize = true;
            lbWinner.Font = new Font("Segoe UI", 16F);
            lbWinner.Location = new Point(152, 98);
            lbWinner.Margin = new Padding(2, 0, 2, 0);
            lbWinner.Name = "lbWinner";
            lbWinner.Size = new Size(348, 37);
            lbWinner.TabIndex = 16;
            lbWinner.Text = "Người chiến thắng: Người 1";
            // 
            // lbSnake2
            // 
            lbSnake2.Anchor = AnchorStyles.None;
            lbSnake2.AutoSize = true;
            lbSnake2.Font = new Font("Segoe UI", 16F);
            lbSnake2.Location = new Point(361, 196);
            lbSnake2.Margin = new Padding(2, 0, 2, 0);
            lbSnake2.Name = "lbSnake2";
            lbSnake2.Size = new Size(157, 37);
            lbSnake2.TabIndex = 17;
            lbSnake2.Text = "Người 2: 10";
            // 
            // lbSnake1
            // 
            lbSnake1.Anchor = AnchorStyles.None;
            lbSnake1.AutoSize = true;
            lbSnake1.Font = new Font("Segoe UI", 16F);
            lbSnake1.Location = new Point(123, 196);
            lbSnake1.Margin = new Padding(2, 0, 2, 0);
            lbSnake1.Name = "lbSnake1";
            lbSnake1.Size = new Size(157, 37);
            lbSnake1.TabIndex = 18;
            lbSnake1.Text = "Người 1: 10";
            // 
            // MultiplayerGameOverForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 360);
            Controls.Add(lbSnake1);
            Controls.Add(lbSnake2);
            Controls.Add(lbWinner);
            Controls.Add(Menubtt);
            Controls.Add(PlayAgainbtt);
            Controls.Add(lbScore);
            Controls.Add(lbGameOver);
            Name = "MultiplayerGameOverForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kết quả";
            Load += MultiplayerGameOverForm_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label ScoreNumber;
        private Button Menubtt;
        private Button PlayAgainbtt;
        private Label lbScore;
        private Label lbGameOver;
        private ErrorProvider errorProvider1;
        private Button Savebtt;
        private Label lbWinner;
        private Label lbSnake1;
        private Label lbSnake2;
    }
}