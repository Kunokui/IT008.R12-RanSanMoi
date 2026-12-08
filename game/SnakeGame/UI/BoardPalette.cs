using System.Drawing.Drawing2D;

namespace SnakeGame.UI;

/// <summary>
/// Màu và nét vẽ neon của bàn chơi (nền đen, rắn và mồi phát sáng), cùng tông với <see cref="RetroTheme"/>.
/// </summary>
/// <remarks>
/// Gom màu về một chỗ để <see cref="BoardControl"/> chỉ cần gọi tên màu, đổi tông thì sửa ở đây.
/// </remarks>
internal static class BoardPalette
{
    /// <summary>Nền ngoài bàn chơi (phần thừa hai bên khi bàn không vuông với control).</summary>
    public static readonly Color Background = RetroTheme.Background;

    /// <summary>Nền trong bàn chơi, sáng hơn nền ngoài một chút để thấy mép bàn.</summary>
    public static readonly Color BoardFill = Color.FromArgb(9, 16, 10);

    /// <summary>Đường lưới: xanh rất mờ.</summary>
    public static readonly Color GridLine = Color.FromArgb(26, 0, 255, 102);

    /// <summary>Viền khiên.</summary>
    public static readonly Color Shield = Color.FromArgb(0, 229, 255);

    /// <summary>Mồi thường: đỏ neon như nút "Thoát".</summary>
    public static readonly Color Food = RetroTheme.Red;

    /// <summary>Mồi độc: ruột tím tối, dấu X tím sáng (không dùng xanh để khỏi lẫn với rắn).</summary>
    public static readonly Color PoisonFill = Color.FromArgb(52, 10, 70);

    public static readonly Color PoisonMark = Color.FromArgb(200, 90, 255);

    /// <summary>Tường: khối xanh tối, viền xanh vừa.</summary>
    public static readonly Color WallFill = Color.FromArgb(0, 46, 18);

    public static readonly Color WallEdge = RetroTheme.GreenDark;

    /// <summary>Rắn chết.</summary>
    public static readonly Color Dead = Color.FromArgb(70, 82, 72);

    /// <summary>Boss lúc thường: tím neon (không trùng 4 màu rắn).</summary>
    public static readonly Color Boss = Color.FromArgb(175, 85, 255);

    /// <summary>Boss nổi giận: đỏ neon.</summary>
    public static readonly Color BossEnraged = RetroTheme.Red;

    /// <summary>Ô boss sắp đánh và đang đánh.</summary>
    public static readonly Color Danger = Color.FromArgb(255, 40, 60);

    /// <summary>Đạn của người chơi và mồi đạn: xanh lơ.</summary>
    public static readonly Color Bullet = Color.FromArgb(0, 229, 255);

    /// <summary>4 màu rắn theo id: xanh lá, xanh lơ, hồng, vàng. Bốn màu khác hẳn nhau để chơi 4 người không nhầm.</summary>
    public static Color[] SnakeColors =>
    [
        RetroTheme.Green,
        Color.FromArgb(0, 229, 255),
        Color.FromArgb(255, 64, 200),
        RetroTheme.Yellow,
    ];

    /// <summary>4 màu cặp cổng: xanh dương, trắng, cam, vàng nhạt. Không dùng tím vì mồi độc đã tím.</summary>
    public static Color[] PortalColors =>
    [
        Color.FromArgb(0, 170, 255),
        Color.FromArgb(235, 235, 255),
        Color.FromArgb(255, 120, 40),
        Color.FromArgb(255, 240, 120),
    ];

    /// <summary>
    /// Màu đầu rắn: pha thân với trắng cho sáng hơn thân, để biết hướng đầu.
    /// </summary>
    public static Color HeadOf(Color body) => Blend(body, Color.White, 0.45f);

    /// <summary>
    /// Pha hai màu, <paramref name="amount"/> = 0 là <paramref name="a"/>, 1 là <paramref name="b"/>.
    /// </summary>
    public static Color Blend(Color a, Color b, float amount) => Color.FromArgb(
        a.A,
        (int)(a.R + (b.R - a.R) * amount),
        (int)(a.G + (b.G - a.G) * amount),
        (int)(a.B + (b.B - a.B) * amount));

    /// <summary>
    /// Vẽ quầng sáng quanh một hình chữ nhật: vài lớp to dần, mờ dần.
    /// </summary>
    /// <remarks>
    /// GDI+ không có bộ lọc làm mờ, nên giả bằng cách chồng các lớp trong suốt. Cách này rẻ, vẽ trăm ô mỗi khung hình vẫn nhẹ.
    /// </remarks>
    public static void Glow(Graphics g, RectangleF rect, Color color, float spread, int strength = 46, bool round = false)
    {
        const int layers = 3;
        for (int i = layers; i >= 1; i--)
        {
            float grow = spread * i / layers;
            RectangleF r = RectangleF.Inflate(rect, grow, grow);
            using var brush = new SolidBrush(Color.FromArgb(strength / i, color));
            if (round)
                g.FillEllipse(brush, r);
            else
                g.FillRectangle(brush, r);
        }
    }

    /// <summary>
    /// Ô pixel: ruột màu, mép trên sáng, mép dưới tối như nút trên form.
    /// </summary>
    public static void PixelCell(Graphics g, RectangleF cell, Color color)
    {
        using var fill = new SolidBrush(color);
        g.FillRectangle(fill, cell);

        float edge = Math.Max(1f, cell.Width * 0.12f);
        using var light = new SolidBrush(Color.FromArgb((int)color.A, Blend(color, Color.White, 0.5f)));
        using var dark = new SolidBrush(Color.FromArgb(Math.Min(140, (int)color.A), Color.Black));
        g.FillRectangle(light, cell.Left, cell.Top, cell.Width, edge);
        g.FillRectangle(dark, cell.Left, cell.Bottom - edge, cell.Width, edge);
    }

    /// <summary>
    /// Chữ giữa bàn có viền phát sáng (dùng cho "TẠM DỪNG").
    /// </summary>
    public static void GlowText(Graphics g, string text, Font font, RectangleF bounds, Color color)
    {
        using var format = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
        };
        using var path = new GraphicsPath();
        float emSize = g.DpiY * font.SizeInPoints / 72f;
        path.AddString(text, font.FontFamily, (int)font.Style, emSize, bounds, format);

        SmoothingMode old = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        foreach ((float width, int alpha) in new[] { (14f, 30), (8f, 55), (4f, 90) })
        {
            using var pen = new Pen(Color.FromArgb(alpha, color), width) { LineJoin = LineJoin.Round };
            g.DrawPath(pen, path);
        }
        using var brush = new SolidBrush(color);
        g.FillPath(brush, path);
        g.SmoothingMode = old;
    }
}
