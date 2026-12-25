using SnakeGame.AI;
using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;

namespace SnakeGame.UI
{

    /// <summary>Form chơi game.</summary>
    /// <remarks>
    /// BossDefeated: Hạ được Boss rồi thì true. Dùng cho GameOverForm.
    /// </remarks>
    /// Moi them Wasd.
    public partial class GameForm : RetroForm
    {
        public bool BossDefeated { get; private set; } = false;
        private readonly Dictionary<PlayerKind, KeyboardController> _controllers = new();
        private readonly GameEngine _engine;
        private readonly BoardControl _board;
        private readonly System.Windows.Forms.Timer _timer;

        // Rắn cuối cùng chết thì ván vẫn chạy thêm BoardControl.DeathBlinkMs (rắn chết nhấp nháy rồi biến mất, xem
        // GameEngine.GameOverDelayMs). Hết ván thì hiện chữ "GAME OVER" / "HẠ ĐƯỢC BOSS!" đè lên bàn một lúc rồi mới
        // hiện màn kết quả. Hạ được boss thì hết ván ngay (không có 2 giây nhấp nháy), nên dừng lâu hơn.
        private const int GameOverDelayMs = 1500;
        private const int BossDefeatedDelayMs = 2000;
        private System.Windows.Forms.Timer? _closeTimer;

        // Người chơi thắng ván vừa xong: hạ được boss, hoặc rắn thắng là rắn người điều khiển.
        // Bot thắng (người chết hết trong ván đấu với máy) thì tính là thua.
        private bool _playerWon;
        private readonly Label _scoreLabel;
        private readonly ProgressBar? _bossHpBar;
        private readonly Label? _bossHpLabel;
        private readonly BossRule? _bossRule;
        public int FinalScore { get; private set; }
        public IReadOnlyList<int> Scores { get; private set; } = Array.Empty<int>();
        public Snake? Winner { get; private set; }

        /// <summary>Ván chơi chung (đánh boss): màn kết quả báo cả đội thắng/thua thay vì một người thắng.</summary>
        public bool IsCooperative => _engine.IsCooperative;
        private readonly bool _isWatchMode;
        private readonly double[] _speedLevels = { 0.5, 1.0, 2.0, 4.0, 8.0, 16.0 };
        private int _speedLevelIndex = 1;

        // Đầu ván chờ người chơi sẵn sàng rồi mới chạy, để không bị bất ngờ ngay tick đầu.
        // Người chơi bàn phím nhấn phím di chuyển của mình (một người thì Space cũng được); đủ hết thì ván bắt đầu.
        // Xem bot chơi thì không chờ.
        private readonly HashSet<PlayerKind> _readyPlayers = new();
        private bool _waitingToStart;

        public GameForm(GameSettings settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            InitializeComponent();

            _engine = new GameEngine(settings, new Random()) { GameOverDelayMs = BoardControl.DeathBlinkMs };
            _engine.SnakeDied += OnSnakeDied;
            _engine.FoodEaten += OnFoodEaten;
            _engine.GameOver += OnGameOver;

            _bossRule = _engine.Rules.OfType<BossRule>().FirstOrDefault();
            if (_bossRule is not null)
            {
                _bossRule.BossDamaged += OnBossDamaged;
                _bossRule.AttackStarted += OnBossAttackStarted;
                _bossRule.BossEnraged += OnBossEnraged;
            }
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

            // Sinh mồi, boss… ngay từ đầu để lúc chờ sẵn sàng người chơi đã thấy bàn chơi.
            _engine.Start();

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
            Shown += (_, _) => UpdateMusic(); // Nhạc ván bắt đầu ngay ở màn chờ sẵn sàng.
            _waitingToStart = !_isWatchMode;
            if (_waitingToStart)
                UpdateStartPrompt();
            else
                _timer.Start();

            // Dùng TableLayoutPanel chứa FlowLayoutPanel để căn giữa BossHP
            if (_bossRule != null )
            {
                var bossTitleLabel = new Label
                {
                    Text = "Boss HP",
                    AutoSize = true,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = _scoreLabel.Font,
                    Margin = new Padding(0, 8, 8, 0),
                };

                _bossHpLabel = new Label
                {
                    AutoSize = true,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Margin = new Padding(6, 8, 0, 0),
                };

                _bossHpBar = new ProgressBar
                {
                    Width = 260,
                    Height = 18,
                    Minimum = 0,
                    Maximum = _bossRule.MaxHealth,
                    Margin = new Padding(8, 8, 6, 0),
                };

                var bossFlowPanel = new FlowLayoutPanel
                {
                    AutoSize = true,
                    WrapContents = false,
                    Anchor = AnchorStyles.None,
                };
                bossFlowPanel.Controls.Add(bossTitleLabel);
                bossFlowPanel.Controls.Add(_bossHpBar);
                bossFlowPanel.Controls.Add(_bossHpLabel);

                var bossHud = new TableLayoutPanel
                {
                    Dock = DockStyle.Top,
                    Height = 38,
                    ColumnCount = 3,
                    RowCount = 1,
                };
                bossHud.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                bossHud.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
                bossHud.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                bossHud.Controls.Add(bossFlowPanel, 1, 0);

                Controls.Add(bossHud);

                // Boss đã có từ _engine.Start(): hiện đủ máu ngay lúc chờ sẵn sàng.
                UpdateScoreDisplay();
            }
        }

