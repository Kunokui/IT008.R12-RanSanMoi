namespace SnakeGame.UI
{
    partial class HelpForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HelpForm));
            lbGuide = new Label();
            Guidetxt = new TextBox();
            SuspendLayout();
            // 
            // lbGuide
            // 
            lbGuide.Anchor = AnchorStyles.None;
            lbGuide.AutoSize = true;
            lbGuide.Font = new Font("Segoe UI", 24F);
            lbGuide.Location = new Point(398, 9);
            lbGuide.Name = "lbGuide";
            lbGuide.Size = new Size(272, 65);
            lbGuide.TabIndex = 0;
            lbGuide.Text = "Hướng Dẫn";
            // 
            // Guidetxt
            // 
            Guidetxt.Anchor = AnchorStyles.None;
            Guidetxt.BorderStyle = BorderStyle.FixedSingle;
            Guidetxt.Font = new Font("Segoe UI", 12F);
            Guidetxt.Location = new Point(89, 77);
            Guidetxt.Multiline = true;
            Guidetxt.Name = "Guidetxt";
            Guidetxt.ReadOnly = true;
            Guidetxt.Size = new Size(904, 456);
            Guidetxt.TabIndex = 1;
            Guidetxt.TabStop = false;
            Guidetxt.Text = resources.GetString("Guidetxt.Text");
            // 
            // HelpForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1072, 576);
            Controls.Add(Guidetxt);
            Controls.Add(lbGuide);
            Name = "HelpForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hướng dẫn";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbGuide;
        private TextBox Guidetxt;
    }
}