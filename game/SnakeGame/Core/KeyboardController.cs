
namespace SnakeGame.Core
{

    /// <summary>Điều khiển rắn bằng bàn phím.</summary>
    public  class KeyboardController: IController
    {
        private readonly Queue<Direction> _directions = new();

        public void Enqueue(Direction direction)
        {

            // Giới hạn số lượng trong hàng đợi 
            if (_directions.Count >= 3)
            {
                return;
            }

            // Nếu hướng mới giống hướng cuối cùng thì không thêm vào.
            if (_directions.Count > 0)
            {
                if (direction == _directions.Last())
                {
                    return;
                }
            }
            _directions.Enqueue(direction);

        }

        public Direction? GetDirection(GameEngine game, Snake snake) =>
            _directions.TryDequeue(out Direction direction) ? direction : null;
    }
}
