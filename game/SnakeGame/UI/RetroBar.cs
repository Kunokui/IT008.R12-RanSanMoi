using System.Runtime.InteropServices;

namespace SnakeGame.UI;

/// <summary>
/// Vẽ lại <see cref="ProgressBar"/> (thanh máu boss) thành thanh pixel: các khối đỏ neon trên nền tối, viền đỏ.
/// </summary>
/// <remarks>
/// <see cref="ProgressBar"/> do Windows vẽ, không có sự kiện <c>Paint</c>. Ở đây gắn một <see cref="NativeWindow"/>
/// vào cửa sổ của thanh, tự xử lý thông điệp <c>WM_PAINT</c> (BeginPaint, vẽ, EndPaint) thay cho Windows,
/// và bỏ qua <c>WM_ERASEBKGND</c> để không bị nháy nền. Code của form vẫn đặt <c>Value</c> như cũ.
/// </remarks>
internal sealed class RetroBar : NativeWindow
{
    private const int WmPaint = 0x000F;
    private const int WmEraseBkgnd = 0x0014;
    private const int WmPrintClient = 0x0318;

    /// <summary>Phần chưa đầy của thanh.</summary>
    private static readonly Color Empty = Color.FromArgb(48, 8, 18);

    private readonly ProgressBar _bar;

    private RetroBar(ProgressBar bar)
    {
        _bar = bar;
        if (bar.IsHandleCreated)
            AssignHandle(bar.Handle);
        bar.HandleCreated += (_, _) => AssignHandle(bar.Handle);
        bar.HandleDestroyed += (_, _) => ReleaseHandle();
    }

    /// <summary>Gắn kiểu vẽ pixel cho thanh.</summary>
    public static void Attach(ProgressBar bar)
    {
        ArgumentNullException.ThrowIfNull(bar);
        bar.BackColor = RetroTheme.InputBackground;
        _ = new RetroBar(bar); // NativeWindow tự giữ mình sống khi đã gắn handle.
    }

    protected override void WndProc(ref Message m)
    {
        switch (m.Msg)
        {
            case WmEraseBkgnd:
                m.Result = 1;
                return;
            case WmPrintClient:
                // Chụp cửa sổ (DrawToBitmap, PrintWindow) gửi thông điệp này kèm hdc để vẽ vào ảnh.
                using (var g = Graphics.FromHdc(m.WParam))
                    Paint(g);
                return;
            case WmPaint:
                var ps = new PaintStruct();
                IntPtr hdc = BeginPaint(Handle, ref ps);
                try
                {
                    using var g = Graphics.FromHdc(hdc);
                    Paint(g);
                }
                finally
                {
                    EndPaint(Handle, ref ps);
                }
                return;
            default:
                base.WndProc(ref m);
                return;
        }
    }

    private void Paint(Graphics g)
    {
        Rectangle box = _bar.ClientRectangle;
        if (box.Width <= 0 || box.Height <= 0)
            return;

        using (var back = new SolidBrush(RetroTheme.InputBackground))
            g.FillRectangle(back, box);

        int b = Math.Max(1, RetroTheme.Px(_bar, 2));
        using (var border = new Pen(RetroTheme.Red, b) { Alignment = System.Drawing.Drawing2D.PenAlignment.Inset })
            g.DrawRectangle(border, 0, 0, box.Width - 1, box.Height - 1);

        // Chia phần trong thành các khối bằng nhau, tô số khối theo tỉ lệ Value.
        Rectangle inner = Rectangle.Inflate(box, -b - 1, -b - 1);
        int gap = Math.Max(1, RetroTheme.Px(_bar, 2));
        int block = Math.Max(3, RetroTheme.Px(_bar, 8));
        int count = Math.Max(1, (inner.Width + gap) / (block + gap));
        float width = (inner.Width - gap * (count - 1)) / (float)count;

        int range = Math.Max(1, _bar.Maximum - _bar.Minimum);
        int filled = (int)Math.Ceiling(count * (double)(_bar.Value - _bar.Minimum) / range);

        using var full = new SolidBrush(RetroTheme.Red);
        using var light = new SolidBrush(BoardPalette.Blend(RetroTheme.Red, Color.White, 0.45f));
        using var empty = new SolidBrush(Empty);
        for (int i = 0; i < count; i++)
        {
            var cell = new RectangleF(inner.Left + i * (width + gap), inner.Top, width, inner.Height);
            g.FillRectangle(i < filled ? full : empty, cell);
            if (i < filled)
                g.FillRectangle(light, cell.Left, cell.Top, cell.Width, Math.Max(1f, cell.Height * 0.25f));
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PaintStruct
    {
        public IntPtr Hdc;
        public int Erase;
        public int Left, Top, Right, Bottom;
        public int Restore;
        public int IncUpdate;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
        public byte[] Reserved;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr BeginPaint(IntPtr hwnd, ref PaintStruct paint);

    [DllImport("user32.dll")]
    private static extern bool EndPaint(IntPtr hwnd, ref PaintStruct paint);
}
