using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace SnakeGame.UI;

/// <summary>
/// Một khung vẽ trên nền form quanh một vùng (nhóm control), như các ô <c>border-2</c> của bản thiết kế:
/// nền đen mờ, viền màu, có thể có dòng tiêu đề, chấm nhấp nháy, quầng sáng, ô vuông ở hai góc.
/// </summary>
public sealed record RetroBox
{
    /// <summary>Vùng của khung theo toạ độ form; trả về null thì không vẽ (ví dụ control đang ẩn).</summary>
    public required Func<RetroForm, Rectangle?> Bounds { get; init; }
    /// <summary>Màu viền.</summary>
    public Color Color { get; init; } = RetroTheme.Green;
    /// <summary>Độ dày viền (điểm ảnh ở 96 DPI).</summary>
    public int Thickness { get; init; } = 2;
    /// <summary>Tô nền đen mờ bên trong khung.</summary>
    public bool Fill { get; init; } = true;
    /// <summary>Quầng sáng quanh khung.</summary>
    public bool Glow { get; init; }
    /// <summary>Control mà khung bao quanh; nếu bật <see cref="FocusGlow"/> thì khung sáng lên khi control này được chọn.</summary>
    public Control? Owner { get; init; }
    /// <summary>Sáng viền khi <see cref="Owner"/> đang được gõ (ô nhập).</summary>
    public bool FocusGlow { get; init; }
    /// <summary>Dòng tiêu đề trong khung, ví dụ "[ CÀI ĐẶT NHANH ]".</summary>
    public string? Header { get; init; }
    /// <summary>Chấm tròn nhấp nháy ở cuối dòng tiêu đề.</summary>
    public bool BlinkDot { get; init; }
    /// <summary>Ô vuông đặc ở góc trên trái và dưới phải.</summary>
    public bool CornerSquares { get; init; }

    /// <summary>Khung quanh một control, cách control <paramref name="pad"/> điểm ảnh.</summary>
    public static RetroBox Around(Control control, int pad, Color color) => new()
    {
        Bounds = form => control.Visible && control.Parent is not null
            ? Rectangle.Inflate(form.ToForm(control), RetroTheme.Px(form, pad), RetroTheme.Px(form, pad))
            : null,
        Owner = control,
        Color = color,
    };

    /// <summary>Khung bao trọn nhiều control.</summary>
    public static RetroBox AroundAll(int pad, Color color, params Control[] controls) => new()
    {
        Bounds = form =>
        {
            Rectangle? union = null;
            foreach (var c in controls.Where(c => c.Visible && c.Parent is not null))
                union = union is { } u ? Rectangle.Union(u, form.ToForm(c)) : form.ToForm(c);
            return union is { } r ? Rectangle.Inflate(r, RetroTheme.Px(form, pad), RetroTheme.Px(form, pad)) : null;
        },
        Color = color,
    };
}

/// <summary>
/// Form cơ sở có giao diện retro. Form nào kế thừa lớp này thì trước khi hiện sẽ được tô theo <see cref="RetroTheme"/>
/// và sắp lại bố cục theo <see cref="RetroLayout"/>. Nền vẽ lưới mờ, vạch quét như màn hình CRT, khung pixel
/// có quầng sáng, các khung phụ (<see cref="Boxes"/>) và quầng sáng quanh nút đang rê chuột.
/// </summary>
/// <remarks>
/// Tô ở <see cref="OnLoad"/> chứ không ở hàm dựng: lúc đó <c>InitializeComponent</c> và phần code tạo control
/// trong hàm dựng của form con đã chạy xong, nên control tạo bằng code cũng được tô.
/// Trong trình thiết kế (Designer) thì không tô, để màu retro không bị ghi vào file Designer.
/// Mọi thứ trang trí đều vẽ trên nền form (<see cref="OnPaintBackground"/>); control nền trong suốt
/// (nhãn, panel) tự vẽ lại phần nền đó nên thấy được trang trí phía sau.
/// </remarks>
public class RetroForm : Form
{
    /// <summary>Thuộc tính DWM: thanh tiêu đề chế độ tối (Windows 10 bản 20H1 trở lên).</summary>
    private const int DwmUseImmersiveDarkMode = 20;
    /// <summary>Thuộc tính DWM: màu viền cửa sổ (Windows 11).</summary>
    private const int DwmBorderColor = 34;
    /// <summary>Thuộc tính DWM: màu nền thanh tiêu đề (Windows 11).</summary>
    private const int DwmCaptionColor = 35;
    /// <summary>Thuộc tính DWM: màu chữ thanh tiêu đề (Windows 11).</summary>
    private const int DwmTextColor = 36;
    /// <summary>Thuộc tính DWM: ẩn cửa sổ khỏi màn hình mà Windows vẫn coi là đang hiện (Windows 8 trở lên).</summary>
    private const int DwmCloak = 13;

