using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

// Đi qua mép bàn ở chế độ xuyên cạnh không phải va chạm: khiên không bị vỡ (trước đây engine hỏi khiên trước rule).
public class WrapEdgeTests
{
    [Fact]
    public void KhongVien_CoKhien_QuaMep_SangCanhDoiDien_KhienConNguyen()
    {
        var game = TestHelpers.CreateEngine(5, 5, new BorderlessRule());
        var snake = game.AddSnake(0, Direction.Right, null, new Point(4, 2));
        game.AddEffect(snake, new ShieldEffect());

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(0, 2), snake.Head);
        Assert.True(snake.HasEffect<ShieldEffect>());
        Assert.False(snake.HasEffect<InvincibleEffect>());
    }

    [Fact]
    public void ThuGian_CoKhien_QuaMep_KhienConNguyen()
    {
        var game = TestHelpers.CreateEngine(5, 5, new RelaxRule());
        var snake = game.AddSnake(0, Direction.Up, null, new Point(2, 0));
        game.AddEffect(snake, new ShieldEffect());

        game.Tick();

        Assert.Equal(new Point(2, 4), snake.Head);
        Assert.True(snake.HasEffect<ShieldEffect>());
    }

    [Fact]
    public void CoDien_CoKhien_DamMep_KhienVanDo()
    {
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule());
        var snake = game.AddSnake(0, Direction.Right, null, new Point(4, 2));
        game.AddEffect(snake, new ShieldEffect());

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.False(snake.HasEffect<ShieldEffect>());
        Assert.Equal(new Point(4, 2), snake.Head);
    }
}
