namespace SnakeGame.UI;

/// <summary>
/// Chế độ toàn màn hình (phím F11) cho các màn chính: cửa sổ bỏ viền, phủ kín màn hình.
/// </summary>
/// <remarks>
/// <para>Màn có bố cục cố định (menu, chọn chế độ, kết quả, điểm cao, hướng dẫn; xem
/// <see cref="RetroLayout.HasFixedLayout"/>) được phóng to <b>đều</b> theo tỉ lệ <c>k</c> = min(rộng màn hình / rộng cũ,
/// cao màn hình / cao cũ) rồi đặt vào giữa: vị trí, cỡ, lề và chữ của mọi control đều nhân <c>k</c>, khung neon vẽ theo
/// <see cref="RetroForm.Zoom"/>. Màn tự giãn (bàn chơi, sảnh LAN) chỉ cần to ra, Dock lo phần còn lại.</para>
/// <para>Bật ở một màn thì các màn mở sau cũng toàn màn hình (<see cref="Preferred"/>), tới khi nhấn F11 lần nữa.
/// Hộp thoại nhỏ (Thoát game, <see cref="RetroMessageBox"/>) vẫn là cửa sổ giữa màn hình.</para>
/// <para>Lưu lại mọi thứ đã đổi để tắt thì trả về y nguyên, không phải xếp lại bố cục.</para>
/// </remarks>
internal static class RetroFullScreen
{
    /// <summary>Người chơi đang chọn toàn màn hình: màn mở sau cũng toàn màn hình.</summary>
    public static bool Preferred { get; private set; }

    /// <summary>Form này có được toàn màn hình không (hộp thoại nhỏ thì không).</summary>
    public static bool CanUse(RetroForm form) => form is not (ClosingForm or RetroMessageBox);

    /// <summary>F11: bật hoặc tắt toàn màn hình cho form này và các màn mở sau.</summary>
    public static void Toggle(RetroForm form)
    {
        Preferred = form.FullScreenState is null;
        Sync(form);
    }

    /// <summary>Đưa form về đúng lựa chọn hiện tại (gọi khi form mở hoặc được kích hoạt lại).</summary>
    public static void Sync(RetroForm form)
    {
        if (!CanUse(form))
            return;
        if (Preferred && form.FullScreenState is null)
            Enter(form);
        else if (!Preferred && form.FullScreenState is State state)
            Exit(form, state);
    }

    // Trạng thái trước khi vào toàn màn hình, để trả lại khi thoát.
    internal sealed class State
    {
        public required FormBorderStyle Border { get; init; }
        public required Rectangle Bounds { get; init; }
        public required Size MinimumSize { get; init; }
        public required Size MaximumSize { get; init; }
        public required bool MaximizeBox { get; init; }
        public required FormStartPosition StartPosition { get; init; }
        public required Padding Padding { get; init; }
        public List<(Control Control, Rectangle Bounds, Font Font, Padding Margin, Padding Padding)> Controls { get; } = [];
        public List<(ColumnHeader Column, int Width)> Columns { get; } = [];
        public List<(RichTextBox Box, float Zoom)> RichZooms { get; } = [];
        public List<(ComboBox Combo, int ItemHeight)> ComboHeights { get; } = [];
    }

    private static void Enter(RetroForm form)
    {
        // Màn đang dùng (màn trước, nếu form này vừa mở) quyết định toàn màn hình trên màn hình nào.
        Form? active = Form.ActiveForm;
        Rectangle screen = (active is not null && active != form ? Screen.FromControl(active) : Screen.FromControl(form)).Bounds;
        Size oldClient = form.ClientSize;

        var state = new State
        {
            Border = form.FormBorderStyle,
            Bounds = form.Bounds,
            MinimumSize = form.MinimumSize,
            MaximumSize = form.MaximumSize,
            MaximizeBox = form.MaximizeBox,
            StartPosition = form.StartPosition,
            Padding = form.Padding,
        };
        bool scale = RetroLayout.HasFixedLayout(form);
        if (scale)
            Save(form, state);

        form.SuspendLayout();
        form.MinimumSize = Size.Empty;
        form.MaximumSize = Size.Empty;
        form.WindowState = FormWindowState.Normal;
        form.StartPosition = FormStartPosition.Manual;
        form.FormBorderStyle = FormBorderStyle.None;
        form.Bounds = screen;
        if (scale)
            ScaleContent(form, state, oldClient);
        form.FullScreenState = state;
        form.ResumeLayout(true);
        form.Invalidate(true);
    }

