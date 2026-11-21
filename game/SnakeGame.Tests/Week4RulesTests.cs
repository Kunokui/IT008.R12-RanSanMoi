using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class RelaxRuleTests
{
    [Fact]
    public void Tick_DiRaKhoiCanh_SangCanhDoiDien()
    {
        var game = TestHelpers.CreateEngine(5, 5, new RelaxRule());
        var snake = game.AddSnake(0, Direction.Right, null, new Point(4, 2));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(0, 2), snake.Head);
    }

    [Fact]
    public void Tick_CanVaoThanMinh_DiXuyenQua()
    {
        // Đầu (2, 1) đi xuống (2, 2), ô (2, 2) là một đốt giữa thân.
        var game = TestHelpers.CreateEngine(5, 5, new RelaxRule());
        var snake = game.AddSnake(0, Direction.Down, null, new(2, 1), new(3, 1), new(3, 2), new(2, 2), new(1, 2));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(2, 2), snake.Head);
    }

    [Fact]
    public void Tick_DamTuongTrongBan_DiXuyenQua()
    {
        var game = TestHelpers.CreateEngine(5, 5, new RelaxRule());
        var snake = game.AddSnake(0, Direction.Right, null, new Point(1, 1));
        game.Walls.Add(new Point(2, 1));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(2, 1), snake.Head);
    }

    [Fact]
    public void Tick_HaiRanDamDau_KhongAiChetVaVanChoiTiep()
    {
        var game = TestHelpers.CreateEngine(10, 10, new RelaxRule());
        var a = game.AddSnake(0, Direction.Right, null, new Point(3, 5));
        var b = game.AddSnake(1, Direction.Left, null, new Point(5, 5));

        game.Tick();

        Assert.True(a.IsAlive);
        Assert.True(b.IsAlive);
        Assert.Equal(GameState.Playing, game.State);
    }

    [Fact]
    public void Tick_ChayLauTrenBanNho_KhongBaoGioThua()
    {
        var game = TestHelpers.CreateEngine(4, 4, new RelaxRule());
        game.AddSnake(0, Direction.Right, new ScriptedController(Direction.Down, Direction.Left, Direction.Up),
            new(1, 1), new(0, 1), new(0, 0), new(1, 0), new(2, 0));
        game.Walls.Add(new Point(3, 3));

        game.Tick(100);

        Assert.Equal(GameState.Playing, game.State);
    }
}

public class WallGrowRuleTests
{
    [Fact]
    public void Tick_AnMoi_MocMotOTuongXaDauRan()
    {
        var game = TestHelpers.CreateEngine(15, 15, new WallGrowRule());
        var snake = game.AddSnake(0, Direction.Right, null, new(5, 5), new(4, 5));
        game.Foods.Add(new Food(new Point(6, 5)));

        game.Tick();

        var wall = Assert.Single(game.Walls);
        Assert.True(Math.Max(Math.Abs(wall.X - snake.Head.X), Math.Abs(wall.Y - snake.Head.Y)) > 2);
        Assert.False(snake.Contains(wall));
    }

    [Fact]
    public void Tick_KhongAnMoi_KhongMocTuong()
    {
        var game = TestHelpers.CreateEngine(10, 10, new WallGrowRule());
        game.AddSnake(0, Direction.Right, null, new Point(2, 2));

        game.Tick(3);

        Assert.Empty(game.Walls);
    }

    [Fact]
    public void Tick_AnMoiDoc_KhongMocTuong()
    {
        var game = TestHelpers.CreateEngine(10, 10, new WallGrowRule());
        game.AddSnake(0, Direction.Right, null, new Point(2, 2));
        game.Foods.Add(PoisonRule.CreatePoison(new Point(3, 2)));

        game.Tick();

        Assert.Empty(game.Walls);
    }

    [Fact]
    public void Tick_KhongConOHopLe_KhongMocVaKhongLoi()
    {
        // Bàn 5×1: mọi ô đều trong vòng 2 ô quanh đầu rắn.
        var game = TestHelpers.CreateEngine(5, 1, new WallGrowRule());
        game.AddSnake(0, Direction.Right, null, new Point(1, 0));
        game.Foods.Add(new Food(new Point(2, 0)));

        game.Tick();

        Assert.Empty(game.Walls);
    }

    [Fact]
    public void Tick_CungSeed_TuongMocCungCho()
    {
        static Point Play()
        {
            var game = TestHelpers.CreateEngine(20, 20, new WallGrowRule());
            game.AddSnake(0, Direction.Right, null, new Point(5, 5));
            game.Foods.Add(new Food(new Point(6, 5)));
            game.Tick();
            return Assert.Single(game.Walls);
        }

        Assert.Equal(Play(), Play());
    }

