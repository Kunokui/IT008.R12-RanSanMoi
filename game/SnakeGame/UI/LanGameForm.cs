using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Network;

namespace SnakeGame.UI;

/// <summary>
/// Một ván chơi qua LAN, dùng cho cả hai máy. Vẽ bằng <see cref="BoardControl"/> của <c>GameForm</c>, không có cách vẽ thứ hai.
/// </summary>
/// <remarks>
/// <para><b>Máy chủ</b>: chạy <see cref="GameEngine"/> duy nhất của ván. Rắn 0 là người ngồi ở máy chủ (mũi tên hoặc WASD),
/// rắn 1 lấy hướng từ <see cref="LanHostSession.GuestInput"/>. Mỗi tick gửi <see cref="GameSnapshot"/> cho máy khách.</para>
/// <para><b>Máy khách</b>: engine chỉ để vẽ, không bao giờ gọi Tick, chỉ áp snapshot mới nhất nhận được.
/// Phím bấm gửi thẳng lên máy chủ.</para>
/// <para>Form này không đọc socket: sảnh LAN gọi <see cref="LanSession.Poll"/> trong Timer của nó, form chỉ đọc kết quả.
/// Mất kết nối thì đóng với <see cref="DialogResult.Abort"/>, sảnh hiện lý do rồi về menu.</para>
/// Kết quả: <see cref="DialogResult.OK"/> là hết ván (đọc <see cref="Scores"/>, <see cref="WinnerId"/>),
/// <see cref="DialogResult.Cancel"/> là người chơi bấm Esc.
/// </remarks>
public sealed class LanGameForm : RetroForm
{
    /// <summary>
    /// Đếm ngược trước mỗi ván. Hai máy cùng thấy mà không cần thêm thông điệp mạng: máy chủ gửi bàn ván mới
    /// ngay khi mở form rồi đếm; máy khách mở form ngay khi nhận bàn đó rồi cũng đếm. Lệch nhau chỉ khoảng nửa ping.
    /// </summary>
    public const int CountdownMs = 3000;

    // Đang đếm ngược: số 3, 2, 1 hiện bằng chữ phủ bàn của BoardControl (cùng kiểu chữ với màn chờ của ván thường).
    private bool _counting;
    private long _startAtMs;
    private readonly GameEngine _engine;
    private readonly BoardControl _board;
    private readonly Label _hud;
    private readonly System.Windows.Forms.Timer _timer;

    // Rắn chết thì ván vẫn chạy thêm BoardControl.DeathBlinkMs cho rắn chết nhấp nháy (GameEngine.GameOverDelayMs của
    // máy chủ), hết ván thì hiện chữ "BẠN THẮNG!" / "GAME OVER" một lúc rồi mới đóng form, như ván thường.
    private const int GameOverDelayMs = 1500;
    private System.Windows.Forms.Timer? _closeTimer;

    // Máy khách không có sự kiện của engine: so snapshot vừa vẽ với snapshot trước để biết lúc nào phát tiếng.
    private GameSnapshot? _lastShown;
    private bool _iWon;
    private readonly LanHostSession? _host;
    private readonly LanClientSession? _client;
    private readonly KeyboardController? _hostKeys;
    private readonly int _myId;

    /// <summary>Máy chủ: tạo ván mới với 2 rắn theo <paramref name="settings"/>.</summary>
    public LanGameForm(LanHostSession host, GameSettings settings)
        : this()
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(settings);
        _host = host;
        _myId = 0;
        Text = $"Rắn săn mồi – LAN (chủ phòng, khách: {host.GuestName})";

        _engine = new GameEngine(settings, new Random()) { GameOverDelayMs = BoardControl.DeathBlinkMs };
        _hostKeys = new KeyboardController();
        _engine.AddSnake(_hostKeys);
        _engine.AddSnake(host.StartRound());
        _engine.GameOver += OnHostGameOver;
        _engine.FoodEaten += OnHostFoodEaten;
        _engine.SnakeDied += OnHostSnakeDied;
        if (HostBossRule is { } bossRule)
        {
            bossRule.BossDamaged += OnHostBossDamaged;
            bossRule.AttackStarted += OnHostBossAttack;
            bossRule.BossEnraged += OnHostBossEnraged;
        }
        _engine.Start();
        host.SendState(_engine.CreateSnapshot()); // Khách thấy bàn ngay, không phải chờ tick đầu.

