using SnakeGame.AI;
using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;
using System.ComponentModel;
using SnakeGame.Core.Bosses;

namespace SnakeGame.UI;

/// <summary>
/// Vẽ bàn chơi, rắn và mồi. Bonus: Có tính lại kích thước ô theo control thay vì pixel.
/// </summary>
public sealed class BoardControl : Panel
{
    private readonly GameEngine _game;

    /// <summary>
    /// Bật/tắt đường đi rắn AI
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowPlannedPath { get; set; }

    /// <summary>
    /// Chữ lớn phủ lên bàn: lúc chờ bắt đầu ("NHẤN SPACE ĐỂ BẮT ĐẦU") hoặc lúc hết ván ("GAME OVER",
    /// "HẠ ĐƯỢC BOSS!"); null thì không vẽ.
    /// </summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? OverlayTitle { get; set; }

    /// <summary>Dòng nhỏ dưới <see cref="OverlayTitle"/>, ví dụ người chơi nào đã sẵn sàng, ai thắng.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? OverlayDetail { get; set; }

    /// <summary>Màu chữ lớn của <see cref="OverlayTitle"/>: xanh lúc chờ, đỏ khi thua, vàng khi hạ boss.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color OverlayColor { get; set; } = RetroTheme.Green;

    /// <summary>Rắn chết nhấp nháy trong bấy nhiêu ms rồi biến mất khỏi bàn.</summary>
    public const int DeathBlinkMs = 2000;

    // Một nhịp nhấp nháy của rắn chết (ms): nửa nhịp hiện, nửa nhịp mờ.
    private const int DeathBlinkStepMs = 150;

    // Lúc (Environment.TickCount64) thấy từng rắn chết, theo Id: rắn ở LAN được tạo lại từ snapshot mỗi lần nhận.
    private readonly Dictionary<int, long> _deathTimes = new();

    // Vẽ lại đều trong lúc còn rắn đang nhấp nháy, kể cả khi ván đã dừng tick.
    private readonly System.Windows.Forms.Timer _deathTimer = new() { Interval = 50 };

    public BoardControl(GameEngine game)
    {
        ArgumentNullException.ThrowIfNull(game);
        _game = game;
        ShowPlannedPath = false;
        _deathTimer.Tick += (_, _) => Invalidate();

        // Bật để không bị nhấp nháy
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = BoardPalette.Background;
        Dock = DockStyle.Fill;
    }

