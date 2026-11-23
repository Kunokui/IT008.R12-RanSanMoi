using System.Reflection;
using SnakeGame.Core;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests;

// Phần 1 của #23: bot mới trong PlayerKind, vị trí xuất phát, snapshot có hiệu ứng, cỡ bàn Vừa.
public class Week5CoreTests
{
    // ---------- PlayerKind ----------

    [Fact]
    public void Players_ChapNhanBotTrungBinhVaKho()
    {
        var settings = new GameSettings
        {
            Players = new[] { PlayerKind.Arrows, PlayerKind.BotEasy, PlayerKind.BotMedium, PlayerKind.BotHard },
        };

        Assert.Equal(4, settings.Players.Count);
        Assert.Equal(PlayerKind.BotHard, settings.Players[3]);
    }

    [Fact]
    public void Players_NhieuBotCungLoai_DuocPhep()
    {
        var settings = new GameSettings { Players = new[] { PlayerKind.Arrows, PlayerKind.BotMedium, PlayerKind.BotMedium } };

        Assert.Equal(3, settings.Players.Count);
    }

    // ---------- Vị trí xuất phát ----------

    [Theory]
    [InlineData(MapSize.Small)]
    [InlineData(MapSize.Medium)]
    [InlineData(MapSize.Large)]
    public void AddSnake_BonRan_MoiRanMotHangRieng(MapSize map)
    {
        var game = new GameEngine(GameSettings.Create(map, GameSpeed.Normal), new Random(1));
        for (int i = 0; i < 4; i++)
        {
            game.AddSnake((IController?)null);
        }

        var rows = game.Snakes.Select(s => s.Head.Y).ToList();
        Assert.Equal(4, rows.Distinct().Count());
        // Cả thân cũng nằm gọn trong hàng của mình và trong bàn.
        Assert.All(game.Snakes, s => Assert.All(s.Body, p =>
        {
            Assert.Equal(s.Head.Y, p.Y);
            Assert.True(game.Grid.Contains(p));
        }));
    }

    [Fact]
    public void HaiRanDiThang_KhongDamDauNhau_ChetViDungCanhBan()
    {
        var settings = GameSettings.Create(MapSize.Medium, GameSpeed.Normal);
        settings.FoodCount = 0;
        var game = new GameEngine(settings, new Random(1));
        var a = game.AddSnake((IController?)null);
        var b = game.AddSnake((IController?)null);
        game.Start();

        // Trước đây hai rắn cùng hàng, đi ngược chiều, khoảng 8 tick là đâm đầu.
        game.Tick(10);
        Assert.True(a.IsAlive);
        Assert.True(b.IsAlive);

        while (game.State != GameState.GameOver)
        {
            game.Tick();
        }

        // Rắn đi thẳng tới khi đầu nằm sát cạnh bàn, bước tiếp theo đâm cạnh: rắn 1 cạnh phải, rắn 2 cạnh trái.
        Assert.Equal(game.Grid.Width - 1, a.Head.X);
        Assert.Equal(0, b.Head.X);
    }

    // ---------- Cỡ bàn ----------

    [Fact]
    public void CoBanVua_CoCanhChan_DeDungChuTrinhHamilton()
    {
        var (w, h) = GameSettings.GetMapDimensions(MapSize.Medium);

        Assert.Equal((26, 17), (w, h));
        Assert.True(w % 2 == 0 || h % 2 == 0);
    }

    [Fact]
    public void MacDinh_BanVua()
    {
        var settings = new GameSettings();

        Assert.Equal(GameSettings.GetMapDimensions(MapSize.Medium), (settings.Width, settings.Height));
    }

    // ---------- Snapshot có hiệu ứng và thời hạn mồi ----------

    private static GameEngine CreateEngine() =>
        new(new GameSettings { Width = 15, Height = 10, FoodCount = 0 }, new Random(5));

    [Fact]
    public void Snapshot_HieuUngCuaRan_QuaJsonRoiApLaiGiuNguyen()
    {
        var host = CreateEngine();
        var a = host.AddSnake(0, Direction.Right, null, new(3, 3), new(2, 3));
        var b = host.AddSnake(1, Direction.Left, null, new(10, 6), new(11, 6));
        host.AddEffect(a, new LightningEffect(40)).RemainingTicks = 17;
        host.AddEffect(a, new ShieldEffect());
        host.AddEffect(b, new GhostEffect(30)).RemainingTicks = 4;

        string json = host.CreateSnapshot().ToJson();
        var client = CreateEngine();
        client.ApplySnapshot(GameSnapshot.FromJson(json));

        Assert.Contains("\"ShieldEffect\"", json);
        var ca = client.Snakes[0];
        var cb = client.Snakes[1];
        Assert.Equal(17, ca.GetEffect<LightningEffect>()!.RemainingTicks);
        Assert.Equal(40, ca.GetEffect<LightningEffect>()!.DurationTicks);
        Assert.True(ca.HasEffect<ShieldEffect>());
        Assert.Equal(4, cb.GetEffect<GhostEffect>()!.RemainingTicks);
        Assert.Equal(json, client.CreateSnapshot().ToJson());
    }

