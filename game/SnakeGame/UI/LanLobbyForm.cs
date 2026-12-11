using System.Net.Sockets;
using SnakeGame.Core;
using SnakeGame.Core.Modes;
using SnakeGame.Network;

namespace SnakeGame.UI;

/// <summary>
/// Sảnh LAN: <b>Tạo phòng</b> (hiện IP kèm tên card mạng, chờ người vào) hoặc <b>Vào phòng</b> (nhập IP máy chủ).
/// Sảnh giữ kết nối suốt các ván, mở <see cref="LanGameForm"/> cho từng ván và màn kết quả sau mỗi ván.
/// </summary>
/// <remarks>
/// Luồng mạng theo producer–consumer: luồng nền của <see cref="LineConnection"/> đọc socket và xếp hàng đợi;
/// Timer của form này (luồng giao diện) gọi <see cref="LanSession.Poll"/> để lấy ra. Không luồng nền nào chạm vào control.
/// Timer vẫn chạy khi form ván chơi hoặc màn kết quả đang mở, nên Ping và phát hiện mất kết nối không bị ngừng.
/// Mất kết nối thì thông báo lý do rồi đóng sảnh, về menu chính.
/// </remarks>
public sealed class LanLobbyForm : RetroForm
{
    private static readonly string FirewallHint =
        "Nếu máy khách không vào được: lần đầu tạo phòng, Windows Firewall sẽ hỏi, hãy bấm Allow. " +
        "Wi-Fi trường thường bị Windows xếp là mạng Public và chặn các máy nối thẳng với nhau, " +
        "nên dùng điểm phát Wi-Fi điện thoại (chọn mạng Private) hoặc Radmin VPN (nhập IP 26.x).";

    private static readonly string[] MapNames = ["Nhỏ (15 × 10)", "Vừa (26 × 17)", "Lớn (35 × 24)"];
    private static readonly string[] SpeedNames = ["Chậm", "Bình thường", "Nhanh"];

    // Lựa chọn của chủ phòng, chọn bằng màn chọn chế độ như chơi đơn (ModeSelectForm). Mỗi ván tạo GameSettings mới.
    private IReadOnlyList<GameMode> _modes = [GameMode.Classic];
    private MapSize _map = MapSize.Medium;
    private GameSpeed _speed = GameSpeed.Normal;
    private int _foodCount = 1;

    private readonly Label _lblModes = new() { Name = "lanModeSummary", AutoSize = true };
    private readonly Button _btnModes = new() { Name = "lanModeButton", Text = "Chọn chế độ", AutoSize = true };
    private readonly NumericUpDown _numHostPort = NewPort();
    private readonly Button _btnHost = new() { Text = "Tạo phòng", AutoSize = true };
    private readonly TextBox _txtAddresses = new()
    {
        Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Height = 110, Dock = DockStyle.Fill,
    };

    private readonly TextBox _txtJoinIp = new() { Width = 180, PlaceholderText = "ví dụ 192.168.1.5" };
    private readonly NumericUpDown _numJoinPort = NewPort();
    private readonly Button _btnJoin = new() { Text = "Vào phòng", AutoSize = true };

    private readonly Label _lblStatus = new()
    {
        Dock = DockStyle.Fill, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft,
    };