    /// <summary>
    /// Tô nền: ngoài bàn màu nền form, trong bàn sáng hơn một chút để thấy mép bàn.
    /// </summary>
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);

        Grid grid = _game.Grid;
        if (ClientSize.Width <= 0 || ClientSize.Height <= 0 || grid.Width <= 0 || grid.Height <= 0)
            return;

        float cellSize = Math.Min((float)ClientSize.Width / grid.Width, (float)ClientSize.Height / grid.Height);
        float boardWidth = cellSize * grid.Width;
        float boardHeight = cellSize * grid.Height;

        using var fill = new SolidBrush(BoardPalette.BoardFill);
        e.Graphics.FillRectangle(fill,
            (ClientSize.Width - boardWidth) / 2f, (ClientSize.Height - boardHeight) / 2f,
            boardWidth, boardHeight);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (ClientSize.Width <= 0 || ClientSize.Height <= 0)
        {
            return;
        }

        Grid grid = _game.Grid;

        // Width và Height khác nhau nên ô hình chữ nhật. Dùng cellSize để vẽ ô vuông.
        float cellSize = Math.Min((float)ClientSize.Width / grid.Width, (float)ClientSize.Height / grid.Height);

        float boardWidth = cellSize * grid.Width;
        float boardHeight = cellSize * grid.Height;
        float offsetX = (ClientSize.Width - boardWidth) / 2f;
        float offsetY = (ClientSize.Height - boardHeight) / 2f;
        var boardBounds = new RectangleF(offsetX, offsetY, boardWidth, boardHeight);

        // Các brush và pen dùng để vẽ rắn, khiên, mồi và lưới.
        using var gridPen = new Pen(BoardPalette.GridLine);
        using var shieldPen = new Pen(BoardPalette.Shield, Math.Max(2f, cellSize * 0.1f));
        using var normalFoodBrush = new SolidBrush(BoardPalette.Food);
        using var poisonFoodBrush = new SolidBrush(BoardPalette.PoisonFill);
        using var wallBrush = new SolidBrush(BoardPalette.WallFill);

        //Màu của cổng. Hiện tại là 4 màu.
        Color[] portalColors = BoardPalette.PortalColors;

        //Màu của rắn. Hiện tại là 4 màu.
        Color[] snakeColors = BoardPalette.SnakeColors;

        // Lấy BossRule
        var bossRule = _game.Rules.OfType<BossRule>().FirstOrDefault();

        // Vẽ sau che vẽ trước
        // Vẽ các ô đặc biệt trong BossRule
        if (bossRule is not null)
            DrawBossRuleCells(e, cellSize, offsetX, offsetY, bossRule);
        DrawWall(e, cellSize, offsetX, offsetY, wallBrush);
        DrawFood(e, cellSize, offsetX, offsetY, poisonFoodBrush, portalColors);
        DrawPlannedPaths(e, cellSize, offsetX, offsetY, snakeColors);
        DrawSnake(e, cellSize, offsetX, offsetY, shieldPen, snakeColors);


        // Vẽ đạn
        if (bossRule is not null)
            DrawBullets(e, cellSize, offsetX, offsetY, bossRule);

        // Vẽ Boss
        if (bossRule?.Boss is Boss boss)
            DrawBoss(e, cellSize, offsetX, offsetY, boss);

        // Vẽ các đường dọc và ngang
        DrawGrid(e, grid, cellSize, boardWidth, boardHeight, offsetX, offsetY, gridPen);

        // Vẽ chữ "TẠM DỪNG" nếu Game Pause
        if (_game.State == GameState.Paused)
        {
            DrawPauseTitle(e);
        }
        else if (OverlayTitle is not null)
        {
            DrawOverlay(e, OverlayTitle, OverlayDetail, OverlayColor);
        }
    }

    // Chữ phủ bàn (chờ đầu ván, hết ván): phủ tối bàn, chữ phát sáng ở giữa, dòng phụ bên dưới.
    private void DrawOverlay(PaintEventArgs e, string title, string? detail, Color color)
    {
        using var shade = new SolidBrush(Color.FromArgb(150, BoardPalette.Background));
        e.Graphics.FillRectangle(shade, ClientRectangle);

        Font titleFont = RetroFonts.Get(24, FontStyle.Bold);
        float titleHeight = titleFont.GetHeight(e.Graphics) * 1.6f;
        float detailHeight = detail is null ? 0 : RetroFonts.Get(12).GetHeight(e.Graphics) * 1.8f;
        float top = (ClientSize.Height - titleHeight - detailHeight) / 2f;

        BoardPalette.GlowText(e.Graphics, title, titleFont, new RectangleF(0, top, ClientSize.Width, titleHeight), color);
        if (detail is not null)
        {
            BoardPalette.GlowText(e.Graphics, detail, RetroFonts.Get(12), new RectangleF(0, top + titleHeight, ClientSize.Width, detailHeight), RetroTheme.Yellow);
        }
    }

    /// <summary>
    /// Vẽ đạn của người chơi: viên tròn xanh lơ, lõi trắng, có quầng sáng.
    /// </summary>
    private void DrawBullets(PaintEventArgs e, float cellSize, float offsetX, float offsetY, BossRule bossRule)
    {
        using var coreBrush = new SolidBrush(BoardPalette.Bullet);
        using var coreHighlight = new SolidBrush(Color.White);

        foreach (Bullet bullet in bossRule.Bullets)
        {
            float cx = offsetX + (bullet.Position.X + 0.5f) * cellSize;
            float cy = offsetY + (bullet.Position.Y + 0.5f) * cellSize;

            float radius = cellSize * 0.3f;
            var orb = new RectangleF(cx - radius, cy - radius, radius * 2, radius * 2);
            BoardPalette.Glow(e.Graphics, orb, BoardPalette.Bullet, cellSize * 0.3f, 80, round: true);
            e.Graphics.FillEllipse(coreBrush, orb);
            e.Graphics.FillEllipse(coreHighlight, RectangleF.Inflate(orb, -radius * 0.45f, -radius * 0.45f));
        }
    }

    /// <summary>
    /// Vẽ ô boss sắp đánh (cảnh báo) và ô đang đánh (nguy hiểm).
    /// </summary>
    /// <remarks>
    /// Ô cảnh báo: viền đỏ, nền đỏ mờ, nhấp nháy theo TickCount.
    /// Ô nguy hiểm: đỏ đặc, có quầng sáng, luôn hiện.
    /// </remarks>
    private void DrawBossRuleCells(PaintEventArgs e, float cellSize, float offsetX, float offsetY, BossRule bossRule)
    {
        float inset = Math.Max(1f, cellSize * 0.06f);
        using var warningBrush = new SolidBrush(Color.FromArgb(55, BoardPalette.Danger));
        using var warningPen = new Pen(Color.FromArgb(200, BoardPalette.Danger), Math.Max(1f, cellSize * 0.06f));
        using var dangerBrush = new SolidBrush(Color.FromArgb(190, BoardPalette.Danger));

        // Hiệu ứng nhấp nháy
        if ((_game.TickCount / 3) % 2 == 0)
        {
            foreach (var point in bossRule.WarningCells)
            {
                RectangleF cell = CellRect(point);
                e.Graphics.FillRectangle(warningBrush, cell);
                e.Graphics.DrawRectangle(warningPen, cell.X, cell.Y, cell.Width, cell.Height);
            }
        }

        foreach (var point in bossRule.DangerCells)
            BoardPalette.Glow(e.Graphics, CellRect(point), BoardPalette.Danger, cellSize * 0.2f, 40);
        foreach (var point in bossRule.DangerCells)
            e.Graphics.FillRectangle(dangerBrush, CellRect(point));

        RectangleF CellRect(SnakeGame.Core.Point point) => new(
            offsetX + point.X * cellSize + inset,
            offsetY + point.Y * cellSize + inset,
            cellSize - 2 * inset,
            cellSize - 2 * inset);
    }

    private void DrawPauseTitle(PaintEventArgs e)
    {
        // Phủ tối cả bàn cho chữ nổi lên, rồi vẽ chữ phát sáng như tiêu đề form.
        using var shade = new SolidBrush(Color.FromArgb(150, BoardPalette.Background));
        e.Graphics.FillRectangle(shade, ClientRectangle);

        Font pauseFont = RetroFonts.Get(28, FontStyle.Bold);
        BoardPalette.GlowText(e.Graphics, "TẠM DỪNG", pauseFont, ClientRectangle, RetroTheme.Green);
    }

    private void DrawGrid(PaintEventArgs e, Grid grid, float cellSize, float boardWidth, float boardHeight, float offsetX, float offsetY, Pen gridPen)
    {
        for (int x = 0; x <= grid.Width; x++)
        {
            float pixelX = offsetX + x * cellSize;
            e.Graphics.DrawLine(gridPen, pixelX, offsetY, pixelX, offsetY + boardHeight);
        }

        for (int y = 0; y <= grid.Height; y++)
        {
            float pixelY = offsetY + y * cellSize;
            e.Graphics.DrawLine(gridPen, offsetX, pixelY, offsetX + boardWidth, pixelY);
        }
    }

    /// <summary>
    /// Vẽ rắn. Lưu ý có vẽ khiên.
    /// </summary>
    /// <remarks>
    /// Màu: quyết định theo id.
    /// Rắn hẹo (chết) màu xám.
    /// Rắn BÓNG ma vẽ nhạt. (Giảm alpha).
    /// <strong>
    /// Khiên: viền xanh (shieldPen), đọc bằng snake.HasEffect&lt;ShieldEffect&gt;().
    /// Bóng ma: snake.HasEffect&lt;GhostEffect&gt;(). Bất tử (vừa vỡ khiên): nhấp nháy.
    /// </strong>
    /// </remarks>
    // Số ms từ lúc bàn thấy rắn chết lần đầu. Còn rắn đang nhấp nháy thì bật timer vẽ lại, hết thì tắt.
    private long DeathElapsedMs(Snake snake)
    {
        long now = Environment.TickCount64;
        if (!_deathTimes.TryGetValue(snake.Id, out long diedAt))
        {
            diedAt = now;
            _deathTimes[snake.Id] = now;
        }

        long elapsed = now - diedAt;
        if (elapsed < DeathBlinkMs)
            _deathTimer.Start();
        return elapsed;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _deathTimer.Dispose();
        base.Dispose(disposing);
    }

    private void DrawSnake(PaintEventArgs e, float cellSize, float offsetX, float offsetY, Pen shieldPen, Color[] snakeColors)
    {
        bool anyBlinking = false;
        foreach (Snake snake in _game.Snakes)
        {
            if (!snake.IsAlive && (!_deathTimes.TryGetValue(snake.Id, out long t) || Environment.TickCount64 - t < DeathBlinkMs))
                anyBlinking = true;
        }

        if (!anyBlinking)
            _deathTimer.Stop();

        foreach (Snake snake in _game.Snakes)
        {
            // Màu thân
            Color bodyColor = snakeColors[snake.Id % snakeColors.Length];
            int alpha = 255;

            if (!snake.IsAlive)
            {
                // Rắn chết: nhấp nháy màu xám trong DeathBlinkMs rồi không vẽ nữa.
                long elapsed = DeathElapsedMs(snake);
                if (elapsed >= DeathBlinkMs)
                    continue;

                bodyColor = BoardPalette.Dead;
                if ((elapsed / DeathBlinkStepMs) % 2 == 1)
                    alpha = 40;
            }
            else
            {
                _deathTimes.Remove(snake.Id);
            }

            if (snake.HasEffect<GhostEffect>())
                alpha = 100;

            // Bất tử sau khi vỡ khiên: rắn nhấp nháy, mỗi tick đổi giữa rõ và mờ.
            if (snake.IsAlive && snake.HasEffect<InvincibleEffect>() && _game.TickCount % 2 == 0)
                alpha = 60;

            bool hasShield = snake.HasEffect<ShieldEffect>();

            // Màu đầu: sáng hơn thân để biết đầu ở đâu.
            Color headColor = BoardPalette.HeadOf(bodyColor);

            // Mỗi đốt thụt vào một chút để thấy từng ô pixel.
            float inset = Math.Max(1f, cellSize * 0.06f);

            // Lượt 1: quầng sáng cả con rắn (rắn chết không sáng).
            if (snake.IsAlive)
            {
                foreach (SnakeGame.Core.Point point in snake.Body)
                {
                    var cell = new RectangleF(offsetX + point.X * cellSize, offsetY + point.Y * cellSize, cellSize, cellSize);
                    BoardPalette.Glow(e.Graphics, cell, bodyColor, cellSize * 0.25f, alpha == 255 ? 36 : 14);
                }
            }

            // Lượt 2: từng đốt, vẽ từ đuôi lên để đầu nằm trên cùng.
            for (int i = snake.Body.Count - 1; i >= 0; i--)
            {
                SnakeGame.Core.Point point = snake.Body[i];
                var cell = new RectangleF(
                    offsetX + point.X * cellSize + inset,
                    offsetY + point.Y * cellSize + inset,
                    cellSize - 2 * inset,
                    cellSize - 2 * inset);

                // Đầu rắn và thân rắn.
                BoardPalette.PixelCell(e.Graphics, cell, Color.FromArgb(alpha, i == 0 ? headColor : bodyColor));

                if (hasShield)
                    e.Graphics.DrawRectangle(shieldPen, cell.X, cell.Y, cell.Width, cell.Height);
            }
        }
    }

    /// <summary>
    /// Vẽ mồi.
    /// </summary>
    /// <remarks>
    /// Mồi độc: darkgreen + lightgreen X
    /// Mồi cổng: 4 loại + viền trắng
    /// Mồi đạn (bossrule): 
    /// Mồi thường: orangeRed
    /// </remarks>
    private void DrawFood(PaintEventArgs e, float cellSize, float offsetX, float offsetY, SolidBrush poisonFoodBrush, Color[] portalColors)
    {
        foreach (Food food in _game.Foods)
        {
            // Vẽ nhỏ hơn xíu cho dễ nhìn :>>
            float insetX = cellSize * 0.2f;
            float insetY = cellSize * 0.2f;

            //rect của mồi: đổi ô sang pixel (nhân cellSize) rồi thụt vào insetX/insetY.
            var rect = new RectangleF(
                offsetX + food.Position.X * cellSize + insetX,
                offsetY + food.Position.Y * cellSize + insetY,
                cellSize - 2 * insetX,
                cellSize - 2 * insetY);

            // Quầng sáng dưới mồi, màu theo loại mồi.
            BoardPalette.Glow(e.Graphics, rect, FoodGlowColor(food, portalColors), cellSize * 0.22f, 60, round: true);

            switch (food.Type)
            {
                //Mồi đạn (bossrule)
                case FoodType.Bullet:
                    {
                        float size = cellSize * 0.84f;
                        float cx = rect.Left + rect.Width / 2f;
                        float cy = rect.Top + rect.Height / 2f;
                        var token = new RectangleF(cx - size / 2f, cy - size / 2f, size, size);

                        // Quầng sáng xanh lơ đã vẽ chung ở trên (FoodGlowColor), cùng màu viên đạn.
                        using var gold = new SolidBrush(RetroTheme.Yellow);
                        using var navy = new SolidBrush(Color.FromArgb(10, 22, 30));
                        using var white = new SolidBrush(Color.White);
                        using var outline = new Pen(BoardPalette.Bullet, Math.Max(1.5f, cellSize * 0.07f));

                        PointF[] hexagon =
                        [
                            new(cx, token.Top),
                            new(token.Right, token.Top + size * 0.25f),
                            new(token.Right, token.Top + size * 0.75f),
                            new(cx, token.Bottom),
                            new(token.Left, token.Top + size * 0.75f),
                            new(token.Left, token.Top + size * 0.25f),
                        ];
                        e.Graphics.FillPolygon(gold, hexagon);
                        e.Graphics.DrawPolygon(outline, hexagon);

                        float iconWidth = size * 0.28f;
                        float iconHeight = size * 0.58f;
                        float iconTop = cy - iconHeight / 2f;
                        float iconLeft = cx - iconWidth / 2f;

                        e.Graphics.FillEllipse(navy, cx - size * 0.3f, cy - size * 0.3f, size * 0.6f, size * 0.6f);

                        PointF[] cartridge =
                        [
                            new(cx, iconTop),
                            new(iconLeft + iconWidth, iconTop + iconHeight * 0.25f),
                            new(iconLeft + iconWidth, iconTop + iconHeight),
                            new(iconLeft, iconTop + iconHeight),
                            new(iconLeft, iconTop + iconHeight * 0.25f),
                        ];
                        e.Graphics.FillPolygon(white, cartridge);
                        break;
                    }

                // Mồi độc: màu xanh đậm thêm dấu X màu xanh nhạt
                case FoodType.Poison:
                    using (var pen = new Pen(BoardPalette.PoisonMark, Math.Max(1f, cellSize * 0.08f)))
                    {
                        e.Graphics.FillEllipse(poisonFoodBrush, rect);
                        e.Graphics.DrawLine(pen, rect.Left, rect.Top, rect.Right, rect.Bottom);
                        e.Graphics.DrawLine(pen, rect.Right, rect.Top, rect.Left, rect.Bottom);
                    }
                    break;
                // Mồi cổng: màu cổng + viền trắng.
                case FoodType.Portal:
                    int index = 0;

                    if (food.PairId is int id)
                        // Xử lí trường hợp id âm (sau khi cộng vào thì ra dương).
                        index = ((id % portalColors.Length) + portalColors.Length) % portalColors.Length;

                    // Tạo brush theo index
                    using (var brush = new SolidBrush(portalColors[index]))
                    // Vẽ cổng: màu cổng + viền trắng.
                    using (var pen = new Pen(Color.White, Math.Max(1f, cellSize * 0.07f)))
                    {
                        e.Graphics.FillEllipse(brush, rect);
                        e.Graphics.DrawEllipse(pen, rect);
                    }
                    break;
                // Mồi VÀNG: Hình tròn vàng có thêm chấm trắng
                case FoodType.Gold:
                    using (var brush = new SolidBrush(Color.Gold))
                    using (var shine = new SolidBrush(Color.White))
                    {
                        e.Graphics.FillEllipse(brush, rect);
                        e.Graphics.FillEllipse(shine,
                            rect.Left + rect.Width * 0.28f, rect.Top + rect.Height * 0.2f,
                            rect.Width * 0.2f, rect.Height * 0.2f);
                    }
                    break;
                // Mồi TIA CHỚP: màu vàng, sét trắng viền cam.
                case FoodType.Lightning:
                    using (var brush = new SolidBrush(Color.Yellow))
                    using (var boltBrush = new SolidBrush(Color.White))
                    using (var pen = new Pen(Color.DarkOrange, Math.Max(1f, cellSize * 0.04f)))
                    {
                        PointF[] bolt =
                        [
                            new(rect.Left + rect.Width * 0.55f, rect.Top),
                            new(rect.Left + rect.Width * 0.2f, rect.Top + rect.Height * 0.55f),
                            new(rect.Left + rect.Width * 0.45f, rect.Top + rect.Height * 0.55f),
                            new(rect.Left + rect.Width * 0.35f, rect.Bottom),
                            new(rect.Right, rect.Top + rect.Height * 0.35f),
                            new(rect.Left + rect.Width * 0.62f, rect.Top + rect.Height * 0.35f),
                        ];
                        e.Graphics.FillEllipse(brush, rect);
                        e.Graphics.FillPolygon(boltBrush, bolt);
                        e.Graphics.DrawPolygon(pen, bolt);
                    }
                    break;
                // Mồi BĂNG: màu xanh, hình thoi màu trắng
                case FoodType.Ice:
                    using (var brush = new SolidBrush(Color.DeepSkyBlue))
                    using (var diamondBrush = new SolidBrush(Color.White))
                    using (var pen = new Pen(Color.LightCyan, Math.Max(1f, cellSize * 0.06f)))
                    {
                        PointF[] diamond =
                        [
                            new(rect.Left + rect.Width * 0.5f, rect.Top),
                            new(rect.Right, rect.Top + rect.Height * 0.5f),
                            new(rect.Left + rect.Width * 0.5f, rect.Bottom),
                            new(rect.Left, rect.Top + rect.Height * 0.5f),
                        ];
                        e.Graphics.FillEllipse(brush, rect);
                        e.Graphics.FillPolygon(diamondBrush, diamond);
                        e.Graphics.DrawPolygon(pen, diamond);
                    }
                    break;
                // Mồi Khiên: Hình khiên xanh dương nhạt
                case FoodType.Shield:
                    using (var brush = new SolidBrush(Color.White))
                    using (var shieldBrush = new SolidBrush(Color.RoyalBlue))
                    using (var pen = new Pen(Color.White, Math.Max(1f, cellSize * 0.05f)))
                    {

                        PointF[] shield =
                        [
                            new(rect.Left + rect.Width * 0.15f, rect.Top + rect.Height * 0.1f),
                            new(rect.Right - rect.Width * 0.15f, rect.Top + rect.Height * 0.1f),
                            new(rect.Right - rect.Width * 0.2f, rect.Top + rect.Height * 0.58f),
                            new(rect.Left + rect.Width * 0.5f, rect.Bottom),
                            new(rect.Left + rect.Width * 0.2f, rect.Top + rect.Height * 0.58f),
                        ];
                        e.Graphics.FillEllipse(brush, rect);
                        e.Graphics.FillPolygon(shieldBrush, shield);
                        e.Graphics.DrawPolygon(pen, shield);
                    }
                    break;
                // Mồi BÓNG MA: Bóng ma tím có hai mắt trắng
                case FoodType.Ghost:
                    using (var brush = new SolidBrush(Color.MediumPurple))
                    using (var eyes = new SolidBrush(Color.White))
                    {
                        PointF[] ghost =
                        [
                            new(rect.Left + rect.Width * 0.2f, rect.Bottom),
                            new(rect.Left + rect.Width * 0.2f, rect.Top + rect.Height * 0.4f),
                            new(rect.Left + rect.Width * 0.3f, rect.Top + rect.Height * 0.15f),
                            new(rect.Left + rect.Width * 0.5f, rect.Top),
                            new(rect.Left + rect.Width * 0.7f, rect.Top + rect.Height * 0.15f),
                            new(rect.Right - rect.Width * 0.2f, rect.Top + rect.Height * 0.4f),
                            new(rect.Right - rect.Width * 0.2f, rect.Bottom),
                            new(rect.Left + rect.Width * 0.65f, rect.Top + rect.Height * 0.8f),
                            new(rect.Left + rect.Width * 0.5f, rect.Bottom),
                            new(rect.Left + rect.Width * 0.35f, rect.Top + rect.Height * 0.8f),
                        ];
                        e.Graphics.FillPolygon(brush, ghost);
                        e.Graphics.FillEllipse(eyes,
                            rect.Left + rect.Width * 0.35f, rect.Top + rect.Height * 0.35f,
                            rect.Width * 0.1f, rect.Height * 0.14f);
                        e.Graphics.FillEllipse(eyes,
                            rect.Left + rect.Width * 0.58f, rect.Top + rect.Height * 0.35f,
                            rect.Width * 0.1f, rect.Height * 0.14f);
                    }
                    break;
                // Mồi thường
                default:
                    using (var brush = new SolidBrush(BoardPalette.Food))
                    using (var shine = new SolidBrush(Color.FromArgb(200, 255, 200, 210)))
                    {
                        e.Graphics.FillEllipse(brush, rect);
                        e.Graphics.FillEllipse(shine,
                            rect.Left + rect.Width * 0.25f, rect.Top + rect.Height * 0.2f,
                            rect.Width * 0.22f, rect.Height * 0.22f);
                    }
                    break;
            }
        }
    }

    // Vẽ tường: khối xanh tối viền xanh, có vạch chéo như gạch pixel.
    private void DrawWall(PaintEventArgs e, float cellSize, float offsetX, float offsetY, SolidBrush wallBrush)
    {
        using var edgePen = new Pen(BoardPalette.WallEdge, Math.Max(1f, cellSize * 0.07f));
        using var markPen = new Pen(Color.FromArgb(90, BoardPalette.WallEdge), Math.Max(1f, cellSize * 0.05f));

        foreach (var point in _game.Walls)
        {
            float inset = cellSize * 0.08f;
            var block = new RectangleF(
                offsetX + point.X * cellSize + inset,
                offsetY + point.Y * cellSize + inset,
                cellSize - 2 * inset,
                cellSize - 2 * inset);

            e.Graphics.FillRectangle(wallBrush, block);
            e.Graphics.DrawRectangle(edgePen, block.X, block.Y, block.Width, block.Height);
            e.Graphics.DrawLine(markPen,
                block.Left + block.Width * 0.3f, block.Top + block.Height * 0.3f,
                block.Right - block.Width * 0.3f, block.Bottom - block.Height * 0.3f);
        }
    }

    /// <summary>
    /// Màu quầng sáng của từng loại mồi.
    /// </summary>
    private static Color FoodGlowColor(Food food, Color[] portalColors) => food.Type switch
    {
        FoodType.Poison => BoardPalette.PoisonMark,
        FoodType.Portal when food.PairId is int id =>
            portalColors[((id % portalColors.Length) + portalColors.Length) % portalColors.Length],
        FoodType.Portal => portalColors[0],
        FoodType.Gold => Color.Gold,
        FoodType.Lightning => Color.Yellow,
        FoodType.Ice => Color.DeepSkyBlue,
        FoodType.Shield => Color.RoyalBlue,
        FoodType.Ghost => Color.MediumPurple,
        FoodType.Bullet => BoardPalette.Bullet,
        _ => BoardPalette.Food,
    };

    /// <summary>
    /// Vẽ đường đi dự kiến của các rắn do AI điều khiển.
    /// Mỗi đường đi được thể hiện bằng màu tương ứng với từng con rắn.
    /// </summary>
    /// <param name="e"></param>
    private void DrawPlannedPaths(PaintEventArgs e, float cellSize, float offsetX, float offsetY, Color[] snakeColors)
    {
        if (!ShowPlannedPath)
            return;

        foreach (Snake snake in _game.Snakes)
        {
            // Chỉ hiển thị đường đi của rắn AI còn sống.
            if (!snake.IsAlive || snake.Controller is not AiController ai)
                continue;

            using var pathBrush = new SolidBrush(
                Color.FromArgb(
                    65,
                    snakeColors[snake.Id % snakeColors.Length]));

            // Thu nhỏ ô vẽ để đường đi không che kín toàn bộ ô lưới.
            float inset = cellSize * 0.2f;
            float pathCellSize = cellSize - 2 * inset;

            foreach (SnakeGame.Core.Point point in ai.PlannedPath)
            {
                float x = offsetX + point.X * cellSize + inset;
                float y = offsetY + point.Y * cellSize + inset;

                e.Graphics.FillRectangle(
                    pathBrush,
                    x,
                    y,
                    pathCellSize,
                    pathCellSize);
            }
        }
    }

    /// <summary>
    /// Vẽ boss: quái vật pixel tím neon (khối vát góc, mắt vuông, hàm răng cưa).
    /// </summary>
    /// <remarks>
    /// Nổi giận: đổi sang đỏ, quầng sáng to nhỏ theo nhịp tick, mắt có lông mày xếch và con ngươi đỏ.
    /// Toạ độ mắt, miệng tính theo cỡ boss (<see cref="Boss.Size"/> ô) nên đổi cỡ boss vẫn cân.
    /// </remarks>
    private void DrawBoss(PaintEventArgs e, float cellSize, float offsetX, float offsetY, Boss boss)
    {
        Graphics g = e.Graphics;
        float x = offsetX + boss.Position.X * cellSize;
        float y = offsetY + boss.Position.Y * cellSize;
        float size = Boss.Size * cellSize;
        float inset = cellSize * 0.08f;
        var body = new RectangleF(x + inset, y + inset, size - 2 * inset, size - 2 * inset);

        Color neon = boss.IsEnraged ? BoardPalette.BossEnraged : BoardPalette.Boss;

        // Quầng sáng: nổi giận thì đập to nhỏ mỗi 2 tick.
        bool beat = boss.IsEnraged && (_game.TickCount / 2) % 2 == 0;
        BoardPalette.Glow(g, body, neon, cellSize * (beat ? 0.6f : 0.35f), beat ? 70 : 45);

        // Thân: khối vát góc như hình pixel, ruột tối, viền neon.
        float cut = size * 0.16f;
        PointF[] shape =
        [
            new(body.Left + cut, body.Top), new(body.Right - cut, body.Top),
            new(body.Right, body.Top + cut), new(body.Right, body.Bottom - cut),
            new(body.Right - cut, body.Bottom), new(body.Left + cut, body.Bottom),
            new(body.Left, body.Bottom - cut), new(body.Left, body.Top + cut),
        ];
        using (var fill = new SolidBrush(BoardPalette.Blend(neon, Color.Black, 0.72f)))
            g.FillPolygon(fill, shape);
        using (var edge = new Pen(neon, Math.Max(2f, cellSize * 0.1f)))
            g.DrawPolygon(edge, shape);

        // Mắt vuông trắng, con ngươi vuông (nổi giận thì đỏ).
        float eye = size * 0.2f;
        float eyeY = body.Top + size * 0.26f;
        float leftEyeX = body.Left + size * 0.18f;
        float rightEyeX = body.Right - size * 0.18f - eye;
        float pupil = eye * 0.5f;
        using var white = new SolidBrush(Color.White);
        using var pupilBrush = new SolidBrush(boss.IsEnraged ? BoardPalette.BossEnraged : Color.Black);
        foreach (float ex in (float[])[leftEyeX, rightEyeX])
        {
            g.FillRectangle(white, ex, eyeY, eye, eye);
            g.FillRectangle(pupilBrush, ex + (eye - pupil) / 2f, eyeY + eye - pupil, pupil, pupil);
        }

        if (boss.IsEnraged)
        {
            // Lông mày xếch vào giữa.
            using var brow = new Pen(neon, Math.Max(2f, cellSize * 0.1f));
            g.DrawLine(brow, leftEyeX - eye * 0.2f, eyeY - eye * 0.45f, leftEyeX + eye * 1.1f, eyeY - eye * 0.05f);
            g.DrawLine(brow, rightEyeX + eye * 1.2f, eyeY - eye * 0.45f, rightEyeX - eye * 0.1f, eyeY - eye * 0.05f);
        }

        // Hàm răng cưa.
        const int teeth = 4;
        float mouthLeft = body.Left + size * 0.22f;
        float mouthWidth = body.Width - size * 0.44f;
        float mouthTop = body.Top + size * 0.62f;
        float tooth = size * 0.12f;
        var jaw = new PointF[teeth * 2 + 1];
        for (int i = 0; i <= teeth * 2; i++)
            jaw[i] = new PointF(mouthLeft + mouthWidth * i / (teeth * 2), mouthTop + (i % 2 == 1 ? tooth : 0));
        using (var mouth = new Pen(neon, Math.Max(1.5f, cellSize * 0.08f)) { LineJoin = System.Drawing.Drawing2D.LineJoin.Miter })
            g.DrawLines(mouth, jaw);
    }
}