    /// <summary>Nền trong khung pixel, sáng hơn nền form một chút như <c>.pixel-box</c>.</summary>
    private static readonly Color FrameFill = Color.FromArgb(11, 19, 11);

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    /// <summary>Chữ vẽ bằng GDI mặc định bỏ qua phép dời toạ độ của Graphics; cờ này giữ lại.</summary>
    private const TextFormatFlags KeepTransform =
        TextFormatFlags.NoPadding | TextFormatFlags.PreserveGraphicsTranslateTransform | TextFormatFlags.PreserveGraphicsClipping;

    private readonly System.Windows.Forms.Timer _blink = new() { Interval = 80 };

    // Tỉ lệ WinForms đã co giãn form lúc dựng (AutoScaleMode của Designer), nhân dồn qua các lần ScaleControl
    // trước OnLoad. Xem EvenOutAutoScale.
    private SizeF _autoScaled = new(1f, 1f);
    private bool _loaded;

    // Đang hiện form: cửa sổ được che (cloak) tới khi vẽ xong lần đầu. Xem SetVisibleCore.
    private bool _revealing;

    /// <summary>Bật vẽ đệm đôi để nền không nháy khi vẽ lại.</summary>
    public RetroForm()
    {
        DoubleBuffered = true;
        _blink.Tick += (_, _) =>
        {
            foreach (var box in Boxes.Where(b => b.BlinkDot))
                if (DotBounds(box) is { } dot)
                    Invalidate(Rectangle.Inflate(dot, Px(8), Px(8)), true);
        };
    }

    /// <summary>Vẽ khung pixel quanh nội dung form. Tắt với form mà nội dung lấp kín (ván chơi, sảnh LAN).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowFrame { get; set; } = true;

    /// <summary>Dòng chữ nhỏ ở đầu form, phía trên khung (chỉ menu chính dùng).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? HeaderText { get; set; }

    /// <summary>Thanh khúc rắn xanh ở cuối form, phía dưới khung (chỉ menu chính dùng).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowSnakeFooter { get; set; }

    /// <summary>Các khung phụ vẽ trên nền form.</summary>
    public List<RetroBox> Boxes { get; } = [];

    /// <summary>
    /// Tỉ lệ phóng to khi toàn màn hình (<see cref="RetroFullScreen"/>); 1 khi là cửa sổ thường.
    /// <see cref="Px"/> đã nhân sẵn tỉ lệ này nên khung, viền, quầng sáng to theo.
    /// </summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float Zoom { get; internal set; } = 1f;

    /// <summary>Khoảng dời nội dung vào giữa màn hình khi toàn màn hình (cùng với <see cref="Zoom"/>).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Point ContentOffset { get; internal set; }

    /// <summary>Đang toàn màn hình thì giữ trạng thái cũ để trả lại; null là cửa sổ thường.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal RetroFullScreen.State? FullScreenState { get; set; }

    /// <summary>
    /// Đổi một khung tính sẵn theo cỡ cửa sổ thường (toạ độ cố định, không bám theo control nào) sang cỡ hiện tại:
    /// toàn màn hình thì nhân <see cref="Zoom"/> và dời <see cref="ContentOffset"/>.
    /// </summary>
    public Rectangle MapDesign(Rectangle r) => Zoom == 1f && ContentOffset.IsEmpty
        ? r
        : new Rectangle(
            (int)MathF.Round(r.X * Zoom) + ContentOffset.X,
            (int)MathF.Round(r.Y * Zoom) + ContentOffset.Y,
            (int)MathF.Round(r.Width * Zoom),
            (int)MathF.Round(r.Height * Zoom));

    /// <summary>Đổi kích thước thiết kế (96 DPI) ra điểm ảnh thật của form này.</summary>
    public int Px(float logical) => RetroTheme.Px(this, logical);

    /// <summary>Vùng của control theo toạ độ form.</summary>
    public Rectangle ToForm(Control control) =>
        control.Parent is null ? control.Bounds : RectangleToClient(control.Parent.RectangleToScreen(control.Bounds));

