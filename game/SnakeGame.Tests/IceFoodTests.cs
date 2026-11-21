using SnakeGame.Core;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests;

public class IceFoodTests
{
    private static GameEngine CreateEngine(int width = 30, int height = 10)
    {
        var settings = new GameSettings
        {
            Width = width, Height = height, FoodCount = 0, Interval = 150, SpeedUpEvery = 0,
        };
        return new GameEngine(settings, new Random(1));
    }

    private static Food Ice(GameEngine game, int x, int y) =>
        FoodFactory.Create(FoodType.Ice, new Point(x, y), game.Settings);

    [Fact]
    public void Create_MoiBang_CoHieuUng()
    {
        var food = FoodFactory.Create(FoodType.Ice, new Point(1, 1), new GameSettings());

        Assert.Equal(FoodType.Ice, food.Type);
        Assert.Equal(1, food.Points);
        Assert.IsType<IceFoodEffect>(food.Effect);
    }

    [Fact]
    public void Tick_ChoiMotMinh_AnBangThiVanChamLai()
    {
        var game = CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.Foods.Add(Ice(game, 1, 0));

        game.Tick();

        Assert.True(snake.HasEffect<IceEffect>());
        Assert.Equal(225, game.Interval); // 150 × 1,5
    }

    [Fact]
    public void Tick_ChoiMotMinh_HetBangThiTocDoTroLai()
    {
        var game = CreateEngine(width: 100, height: 1);
        var snake = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        game.Foods.Add(Ice(game, 1, 0));
        game.Tick();
        int han = snake.GetEffect<IceEffect>()!.RemainingTicks;

        game.Tick(han);

        Assert.False(snake.HasEffect<IceEffect>());
        Assert.Equal(150, game.Interval);
    }

    [Fact]
    public void Tick_HaiNguoi_AnBangThiDoiThuBiDongBangConMinhKhong()
    {
        var game = CreateEngine();
        var p1 = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        var p2 = game.AddSnake(1, Direction.Right, null, new Point(0, 5));
        game.Foods.Add(Ice(game, 1, 0));

        game.Tick();

        Assert.True(p2.HasEffect<FrozenEffect>());
        Assert.True(GameEngine.IsFrozen(p2));
        Assert.False(p1.HasEffect<FrozenEffect>());
        Assert.False(p1.HasEffect<IceEffect>());
        Assert.Equal(150, game.Interval); // Đóng băng không làm chậm cả ván.
    }

    [Fact]
    public void Tick_BiDongBang_DungYenVaBoQuaPhim()
    {
        var game = CreateEngine();
        game.AddSnake(0, Direction.Right, null, new Point(10, 0));
        var controller = new ScriptedController(Direction.Down, Direction.Down);
        var p2 = game.AddSnake(1, Direction.Right, controller, new Point(5, 5), new Point(4, 5));
        game.AddEffect(p2, new FrozenEffect(2));

        game.Tick(2);

        Assert.Equal(new[] { new Point(5, 5), new Point(4, 5) }, p2.Body);
        Assert.Equal(Direction.Right, p2.Direction);
        Assert.True(p2.IsAlive);
    }

    [Fact]
    public void Tick_HetDongBang_DiTiepTheoHuongCu()
    {
        var game = CreateEngine();
        game.AddSnake(0, Direction.Right, null, new Point(10, 0));
        var p2 = game.AddSnake(1, Direction.Right, null, new Point(5, 5), new Point(4, 5));
        game.AddEffect(p2, new FrozenEffect(2));

        game.Tick(3);

        Assert.False(GameEngine.IsFrozen(p2));
        Assert.Equal(new Point(6, 5), p2.Head);
    }

    [Fact]
    public void Tick_DamVaoRanDongBang_ThiChetConRanDongBangSong()
    {
        // p1 đi sang phải vào (5, 5) là đầu của p2 đang đứng yên.
        var game = CreateEngine();
        var p1 = game.AddSnake(0, Direction.Right, null, new Point(4, 5), new Point(3, 5));
        var p2 = game.AddSnake(1, Direction.Up, null, new Point(5, 5), new Point(5, 6));
        game.AddEffect(p2, new FrozenEffect(5));

        game.Tick();

        Assert.False(p1.IsAlive);
        Assert.True(p2.IsAlive);
        Assert.Equal(GameState.GameOver, game.State);
    }

    [Fact]
    public void Tick_DamVaoDuoiRanDongBang_VanChetViDuoiKhongDoiDi()
    {
        // Bình thường đi vào ô đuôi rắn khác là hợp lệ vì đuôi dời đi; rắn đóng băng thì đuôi đứng yên.
        var game = CreateEngine();
        var p1 = game.AddSnake(0, Direction.Right, null, new Point(4, 6), new Point(3, 6));
        var p2 = game.AddSnake(1, Direction.Up, null, new Point(5, 4), new Point(5, 5), new Point(5, 6));
        game.AddEffect(p2, new FrozenEffect(5));

        game.Tick();

        Assert.False(p1.IsAlive);
    }

    [Fact]
    public void Tick_DoiThuDaChet_AnBangThiLamChamThayVi()
    {
        var game = CreateEngine();
        var p1 = game.AddSnake(0, Direction.Right, null, new Point(0, 0));
        var p2 = game.AddSnake(1, Direction.Right, null, new Point(0, 5));
        var p3 = game.AddSnake(2, Direction.Right, null, new Point(0, 8));
        game.KillSnake(p2);
        game.KillSnake(p3);
        // Hết ván khi chỉ còn một rắn, nên gọi thẳng hiệu ứng thay vì Tick.
        new IceFoodEffect().Apply(game, p1, Ice(game, 1, 0));

        Assert.True(p1.HasEffect<IceEffect>());
        Assert.False(p2.HasEffect<FrozenEffect>());
    }

    [Fact]
    public void DurationTicksFor_QuyRaGiayThat()
    {
        var settings = new GameSettings { Interval = 150 };

        Assert.Equal(23, IceEffect.DurationTicksFor(settings));   // 5 giây ở 225 ms/tick
        Assert.Equal(14, FrozenEffect.DurationTicksFor(settings)); // 2 giây ở 150 ms/tick
    }

    [Fact]
    public void MacDinh_BatMoiBang()
    {
        Assert.Contains(FoodType.Ice, new GameSettings().SpecialFoods);
    }
}
