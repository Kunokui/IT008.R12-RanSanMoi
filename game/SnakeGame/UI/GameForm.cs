using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.AI;

namespace SnakeGame.UI
{

    /// <summary>Form chơi game.</summary>
    /// Moi them Wasd.
    public partial class GameForm : Form
    {

        private readonly Dictionary<PlayerKind, KeyboardController> _controllers = new();
        private readonly GameEngine _engine;
        private readonly BoardControl _board;
        private readonly System.Windows.Forms.Timer _timer;
        private readonly Label _scoreLabel;
        public int FinalScore { get; private set; }
        public IReadOnlyList<int> Scores { get; private set; } = Array.Empty<int>();
        public Snake? Winner { get; private set; }
        private readonly bool _isWatchMode;
        private readonly double[] _speedLevels = { 0.5, 1.0, 2.0, 4.0, 8.0, 16.0 };
        private int _speedLevelIndex = 1;

        public GameForm(GameSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            InitializeComponent();

            _engine = new GameEngine(settings, new Random());
            _engine.GameOver += OnGameOver;

            foreach (var player in settings.Players)
            {
                if (player == PlayerKind.Arrows || player == PlayerKind.Wasd)
                {
                    KeyboardController controller = new();
                    _controllers.Add(player, controller);
                    _engine.AddSnake(_controllers[player]);
                }
                else if (player == PlayerKind.BotEasy)
                {
                    _engine.AddSnake(new AiController(new GreedyBot()));
                }
                else if (player == PlayerKind.BotMedium)
                {
                    _engine.AddSnake(new AiController(new BfsBot()));
                }
                else if (player == PlayerKind.BotHard)
                {
                    _engine.AddSnake(new AiController(new HamiltonBot()));
                }

                _isWatchMode = _controllers.Count == 0;
            }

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
            ApplyTimerInterval();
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
            // Gọi UpdateScoreDisplay vì phần hiệu ứng có remainingTick giảm theo thời gian.
            // Không phải chỉ khi OnScoreChanged.
            UpdateScoreDisplay();
            _board.Invalidate();

            // Lỡ engine đổi interval thì đổi theo.
            ApplyTimerInterval();
        }

        // Xử lí V, P với ESC trước khi xử lí mũi tên
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData & Keys.KeyCode)
            {
                case Keys.V:
                    _board.ShowPlannedPath = !_board.ShowPlannedPath;
                    _board.Invalidate();
                    return true;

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
                case Keys.Oemplus:
                case Keys.Add:
                    if (_isWatchMode && _speedLevelIndex < _speedLevels.Length - 1)
                    {
                        _speedLevelIndex++;
                        ApplyTimerInterval();
                        UpdateScoreDisplay();
                    }
                    return true;
                case Keys.OemMinus:
                case Keys.Subtract:
                    if (_isWatchMode && _speedLevelIndex > 0)
                    {
                        _speedLevelIndex--;
                        ApplyTimerInterval();
                        UpdateScoreDisplay();
                    }
                    return true;
            }

            bool isControlledByKeyboard = false;

            Direction? directionArrows = (keyData & Keys.KeyCode) switch
            {
                Keys.Up => Direction.Up,
                Keys.Down => Direction.Down,
                Keys.Left => Direction.Left,
                Keys.Right => Direction.Right,
                _ => null,
            };
            if (directionArrows is Direction nextDirectionArrows)
            {
                if (_controllers.TryGetValue(PlayerKind.Arrows, out KeyboardController? _keyboardArrows))
                    _keyboardArrows.Enqueue(nextDirectionArrows);
                isControlledByKeyboard = true;
            }

            Direction? directionWasd = (keyData & Keys.KeyCode) switch
            {
                Keys.W => Direction.Up,
                Keys.S => Direction.Down,
                Keys.A => Direction.Left,
                Keys.D => Direction.Right,
                _ => null,
            };
            if (directionWasd is Direction nextDirectionWasd)
            {
                if (_controllers.TryGetValue(PlayerKind.Wasd, out KeyboardController? _keyboardWasd))
                    _keyboardWasd.Enqueue(nextDirectionWasd);
                isControlledByKeyboard = true;
            }

            if (isControlledByKeyboard)
                return true;

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OnScoreChanged(object? sender, ScoreChangedEventArgs e)
        {
            UpdateScoreDisplay();
        }

        private void UpdateScoreDisplay()
        {
            if (_engine.Snakes.Count == 0)
            {
                _scoreLabel.Text = "Chưa có rắn";
                return;
            }

            // Có sử dụng LINQ
            _scoreLabel.Text = string.Join("    ", _engine.Snakes.Select(snake =>
            {
                string score = $"Rắn {snake.Id + 1}: {snake.Score}";

                if (snake.Effects.Count == 0)
                    return score;

                string effects = string.Join(", ", snake.Effects.Select(effect =>
                {
                    // ShieldEffect có thời hạn vô tận cho đến khi dính sát thương...
                    if (effect is ShieldEffect)
                        return effect.Ten;

                    int remaining = Math.Max(0, effect.RemainingTicks);
                    double remainingSeconds = remaining * _engine.Interval / 1000.0;
                    int duration = Math.Max(1, effect.DurationTicks); 
                    double durationSeconds = duration * _engine.Interval / 1000.0;


                    return $"{effect.Ten}: {remainingSeconds:0.0}/{durationSeconds:0.0} giây";

                }));

                return $"{score} [{effects}]";
            }));
            if (_isWatchMode)
            {
                _scoreLabel.Text += $"   |   Tốc độ xem: {_speedLevels[_speedLevelIndex]:0.#}x (+/-)";
            }
        }

        // 
        private void OnGameOver(object? sender, GameOverEventArgs e)
        {
            Winner = e.Winner;
            Scores = _engine.Snakes.Select(s => s.Score).ToList();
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

        //Set timer
        private void ApplyTimerInterval()
        {
            if (!_isWatchMode)
            {
                _timer.Interval = _engine.Interval;
                return;
            }
            
            int scaled = (int)Math.Round(_engine.Interval / _speedLevels[_speedLevelIndex]);
            _timer.Interval = Math.Clamp(scaled, 5, 1000);
        }
    }

}
