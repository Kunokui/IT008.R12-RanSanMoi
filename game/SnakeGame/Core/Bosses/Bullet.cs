namespace SnakeGame.Core.Bosses;

/// <summary>
/// Một viên đạn đang bay trong chế độ Đánh boss. Rắn ăn mồi đạn thì đầu rắn bắn ra một viên theo hướng đang đi;
/// mỗi tick đạn bay thẳng <see cref="BossRule.BulletSpeed"/> ô, trúng boss thì trừ máu, ra khỏi bàn hoặc trúng tường
/// thì mất. Đạn bay qua thân rắn, không gây hại cho rắn.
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

    /// <summary>Hướng bay, không đổi.</summary>
    public Direction Direction { get; }

    /// <summary>Rắn đã bắn viên này (được tính là người hạ boss nếu đây là viên cuối).</summary>
    public Snake? Owner { get; }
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
