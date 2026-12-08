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

    public BoardControl(GameEngine game)
    {
        ArgumentNullException.ThrowIfNull(game);
        _game = game;
        ShowPlannedPath = false;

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
    }

    private void DrawBullets(PaintEventArgs e, float cellSize, float offsetX, float offsetY, BossRule bossRule)
    {
        using var glowBrush = new SolidBrush(Color.FromArgb(75, Color.DeepSkyBlue));
        using var coreBrush = new SolidBrush(Color.Gold);
        using var coreHighlight = new SolidBrush(Color.White);
        using var outlinePen = new Pen(Color.FromArgb(230, 15, 35, 65), Math.Max(2f, cellSize * 0.09f));

        foreach (Bullet bullet in bossRule.Bullets)
        {
            float cx = offsetX + (bullet.Position.X + 0.5f) * cellSize;
            float cy = offsetY + (bullet.Position.Y + 0.5f) * cellSize;

            float radius = cellSize * 0.36f;
            var orb = new RectangleF(cx - radius, cy - radius, radius * 2, radius * 2);
            e.Graphics.FillEllipse(glowBrush,
                cx - cellSize * 0.48f, cy - cellSize * 0.48f,
                cellSize * 0.96f, cellSize * 0.96f);
            e.Graphics.FillEllipse(coreBrush, orb);
            e.Graphics.DrawEllipse(outlinePen, orb);
            e.Graphics.FillEllipse(coreHighlight,
                cx - radius * 0.34f, cy - radius * 0.48f,
                radius * 0.55f, radius * 0.42f);
        }
    }

    /// <summary>
    /// Vẽ Warning và danger cells
    /// </summary>
    /// <remarks> Dùng TickCount làm hiệu ứng nhấp nháy </remarks>
    /// <param name="e"></param>
    /// <param name="cellSize"></param>
    /// <param name="offsetX"></param>
    /// <param name="offsetY"></param>
    /// <param name="bossRule"></param>
    private void DrawBossRuleCells(PaintEventArgs e, float cellSize, float offsetX, float offsetY, BossRule bossRule)
    {
        using var warningBrush = new SolidBrush(Color.FromArgb(110, Color.Red));
        using var dangerBrush = new SolidBrush(Color.FromArgb(175, Color.DarkRed));

        // Hiệu ứng nhấp nháy
        if ((_game.TickCount / 3) % 2 == 0)
            DrawCells(bossRule.WarningCells, warningBrush);

        DrawCells(bossRule.DangerCells, dangerBrush);

        void DrawCells(IEnumerable<SnakeGame.Core.Point> cells, SolidBrush brush)
        {
            foreach (var point in cells)
            {
                e.Graphics.FillRectangle(
                    brush,
                    offsetX + point.X * cellSize,
                    offsetY + point.Y * cellSize,
                    cellSize,
                    cellSize);
            }
        }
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
    /// Bóng ma: snake.HasEffect&lt;GhostEffect&gt;().
    /// </strong>
    /// </remarks>
    private void DrawSnake(PaintEventArgs e, float cellSize, float offsetX, float offsetY, Pen shieldPen, Color[] snakeColors)
    {        
        foreach (Snake snake in _game.Snakes)
        {
            // Màu thân
            Color bodyColor = snakeColors[snake.Id % snakeColors.Length];
            int alpha = 255;

            if (!snake.IsAlive) bodyColor = BoardPalette.Dead;
            if (snake.HasEffect<GhostEffect>())
                alpha = 100;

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

                        using var glow = new SolidBrush(Color.FromArgb(90, Color.DeepSkyBlue));
                        using var gold = new SolidBrush(Color.DarkOrange);
                        using var navy = new SolidBrush(Color.FromArgb(20, 35, 65));
                        using var white = new SolidBrush(Color.White);
                        using var outline = new Pen(Color.LightCyan, Math.Max(1.5f, cellSize * 0.07f));

                        e.Graphics.FillEllipse(glow, token);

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
    /// Vẽ boss (màu tím)
    /// </summary>
    /// <remarks>Sử dụng màu đỏ đậm cho enraged.</remarks>
    /// <param name="e"></param>
    /// <param name="cellSize"></param>
    /// <param name="offsetX"></param>
    /// <param name="offsetY"></param>
    /// <param name="boss"></param>
    private void DrawBoss(PaintEventArgs e, float cellSize, float offsetX, float offsetY, Boss boss)
    {
        float x = offsetX + boss.Position.X * cellSize;
        float y = offsetY + boss.Position.Y * cellSize;
        float inset = cellSize * 0.08f;
        var body = new RectangleF(
            x + inset, y + inset,
            Boss.Size * cellSize - 2 * inset,
            Boss.Size * cellSize - 2 * inset);

        using var fillBrush = new SolidBrush(boss.IsEnraged ? Color.DarkRed : Color.MediumPurple);
        using var outlinePen = new Pen(Color.Gold, Math.Max(2f, cellSize * 0.08f));
        using var whiteBrush = new SolidBrush(Color.White);
        using var pupilBrush = new SolidBrush(Color.Black);

        e.Graphics.FillEllipse(fillBrush, body);
        e.Graphics.DrawEllipse(outlinePen, body);

        float eyeWidth = cellSize * 0.38f;
        float eyeHeight = cellSize * 0.46f;
        float eyeY = y + cellSize * 0.48f;
        float leftEyeX = x + cellSize * 0.38f;
        float rightEyeX = x + cellSize * 1.24f;

        e.Graphics.FillEllipse(whiteBrush, leftEyeX, eyeY, eyeWidth, eyeHeight);
        e.Graphics.FillEllipse(whiteBrush, rightEyeX, eyeY, eyeWidth, eyeHeight);
        e.Graphics.FillEllipse(pupilBrush, leftEyeX + eyeWidth * 0.4f, eyeY + eyeHeight * 0.3f, eyeWidth * 0.35f, eyeHeight * 0.4f);
        e.Graphics.FillEllipse(pupilBrush, rightEyeX + eyeWidth * 0.4f, eyeY + eyeHeight * 0.3f, eyeWidth * 0.35f, eyeHeight * 0.4f);
    }
}