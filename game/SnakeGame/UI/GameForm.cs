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
    public partial class GameForm : Form
    {
        private readonly GameEngine _engine;
        private readonly BoardControl _board;
        private readonly System.Windows.Forms.Timer _timer;

        public GameForm(GameEngine engine)
        {
            ArgumentNullException.ThrowIfNull(engine);
            _engine = engine;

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

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _timer.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
