using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SnakeGame.UI;

/// <summary>
/// Giao diện retro dùng chung cho mọi form, theo bản thiết kế web "Rắn săn mồi retro":
/// nền đen, chữ và viền xanh neon, font Chakra Petch, nút kiểu pixel vát cạnh, tiêu đề phát sáng.
/// Chỉ đổi cách vẽ lúc chạy, không sửa file Designer nào.
/// </summary>
/// <remarks>
/// Form muốn có giao diện này thì kế thừa <see cref="RetroForm"/>; form đó tự gọi <see cref="Apply"/>
/// rồi <see cref="RetroLayout.Arrange"/> trước khi hiện.
/// Bàn chơi (<see cref="BoardControl"/>) tự vẽ nên được bỏ qua cùng mọi control con của nó.
/// </remarks>
public static class RetroTheme
{
    /// <summary>Nền form.</summary>
    public static readonly Color Background = Color.FromArgb(6, 9, 6);
    /// <summary>Nền nút, bảng.</summary>
    public static readonly Color Surface = Color.FromArgb(13, 21, 13);
    /// <summary>Nền ô nhập, tối hơn nền nút một chút.</summary>
    public static readonly Color InputBackground = Color.FromArgb(5, 8, 5);
    /// <summary>Màu chính: viền, chữ nút, tiêu đề.</summary>
    public static readonly Color Green = Color.FromArgb(0, 255, 102);
    /// <summary>Xanh tối, dùng lúc bấm giữ nút.</summary>
    public static readonly Color GreenDark = Color.FromArgb(0, 163, 64);
    /// <summary>Xanh rất tối, dùng cho ô bị khoá, chữ phụ và đường kẻ.</summary>
    public static readonly Color GreenDim = Color.FromArgb(0, 56, 20);
    /// <summary>Chữ thường.</summary>
    public static readonly Color Text = Color.FromArgb(230, 255, 230);
    /// <summary>Nút nguy hiểm (thoát) và chữ Game Over.</summary>
    public static readonly Color Red = Color.FromArgb(255, 42, 85);
    /// <summary>Điểm số, hạng, nút lưu điểm.</summary>
    public static readonly Color Yellow = Color.FromArgb(255, 204, 0);
    /// <summary>Đường lưới mờ trên nền form, cách nhau <see cref="GridSize"/> điểm ảnh.</summary>
    public static readonly Color GridLine = Color.FromArgb(14, 0, 255, 102);
    /// <summary>Khoảng cách giữa hai đường lưới nền (điểm ảnh ở 96 DPI).</summary>
    public const int GridSize = 24;

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr hwnd, string? appName, string? idList);

    /// <summary>Nút có chữ này mặc định là nút nguy hiểm.</summary>
    private static readonly string[] DangerTexts = ["Thoát"];
    /// <summary>Nút có chữ này mặc định là nút chính.</summary>
    private static readonly string[] PrimaryTexts = ["BẮT ĐẦU", "Chơi", "Chơi lại"];
    /// <summary>Nút có chữ này mặc định là nút vàng.</summary>
    private static readonly string[] GoldTexts = ["Lưu Điểm"];

    /// <summary>Kiểu nút do form tự chọn, ưu tiên hơn cách đoán theo chữ.</summary>
    private static readonly ConditionalWeakTable<ButtonBase, StrongBox<RetroButtonKind>> RequestedKinds = new();

    /// <summary>Đánh dấu một nút là nút nguy hiểm (viền đỏ).</summary>
    public static void MarkDanger(ButtonBase button) => Mark(button, RetroButtonKind.Danger);

    /// <summary>Đánh dấu một nút là nút chính (tô kín xanh, có mũi tên).</summary>
    public static void MarkPrimary(ButtonBase button) => Mark(button, RetroButtonKind.Primary);

    /// <summary>Đặt kiểu cho một nút. Gọi trước hay sau khi form hiện đều được.</summary>
    public static void Mark(ButtonBase button, RetroButtonKind kind)
    {
        ArgumentNullException.ThrowIfNull(button);
        RequestedKinds.AddOrUpdate(button, new StrongBox<RetroButtonKind>(kind));
        RetroPainter.StateOf(button).Kind = kind;
        RetroPainter.Changed(button);
    }

    /// <summary>
    /// Đổi kích thước thiết kế (điểm ảnh ở 96 DPI) ra điểm ảnh thật theo đúng tỉ lệ form đã co giãn.
    /// Form của Designer co giãn theo cỡ font (<see cref="AutoScaleMode.Font"/>), có khi khác DPI màn hình,
    /// nên lấy tỉ lệ từ <see cref="ContainerControl.CurrentAutoScaleDimensions"/> (8 × 20 là 96 DPI).
    /// </summary>
    public static int Px(Control control, float logical) => (int)MathF.Round(logical * ScaleOf(control));

    /// <summary>
    /// Tỉ lệ co giãn của form chứa <paramref name="control"/> so với 96 DPI, nhân thêm <see cref="RetroForm.Zoom"/>
    /// khi form đang toàn màn hình.
    /// </summary>
    public static float ScaleOf(Control control)
    {
        Form? form = control as Form ?? control.FindForm();
        float zoom = form is RetroForm retro ? retro.Zoom : 1f;
        if (form is { AutoScaleMode: AutoScaleMode.Font })
            return form.CurrentAutoScaleDimensions.Height / 20f * zoom;
        return (form ?? control).DeviceDpi / 96f * zoom;
    }

    /// <summary>Viết hoa theo kiểu bản thiết kế (chữ tiếng Việt có dấu viết hoa bình thường).</summary>
    public static string Upper(string? text) => (text ?? "").ToUpperInvariant();

    /// <summary>Áp giao diện cho <paramref name="root"/> và mọi control con.</summary>
    public static void Apply(Control root)
    {
        ArgumentNullException.ThrowIfNull(root);
        if (root is BoardControl)
            return;

        switch (root)
        {
            case Form form:
                // Không đổi Font của form: form dùng AutoScaleMode.Font, đổi font sẽ làm form tự co giãn mọi control.
                form.BackColor = Background;
                form.ForeColor = Text;
                break;
            case CheckBox { Appearance: Appearance.Button } toggle:
                SetFont(toggle, FontStyle.Bold);
                RetroPainter.AttachButton(toggle, toggle.Text.Contains("boss", StringComparison.OrdinalIgnoreCase)
                    ? RetroButtonKind.Gold : RetroButtonKind.Normal);
                RetroPainter.StateOf(toggle).Upper = false;
                break;
            case Button button:
                SetFont(button, FontStyle.Bold);
                RetroPainter.AttachButton(button, KindOf(button));
                break;
            case ComboBox combo:
                SetFont(combo, FontStyle.Bold);
                StyleCombo(combo);
                break;
            case ListView list:
                // Không đổi font của bảng: gán font nạp từ bộ nhớ (Chakra Petch) cho ListView thì Windows thôi gửi
                // sự kiện tự vẽ hàng tiêu đề. Chữ trong bảng vẫn vẽ bằng Chakra Petch ở DrawSubItem.
                StyleList(list);
                break;
            case TextBoxBase or NumericUpDown:
                SetFont(root, FontStyle.Bold);
                StyleInput(root);
                break;
            case Label label:
                StyleLabel(label);
                break;
            case GroupBox group:
                RetroPainter.AttachGroupBox(group);
                break;
            case ProgressBar bar:
                RetroBar.Attach(bar);
                break;
            case Panel or SplitContainer:
                root.BackColor = Color.Transparent;
                root.ForeColor = Text;
                break;
            default:
                root.BackColor = Background;
                root.ForeColor = Text;
                break;
        }

        foreach (Control child in root.Controls)
            Apply(child);
    }

    /// <summary>Đổi sang font Chakra Petch, giữ nguyên cỡ chữ để bố cục của Designer không xô lệch.</summary>
    internal static void SetFont(Control control, FontStyle style) =>
        control.Font = RetroFonts.Create(control.Font.SizeInPoints, control.Font.Style | style);

    private static RetroButtonKind KindOf(Button button)
    {
        if (RequestedKinds.TryGetValue(button, out var requested))
            return requested.Value;
        if (DangerTexts.Contains(button.Text))
            return RetroButtonKind.Danger;
        if (GoldTexts.Contains(button.Text))
            return RetroButtonKind.Gold;
        if (PrimaryTexts.Contains(button.Text))
            return RetroButtonKind.Primary;
        return RetroButtonKind.Normal;
    }

    /// <summary>
    /// Tô một ô chọn dạng nút (thẻ chế độ chơi): đang chọn thì tô kín xanh có quầng sáng,
    /// bị khoá vì xung đột thì mờ đi, còn lại thì viền xanh như nút thường.
    /// </summary>
    public static void StyleToggle(CheckBox toggle, bool selected, bool blocked)
    {
        ArgumentNullException.ThrowIfNull(toggle);
        var state = RetroPainter.StateOf(toggle);
        state.Blocked = blocked;
        state.Upper = false;
        // Màu nền chỉ để phòng khi bộ vẽ chưa gắn (form chưa hiện); bộ vẽ đọc Checked và Blocked.
        toggle.FlatStyle = FlatStyle.Flat;
        toggle.FlatAppearance.BorderSize = 0;
        toggle.BackColor = selected ? Green : Surface;
        toggle.ForeColor = blocked ? GreenDim : selected ? Color.Black : Green;
        RetroPainter.Changed(toggle);
    }

    /// <summary>
    /// Nhãn: chữ từ 20pt là tiêu đề phát sáng; chữ "Game Over" đỏ; nhãn chỉ có số (điểm) vàng;
    /// nhãn ngắn một dòng viết hoa như bản thiết kế. Nền trong suốt để thấy lưới của form phía sau.
    /// </summary>
    private static void StyleLabel(Label label)
    {
        label.BackColor = Color.Transparent;
        if (label.Font.SizeInPoints >= 20)
        {
            RetroPainter.AttachTitle(label);
            return;
        }

        SetFont(label, FontStyle.Bold);
        label.ForeColor = label.Text.Length > 0 && label.Text.All(char.IsDigit) ? Yellow : Text;
        UpperCaseShortText(label);
        label.TextChanged += (_, _) => UpperCaseShortText(label);
    }

    /// <summary>Viết hoa nhãn ngắn một dòng; câu dài (lời hướng dẫn) giữ nguyên cho dễ đọc.</summary>
    private static void UpperCaseShortText(Label label)
    {
        string text = label.Text;
        if (text.Length > 40 || text.Contains('\n'))
            return;
        string upper = Upper(text);
        if (upper != text)
            label.Text = upper;
    }

    /// <summary>
    /// Ô nhập: bỏ viền của Windows, form vẽ viền xanh 2 điểm ảnh quanh ô (sáng lên khi ô đang được gõ).
    /// </summary>
    private static void StyleInput(Control input)
    {
        input.BackColor = InputBackground;
        input.ForeColor = Green;
        switch (input)
        {
            case TextBox text:
                text.BorderStyle = BorderStyle.None;
                break;
            case RichTextBox rich:
                rich.BorderStyle = BorderStyle.None;
                break;
            case NumericUpDown number:
                number.BorderStyle = BorderStyle.None;
                break;
        }
        if (input is TextBoxBase { Multiline: true })
            UseDarkScrollBars(input);
        FrameInForm(input, Green);
    }

    /// <summary>Xin form vẽ viền quanh control (viền nằm trên nền form, ngoài control).</summary>
    private static void FrameInForm(Control control, Color color)
    {
        void Register()
        {
            if (control.FindForm() is RetroForm form)
                form.Boxes.Add(RetroBox.Around(control, 3, color) with { Fill = false, FocusGlow = true });
        }
        if (control.FindForm() is not null)
            Register();
        else
            control.ParentChanged += (_, _) => Register();
        control.GotFocus += (_, _) => (control.FindForm() as RetroForm)?.InvalidateAround(control);
        control.LostFocus += (_, _) => (control.FindForm() as RetroForm)?.InvalidateAround(control);
    }

    /// <summary>
    /// Ô chọn tự vẽ từng dòng để danh sách thả xuống cũng nền tối:
    /// dòng đang trỏ tô xanh chữ đen, dòng khác chữ xanh trên nền tối.
    /// </summary>
    private static void StyleCombo(ComboBox combo)
    {
        combo.FlatStyle = FlatStyle.Flat;
        combo.BackColor = InputBackground;
        combo.ForeColor = Green;
        combo.DrawMode = DrawMode.OwnerDrawFixed;
        combo.ItemHeight = combo.Font.Height + Px(combo, 6);
        combo.DrawItem += (_, e) =>
        {
            bool highlighted = (e.State & DrawItemState.Selected) != 0
                && (e.State & DrawItemState.ComboBoxEdit) == 0;
            using var back = new SolidBrush(highlighted ? Green : InputBackground);
            e.Graphics.FillRectangle(back, e.Bounds);
            if (e.Index < 0)
                return;
            var text = Rectangle.Inflate(e.Bounds, -Px(combo, 6), 0);
            TextRenderer.DrawText(e.Graphics, combo.GetItemText(combo.Items[e.Index]), combo.Font,
                text, highlighted ? Color.Black : Green,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        };

        var frame = new ComboFrame(combo);
        combo.Disposed += (_, _) => frame.ReleaseHandle();
    }

    /// <summary>
    /// Viền và nút mũi tên của ô chọn do Windows vẽ (màu trắng), không đổi được qua thuộc tính.
    /// Lớp này nghe thông điệp WM_PAINT của ô chọn: để Windows vẽ xong rồi vẽ đè viền xanh và nút tối lên.
    /// </summary>
    private sealed class ComboFrame : NativeWindow
    {
        private const int WmPaint = 0x000F;
        private readonly ComboBox _combo;

        public ComboFrame(ComboBox combo)
        {
            _combo = combo;
            if (combo.IsHandleCreated)
                AssignHandle(combo.Handle);
            combo.HandleCreated += (_, _) => AssignHandle(combo.Handle);
            combo.HandleDestroyed += (_, _) => ReleaseHandle();
            combo.GotFocus += (_, _) => combo.Invalidate();
            combo.LostFocus += (_, _) => combo.Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == WmPaint)
                PaintFrame();
        }

        private void PaintFrame()
        {
            using var g = Graphics.FromHwnd(Handle);
            Rectangle box = _combo.ClientRectangle;
            int b = Math.Max(2, Px(_combo, 2));
            int button = SystemInformation.VerticalScrollBarWidth + b;
            var buttonBox = new Rectangle(box.Right - button - b, box.Top + b, button, box.Height - 2 * b);

            using (var back = new SolidBrush(InputBackground))
                g.FillRectangle(back, buttonBox);

            // Mũi tên tam giác chĩa xuống ở giữa nút.
            int cx = buttonBox.Left + buttonBox.Width / 2;
            int cy = buttonBox.Top + buttonBox.Height / 2;
            int half = Math.Max(4, button / 4);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var arrow = new SolidBrush(_combo.Enabled ? Green : GreenDim))
                g.FillPolygon(arrow, [new Point(cx - half, cy - half / 2), new Point(cx + half, cy - half / 2), new Point(cx, cy + half / 2 + 1)]);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;

            using var pen = new Pen(_combo.Focused ? Color.White : Green, b) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset };
            g.DrawRectangle(pen, box);
        }
    }

    /// <summary>
    /// Bảng (bảng điểm cao) như bảng của bản thiết kế: nền tối, hàng tiêu đề chữ xanh in hoa có gạch dưới xanh,
    /// các hàng ngăn nhau bằng đường xanh tối, ba hạng đầu chữ vàng.
    /// </summary>
    private static void StyleList(ListView list)
    {
        list.BackColor = InputBackground;
        list.ForeColor = Text;
        list.BorderStyle = BorderStyle.None;
        // Đường kẻ ô mặc định màu xám sáng, không đổi màu được: tắt đi và tự kẻ ở DrawSubItem.
        list.GridLines = false;
        list.OwnerDraw = true;
        UseDarkScrollBars(list);
        FrameInForm(list, Green);

        list.DrawColumnHeader += (_, e) =>
        {
            using var back = new SolidBrush(InputBackground);
            e.Graphics.FillRectangle(back, e.Bounds);
            int b = Math.Max(2, Px(list, 2));
            using var line = new SolidBrush(Green);
            e.Graphics.FillRectangle(line, e.Bounds.Left, e.Bounds.Bottom - b, e.Bounds.Width, b);
            TextRenderer.DrawText(e.Graphics, Upper(e.Header?.Text), RetroFonts.Get(list.Font.SizeInPoints - 1, FontStyle.Bold),
                e.Bounds, Green, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        list.DrawItem += (_, e) => e.DrawDefault = list.View != View.Details;
        list.DrawSubItem += (_, e) =>
        {
            if (e.Item is null || e.SubItem is null)
                return;
            bool selected = e.Item.Selected;
            using var back = new SolidBrush(selected ? GreenDim : InputBackground);
            e.Graphics.FillRectangle(back, e.Bounds);
            bool top3 = e.Item.Index < 3;
            Color fore = e.ColumnIndex == 0 || top3 ? Yellow : Text;
            Font font = RetroFonts.Get(list.Font.SizeInPoints, top3 ? FontStyle.Bold : FontStyle.Regular);
            TextRenderer.DrawText(e.Graphics, e.SubItem.Text, font, e.Bounds, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            using var grid = new Pen(Color.FromArgb(120, GreenDim));
            e.Graphics.DrawLine(grid, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
        };
    }

    /// <summary>
    /// Thanh cuộn kiểu tối của Windows (giao diện "DarkMode_Explorer", có từ Windows 10 bản 1809).
    /// Windows cũ không có giao diện này thì giữ thanh cuộn sáng, không lỗi.
    /// </summary>
    internal static void UseDarkScrollBars(Control control)
    {
        if (control.IsHandleCreated)
            SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
        control.HandleCreated += (_, _) => SetWindowTheme(control.Handle, "DarkMode_Explorer", null);
    }
}
