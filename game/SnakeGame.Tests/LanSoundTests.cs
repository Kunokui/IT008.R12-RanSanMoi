using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;
using SnakeGame.UI;

namespace SnakeGame.Tests;

// Máy khách LAN không có sự kiện của engine: tiếng ăn, tiếng chết lấy từ việc so hai snapshot liên tiếp.
public class LanSoundTests
{
    private static GameSnapshot Snap(IEnumerable<SnakeSnapshot> snakes, params FoodSnapshot[] foods) =>
        new(GameSnapshot.CurrentVersion, 1, GameState.Playing, 15, 10, 150, 0, snakes.ToList(), foods, Array.Empty<Point>());

    private static SnakeSnapshot Snake(int id, Point head, bool alive = true, int score = 0) =>
        new(id, new[] { head, new Point(head.X - 1, head.Y) }, Direction.Right, alive, score, 0);

    private static BossSnapshot Boss(int health, BossPhase phase = BossPhase.Idle) =>
        new(new Point(7, 5), health, 50, 0, phase, 3, null, [], [], []);

    private static GameSnapshot WithBoss(BossSnapshot boss) =>
        Snap(new[] { Snake(0, new(1, 1)) }) with { Boss = boss };

    private static FoodSnapshot Food(Point at, FoodType type = FoodType.Normal) => new(at, type, 1, 1, null);

    [Fact]
    public void KhongDoiGi_KhongPhatTieng()
    {
        var a = Snap(new[] { Snake(0, new(3, 3)), Snake(1, new(8, 3)) }, Food(new(5, 5)));
        Assert.Empty(LanGameForm.SoundsBetween(a, a));
    }

    [Fact]
    public void RanAnMoiThuong_TiengAn()
    {
        var before = Snap(new[] { Snake(0, new(3, 3)) }, Food(new(4, 3)));
        var after = Snap(new[] { Snake(0, new(4, 3), score: 1) }, Food(new(9, 9)));

        Assert.Equal(new[] { GameSound.Eat }, LanGameForm.SoundsBetween(before, after));
    }

    [Fact]
    public void RanAnMoiDacBiet_TiengMoiDacBiet()
    {
        var special = Enum.GetValues<FoodType>().First(t => t is not FoodType.Normal and not FoodType.Poison);
        var before = Snap(new[] { Snake(0, new(3, 3)) }, Food(new(4, 3), special));
        var after = Snap(new[] { Snake(0, new(4, 3), score: 3) });

        Assert.Equal(new[] { GameSound.SpecialFood }, LanGameForm.SoundsBetween(before, after));
    }

    [Fact]
    public void BoQuaVaiSnapshot_DauDaQuaOMoi_VanPhatTiengAn()
    {
        var before = Snap(new[] { Snake(0, new(3, 3)) }, Food(new(4, 3)));
        var after = Snap(new[] { Snake(0, new(6, 3), score: 1) });

        Assert.Equal(new[] { GameSound.Eat }, LanGameForm.SoundsBetween(before, after));
    }

    [Fact]
    public void RanVuaChet_TiengChet_RanDaChetTuTruocThiKhong()
    {
        var before = Snap(new[] { Snake(0, new(3, 3)), Snake(1, new(8, 3), alive: false) });
        var after = Snap(new[] { Snake(0, new(3, 3), alive: false), Snake(1, new(8, 3), alive: false) });

        Assert.Equal(new[] { GameSound.Death }, LanGameForm.SoundsBetween(before, after));
        Assert.Empty(LanGameForm.SoundsBetween(after, after));
    }

    [Fact]
    public void BossMatMau_TiengTrungDon()
    {
        Assert.Equal(new[] { GameSound.BossHit }, LanGameForm.SoundsBetween(WithBoss(Boss(50)), WithBoss(Boss(47))));
    }

    [Fact]
    public void BossXuongDuoiNuaMau_ThemTiengNoiGian_ChiMotLan()
    {
        var sounds = LanGameForm.SoundsBetween(WithBoss(Boss(26)), WithBoss(Boss(24)));
        Assert.Equal(new[] { GameSound.BossHit, GameSound.BossEnraged }, sounds);

        Assert.Equal(new[] { GameSound.BossHit }, LanGameForm.SoundsBetween(WithBoss(Boss(24)), WithBoss(Boss(20))));
    }

    [Fact]
    public void BossBatDauDanh_TiengDanh()
    {
        Assert.Equal(new[] { GameSound.BossAttack },
            LanGameForm.SoundsBetween(WithBoss(Boss(50, BossPhase.Warning)), WithBoss(Boss(50, BossPhase.Attacking))));
        Assert.Empty(LanGameForm.SoundsBetween(WithBoss(Boss(50, BossPhase.Attacking)), WithBoss(Boss(50, BossPhase.Attacking))));
    }

    [Fact]
    public void BossNoiGian_DanTrungChuaDuMotMau_VanCoTiengTrung()
    {
        // Boss nổi giận chỉ nhận nửa sát thương: viên đạn biến mất mà máu chưa giảm vẫn là trúng.
        var bullet = new BulletSnapshot(new Point(6, 5), Direction.Right, 0);
        var before = WithBoss(Boss(20) with { Bullets = [bullet] });

        Assert.Equal(new[] { GameSound.BossHit }, LanGameForm.SoundsBetween(before, WithBoss(Boss(20))));
        Assert.Empty(LanGameForm.SoundsBetween(WithBoss(Boss(20)), before)); // Thêm đạn (vừa bắn) thì không.
    }
}
