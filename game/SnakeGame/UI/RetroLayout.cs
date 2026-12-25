using System.Text.RegularExpressions;

namespace SnakeGame.UI;

/// <summary>
/// Sắp lại bố cục từng màn lúc chạy cho giống bản thiết kế retro, không sửa file Designer.
/// Control được tìm theo tên (<c>Name</c> trong Designer); không tìm thấy thì bỏ qua, form vẫn chạy với bố cục cũ.
/// </summary>
/// <remarks>
/// Toạ độ viết theo hệ toạ độ của chính form đó trong Designer (ví dụ menu rộng 902), rồi nhân với tỉ lệ
/// giữa cỡ thật và cỡ thiết kế, nên đúng ở mọi DPI. Cỡ chữ viết bằng pt nên tự co giãn theo.
/// Hai bước: <see cref="Prepare"/> chạy trước <see cref="RetroTheme.Apply"/> (đổi cỡ chữ, chữ hiển thị,
/// thêm control phụ để được tô luôn), <see cref="Arrange"/> chạy sau (đặt vị trí, thêm khung trang trí).
/// </remarks>
internal static class RetroLayout
{
    /// <summary>Cỡ form trong Designer, dùng để tính tỉ lệ.</summary>
    private static readonly Dictionary<Type, Size> DesignSizes = new()
    {
        [typeof(MainMenuForm)] = new(902, 550),
        [typeof(ModeSelectForm)] = new(862, 580),
        [typeof(GameOverForm)] = new(800, 450),
        [typeof(MultiplayerGameOverForm)] = new(640, 360),
        [typeof(ClosingForm)] = new(800, 450),
        [typeof(HighScoreForm)] = new(1078, 594),
        [typeof(HelpForm)] = new(1072, 576),
    };

    /// <summary>
    /// Form có bố cục cố định (tính theo cỡ trong Designer): toàn màn hình thì phải phóng cả khối
    /// (<see cref="RetroFullScreen"/>); các form khác tự giãn theo Dock.
    /// </summary>
    public static bool HasFixedLayout(Form form) => DesignSizes.ContainsKey(form.GetType());