    [Fact]
    public void Tick_TuongVuaMoc_RanDamVaoThiChet()
    {
        var game = TestHelpers.CreateEngine(15, 15, new WallGrowRule());
        var snake = game.AddSnake(0, Direction.Right, null, new Point(5, 5));
        game.Foods.Add(new Food(new Point(6, 5)));
        game.Tick();
        var wall = Assert.Single(game.Walls);

        // Dựng rắn thứ hai ngay cạnh ô tường mới, đi thẳng vào.
        var other = game.AddSnake(1, Direction.Right, null, new Point(wall.X - 1, wall.Y));
        game.Tick();

        Assert.False(other.IsAlive);
        Assert.True(snake.IsAlive);
    }
}

public class PoisonRuleTests
{
    [Fact]
    public void Tick_AnMoiThuong_ThemMotMoiDocXaDauRan()
    {
        var settings = new GameSettings { Width = 15, Height = 15, FoodCount = 1 };
        settings.Rules.Add(new PoisonRule());
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(0, Direction.Right, null, new(5, 5), new(4, 5));
        game.Foods.Add(new Food(new Point(6, 5)));

        game.Tick();

        var poison = Assert.Single(game.Foods, f => f.Type == FoodType.Poison);
        Assert.True(Math.Max(Math.Abs(poison.Position.X - snake.Head.X), Math.Abs(poison.Position.Y - snake.Head.Y)) > 2);
        // Mồi do spawner sinh vẫn đủ FoodCount. Mồi đó có thể là mồi thường hoặc mồi đặc biệt (vàng…).
        Assert.Single(game.Foods, f => !FoodSpawner.IsRuleManaged(f.Type));
    }

    [Fact]
    public void Tick_AnMoiDoc_ThuaVaKhongDuocDiem()
    {
        var game = TestHelpers.CreateEngine(10, 10, new PoisonRule());
        var snake = game.AddSnake(0, Direction.Right, null, new(3, 3), new(2, 3));
        game.Foods.Add(PoisonRule.CreatePoison(new Point(4, 3)));

        game.Tick();

        Assert.False(snake.IsAlive);
        Assert.Equal(0, snake.Score);
        Assert.Equal(2, snake.Length);
        Assert.Equal(GameState.GameOver, game.State);
    }

    [Fact]
    public void Tick_DaDuMoiDocToiDa_KhongThemNua()
    {
        var game = TestHelpers.CreateEngine(15, 15, new PoisonRule { MaxPoison = 2 });
        game.AddSnake(0, Direction.Right, null, new Point(5, 5));
        game.Foods.Add(new Food(new Point(6, 5)));
        game.Foods.Add(PoisonRule.CreatePoison(new Point(0, 0)));
        game.Foods.Add(PoisonRule.CreatePoison(new Point(14, 14)));

        game.Tick();

        Assert.Equal(2, game.Foods.Count(f => f.Type == FoodType.Poison));
    }

    [Fact]
    public void Tick_HaiNguoi_AnMoiDocThiNguoiKiaThang()
    {
        var game = TestHelpers.CreateEngine(10, 10, new PoisonRule());
        var a = game.AddSnake(0, Direction.Right, null, new Point(1, 1));
        var b = game.AddSnake(1, Direction.Right, null, new Point(1, 8));
        game.Foods.Add(PoisonRule.CreatePoison(new Point(2, 1)));
        GameOverEventArgs? ketThuc = null;
        game.GameOver += (_, e) => ketThuc = e;

        game.Tick();

        Assert.False(a.IsAlive);
        Assert.Same(b, ketThuc?.Winner);
    }
}

public class PortalRuleTests
{
    private static (Food A, Food B) AddPair(GameEngine game, Point a, Point b, int pairId = 1)
    {
        var foodA = new Food(a, FoodType.Portal) { PairId = pairId };
        var foodB = new Food(b, FoodType.Portal) { PairId = pairId };
        game.Foods.Add(foodA);
        game.Foods.Add(foodB);
        return (foodA, foodB);
    }

