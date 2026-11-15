using SnakeGame.Core;
using System.Data;

namespace SnakeGame.UI
{

    /// <summary>Form chơi game.</summary>
    /// Chú ý: Chưa biết số người chơi lấy ở đâu nên tạm xử lí mũi tên thôi nha :_)
    public partial class GameForm : Form
    {


        private readonly GameEngine _engine;
        private readonly BoardControl _board;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly KeyboardController _keyboard;
        private readonly Label _scoreLabel;
        public int FinalScore { get; private set; }


        public GameForm(GameSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            InitializeComponent();

            _engine = new GameEngine(settings, new Random());
            _engine.GameOver += OnGameOver;

            _keyboard = new KeyboardController();
            _engine.AddSnake(_keyboard);


            _board = new BoardControl(_engine);
            Controls.Add(_board);

            // Label hiển thị điểm số
            _scoreLabel = new Label
            {
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(Font, FontStyle.Bold),
            };

            Controls.Add(_scoreLabel);

            _engine.ScoreChanged += OnScoreChanged;
            FormClosed += (_, _) =>
            {
                _engine.ScoreChanged -= OnScoreChanged;
                _engine.GameOver -= OnGameOver;
            };
            UpdateScoreDisplay();

            _timer = new System.Windows.Forms.Timer
            {
                Interval = _engine.Interval,
            };
            _timer.Tick += OnTimerTick;
            _timer.Start();
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            if (_engine.State == GameState.GameOver)
            {
                return;
            }
            _engine.Tick();
            _board.Invalidate();

            // Lỡ engine đổi interval thì đổi theo.
            _timer.Interval = _engine.Interval;
        }

        // Xử lí P với ESC trước khi xử lí mũi tên
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData & Keys.KeyCode)
            {
                case Keys.P:
                    if (_engine.State != GameState.GameOver)
                    {
                        _engine.TogglePause();

                        if (_engine.State == GameState.Paused)
                            _timer.Stop();
                        else
                            _timer.Start();

                        _board.Invalidate();
                    }
                    return true;

                case Keys.Escape:
                    _timer.Stop();
                    DialogResult = DialogResult.Cancel;
                    Close();
                    return true;
            }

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

        private void OnScoreChanged(object? sender, ScoreChangedEventArgs e)
        {
            UpdateScoreDisplay();
        }

        private void UpdateScoreDisplay()
        {
            _scoreLabel.Text = _engine.Snakes.Count == 0
                ? "Chưa có rắn"
                : string.Join("    ", _engine.Snakes.Select(
                    snake => $"Rắn {snake.Id + 1}: {snake.Score}"));
        }

        // 
        private void OnGameOver(object? sender, GameOverEventArgs e)
        {
            FinalScore = _engine.Snakes.Sum(snake => snake.Score);
            _timer.Stop();
            DialogResult = DialogResult.OK;
            Close();
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
            _scoreLabel.Font.Dispose();

            _engine.ScoreChanged -= OnScoreChanged;
            _engine.GameOver -= OnGameOver;

            base.OnFormClosed(e);
        }

    }


}
