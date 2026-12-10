namespace SnakeGame.UI;

/// <summary>
/// Hộp thoại theo phong cách retro của game, thay cho <see cref="MessageBox"/> của Windows: nền tối, khung neon,
/// tiêu đề phát sáng, nút kiểu game. Tạo hoàn toàn bằng code, không có file Designer.
/// </summary>
/// <remarks>
/// Toạ độ viết theo 96 DPI; form dùng <see cref="AutoScaleMode.Dpi"/> nên tự co giãn theo màn hình.
/// Enter chọn nút chính (<c>yesText</c>), Esc chọn nút còn lại.
/// </remarks>
internal sealed class RetroMessageBox : RetroForm
{
    private const int DesignWidth = 640;
    private const int DesignHeight = 360;

    private RetroMessageBox(string caption, string title, string message, string yesText, string? noText, Color accent)
    {
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96F, 96F);
        ClientSize = new Size(DesignWidth, DesignHeight);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = caption;

        // Chữ từ 20pt trở lên được tô thành tiêu đề phát sáng (RetroTheme.StyleLabel).
        var titleLabel = new Label
        {
            Name = "retroTitle",
            Text = title,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 22F),
            Bounds = new Rectangle(90, 64, 460, 50),
        };
        var messageLabel = new Label
        {
            Name = "retroMessage",
            Text = message,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 10F),
            Bounds = new Rectangle(80, 116, 480, 100),
        };
        Controls.Add(titleLabel);
        Controls.Add(messageLabel);

        var yes = new Button
        {
            Name = "retroYes",
            Text = yesText,
            DialogResult = DialogResult.Yes,
            Font = new Font("Segoe UI", 12F),
            Size = new Size(190, 50),
        };
        RetroTheme.MarkPrimary(yes);
        Controls.Add(yes);
        AcceptButton = yes;

        if (noText is null)
        {
            yes.Location = new Point((DesignWidth - yes.Width) / 2, 230);
            CancelButton = yes;
        }
        else
        {
            var no = new Button
            {
                Name = "retroNo",
                Text = noText,
                DialogResult = DialogResult.No,
                Font = new Font("Segoe UI", 12F),
                Size = new Size(190, 50),
            };
            no.Location = new Point(DesignWidth / 2 - 10 - no.Width, 230);
            yes.Location = new Point(DesignWidth / 2 + 10, 230);
            Controls.Add(no);
            CancelButton = no;
        }

        // Khung neon quanh nội dung, cùng kiểu hộp thoại Thoát game. Tỉ lệ lấy theo cỡ thật của form so với cỡ thiết kế
        // (giống RetroLayout), để khung luôn khớp với các control đã co giãn.
        Boxes.Add(new RetroBox
        {
            Bounds = f =>
            {
                float sx = f.ClientSize.Width / (float)DesignWidth, sy = f.ClientSize.Height / (float)DesignHeight;
                return Rectangle.Round(new RectangleF(60 * sx, 48 * sy, (DesignWidth - 120) * sx, (DesignHeight - 96) * sy));
            },
            Color = accent,
            Glow = true,
            CornerSquares = true,
        });
    }

    /// <summary>
    /// Hỏi Có/Không. Trả về <see cref="DialogResult.Yes"/> nếu chọn <paramref name="yesText"/> (nút chính, Enter),
    /// <see cref="DialogResult.No"/> nếu chọn <paramref name="noText"/>, bấm Esc hoặc đóng cửa sổ.
    /// </summary>
    public static DialogResult Ask(IWin32Window? owner, string caption, string title, string message,
        string yesText, string noText, Color? accent = null)
    {
        using var box = new RetroMessageBox(caption, title, message, yesText, noText, accent ?? RetroTheme.Green);
        var result = box.ShowDialog(owner);
        return result == DialogResult.Yes ? DialogResult.Yes : DialogResult.No;
    }

    /// <summary>Báo một thông tin, chỉ có một nút.</summary>
    public static void Inform(IWin32Window? owner, string caption, string title, string message,
        string okText = "OK", Color? accent = null)
    {
        using var box = new RetroMessageBox(caption, title, message, okText, null, accent ?? RetroTheme.Green);
        box.ShowDialog(owner);
    }
}