    /// <summary>Vẽ lại vùng quanh control (quầng sáng, viền ô nhập nằm ngoài control).</summary>
    public void InvalidateAround(Control control)
    {
        if (IsHandleCreated && control.Parent is not null)
            Invalidate(Rectangle.Inflate(ToForm(control), Px(18), Px(18)), true);
    }

    /// <summary>Vùng bên trong khung pixel (đã trừ dải tiêu đề và thanh rắn nếu có).</summary>
    public Rectangle FrameBounds
    {
        get
        {
            Rectangle r = ClientRectangle;
            int side = Px(18);
            int top = side + (HeaderText is null ? 0 : Px(26));
            int bottom = side + (ShowSnakeFooter ? Px(20) : 0);
            return Rectangle.FromLTRB(r.Left + side, r.Top + top, r.Right - side, r.Bottom - bottom);
        }
    }

    protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
    {
        if (!_loaded)
            _autoScaled = new SizeF(_autoScaled.Width * factor.Width, _autoScaled.Height * factor.Height);
        base.ScaleControl(factor, specified);
    }

    /// <summary>
    /// Cho hai chiều co giãn cùng một tỉ lệ. Form trong Designer dùng <see cref="AutoScaleMode.Font"/>, tỉ lệ lấy theo
    /// cỡ chữ Segoe UI 9 đo ở màn hiện tại: ở 125% là 8×20, ở 100% là 7×15, nên mở form thiết kế ở 125% trên màn 100%
    /// thì ngang co 0,875 mà dọc co 0,75. Form bẹt đi, chữ (vẫn co đúng 0,8 theo DPI) đè lên nhau.
    /// Giãn chiều co nhiều hơn cho bằng chiều kia; ở 125% hai chiều vốn bằng nhau nên không đổi gì.
    /// </summary>
    private void EvenOutAutoScale()
    {
        float x = _autoScaled.Width, y = _autoScaled.Height;
        if (x <= 0 || y <= 0 || MathF.Abs(x - y) < 0.01f)
            return;

        float even = MathF.Max(x, y);
        Scale(new SizeF(even / x, even / y));
    }

    /// <summary>Tô giao diện và sắp bố cục cho form và mọi control con trước khi form hiện lần đầu.</summary>
    protected override void OnLoad(EventArgs e)
    {
        _loaded = true;
        if (!DesignMode)
        {
            EvenOutAutoScale();
            RetroLayout.Prepare(this);
            RetroTheme.Apply(this);
            RetroLayout.Arrange(this);
            if (Boxes.Any(b => b.BlinkDot))
                _blink.Start();
            if (this is GameForm or LanGameForm)
                CenterToScreen(); // màn chơi luôn mở giữa màn hình, tính theo cỡ sau khi co giãn DPI
            RetroFullScreen.Sync(this); // người chơi đã bật toàn màn hình ở màn trước
        }
        base.OnLoad(e);
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        // Quay lại màn này sau khi bật/tắt toàn màn hình ở màn khác: theo lựa chọn mới.
        if (!DesignMode && IsHandleCreated)
            RetroFullScreen.Sync(this);

        // Các màn chờ phát nhạc menu; đang phát rồi thì phát tiếp. Màn kết quả, hộp thoại giữ nguyên nhạc đang có.
        if (!DesignMode && this is MainMenuForm or ModeSelectForm or HelpForm or HighScoreForm or LanLobbyForm)
            GameMusic.Play(MusicTrack.Menu);
    }

    /// <summary>F11 bật/tắt toàn màn hình ở mọi màn chính.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F11 && !DesignMode && RetroFullScreen.CanUse(this))
        {
            RetroFullScreen.Toggle(this);
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    /// <summary>Đổi màu thanh tiêu đề và viền cửa sổ ngay khi Windows tạo cửa sổ.</summary>
    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (DesignMode)
            return;

        // Windows cũ không biết các thuộc tính này thì trả mã lỗi chứ không ném ngoại lệ, nên cứ gọi.
        if (_revealing)
            SetWindowAttribute(DwmCloak, 1); // cửa sổ vừa được tạo để hiện lần đầu: che tới khi vẽ xong
        SetWindowAttribute(DwmUseImmersiveDarkMode, 1);
        SetWindowAttribute(DwmCaptionColor, ToColorRef(RetroTheme.Background));
        SetWindowAttribute(DwmBorderColor, ToColorRef(RetroTheme.Green));
        SetWindowAttribute(DwmTextColor, ToColorRef(RetroTheme.Green));
    }

