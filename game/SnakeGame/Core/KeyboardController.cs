using System;
using System.Collections.Generic;
using System.Text;

namespace SnakeGame.Core
{

    /// <summary>Điều khiển rắn bằng bàn phím.</summary>
    public  class KeyboardController: IController
    {
        private readonly Queue<Direction> _directions = new();

        public void Enqueue(Direction direction) => _directions.Enqueue(direction);

        public Direction? GetDirection(GameEngine game, Snake snake) =>
            _directions.TryDequeue(out Direction direction) ? direction : null;
    }
}
