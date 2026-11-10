using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class GameEngineTests
{
    [Fact]
    public void Tick_KhongDoiHuong_RanDiThangMotO()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5), new(1, 5));

        game.Tick();

        Assert.Equal(new[] { new Point(4, 5), new Point(3, 5), new Point(2, 5) }, snake.Body);
        Assert.True(snake.IsAlive);
    }

    [Fact]
    public void Tick_ControllerDoiHuong_RanReTheoHuongMoi()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, new ScriptedController(Direction.Down), new(3, 5), new(2, 5), new(1, 5));

        game.Tick();

        Assert.Equal(Direction.Down, snake.Direction);
        Assert.Equal(new Point(3, 6), snake.Head);
        Assert.Equal(3, snake.Length);
    }

    [Theory]
    [InlineData(Direction.Right, Direction.Left)]
    [InlineData(Direction.Left, Direction.Right)]
    [InlineData(Direction.Up, Direction.Down)]
    [InlineData(Direction.Down, Direction.Up)]
    public void Tick_LenhQuayDau180_BiBoQua(Direction dangDi, Direction lenh)
    {
        var game = TestHelpers.CreateEngine();
        var snake = new Snake(0, new Point(5, 5), dangDi, 3) { Controller = new ScriptedController(lenh) };
        game.AddSnake(snake);

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(dangDi, snake.Direction);
        Assert.Equal(new Point(5, 5).Move(dangDi), snake.Head);
    }

    [Fact]
    public void Tick_LenhQuayDauRoiReHopLe_LenhSauVanDuocNhan()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, new ScriptedController(Direction.Left, Direction.Up), new(3, 5), new(2, 5));

        game.Tick(2);

        Assert.Equal(new Point(4, 4), snake.Head);
    }

    [Fact]
    public void Tick_DungTuong_RanChetVaHetVan()
    {
        var game = TestHelpers.CreateEngine(5, 5, new ClassicRule());
        var snake = game.AddSnake(0, Direction.Right, null, new(4, 2), new(3, 2));
        GameOverEventArgs? ketThuc = null;
        game.GameOver += (_, e) => ketThuc = e;

        game.Tick();

        Assert.False(snake.IsAlive);
        Assert.Equal(new Point(4, 2), snake.Head);
        Assert.Equal(GameState.GameOver, game.State);
        Assert.NotNull(ketThuc);
        Assert.Null(ketThuc.Winner);
    }

    [Fact]
    public void Tick_DungTuongKhongCoRuleNao_VanChet()
    {
        var game = TestHelpers.CreateEngine(5, 5);
        var snake = game.AddSnake(0, Direction.Up, null, new(2, 0), new(2, 1));

        game.Tick();

        Assert.False(snake.IsAlive);
    }

    [Fact]
    public void Tick_CanVaoThanMinh_RanChet()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(
            0,
            Direction.Right,
            new ScriptedController(Direction.Down, Direction.Left, Direction.Up),
            new(5, 5), new(4, 5), new(3, 5), new(2, 5), new(1, 5));

        game.Tick(3);

        Assert.False(snake.IsAlive);
        Assert.Equal(GameState.GameOver, game.State);
    }

    [Fact]
    public void Tick_DiVaoODuoiCuKhiKhongAnMoi_HopLe()
    {
        // Rắn cuộn thành hình vuông 2×2, đầu (1,1) đi xuống ô đuôi (1,2).
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Left, new ScriptedController(Direction.Down), new(1, 1), new(2, 1), new(2, 2), new(1, 2));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new[] { new Point(1, 2), new Point(1, 1), new Point(2, 1), new Point(2, 2) }, snake.Body);
    }

    [Fact]
    public void Tick_DiVaoODuoiCuKhiDangMocDai_RanChet()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Left, new ScriptedController(Direction.Down), new(1, 1), new(2, 1), new(2, 2), new(1, 2));
        snake.Grow();

        game.Tick();

        Assert.False(snake.IsAlive);
    }

    [Fact]
    public void Tick_AnMoi_DaiThemMotDotVaCongDiem()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5), new(1, 5));
        var moi = new Food(new Point(4, 5));
        game.Foods.Add(moi);
        FoodEatenEventArgs? anMoi = null;
        ScoreChangedEventArgs? doiDiem = null;
        game.FoodEaten += (_, e) => anMoi = e;
        game.ScoreChanged += (_, e) => doiDiem = e;

        game.Tick();

        Assert.Equal(new[] { new Point(4, 5), new Point(3, 5), new Point(2, 5), new Point(1, 5) }, snake.Body);
        Assert.Equal(1, snake.Score);
        Assert.Empty(game.Foods);
        Assert.Same(moi, anMoi?.Food);
        Assert.Same(snake, anMoi?.Snake);
        Assert.Equal(1, doiDiem?.Score);

        // Tick sau không ăn gì thì giữ nguyên độ dài.
        game.Tick();
        Assert.Equal(4, snake.Length);
    }

    [Fact]
    public void Tick_AnMoiCoNhieuDot_MocDanQuaCacTick()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5));
        game.Foods.Add(new Food(new Point(4, 5)) { Growth = 3 });

        game.Tick();
        Assert.Equal(3, snake.Length);

        game.Tick(3);
        Assert.Equal(5, snake.Length);
    }

    [Fact]
    public void Tick_KhiTamDung_RanDungYen()
    {
        var game = TestHelpers.CreateEngine();
        var snake = game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5));

        game.Pause();
        game.Tick();
        Assert.Equal(GameState.Paused, game.State);
        Assert.Equal(new Point(3, 5), snake.Head);

        game.TogglePause();
        game.Tick();
        Assert.Equal(GameState.Playing, game.State);
        Assert.Equal(new Point(4, 5), snake.Head);
    }

    [Fact]
    public void Tick_SauKhiHetVan_KhongLamGiNua()
    {
        var game = TestHelpers.CreateEngine(5, 5);
        var snake = game.AddSnake(0, Direction.Right, null, new Point(4, 2));
        int soLanKetThuc = 0;
        game.GameOver += (_, _) => soLanKetThuc++;

        game.Tick(3);

        Assert.Equal(1, soLanKetThuc);
        Assert.Equal(new Point(4, 2), snake.Head);
    }

    [Fact]
    public void Tick_RuleNhanXuLyVaChamTuong_RanSongVaDiTheoONextHeadMoi()
    {
        var game = TestHelpers.CreateEngine(5, 5, new DiXuyenTuongGia());
        var snake = game.AddSnake(0, Direction.Right, null, new(4, 2), new(3, 2));

        game.Tick();

        Assert.True(snake.IsAlive);
        Assert.Equal(new Point(0, 2), snake.Head);
    }

    [Fact]
    public void Tick_GoiCacHamCuaRuleDungLuc()
    {
        var rule = new RuleDem();
        var game = TestHelpers.CreateEngine(10, 10, rule);
        game.AddSnake(0, Direction.Right, null, new(3, 5), new(2, 5));
        game.Foods.Add(new Food(new Point(4, 5)));

        game.Tick(2);

        Assert.Equal(1, rule.SoLanStart);
        Assert.Equal(2, rule.SoLanTick);
        Assert.Equal(1, rule.SoLanAnMoi);
    }

    [Fact]
    public void AddSnake_ViTriMacDinh_NamTrongBanVaKhongChongNhau()
    {
        var game = TestHelpers.CreateEngine(15, 10);
        for (int i = 0; i < 4; i++)
        {
            game.AddSnake(controller: null);
        }

        var tatCaDot = game.Snakes.SelectMany(s => s.Body).ToList();
        Assert.All(tatCaDot, p => Assert.True(game.Grid.Contains(p)));
        Assert.Equal(tatCaDot.Count, tatCaDot.Distinct().Count());
        Assert.Equal(new[] { 0, 1, 2, 3 }, game.Snakes.Select(s => s.Id));
    }

    // Giống Không viền nhưng chỉ cho cạnh phải, đủ để thử điểm móc OnCollision.
    private sealed class DiXuyenTuongGia : IGameRule
    {
        public string Ten => "Đi xuyên tường (giả)";

        public bool OnCollision(GameEngine game, Snake snake, Collision collision)
        {
            if (collision.Type != CollisionType.Wall)
            {
                return false;
            }

            snake.NextHead = new Point(0, collision.Position.Y);
            return true;
        }
    }

    private sealed class RuleDem : IGameRule
    {
        public int SoLanStart { get; private set; }

        public int SoLanTick { get; private set; }

        public int SoLanAnMoi { get; private set; }

        public string Ten => "Đếm";

        public void OnStart(GameEngine game) => SoLanStart++;

        public void OnTick(GameEngine game) => SoLanTick++;

        public void OnFoodEaten(GameEngine game, Snake snake, Food food) => SoLanAnMoi++;
    }
}
