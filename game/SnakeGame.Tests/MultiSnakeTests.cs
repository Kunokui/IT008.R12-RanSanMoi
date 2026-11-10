using SnakeGame.Core;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests;

public class MultiSnakeTests
{
    [Fact]
    public void Tick_HaiRanCungVaoMotO_CaHaiChet()
    {
        var game = TestHelpers.CreateEngine();
        var a = game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5));
        var b = game.AddSnake(1, Direction.Left, null, new(5, 5), new(6, 5));
        GameOverEventArgs? ketThuc = null;
        game.GameOver += (_, e) => ketThuc = e;

        game.Tick();

        Assert.False(a.IsAlive);
        Assert.False(b.IsAlive);
        Assert.Equal(GameState.GameOver, game.State);
        Assert.Null(ketThuc?.Winner);
    }

    [Fact]
    public void Tick_HaiRanDoiChoDauChoNhau_CaHaiChetViDamDau()
    {
        var game = TestHelpers.CreateEngine();
        var a = game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5));
        var b = game.AddSnake(1, Direction.Left, null, new(4, 5), new(5, 5));
        var kieuVaCham = new List<CollisionType>();
        game.Rules.Add(new GhiVaCham(kieuVaCham));

        game.Tick();

        Assert.False(a.IsAlive);
        Assert.False(b.IsAlive);
        Assert.Equal(new[] { CollisionType.HeadOn, CollisionType.HeadOn }, kieuVaCham);
    }

    [Fact]
    public void Tick_DamVaoThanRanKhac_ChiRanDamChet()
    {
        var game = TestHelpers.CreateEngine();
        // a đi xuống, đâm vào giữa thân b đang nằm ngang ở hàng 5.
        var a = game.AddSnake(0, Direction.Down, null, new(4, 4), new(4, 3));
        var b = game.AddSnake(1, Direction.Left, null, new(3, 5), new(4, 5), new(5, 5));
        GameOverEventArgs? ketThuc = null;
        game.GameOver += (_, e) => ketThuc = e;

        game.Tick();

        Assert.False(a.IsAlive);
        Assert.True(b.IsAlive);
        Assert.Same(b, ketThuc?.Winner);
    }

    [Fact]
    public void Tick_DiVaoODuoiRanKhacKhiRanDoKhongAnMoi_HopLe()
    {
        var game = TestHelpers.CreateEngine();
        // a đuổi theo đuôi b.
        var a = game.AddSnake(0, Direction.Right, null, new(2, 5), new(1, 5));
        var b = game.AddSnake(1, Direction.Right, null, new(5, 5), new(4, 5), new(3, 5));

        game.Tick();

        Assert.True(a.IsAlive);
        Assert.True(b.IsAlive);
        Assert.Equal(new Point(3, 5), a.Head);
    }

    [Fact]
    public void Tick_DiVaoODuoiRanKhacKhiRanDoAnMoi_RanDiSauChet()
    {
        var game = TestHelpers.CreateEngine();
        var a = game.AddSnake(0, Direction.Right, null, new(2, 5), new(1, 5));
        var b = game.AddSnake(1, Direction.Right, null, new(5, 5), new(4, 5), new(3, 5));
        game.Foods.Add(new Food(new Point(6, 5)));

        game.Tick();

        Assert.False(a.IsAlive);
        Assert.True(b.IsAlive);
        Assert.Equal(4, b.Length);
    }

    [Fact]
    public void Tick_HaiRanCungLaoVaoMotMoi_KhongAiDuocDiemVaMoiConNguyen()
    {
        var game = TestHelpers.CreateEngine();
        var a = game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5));
        var b = game.AddSnake(1, Direction.Left, null, new(5, 5), new(6, 5));
        game.Foods.Add(new Food(new Point(4, 5)));

        game.Tick();

        Assert.Equal(0, a.Score);
        Assert.Equal(0, b.Score);
        Assert.Single(game.Foods);
    }

    [Fact]
    public void Tick_RanDaChet_KhongConLaChuongNgai()
    {
        var game = TestHelpers.CreateEngine();
        var a = game.AddSnake(0, Direction.Down, null, new(4, 4), new(4, 3));
        var b = game.AddSnake(1, Direction.Left, null, new(3, 5), new(4, 5), new(5, 5));
        var c = game.AddSnake(2, Direction.Right, null, new Point(0, 8));
        game.KillSnake(b);

        game.Tick();

        Assert.True(a.IsAlive);
        Assert.Equal(new Point(4, 5), a.Head);
        Assert.Equal(new Point(3, 5), b.Head); // rắn chết đứng yên
        Assert.True(c.IsAlive);
    }

    private sealed class GhiVaCham : Core.Modes.IGameRule
    {
        private readonly List<CollisionType> _ghi;

        public GhiVaCham(List<CollisionType> ghi) => _ghi = ghi;

        public string Ten => "Ghi va chạm";

        public bool OnCollision(GameEngine game, Snake snake, Collision collision)
        {
            _ghi.Add(collision.Type);
            return false;
        }
    }
}
