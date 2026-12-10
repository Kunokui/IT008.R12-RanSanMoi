using SnakeGame.AI;
using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

/// <summary>
/// Ghép thử mọi tổ hợp (#23): mọi cách trộn chế độ bật được trên màn chọn chế độ × mồi đặc biệt × 1, 2 và 4 rắn do bot
/// điều khiển × bàn Nhỏ và Vừa. Mỗi ván chạy tới khi hết ván hoặc đủ số tick, sau mỗi tick kiểm tra các điều luôn phải
/// đúng, và định kỳ gửi trạng thái qua JSON rồi dựng lại như máy khách LAN để chắc snapshot không mất gì.
/// </summary>
/// <remarks>
/// Hai chỗ thân rắn được phép chồng lên nhau hoặc nằm trên tường, nên không kiểm tra: chế độ Thư giãn (cố ý đi xuyên
/// mọi thứ) và rắn vừa hết bóng ma (đi xuyên khi còn hiệu ứng, phần thân còn kẹt lại tới khi đuôi đi qua; nếu rắn bị
/// đóng băng ngay sau đó thì thân kẹt lâu hơn, nên khoảng được miễn tính theo số bước đã đi chứ không theo số tick).
/// </remarks>
public class CombinationTests
{
    private const int MaxTicks = 1000;

    // Mọi tập chế độ không chứa cặp xung đột, kể cả tập rỗng (chơi Cổ điển).
    public static IEnumerable<object[]> ModeSets()
    {
        var all = ModeCatalog.All.Select(m => m.Mode).ToArray();
        for (int mask = 0; mask < 1 << all.Length; mask++)
        {
            var set = all.Where((_, i) => (mask & (1 << i)) != 0).ToArray();
            if (set.All(a => set.All(b => a == b || !ModeCatalog.Conflicts(a, b))))
            {
                yield return new object[] { set };
            }
        }
    }

    [Fact]
    public void ModeSets_DungSoCachTronBatDuocTrenMan()
    {
        // Cổ điển / Không viền / Thư giãn loại trừ nhau (hoặc không chọn cái nào); Cổng, Mọc tường, Mồi độc, Đánh boss bật
        // tự do: 16 cách. Không chọn, Cổ điển, Không viền: 3 × 16. Thư giãn không đi với Mồi độc và Đánh boss: 4.
        Assert.Equal(3 * 16 + 4, ModeSets().Count());
    }

    [Theory]
    [MemberData(nameof(ModeSets))]
    public void MoiToHop_ChayDenHetVanMaKhongLoiVaSnapshotKhongMatGi(GameMode[] modes)
    {
        int seed = 1;
        foreach (int players in new[] { 1, 2, 4 })
        {
            foreach (var map in new[] { MapSize.Small, MapSize.Medium })
            {
                var game = CreateGame(modes, map, players, seed++);
                RunAndCheck(game, $"{ModeCatalog.Describe(modes)}, {players} rắn, bàn {map}");
            }
        }
    }

    private static GameEngine CreateGame(GameMode[] modes, MapSize map, int players, int seed)
    {
        var settings = GameSettings.Create(map, GameSpeed.Normal, foodCount: 3);
        ModeCatalog.Apply(settings, modes);
        settings.SpecialFoodChance = 0.5; // nhiều mồi đặc biệt hơn bình thường để gặp đủ hiệu ứng
        settings.Players = Enumerable.Repeat(PlayerKind.BotMedium, players).ToArray();

        var game = new GameEngine(settings, new Random(seed));
        IBotStrategy[] bots = [new BfsBot(), new GreedyBot(), new HamiltonBot(), new BfsBot()];
        for (int i = 0; i < players; i++)
        {
            game.AddSnake(new AiController(bots[i]));
        }

        game.Start();
        return game;
    }

