using Microsoft.VisualBasic.Devices;
using SnakeGame.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SnakeGame.UI
{

    /// <summary>Form chơi game.</summary>
    /// Chú ý: Tạo keyboard controller trước, rồi truyền cùng Form này
    public partial class GameForm : Form
    {
        private readonly GameEngine _engine;
        private readonly BoardControl _board;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly KeyboardController _keyboard;

        public GameForm(GameEngine engine, KeyboardController keyboard)
        {
            ArgumentNullException.ThrowIfNull(engine);
            ArgumentNullException.ThrowIfNull(keyboard);

            _engine = engine;
            _keyboard = keyboard;

            _board = new BoardControl(engine);
            Controls.Add(_board);

            _timer = new System.Windows.Forms.Timer
            {
                Interval = engine.Interval,
            };
            _timer.Tick += OnTimerTick;
            _timer.Start();
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            _engine.Tick();
            _board.Invalidate();

            // Lỡ engine đổi interval thì đổi theo.
            _timer.Interval = _engine.Interval;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            Direction? direction = (keyData & Keys.KeyCode) switch
            {
                Keys.Up => Direction.Up,
                Keys.Down => Direction.Down,
                Keys.Left => Direction.Left,
                Keys.Right => Direction.Right,
                _ => null,
            };
            if (direction is Direction nextDirection)
            {
                _keyboard.Enqueue(nextDirection);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