    private readonly Button _btnBack = new() { Text = "Về menu", AutoSize = true };
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 15 };

    private LanHost? _listener;
    private LanHostSession? _host;
    private LanClientSession? _client;
    private bool _inRound;
    private bool _hostWantsRound;
    private bool _connecting;
    private int _roundsPlayed;

    public LanLobbyForm()
    {
        Text = "Rắn săn mồi – Chơi LAN";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10F);
        ClientSize = new Size(620, 560);

        UpdateModeSummary();

        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1 };
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.Controls.Add(BuildHostGroup(), 0, 0);
        root.Controls.Add(BuildJoinGroup(), 0, 1);
        root.Controls.Add(_lblStatus, 0, 2);
        var bottom = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, AutoSize = true };
        bottom.Controls.Add(_btnBack);
        root.Controls.Add(bottom, 0, 3);
        Controls.Add(root);

        _btnModes.Click += OnModesClick;
        _btnHost.Click += OnHostClick;
        _btnJoin.Click += OnJoinClick;
        _btnBack.Click += (_, _) => Close();
        _txtJoinIp.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                _btnJoin.PerformClick();
            }
        };
        _timer.Tick += OnTimerTick;
        _timer.Start();

        SetStatus("Một máy bấm Tạo phòng, máy kia nhập IP rồi bấm Vào phòng.");
    }

    private Control BuildHostGroup()
    {
        var group = new GroupBox { Text = "Tạo phòng (máy này chạy ván và là rắn 1)", Dock = DockStyle.Fill };
        var table = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddRow(table, "Chế độ", _lblModes);
        AddRow(table, string.Empty, _btnModes);
        AddRow(table, "Cổng", _numHostPort);
        AddRow(table, string.Empty, _btnHost);
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        table.Controls.Add(_txtAddresses, 0, table.RowCount);
        table.SetColumnSpan(_txtAddresses, 2);
        table.RowCount++;
        group.Controls.Add(table);
        ShowAddressesHelp();
        return group;
    }

    private Control BuildJoinGroup()
    {
        var group = new GroupBox { Text = "Vào phòng (máy này là rắn 2)", Dock = DockStyle.Top, AutoSize = true };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        flow.Controls.Add(new Label { Text = "IP máy chủ", AutoSize = true, Margin = new Padding(3, 8, 3, 3) });
        flow.Controls.Add(_txtJoinIp);
        flow.Controls.Add(new Label { Text = "Cổng", AutoSize = true, Margin = new Padding(12, 8, 3, 3) });
        flow.Controls.Add(_numJoinPort);
        flow.Controls.Add(_btnJoin);
        group.Controls.Add(flow);
        return group;
    }

    // ---------------- Tạo phòng ----------------

    // Mở màn chọn chế độ của chơi đơn (đủ mọi chế độ, cỡ bàn, tốc độ, số mồi), chọn sẵn lựa chọn hiện tại.
    private void OnModesClick(object? sender, EventArgs e)
    {
        using var form = new ModeSelectForm { ConfirmText = "CHỌN" };
        form.Preselect(_modes.ToList(), _map, _speed, _foodCount);
        if (form.ShowDialog(this) != DialogResult.OK || form.Settings is not GameSettings settings)
        {
            return;
        }

        _modes = form.SelectedModes;
        _map = settings.Map;
        _speed = settings.Speed;
        _foodCount = settings.FoodCount;
        UpdateModeSummary();
    }

    private void UpdateModeSummary() =>
        _lblModes.Text = $"{ModeCatalog.Describe(_modes.ToList())}{Environment.NewLine}" +
            $"Bàn {MapNames[(int)_map]}, {SpeedNames[(int)_speed].ToLowerInvariant()}, {_foodCount} mồi";

    private void OnHostClick(object? sender, EventArgs e)
    {
        if (_listener is not null || _host is not null)
        {
            ResetToIdle("Đã huỷ phòng.");
            return;
        }

        try
        {
            _listener = LanHost.Start((int)_numHostPort.Value);
        }
        catch (SocketException ex)
        {
            SetStatus($"Không mở được cổng {_numHostPort.Value}: {ex.Message} Thử cổng khác.");
            return;
        }

        var lines = new List<string> { $"Máy khách nhập một trong các IP dưới đây, cổng {_listener.Port}:" };
        var addresses = LanHost.GetLocalAddresses();
        lines.AddRange(addresses.Select(a =>
            $"   {a.Address,-16} {a.InterfaceName}{(a.IsVirtual ? "  (card ảo, thường không dùng được)" : string.Empty)}"));
        if (addresses.Count == 0)
        {
            lines.Add("   (máy này chưa nối mạng nào)");
        }

        lines.Add(string.Empty);
        lines.Add(FirewallHint);
        _txtAddresses.Lines = lines.ToArray();
        _btnHost.Text = "Huỷ phòng";
        SetHostOptionsEnabled(false);
        _btnJoin.Enabled = false;
        SetStatus("Đang chờ người vào phòng…");
    }

    // ---------------- Vào phòng ----------------

    private async void OnJoinClick(object? sender, EventArgs e)
    {
        if (_client is not null)
        {
            ResetToIdle("Đã rời phòng.");
            return;
        }

        string ip = _txtJoinIp.Text.Trim();
        if (ip.Length == 0)
        {
            SetStatus("Hãy nhập IP của máy chủ (máy chủ hiện IP sau khi bấm Tạo phòng).");
            _txtJoinIp.Focus();
            return;
        }

        int port = (int)_numJoinPort.Value;
        _connecting = true;
        _btnJoin.Enabled = false;
        _btnHost.Enabled = false;
        SetStatus($"Đang kết nối tới {ip}:{port}…");
        try
        {
            // Kết nối chặn tới 3 giây, chạy ở luồng khác để form không bị treo.
            var connection = await Task.Run(() => LineConnection.Connect(ip, port));
            if (IsDisposed)
            {
                connection.Dispose();
                return;
            }

            _client = new LanClientSession(connection, Environment.TickCount64, Environment.MachineName);
            _btnJoin.Text = "Rời phòng";
            SetStatus($"Đã vào phòng {ip}:{port}. Chờ chủ phòng bắt đầu ván…");
        }
        catch (Exception ex) when (ex is SocketException or TimeoutException or ArgumentException)
        {
            SetStatus(DescribeConnectError(ex, ip, port));
            _btnHost.Enabled = true;
        }
        finally
        {
            _connecting = false;
            if (!IsDisposed)
            {
                _btnJoin.Enabled = true;
            }
        }
    }

    /// <summary>Đổi lỗi kết nối thành câu dễ hiểu cho người chơi.</summary>
    internal static string DescribeConnectError(Exception ex, string ip, int port) => ex switch
    {
        SocketException { SocketErrorCode: SocketError.ConnectionRefused } =>
            $"{ip} từ chối kết nối: đến được máy đó nhưng cổng {port} không có ai nghe. " +
            "Kiểm tra máy chủ đã bấm Tạo phòng chưa, đúng IP và đúng cổng chưa.",
        SocketException { SocketErrorCode: SocketError.HostNotFound or SocketError.NoData } =>
            $"Không hiểu địa chỉ \"{ip}\". Nhập IP dạng 192.168.1.5.",
        TimeoutException or SocketException { SocketErrorCode: SocketError.TimedOut } =>
            $"Không kết nối được tới {ip}:{port} sau 3 giây. Thường do tường lửa hoặc mạng chặn các máy nối thẳng " +
            "với nhau (Wi-Fi trường). Thử điểm phát Wi-Fi điện thoại hoặc Radmin VPN.",
        _ => $"Không kết nối được tới {ip}:{port}: {ex.Message}",
    };

    // ---------------- Vòng lặp mạng ----------------

    private void OnTimerTick(object? sender, EventArgs e)
    {
        long now = Environment.TickCount64;

        if (_listener is not null && _host is null)
        {
            var accepted = _listener.AcceptPending();
            if (accepted is not null)
            {
                _listener.Dispose(); // Phòng chỉ có 2 người: có khách rồi thì đóng cổng.
                _listener = null;
                _host = new LanHostSession(accepted, now);
                _hostWantsRound = true;
                SetStatus($"Đã có người vào từ {accepted.RemoteEndPoint}. Bắt đầu ván…");
            }
        }

        _host?.Poll(now);
        _client?.Poll(now);

        if (_inRound)
        {
            return; // Đang mở ván hoặc màn kết quả; form đó tự xử lý mất kết nối.
        }

        LanSession? session = (LanSession?)_host ?? _client;
        if (session is { IsConnected: false })
        {
            OnDisconnected(session.DisconnectReason);
            return;
        }

        if (_host is { GuestReady: true } && _hostWantsRound)
        {
            _hostWantsRound = false;
            StartRoundLater(RunHostRound);
        }
        else if (_host is not null && _hostWantsRound)
        {
            // Ván đầu khách chưa chơi ván nào nên chưa có nút "Chơi lại" để bấm.
            SetStatus(_roundsPlayed == 0 ? "Chờ khách sẵn sàng…" : $"Chờ {_host.GuestName} bấm Chơi lại…");
        }
        else if (_client?.LatestSnapshot is { State: not GameState.GameOver })
        {
            StartRoundLater(RunClientRound);
        }
    }

    // Mở ván bằng BeginInvoke để ShowDialog không chạy lồng trong Timer tick.
    private void StartRoundLater(Action round)
    {
        _inRound = true;
        BeginInvoke(() =>
        {
            try
            {
                round();
            }
            finally
            {
                _inRound = false;
            }
        });
    }

    private void RunHostRound()
    {
        var host = _host!;
        using var game = new LanGameForm(host, CreateSettings());
        var result = game.ShowDialog(this);
        _roundsPlayed++;
        if (result == DialogResult.OK && host.IsConnected)
        {
            using var ketqua = new MultiplayerGameOverForm(game.Scores, game.WinnerId, game.BossDefeated, game.IsCooperative);
            if (ketqua.ShowDialog(this) == DialogResult.OK && host.IsConnected)
            {
                _hostWantsRound = true;
                SetStatus($"Chờ {host.GuestName} bấm Chơi lại…");
                return;
            }
        }

        FinishRound(host);
    }

    private void RunClientRound()
    {
        var client = _client!;
        var first = client.TakeLatestSnapshot()!;
        LanGameForm game;
        try
        {
            game = new LanGameForm(client, first);
        }
        catch (ArgumentException ex)
        {
            client.Leave();
            OnDisconnected($"Không đọc được dữ liệu từ máy chủ (hai máy có thể chạy hai phiên bản game khác nhau). {ex.Message}");
            return;
        }

        using (game)
        {
                var result = game.ShowDialog(this);
            if (result == DialogResult.OK && client.IsConnected)
            {
                using var ketqua = new MultiplayerGameOverForm(game.Scores, game.WinnerId, game.BossDefeated, game.IsCooperative);
                if (ketqua.ShowDialog(this) == DialogResult.OK && client.IsConnected)
                {
                    client.ClearRound();
                    client.SendReady();
                    SetStatus("Đã báo chủ phòng là muốn chơi lại. Chờ chủ phòng bắt đầu ván mới…");
                        return;
                }
            }
        }

        FinishRound(client);
    }

    // Hết ván mà không chơi tiếp: mất kết nối thì báo lý do; tự bấm Esc hoặc về menu thì rời phòng.
    private void FinishRound(LanSession session)
    {
        if (!session.IsConnected)
        {
            OnDisconnected(session.DisconnectReason);
            return;
        }

        session.Leave();
        Close();
    }

    private void OnDisconnected(string? reason)
    {
        _timer.Stop();
        Show();
        MessageBox.Show(this, (reason ?? "Mất kết nối.") + "\nQuay về menu chính.", "Chơi LAN",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }

    // ---------------- Tiện ích ----------------

    private GameSettings CreateSettings()
    {
        var settings = GameSettings.Create(_map, _speed, _foodCount);
        ModeCatalog.Apply(settings, _modes.ToList());

        // LanGameForm tự tạo 2 rắn; danh sách này chỉ để ván được tính là nhiều người.
        settings.Players = new[] { PlayerKind.Arrows, PlayerKind.Wasd };
        return settings;
    }

    private void ResetToIdle(string status)
    {
        _listener?.Dispose();
        _listener = null;
        _host?.Dispose();
        _host = null;
        _client?.Dispose();
        _client = null;
        _hostWantsRound = false;
        _roundsPlayed = 0;
        _btnHost.Text = "Tạo phòng";
        _btnJoin.Text = "Vào phòng";
        _btnHost.Enabled = true;
        _btnJoin.Enabled = true;
        SetHostOptionsEnabled(true);
        ShowAddressesHelp();
        SetStatus(status);
    }

    private void ShowAddressesHelp() =>
        _txtAddresses.Text = "Bấm Tạo phòng để xem IP của máy này." + Environment.NewLine + Environment.NewLine + FirewallHint;

    private void SetHostOptionsEnabled(bool enabled)
    {
        _btnModes.Enabled = enabled;
        _numHostPort.Enabled = enabled;
    }

    private void SetStatus(string text) => _lblStatus.Text = text;

    private static void AddRow(TableLayoutPanel table, string label, Control control)
    {
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, table.RowCount);
        control.Anchor = AnchorStyles.Left;
        table.Controls.Add(control, 1, table.RowCount);
        table.RowCount++;
    }

    private static ComboBox NewCombo(params string[] items)
    {
        var combo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        combo.Items.AddRange(items);
        return combo;
    }

    private static NumericUpDown NewPort() => new()
    {
        Minimum = 1024, Maximum = 65535, Value = LanHost.DefaultPort, Width = 90,
    };

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_connecting)
        {
            e.Cancel = true; // Chờ lần kết nối đang chạy xong (tối đa 3 giây) rồi mới đóng.
            return;
        }

        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _timer.Stop();
        _timer.Dispose();
        _listener?.Dispose();
        _host?.Dispose();
        _client?.Dispose();
        base.OnFormClosed(e);
    }
}
