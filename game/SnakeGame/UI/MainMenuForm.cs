using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SnakeGame.UI
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
            // Tùy chọn mặc định khi chơi
            cboMapSize.SelectedIndex = 1;
            cboSpeed.SelectedIndex = 1;
            cboMode.SelectedIndex = 0;
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }
    }
}