    [Fact]
    public void Start_SinhMotCapCongNgoaiMoiThuong()
    {
        var settings = new GameSettings { Width = 15, Height = 15, FoodCount = 1 };
        settings.Rules.Add(new PortalRule());
        var game = new GameEngine(settings, new Random(1));
        game.AddSnake(0, Direction.Right, null, new Point(2, 2));

        game.Start();

        var portals = game.Foods.Where(f => f.Type == FoodType.Portal).ToList();
        Assert.Equal(2, portals.Count);
        Assert.NotNull(portals[0].PairId);
        Assert.Equal(portals[0].PairId, portals[1].PairId);
        Assert.NotEqual(portals[0].Position, portals[1].Position);
        Assert.Single(game.Foods, f => !FoodSpawner.IsRuleManaged(f.Type));
    }

    [Fact]
    public void Tick_AnMotDauCong_DauRanHienRaODauKia()
    {
        var game = TestHelpers.CreateEngine(15, 15, new PortalRule());
        var snake = game.AddSnake(0, Direction.Right, null, new(2, 5), new(1, 5));
        var (a, b) = AddPair(game, new Point(3, 5), new Point(10, 2));
        game.Start(); // đã đủ 1 cặp nên không sinh thêm

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(10, 2), snake.Head);
        Assert.Equal(1, snake.Score);
        Assert.Equal(3, snake.Length);
        Assert.DoesNotContain(a, game.Foods);
        Assert.DoesNotContain(b, game.Foods);

        // Có cặp mới, không đè lên rắn.
        var portals = game.Foods.Where(f => f.Type == FoodType.Portal).ToList();
        Assert.Equal(2, portals.Count);
        Assert.Equal(portals[0].PairId, portals[1].PairId);
        Assert.All(portals, p => Assert.False(snake.Contains(p.Position)));

        // Tick sau đi tiếp theo hướng cũ từ đầu cổng bên kia.
        game.Foods.RemoveAll(f => f.Type == FoodType.Portal && f.Position == new Point(11, 2));
        game.Tick();
        Assert.Equal(new Point(11, 2), snake.Head);
    }

    [Fact]
    public void Tick_RanKhacVuaLaoVaoDauKia_KhongDichChuyen()
    {
        var game = TestHelpers.CreateEngine(15, 15, new PortalRule());
        var a = game.AddSnake(0, Direction.Right, null, new Point(2, 5));
        var b = game.AddSnake(1, Direction.Right, null, new Point(9, 2));
        AddPair(game, new Point(3, 5), new Point(10, 2));
        game.Start();

        game.Tick();

        Assert.True(a.IsAlive);
        Assert.True(b.IsAlive);
        Assert.Equal(new Point(3, 5), a.Head);
        Assert.Equal(new Point(10, 2), b.Head);
    }

    [Fact]
    public void Start_QuaCongMatBan_BiBoVaSinhCapMoi()
    {
        var game = TestHelpers.CreateEngine(15, 15, new PortalRule());
        game.AddSnake(0, Direction.Right, null, new Point(2, 2));
        var orphan = new Food(new Point(7, 7), FoodType.Portal) { PairId = 5 };
        game.Foods.Add(orphan);

        game.Start();

        Assert.DoesNotContain(orphan, game.Foods);
        Assert.Equal(2, game.Foods.Count(f => f.Type == FoodType.Portal));
    }

    [Fact]
    public void Start_BanQuaChat_KhongSinhCongVaKhongLoi()
    {
        var game = TestHelpers.CreateEngine(3, 1, new PortalRule());
        game.AddSnake(0, Direction.Right, null, new Point(1, 0));

        game.Start();

        Assert.Empty(game.Foods);
    }
}

public class MoreMultiSnakeTests
{
    [Fact]
    public void Tick_BaRanChetMotCon_VanChoiTiep()
    {
        var game = TestHelpers.CreateEngine(10, 10);
        var a = game.AddSnake(0, Direction.Right, null, new Point(9, 1));
        game.AddSnake(1, Direction.Right, null, new Point(1, 5));
        game.AddSnake(2, Direction.Right, null, new Point(1, 8));

        game.Tick();

        Assert.False(a.IsAlive);
        Assert.Equal(GameState.Playing, game.State);
    }

    [Fact]
    public void Tick_HaiNguoi_MotNguoiDamTuongTrongBan_NguoiKiaThang()
    {
        var game = TestHelpers.CreateEngine(10, 10, new ClassicRule());
        var a = game.AddSnake(0, Direction.Right, null, new Point(1, 1));
        var b = game.AddSnake(1, Direction.Right, null, new Point(1, 8));
        game.Walls.Add(new Point(2, 1));
        GameOverEventArgs? ketThuc = null;
        game.GameOver += (_, e) => ketThuc = e;

        game.Tick();

        Assert.False(a.IsAlive);
        Assert.Same(b, ketThuc?.Winner);
    }
}
