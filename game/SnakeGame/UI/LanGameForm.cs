using SnakeGame.Core;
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
public sealed class LanGameForm : Form
{
    private readonly GameEngine _engine;
    private readonly BoardControl _board;
    private readonly Label _hud;
    private readonly System.Windows.Forms.Timer _timer;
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

        _engine = new GameEngine(settings, new Random());
        _hostKeys = new KeyboardController();
        _engine.AddSnake(_hostKeys);
        _engine.AddSnake(host.StartRound());
        _engine.GameOver += OnHostGameOver;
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
    }

    /// <summary>Điểm từng rắn khi hết ván, theo thứ tự rắn.</summary>
    public IReadOnlyList<int> Scores { get; private set; } = Array.Empty<int>();

    /// <summary>Rắn thắng khi hết ván, null là hoà.</summary>
    public int? WinnerId { get; private set; }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        UpdateHud();
        _timer.Start();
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
        host.Poll(Environment.TickCount64); // Lấy phím mới nhất của khách ngay trước tick.
        if (!host.IsConnected)
        {
            CloseWith(DialogResult.Abort);
            return;
        }

        _engine.Tick(); // Đang tạm dừng thì engine tự bỏ qua.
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
        _board.Invalidate();
        BeginInvoke(() => CloseWith(DialogResult.OK)); // Đóng sau khi engine chạy xong Tick hiện tại.
    }

    // ---------------- Máy khách ----------------

    private void OnClientTick(object? sender, EventArgs e)
    {
        var client = _client!;
        long now = Environment.TickCount64;

        // Đọc mạng ngay tại đây thay vì chờ Timer của sảnh, bớt một nhịp trễ.
        client.Poll(now);

        // Phát đều nhịp từ bộ đệm, không vẽ ngay gói mới nhất (xem SnapshotBuffer).
        if (client.Buffer.Next(now) is { } snapshot && client.TryApply(_engine, snapshot))
        {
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
                _board.Invalidate();
            }

            Scores = _engine.Snakes.Select(s => s.Score).ToList();
            WinnerId = winner;
            CloseWith(DialogResult.OK);
        }
    }

    // ---------------- Dùng chung ----------------

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        Keys key = keyData & Keys.KeyCode;
        if (key == Keys.Escape)
        {
            CloseWith(DialogResult.Cancel);
            return true;
        }

        if (key == Keys.P && _host is not null && _engine.State != GameState.GameOver)
        {
            // Chỉ chủ phòng tạm dừng được; máy khách thấy chữ TẠM DỪNG qua snapshot.
            _engine.TogglePause();
            _host.SendState(_engine.CreateSnapshot());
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
        _hud.Text = $"{string.Join("    ", parts)}    |    ping {ping}{buffer}";
    }

    private void CloseWith(DialogResult result)
    {
        if (IsDisposed || !Visible)
        {
            return;
        }

        _timer.Stop();
        DialogResult = result;
        Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();
        _hud.Font.Dispose();
        if (_host is not null)
        {
            _engine.GameOver -= OnHostGameOver;
        }

        base.OnFormClosed(e);
    }
}