        private void OnFoodEaten(object? sender, FoodEatenEventArgs foodEatenEventArgs)
        {
            if (foodEatenEventArgs.Food.Type == FoodType.Normal)
            {
                GameAudio.PlaySound(GameSound.Eat);
                return;
            }

            GameAudio.PlaySound(GameSound.SpecialFood);
        }

        private void OnBossDamaged(object? sender, BossDamagedEventArgs bossDamagedEventArgs)
        {
            GameAudio.PlaySound(GameSound.BossHit);
        }

        private void OnBossAttackStarted(object? sender, BossAttackEventArgs bossAttackEventArgs)
        {
            GameAudio.PlaySound(GameSound.BossAttack);
        }

        private void OnBossEnraged(object? sender, BossDamagedEventArgs bossDamagedEventArgs)
        {
            GameAudio.PlaySound(GameSound.BossEnraged);
        }

        private void OnSnakeDied(object? sender, SnakeDiedEventArgs snakeDiedEventArgs)
        {
            GameAudio.PlaySound(GameSound.Death);
        }

        private void OnTimerTick(object? sender, EventArgs e)
        {
            if (_engine.State == GameState.GameOver)
            {
                return;
            }
            _engine.Tick();
            UpdateMusic();
            // Gọi UpdateScoreDisplay vì phần hiệu ứng có remainingTick giảm theo thời gian.
            // Không phải chỉ khi OnScoreChanged.
            UpdateScoreDisplay();
            _board.Invalidate();

            // Lỡ engine đổi interval thì đổi theo.
            ApplyTimerInterval();
        }

        /// <summary>
        /// Xử lí Input
        /// M: Bật/tắt âm thanh
        /// V: Hiện/ẩn đường đi bot
        /// P: Tạm dừng/tiếp tục
        /// ASWD, ARROW: Di chuyển
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="keyData"></param>
        /// <returns></returns>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Đang dừng sau khi hết ván: Esc, Enter hay Space để xem kết quả ngay, không phải chờ.
            if (_closeTimer is not null)
            {
                if ((keyData & Keys.KeyCode) is Keys.Escape or Keys.Enter or Keys.Space)
                {
                    CloseWithResult();
                }

                return true;
            }

            if (_waitingToStart && HandleStartKey(keyData & Keys.KeyCode))
            {
                return true;
            }

