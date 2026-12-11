using SnakeGame.Core;
using SnakeGame.Network;

namespace SnakeGame.Tests;

public class SnapshotBufferTests
{
    private const int Interval = 150;

    private static GameSnapshot Snap(long tick, GameState state = GameState.Playing) =>
        new(GameSnapshot.CurrentVersion, tick, state, 10, 10, Interval, 0, [], [], []);

    // Chạy bộ đệm từ fromMs tới toMs theo bước 10 ms (như Timer của form), trả về (thời điểm, tick) các gói được nhả.
    private static List<(long At, long Tick)> Play(SnapshotBuffer buffer, long fromMs, long toMs,
        Func<long, IEnumerable<GameSnapshot>>? arrivals = null)
    {
        var shown = new List<(long, long)>();
        for (long t = fromMs; t <= toMs; t += 10)
        {
            foreach (var s in arrivals?.Invoke(t) ?? [])
            {
                buffer.Add(s);
            }

            if (buffer.Next(t) is { } snap)
            {
                shown.Add((t, snap.TickCount));
            }
        }

        return shown;
    }

    [Fact]
    public void GoiToiDon_PhatLienTungGoi_KhongBoGoi_KhongNhanhQuaMucDuoiKip()
    {
        var buffer = new SnapshotBuffer();
        // Mạng dồn kiểu điểm phát điện thoại: cứ 450 ms tới 3 gói cùng lúc, suốt 9 giây (60 gói).
        long tick = 1;
        var shown = Play(buffer, 0, 9000, t => t % 450 == 0 && t < 9000
            ? [Snap(tick++), Snap(tick++), Snap(tick++)]
            : []);

        // Không bỏ gói nào, đúng thứ tự: rắn đi liền ô.
        Assert.Equal(Enumerable.Range(1, shown.Count).Select(i => (long)i), shown.Select(s => s.Tick));
        Assert.Equal(0, buffer.Dropped);
        Assert.True(shown.Count >= 55);

        // Mỗi gói giữ ít nhất mức đuổi kịp (3/4 interval), không phát dồn.
        var gaps = shown.Zip(shown.Skip(1), (a, b) => b.At - a.At).ToList();
        Assert.All(gaps, gap => Assert.True(gap >= Interval * SnapshotBuffer.CatchUpPercent / 100 - 10, $"gap {gap}"));

        // Khựng vài lần đầu ván rồi độ đệm tự nâng cho vừa mạng.
        Assert.InRange(buffer.Underruns, 0, 3);
    }

    [Fact]
    public void GoiDonVuaPhai_DuoiKip_KhongBoGoi_TreGiamDan()
    {
        var buffer = new SnapshotBuffer();
        // Đang đều nhịp thì mạng khựng 450 ms: gói của 1050, 1200, 1350 ms tới dồn cùng gói 1500 ms.
        // Máy khách phát nhanh hơn một chút cho kịp, không bỏ gói, rồi trễ trở lại như trước.
        long tick = 1;
        var shown = Play(buffer, 0, 4500, t => t switch
        {
            1500 => [Snap(tick++), Snap(tick++), Snap(tick++), Snap(tick++)],
            >= 1050 and < 1500 => [],
            _ when t % Interval == 0 => [Snap(tick++)],
            _ => [],
        });

        Assert.Equal(0, buffer.Dropped);
        Assert.Equal(Enumerable.Range(1, shown.Count).Select(i => (long)i), shown.Select(s => s.Tick));
        Assert.True(buffer.Count <= buffer.Target + 1, $"còn {buffer.Count} gói chờ, độ đệm {buffer.Target}");
    }

    [Fact]
    public void BatDau_DoDemNhoNhat_CoGoiLaPhatNgay()
    {
        var buffer = new SnapshotBuffer();

        Assert.Equal(SnapshotBuffer.MinTarget, buffer.Target);
        Assert.Null(buffer.Next(0));
        buffer.Add(Snap(1));
        Assert.Equal(1, buffer.Next(10)?.TickCount);
    }

    [Fact]
    public void ChuaDuDoDem_ChuaPhat()
    {
        var buffer = new SnapshotBuffer();
        buffer.Add(Snap(1));
        Play(buffer, 0, 400); // Phát gói 1 rồi hết gói: độ đệm lên 2.
        Assert.Equal(2, buffer.Target);

        buffer.Add(Snap(2));
        Assert.Null(buffer.Next(410));
        buffer.Add(Snap(3));
        Assert.Equal(2, buffer.Next(420)?.TickCount);
    }

