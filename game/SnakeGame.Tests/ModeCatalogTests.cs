using SnakeGame.Core;
using SnakeGame.Core.Modes;

namespace SnakeGame.Tests;

public class ModeCatalogTests
{
    [Fact]
    public void All_CoDuMoiCheDo_VaRuleCungTen()
    {
        Assert.Equal(Enum.GetValues<GameMode>().Length, ModeCatalog.All.Count);
        Assert.All(ModeCatalog.All, info => Assert.Equal(info.Ten, info.CreateRule().Ten));
    }

    [Fact]
    public void CreateRule_MoiLanTaoDoiTuongMoi()
    {
        var info = ModeCatalog.Get(GameMode.WallGrow);

        Assert.NotSame(info.CreateRule(), info.CreateRule());
    }

    [Theory]
    [InlineData(GameMode.Classic, GameMode.Borderless, true)]
    [InlineData(GameMode.Borderless, GameMode.Classic, true)]
    [InlineData(GameMode.Classic, GameMode.Relax, true)]
    [InlineData(GameMode.Borderless, GameMode.Relax, true)]
    [InlineData(GameMode.Relax, GameMode.Poison, true)]
    [InlineData(GameMode.Borderless, GameMode.WallGrow, false)]
    [InlineData(GameMode.WallGrow, GameMode.Poison, false)]
    [InlineData(GameMode.Relax, GameMode.Portal, false)]
    [InlineData(GameMode.Boss, GameMode.Relax, true)]
    [InlineData(GameMode.Boss, GameMode.Borderless, false)]
    public void Conflicts_DoiXung(GameMode a, GameMode b, bool expected)
    {
        Assert.Equal(expected, ModeCatalog.Conflicts(a, b));
        Assert.Equal(expected, ModeCatalog.Conflicts(b, a));
    }

    [Fact]
    public void GetBlocked_ChonKhongVien_LamMoCoDienVaThuGian()
    {
        var blocked = ModeCatalog.GetBlocked(new[] { GameMode.Borderless });

        Assert.Equal(new[] { GameMode.Classic, GameMode.Relax }, blocked);
    }

    [Fact]
    public void GetBlocked_ChonThuGian_LamMoCaMoiDocVaDanhBoss()
    {
        var blocked = ModeCatalog.GetBlocked(new[] { GameMode.Relax, GameMode.WallGrow });

        Assert.Equal(new[] { GameMode.Classic, GameMode.Borderless, GameMode.Poison, GameMode.Boss }, blocked);
    }

    [Fact]
    public void CreateRules_SapTheoThuTuChuan_VaBoTrung()
    {
        var rules = ModeCatalog.CreateRules(new[]
        {
            GameMode.Poison, GameMode.Borderless, GameMode.Portal, GameMode.Poison, GameMode.WallGrow,
        });

        Assert.Collection(
            rules,
            r => Assert.IsType<BorderlessRule>(r),
            r => Assert.IsType<PortalRule>(r),
            r => Assert.IsType<WallGrowRule>(r),
            r => Assert.IsType<PoisonRule>(r));
    }

    [Fact]
    public void CreateRules_HaiCheDoXungDot_BaoLoi()
    {
        var ex = Assert.Throws<ArgumentException>(
            () => ModeCatalog.CreateRules(new[] { GameMode.Classic, GameMode.Borderless }));

        Assert.Contains("Cổ điển", ex.Message);
        Assert.Contains("Không viền", ex.Message);
    }

    [Fact]
    public void Apply_ThayRuleCuTrongSettings()
    {
        var settings = new GameSettings();
        settings.Rules.Add(new ClassicRule());

        ModeCatalog.Apply(settings, new[] { GameMode.Borderless, GameMode.WallGrow });

        Assert.Collection(
            settings.Rules,
            r => Assert.IsType<BorderlessRule>(r),
            r => Assert.IsType<WallGrowRule>(r));
    }

    [Fact]
    public void Apply_XungDot_GiuNguyenRuleCu()
    {
        var settings = new GameSettings();
        settings.Rules.Add(new ClassicRule());

        Assert.Throws<ArgumentException>(
            () => ModeCatalog.Apply(settings, new[] { GameMode.Relax, GameMode.Poison }));
        Assert.IsType<ClassicRule>(Assert.Single(settings.Rules));
    }

    [Fact]
    public void Describe_GhepTenTheoThuTuChuan()
    {
        Assert.Equal("Cổ điển", ModeCatalog.Describe(Array.Empty<GameMode>()));
        Assert.Equal("Không viền + Mọc tường", ModeCatalog.Describe(new[] { GameMode.WallGrow, GameMode.Borderless }));
    }

    [Fact]
    public void TronCheDo_KhongVienMocTuongMoiDocCong_ChayDuocNhieuTick()
    {
        var settings = new GameSettings { Width = 15, Height = 10, FoodCount = 3 };
        ModeCatalog.Apply(settings, new[] { GameMode.Borderless, GameMode.Portal, GameMode.WallGrow, GameMode.Poison });
        var game = new GameEngine(settings, new Random(7));
        game.AddSnake(new ScriptedController(Direction.Down, null, null, Direction.Left, null, Direction.Up));

        for (int i = 0; i < 200 && game.State == GameState.Playing; i++)
        {
            game.Tick();
        }

        // Không văng lỗi; tường, mồi và rắn không bao giờ chồng lên nhau ở ô tường.
        Assert.All(game.Foods, f => Assert.DoesNotContain(f.Position, game.Walls));
    }
}
