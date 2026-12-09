using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;

namespace SnakeGame.UI;

/// <summary>Kiểu nút: màu viền và chữ.</summary>
public enum RetroButtonKind
{
    /// <summary>Viền xanh, rê chuột thì tô kín xanh.</summary>
    Normal,
    /// <summary>Nút chính: tô kín xanh sẵn, có quầng sáng, chữ có mũi tên ►.</summary>
    Primary,
    /// <summary>Nút nguy hiểm (thoát): viền và chữ đỏ.</summary>
    Danger,
    /// <summary>Nút vàng (lưu điểm, thẻ boss).</summary>
    Gold,
}

/// <summary>
/// Tự vẽ nút, ô chọn dạng nút, tiêu đề phát sáng và khung nhóm theo bản thiết kế retro.
/// Các control vẫn là control chuẩn của WinForms (do Designer tạo); lớp này chỉ nghe sự kiện <c>Paint</c>
/// và vẽ đè toàn bộ, nên code xử lý bấm nút của các form không đổi gì.
/// </summary>
internal static class RetroPainter
{
    /// <summary>Trạng thái vẽ của một nút: kiểu nút, đang rê chuột, đang bấm, bị khoá.</summary>
    internal sealed class ButtonState
    {
        public RetroButtonKind Kind;
        public bool Hover;
        public bool Pressed;
        public bool Blocked;
        /// <summary>Viết hoa chữ của nút (thẻ chế độ chơi thì giữ chữ thường như bản thiết kế).</summary>
        public bool Upper = true;
    }

    private static readonly ConditionalWeakTable<ButtonBase, ButtonState> States = new();

    /// <summary>Trạng thái của nút, tạo mới nếu nút chưa được gắn bộ vẽ.</summary>
    public static ButtonState StateOf(ButtonBase button) => States.GetValue(button, _ => new ButtonState());

    /// <summary>Nút có đang toả sáng không: đang rê chuột, là nút chính, hoặc là thẻ đang được chọn.</summary>
    public static bool IsGlowing(ButtonBase button)
    {
        if (!States.TryGetValue(button, out var state) || !button.Visible || !button.Enabled || state.Blocked)
            return false;
        return state.Hover || state.Kind == RetroButtonKind.Primary || button is CheckBox { Checked: true };
    }

    /// <summary>Màu chính của nút theo kiểu.</summary>
    public static Color AccentOf(ButtonBase button) => StateOf(button).Kind switch
    {
        RetroButtonKind.Danger => RetroTheme.Red,
        RetroButtonKind.Gold => RetroTheme.Yellow,
        _ => RetroTheme.Green,
    };

