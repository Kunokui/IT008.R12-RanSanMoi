using SnakeGame.Core;

namespace SnakeGame.Network;

/// <summary>
/// Bộ đệm phát snapshot đều nhịp ở máy khách (jitter buffer).
/// </summary>
/// <remarks>
/// Máy chủ gửi một snapshot mỗi tick, đều đặn. Qua Wi-Fi (nhất là điểm phát điện thoại) các gói tới không đều:
/// lúc dồn 2–3 gói một lần, lúc khựng vài trăm ms. Nếu nhận gói nào vẽ ngay gói mới nhất thì rắn ở máy khách
/// nhảy vài ô rồi đứng yên, trông giật cục.
/// <para>Bộ đệm giữ các gói nhận được và nhả ra <b>mỗi lần một gói, cách nhau đúng <see cref="GameSnapshot.Interval"/></b>,
/// nên rắn đi đều như ở máy chủ. Đổi lại máy khách thấy chậm hơn máy chủ khoảng <see cref="Target"/> tick.</para>
/// <para>Độ đệm tự điều chỉnh: bắt đầu ở <see cref="MinTarget"/> (trễ ít nhất); hết gói giữa chừng (mạng khựng) thì
/// tăng <see cref="Target"/>, tối đa <see cref="MaxTarget"/>; chạy êm <see cref="CalmMs"/> thì giảm lại để bớt trễ.
/// Gói chờ nhiều hơn độ đệm (mạng vừa xả một loạt) thì phát nhanh hơn một chút, mỗi gói
/// <see cref="CatchUpPercent"/>% interval, cho tới khi đuổi kịp: rắn vẫn đi liền ô, không nhảy. Chỉ khi dồn quá
/// <see cref="MaxTarget"/> + 1 gói mới bỏ gói cũ.</para>
/// <para>Mỗi nấc đệm là một tick trễ (150 ms ở tốc độ Bình thường), cộng thêm ping: người chơi máy khách thấy rõ.
/// Vì vậy bắt đầu ở 1 nấc và hạ nhanh (5 giây) thay vì 2 nấc và 10 giây; mạng xấu thì vài lần khựng đầu ván
/// sẽ tự đẩy độ đệm lên.</para>
/// Thời gian truyền từ ngoài vào (<c>nowMs</c>) để unit test được.
/// </remarks>
public sealed class SnapshotBuffer
{
    /// <summary>Độ đệm nhỏ nhất (số gói chờ sẵn trước khi phát).</summary>
    public const int MinTarget = 1;

    /// <summary>Độ đệm lớn nhất: trễ thêm tối đa chừng ấy tick.</summary>
    public const int MaxTarget = 4;

    /// <summary>Đang đuổi kịp máy chủ thì mỗi gói chỉ giữ chừng này phần trăm interval.</summary>
    public const int CatchUpPercent = 75;

    /// <summary>Chạy êm chừng này ms liên tục thì giảm độ đệm một nấc.</summary>
    public const int CalmMs = 5_000;

    private readonly Queue<GameSnapshot> _queue = new();
    private long _nextAtMs;
    private long _calmSinceMs;
    private bool _buffering = true;

    /// <summary>Số gói cần có sẵn trước khi bắt đầu (hoặc tiếp tục) phát.</summary>
    public int Target { get; private set; } = MinTarget;

    /// <summary>Số gói đang chờ.</summary>
    public int Count => _queue.Count;

    /// <summary>Số lần hết gói giữa chừng (để hiện lên HUD khi đo mạng).</summary>
    public int Underruns { get; private set; }

    /// <summary>Số gói đã bỏ để đuổi kịp máy chủ.</summary>
    public int Dropped { get; private set; }

    /// <summary>Thêm một gói vừa nhận.</summary>
    public void Add(GameSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        _queue.Enqueue(snapshot);
    }

    /// <summary>
    /// Lấy gói cần vẽ lúc <paramref name="nowMs"/>, hoặc null nếu chưa tới lúc / đang chờ đủ gói.
    /// Gói trạng thái khác "đang chơi" (tạm dừng, hết ván) không cần đều nhịp nên nhả ngay.
    /// </summary>
    public GameSnapshot? Next(long nowMs)
    {
        if (_queue.Count == 0)
        {
            if (!_buffering && nowMs >= _nextAtMs)
            {
                // Mạng khựng: tới lúc phát mà hết gói. Đệm thêm một nấc rồi chờ đủ gói mới phát tiếp.
                _buffering = true;
                Underruns++;
                Target = Math.Min(MaxTarget, Target + 1);
                _calmSinceMs = nowMs;
            }

            return null;
        }

        if (_queue.Peek().State != GameState.Playing)
        {
            // Tạm dừng / hết ván: hết gói sau đó là bình thường, không phải mạng khựng, nên không tăng độ đệm.
            // Chuyển về chờ đủ gói: chơi tiếp thì đệm lại Target gói rồi mới phát, như lúc mới vào ván.
            _buffering = true;
            return _queue.Dequeue();
        }

        if (_buffering)
        {
            if (_queue.Count < Target)
            {
                return null;
            }

            _buffering = false;
            _nextAtMs = nowMs;
            _calmSinceMs = nowMs;
        }

        if (nowMs < _nextAtMs)
        {
            return null;
        }

        // Gói dồn quá nhiều (máy khách bị treo một lúc…): bỏ gói cũ, chỉ giữ đủ độ đệm, để không trễ mãi.
        if (_queue.Count > MaxTarget + 1)
        {
            while (_queue.Count > Target + 1)
            {
                _queue.Dequeue();
                Dropped++;
            }
        }

        var snapshot = _queue.Dequeue();

        // Còn nhiều gói chờ hơn độ đệm: phát gói này ngắn hơn để đuổi kịp máy chủ mà không bỏ gói nào.
        int hold = Math.Max(1, snapshot.Interval);
        if (_queue.Count > Target)
        {
            hold = Math.Max(1, hold * CatchUpPercent / 100);
        }

        _nextAtMs += hold;
        if (_nextAtMs < nowMs - snapshot.Interval)
        {
            _nextAtMs = nowMs + snapshot.Interval; // Form bị treo một lúc (kéo cửa sổ…): không phát bù một loạt.
        }

        if (nowMs - _calmSinceMs >= CalmMs && Target > MinTarget)
        {
            Target--;
            _calmSinceMs = nowMs;
        }

        return snapshot;
    }

    /// <summary>Lấy hết: trả về gói cuối cùng (bỏ các gói trước), dùng khi hết ván để vẽ đúng trạng thái cuối.</summary>
    public GameSnapshot? TakeLast()
    {
        GameSnapshot? last = null;
        while (_queue.Count > 0)
        {
            last = _queue.Dequeue();
        }

        return last;
    }

    /// <summary>Bỏ hết gói, dùng khi bắt đầu ván mới.</summary>
    public void Clear()
    {
        _queue.Clear();
        _buffering = true;
    }
}
