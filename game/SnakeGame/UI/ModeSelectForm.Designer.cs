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
            GameModeFlowPanel = new FlowLayoutPanel();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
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
            // GameModeFlowPanel
            // 
            GameModeFlowPanel.AutoSize = true;
            GameModeFlowPanel.Dock = DockStyle.Fill;
            GameModeFlowPanel.Location = new Point(0, 78);
            GameModeFlowPanel.Name = "GameModeFlowPanel";
            GameModeFlowPanel.Size = new Size(862, 397);
            GameModeFlowPanel.TabIndex = 3;
            // 
            // ModeSelectForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(862, 475);
            Controls.Add(GameModeFlowPanel);
            Controls.Add(panel1);
            Name = "ModeSelectForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chọn chế độ";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private FlowLayoutPanel GameModeFlowPanel;
    }
}