namespace SnakeGame.UI
{
    partial class CuaSoKetThuc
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
            lbExit = new Label();
            Yesbtt = new Button();
            Nobtt = new Button();
            SuspendLayout();
            // 
            // lbExit
            // 
            lbExit.Anchor = AnchorStyles.None;
            lbExit.AutoSize = true;
            lbExit.Font = new Font("Segoe UI", 24F);
            lbExit.Location = new Point(74, 73);
            lbExit.Name = "lbExit";
            lbExit.Size = new Size(669, 65);
            lbExit.TabIndex = 0;
            lbExit.Text = "Bạn có chắc muốn thoát game";
            // 
            // Yesbtt
            // 
            Yesbtt.Anchor = AnchorStyles.None;
            Yesbtt.Font = new Font("Segoe UI", 24F);
            Yesbtt.Location = new Point(443, 203);
            Yesbtt.Name = "Yesbtt";
            Yesbtt.Size = new Size(192, 104);
            Yesbtt.TabIndex = 1;
            Yesbtt.Text = "Có";
            Yesbtt.UseVisualStyleBackColor = true;
            Yesbtt.Click += Yesbtt_Click;
            // 
            // Nobtt
            // 
            Nobtt.Anchor = AnchorStyles.None;
            Nobtt.Font = new Font("Segoe UI", 24F);
            Nobtt.Location = new Point(157, 203);
            Nobtt.Name = "Nobtt";
            Nobtt.Size = new Size(192, 104);
            Nobtt.TabIndex = 2;
            Nobtt.Text = "Không";
            Nobtt.UseVisualStyleBackColor = true;
            Nobtt.Click += Nobtt_Click;
            // 
            // CuaSoKetThuc
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Nobtt);
            Controls.Add(Yesbtt);
            Controls.Add(lbExit);
            Name = "CuaSoKetThuc";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormClosing";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbExit;
        private Button Yesbtt;
        private Button Nobtt;
    }
}