        _board = new BoardControl(_engine);
        _hud = CreateHud();
        _timer = new System.Windows.Forms.Timer { Interval = _engine.Interval };
        _timer.Tick += OnHostTick;
        AddControls();
    }

    /// <summary>Máy khách: dựng bàn từ snapshot đầu tiên của ván.</summary>
    /// <exception cref="ArgumentException">Snapshot khác phiên bản.</exception>
    public LanGameForm(LanClientSession client, GameSnapshot first)
        : this()
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(first);
        _client = client;
        _myId = client.PlayerId;
        Text = "Rắn săn mồi – LAN (khách)";

        _engine = LanClientSession.CreateViewEngine(first);
        _lastShown = first;
        _board = new BoardControl(_engine);
        _hud = CreateHud();
        _timer = new System.Windows.Forms.Timer { Interval = 10 };
        _timer.Tick += OnClientTick;
        AddControls();
    }

    private LanGameForm()
    {
        _engine = null!;
        _board = null!;
        _hud = null!;
        _timer = null!;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(900, 640);
        MinimumSize = new Size(480, 400);
        KeyPreview = true;
        GameAudio.Preload(); // nạp sẵn file âm thanh, tiếng đầu tiên trong ván không làm khựng
    }

    /// <summary>Điểm từng rắn khi hết ván, theo thứ tự rắn.</summary>
    public IReadOnlyList<int> Scores { get; private set; } = Array.Empty<int>();

    /// <summary>Rắn thắng khi hết ván, null là hoà.</summary>
    public int? WinnerId { get; private set; }

    /// <summary>Ván đánh boss: hết ván vì boss hết máu.</summary>
    public bool BossDefeated { get; private set; }

    /// <summary>Ván chơi chung (đánh boss): hai máy cùng thắng hoặc cùng thua, không tính ai thắng riêng.</summary>
    public bool IsCooperative => _engine.IsCooperative;

    // Máy chủ: BossRule có từ GameSettings. Máy khách: ApplySnapshot tự thêm khi snapshot có boss.
    private BossRule? HostBossRule => _engine.Rules.OfType<BossRule>().FirstOrDefault();

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        _startAtMs = Environment.TickCount64 + CountdownMs;
        UpdateCountdown(Environment.TickCount64);
        UpdateHud();
        UpdateMusic(); // Nhạc bắt đầu ngay lúc đếm ngược.
        _timer.Start();
    }

    /// <summary>
    /// Nhạc theo ván như <c>GameForm</c>, ở cả hai máy: máy khách lấy trạng thái, máu boss từ snapshot đã áp vào engine.
    /// Rắn của máy này chết (chỉ còn xem đối thủ) hoặc đã chốt kết quả thì tắt; chủ phòng tạm dừng thì hai máy cùng dừng.
    /// </summary>
    private void UpdateMusic()
    {
        bool myDead = _engine.Snakes.FirstOrDefault(s => s.Id == _myId) is { IsAlive: false };
        var track = GameMusic.ForGame(_engine.State, myDead || _engine.IsEnding || _closeTimer is not null,
            HostBossRule is not null, HostBossRule?.Boss?.IsEnraged ?? false);
        GameMusic.Play(track, paused: _engine.State == GameState.Paused);
    }

    /// <summary>Hiện số giây còn lại trước khi vào ván. Trả về true nếu vẫn đang đếm.</summary>
    private bool UpdateCountdown(long nowMs)
    {
        long remaining = _startAtMs - nowMs;
        if (remaining <= 0)
        {
            if (_counting)
            {
                _counting = false;
                _board.OverlayTitle = null;
                _board.OverlayDetail = null;
                _board.Invalidate();
            }

            return false;
        }

        string text = ((remaining + 999) / 1000).ToString(); // 3, 2, 1
        if (!_counting || _board.OverlayTitle != text)
        {
            _counting = true;
            _board.OverlayTitle = text;
            _board.OverlayDetail = $"Bạn là rắn {_myId + 1}";
            _board.OverlayColor = RetroTheme.Green;
            _board.Invalidate();
        }

        return true;
    }

    private Label CreateHud() => new()
    {
        Dock = DockStyle.Top,
        Height = 36,
        TextAlign = ContentAlignment.MiddleCenter,
        Font = new Font(Font, FontStyle.Bold),
    };

    private void AddControls()
    {
        Controls.Add(_board);
        Controls.Add(_hud);
    }

    // ---------------- Máy chủ ----------------

    private void OnHostTick(object? sender, EventArgs e)
    {
        var host = _host!;
        long now = Environment.TickCount64;
        host.Poll(now); // Lấy phím mới nhất của khách ngay trước tick.
        if (!host.IsConnected)
        {
            CloseWith(DialogResult.Abort);
            return;
        }

        if (UpdateCountdown(now))
        {
            return; // Chưa hết đếm ngược: rắn đứng yên. Poll ở trên vẫn chạy nên Ping và mất kết nối vẫn được xử lý.
        }

        _engine.Tick(); // Đang tạm dừng thì engine tự bỏ qua.
        UpdateMusic();
        if (_engine.State != GameState.GameOver)
        {
            // Hết ván thì OnHostGameOver đã gửi gói cuối và kết quả.
            host.SendState(_engine.CreateSnapshot());
            _timer.Interval = _engine.Interval;
        }

        UpdateHud();
        _board.Invalidate();
    }

    private void OnHostGameOver(object? sender, GameOverEventArgs e)
    {
        _timer.Stop();
        Scores = _engine.Snakes.Select(s => s.Score).ToList();
        WinnerId = e.Winner?.Id;
        _host!.SendState(_engine.CreateSnapshot());
        _host.SendResult(WinnerId);
        CloseAfterDelay(); // Timer chỉ chạy sau khi engine xong Tick hiện tại.
    }

    // Máy chủ có engine thật nên phát tiếng theo sự kiện, như GameForm.
    private void OnHostFoodEaten(object? sender, FoodEatenEventArgs e) =>
        GameAudio.PlaySound(e.Food.Type == FoodType.Normal ? GameSound.Eat : GameSound.SpecialFood);

    private void OnHostSnakeDied(object? sender, SnakeDiedEventArgs e) => GameAudio.PlaySound(GameSound.Death);

    private void OnHostBossDamaged(object? sender, BossDamagedEventArgs e) => GameAudio.PlaySound(GameSound.BossHit);

    private void OnHostBossAttack(object? sender, BossAttackEventArgs e) => GameAudio.PlaySound(GameSound.BossAttack);

    private void OnHostBossEnraged(object? sender, BossDamagedEventArgs e) => GameAudio.PlaySound(GameSound.BossEnraged);

    // ---------------- Máy khách ----------------

    private void OnClientTick(object? sender, EventArgs e)
    {
        var client = _client!;
        long now = Environment.TickCount64;

        // Đọc mạng ngay tại đây thay vì chờ Timer của sảnh, bớt một nhịp trễ.
        client.Poll(now);
        UpdateCountdown(now); // Máy khách chỉ hiện số; rắn tự đứng yên vì máy chủ chưa tick.

        // Phát đều nhịp từ bộ đệm, không vẽ ngay gói mới nhất (xem SnapshotBuffer).
        if (client.Buffer.Next(now) is { } snapshot && client.TryApply(_engine, snapshot))
        {
            PlayClientSounds(snapshot);
            UpdateMusic();
            UpdateHud();
            _board.Invalidate();
        }

        if (!client.IsConnected)
        {
            CloseWith(DialogResult.Abort);
            return;
        }

        if (client.TryTakeResult(out int? winner))
        {
            if (client.Buffer.TakeLast() is { } last && client.TryApply(_engine, last))
            {
                PlayClientSounds(last);
                _board.Invalidate();
            }

            Scores = _engine.Snakes.Select(s => s.Score).ToList();
            WinnerId = winner;
            UpdateHud();
            CloseAfterDelay();
        }
    }

    private void PlayClientSounds(GameSnapshot snapshot)
    {
        if (_lastShown is not null)
        {
            foreach (GameSound sound in SoundsBetween(_lastShown, snapshot))
            {
                GameAudio.PlaySound(sound);
            }
        }

        _lastShown = snapshot;
    }

    /// <summary>
    /// Tiếng cần phát khi máy khách chuyển từ <paramref name="before"/> sang <paramref name="after"/>: có rắn vừa chết
    /// thì tiếng chết; có rắn vừa ăn thì tiếng ăn (mồi đặc biệt thì tiếng mồi đặc biệt); boss mất máu, bắt đầu đánh,
    /// vừa nổi giận thì tiếng tương ứng như <c>GameForm</c>. Mỗi loại tối đa một lần.
    /// </summary>
    /// <remarks>
    /// Rắn ăn mồi nào thì xem mồi của <paramref name="before"/> nằm đúng ô đầu rắn trong <paramref name="after"/>.
    /// Bộ đệm có thể bỏ qua vài snapshot khi bắt kịp, khi đó đầu rắn đã đi qua ô mồi: điểm vẫn tăng nên vẫn phát
    /// tiếng ăn thường.
    /// </remarks>
    internal static IReadOnlyList<GameSound> SoundsBetween(GameSnapshot before, GameSnapshot after)
    {
        var sounds = new List<GameSound>();
        var oldSnakes = before.Snakes.ToDictionary(s => s.Id);
        bool ate = false;
        bool special = false;
        bool died = false;

        foreach (SnakeSnapshot snake in after.Snakes)
        {
            if (!oldSnakes.TryGetValue(snake.Id, out SnakeSnapshot? old))
            {
                continue;
            }

            if (old.IsAlive && !snake.IsAlive)
            {
                died = true;
            }

            if (snake.Score > old.Score && snake.Body.Count > 0)
            {
                ate = true;
                FoodSnapshot? food = before.Foods.FirstOrDefault(f => f.Position == snake.Body[0]);
                if (food is not null && food.Type != FoodType.Normal)
                {
                    special = true;
                }
            }
        }

        if (died)
        {
            sounds.Add(GameSound.Death);
        }

        if (ate)
        {
            sounds.Add(special ? GameSound.SpecialFood : GameSound.Eat);
        }

        if (before.Boss is { } oldBoss && after.Boss is { } boss)
        {
            // Đạn chỉ biến mất khi trúng boss. Boss nổi giận thì một viên có thể chưa đủ trừ 1 máu (BossRule cộng dồn
            // nửa sát thương), nên số đạn giảm cũng tính là trúng.
            if (boss.Health < oldBoss.Health || (boss.Health > 0 && boss.Bullets.Count < oldBoss.Bullets.Count))
            {
                sounds.Add(GameSound.BossHit);
            }

            // Nổi giận khi còn dưới nửa máu (Boss.IsEnraged).
            bool wasEnraged = oldBoss.Health > 0 && oldBoss.Health * 2 < oldBoss.MaxHealth;
            bool isEnraged = boss.Health > 0 && boss.Health * 2 < boss.MaxHealth;
            if (isEnraged && !wasEnraged)
            {
                sounds.Add(GameSound.BossEnraged);
            }

            if (boss.Phase == BossPhase.Attacking && oldBoss.Phase != BossPhase.Attacking)
            {
                sounds.Add(GameSound.BossAttack);
            }
        }

        return sounds;
    }

    // ---------------- Dùng chung ----------------

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        Keys key = keyData & Keys.KeyCode;
        if (_closeTimer is not null)
        {
            // Đang dừng sau khi hết ván: Esc, Enter hay Space để xem kết quả ngay.
            if (key is Keys.Escape or Keys.Enter or Keys.Space)
            {
                CloseWith(DialogResult.OK);
            }

            return true;
        }

        if (key == Keys.Escape)
        {
            CloseWith(DialogResult.Cancel);
            return true;
        }

        if (key == Keys.M)
        {
            GameAudio.Enabled = !GameAudio.Enabled; // Mỗi máy tự tắt tiếng của mình, lựa chọn được nhớ (UserSettings).
            return true;
        }

        if (key == Keys.P && _host is not null && _engine.State != GameState.GameOver && !_counting)
        {
            // Chỉ chủ phòng tạm dừng được; máy khách thấy chữ TẠM DỪNG qua snapshot.
            _engine.TogglePause();
            _host.SendState(_engine.CreateSnapshot());
            UpdateMusic();
            _board.Invalidate();
            return true;
        }

        // Máy nào cũng chỉ có một người, nên cả mũi tên lẫn WASD đều điều khiển rắn của mình.
        Direction? direction = key switch
        {
            Keys.Up or Keys.W => Direction.Up,
            Keys.Down or Keys.S => Direction.Down,
            Keys.Left or Keys.A => Direction.Left,
            Keys.Right or Keys.D => Direction.Right,
            _ => null,
        };
        if (direction is Direction d)
        {
            // Đang tạm dừng thì bỏ qua phím di chuyển, như ván thường.
            if (_engine.State == GameState.Paused)
            {
                return true;
            }

            if (_hostKeys is not null)
            {
                _hostKeys.Enqueue(d);
            }
            else
            {
                _client?.SendInput(d);
            }

            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void UpdateHud()
    {
        LanSession session = (LanSession?)_host ?? _client!;
        string ping = session.PingMs is long ms ? $"{ms} ms" : "…";
        var parts = _engine.Snakes.Select(snake =>
        {
            string who = snake.Id == _myId ? "bạn" : "đối thủ";
            string text = $"Rắn {snake.Id + 1} ({who}): {snake.Score}";
            var effects = snake.Effects
                .Select(effect => effect is ShieldEffect
                    ? effect.Ten
                    : $"{effect.Ten} {Math.Max(0, effect.RemainingTicks) * _engine.Interval / 1000.0:0.0}s")
                .ToList();
            return effects.Count == 0 ? text : $"{text} [{string.Join(", ", effects)}]";
        });
        string buffer = _client is null ? string.Empty : $", đệm {_client.Buffer.Target}";
        string boss = HostBossRule?.Boss is { } b ? $"    |    BOSS {Math.Max(0, b.Health)}/{b.MaxHealth}" : string.Empty;
        _hud.Text = $"{string.Join("    ", parts)}{boss}    |    ping {ping}{buffer}";
    }

    // Hết ván: dừng vòng chơi, hiện chữ hết ván, chờ GameOverDelayMs rồi đóng với kết quả OK (máy chủ đã gửi kết
    // quả cho khách).
    private void CloseAfterDelay()
    {
        _timer.Stop();
        if (_closeTimer is not null)
        {
            return;
        }

        ShowEndOverlay();
        _board.Invalidate();

        _closeTimer = new System.Windows.Forms.Timer { Interval = GameOverDelayMs };
        UpdateMusic();
        _closeTimer.Tick += (_, _) => CloseWith(DialogResult.OK);
        _closeTimer.Start();
    }

    // Mình thắng: "BẠN THẮNG!" vàng và tiếng thắng ngay. Thua hoặc hoà: "GAME OVER" đỏ, tiếng thua phát lúc rời bàn
    // (CloseWith) để không cắt tiếng rắn chết, như GameForm.
    private void ShowEndOverlay()
    {
        BossDefeated = HostBossRule?.Boss?.IsDefeated ?? false;
        if (IsCooperative)
        {
            // Đánh boss chơi chung: hai máy cùng hạ được boss hoặc cùng thua.
            _iWon = BossDefeated;
            _board.OverlayTitle = BossDefeated ? "HẠ ĐƯỢC BOSS!" : "GAME OVER";
            _board.OverlayColor = BossDefeated ? RetroTheme.Yellow : RetroTheme.Red;
            _board.OverlayDetail = "Enter để xem kết quả";
            if (_iWon)
            {
                GameAudio.PlaySound(GameSound.Win);
            }

            return;
        }

        _iWon = WinnerId == _myId;
        if (_iWon)
        {
            _board.OverlayTitle = "BẠN THẮNG!";
            _board.OverlayColor = RetroTheme.Yellow;
            GameAudio.PlaySound(GameSound.Win);
        }
        else
        {
            _board.OverlayTitle = "GAME OVER";
            _board.OverlayColor = RetroTheme.Red;
        }

        _board.OverlayDetail = WinnerId is int winner
            ? $"Rắn {winner + 1} thắng      Enter để xem kết quả"
            : "Hoà      Enter để xem kết quả";
    }

    private void CloseWith(DialogResult result)
    {
        if (IsDisposed || !Visible)
        {
            return;
        }

        if (result == DialogResult.OK && !_iWon)
        {
            GameAudio.PlaySound(GameSound.Lose);
        }

        _timer.Stop();
        _closeTimer?.Stop();
        DialogResult = result;
        Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();
        _closeTimer?.Dispose();
        _hud.Font.Dispose();
        GameMusic.StopGameMusic();
        if (_host is not null)
        {
            _engine.GameOver -= OnHostGameOver;
            _engine.FoodEaten -= OnHostFoodEaten;
            _engine.SnakeDied -= OnHostSnakeDied;
            if (HostBossRule is { } bossRule)
            {
                bossRule.BossDamaged -= OnHostBossDamaged;
                bossRule.AttackStarted -= OnHostBossAttack;
                bossRule.BossEnraged -= OnHostBossEnraged;
            }
        }

        base.OnFormClosed(e);
    }
}
