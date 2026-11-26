using SnakeGame.Core.Modes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SnakeGame.UI
{
    public partial class ModeSelectForm : Form
    {
        private readonly List<CheckBox> _modeCheckBoxes = new();
        public ModeSelectForm()
        {
            InitializeComponent();
            foreach (var mode in ModeCatalog.All)
            {
                var checkBox = new CheckBox
                {
                    Text = mode.Ten,
                    Appearance = Appearance.Button,
                    AutoSize = false,
                    Size = new Size(400, 400),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Tag = mode
                };

                GameModeFlowPanel.Controls.Add(checkBox);
                _modeCheckBoxes.Add(checkBox);
            }

        }
    }
}