    /// <summary>
    /// Hiện form mà không lộ khung trắng. Windows đưa cửa sổ lên màn hình ngay khi hiện, trước khi form kịp vẽ
    /// (nền, lưới, quầng sáng, hàng chục control), nên mỗi lần chuyển form lại thấy nền trắng loé lên.
    /// Ở đây che cửa sổ bằng DWM cloak, hiện, ép vẽ xong cả form lẫn control con, rồi mới bỏ che.
    /// </summary>
    protected override void SetVisibleCore(bool value)
    {
        bool reveal = value && !Visible && !DesignMode;
        if (!reveal)
        {
            base.SetVisibleCore(value);
            return;
        }

        _revealing = true;
        try
        {
            if (IsHandleCreated)
                SetWindowAttribute(DwmCloak, 1); // hiện lại form đã có cửa sổ (menu sau khi đóng màn con)
            base.SetVisibleCore(true); // chưa có cửa sổ thì tạo ở đây, OnHandleCreated che luôn
            if (IsHandleCreated)
                PaintTree(this);
        }
        finally
        {
            _revealing = false;
            if (IsHandleCreated)
                SetWindowAttribute(DwmCloak, 0);
        }
    }

    // Vẽ ngay phần đang chờ vẽ của control và mọi control con, không chờ vòng lặp tin nhắn.
    private static void PaintTree(Control control)
    {
        control.Update();
        foreach (Control child in control.Controls)
            if (child.Visible)
                PaintTree(child);
    }