    [Fact]
    public void HetGoiGiuaChung_TangDoDem_ChoDuGoiMoiPhatTiep()
    {
        var buffer = new SnapshotBuffer();
        buffer.Add(Snap(1));
        buffer.Add(Snap(2));
        int before = buffer.Target;

        Play(buffer, 0, 400); // Phát hết 2 gói rồi hết gói.

        Assert.Equal(1, buffer.Underruns);
        Assert.Equal(before + 1, buffer.Target);
        buffer.Add(Snap(3));
        Assert.Null(buffer.Next(410)); // Chờ đủ Target gói.
    }

    [Fact]
    public void DoDemKhongVuotMax()
    {
        var buffer = new SnapshotBuffer();
        for (int i = 0; i < 20; i++)
        {
            for (int k = 0; k < buffer.Target; k++)
            {
                buffer.Add(Snap(i * 10 + k));
            }

            Play(buffer, i * 10_000, i * 10_000 + 2000);
        }

        Assert.Equal(SnapshotBuffer.MaxTarget, buffer.Target);
    }

    [Fact]
    public void ChayEmLau_GiamDoDem()
    {
        var buffer = new SnapshotBuffer();
        buffer.Add(Snap(0));
        Play(buffer, 0, 400); // Hết gói một lần: độ đệm lên 2, giờ mới có chỗ để giảm.
        buffer.Add(Snap(1));
        buffer.Add(Snap(1));
        buffer.Next(410);
        int before = buffer.Target;
        int underruns = buffer.Underruns;
        Assert.True(before > SnapshotBuffer.MinTarget);

        // Mỗi interval tới đúng một gói, suốt 11 giây.
        long tick = 2;
        Play(buffer, 420, 11_000, t => t % Interval == 0 ? [Snap(tick++)] : []);

        Assert.Equal(underruns, buffer.Underruns);
        Assert.True(buffer.Target < before);
    }

    [Fact]
    public void GoiDonQuaNhieu_BoGoiCu_DuoiKipMayChu()
    {
        var buffer = new SnapshotBuffer();
        for (int i = 1; i <= 10; i++)
        {
            buffer.Add(Snap(i));
        }

        var first = buffer.Next(0);

        Assert.True(buffer.Dropped > 0);
        Assert.True(buffer.Count <= buffer.Target);
        Assert.True(first!.TickCount > 1);
    }

    [Fact]
    public void GoiTamDungHoacHetVan_NhaNgay()
    {
        var buffer = new SnapshotBuffer();
        buffer.Add(Snap(1, GameState.GameOver));

        Assert.Equal(GameState.GameOver, buffer.Next(0)?.State);
    }

    [Fact]
    public void TamDung_KhongTangDoDem()
    {
        var buffer = new SnapshotBuffer();
        int before = buffer.Target;

        // Đang chơi đều, rồi chủ phòng bấm P: máy chủ gửi gói "tạm dừng" mỗi tick trong 3 giây, rồi chơi tiếp.
        long tick = 1;
        Play(buffer, 0, 6000, t => t % Interval != 0 ? []
            : [Snap(tick++, t is >= 1500 and < 4500 ? GameState.Paused : GameState.Playing)]);

        Assert.Equal(0, buffer.Underruns);
        Assert.Equal(before, buffer.Target);
    }

    [Fact]
    public void TakeLast_LayGoiCuoi_VaBoHet()
    {
        var buffer = new SnapshotBuffer();
        buffer.Add(Snap(1));
        buffer.Add(Snap(2));
        buffer.Add(Snap(3, GameState.GameOver));

        Assert.Equal(3, buffer.TakeLast()?.TickCount);
        Assert.Equal(0, buffer.Count);
    }

    [Fact]
    public void FormTreoMotLuc_KhongPhatBuMotLoat()
    {
        var buffer = new SnapshotBuffer();
        for (int i = 1; i <= 4; i++)
        {
            buffer.Add(Snap(i));
        }

        buffer.Next(0);
        var afterFreeze = buffer.Next(2000); // Treo 2 giây.
        var right = buffer.Next(2010);

        Assert.NotNull(afterFreeze);
        Assert.Null(right); // Gói sau vẫn phải chờ một interval.
    }
}
