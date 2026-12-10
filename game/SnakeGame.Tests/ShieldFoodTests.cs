using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class ShieldFoodTests
{
    [Fact]
    public void Create_MoiKhien_CoHieuUng()
    {
        var food = FoodFactory.Create(FoodType.Shield, new Point(1, 1), new GameSettings());

        Assert.Equal(FoodType.Shield, food.Type);
        Assert.Equal(1, food.Points);
        Assert.NotNull(food.Effect);
    }

    [Fact]
    public void Tick_AnMoiKhien_CoKhien()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(1, 1));
        game.Foods.Add(FoodFactory.Create(FoodType.Shield, new Point(2, 1), game.Settings));

        game.Tick();

        Assert.True(snake.HasEffect<ShieldEffect>());
    }

    [Fact]
    public void Tick_DungTuongCoKhien_KhongChetDungYenVaMatKhien()
    {
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule());
        var snake = game.AddSnake(0, Direction.Right, null, new(4, 2), new(3, 2));
        game.AddEffect(snake, new ShieldEffect());

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new[] { new Point(4, 2), new Point(3, 2) }, snake.Body);
        Assert.False(snake.HasEffect<ShieldEffect>());
        Assert.Equal(GameState.Playing, game.State);
    }

    [Fact]
    public void Tick_SauKhiKhienVo_DoiHuongKipThiSong()
    {
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule());
        var controller = new ScriptedController(null, Direction.Down);
        var snake = game.AddSnake(0, Direction.Right, controller, new(4, 2), new(3, 2));
        game.AddEffect(snake, new ShieldEffect());

        game.Tick(2);

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(4, 3), snake.Head);
    }

    [Fact]
    public void Tick_KhienVo_BatTu2Giay_DungYenChoDoiHuong()
    {
        // Interval 150 ms: 2 giây = ceil(13,3) = 14 tick bất tử.
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule());
        var snake = game.AddSnake(0, Direction.Right, null, new(4, 2), new(3, 2));
        game.AddEffect(snake, new ShieldEffect());

        game.Tick();
        var invincible = Assert.Single(snake.Effects.OfType<InvincibleEffect>());
        Assert.Equal(14, invincible.DurationTicks);

        // Cứ đâm tường mãi trong lúc bất tử: không chết, đứng yên tại chỗ.
        game.Tick(10);
        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(4, 2), snake.Head);
        Assert.True(snake.HasEffect<InvincibleEffect>());
    }

    [Fact]
    public void Tick_HetBatTuMaVanKhongDoiHuongThiChet()
    {
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule());
        var snake = game.AddSnake(0, Direction.Right, null, new(4, 2), new(3, 2));
        game.AddEffect(snake, new ShieldEffect());

        game.Tick(20);

        Assert.False(snake.IsAlive);
        Assert.False(snake.HasEffect<InvincibleEffect>());
    }

    [Fact]
    public void Tick_DangBatTu_DoiHuongThiDiTiepBinhThuong()
    {
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule());
        var controller = new ScriptedController(null, null, null, Direction.Down, null);
        var snake = game.AddSnake(0, Direction.Right, controller, new(4, 2), new(3, 2));
        game.AddEffect(snake, new ShieldEffect());

        game.Tick(5);

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(4, 4), snake.Head);
    }

    [Fact]
    public void Tick_TuCanCoKhien_KhongChet()
    {
        // Đầu (2, 2) sang phải vào (3, 2) là đốt giữa thân.
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new(2, 2), new(2, 3), new(3, 3), new(3, 2), new(3, 1));
        game.AddEffect(snake, new ShieldEffect());

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(2, 2), snake.Head);
        Assert.Equal(5, snake.Length);
    }

    [Fact]
    public void Tick_DamTuongTrongBanCoKhien_KhongChet()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(3, 3));
        game.Walls.Add(new Point(4, 3));
        game.AddEffect(snake, new ShieldEffect());

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(3, 3), snake.Head);
    }

    [Fact]
    public void Tick_KhienDoVaCham_KhongAnMoiODoDinhVao()
    {
        // Rắn tự cắn vào ô (3, 2) có mồi; khiên đỡ nên rắn đứng yên và mồi vẫn còn đó.
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new(2, 2), new(2, 3), new(3, 3), new(3, 2), new(3, 1));
        game.AddEffect(snake, new ShieldEffect());
        var food = new Food(new Point(3, 2));
        game.Foods.Add(food);

        game.Tick();

        Assert.Contains(food, game.Foods);
        Assert.Equal(0, snake.Score);
    }

    [Fact]
    public void Tick_DamVaoRanCoKhien_RanKiaVanChet()
    {
        // p1 không khiên đâm vào thân p2 có khiên: khiên chỉ bảo vệ chủ của nó.
        var game = TestHelpers.CreateEngine();
        var p1 = game.AddSnake(0, Direction.Right, null, new(4, 5), new(3, 5));
        var p2 = game.AddSnake(1, Direction.Up, null, new(5, 4), new(5, 5), new(5, 6));
        game.AddEffect(p2, new ShieldEffect());

        game.Tick();

        Assert.False(p1.IsAlive);
        Assert.True(p2.HasEffect<ShieldEffect>());
    }

    [Fact]
    public void Tick_RanCoKhienDungYen_RanKhacDamVaoDauNoThiChet()
    {
        // p1 có khiên đâm tường nên đứng yên ở (4, 0); p2 đi lên vào đúng ô đầu p1 ⇒ p2 đâm thân, p1 sống.
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule());
        var p1 = game.AddSnake(0, Direction.Right, null, new(4, 0), new(3, 0));
        var p2 = game.AddSnake(1, Direction.Up, null, new(4, 1), new(4, 2));
        game.AddEffect(p1, new ShieldEffect());

        game.Tick();

        Assert.True(p1.IsAlive);
        Assert.False(p2.IsAlive);
    }

    [Fact]
    public void Tick_KhienKhongHetHanTheoThoiGian()
    {
        var game = new GameEngine(new GameSettings { Width = 500, Height = 1, FoodCount = 0 }, new Random(1));
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.AddEffect(snake, new ShieldEffect());

        game.Tick(400);

        Assert.True(snake.HasEffect<ShieldEffect>());
    }

    [Fact]
    public void AddEffect_AnThemKhien_KhongCongDon()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(1, 1));

        game.AddEffect(snake, new ShieldEffect());
        game.AddEffect(snake, new ShieldEffect());

        Assert.Single(snake.Effects);
    }

    [Fact]
    public void MacDinh_BatMoiKhien()
    {
        Assert.Contains(FoodType.Shield, new GameSettings().SpecialFoods);
    }
}
