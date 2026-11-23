namespace SnakeGame.Core.Foods;

/// <summary>
/// Tạo mồi theo loại. Mỗi loại mồi đặc biệt thêm một nhánh ở <see cref="Create"/> (điểm, số đốt, hiệu ứng, thời gian tồn tại)
/// và thêm vào <see cref="GameSettings.SpecialFoods"/> để được sinh ra trong ván.
/// </summary>
public static class FoodFactory
{
    /// <summary>Số điểm của mồi vàng.</summary>
    public const int GoldPoints = 5;

    /// <summary>Mồi vàng nằm trên bàn bao nhiêu giây thì biến mất.</summary>
    public const double GoldLifetimeSeconds = 5;

    /// <summary>Tạo mồi loại <paramref name="type"/> ở ô <paramref name="position"/>.</summary>
    public static Food Create(FoodType type, Point position, GameSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return type switch
        {
            FoodType.Normal => new Food(position),
            FoodType.Gold => new Food(position, FoodType.Gold)
            {
                Points = GoldPoints,
                Growth = 1,
                RemainingTicks = settings.SecondsToTicks(GoldLifetimeSeconds),
            },
            FoodType.Lightning => new Food(position, FoodType.Lightning)
            {
                Effect = new GrantEffect("Tia chớp", () => new LightningEffect(LightningEffect.DurationTicksFor(settings))),
            },
            FoodType.Ice => new Food(position, FoodType.Ice) { Effect = new IceFoodEffect() },
            FoodType.Shield => new Food(position, FoodType.Shield)
            {
                Effect = new GrantEffect("Khiên", () => new ShieldEffect()),
            },
            FoodType.Ghost => new Food(position, FoodType.Ghost)
            {
                Effect = new GrantEffect("Bóng ma", () => new GhostEffect(GhostEffect.DurationTicksFor(settings))),
            },
            _ => throw new NotSupportedException($"Chưa hỗ trợ loại mồi {type}."),
        };
    }

    /// <summary>
    /// Chọn loại mồi cho lần sinh tiếp theo: với xác suất <see cref="GameSettings.SpecialFoodChance"/> thì lấy ngẫu nhiên
    /// một loại trong <see cref="GameSettings.SpecialFoods"/>, còn lại là mồi thường.
    /// Không có mồi đặc biệt nào được bật thì không rút số ngẫu nhiên, nên ván không có mồi đặc biệt vẫn lặp lại y hệt.
    /// </summary>
    /// <param name="allowSpecial">
    /// <c>false</c> khi trên bàn đã có một mồi đặc biệt: luôn trả mồi thường và cũng không rút số ngẫu nhiên.
    /// </param>
    public static FoodType PickType(GameSettings settings, Random random, bool allowSpecial = true)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(random);
        if (!allowSpecial || settings.SpecialFoods.Count == 0 || settings.SpecialFoodChance <= 0)
        {
            return FoodType.Normal;
        }

        if (random.NextDouble() >= settings.SpecialFoodChance)
        {
            return FoodType.Normal;
        }

        return settings.SpecialFoods[random.Next(settings.SpecialFoods.Count)];
    }
}
