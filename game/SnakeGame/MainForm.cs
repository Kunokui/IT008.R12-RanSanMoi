using SnakeGame.Models;

namespace SnakeGame
{
    public partial class MainForm : Form
    {
        private const int CellSize = 20;
        private const int StartInterval = 120; // ms mỗi bước
        private const int MinInterval = 50;
        private const int SpeedUpStep = 5;

        private readonly GameEngine _engine;

        public MainForm()
        {
            InitializeComponent();

            _engine = new GameEngine(pbCanvas.Width / CellSize, pbCanvas.Height / CellSize);
            _engine.FoodEaten += Engine_FoodEaten;

            gameTimer.Interval = StartInterval;
            gameTimer.Start();
            UpdateLabels();
        }

        // Xử lý phím ở đây để bắt được cả phím mũi tên
        // (mặc định WinForms dùng mũi tên để chuyển focus giữa các control).
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Up:
                case Keys.W:
                    _engine.ChangeDirection(Direction.Up);
                    return true;
                case Keys.Down:
                case Keys.S:
                    _engine.ChangeDirection(Direction.Down);
                    return true;
                case Keys.Left:
                case Keys.A:
                    _engine.ChangeDirection(Direction.Left);
                    return true;
                case Keys.Right:
                case Keys.D:
                    _engine.ChangeDirection(Direction.Right);
                    return true;
                case Keys.P:
                case Keys.Space:
                    _engine.TogglePause();
                    pbCanvas.Invalidate();
                    return true;
                case Keys.Enter:
                    if (_engine.State == GameState.GameOver)
                    {
                        RestartGame();
                    }
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void gameTimer_Tick(object? sender, EventArgs e)
        {
            _engine.Update();
            UpdateLabels();
            pbCanvas.Invalidate();
        }

        private void Engine_FoodEaten(object? sender, EventArgs e)
        {
            // Rắn càng dài, game càng nhanh
            gameTimer.Interval = Math.Max(MinInterval, gameTimer.Interval - SpeedUpStep);
        }

        private void RestartGame()
        {
            _engine.Reset();
            gameTimer.Interval = StartInterval;
            UpdateLabels();
            pbCanvas.Invalidate();
        }

        private void UpdateLabels()
        {
            lblScore.Text = $"Điểm: {_engine.Score}";
            lblHighScore.Text = $"Kỷ lục: {_engine.HighScore}";
        }

        private void pbCanvas_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            DrawGrid(g);
            DrawFood(g);
            DrawSnake(g);
            DrawOverlay(g);
        }

        private void DrawGrid(Graphics g)
        {
            using var pen = new Pen(Color.FromArgb(40, 40, 40));
            for (int x = 0; x <= _engine.Columns; x++)
            {
                g.DrawLine(pen, x * CellSize, 0, x * CellSize, _engine.Rows * CellSize);
            }
            for (int y = 0; y <= _engine.Rows; y++)
            {
                g.DrawLine(pen, 0, y * CellSize, _engine.Columns * CellSize, y * CellSize);
            }
        }

        private void DrawFood(Graphics g)
        {
            Rectangle rect = CellRect(_engine.Food);
            rect.Inflate(-2, -2);
            g.FillEllipse(Brushes.OrangeRed, rect);
        }

        private void DrawSnake(Graphics g)
        {
            using var bodyBrush = new SolidBrush(Color.LimeGreen);
            using var headBrush = new SolidBrush(Color.ForestGreen);

            bool isHead = true;
            foreach (Point cell in _engine.Snake.Body)
            {
                Rectangle rect = CellRect(cell);
                rect.Inflate(-1, -1);
                g.FillRectangle(isHead ? headBrush : bodyBrush, rect);
                isHead = false;
            }
        }

        private void DrawOverlay(Graphics g)
        {
            string? message = _engine.State switch
            {
                GameState.Ready => "Nhấn phím mũi tên để bắt đầu",
                GameState.Paused => "Tạm dừng - nhấn P để tiếp tục",
                GameState.GameOver => $"GAME OVER - Điểm: {_engine.Score}\nNhấn Enter để chơi lại",
                _ => null
            };
            if (message == null)
            {
                return;
            }

            using var overlay = new SolidBrush(Color.FromArgb(150, 0, 0, 0));
            g.FillRectangle(overlay, pbCanvas.ClientRectangle);

            using var font = new Font("Segoe UI", 16F, FontStyle.Bold);
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            g.DrawString(message, font, Brushes.White, pbCanvas.ClientRectangle, format);
        }

        private static Rectangle CellRect(Point cell) =>
            new(cell.X * CellSize, cell.Y * CellSize, CellSize, CellSize);
    }
}
