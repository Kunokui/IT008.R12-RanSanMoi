using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SnakeGame.UI
{
    public partial class ClosingForm : RetroForm
    {
        public ClosingForm()
        {
            InitializeComponent();
            // Nút "Có" ở đây là thoát game nên tô đỏ.
            RetroTheme.MarkDanger(Yesbtt);
        }

        private void Yesbtt_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void Nobtt_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }
    }
}
