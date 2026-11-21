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

        // Các brush và pen dùng để vẽ rắn, mồi và lưới.
        using var gridPen = new Pen(Color.FromArgb(60, 255, 255, 255));
        using var bodyBrush = new SolidBrush(Color.ForestGreen);
        using var headBrush = new SolidBrush(Color.LimeGreen);
        using var foodBrush = new SolidBrush(Color.OrangeRed);
        using var wallBrush = new SolidBrush(Color.DimGray);

        //Màu của cổng.
        Color[] portalColors = [Color.DeepSkyBlue, Color.MediumPurple, Color.HotPink, Color.Gold];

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

        // Vẽ mồi trước.
        foreach (Food food in _game.Foods)
        {
            // Vẽ nhỏ hơn xíu cho dễ nhìn :>>
            float insetX = cellSize * 0.2f;
            float insetY = cellSize * 0.2f;

            e.Graphics.FillEllipse(
                foodBrush,
                offsetX + food.Position.X * cellSize + insetX,
                offsetY + food.Position.Y * cellSize + insetY,
                cellSize - 2 * insetX,
                cellSize - 2 * insetY);
        }

        // Vẽ rắn  
        foreach (Snake snake in _game.Snakes)
        {
            for (int i = 0; i < snake.Body.Count; i++)
            {
                SnakeGame.Core.Point point = snake.Body[i];
                var cell = new RectangleF(
                    offsetX + point.X * cellSize,
                    offsetY + point.Y * cellSize,
                    cellSize,
                    cellSize);

                // Đầu rắn 
                e.Graphics.FillRectangle(i == 0 ? headBrush : bodyBrush, cell);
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