    private static void Exit(RetroForm form, State state)
    {
        form.SuspendLayout();
        form.FullScreenState = null;
        form.Zoom = 1f;
        form.ContentOffset = Point.Empty;
        form.FormBorderStyle = state.Border;

        // Form mở thẳng ở toàn màn hình thì chưa từng có chỗ trên màn hình: đặt giữa màn hình hiện tại.
        Rectangle screen = Screen.FromControl(form).WorkingArea;
        var bounds = new Rectangle(
            screen.Left + (screen.Width - state.Bounds.Width) / 2,
            screen.Top + (screen.Height - state.Bounds.Height) / 2,
            state.Bounds.Width,
            state.Bounds.Height);
        form.Bounds = bounds;

        form.Padding = state.Padding;
        foreach (var (control, rect, font, margin, padding) in state.Controls)
        {
            if (control is not RichTextBox)
                control.Font = font;
            if (control.Dock == DockStyle.None)
                control.Bounds = rect;
            else
                control.Size = rect.Size;
            control.Margin = margin;
            control.Padding = padding;
        }
        foreach (var (column, width) in state.Columns)
            column.Width = width;
        foreach (var (box, zoom) in state.RichZooms)
            box.ZoomFactor = zoom;
        foreach (var (combo, height) in state.ComboHeights)
            combo.ItemHeight = height;

        form.MinimumSize = state.MinimumSize;
        form.MaximumSize = state.MaximumSize;
        form.MaximizeBox = state.MaximizeBox;
        form.StartPosition = state.StartPosition;
        form.ResumeLayout(true);
        form.Invalidate(true);
    }

    // Lưu cỡ, chữ, lề của mọi control trước khi form đổi cỡ (control neo giữa sẽ tự dịch khi form to ra).
    private static void Save(RetroForm form, State state)
    {
        foreach (Control control in Descendants(form))
        {
            state.Controls.Add((control, control.Bounds, control.Font, control.Margin, control.Padding));
            if (control is ListView list)
                foreach (ColumnHeader column in list.Columns)
                    state.Columns.Add((column, column.Width));
            if (control is RichTextBox rich)
                state.RichZooms.Add((rich, rich.ZoomFactor));
            if (control is ComboBox { DrawMode: not DrawMode.Normal } combo)
                state.ComboHeights.Add((combo, combo.ItemHeight));
        }
    }

    // Phóng mọi control theo k quanh góc trên trái rồi dời cả khối vào giữa màn hình.
    private static void ScaleContent(RetroForm form, State state, Size oldClient)
    {
        Size client = form.ClientSize;
        float k = Math.Min(client.Width / (float)oldClient.Width, client.Height / (float)oldClient.Height);
        var offset = new Point((int)((client.Width - oldClient.Width * k) / 2), (int)((client.Height - oldClient.Height * k) / 2));
        form.Zoom = k;
        form.ContentOffset = offset;

        int S(int v) => (int)MathF.Round(v * k);
        Padding P(Padding p) => new(S(p.Left), S(p.Top), S(p.Right), S(p.Bottom));

        // Control dock theo form thì nằm trong phần lề, nên lề form cộng thêm khoảng dời để khối nằm giữa.
        Padding padding = P(state.Padding);
        form.Padding = new Padding(padding.Left + offset.X, padding.Top + offset.Y, padding.Right + offset.X, padding.Bottom + offset.Y);

        foreach (var (control, rect, font, margin, pad) in state.Controls)
        {
            // Chữ trước, vì nhãn tự co theo chữ; cỡ đặt sau sẽ là cỡ cuối cùng. Khung chữ nhiều định dạng (hướng dẫn)
            // thì không đổi Font (sẽ xoá hết màu, cỡ từng đoạn) mà phóng bằng ZoomFactor ở dưới.
            if (control is not RichTextBox)
                control.Font = new Font(font.FontFamily, font.SizeInPoints * k, font.Style, GraphicsUnit.Point, font.GdiCharSet);
            control.Margin = P(margin);
            control.Padding = P(pad);
            if (control.Dock != DockStyle.None)
            {
                control.Size = new Size(S(rect.Width), S(rect.Height));
                continue;
            }

            var scaled = new Rectangle(S(rect.X), S(rect.Y), S(rect.Width), S(rect.Height));
            if (control.Parent == form)
                scaled.Offset(offset);
            control.Bounds = scaled;
        }

        foreach (var (column, width) in state.Columns)
            column.Width = S(width);
        foreach (var (box, zoom) in state.RichZooms)
            box.ZoomFactor = Math.Clamp(zoom * k, 0.1f, 60f);
        // Ô chọn tự vẽ có chiều cao dòng cố định (RetroTheme): phải nhân theo, không thì chữ to bị cắt.
        foreach (var (combo, height) in state.ComboHeights)
            combo.ItemHeight = S(height);
    }

    private static IEnumerable<Control> Descendants(Control root)
    {
        foreach (Control child in root.Controls)
        {
            yield return child;
            foreach (Control grandChild in Descendants(child))
                yield return grandChild;
        }
    }
}
