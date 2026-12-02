using SnakeGame.AI;
using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class HamiltonBotTests
{
    // ---------- Dựng chu trình ----------

    [Theory]
    [InlineData(2, 2)]
    [InlineData(4, 4)]
    [InlineData(5, 4)]
    [InlineData(4, 5)]
    [InlineData(15, 10)] // cỡ Nhỏ
    [InlineData(26, 17)] // cỡ Vừa
    [InlineData(35, 24)] // cỡ Lớn
    public void BuildCycle_CoCanhChan_QuaMoiODungMotLanVaKhepKin(int width, int height)
    {
        var cycle = HamiltonBot.BuildCycle(width, height);

        Assert.NotNull(cycle);
        Assert.Equal(width * height, cycle.Length);
        Assert.Equal(cycle.Length, cycle.Distinct().Count());
        Assert.All(cycle, p => Assert.True(p.X >= 0 && p.X < width && p.Y >= 0 && p.Y < height));
        for (int i = 0; i < cycle.Length; i++)
        {
            var a = cycle[i];
            var b = cycle[(i + 1) % cycle.Length]; // ô cuối phải kề ô đầu
            Assert.Equal(1, Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y));
        }
    }

    [Theory]
    [InlineData(5, 5)]
    [InlineData(25, 17)] // cỡ Vừa cũ: 425 ô lẻ
    [InlineData(1, 4)]
    public void BuildCycle_HaiCanhLeHoacQuaHep_TraVeNull(int width, int height)
    {
        Assert.Null(HamiltonBot.BuildCycle(width, height));
    }

    // ---------- Chơi một mình ----------

    private static GameEngine CreateSolo(MapSize map, GameMode mode, int seed, IBotStrategy bot, out Snake snake)
    {
        var settings = GameSettings.Create(map, GameSpeed.Normal);
        ModeCatalog.Apply(settings, new[] { mode });
        var game = new GameEngine(settings, new Random(seed));
        snake = game.AddSnake(new AiController(bot));
        game.Start();
        return game;
    }

    // Chạy tới khi rắn dài ít nhất targetLength, chết, hoặc quá maxTicks; trả về số tick đã chạy.
    private static int RunUntil(GameEngine game, Snake snake, int targetLength, int maxTicks)
    {
        int ticks = 0;
        while (game.State != GameState.GameOver && snake.Length < targetLength && ticks < maxTicks)
        {
            game.Tick();
            ticks++;
        }

        return ticks;
    }

    [Theory]
    [InlineData(GameMode.Classic, 1)]
    [InlineData(GameMode.Classic, 2)]
    [InlineData(GameMode.Classic, 3)]
    [InlineData(GameMode.Borderless, 4)]
    [InlineData(GameMode.Relax, 5)]
    public void ChoiMotMinh_LapKinBanNhoMaKhongChet(GameMode mode, int seed)
    {
        var bot = new HamiltonBot();
        var game = CreateSolo(MapSize.Small, mode, seed, bot, out var snake);
        int cells = game.Grid.Width * game.Grid.Height;

        RunUntil(game, snake, cells, maxTicks: 20000);

        Assert.True(snake.IsAlive);
        Assert.Equal(cells, snake.Length);
    }

    [Fact]
    public void ViTriXuatPhatMacDinh_DiTheoChuTrinhNgayTuTickDau()
    {
        // Bàn Vừa 26 × 17 dựng chu trình theo cột; thân rắn nằm ngang lúc xuất phát vẫn đúng thứ tự.
        var bot = new HamiltonBot();
        var game = CreateSolo(MapSize.Medium, GameMode.Classic, 1, bot, out _);

        game.Tick();

        Assert.True(bot.IsFollowingCycle);
    }

    [Fact]
    public void DuongTat_AnNhanhHonDiDungChuTrinh()
    {
        var shortcut = new HamiltonBot();
        var game1 = CreateSolo(MapSize.Small, GameMode.Classic, 7, shortcut, out var s1);
        int withShortcut = RunUntil(game1, s1, targetLength: 40, maxTicks: 20000);

        var plain = new HamiltonBot { UseShortcuts = false };
        var game2 = CreateSolo(MapSize.Small, GameMode.Classic, 7, plain, out var s2);
        int withoutShortcut = RunUntil(game2, s2, targetLength: 40, maxTicks: 20000);

        Assert.True(s1.IsAlive && s2.IsAlive);
        Assert.Equal(40, s1.Length);
        Assert.Equal(40, s2.Length);
        Assert.True(withShortcut < withoutShortcut, $"có đường tắt {withShortcut} tick, không có {withoutShortcut} tick");
    }

    [Fact]
    public void PlannedPath_BatDauCanhDauVaKetThucOMoi()
    {
        var bot = new HamiltonBot();
        var game = CreateSolo(MapSize.Small, GameMode.Classic, 2, bot, out var snake);

        var dir = bot.ChooseDirection(game, snake);

        Assert.NotNull(dir);
        Assert.True(bot.IsFollowingCycle);
        var path = bot.PlannedPath;
        Assert.NotEmpty(path);
        Assert.Equal(snake.Head.Move(dir.Value), path[0]);
        Assert.Contains(game.Foods, f => f.Position == path[^1]);
        for (int i = 1; i < path.Count; i++)
        {
            Assert.Equal(1, Math.Abs(path[i].X - path[i - 1].X) + Math.Abs(path[i].Y - path[i - 1].Y));
        }
    }

    // ---------- Nhường cho BFS ----------

    [Fact]
    public void CoTuongTrongBan_NhuongChoBfs()
    {
        var bot = new HamiltonBot();
        var game = TestHelpers.CreateEngine(10, 10);
        var snake = game.AddSnake(0, Direction.Right, null, new(3, 3), new(2, 3), new(1, 3));
        game.Walls.Add(new Point(7, 7));
        game.Foods.Add(new Food(new Point(6, 3)));

        var dir = bot.ChooseDirection(game, snake);

        Assert.False(bot.IsFollowingCycle);
        Assert.Equal(new BfsBot().ChooseDirection(game, snake), dir);
    }

    [Fact]
    public void CoRanKhacConSong_NhuongChoBfs()
    {
        var bot = new HamiltonBot();
        var game = TestHelpers.CreateEngine(10, 10);
        var snake = game.AddSnake(0, Direction.Right, null, new(3, 3), new(2, 3));
        game.AddSnake(1, Direction.Left, null, new(8, 8), new(9, 8));
        game.Foods.Add(new Food(new Point(6, 3)));

        bot.ChooseDirection(game, snake);

        Assert.False(bot.IsFollowingCycle);
    }

    [Fact]
    public void BanHaiCanhLe_NhuongChoBfsKhongLoi()
    {
        var bot = new HamiltonBot();
        var game = TestHelpers.CreateEngine(5, 5);
        var snake = game.AddSnake(0, Direction.Right, null, new(2, 2), new(1, 2));
        game.Foods.Add(new Food(new Point(4, 2)));

        var dir = bot.ChooseDirection(game, snake);

        Assert.False(bot.IsFollowingCycle);
        Assert.Equal(Direction.Right, dir);
    }

    [Fact]
    public void CheDoCong_NhuongChoBfs()
    {
        var bot = new HamiltonBot();
        var game = CreateSolo(MapSize.Small, GameMode.Portal, 1, bot, out var snake);

        bot.ChooseDirection(game, snake);

        Assert.False(bot.IsFollowingCycle);
    }

    [Fact]
    public void CheDoBoss_NhuongChoBfs()
    {
        // Chu trình đi qua mọi ô, kể cả ô của boss.
        var bot = new HamiltonBot();
        var game = CreateSolo(MapSize.Small, GameMode.Boss, 1, bot, out var snake);

        bot.ChooseDirection(game, snake);

        Assert.False(bot.IsFollowingCycle);
    }
}
