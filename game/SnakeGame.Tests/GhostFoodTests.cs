using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class GhostFoodTests
{
    [Fact]
    public void Create_MoiBongMa_CoHieuUng()
    {
        var food = FoodFactory.Create(FoodType.Ghost, new Point(1, 1), new GameSettings());

        Assert.Equal(FoodType.Ghost, food.Type);
        Assert.Equal(1, food.Points);
        Assert.NotNull(food.Effect);
    }

    [Fact]
    public void Tick_AnMoiBongMa_CoHieuUngDungThoiHan()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(1, 1));
        game.Foods.Add(FoodFactory.Create(FoodType.Ghost, new Point(2, 1), game.Settings));

        game.Tick();

        var ghost = snake.GetEffect<GhostEffect>();
        Assert.NotNull(ghost);
        Assert.Equal(GhostEffect.DurationTicksFor(game.Settings), ghost.RemainingTicks);
    }

    [Fact]
    public void Tick_TuCanKhiLaBongMa_DiXuyenThan()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new(2, 2), new(2, 3), new(3, 3), new(3, 2), new(3, 1));
        game.AddEffect(snake, new GhostEffect(5));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(3, 2), snake.Head);
    }

    [Theory]
    [InlineData(Direction.Right, 4, 2, 0, 2)]
    [InlineData(Direction.Up, 2, 0, 2, 4)]
    public void Tick_DungCanhKhiLaBongMa_XuatHienCanhDoiDien(Direction dir, int x, int y, int ex, int ey)
    {
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule());
        var snake = new Snake(0, new[] { new Point(x, y) }, dir);
        game.AddSnake(snake);
        game.AddEffect(snake, new GhostEffect(5));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(ex, ey), snake.Head);
    }

    [Fact]
    public void Tick_TuongTrongBanKhiLaBongMa_DiXuyen()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new Point(3, 3));
        game.Walls.Add(new Point(4, 3));
        game.AddEffect(snake, new GhostEffect(5));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(4, 3), snake.Head);
    }

    [Fact]
    public void Tick_XuyenCanhRoiTrungTuongTrongBan_VanDiXuyen()
    {
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule());
        var snake = game.AddSnake(0, Direction.Right, null, new Point(4, 2));
        game.Walls.Add(new Point(0, 2));
        game.AddEffect(snake, new GhostEffect(5));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(0, 2), snake.Head);
    }

    [Fact]
    public void Tick_DiXuyenThanRanKhac()
    {
        var game = TestHelpers.CreateEngine();
        var p1 = game.AddSnake(0, Direction.Right, null, new(4, 5), new(3, 5));
        var p2 = game.AddSnake(1, Direction.Up, null, new(5, 4), new(5, 5), new(5, 6));
        game.AddEffect(p1, new GhostEffect(5));

        game.Tick();

        Assert.True(p1.IsAlive);
        Assert.True(p2.IsAlive);
        Assert.Equal(new Point(5, 5), p1.Head);
    }

    [Fact]
    public void Tick_RanKhacDamVaoRanBongMa_VanChet()
    {
        var game = TestHelpers.CreateEngine();
        var p1 = game.AddSnake(0, Direction.Right, null, new(4, 5), new(3, 5));
        var p2 = game.AddSnake(1, Direction.Up, null, new(5, 4), new(5, 5), new(5, 6));
        game.AddEffect(p2, new GhostEffect(5));

        game.Tick();

        Assert.False(p1.IsAlive);
    }

    [Fact]
    public void Tick_HetBongMa_DungTuongThiChet()
    {
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule());
        var snake = game.AddSnake(0, Direction.Right, null, new Point(2, 2));
        game.AddEffect(snake, new GhostEffect(1));

        game.Tick(); // (3,2), bóng ma hết hạn sau tick này
        Assert.False(snake.HasEffect<GhostEffect>());

        game.Tick(); // (4,2)
        game.Tick(); // đụng tường

        Assert.False(snake.IsAlive);
    }

    [Fact]
    public void Tick_HetBongMaKhiDauNamTrongThan_KhongChetNgay()
    {
        // Rắn bóng ma đi xuyên vào giữa thân ở tick 1 rồi hết hạn; tick 2 đầu đi ra ô trống nên vẫn sống.
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new(2, 2), new(2, 3), new(3, 3), new(3, 2), new(3, 1));
        game.AddEffect(snake, new GhostEffect(1));

        game.Tick(2);

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(4, 2), snake.Head);
    }

    [Fact]
    public void DurationTicksFor_NamGiay()
    {
        Assert.Equal(34, GhostEffect.DurationTicksFor(new GameSettings { Interval = 150 }));
    }

    [Fact]
    public void MacDinh_BatDuNamLoaiMoiDacBiet()
    {
        Assert.Equal(
            new[] { FoodType.Gold, FoodType.Lightning, FoodType.Ice, FoodType.Shield, FoodType.Ghost },
            new GameSettings().SpecialFoods);
    }

    [Theory]
    [InlineData(FoodType.Gold)]
    [InlineData(FoodType.Lightning)]
    [InlineData(FoodType.Ice)]
    [InlineData(FoodType.Shield)]
    [InlineData(FoodType.Ghost)]
    public void Create_MoiLoaiDacBietMacDinh_DeuTaoDuoc(FoodType type)
    {
        var food = FoodFactory.Create(type, new Point(0, 0), new GameSettings());

        Assert.Equal(type, food.Type);
        Assert.False(FoodSpawner.IsRuleManaged(food.Type));
    }
}
