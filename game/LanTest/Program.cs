using System.Diagnostics;
using System.Text;
using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;
using SnakeGame.Network;

namespace SnakeGame.LanTest;

/// <summary>
/// Chương trình thử TCP gửi/nhận JSON giữa 2 máy thật (việc tuần 4 của người 2).
/// Máy chủ chạy GameEngine với 2 rắn: rắn 0 điều khiển bằng phím ở máy chủ, rắn 1 điều khiển từ máy khách.
/// Mỗi tick máy chủ gửi toàn bộ trạng thái (GameSnapshot) cho máy khách, máy khách gửi phím bấm lên.
/// </summary>
/// <example>
/// Máy chủ:  dotnet run --project game/LanTest -- server [cổng]
/// Máy khách: dotnet run --project game/LanTest -- client &lt;ip máy chủ&gt; [cổng]
/// Thử nhanh trên một máy: dotnet run --project game/LanTest -- selftest
/// </example>
internal static class Program
{
    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string mode = args.Length > 0 ? args[0].ToLowerInvariant() : string.Empty;
        try
        {
            switch (mode)
            {
                case "server":
                    RunServer(args.Length > 1 ? int.Parse(args[1]) : LanHost.DefaultPort);
                    return 0;
                case "client" when args.Length > 1:
                    RunClient(args[1], args.Length > 2 ? int.Parse(args[2]) : LanHost.DefaultPort);
                    return 0;
                case "selftest":
                    return SelfTest() ? 0 : 1;
                default:
                    PrintUsage();
                    return 1;
            }
        }
        catch (Exception ex) when (ex is System.Net.Sockets.SocketException or TimeoutException or FormatException)
        {
            Console.WriteLine($"Lỗi: {ex.Message}");
            return 1;
        }
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Chương trình thử LAN cho game Rắn săn mồi");
        Console.WriteLine("  server [cổng]            mở phòng (mặc định cổng 5050)");
        Console.WriteLine("  client <ip> [cổng]       vào phòng của máy chủ");
        Console.WriteLine("  selftest                 chạy cả máy chủ và máy khách trên máy này rồi in kết quả");
    }

    private static GameEngine NewGame(IController host, IController guest)
    {
        var settings = GameSettings.Create(MapSize.Small, GameSpeed.Normal, foodCount: 3);
        settings.Rules.Add(new BorderlessRule());
        var game = new GameEngine(settings, new Random());
        game.AddSnake(host);
        game.AddSnake(guest);
        game.Start();
        return game;
    }

    // ---------------- Máy chủ ----------------

    private static void RunServer(int port)
    {
        using var host = LanHost.Start(port);
        Console.Clear();
        Console.WriteLine($"Đã mở phòng ở cổng {host.Port}. Ở máy khách gõ một trong các địa chỉ:");
        foreach (var ip in LanHost.GetLocalIPv4Addresses())
        {
            Console.WriteLine($"  dotnet run --project game/LanTest -- client {ip} {host.Port}");
        }

        Console.WriteLine("Nếu Windows Firewall hỏi, chọn Allow cho mạng Private. Đang chờ máy khách… (Q để thoát)");

        var hostInput = new NetworkController(); // Phím ở máy chủ cũng đi qua hàng đợi giống phím từ mạng.
        var guestInput = new NetworkController();
        LineConnection? guest = null;
        string guestName = "?";
        GameEngine? game = null;
        long statesSent = 0;
        var clock = Stopwatch.StartNew();
        long gameOverAt = -1;

        while (true)
        {
            if (guest is null || !guest.IsConnected)
            {
                if (guest is not null)
                {
                    Console.Clear();
                    Console.WriteLine($"Máy khách {guestName} đã rời phòng. Đang chờ máy khách mới… (Q để thoát)");
                    guest.Dispose();
                    guest = null;
                    game = null;
                }

                var accepted = host.AcceptPending();
                if (accepted is not null)
                {
                    guest = accepted;
                    guest.Send(LanMessage.Welcome(1));
                    game = NewGame(hostInput, guestInput);
                    Console.Clear();
                }
            }

            if (guest is not null)
            {
                foreach (var message in guest.ReceiveAll())
                {
                    switch (message.Type)
                    {
                        case LanMessageType.Hello:
                            guestName = message.Name ?? "?";
                            break;
                        case LanMessageType.Input when message.Move is Direction move:
                            guestInput.Enqueue(move);
                            break;
                        case LanMessageType.Ping:
                            guest.Send(LanMessage.Pong(message.Time ?? 0));
                            break;
                        case LanMessageType.Bye:
                            guest.Close();
                            break;
                    }
                }
            }

            if (ReadKeys(hostInput.Enqueue))
            {
                guest?.Send(LanMessage.Bye());
                guest?.Dispose();
                return;
            }

            if (game is not null && guest is not null && guest.IsConnected)
            {
                game.Tick();
                if (game.State == GameState.GameOver)
                {
                    if (gameOverAt < 0)
                    {
                        gameOverAt = clock.ElapsedMilliseconds;
                    }
                    else if (clock.ElapsedMilliseconds - gameOverAt > 2000)
                    {
                        game = NewGame(hostInput, guestInput); // Chơi lại sau 2 giây.
                        gameOverAt = -1;
                    }
                }

                var snapshot = game.CreateSnapshot();
                if (guest.Send(LanMessage.State(snapshot)))
                {
                    statesSent++;
                }

                long avg = statesSent == 0 ? 0 : guest.BytesSent / statesSent;
                Render(snapshot, 0,
                    $"MÁY CHỦ | khách: {guestName} ({guest.RemoteEndPoint}) | đã gửi {statesSent} gói, " +
                    $"~{avg} byte/gói | nhận {guest.BytesReceived} byte");
                Thread.Sleep(game.Interval);
            }
            else
            {
                Thread.Sleep(50);
            }
        }
    }

    // ---------------- Máy khách ----------------

    private static void RunClient(string serverIp, int port)
    {
        Console.WriteLine($"Đang kết nối tới {serverIp}:{port}…");
        using var connection = LineConnection.Connect(serverIp, port);
        connection.Send(LanMessage.Hello("Khach"));
        Console.Clear();

        var clock = Stopwatch.StartNew();
        int playerId = 1;
        long rttMs = -1;
        long lastPing = -10_000;
        int statesReceived = 0;

        while (connection.IsConnected)
        {
            // Phím bấm gửi thẳng lên máy chủ; máy chủ tự xếp hàng đợi cho rắn của máy khách.
            if (ReadKeys(move => connection.Send(LanMessage.Input(move))))
            {
                connection.Send(LanMessage.Bye());
                return;
            }

            if (clock.ElapsedMilliseconds - lastPing > 1000)
            {
                lastPing = clock.ElapsedMilliseconds;
                connection.Send(LanMessage.Ping(lastPing));
            }

            GameSnapshot? latest = null;
            foreach (var message in connection.ReceiveAll())
            {
                switch (message.Type)
                {
                    case LanMessageType.Welcome:
                        playerId = message.PlayerId ?? 1;
                        break;
                    case LanMessageType.State when message.Snapshot is not null:
                        latest = message.Snapshot; // Chỉ vẽ trạng thái mới nhất.
                        statesReceived++;
                        break;
                    case LanMessageType.Pong:
                        rttMs = clock.ElapsedMilliseconds - (message.Time ?? 0);
                        break;
                    case LanMessageType.Bye:
                        connection.Close();
                        break;
                }
            }

            if (latest is not null)
            {
                string ping = rttMs < 0 ? "?" : $"{rttMs} ms";
                Render(latest, playerId,
                    $"MÁY KHÁCH | bạn là rắn {playerId} (*) | ping {ping} | đã nhận {statesReceived} gói, " +
                    $"{connection.BytesReceived} byte");
            }

            Thread.Sleep(15);
        }

        Console.WriteLine();
        Console.WriteLine("Mất kết nối với máy chủ.");
    }

    // ---------------- Dùng chung ----------------

    // Đọc phím không chặn: mũi tên hoặc WASD đổi hướng (gọi onMove), Q thoát. Trả về true nếu muốn thoát.
    private static bool ReadKeys(Action<Direction> onMove)
    {
        if (Console.IsInputRedirected)
        {
            return false;
        }

        while (Console.KeyAvailable)
        {
            var key = Console.ReadKey(intercept: true).Key;
            Direction? move = key switch
            {
                ConsoleKey.UpArrow or ConsoleKey.W => Direction.Up,
                ConsoleKey.DownArrow or ConsoleKey.S => Direction.Down,
                ConsoleKey.LeftArrow or ConsoleKey.A => Direction.Left,
                ConsoleKey.RightArrow or ConsoleKey.D => Direction.Right,
                _ => null,
            };

            if (key == ConsoleKey.Q)
            {
                return true;
            }

            if (move is Direction d)
            {
                onMove(d);
            }
        }

        return false;
    }

    // Vẽ bàn bằng ký tự. Rắn của mình: đầu '@' thân '*'; rắn kia: đầu 'O' thân 'o'.
    private static void Render(GameSnapshot snapshot, int myId, string status)
    {
        var cells = new char[snapshot.Height, snapshot.Width];
        for (int y = 0; y < snapshot.Height; y++)
        {
            for (int x = 0; x < snapshot.Width; x++)
            {
                cells[y, x] = '.';
            }
        }

        foreach (var wall in snapshot.Walls)
        {
            cells[wall.Y, wall.X] = '#';
        }

        foreach (var food in snapshot.Foods)
        {
            cells[food.Position.Y, food.Position.X] = food.Type switch
            {
                FoodType.Gold => '$',
                FoodType.Lightning => '!',
                FoodType.Ice => '~',
                FoodType.Shield => 'S',
                FoodType.Ghost => 'G',
                FoodType.Poison => 'x',
                FoodType.Portal => 'P',
                _ => '+',
            };
        }

        foreach (var snake in snapshot.Snakes.Where(s => s.IsAlive))
        {
            bool mine = snake.Id == myId;
            for (int i = 0; i < snake.Body.Count; i++)
            {
                var p = snake.Body[i];
                cells[p.Y, p.X] = (mine, i == 0) switch
                {
                    (true, true) => '@',
                    (true, false) => '*',
                    (false, true) => 'O',
                    _ => 'o',
                };
            }
        }

        var sb = new StringBuilder();
        sb.AppendLine(status.PadRight(110));
        sb.AppendLine("Mũi tên/WASD: đổi hướng   Q: thoát   + mồi  $ vàng  ! tia chớp  ~ băng  S khiên  G bóng ma".PadRight(110));
        sb.Append('┌').Append('─', snapshot.Width).AppendLine("┐");
        for (int y = 0; y < snapshot.Height; y++)
        {
            sb.Append('│');
            for (int x = 0; x < snapshot.Width; x++)
            {
                sb.Append(cells[y, x]);
            }

            sb.AppendLine("│");
        }

        sb.Append('└').Append('─', snapshot.Width).AppendLine("┘");
        foreach (var snake in snapshot.Snakes)
        {
            string who = snake.Id == myId ? "bạn" : "đối thủ";
            string life = snake.IsAlive ? "sống" : "chết";
            sb.AppendLine($"Rắn {snake.Id} ({who}): {snake.Score} điểm, dài {snake.Body.Count}, {life}".PadRight(60));
        }

        sb.AppendLine((snapshot.State == GameState.GameOver ? "HẾT VÁN — chơi lại sau 2 giây" : string.Empty).PadRight(60));
        Console.SetCursorPosition(0, 0);
        Console.Write(sb.ToString());
    }

    // ---------------- Tự kiểm tra trên một máy ----------------

    // Mở phòng ở cổng ngẫu nhiên, kết nối qua 127.0.0.1, chạy 30 tick, kiểm tra hai chiều gửi nhận đều đúng.
    private static bool SelfTest()
    {
        using var host = LanHost.Start(0);
        using var client = LineConnection.Connect("127.0.0.1", host.Port);
        LineConnection? server = null;
        var wait = Stopwatch.StartNew();
        while (server is null && wait.ElapsedMilliseconds < 2000)
        {
            server = host.AcceptPending();
            Thread.Sleep(5);
        }

        if (server is null)
        {
            Console.WriteLine("THẤT BẠI: máy chủ không nhận được kết nối.");
            return false;
        }

        using (server)
        {
            var guestInput = new NetworkController();
            var game = NewGame(new NetworkController(), guestInput);
            client.Send(LanMessage.Hello("selftest"));
            server.Send(LanMessage.Welcome(1));

            int states = 0;
            var pingWatch = Stopwatch.StartNew();
            for (int tick = 0; tick < 30; tick++)
            {
                if (tick == 5)
                {
                    client.Send(LanMessage.Input(Direction.Up));
                }

                foreach (var message in server.ReceiveAll())
                {
                    if (message.Type == LanMessageType.Input && message.Move is Direction move)
                    {
                        guestInput.Enqueue(move);
                    }
                }

                game.Tick();
                server.Send(LanMessage.State(game.CreateSnapshot()));
                while (client.Receive(500) is { } received)
                {
                    if (received.Type == LanMessageType.State)
                    {
                        states++;
                        break;
                    }
                }
            }

            client.Send(LanMessage.Ping(pingWatch.ElapsedMilliseconds));
            var ping = server.Receive(1000);
            server.Send(LanMessage.Pong(ping?.Time ?? -1));
            var pong = client.Receive(1000);
            long rtt = pingWatch.ElapsedMilliseconds - (pong?.Time ?? 0);

            var last = game.CreateSnapshot();
            bool turned = last.Snakes[1].Direction == Direction.Up || !last.Snakes[1].IsAlive;
            Console.WriteLine($"Máy khách nhận {states}/30 gói trạng thái, {client.BytesReceived} byte " +
                $"(~{client.BytesReceived / Math.Max(1, states)} byte/gói).");
            Console.WriteLine($"Máy chủ nhận {server.BytesReceived} byte từ máy khách, dòng lỗi: {server.BadLines}.");
            Console.WriteLine($"Phím Up từ máy khách {(turned ? "đã" : "CHƯA")} làm rắn 1 rẽ. Ping qua loopback: {rtt} ms.");
            bool ok = states == 30 && turned && pong?.Type == LanMessageType.Pong;
            Console.WriteLine(ok ? "KẾT QUẢ: OK" : "KẾT QUẢ: THẤT BẠI");
            return ok;
        }
    }
}