            switch (keyData & Keys.KeyCode)
            {
                case Keys.M:
                    GameAudio.Enabled = !GameAudio.Enabled;
                    return true;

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

                        UpdateMusic();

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

            // Đang tạm dừng thì bỏ qua phím di chuyển, để chơi tiếp rắn không tự rẽ theo các phím bấm lúc dừng.
            if (_engine.State == GameState.Paused
                && (keyData & Keys.KeyCode) is Keys.Up or Keys.Down or Keys.Left or Keys.Right
                    or Keys.W or Keys.A or Keys.S or Keys.D)
            {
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

        /// <summary>
        /// Phím bấm lúc đang chờ bắt đầu. Phím di chuyển đánh dấu người chơi đó sẵn sàng rồi đi tiếp xuống xử lí bình
        /// thường (để hướng vừa bấm thành hướng đi đầu tiên). Trả về true nếu phím đã được xử lí xong ở đây.
        /// </summary>
        private bool HandleStartKey(Keys key)
        {
            PlayerKind? owner = key switch
            {
                Keys.Up or Keys.Down or Keys.Left or Keys.Right => PlayerKind.Arrows,
                Keys.W or Keys.A or Keys.S or Keys.D => PlayerKind.Wasd,
                _ => null,
            };

            if (key == Keys.Space && _controllers.Count == 1)
            {
                _readyPlayers.UnionWith(_controllers.Keys);
            }
            else if (owner is PlayerKind kind && _controllers.ContainsKey(kind))
            {
                _readyPlayers.Add(kind);
            }
            else if (owner is not null && _controllers.Count == 1)
            {
                // Một người chơi mà bấm nhầm bộ phím kia: vẫn tính là sẵn sàng.
                _readyPlayers.UnionWith(_controllers.Keys);
            }
            else
            {
                // Chưa bắt đầu thì chưa tạm dừng được; các phím khác (M, V, Esc) vẫn chạy như thường.
                return key == Keys.P || key == Keys.Space;
            }

            if (_readyPlayers.Count >= _controllers.Count)
            {
                _waitingToStart = false;
                _board.OverlayTitle = null;
                _board.OverlayDetail = null;
                _timer.Start();
            }
            else
            {
                UpdateStartPrompt();
            }

            _board.Invalidate();
            return false;
        }

        // Chữ trên bàn lúc chờ: một người thì "Nhấn Space", nhiều người thì đếm số người đã sẵn sàng.
        private void UpdateStartPrompt()
        {
            if (_controllers.Count <= 1)
            {
                _board.OverlayTitle = "NHẤN SPACE ĐỂ BẮT ĐẦU";
                _board.OverlayDetail = "hoặc nhấn phím di chuyển";
                return;
            }

            _board.OverlayTitle = $"SẴN SÀNG {_readyPlayers.Count}/{_controllers.Count}";
            _board.OverlayDetail = string.Join("   ", _controllers.Keys.Select(kind =>
                (kind == PlayerKind.Wasd ? "WASD" : "Mũi tên") + (_readyPlayers.Contains(kind) ? ": sẵn sàng" : ": nhấn phím di chuyển")));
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

            if (_bossHpBar != null && _bossHpLabel != null)
            {
                var boss = _bossRule?.Boss;
                int maxHealth = _bossHpBar.Maximum;
                int health = boss?.Health ?? 0;

                _bossHpBar.Value = Math.Clamp(health, _bossHpBar.Minimum, maxHealth);
                _bossHpLabel.Text = (boss == null)
                    ? $"-- / {maxHealth}"
                    : $"{health} / {boss.MaxHealth}";
            }

        }

        // 
        private void OnGameOver(object? sender, GameOverEventArgs e)
        {
            BossDefeated = _bossRule?.Boss?.IsDefeated ?? false;
            _playerWon = BossDefeated || e.Winner?.Controller is KeyboardController;

            if (_playerWon)
            {
                GameAudio.PlaySound(GameSound.Win);
            }

            Winner = e.Winner;
            Scores = _engine.Snakes.Select(s => s.Score).ToList();
            FinalScore = _engine.Snakes.Sum(snake => snake.Score);
            _timer.Stop();
            UpdateMusic();
            UpdateScoreDisplay();
            ShowEndOverlay(e.Winner);
            _board.Invalidate();

            _closeTimer = new System.Windows.Forms.Timer { Interval = BossDefeated ? BossDefeatedDelayMs : GameOverDelayMs };
            _closeTimer.Tick += (_, _) => CloseWithResult();
            _closeTimer.Start();
        }

        // Nhạc theo ván: tạm dừng thì dừng tại chỗ; rắn chết đã chốt kết quả (đang nhấp nháy) hay hết ván thì tắt.
        private void UpdateMusic()
        {
            var track = GameMusic.ForGame(_engine.State, _engine.IsEnding || _closeTimer is not null,
                _bossRule is not null, _bossRule?.Boss?.IsEnraged ?? false);
            GameMusic.Play(track, paused: _engine.State == GameState.Paused);
        }

        // Chữ đè lên bàn lúc chờ màn kết quả: hạ boss thì vàng, còn lại "GAME OVER" đỏ; nhiều rắn thì ghi rắn nào thắng.
        private void ShowEndOverlay(Snake? winner)
        {
            if (BossDefeated)
            {
                _board.OverlayTitle = "HẠ ĐƯỢC BOSS!";
                _board.OverlayColor = RetroTheme.Yellow;
            }
            else
            {
                _board.OverlayTitle = "GAME OVER";
                _board.OverlayColor = RetroTheme.Red;
            }

            // Ván chơi chung (đánh boss) không có ai thắng riêng, kể cả người bắn viên cuối.
            _board.OverlayDetail = winner is not null && _engine.Snakes.Count > 1 && !_engine.IsCooperative
                ? $"Rắn {winner.Id + 1} thắng      Enter để xem kết quả"
                : "Enter để xem kết quả";
        }

        // Đóng form, báo về menu là ván kết thúc bình thường để hiện màn kết quả.
        private void CloseWithResult()
        {
            _closeTimer?.Stop();

            // Âm thua phát lúc rời bàn chơi chứ không phát ngay khi hết ván, để không cắt tiếng rắn chết.
            // Đặt ở đây thì bấm Esc, Enter, Space bỏ qua lúc chờ vẫn có âm thua.
            if (!_playerWon)
            {
                GameAudio.PlaySound(GameSound.Lose);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timer.Stop();
            _timer.Dispose();
            _closeTimer?.Dispose();
            _scoreLabel.Font.Dispose();
            GameMusic.StopGameMusic();

            _engine.ScoreChanged -= OnScoreChanged;
            _engine.FoodEaten -= OnFoodEaten;
            _engine.GameOver -= OnGameOver;
            _engine.SnakeDied -= OnSnakeDied;

            if (_bossRule is not null)
            {
                _bossRule.BossDamaged -= OnBossDamaged;
                _bossRule.AttackStarted -= OnBossAttackStarted;
                _bossRule.BossEnraged -= OnBossEnraged;
            }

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
