using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.Core;

/// <summary>Ba cỡ bản đồ chọn ở menu.</summary>
public enum MapSize
{
    /// <summary>15 × 10 ô.</summary>
    Small,

    /// <summary>26 × 17 ô. Cạnh 26 chẵn để AI Khó dựng được chu trình Hamilton (bàn hai cạnh lẻ thì không có).</summary>
    Medium,

    /// <summary>35 × 24 ô.</summary>
    Large,
}

/// <summary>Ba mức tốc độ chọn ở menu.</summary>
public enum GameSpeed
{
    Slow,
    Normal,
    Fast,
}

/// <summary>
/// Các lựa chọn của một ván. Màn hình chọn chế độ tạo đối tượng này rồi truyền cho <see cref="GameEngine"/>.
/// </summary>
/// <remarks>
/// Engine và <c>GameForm</c> chỉ đọc <see cref="Width"/>, <see cref="Height"/>, <see cref="Interval"/>…
/// Menu thì gán <see cref="Map"/> và <see cref="Speed"/>, hai thuộc tính này tự quy ra kích thước bàn và Interval.
/// Cách nhanh nhất: <c>GameSettings.Create(MapSize.Medium, GameSpeed.Normal, foodCount: 3)</c>.
/// </remarks>
public sealed class GameSettings
{
    /// <summary>Các số mồi cùng lúc được phép chọn.</summary>
    public static readonly IReadOnlyList<int> AllowedFoodCounts = new[] { 1, 3, 5, 7, 10 };

    /// <summary>Số rắn tối đa trong một ván (engine có sẵn 4 vị trí xuất phát).</summary>
    public const int MaxPlayers = 4;

    private PlayerKind[] _players = { PlayerKind.Arrows };
    private MapSize _map = MapSize.Medium;
    private GameSpeed _speed = GameSpeed.Normal;

    /// <summary>Số cột của bàn.</summary>
    public int Width { get; set; } = 26;

    /// <summary>Số hàng của bàn.</summary>
    public int Height { get; set; } = 17;

    /// <summary>
    /// Khoảng cách giữa hai tick lúc bắt đầu ván, tính bằng mili giây. Trong ván dùng <see cref="GameEngine.Interval"/>,
    /// giá trị đó giảm dần khi rắn ăn mồi.
    /// </summary>
    public int Interval { get; set; } = 150;

    /// <summary>Số mồi luôn có trên bàn (1, 3 hoặc 5). Bằng 0 thì engine không sinh mồi (dùng trong test).</summary>
    public int FoodCount { get; set; } = 1;

