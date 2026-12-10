namespace SnakeGame.Core.Bosses;

/// <summary>
/// Một viên đạn đang bay trong chế độ Đánh boss. Rắn ăn mồi đạn thì đầu rắn bắn ra một viên <b>tự bay về phía boss</b>:
/// mỗi tick đạn đi <see cref="BossRule.BulletSpeed"/> ô, mỗi ô chọn hướng rút ngắn khoảng cách tới boss nhiều nhất, bay
/// qua tường và thân rắn, nên viên nào cũng trúng (boss đi chậm hơn đạn).
/// </summary>
public sealed class Bullet
{
    public Bullet(Point position, Direction direction, Snake? owner)
    {
        Position = position;
        Direction = direction;
        Owner = owner;
    }

    /// <summary>Ô đạn đang ở.</summary>
    public Point Position { get; internal set; }

    /// <summary>Hướng của bước bay gần nhất (lúc mới bắn là hướng đầu rắn).</summary>
    public Direction Direction { get; internal set; }

    /// <summary>Rắn đã bắn viên này (được tính là người hạ boss nếu đây là viên cuối).</summary>
    public Snake? Owner { get; }

    /// <summary>Số máu boss mất khi trúng viên này, tính lúc bắn theo độ dài rắn (<see cref="BossRule.DamageFor"/>).</summary>
    public int Damage { get; init; } = 1;
}

/// <summary>Dữ liệu của sự kiện <see cref="BossRule.BulletFired"/>.</summary>
public class BulletFiredEventArgs : EventArgs
{
    public BulletFiredEventArgs(Bullet bullet)
    {
        Bullet = bullet;
    }

    public Bullet Bullet { get; }
}
