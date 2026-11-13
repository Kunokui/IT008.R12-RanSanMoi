namespace SnakeGame.UI
{
    partial class HighScoreForm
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
            lbHighScore = new Label();
            listHighScore = new ListView();
            Rank = new ColumnHeader();
            clName = new ColumnHeader();
            Score = new ColumnHeader();
            Mode = new ColumnHeader();
            Date = new ColumnHeader();
            Exitbtt = new Button();
            SuspendLayout();
            // 
            // lbHighScore
            // 
            lbHighScore.Anchor = AnchorStyles.None;
            lbHighScore.AutoSize = true;
            lbHighScore.Font = new Font("Segoe UI", 24F);
            lbHighScore.Location = new Point(301, 9);
            lbHighScore.Name = "lbHighScore";
            lbHighScore.Size = new Size(472, 65);
            lbHighScore.TabIndex = 0;
            lbHighScore.Text = "Danh Sách Điểm Cao";
            // 
            // listHighScore
            // 
            listHighScore.Anchor = AnchorStyles.None;
            listHighScore.Columns.AddRange(new ColumnHeader[] { Rank, clName, Score, Mode, Date });
            listHighScore.Font = new Font("Segoe UI", 12F);
            listHighScore.GridLines = true;
            listHighScore.Location = new Point(81, 86);
            listHighScore.Name = "listHighScore";
            listHighScore.Size = new Size(914, 404);
            listHighScore.TabIndex = 1;
            listHighScore.UseCompatibleStateImageBehavior = false;
            listHighScore.View = View.Details;
            listHighScore.SelectedIndexChanged += listHighScore_SelectedIndexChanged;
            // 
            // Rank
            // 
            Rank.Text = "Hạng";
            Rank.Width = 90;
            // 
            // clName
            // 
            clName.Text = "Tên";
            clName.Width = 200;
            // 
            // Score
            // 
            Score.Text = "Điểm";
            Score.Width = 100;
            // 
            // Mode
            // 
            Mode.Text = "Chế độ";
            Mode.Width = 150;
            // 
            // Date
            // 
            Date.Text = "Ngày";
            Date.Width = 370;
            // 
            // Exitbtt
            // 
            Exitbtt.Anchor = AnchorStyles.None;
            Exitbtt.Font = new Font("Segoe UI", 16F);
            Exitbtt.Location = new Point(439, 505);
            Exitbtt.Name = "Exitbtt";
            Exitbtt.Size = new Size(204, 77);
            Exitbtt.TabIndex = 2;
            Exitbtt.Text = "Về Menu";
            Exitbtt.UseVisualStyleBackColor = true;
            Exitbtt.Click += Exitbtt_Click;
            // 
            // HighScoreForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1078, 594);
            Controls.Add(Exitbtt);
            Controls.Add(listHighScore);
            Controls.Add(lbHighScore);
            Name = "HighScoreForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HighScoreForm";
            Load += HighScoreForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbHighScore;
        private ListView listHighScore;
        private ColumnHeader Rank;
        private ColumnHeader clName;
        private ColumnHeader Score;
        private ColumnHeader Mode;
        private ColumnHeader Date;
        private Button Exitbtt;
    }
}