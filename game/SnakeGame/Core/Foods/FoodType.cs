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
}
