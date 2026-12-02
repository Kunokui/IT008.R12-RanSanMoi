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
    public void GoiToiDon_NhaRaDeuNhip_MoiGoiCachNhauMotInterval()
    {
        var buffer = new SnapshotBuffer();
        // Mạng dồn: 3 gói tới cùng lúc ở 0 ms, 3 gói tiếp theo cùng lúc ở 450 ms.
        // Chạy tới 890 ms: gói 6 nhả ở 750 ms, tới 900 ms mới là lúc cần gói 7 (luồng gói thử đã hết).
        var shown = Play(buffer, 0, 890, t => t switch
        {
            0 => [Snap(1), Snap(2), Snap(3)],
            450 => [Snap(4), Snap(5), Snap(6)],
            _ => [],
        });

        Assert.Equal(new long[] { 1, 2, 3, 4, 5, 6 }, shown.Select(s => s.Tick));
        var gaps = shown.Zip(shown.Skip(1), (a, b) => b.At - a.At).ToList();
        Assert.All(gaps, gap => Assert.InRange(gap, Interval - 10, Interval + 10));
        Assert.Equal(0, buffer.Underruns);
    }

    [Fact]
    public void ChuaDuDoDem_ChuaPhat()
    {
        var buffer = new SnapshotBuffer();
        buffer.Add(Snap(1));

        Assert.True(buffer.Target >= 2);
        Assert.Null(buffer.Next(0));
        buffer.Add(Snap(2));
        Assert.Equal(1, buffer.Next(10)?.TickCount);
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
        buffer.Add(Snap(1));
        buffer.Next(0);
        int before = buffer.Target;

        // Mỗi interval tới đúng một gói, suốt 11 giây.
        long tick = 2;
        Play(buffer, 10, 11_000, t => t % Interval == 0 ? [Snap(tick++)] : []);

        Assert.Equal(0, buffer.Underruns);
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
