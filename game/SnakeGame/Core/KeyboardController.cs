using System;
using System.Collections.Generic;
using System.Text;

namespace SnakeGame.Core
{

    /// <summary>Điều khiển rắn bằng bàn phím.</summary>
    public  class KeyboardController: IController
    {
        private readonly Queue<Direction> _directions = new();

        public void Enqueue(Direction direction)
        {
            // Nếu hướng mới giống hướng cuối cùng thì không thêm vào.
            if (_directions.Count > 0)
            {
                var lastDirection = _directions.Peek();
                if (direction == lastDirection)
                {
                    return;
                }
            }
            _directions.Enqueue(direction);

            // Giới hạn số lượng trong hàng đợi 
            if (_directions.Count > 3)
            {
                _directions.Dequeue();
            }
        }

        public Direction? GetDirection(GameEngine game, Snake snake) =>
            _directions.TryDequeue(out Direction direction) ? direction : null;
    }
}
