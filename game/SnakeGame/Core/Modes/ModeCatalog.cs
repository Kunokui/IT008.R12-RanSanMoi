using SnakeGame.Core.Bosses;

namespace SnakeGame.Core.Modes;

/// <summary>Các chế độ chơi người chơi chọn được. Thêm chế độ mới thì thêm vào đây và vào <see cref="ModeCatalog"/>.</summary>
public enum GameMode
{
    Classic,
    Borderless,
    Relax,
    Portal,
    WallGrow,
    Poison,
    Boss,
}

/// <summary>Thông tin một chế độ: tên hiển thị, mô tả ngắn và cách tạo rule.</summary>
public sealed record ModeInfo(GameMode Mode, string Ten, string MoTa, Func<IGameRule> CreateRule);

/// <summary>
/// Danh sách chế độ và luật trộn chế độ. Menu và màn hình chọn chế độ dùng lớp này để hiện danh sách,
/// làm mờ chế độ xung đột và tạo <see cref="GameSettings.Rules"/> đúng thứ tự.
/// </summary>
/// <remarks>
/// <para><b>Thứ tự gọi rule</b> là thứ tự trong <see cref="All"/>:</para>
/// <list type="number">
/// <item>Chế độ xử lý cạnh bàn (Cổ điển / Không viền / Thư giãn), chọn tối đa một. Không chọn cái nào thì đụng cạnh là thua như Cổ điển.</item>
/// <item>Cổng dịch chuyển, đứng trước các chế độ sinh vật cản để tường và mồi độc mới tránh được đầu rắn sau khi dịch chuyển.</item>
/// <item>Mọc tường, rồi Mồi độc.</item>
/// <item>Đánh boss đứng cuối: boss ra đòn sau khi các chế độ khác đã xử lý xong tick.</item>
/// </list>
/// <para><b>Xung đột:</b> Cổ điển, Không viền, Thư giãn loại trừ nhau (cùng xử lý cạnh bàn). Thư giãn còn xung đột với
/// Mồi độc và Đánh boss vì Thư giãn hứa không thể thua.</para>
/// </remarks>
public static class ModeCatalog
{
    private static readonly (GameMode A, GameMode B)[] ConflictPairs =
    {
        (GameMode.Classic, GameMode.Borderless),
        (GameMode.Classic, GameMode.Relax),
        (GameMode.Borderless, GameMode.Relax),
        (GameMode.Relax, GameMode.Poison),
        (GameMode.Relax, GameMode.Boss),
    };

    /// <summary>Tất cả chế độ, theo đúng thứ tự engine gọi rule.</summary>
    public static IReadOnlyList<ModeInfo> All { get; } = new ModeInfo[]
    {
        new(GameMode.Classic, "Cổ điển", "Đụng tường hoặc thân là thua.", () => new ClassicRule()),
        new(GameMode.Borderless, "Không viền", "Đi ra khỏi cạnh thì xuất hiện ở cạnh đối diện.", () => new BorderlessRule()),
        new(GameMode.Relax, "Thư giãn", "Không thể thua, dùng để luyện tập.", () => new RelaxRule()),
        new(GameMode.Portal, "Cổng dịch chuyển", "Ăn một đầu cổng thì hiện ra ở đầu kia.", () => new PortalRule()),
        new(GameMode.WallGrow, "Mọc tường", "Mỗi lần ăn mồi, một ô tường mới xuất hiện.", () => new WallGrowRule()),
        new(GameMode.Poison, "Mồi độc", "Mỗi lần ăn có thêm mồi độc, ăn phải là thua.", () => new PoisonRule()),
        new(GameMode.Boss, "Đánh boss", "Ăn mồi đạn để bắn boss, né các ô boss sắp đánh.", () => new BossRule()),
    };

    /// <summary>Thông tin của chế độ <paramref name="mode"/>.</summary>
    public static ModeInfo Get(GameMode mode) =>
        All.FirstOrDefault(m => m.Mode == mode) ?? throw new ArgumentOutOfRangeException(nameof(mode), mode, null);

    /// <summary>Hai chế độ có xung đột (không bật chung được) không.</summary>
    public static bool Conflicts(GameMode a, GameMode b) =>
        ConflictPairs.Any(p => (p.A == a && p.B == b) || (p.A == b && p.B == a));

    /// <summary>Các chế độ xung đột với <paramref name="mode"/>.</summary>
    public static IReadOnlyList<GameMode> GetConflicts(GameMode mode) =>
        All.Select(m => m.Mode).Where(m => Conflicts(mode, m)).ToList();

    /// <summary>
    /// Các chế độ phải làm mờ khi người chơi đã chọn <paramref name="selected"/>: chế độ chưa chọn mà xung đột với
    /// ít nhất một chế độ đã chọn.
    /// </summary>
    public static IReadOnlyList<GameMode> GetBlocked(IEnumerable<GameMode> selected)
    {
        ArgumentNullException.ThrowIfNull(selected);
        var chosen = selected.ToHashSet();
        return All.Select(m => m.Mode)
            .Where(m => !chosen.Contains(m) && chosen.Any(c => Conflicts(c, m)))
            .ToList();
    }

    /// <summary>
    /// Tạo rule cho các chế độ đã chọn, theo đúng thứ tự gọi chuẩn (bỏ chế độ chọn trùng).
    /// Báo lỗi nếu có hai chế độ xung đột.
    /// </summary>
    public static List<IGameRule> CreateRules(IEnumerable<GameMode> modes)
    {
        var chosen = Normalize(modes);
        for (int i = 0; i < chosen.Count; i++)
        {
            for (int j = i + 1; j < chosen.Count; j++)
            {
                if (Conflicts(chosen[i], chosen[j]))
                {
                    throw new ArgumentException(
                        $"Không bật chung được \"{Get(chosen[i]).Ten}\" và \"{Get(chosen[j]).Ten}\".", nameof(modes));
                }
            }
        }

        return chosen.Select(m => Get(m).CreateRule()).ToList();
    }

    /// <summary>Thay các rule trong <paramref name="settings"/> bằng rule của các chế độ đã chọn.</summary>
    public static void Apply(GameSettings settings, IEnumerable<GameMode> modes)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var rules = CreateRules(modes);
        settings.Rules.Clear();
        settings.Rules.AddRange(rules);
    }

    /// <summary>
    /// Tên hiển thị của tổ hợp chế độ, ví dụ "Không viền + Mọc tường" (dùng cho bảng điểm cao).
    /// Không chọn gì thì là "Cổ điển".
    /// </summary>
    public static string Describe(IEnumerable<GameMode> modes)
    {
        var chosen = Normalize(modes);
        return chosen.Count == 0 ? Get(GameMode.Classic).Ten : string.Join(" + ", chosen.Select(m => Get(m).Ten));
    }

    // Bỏ trùng và sắp theo thứ tự trong All.
    private static List<GameMode> Normalize(IEnumerable<GameMode> modes)
    {
        ArgumentNullException.ThrowIfNull(modes);
        var set = modes.ToHashSet();
        foreach (var mode in set)
        {
            Get(mode); // báo lỗi nếu giá trị enum không hợp lệ
        }

        return All.Select(m => m.Mode).Where(set.Contains).ToList();
    }
}