    /// <summary>Bước 1, trước khi tô: cỡ chữ, chữ hiển thị, control phụ.</summary>
    public static void Prepare(RetroForm form)
    {
        switch (form)
        {
            case MainMenuForm:
                SetFont(form, "TieuDetxt", 36);
                foreach (string name in (string[])["Playbtt", "LANbtt", "BotWatchbtt", "HighScorebtt", "Guidebtt", "Exitbtt"])
                    SetFont(form, name, 14);
                SetText(form, "lbBotNumber", "Số lượng bot:", 9.5f);
                SetText(form, "lbPlayers", "Số người chơi:", 9.5f);
                SetText(form, "lbBotLevel", "Độ khó bot:", 9.5f);
                foreach (string name in (string[])["cboBotNumber", "cboPlayers", "cboBotLevel"])
                    SetFont(form, name, 12);
                break;

            case ModeSelectForm:
                SetFont(form, "label1", 24);
                SetText(form, "lbMapSize", "Cỡ bản đồ:", 9.5f);
                SetText(form, "lbSpeed", "Tốc độ:", 9.5f);
                SetText(form, "lbFoodCount", "Số mồi:", 9.5f);
                SetFont(form, "cboMapSize", 11);
                SetFont(form, "cboSpeed", 11);
                SetFont(form, "cboFoodCount", 11);
                SetFont(form, "btnBatDau", 13);
                SetFont(form, "btnQuayLai", 13);
                if (Find<FlowLayoutPanel>(form, "GameModeFlowPanel") is { } flow)
                    foreach (var card in flow.Controls.OfType<CheckBox>())
                        card.Font = new Font(card.Font.FontFamily, 12);
                break;

            case GameOverForm:
                SetFont(form, "lbGameOver", 30);
                SetText(form, "lbScore", "Điểm số của bạn", 10);
                SetText(form, "lbNamePlayer", "Tên người chơi:", 10);
                SetFont(form, "InputName", 14);
                foreach (string name in (string[])["Menubtt", "Savebtt", "PlayAgainbtt"])
                    SetFont(form, name, 12);
                break;

            case MultiplayerGameOverForm:
                SetFont(form, "lbGameOver", 28);
                SetFont(form, "lbWinner", 14);
                SetText(form, "lbScore", "Điểm", 9.5f);
                // Ván 3–4 rắn có thêm nhãn lbSnake3, lbSnake4: chữ nhỏ hơn để vừa lưới 2 × 2.
                float snakeFont = Find<Label>(form, "lbSnake3") is null ? 16 : 13;
                foreach (string name in (string[])["lbSnake1", "lbSnake2", "lbSnake3", "lbSnake4"])
                    SetFont(form, name, snakeFont);
                SetFont(form, "Menubtt", 12);
                SetFont(form, "PlayAgainbtt", 12);
                break;

            case ClosingForm:
                // Câu hỏi to nhưng không phải tiêu đề phát sáng: để dưới 20pt.
                SetText(form, "lbExit", "Bạn có chắc muốn thoát game?", 13);
                SetFont(form, "Nobtt", 16);
                SetFont(form, "Yesbtt", 16);
                form.Controls.Add(new Label
                {
                    Name = "retroExitNote",
                    Text = "Mọi tiến trình trò chơi chưa lưu sẽ bị huỷ bỏ.",
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 10),
                });
                break;

            case HighScoreForm:
                SetFont(form, "lbHighScore", 28);
                SetFont(form, "listHighScore", 11);
                SetFont(form, "Exitbtt", 13);
                break;

            case HelpForm:
                SetText(form, "lbGuide", "Hướng dẫn chơi", 28);
                if (Find<TextBox>(form, "Guidetxt") is { } guide)
                {
                    // Khung chữ thường không tô màu từng dòng được: ẩn đi, thay bằng RichTextBox cùng nội dung.
                    guide.Visible = false;
                    form.Controls.Add(new RichTextBox
                    {
                        Name = "retroGuide",
                        ReadOnly = true,
                        DetectUrls = false,
                        ScrollBars = RichTextBoxScrollBars.Vertical,
                        Font = new Font("Segoe UI", 12),
                        Tag = guide.Text,
                    });
                }
                break;

            case LanLobbyForm:
                LanLobby(form);
                break;
        }
    }

    /// <summary>Bước 2, sau khi tô: vị trí control và khung trang trí.</summary>
    public static void Arrange(RetroForm form)
    {
        switch (form)
        {
            case MainMenuForm: MainMenu(form); break;
            case ModeSelectForm: ModeSelect(form); break;
            case GameOverForm: GameOver(form); break;
            case MultiplayerGameOverForm: MultiplayerGameOver(form); break;
            case ClosingForm: Closing(form); break;
            case HighScoreForm: HighScore(form); break;
            case HelpForm: Help(form); break;
            case GameForm or LanGameForm: Game(form); break;
            case LanLobbyForm: break;
        }

        if (DesignSizes.ContainsKey(form.GetType()))
        {
            // Bố cục tính theo cỡ cố định nên không cho kéo giãn cửa sổ.
            form.MaximizeBox = false;
            form.MinimumSize = form.MaximumSize = form.Size;
        }
    }

    /// <summary>
    /// Menu chính: tiêu đề phát sáng có gạch dưới, cột nút bên trái, khung "[ CÀI ĐẶT NHANH ]" bên phải,
    /// dải chữ ở đầu và thanh khúc rắn ở cuối.
    /// </summary>
    private static void MainMenu(RetroForm form)
    {
        var d = new Design(form);
        form.HeaderText = "RẮN SĂN MỒI RETRO";
        form.ShowSnakeFooter = true;

        if (Find<Label>(form, "TieuDetxt") is { } title)
        {
            Place(title, d.R(40, 52, 822, 110));
            RetroPainter.AttachTitle(title, underline: true);
        }

        int y = 176;
        foreach (string name in (string[])["Playbtt", "LANbtt", "BotWatchbtt", "HighScorebtt", "Guidebtt", "Exitbtt"])
        {
            if (Find<Button>(form, name) is not { Visible: true } button)
                continue;
            Place(button, d.R(171, y, 260, 46));
            y += 56;
        }

        var settings = d.R(471, 176, 260, 270);
        form.Boxes.Insert(0, new RetroBox { Bounds = f => f.MapDesign(settings), Header = "[ CÀI ĐẶT NHANH ]", BlinkDot = true, Color = Color.FromArgb(140, RetroTheme.Green) });
        int gy = 224;
        foreach (var (label, combo) in (ReadOnlySpan<(string, string)>)[("lbPlayers", "cboPlayers"), ("lbBotNumber", "cboBotNumber"), ("lbBotLevel", "cboBotLevel")])
        {
            if (Find<Label>(form, label) is { } l)
            {
                l.AutoSize = false;
                l.TextAlign = ContentAlignment.MiddleLeft;
                Place(l, d.R(487, gy, 228, 22));
            }
            if (Find<ComboBox>(form, combo) is { } c)
            {
                c.Location = d.P(487, gy + 24);
                c.Width = d.W(228);
            }
            gy += 72;
        }
    }

    /// <summary>Chọn chế độ: tiêu đề, thanh chọn cỡ bản đồ, tốc độ, số mồi trong khung, lưới thẻ 3 cột, nút Bắt đầu.</summary>
    private static void ModeSelect(RetroForm form)
    {
        var d = new Design(form);
        form.Padding = new Padding(form.Px(24));

        if (Find<Panel>(form, "panel1") is { } top)
            top.Height = d.H(66);

        const int gridWidth = 636;
        if (Find<Panel>(form, "panel2") is { } bar)
        {
            bar.Height = d.H(70);
            int left = (bar.Width - d.W(gridWidth)) / 2;
            int mid = d.H(35);
            // Ba cột 212 px: nhãn bên trái, ô chọn sát mép phải của cột.
            void Row(string label, string combo, int x, int comboWidth)
            {
                if (Find<Label>(form, label) is not { } l || Find<ComboBox>(form, combo) is not { } c)
                    return;
                l.Location = new Point(left + d.W(x), mid - l.Height / 2);
                // Rộng đủ cho chữ dài nhất (ví dụ "Nhanh" với font retro), nhưng không đè lên nhãn.
                // Phần chữ = bề rộng ô trừ nút mũi tên (~20 px), viền, và lề 6 px hai bên khi tự vẽ (RetroTheme.StyleCombo).
                int fit = c.Items.Cast<object>()
                    .Select(item => TextRenderer.MeasureText(c.GetItemText(item), c.Font).Width)
                    .DefaultIfEmpty(0).Max() + form.Px(12 + 20 + 8);
                int room = d.W(198) - (l.Right - (left + d.W(x))) - form.Px(6);
                c.Width = Math.Min(Math.Max(d.W(comboWidth), fit), Math.Max(d.W(comboWidth), room));
                c.Location = new Point(left + d.W(x + 198) - c.Width, mid - c.Height / 2);
            }
            Row("lbMapSize", "cboMapSize", 12, 90);
            Row("lbSpeed", "cboSpeed", 226, 106);
            Row("lbFoodCount", "cboFoodCount", 428, 64);
            form.Boxes.Insert(0, new RetroBox
            {
                // Khung bám theo thanh; khoảng cách trong thanh nhân Zoom khi toàn màn hình.
                Bounds = f =>
                {
                    Rectangle b = f.ToForm(bar);
                    int Z(int v) => (int)MathF.Round(v * f.Zoom);
                    return new Rectangle(b.Left + Z(left), b.Top + Z(d.H(9)), Z(d.W(gridWidth)), Z(d.H(52)));
                },
                Color = Color.FromArgb(110, RetroTheme.Green),
            });
        }

        if (Find<Panel>(form, "panel3") is { } bottom && Find<Button>(form, "btnBatDau") is { } start)
        {
            bottom.Height = d.H(70);
            start.Size = d.S(200, 46);
            int startX = (bottom.Width - start.Width) / 2;
            int buttonY = (bottom.Height - start.Height) / 2;
            if (Find<Button>(form, "btnQuayLai") is { } back)
            {
                // Hai nút một hàng, cả cặp nằm giữa: Quay lại bên trái, nút chính bên phải.
                int buttonGap = d.W(16);
                back.Size = start.Size;
                startX = (bottom.Width - 2 * start.Width - buttonGap) / 2;
                back.Location = new Point(startX, buttonY);
                startX += back.Width + buttonGap;
            }
            start.Location = new Point(startX, buttonY);
            RetroTheme.MarkPrimary(start);
        }

        if (Find<FlowLayoutPanel>(form, "GameModeFlowPanel") is { } flow)
        {
            int gap = d.W(12);
            int cardWidth = (d.W(gridWidth) - 2 * gap) / 3;
            flow.Padding = new Padding((flow.Width - 3 * cardWidth - 2 * gap) / 2, d.H(8), 0, 0);
            foreach (var card in flow.Controls.OfType<CheckBox>())
            {
                card.Size = new Size(cardWidth, d.H(52));
                card.Margin = new Padding(0, 0, gap, gap);
            }
            // Ba thẻ một hàng: thẻ thứ ba của mỗi hàng không cần lề phải, kẻo bị đẩy xuống hàng sau.
            var cards = flow.Controls.OfType<CheckBox>().ToList();
            for (int i = 2; i < cards.Count; i += 3)
                cards[i].Margin = new Padding(0, 0, 0, gap);
        }
    }

    /// <summary>Màn thua: "GAME OVER" đỏ phát sáng, khung đỏ chứa điểm to và ô nhập tên, ba nút một hàng.</summary>
    private static void GameOver(RetroForm form)
    {
        var d = new Design(form);
        if (Find<Label>(form, "lbGameOver") is { } title)
            Place(title, d.R(30, 22, 740, 84));

        var box = d.R(180, 112, 440, 210);
        form.Boxes.Insert(0, new RetroBox { Bounds = f => f.MapDesign(box), Color = ResultColor(form), Glow = true });

        if (Find<Label>(form, "lbScore") is { } caption)
        {
            caption.AutoSize = false;
            caption.TextAlign = ContentAlignment.MiddleCenter;
            Place(caption, d.R(180, 122, 440, 34));
        }
        if (Find<Label>(form, "ScoreNumber") is { } score)
        {
            score.AutoSize = false;
            score.TextAlign = ContentAlignment.MiddleCenter;
            score.Font = RetroFonts.Create(30, FontStyle.Bold);
            score.ForeColor = RetroTheme.Green;
            Place(score, d.R(180, 154, 440, 76));
        }
        if (Find<Label>(form, "lbNamePlayer") is { } nameLabel)
        {
            nameLabel.AutoSize = false;
            nameLabel.TextAlign = ContentAlignment.MiddleLeft;
            Place(nameLabel, d.R(206, 232, 388, 32));
        }
        if (Find<TextBox>(form, "InputName") is { } input)
        {
            input.TextAlign = HorizontalAlignment.Center;
            input.Location = d.P(206, 266);
            input.Width = d.W(388);
        }

        int x = 182;
        foreach (string name in (string[])["Menubtt", "Savebtt", "PlayAgainbtt"])
        {
            if (Find<Button>(form, name) is { } button)
                Place(button, d.R(x, 338, 136, 54));
            x += 150;
        }
    }

    /// <summary>Kết quả nhiều người: tiêu đề, khung đỏ chứa người thắng và điểm từng người, hai nút.</summary>
    private static void MultiplayerGameOver(RetroForm form)
    {
        var d = new Design(form);
        if (Find<Label>(form, "lbGameOver") is { } title)
            Place(title, d.R(20, 24, 600, 70));

        var box = d.R(110, 102, 420, 150);
        form.Boxes.Insert(0, new RetroBox { Bounds = f => f.MapDesign(box), Color = ResultColor(form), Glow = true });

        void Center(string name, Rectangle r, Color color)
        {
            if (Find<Label>(form, name) is not { } l)
                return;
            l.AutoSize = false;
            l.TextAlign = ContentAlignment.MiddleCenter;
            l.ForeColor = color;
            Place(l, r);
        }
        Center("lbWinner", d.R(110, 112, 420, 36), RetroTheme.Green);
        Center("lbScore", d.R(110, 152, 420, 22), RetroTheme.Text);
        if (Find<Label>(form, "lbSnake3") is null)
        {
            Center("lbSnake1", d.R(110, 182, 210, 56), RetroTheme.Yellow);
            Center("lbSnake2", d.R(320, 182, 210, 56), RetroTheme.Yellow);
        }
        else
        {
            // 3–4 rắn: lưới 2 × 2 trong khung.
            Center("lbSnake1", d.R(110, 178, 210, 34), RetroTheme.Yellow);
            Center("lbSnake2", d.R(320, 178, 210, 34), RetroTheme.Yellow);
            Center("lbSnake3", d.R(110, 212, 210, 34), RetroTheme.Yellow);
            Center("lbSnake4", d.R(320, 212, 210, 34), RetroTheme.Yellow);
        }

        if (Find<Button>(form, "Menubtt") is { } menu)
            Place(menu, d.R(152, 274, 160, 46));
        if (Find<Button>(form, "PlayAgainbtt") is { } again)
            Place(again, d.R(328, 274, 160, 46));
    }

    /// <summary>Xác nhận thoát: khung đỏ có ô vuông ở hai góc, câu hỏi, dòng nhắc nhỏ, hai nút Không / Có.</summary>
    private static void Closing(RetroForm form)
    {
        var d = new Design(form);
        var box = d.R(110, 76, 580, 300);
        form.Boxes.Insert(0, new RetroBox { Bounds = f => f.MapDesign(box), Color = RetroTheme.Red, Glow = true, CornerSquares = true });

        if (Find<Label>(form, "lbExit") is { } question)
        {
            question.AutoSize = false;
            question.TextAlign = ContentAlignment.MiddleCenter;
            Place(question, d.R(126, 100, 548, 84));
        }
        if (Find<Label>(form, "retroExitNote") is { } note)
        {
            note.ForeColor = RetroTheme.GreenDark;
            note.Font = RetroFonts.Create(10);
            Place(note, d.R(130, 180, 540, 30));
        }
        if (Find<Button>(form, "Nobtt") is { } no)
            Place(no, d.R(214, 252, 172, 64));
        if (Find<Button>(form, "Yesbtt") is { } yes)
            Place(yes, d.R(414, 252, 172, 64));
    }

    /// <summary>Điểm cao: tiêu đề, bảng trong khung xanh, các cột chia theo tỉ lệ, nút về menu.</summary>
    private static void HighScore(RetroForm form)
    {
        var d = new Design(form);
        if (Find<Label>(form, "lbHighScore") is { } title)
            Place(title, d.R(40, 30, 998, 90));
        if (Find<ListView>(form, "listHighScore") is { } list)
        {
            Place(list, d.R(150, 136, 778, 330));
            // Chia cột theo tỉ lệ cho kín bề ngang bảng (phần thừa bên phải sẽ là ô tiêu đề trắng của Windows).
            // Chia lại khi form đã hiện, vì lúc đó điểm đã nạp xong và biết bảng có thanh cuộn hay không.
            void FitColumns()
            {
                float[] share = [0.12f, 0.30f, 0.16f, 0.22f, 0.20f];
                int width = list.ClientSize.Width, used = 0;
                for (int i = 0; i < list.Columns.Count && i < share.Length; i++)
                {
                    int w = i == list.Columns.Count - 1 ? width - used : (int)(width * share[i]);
                    list.Columns[i].Width = w;
                    used += w;
                }
            }
            FitColumns();
            form.Shown += (_, _) => FitColumns();
        }
        if (Find<Button>(form, "Exitbtt") is { } back)
            Place(back, d.R(439, 498, 200, 56));
    }

    /// <summary>
    /// Hướng dẫn: tiêu đề và khung chữ. Dòng "1. MỤC TIÊU…" thành đề mục xanh in hoa;
    /// dòng "- Người chơi 1: …" thì phần trước dấu hai chấm tô xanh như bản thiết kế.
    /// </summary>
    private static void Help(RetroForm form)
    {
        var d = new Design(form);
        if (Find<Label>(form, "lbGuide") is { } title)
            Place(title, d.R(40, 22, 992, 84));
        if (Find<RichTextBox>(form, "retroGuide") is not { } rich)
            return;

        Place(rich, d.R(116, 126, 840, 400));
        string text = rich.Tag as string ?? "";
        rich.Clear();
        Font normal = RetroFonts.Get(12);
        Font bold = RetroFonts.Get(12, FontStyle.Bold);
        Font heading = RetroFonts.Get(11, FontStyle.Bold);
        bool first = true;
        foreach (string raw in text.Replace("\r", "").Split('\n'))
        {
            string line = raw.TrimEnd();
            if (Regex.IsMatch(line, @"^\d+\."))
            {
                Append(rich, (first ? "" : "\n") + RetroTheme.Upper(line) + "\n", heading, RetroTheme.Green);
                first = false;
                continue;
            }
            int colon = line.IndexOf(':');
            if (line.StartsWith('-') && colon > 0 && colon < 40)
            {
                Append(rich, line[..(colon + 1)], bold, RetroTheme.Green);
                Append(rich, line[(colon + 1)..] + "\n", normal, RetroTheme.Text);
            }
            else
            {
                Append(rich, line + "\n", normal, RetroTheme.Text);
            }
        }
        rich.SelectionStart = 0;
    }

    private static void Append(RichTextBox rich, string text, Font font, Color color)
    {
        rich.SelectionStart = rich.TextLength;
        rich.SelectionLength = 0;
        rich.SelectionFont = font;
        rich.SelectionColor = color;
        rich.SelectedText = text;
    }

    /// <summary>
    /// Ván chơi (một máy và LAN): bỏ khung pixel, bàn chơi có viền xanh dày phát sáng, thanh điểm ở trên trong khung,
    /// dòng nhắc phím ở dưới.
    /// </summary>
    private static void Game(RetroForm form)
    {
        form.ShowFrame = false;
        form.Padding = new Padding(form.Px(16));
        var board = form.Controls.OfType<BoardControl>().FirstOrDefault();
        var hud = form.Controls.OfType<Label>().FirstOrDefault(l => l.Dock == DockStyle.Top);

        if (hud is not null)
        {
            hud.Font = RetroFonts.Create(13, FontStyle.Bold);
            hud.ForeColor = RetroTheme.Yellow;
            hud.Height = form.Px(52);
            form.Boxes.Insert(0, new RetroBox
            {
                Bounds = f => hud.Visible ? new Rectangle(f.ToForm(hud).Location, new Size(hud.Width, hud.Height - f.Px(14))) : null,
                Color = Color.FromArgb(110, RetroTheme.Green),
            });
            // Chữ nằm giữa phần khung (bỏ khoảng trống phía dưới dành cho viền bàn chơi).
            hud.Padding = new Padding(0, 0, 0, form.Px(14));
        }

        var hint = new Label
        {
            Dock = DockStyle.Bottom,
            Height = form.Px(34),
            TextAlign = ContentAlignment.BottomCenter,
            Text = "MŨI TÊN / WASD: DI CHUYỂN      P: TẠM DỪNG      F11: TOÀN MÀN HÌNH      ESC: MENU",
            Font = RetroFonts.Create(9.5f, FontStyle.Bold),
            ForeColor = RetroTheme.GreenDark,
            BackColor = Color.Transparent,
        };
        form.Controls.Add(hint);

        if (board is not null)
        {
            board.BringToFront();
            form.Boxes.Add(RetroBox.Around(board, 5, RetroTheme.Green) with { Fill = false, Glow = true, Thickness = 4 });
        }
    }

    /// <summary>
    /// Sảnh LAN như bản thiết kế: tiêu đề "KẾT NỐI MẠNG LAN", hai khung cạnh nhau (trái Tạo phòng, phải Vào phòng),
    /// dòng trạng thái và nút Về menu ở giữa phía dưới.
    /// </summary>
    /// <remarks>
    /// Sảnh dựng bằng code nên control không có tên: tìm theo ô trong bảng gốc (hàng 0 Tạo phòng, hàng 1 Vào phòng,
    /// hàng 2 trạng thái, hàng 3 nút). Chạy ở bước 1 để tiêu đề và nhãn thêm vào được tô luôn.
    /// Chỉ chuyển control sang ô khác, không tạo lại, nên mọi sự kiện của sảnh vẫn giữ nguyên.
    /// </remarks>
    private static void LanLobby(RetroForm form)
    {
        if (form.Controls.OfType<TableLayoutPanel>().FirstOrDefault() is not { } root
            || root.GetControlFromPosition(0, 0) is not GroupBox host
            || root.GetControlFromPosition(0, 1) is not GroupBox join)
            return;
        Control? status = root.GetControlFromPosition(0, 2);
        Control? bottom = root.GetControlFromPosition(0, 3);

        form.ClientSize = new Size(form.Px(900), form.Px(600));

        root.SuspendLayout();
        root.Controls.Clear();
        root.RowStyles.Clear();
        root.ColumnStyles.Clear();
        root.ColumnCount = 2;
        root.RowCount = 4;
        root.Padding = new Padding(form.Px(28), form.Px(10), form.Px(28), form.Px(16));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, form.Px(84)));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, form.Px(56)));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var title = new Label
        {
            Name = "retroLanTitle",
            Text = "Kết nối mạng LAN",
            Dock = DockStyle.Fill,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 26),
        };
        root.Controls.Add(title, 0, 0);
        root.SetColumnSpan(title, 2);

        host.Text = "Tạo phòng (máy chủ – rắn 1)";
        host.Dock = DockStyle.Fill;
        host.Margin = new Padding(0, 0, form.Px(12), 0);
        host.Padding = new Padding(form.Px(10), form.Px(14), form.Px(10), form.Px(10));
        root.Controls.Add(host, 0, 1);

        join.Text = "Vào phòng (máy khách – rắn 2)";
        join.AutoSize = false;
        join.Dock = DockStyle.Fill;
        join.Margin = new Padding(form.Px(12), 0, 0, 0);
        join.Padding = new Padding(form.Px(10), form.Px(14), form.Px(10), form.Px(10));
        root.Controls.Add(join, 1, 1);

        if (status is Label statusLabel)
        {
            statusLabel.TextAlign = ContentAlignment.MiddleCenter;
            root.Controls.Add(statusLabel, 0, 2);
            root.SetColumnSpan(statusLabel, 2);
        }

        if (bottom is not null)
        {
            // Nút Về menu nằm giữa như bản thiết kế.
            bottom.Dock = DockStyle.None;
            bottom.Anchor = AnchorStyles.None;
            root.Controls.Add(bottom, 0, 3);
            root.SetColumnSpan(bottom, 2);
            foreach (Button button in bottom.Controls.OfType<Button>())
            {
                button.AutoSize = false;
                button.Size = new Size(form.Px(200), form.Px(42));
            }
        }

        LanHostColumn(form, host);
        LanJoinColumn(form, join);
        root.ResumeLayout(true);
    }

    /// <summary>Cột Tạo phòng: ô chọn giãn hết chiều ngang, nút Tạo phòng rộng cả khung.</summary>
    private static void LanHostColumn(RetroForm form, GroupBox host)
    {
        if (host.Controls.OfType<TableLayoutPanel>().FirstOrDefault() is not { } table)
            return;

        foreach (Control control in table.Controls.Cast<Control>().ToArray())
        {
            if (control.Parent != table)
                continue; // nhãn trống vừa bị bỏ ở trên
            var cell = table.GetCellPosition(control);
            control.Margin = new Padding(form.Px(3), form.Px(5), form.Px(3), form.Px(5));
            switch (control)
            {
                case Label { Name: "lanModeSummary" } summary:
                    // Tên chế độ đã chọn: chữ vàng như thanh điểm, xuống dòng khi dài.
                    summary.ForeColor = RetroTheme.Yellow;
                    summary.MaximumSize = new Size(form.Px(270), 0);
                    break;
                case Label { Text.Length: > 0 } label:
                    label.Text += ":";
                    break;
                case Button button:
                    // Nút chiếm cả hai cột, cao như nút ở menu. Bỏ nhãn trống đứng trước nút để nhường ô.
                    if (table.GetControlFromPosition(0, cell.Row) is Label { Text.Length: 0 } blank)
                        table.Controls.Remove(blank);
                    table.SetCellPosition(button, new TableLayoutPanelCellPosition(0, cell.Row));
                    table.SetColumnSpan(button, 2);
                    button.AutoSize = false;
                    button.Height = form.Px(40);
                    button.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                    button.Margin = new Padding(form.Px(3), form.Px(10), form.Px(3), form.Px(8));
                    if (button.Name == "lanModeButton")
                    {
                        button.Height = form.Px(34); // nút phụ: thấp hơn, viền xanh, không tô kín
                        button.Margin = new Padding(form.Px(3), form.Px(2), form.Px(3), form.Px(6));
                    }
                    else
                    {
                        RetroTheme.MarkPrimary(button);
                    }
                    break;
                case ComboBox or NumericUpDown:
                    control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
                    break;
            }
        }
    }

    /// <summary>Cột Vào phòng: nhãn trên, ô nhập dưới, xếp dọc và giãn hết chiều ngang.</summary>
    private static void LanJoinColumn(RetroForm form, GroupBox join)
    {
        if (join.Controls.OfType<FlowLayoutPanel>().FirstOrDefault() is not { } flow)
            return;

        flow.AutoSize = false;
        flow.Dock = DockStyle.Fill;
        flow.FlowDirection = FlowDirection.TopDown;
        flow.WrapContents = false;

        foreach (Control control in flow.Controls)
        {
            switch (control)
            {
                case Label label:
                    label.Text = label.Text.TrimEnd(':') + (label.Text.StartsWith("Cổng") ? " (port):" : ":");
                    label.Margin = new Padding(form.Px(3), form.Px(10), form.Px(3), form.Px(2));
                    break;
                case Button button:
                    button.AutoSize = false;
                    button.Height = form.Px(44);
                    button.Margin = new Padding(form.Px(3), form.Px(22), form.Px(3), form.Px(3));
                    RetroTheme.MarkPrimary(button);
                    break;
                default:
                    control.Margin = new Padding(form.Px(3), form.Px(2), form.Px(3), form.Px(3));
                    break;
            }
        }

        // Luồng dọc không tự giãn ngang: đặt bề rộng theo khung mỗi khi đổi cỡ.
        void Fit()
        {
            int width = flow.ClientSize.Width - flow.Padding.Horizontal;
            foreach (Control control in flow.Controls)
                if (control is not Label)
                    control.Width = Math.Max(form.Px(80), width - control.Margin.Horizontal);
        }
        flow.Resize += (_, _) => Fit();
        Fit();
    }

    /// <summary>Màu khung màn kết quả: hạ được boss thì vàng (thắng), còn lại đỏ (thua).</summary>
    private static Color ResultColor(RetroForm form) =>
        Find<Label>(form, "lbGameOver")?.Text.Contains("Boss", StringComparison.OrdinalIgnoreCase) == true
            ? RetroTheme.Yellow
            : RetroTheme.Red;

    /// <summary>Tìm control theo tên trong cả cây control của form.</summary>
    private static T? Find<T>(Control root, string name) where T : Control =>
        root.Controls.Find(name, true).OfType<T>().FirstOrDefault();

    private static void SetFont(Control root, string name, float size)
    {
        if (Find<Control>(root, name) is { } control)
            control.Font = new Font(control.Font.FontFamily, size, control.Font.Style);
    }

    private static void SetText(Control root, string name, string text, float size)
    {
        if (Find<Control>(root, name) is not { } control)
            return;
        control.Text = text;
        control.Font = new Font(control.Font.FontFamily, size, control.Font.Style);
    }

    /// <summary>Đặt vị trí và cỡ; nhãn thì tắt tự co để giữ đúng khung (tiêu đề cần chỗ cho quầng sáng).</summary>
    private static void Place(Control control, Rectangle bounds)
    {
        if (control is Label label)
            label.AutoSize = false;
        control.Anchor = AnchorStyles.None;
        control.Bounds = bounds;
    }

    /// <summary>Đổi toạ độ thiết kế của form ra điểm ảnh thật theo tỉ lệ cỡ thật / cỡ trong Designer.</summary>
    private readonly struct Design
    {
        private readonly float _sx;
        private readonly float _sy;

        public Design(Form form)
        {
            Size design = DesignSizes.TryGetValue(form.GetType(), out var size) ? size : form.ClientSize;
            _sx = form.ClientSize.Width / (float)design.Width;
            _sy = form.ClientSize.Height / (float)design.Height;
        }

        public int W(float x) => (int)MathF.Round(x * _sx);
        public int H(float y) => (int)MathF.Round(y * _sy);
        public Point P(float x, float y) => new(W(x), H(y));
        public Size S(float w, float h) => new(W(w), H(h));
        public Rectangle R(float x, float y, float w, float h) => new(W(x), H(y), W(w), H(h));
    }
}