    [Fact]
    public void Snapshot_MoiLopHieuUng_DeuTaoLaiDuoc()
    {
        // Mọi lớp con không trừu tượng của TimedEffect phải được ApplySnapshot tạo lại (xem RestoreEffect).
        var types = typeof(TimedEffect).Assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(TimedEffect)) && !t.IsAbstract)
            .ToList();
        Assert.NotEmpty(types);

        foreach (var type in types)
        {
            var host = CreateEngine();
            var snake = host.AddSnake(0, Direction.Right, null, new Point(3, 3));
            var ctor = type.GetConstructor(new[] { typeof(int) });
            var effect = (TimedEffect)(ctor is not null ? ctor.Invoke(new object[] { 9 }) : Activator.CreateInstance(type)!);
            host.AddEffect(snake, effect);

            var client = CreateEngine();
            client.ApplySnapshot(GameSnapshot.FromJson(host.CreateSnapshot().ToJson()));

            var restored = Assert.Single(client.Snakes[0].Effects);
            Assert.Equal(type, restored.GetType());
            Assert.Equal(effect.RemainingTicks, restored.RemainingTicks);
        }
    }

    [Fact]
    public void Snapshot_KhienSauKhiApLai_VanDoDuocVaCham()
    {
        var host = CreateEngine();
        var snake = host.AddSnake(0, Direction.Right, null, new(14, 3), new(13, 3));
        host.AddEffect(snake, new ShieldEffect());

        var client = CreateEngine();
        client.ApplySnapshot(host.CreateSnapshot());
        client.Tick(); // đầu đang ở cạnh phải, đi tiếp là đâm cạnh

        var restored = client.Snakes[0];
        Assert.True(restored.IsAlive);
        Assert.False(restored.HasEffect<ShieldEffect>());
    }

    [Fact]
    public void Snapshot_HieuUngLa_BaoLoiVaKhongDoiVanDangCo()
    {
        var client = CreateEngine();
        var old = client.AddSnake(0, Direction.Right, null, new(5, 5), new(4, 5));
        var bad = new GameSnapshot(
            GameSnapshot.CurrentVersion, 3, GameState.Playing, 15, 10, 150, 0,
            new[] { new SnakeSnapshot(0, new[] { new Point(1, 1) }, Direction.Up, true, 0, 0, new[] { new EffectSnapshot("NamChamEffect", 5, 5) }) },
            Array.Empty<FoodSnapshot>(), Array.Empty<Point>());

        Assert.Throws<ArgumentException>(() => client.ApplySnapshot(bad));
        Assert.Same(old, Assert.Single(client.Snakes));
        Assert.Equal(new Point(5, 5), old.Head);
    }

    [Fact]
    public void Snapshot_MoiCoThoiHanVaTacDung_ApLaiDung()
    {
        var host = CreateEngine();
        host.AddSnake(0, Direction.Right, null, new Point(3, 3));
        var gold = FoodFactory.Create(FoodType.Gold, new Point(7, 7), host.Settings);
        gold.RemainingTicks = 6;
        host.Foods.Add(gold);
        host.Foods.Add(FoodFactory.Create(FoodType.Lightning, new Point(8, 8), host.Settings));
        host.Foods.Add(new Food(new Point(9, 9), FoodType.Poison) { Points = 0, Growth = 0 });

        var client = CreateEngine();
        client.ApplySnapshot(GameSnapshot.FromJson(host.CreateSnapshot().ToJson()));

        var cGold = client.Foods.Single(f => f.Type == FoodType.Gold);
        Assert.Equal(6, cGold.RemainingTicks);
        Assert.Equal(FoodFactory.GoldPoints, cGold.Points);
        Assert.NotNull(client.Foods.Single(f => f.Type == FoodType.Lightning).Effect);
        Assert.Null(client.Foods.Single(f => f.Type == FoodType.Poison).Effect);
    }

    [Fact]
    public void Snapshot_PhienBanMoi_LaHai()
    {
        Assert.Equal(2, GameSnapshot.CurrentVersion);
        Assert.Equal(2, CreateEngine().CreateSnapshot().Version);
    }
}