    /// <summary>
    /// Những người (hoặc máy) chơi ván này, theo thứ tự rắn 1, rắn 2… Mặc định một người dùng phím mũi tên.
    /// </summary>
    /// <remarks>
    /// Gán cả danh sách mới, ví dụ hai người chung máy: <c>settings.Players = [PlayerKind.Arrows, PlayerKind.Wasd];</c>.
    /// Phải có từ 1 tới <see cref="MaxPlayers"/> người, và mỗi kiểu bàn phím chỉ dùng cho một rắn (bot thì không giới hạn).
    /// </remarks>
    public IReadOnlyList<PlayerKind> Players
    {
        get => _players;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            ValidatePlayers(value);
            _players = value.ToArray();
        }
    }

    /// <summary>Ván có từ hai rắn trở lên (hai người chung máy, đấu với máy…). Ván nhiều rắn không lưu điểm cao.</summary>
    public bool IsMultiplayer => _players.Length > 1;

    /// <summary>Cỡ bản đồ. Gán thuộc tính này sẽ đặt lại <see cref="Width"/> và <see cref="Height"/>.</summary>
    public MapSize Map
    {
        get => _map;
        set
        {
            _map = value;
            (Width, Height) = GetMapDimensions(value);
        }
    }

    /// <summary>Mức tốc độ. Gán thuộc tính này sẽ đặt lại <see cref="Interval"/>.</summary>
    public GameSpeed Speed
    {
        get => _speed;
        set
        {
            _speed = value;
            Interval = GetBaseInterval(value);
        }
    }

    /// <summary>Tốc độ tăng dần: cứ ăn đủ ngần này mồi thì tick nhanh hơn một nấc. Đặt 0 để tắt tăng tốc.</summary>
    public int SpeedUpEvery { get; set; } = 5;

    /// <summary>Mỗi nấc tăng tốc giảm Interval đi ngần này mili giây.</summary>
    public int SpeedUpStep { get; set; } = 10;

    /// <summary>Interval nhỏ nhất (nhanh nhất) mà tăng tốc được phép đạt tới.</summary>
    public int MinInterval { get; set; } = 50;

    /// <summary>Các chế độ đang bật, engine gọi theo đúng thứ tự này.</summary>
    public List<IGameRule> Rules { get; } = new();

    /// <summary>Xác suất (0–1) mỗi lần sinh mồi ra một mồi đặc biệt thay cho mồi thường.</summary>
    public double SpecialFoodChance { get; set; } = 0.15;

    /// <summary>
    /// Các loại mồi đặc biệt được phép xuất hiện (mặc định bật tất cả loại đã làm xong).
    /// Gọi <c>SpecialFoods.Clear()</c> để chỉ có mồi thường.
    /// </summary>
    public List<FoodType> SpecialFoods { get; } = new() { FoodType.Gold, FoodType.Lightning, FoodType.Ice, FoodType.Shield, FoodType.Ghost };

    /// <summary>
    /// Quy thời gian (giây) ra số tick theo <see cref="Interval"/> lúc bắt đầu ván, làm tròn lên và ít nhất 1 tick.
    /// Dùng cho thời hạn hiệu ứng ("5 giây") để không phụ thuộc đồng hồ.
    /// </summary>
    public int SecondsToTicks(double seconds)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(seconds);
        return Math.Max(1, (int)Math.Ceiling(seconds * 1000 / Interval));
    }

    /// <summary>Tạo cài đặt từ các lựa chọn ở menu.</summary>
    public static GameSettings Create(MapSize map, GameSpeed speed, int foodCount = 1)
    {
        if (!AllowedFoodCounts.Contains(foodCount))
        {
            throw new ArgumentOutOfRangeException(nameof(foodCount), foodCount, "Số mồi chỉ được là 1, 3 hoặc 5.");
        }

        return new GameSettings { Map = map, Speed = speed, FoodCount = foodCount };
    }

    /// <summary>Kích thước bàn (cột × hàng) ứng với cỡ bản đồ.</summary>
    public static (int Width, int Height) GetMapDimensions(MapSize map) => map switch
    {
        MapSize.Small => (15, 10),
        MapSize.Medium => (26, 17),
        MapSize.Large => (35, 24),
        _ => throw new ArgumentOutOfRangeException(nameof(map)),
    };

    /// <summary>Interval lúc bắt đầu ván ứng với mức tốc độ.</summary>
    public static int GetBaseInterval(GameSpeed speed) => speed switch
    {
        GameSpeed.Slow => 200,
        GameSpeed.Normal => 150,
        GameSpeed.Fast => 100,
        _ => throw new ArgumentOutOfRangeException(nameof(speed)),
    };

    /// <summary>
    /// Interval sau khi đã ăn <paramref name="foodsEaten"/> mồi: cứ <see cref="SpeedUpEvery"/> mồi thì giảm
    /// <see cref="SpeedUpStep"/> ms, không nhỏ hơn <see cref="MinInterval"/> (và không nhanh hơn lúc đầu nếu Interval đã nhỏ).
    /// </summary>
    public int GetInterval(int foodsEaten)
    {
        if (SpeedUpEvery <= 0 || SpeedUpStep <= 0 || foodsEaten <= 0)
        {
            return Interval;
        }

        int steps = foodsEaten / SpeedUpEvery;
        int interval = Interval - steps * SpeedUpStep;
        return Math.Max(interval, Math.Min(MinInterval, Interval));
    }

    private static void ValidatePlayers(IReadOnlyList<PlayerKind> players)
    {
        if (players.Count is < 1 or > MaxPlayers)
        {
            throw new ArgumentOutOfRangeException(
                nameof(Players), players.Count, $"Ván phải có từ 1 tới {MaxPlayers} người chơi.");
        }

        foreach (var kind in players)
        {
            if (!Enum.IsDefined(kind))
            {
                throw new ArgumentOutOfRangeException(nameof(Players), kind, "Kiểu người chơi không hợp lệ.");
            }
        }

        // Hai rắn cùng dùng một kiểu phím thì bấm một phím cả hai cùng rẽ.
        foreach (var keyboard in new[] { PlayerKind.Arrows, PlayerKind.Wasd })
        {
            if (players.Count(p => p == keyboard) > 1)
            {
                throw new ArgumentException($"Chỉ một rắn được dùng phím {keyboard}.", nameof(Players));
            }
        }
    }
}