    /// <summary>Gắn bộ vẽ cho nút. Gọi một lần cho mỗi nút.</summary>
    public static void AttachButton(ButtonBase button, RetroButtonKind kind)
    {
        var state = StateOf(button);
        state.Kind = kind;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.UseVisualStyleBackColor = false;
        button.BackColor = RetroTheme.Surface;
        button.Cursor = Cursors.Hand;

        button.Paint += (_, e) => PaintButton(button, e.Graphics);
        button.MouseEnter += (_, _) => SetHover(button, true);
        button.MouseLeave += (_, _) => { state.Pressed = false; SetHover(button, false); };
        // Bíp lúc nhấn xuống chứ không đợi Click: nút mở form con bằng ShowDialog thì Click của form chạy trước
        // và chặn tới khi form con đóng, bíp theo Click sẽ kêu trễ.
        button.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Left)
                return;
            state.Pressed = true;
            button.Invalidate();
            if (button.Enabled)
                RetroSound.Click();
        };
        button.KeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.Space or Keys.Enter)
                RetroSound.Click();
        };
        button.MouseUp += (_, _) => { state.Pressed = false; button.Invalidate(); };
        button.TextChanged += (_, _) => button.Invalidate();
        button.EnabledChanged += (_, _) => Changed(button);
        if (button is CheckBox toggle)
            toggle.CheckedChanged += (_, _) => Changed(button);
    }

    private static void SetHover(ButtonBase button, bool hover)
    {
        StateOf(button).Hover = hover;
        Changed(button);
    }

    /// <summary>Vẽ lại nút và quầng sáng quanh nó (quầng sáng nằm trên nền form).</summary>
    public static void Changed(ButtonBase button)
    {
        button.Invalidate();
        (button.FindForm() as RetroForm)?.InvalidateAround(button);
    }

    /// <summary>
    /// Vẽ nút như <c>.pixel-btn</c> của bản thiết kế: nền chuyển màu tối, viền 2 điểm ảnh,
    /// vát cạnh (sáng ở trên trái, tối ở dưới phải). Rê chuột hoặc đang chọn thì tô kín màu chính, chữ đen.
    /// </summary>
    private static void PaintButton(ButtonBase button, Graphics g)
    {
        var state = StateOf(button);
        Rectangle r = button.ClientRectangle;
        if (r.Width <= 4 || r.Height <= 4)
            return;
        g.SmoothingMode = SmoothingMode.None;
        int b = Math.Max(2, RetroTheme.Px(button, 2));
        Color accent = AccentOf(button);
        bool selected = button is CheckBox { Checked: true };

        if (state.Blocked || !button.Enabled)
        {
            using var back = new SolidBrush(RetroTheme.Background);
            g.FillRectangle(back, r);
            using var dim = new Pen(RetroTheme.GreenDim, b) { Alignment = PenAlignment.Inset };
            g.DrawRectangle(dim, r);
            DrawLabel(button, g, r, RetroTheme.GreenDim, shadow: false, offsetY: 0);
            return;
        }

        bool filled = state.Hover || selected || state.Kind == RetroButtonKind.Primary;
        Color fill = state.Hover && (selected || state.Kind == RetroButtonKind.Primary) ? Color.White : accent;
        if (filled)
        {
            using var back = new SolidBrush(fill);
            g.FillRectangle(back, r);
        }
        else
        {
            using var back = new LinearGradientBrush(r, Color.FromArgb(20, 36, 20), Color.FromArgb(8, 16, 8), LinearGradientMode.Vertical);
            g.FillRectangle(back, r);
        }

        // Vát cạnh bên trong viền: trên trái sáng, dưới phải tối; bấm giữ thì chỉ còn bóng tối trên trái (nút lún xuống).
        var inner = Rectangle.Inflate(r, -b, -b);
        Color light = filled ? Color.White : accent;
        Color dark = filled ? ControlPaint.Dark(fill, 0.2f) : Color.FromArgb(0, 85, 34);
        if (state.Pressed)
        {
            light = Color.FromArgb(0, 51, 17);
            dark = filled ? fill : Color.FromArgb(8, 16, 8);
        }
        using (var lightBrush = new SolidBrush(light))
        {
            g.FillRectangle(lightBrush, inner.Left, inner.Top, inner.Width, b);
            g.FillRectangle(lightBrush, inner.Left, inner.Top, b, inner.Height);
        }
        using (var darkBrush = new SolidBrush(dark))
        {
            g.FillRectangle(darkBrush, inner.Left, inner.Bottom - b, inner.Width, b);
            g.FillRectangle(darkBrush, inner.Right - b, inner.Top, b, inner.Height);
        }

        using (var border = new Pen(filled && !state.Hover ? accent : (state.Hover ? fill : accent), b) { Alignment = PenAlignment.Inset })
            g.DrawRectangle(border, r);

        Color text = filled ? Color.Black : accent;
        DrawLabel(button, g, r, text, shadow: !filled, offsetY: state.Pressed ? 1 : (state.Hover ? -1 : 0));
    }

    /// <summary>
    /// Chữ đậm của nút, viết hoa, căn giữa; nút chính có mũi tên ► phía trước.
    /// Chữ không vừa nút thì thu nhỏ dần (nút có cỡ cố định trong Designer).
    /// </summary>
    private static void DrawLabel(ButtonBase button, Graphics g, Rectangle r, Color color, bool shadow, int offsetY)
    {
        var state = StateOf(button);
        string text = state.Upper ? RetroTheme.Upper(button.Text) : button.Text;
        bool arrow = state.Kind == RetroButtonKind.Primary;
        int pad = RetroTheme.Px(button, 10);
        int room = r.Width - 2 * pad;

        Font font = RetroFonts.Get(button.Font.SizeInPoints, FontStyle.Bold);
        Size size = TextRenderer.MeasureText(g, text, font, Size.Empty, TextFormatFlags.NoPadding);
        int arrowWidth = arrow ? size.Height / 2 : 0;
        int gap = arrow ? size.Height / 3 : 0;
        for (float scale = 0.95f; size.Width + arrowWidth + gap > room && scale > 0.55f; scale -= 0.05f)
        {
            font = RetroFonts.Get(button.Font.SizeInPoints * scale, FontStyle.Bold);
            size = TextRenderer.MeasureText(g, text, font, Size.Empty, TextFormatFlags.NoPadding);
            arrowWidth = arrow ? size.Height / 2 : 0;
            gap = arrow ? size.Height / 3 : 0;
        }

        int total = arrowWidth + gap + size.Width;
        int x = r.Left + (r.Width - total) / 2;
        int y = r.Top + (r.Height - size.Height) / 2 + offsetY;
        if (arrow)
        {
            int ah = size.Height / 2;
            int ay = y + (size.Height - ah) / 2;
            using var brush = new SolidBrush(color);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.FillPolygon(brush, [new Point(x, ay), new Point(x + arrowWidth, ay + ah / 2), new Point(x, ay + ah)]);
            g.SmoothingMode = SmoothingMode.None;
            x += arrowWidth + gap;
        }

        var box = new Rectangle(x, y, size.Width + 2, size.Height);
        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
        if (shadow)
            TextRenderer.DrawText(g, text, font, new Rectangle(box.X + 1, box.Y + 1, box.Width, box.Height), Color.Black, flags);
        TextRenderer.DrawText(g, text, font, box, color, flags);
    }

    /// <summary>Thông số của một tiêu đề phát sáng.</summary>
    private sealed class TitleState
    {
        public bool Underline;
        public float PulsePhase;
    }

    private static readonly ConditionalWeakTable<Label, TitleState> Titles = new();

    /// <summary>
    /// Biến nhãn thành tiêu đề phát sáng như <c>.title-glow</c>: chữ in hoa đậm, quầng xanh mờ nhấp nháy theo chu kỳ 2,5 giây,
    /// bóng đổ xanh tối lệch 3 điểm ảnh. Chữ "Game Over" thì màu đỏ, "Hạ được Boss!" thì màu vàng.
    /// </summary>
    /// <remarks>
    /// Nhãn vẫn giữ nguyên (code của form vẫn đổi <c>Text</c> được). Ở sự kiện <c>Paint</c>, vẽ lại nền form
    /// phía sau nhãn để xoá chữ gốc, rồi vẽ tiêu đề lên trên.
    /// Quầng sáng rộng hơn chữ nên nhãn được nới rộng ra (xem <see cref="RetroLayout"/>).
    /// </remarks>
    public static void AttachTitle(Label label, bool underline = false)
    {
        if (Titles.TryGetValue(label, out var existing))
        {
            existing.Underline = underline;
            return;
        }
        var state = new TitleState { Underline = underline };
        Titles.Add(label, state);
        label.BackColor = Color.Transparent;
        // Nhãn vẽ chữ gốc trước rồi mới tới sự kiện Paint; bật đệm đôi (thuộc tính protected, đặt qua reflection)
        // để chữ gốc bị xoá trong bộ đệm, không nháy lên màn hình mỗi lần quầng sáng nhấp nháy.
        typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?.SetValue(label, true);
        label.Paint += (_, e) => PaintTitle(label, e.Graphics, state);
        label.TextChanged += (_, _) => label.Invalidate();

        var timer = new System.Windows.Forms.Timer { Interval = 60 };
        timer.Tick += (_, _) =>
        {
            state.PulsePhase = (Environment.TickCount64 % 2500) / 2500f;
            if (label.Visible)
                label.Invalidate();
        };
        timer.Start();
        label.Disposed += (_, _) => timer.Dispose();
    }

    /// <summary>Nhãn này có phải tiêu đề phát sáng không.</summary>
    public static bool IsTitle(Label label) => Titles.TryGetValue(label, out _);

    private static void PaintTitle(Label label, Graphics g, TitleState state)
    {
        (label.FindForm() as RetroForm)?.PaintBackgroundBehind(label, g);
        string text = RetroTheme.Upper(label.Text);
        if (text.Length == 0)
            return;
        Color color = label.Text.Contains("Game Over", StringComparison.OrdinalIgnoreCase) ? RetroTheme.Red
            : label.Text.Contains("Boss", StringComparison.OrdinalIgnoreCase) ? RetroTheme.Yellow
            : RetroTheme.Green;
        FontFamily family = RetroFonts.Family ?? label.Font.FontFamily;
        float emPixels = label.Font.SizeInPoints * g.DpiY / 72f;
        Rectangle r = label.ClientRectangle;

        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var path = new GraphicsPath();
        path.AddString(text, family, (int)FontStyle.Bold, emPixels, r, format);

        g.SmoothingMode = SmoothingMode.AntiAlias;
        float pulse = 0.7f + 0.3f * MathF.Sin(state.PulsePhase * 2 * MathF.PI);

        // Quầng sáng: tô viền chữ bằng nét dày mờ rồi mỏng dần đậm dần.
        int[] widths = [RetroTheme.Px(label, 16), RetroTheme.Px(label, 10), RetroTheme.Px(label, 6)];
        int[] alphas = [22, 38, 60];
        for (int i = 0; i < widths.Length; i++)
        {
            using var glow = new Pen(Color.FromArgb((int)(alphas[i] * pulse), color), widths[i]) { LineJoin = LineJoin.Round };
            g.DrawPath(glow, path);
        }

        // Bóng đổ lệch xuống phải như text-shadow: 3px 3px #003814.
        int shift = RetroTheme.Px(label, 3);
        using (var shadowPath = (GraphicsPath)path.Clone())
        using (var shadow = new SolidBrush(color == RetroTheme.Red ? Color.FromArgb(70, 0, 20) : RetroTheme.GreenDim))
        {
            using var move = new Matrix();
            move.Translate(shift, shift);
            shadowPath.Transform(move);
            g.FillPath(shadow, shadowPath);
        }
        using (var fill = new SolidBrush(color))
            g.FillPath(fill, path);

        if (state.Underline)
        {
            // Thanh gạch dưới tiêu đề menu: dải xanh tối, hai ô vuông xanh ở hai đầu.
            RectangleF bounds = path.GetBounds();
            int h = RetroTheme.Px(label, 8);
            int y = (int)bounds.Bottom + RetroTheme.Px(label, 10);
            if (y + h <= r.Bottom)
            {
                var bar = new Rectangle((int)bounds.Left, y, (int)bounds.Width, h);
                using var dim = new SolidBrush(RetroTheme.GreenDim);
                using var dot = new SolidBrush(RetroTheme.Green);
                g.SmoothingMode = SmoothingMode.None;
                g.FillRectangle(dim, bar);
                int d = h - RetroTheme.Px(label, 2);
                g.FillRectangle(dot, bar.Left + 1, bar.Top + 1, d, d);
                g.FillRectangle(dot, bar.Right - d - 1, bar.Top + 1, d, d);
            }
        }
    }

    /// <summary>
    /// Khung nhóm (sảnh LAN) như ô "terminal" của bản thiết kế: viền xanh 2 điểm ảnh,
    /// tên nhóm in hoa chữ đen trên nhãn xanh ở góc trên trái.
    /// </summary>
    public static void AttachGroupBox(GroupBox group)
    {
        group.ForeColor = RetroTheme.Text;
        group.BackColor = Color.Transparent;
        group.Paint += (_, e) =>
        {
            var g = e.Graphics;
            Font font = RetroFonts.Get(Math.Max(8f, group.Font.SizeInPoints - 1), FontStyle.Bold);
            string text = RetroTheme.Upper(group.Text);
            Size size = TextRenderer.MeasureText(g, text, font, Size.Empty, TextFormatFlags.NoPadding);
            int top = group.Font.Height / 2;
            int b = Math.Max(2, RetroTheme.Px(group, 2));
            using (var border = new Pen(RetroTheme.Green, b) { Alignment = PenAlignment.Inset })
                g.DrawRectangle(border, 0, top - b / 2, group.Width - 1, group.Height - top + b / 2 - 1);

            // Che tên nhóm mặc định rồi vẽ nhãn xanh lên đúng chỗ đó.
            int pad = RetroTheme.Px(group, 6);
            var original = TextRenderer.MeasureText(g, group.Text, group.Font);
            var tag = new Rectangle(RetroTheme.Px(group, 6), 0, Math.Max(size.Width, original.Width) + 2 * pad, Math.Max(size.Height + 4, group.Font.Height));
            using (var back = new SolidBrush(RetroTheme.Green))
                g.FillRectangle(back, tag);
            TextRenderer.DrawText(g, text, font, tag, Color.Black,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        };
    }
}