    private static void RunAndCheck(GameEngine game, string name)
    {
        bool relax = game.Rules.Any(r => r is RelaxRule);
        // Số bước rắn đã thật sự đi kể từ lần cuối còn bóng ma (đứng yên vì bị đóng băng thì không tính).
        var movesSinceGhost = new Dictionary<int, int>();
        var lastHead = game.Snakes.ToDictionary(s => s.Id, s => s.Head);
        for (int tick = 1; tick <= MaxTicks && game.State != GameState.GameOver; tick++)
        {
            game.Tick();
            foreach (var snake in game.Snakes)
            {
                if (snake.HasEffect<GhostEffect>())
                {
                    movesSinceGhost[snake.Id] = 0;
                }
                else if (movesSinceGhost.ContainsKey(snake.Id) && snake.Head != lastHead[snake.Id])
                {
                    movesSinceGhost[snake.Id]++;
                }

                lastHead[snake.Id] = snake.Head;
            }

            string where = $"{name}, tick {tick}";
            CheckBoard(game, where);
            foreach (var snake in game.Snakes.Where(s => s.IsAlive))
            {
                bool mayOverlap = relax || (movesSinceGhost.TryGetValue(snake.Id, out int m) && m <= snake.Length + 1);
                CheckSnake(game, snake, mayOverlap, where);
            }

            if (tick % 25 == 0)
            {
                CheckSnapshotRoundTrip(game, where);
            }
        }

        CheckSnapshotRoundTrip(game, $"{name}, cuối ván");
    }

    private static void CheckBoard(GameEngine game, string where)
    {
        var grid = game.Grid;
        Assert.True(game.Foods.Count(f => FoodSpawner.IsSpecial(f.Type)) <= 1, $"{where}: hơn một mồi đặc biệt");
        Assert.True(game.Foods.Select(f => f.Position).Distinct().Count() == game.Foods.Count, $"{where}: hai mồi chung một ô");
        Assert.True(game.Foods.All(f => grid.Contains(f.Position)), $"{where}: mồi ngoài bàn");
        Assert.False(game.Foods.Any(f => game.Walls.Contains(f.Position)), $"{where}: mồi nằm trên tường");
        Assert.True(game.Walls.All(grid.Contains), $"{where}: tường ngoài bàn");

        var boss = game.Rules.OfType<BossRule>().FirstOrDefault();
        if (boss?.Boss is { IsDefeated: false } b)
        {
            int maxBullets = Math.Max(1, game.Settings.FoodCount); // số mồi đạn theo số mồi đã chọn
            Assert.True(game.Foods.Count(f => f.Type == FoodType.Bullet) <= maxBullets, $"{where}: hơn {maxBullets} mồi đạn");
            Assert.False(game.Foods.Any(f => f.Type == FoodType.Bullet && b.Contains(f.Position)), $"{where}: mồi đạn nằm trên boss");
            Assert.True(boss.Bullets.All(x => grid.Contains(x.Position) && !b.Contains(x.Position)), $"{where}: đạn ngoài bàn hoặc trong boss");
            Assert.False(game.Snakes.Any(s => s.IsAlive && s.Body.Any(b.Contains)), $"{where}: rắn nằm trong boss");
            Assert.False(game.Walls.Any(b.Contains), $"{where}: tường nằm trong boss");
            Assert.False(game.Foods.Any(f => b.Contains(f.Position)), $"{where}: mồi nằm trong boss");
        }
    }

    private static void CheckSnake(GameEngine game, Snake snake, bool mayOverlap, string where)
    {
        Assert.True(snake.Length >= 1, $"{where}: rắn {snake.Id} không còn đốt nào");
        Assert.True(snake.Body.All(game.Grid.Contains), $"{where}: rắn {snake.Id} có đốt ra ngoài bàn");
        Assert.False(game.Foods.Any(f => snake.Body.Contains(f.Position)), $"{where}: mồi nằm trên thân rắn {snake.Id}");
        if (!mayOverlap)
        {
            Assert.True(snake.Body.Distinct().Count() == snake.Length, $"{where}: thân rắn {snake.Id} tự chồng lên nhau");
            Assert.False(snake.Body.Any(game.Walls.Contains), $"{where}: rắn {snake.Id} nằm trên tường");
        }
    }

    // Đi đúng đường của LAN: snapshot → JSON → máy khách dựng engine chỉ để vẽ → snapshot lại phải y hệt.
    private static void CheckSnapshotRoundTrip(GameEngine game, string where)
    {
        string json = game.CreateSnapshot().ToJson();
        var snapshot = GameSnapshot.FromJson(json);
        var view = new GameEngine(
            new GameSettings { Width = snapshot.Width, Height = snapshot.Height, Interval = snapshot.Interval, FoodCount = 0 },
            new Random(0));
        view.ApplySnapshot(snapshot);

        Assert.True(json == view.CreateSnapshot().ToJson(), $"{where}: snapshot dựng lại khác bản gốc");
    }
}
