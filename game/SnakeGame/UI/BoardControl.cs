using SnakeGame.Core;
using SnakeGame.Core.Foods;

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

        // Tính kích thước ô từ kích thước control hiện tại
        float cellWidth = (float)ClientSize.Width / grid.Width;
        float cellHeight = (float)ClientSize.Height / grid.Height;

        // Các brush và pen dùng để vẽ rắn, mồi và lưới.
        using var gridPen = new Pen(Color.FromArgb(60, 255, 255, 255));
        using var bodyBrush = new SolidBrush(Color.ForestGreen);
        using var headBrush = new SolidBrush(Color.LimeGreen);
        using var foodBrush = new SolidBrush(Color.OrangeRed);


        // Vẽ sau che vẽ trước.
        // Vẽ mồi trước.
        foreach (Food food in _game.Foods)
        {
            // Vẽ nhỏ hơn xíu cho dễ nhìn :>>
            float insetX = cellWidth * 0.2f;
            float insetY = cellHeight * 0.2f;

            e.Graphics.FillEllipse(
                foodBrush,
                food.Position.X * cellWidth + insetX,
                food.Position.Y * cellHeight + insetY,
                cellWidth - 2 * insetX,
                cellHeight - 2 * insetY);
        }

        // Vẽ rắn  
        foreach (Snake snake in _game.Snakes)
        {
            for (int i = 0; i < snake.Body.Count; i++)
            {
                SnakeGame.Core.Point point = snake.Body[i];
                var cell = new RectangleF(
                    point.X * cellWidth,
                    point.Y * cellHeight,
                    cellWidth,
                    cellHeight);

                // Đầu rắn 
                e.Graphics.FillRectangle(i == 0 ? headBrush : bodyBrush, cell);
            }
        }

        // Vẽ các đường dọc và ngang
        for (int x = 0; x <= grid.Width; x++)
        {
            float pixelX = x * cellWidth;
            e.Graphics.DrawLine(gridPen, pixelX, 0, pixelX, ClientSize.Height);
        }

        for (int y = 0; y <= grid.Height; y++)
        {
            float pixelY = y * cellHeight;
            e.Graphics.DrawLine(gridPen, 0, pixelY, ClientSize.Width, pixelY);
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

            e.Graphics.DrawString("TẠM DỪNG", Font, pauseBrush, ClientRectangle, format);
        }
    }
}