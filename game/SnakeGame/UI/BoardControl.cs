using SnakeGame.Core;
using SnakeGame.Core.Foods;
using SnakeGame.Core.Modes;

namespace SnakeGame.UI;

/// <summary>
/// Vẽ bàn chơi, rắn và mồi. Bonus: Có tính lại kích thước ô theo control thay vì pixel.
/// </summary>
public sealed class BoardControl : Panel
{
    private readonly GameEngine _game;

    public BoardControl(GameEngine game)
    {
        ArgumentNullException.ThrowIfNull(game);
        _game = game;

        // Bật để không bị nhấp nháy
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.FromArgb(24, 24, 24);
        Dock = DockStyle.Fill;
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
        using var gridPen = new Pen(Color.FromArgb(60, 255, 255, 255));
        using var shieldPen = new Pen(Color.Cyan, Math.Max(2f, cellSize * 0.1f));
        using var headBrush = new SolidBrush(Color.LimeGreen);
        using var normalFoodBrush = new SolidBrush(Color.OrangeRed);
        using var poisonFoodBrush = new SolidBrush(Color.DarkGreen);
        using var wallBrush = new SolidBrush(Color.DimGray);

        //Màu của cổng. Hiện tại là 4 màu.
        Color[] portalColors = [Color.DeepSkyBlue, Color.MediumPurple, Color.HotPink, Color.Gold];

        //Màu của rắn. Hiện tại là 4 màu.
        Color[] snakeColors =[Color.SeaGreen, Color.Coral, Color.Teal, Color.SandyBrown];

        // Vẽ sau che vẽ trước.
        // Vẽ tường trước.
        foreach (var point in _game.Walls)
        {
            float inset = cellSize * 0.08f;
            e.Graphics.FillRectangle(wallBrush,
                offsetX + point.X * cellSize + inset,
                offsetY + point.Y * cellSize + inset,
                cellSize - 2 * inset,
                cellSize - 2 * inset);
        }

        /// <summary>
        /// Vẽ mồi.
        /// </summary>
        /// <remarks>
        /// Mồi độc: darkgreen + lightgreen X
        /// Mồi cổng: 4 loại + viền trắng\
        /// Mồi thường: orangeRed
        /// </remarks>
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

            switch (food.Type)
            {
                // Mồi độc: màu xanh đậm thêm dấu X màu xanh nhạt
                case FoodType.Poison:
                    using (var pen = new Pen(Color.LightGreen, Math.Max(1f, cellSize * 0.08f)))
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
                // Mồi thường
                default: 
                    using (var brush = new SolidBrush(Color.OrangeRed))
                        e.Graphics.FillEllipse(brush, rect);
                    break;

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
        /// 
        foreach (Snake snake in _game.Snakes)
        {
            Color color = snakeColors[snake.Id % snakeColors.Length];
            int alpha = 255;

            if (!snake.IsAlive) color = Color.Gray;
            if (snake.HasEffect<GhostEffect>())
                alpha = 100;

            bool hasShield = snake.HasEffect<ShieldEffect>();

            using var bodyBrush = new SolidBrush(Color.FromArgb(alpha, color));

            for (int i = 0; i < snake.Body.Count; i++)
            {
                SnakeGame.Core.Point point = snake.Body[i];
                var cell = new RectangleF(
                    offsetX + point.X * cellSize,
                    offsetY + point.Y * cellSize,
                    cellSize,
                    cellSize);

                // Đầu rắn và thân rắn.
                e.Graphics.FillRectangle(i == 0 ? headBrush : bodyBrush, cell);

                if (hasShield)
                    e.Graphics.DrawRectangle(shieldPen, cell);
            }
        }

        // Vẽ các đường dọc và ngang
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


        // Vẽ chữ "TẠM DỪNG" nếu Game Pause
        if (_game.State == GameState.Paused)
        {

            using var pauseBrush = new SolidBrush(Color.White);
            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
            };
            using var pauseFont = new Font(Font.FontFamily, 24, FontStyle.Bold);

            e.Graphics.DrawString("TẠM DỪNG", pauseFont, pauseBrush, ClientRectangle, format);
        }
    }
}