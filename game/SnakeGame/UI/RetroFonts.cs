using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace SnakeGame.UI;

/// <summary>
/// Nạp font Chakra Petch nhúng trong exe (Assets/Fonts, giấy phép SIL OFL 1.1) để máy nào chạy game cũng có,
/// không cần cài font vào Windows.
/// </summary>
/// <remarks>
/// WinForms vẽ chữ bằng hai bộ khác nhau: GDI (<see cref="TextRenderer"/>, nhãn và nút mặc định dùng) và GDI+
/// (<see cref="Graphics.DrawString"/>, <see cref="System.Drawing.Drawing2D.GraphicsPath.AddString(string, FontFamily, int, float, PointF, StringFormat)"/>).
/// <see cref="PrivateFontCollection"/> chỉ báo font cho GDI+, nên còn phải gọi <c>AddFontMemResourceEx</c> để GDI cũng thấy.
/// Nạp lỗi thì dùng Segoe UI, game vẫn chạy.
/// </remarks>
internal static class RetroFonts
{
    private const string FallbackFamily = "Segoe UI";
    private static readonly string[] Files = ["ChakraPetch-Regular.ttf", "ChakraPetch-Bold.ttf"];

    private static readonly PrivateFontCollection Collection = new();
    private static readonly Dictionary<(float Size, FontStyle Style), Font> Cache = [];

    [DllImport("gdi32.dll")]
    private static extern IntPtr AddFontMemResourceEx(IntPtr data, uint length, IntPtr reserved, ref uint fonts);

    /// <summary>Họ font Chakra Petch, hoặc null nếu nạp không được.</summary>
    public static FontFamily? Family { get; }

    static RetroFonts()
    {
        try
        {
            foreach (string file in Files)
                Load(file);
            Family = Collection.Families.FirstOrDefault();
        }
        catch (Exception ex) when (ex is IOException or ExternalException or ArgumentException)
        {
            Family = null;
        }
    }

    private static void Load(string file)
    {
        using Stream? stream = typeof(RetroFonts).Assembly.GetManifestResourceStream("SnakeGame.Fonts." + file);
        if (stream is null)
            return;
        byte[] data = new byte[stream.Length];
        stream.ReadExactly(data);

        // GDI+ đọc font thẳng từ vùng nhớ này suốt lúc chạy nên cấp phát một lần và không giải phóng.
        IntPtr memory = Marshal.AllocCoTaskMem(data.Length);
        Marshal.Copy(data, 0, memory, data.Length);
        Collection.AddMemoryFont(memory, data.Length);
        uint count = 0;
        AddFontMemResourceEx(memory, (uint)data.Length, IntPtr.Zero, ref count);
    }

    /// <summary>
    /// Font retro dùng chung để <b>vẽ chữ</b> (DrawString, TextRenderer) cỡ <paramref name="size"/> pt.
    /// Cùng cỡ và kiểu thì trả lại đúng một đối tượng, không phải Dispose.
    /// </summary>
    /// <remarks>
    /// Không gán font này vào <see cref="Control.Font"/>: code của form có thể <c>Dispose</c> font của control
    /// lúc đóng (GameForm, LanGameForm làm vậy), font dùng chung bị huỷ thì form mở sau báo lỗi
    /// "Parameter is not valid". Gán cho control thì dùng <see cref="Create"/>.
    /// </remarks>
    public static Font Get(float size, FontStyle style = FontStyle.Regular)
    {
        size = MathF.Round(size, 1);
        if (Cache.TryGetValue((size, style), out Font? font))
            return font;
        font = Create(size, style);
        Cache[(size, style)] = font;
        return font;
    }

    /// <summary>
    /// Font retro mới, riêng cho một control (<c>control.Font = RetroFonts.Create(...)</c>).
    /// Control (hoặc code của form) giữ và tự huỷ font này cũng không ảnh hưởng chỗ khác.
    /// </summary>
    public static Font Create(float size, FontStyle style = FontStyle.Regular)
    {
        size = MathF.Round(size, 1);
        return Family is { } family && family.IsStyleAvailable(style)
            ? new Font(family, size, style, GraphicsUnit.Point)
            : new Font(FallbackFamily, size, style, GraphicsUnit.Point);
    }
}
