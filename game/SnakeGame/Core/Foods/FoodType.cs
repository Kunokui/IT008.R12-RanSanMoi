namespace SnakeGame.Core.Foods;

/// <summary>Loại mồi. Phước (#12) thêm các loại mồi đặc biệt.</summary>
public enum FoodType
{
    /// <summary>Mồi thường: +1 điểm, +1 đốt.</summary>
    Normal,

    /// <summary>
    /// Mồi độc của chế độ Mồi độc: ăn phải là thua. Không tính vào <see cref="GameSettings.FoodCount"/>;
    /// rule Mồi độc tự sinh và tự xử lý khi rắn ăn.
    /// </summary>
    Poison,

    /// <summary>
    /// Cổng dịch chuyển: mồi đi theo cặp cùng <see cref="Food.PairId"/>, ăn một quả thì đầu rắn hiện ra ở quả kia.
    /// Không tính vào <see cref="GameSettings.FoodCount"/>; rule Cổng dịch chuyển tự sinh và tự xử lý.
    /// </summary>
    Portal,

    /// <summary>
    /// Mồi vàng: +<see cref="FoodFactory.GoldPoints"/> điểm, +1 đốt, tự biến mất sau
    /// <see cref="FoodFactory.GoldLifetimeSeconds"/> giây nếu không ai ăn. Tính vào <see cref="GameSettings.FoodCount"/>.
    /// </summary>
    Gold,

    /// <summary>
    /// Mồi tia chớp: +1 điểm, +1 đốt, rồi rắn nhận <see cref="LightningEffect"/> (ván nhanh hơn, điểm x2 trong 5 giây).
    /// Tính vào <see cref="GameSettings.FoodCount"/>.
    /// </summary>
    Lightning,

    /// <summary>
    /// Mồi băng: +1 điểm, +1 đốt. Chơi một mình thì ván chậm lại 5 giây (<see cref="IceEffect"/>);
    /// chơi nhiều người thì các đối thủ bị đóng băng 2 giây (<see cref="FrozenEffect"/>).
    /// Tính vào <see cref="GameSettings.FoodCount"/>.
    /// </summary>
    Ice,

    /// <summary>
    /// Mồi khiên: +1 điểm, +1 đốt, rồi rắn nhận <see cref="ShieldEffect"/> đỡ được một lần va chạm.
    /// Tính vào <see cref="GameSettings.FoodCount"/>.
    /// </summary>
    Shield,

    /// <summary>
    /// Mồi bóng ma: +1 điểm, +1 đốt, rồi rắn nhận <see cref="GhostEffect"/> đi xuyên thân và tường trong 5 giây.
    /// Tính vào <see cref="GameSettings.FoodCount"/>.
    /// </summary>
    Ghost,

    /// <summary>
    /// Mồi đạn của chế độ Đánh boss: +1 điểm, +1 đốt, rồi đầu rắn bắn một viên đạn theo hướng đang đi.
    /// Không tính vào <see cref="GameSettings.FoodCount"/>; <see cref="Bosses.BossRule"/> tự sinh và tự xử lý.
    /// </summary>
    Bullet,
}