    /// <summary>Dừng đồng hồ nhấp nháy khi form đóng.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _blink.Dispose();
        base.Dispose(disposing);
    }

    /// <summary>
    /// Vẽ nền theo thứ tự: màu nền, khung pixel, lưới mờ, các khung phụ, quầng sáng quanh nút, vạch quét.
    /// Control trong suốt cũng gọi hàm này (đã dời toạ độ) để vẽ phần nền nằm sau nó.
    /// </summary>
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (DesignMode)
        {
            base.OnPaintBackground(e);
            return;
        }
        PaintRetroBackground(e.Graphics, e.ClipRectangle);
    }

    /// <summary>
    /// Vẽ lại phần nền form nằm sau <paramref name="control"/> lên <paramref name="g"/> của chính control đó.
    /// Tiêu đề phát sáng dùng hàm này để xoá chữ gốc mà nhãn vừa vẽ rồi vẽ tiêu đề lên nền sạch.
    /// </summary>
    internal void PaintBackgroundBehind(Control control, Graphics g)
    {
        Rectangle r = ToForm(control);
        GraphicsState saved = g.Save();
        g.TranslateTransform(-r.X, -r.Y);
        PaintRetroBackground(g, r);
        g.Restore(saved);
    }

    private void PaintRetroBackground(Graphics g, Rectangle clip)
    {
        g.SmoothingMode = SmoothingMode.None;
        // Tự tô màu nền (không gọi base) vì base có thể vẽ thẳng bằng GDI, bỏ qua phép dời toạ độ ở PaintBackgroundBehind.
        using (var back = new SolidBrush(BackColor))
            g.FillRectangle(back, clip);

        if (ShowFrame)
        {
            using var fill = new SolidBrush(FrameFill);
            g.FillRectangle(fill, FrameBounds);
        }
        PaintGrid(g, ClientRectangle);
        if (ShowFrame)
            PaintFrame(g);
        if (HeaderText is not null)
            PaintHeader(g);
        if (ShowSnakeFooter)
            PaintSnakeFooter(g);
        foreach (var box in Boxes)
            PaintBox(g, box);
        PaintButtonGlows(g, this);
        PaintScanlines(g, clip);
    }

    /// <summary>Lưới mờ cách nhau 24 điểm ảnh như nền của bản thiết kế.</summary>
    private void PaintGrid(Graphics g, Rectangle area)
    {
        int step = Math.Max(8, Px(RetroTheme.GridSize));
        using var pen = new Pen(RetroTheme.GridLine);
        for (int x = area.Left - area.Left % step; x < area.Right; x += step)
            g.DrawLine(pen, x, area.Top, x, area.Bottom);
        for (int y = area.Top - area.Top % step; y < area.Bottom; y += step)
            g.DrawLine(pen, area.Left, y, area.Right, y);
    }

    /// <summary>Vạch quét ngang mờ mỗi 4 điểm ảnh, giống màn hình CRT (<c>.scanlines</c>).</summary>
    private void PaintScanlines(Graphics g, Rectangle clip)
    {
        int step = Math.Max(3, Px(4));
        using var dark = new SolidBrush(Color.FromArgb(38, 0, 0, 0));
        for (int y = clip.Top - clip.Top % step + step / 2; y < clip.Bottom; y += step)
            g.FillRectangle(dark, clip.Left, y, clip.Width, step / 2);
    }

    /// <summary>
    /// Khung pixel (<c>.pixel-box</c>): cách nội dung 4 điểm ảnh là viền xanh dày 3 điểm ảnh, ngoài cùng quầng sáng;
    /// hai ô vuông ở góc trên trái và hai ô ở góc dưới phải.
    /// </summary>
    private void PaintFrame(Graphics g)
    {
        Rectangle inner = FrameBounds;
        int gap = Px(4), line = Math.Max(2, Px(3));
        var ring = Rectangle.Inflate(inner, gap + line, gap + line);

        for (int i = 6; i >= 1; i--)
        {
            using var glow = new Pen(Color.FromArgb(10 + (6 - i) * 6, RetroTheme.Green), Px(3));
            g.DrawRectangle(glow, Rectangle.Inflate(ring, i * Px(3), i * Px(3)));
        }
        using (var green = new SolidBrush(RetroTheme.Green))
        {
            g.FillRectangle(green, ring.Left, ring.Top, ring.Width, line);
            g.FillRectangle(green, ring.Left, ring.Bottom - line, ring.Width, line);
            g.FillRectangle(green, ring.Left, ring.Top, line, ring.Height);
            g.FillRectangle(green, ring.Right - line, ring.Top, line, ring.Height);
        }

        int sq = Px(14), step = sq + Px(4);
        var topLeft = new Point(ring.Left - sq / 2, ring.Top - sq / 2);
        var bottomRight = new Point(ring.Right - sq / 2, ring.Bottom - sq / 2);
        PaintSquare(g, new Rectangle(topLeft.X, topLeft.Y, sq, sq), RetroTheme.Green);
        PaintSquare(g, new Rectangle(topLeft.X + step, topLeft.Y, sq, sq), RetroTheme.GreenDark);
        PaintSquare(g, new Rectangle(bottomRight.X, bottomRight.Y, sq, sq), RetroTheme.Green);
        PaintSquare(g, new Rectangle(bottomRight.X - step, bottomRight.Y, sq, sq), RetroTheme.GreenDark);
    }

    private static void PaintSquare(Graphics g, Rectangle r, Color color)
    {
        using var fill = new SolidBrush(color);
        g.FillRectangle(fill, r);
        g.DrawRectangle(Pens.Black, r);
    }

    /// <summary>Dải đầu form: bốn ô vuông nhỏ dần như đầu và thân rắn, rồi dòng chữ giãn cách.</summary>
    private void PaintHeader(Graphics g)
    {
        int x = FrameBounds.Left - Px(4);
        int mid = Px(18);
        int[] sizes = [Px(14), Px(12), Px(12), Px(9)];
        Color[] colors = [RetroTheme.Green, RetroTheme.GreenDark, RetroTheme.GreenDark, RetroTheme.GreenDim];
        for (int i = 0; i < sizes.Length; i++)
        {
            using var fill = new SolidBrush(colors[i]);
            g.FillRectangle(fill, x, mid - sizes[i] / 2, sizes[i], sizes[i]);
            x += sizes[i] + Px(4);
        }

        x += Px(10);
        Font font = RetroFonts.Get(9.5f * Zoom, FontStyle.Bold);
        int spacing = Px(4);
        foreach (char ch in HeaderText!)
        {
            string s = ch.ToString();
            Size size = TextRenderer.MeasureText(g, s, font, Size.Empty, TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, s, font, new Point(x, mid - size.Height / 2), RetroTheme.Green, KeepTransform);
            x += (ch == ' ' ? size.Width * 2 : size.Width) + spacing;
        }
    }

    /// <summary>Thanh khúc rắn: các đoạn 12 điểm ảnh xanh sáng, xanh tối xen nhau (<c>.snake-border-h</c>).</summary>
    private void PaintSnakeFooter(Graphics g)
    {
        Rectangle frame = FrameBounds;
        int h = Px(8), seg = Px(12);
        int y = ClientRectangle.Bottom - Px(14) - h / 2;
        using var bright = new SolidBrush(RetroTheme.Green);
        using var dim = new SolidBrush(RetroTheme.GreenDim);
        for (int x = frame.Left, i = 0; x < frame.Right; x += seg, i++)
            g.FillRectangle(i % 2 == 0 ? bright : dim, x, y, Math.Min(seg, frame.Right - x), h);
    }

    private void PaintBox(Graphics g, RetroBox box)
    {
        if (box.Bounds(this) is not { } r)
            return;
        bool focused = box.FocusGlow && box.Owner is { ContainsFocus: true };
        Color color = box.Color;

        if (box.Glow || focused)
            PaintGlow(g, r, focused ? RetroTheme.Green : box.Color, focused ? 4 : 6);
        if (box.Fill)
        {
            using var fill = new SolidBrush(Color.FromArgb(200, 0, 0, 0));
            g.FillRectangle(fill, r);
        }
        int b = Math.Max(1, Px(box.Thickness));
        using (var pen = new Pen(color, b) { Alignment = PenAlignment.Inset })
            g.DrawRectangle(pen, r);

        if (box.CornerSquares)
        {
            int sq = Px(14);
            using var fill = new SolidBrush(box.Color);
            g.FillRectangle(fill, r.Left - sq / 2, r.Top - sq / 2, sq, sq);
            g.FillRectangle(fill, r.Right - sq / 2, r.Bottom - sq / 2, sq, sq);
        }

        if (box.Header is not null)
        {
            Font font = RetroFonts.Get(10f * Zoom, FontStyle.Bold);
            int pad = Px(14);
            Size size = TextRenderer.MeasureText(g, box.Header, font, Size.Empty, TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, box.Header, font, new Point(r.Left + pad, r.Top + pad), box.Color, KeepTransform);
            int lineY = r.Top + pad + size.Height + Px(8);
            using var line = new Pen(Color.FromArgb(80, box.Color));
            g.DrawLine(line, r.Left + pad, lineY, r.Right - pad, lineY);
        }

        if (box.BlinkDot && DotBounds(box) is { } dot)
        {
            // Như animate-ping: chấm đặc ở giữa, vòng mờ to dần rồi biến mất.
            float t = (Environment.TickCount64 % 1000) / 1000f;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var ring = RectangleF.Inflate(dot, dot.Width * t, dot.Height * t);
            using (var ping = new SolidBrush(Color.FromArgb((int)(150 * (1 - t)), box.Color)))
                g.FillEllipse(ping, ring);
            using (var solid = new SolidBrush(box.Color))
                g.FillEllipse(solid, dot);
            g.SmoothingMode = SmoothingMode.None;
        }
    }

    /// <summary>Chỗ của chấm nhấp nháy: cuối dòng tiêu đề của khung.</summary>
    private Rectangle? DotBounds(RetroBox box)
    {
        if (box.Bounds(this) is not { } r)
            return null;
        int d = Px(10), pad = Px(14);
        int textHeight = RetroFonts.Get(10f * Zoom, FontStyle.Bold).Height;
        return new Rectangle(r.Right - pad - d, r.Top + pad + (textHeight - d) / 2, d, d);
    }

    /// <summary>Quầng sáng: các viền mờ to dần quanh vùng, như <c>box-shadow: 0 0 14px</c>.</summary>
    private void PaintGlow(Graphics g, Rectangle r, Color color, int layers)
    {
        int step = Math.Max(1, Px(2));
        for (int i = layers; i >= 1; i--)
        {
            using var pen = new Pen(Color.FromArgb(14 + (layers - i) * 10, color), step);
            g.DrawRectangle(pen, Rectangle.Inflate(r, i * step, i * step));
        }
    }

    /// <summary>Quầng sáng quanh nút đang rê chuột, nút chính và thẻ chế độ đang chọn.</summary>
    private void PaintButtonGlows(Graphics g, Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            if (child is BoardControl)
                continue;
            if (child is ButtonBase button && RetroPainter.IsGlowing(button))
                PaintGlow(g, ToForm(button), RetroPainter.AccentOf(button), 7);
            if (child.HasChildren)
                PaintButtonGlows(g, child);
        }
    }

    private void SetWindowAttribute(int attribute, int value) =>
        DwmSetWindowAttribute(Handle, attribute, ref value, sizeof(int));

    /// <summary>DWM nhận màu dạng COLORREF: 0x00BBGGRR.</summary>
    private static int ToColorRef(Color color) => color.R | (color.G << 8) | (color.B << 16);
}
