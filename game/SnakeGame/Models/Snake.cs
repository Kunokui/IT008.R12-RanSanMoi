namespace SnakeGame.Models
{
    /// <summary>
    /// Con rắn: danh sách các ô trên lưới, phần tử đầu tiên là đầu rắn.
    /// </summary>
    public class Snake
    {
        private readonly LinkedList<Point> _body = new();
        private Direction _nextDirection;

        public Direction Direction { get; private set; }
        public IEnumerable<Point> Body => _body;
        public Point Head => _body.First!.Value;
        public Point Tail => _body.Last!.Value;
        public int Length => _body.Count;

        public Snake(Point start, int initialLength, Direction direction)
        {
            Direction = direction;
            _nextDirection = direction;

            // Thân rắn kéo dài về phía ngược với hướng di chuyển
            Point offset = direction.ToOffset();
            for (int i = 0; i < initialLength; i++)
            {
                _body.AddLast(new Point(start.X - offset.X * i, start.Y - offset.Y * i));
            }
        }

        /// <summary>
        /// Đổi hướng ở bước di chuyển kế tiếp. Không cho quay đầu 180 độ.
        /// </summary>
        public void ChangeDirection(Direction direction)
        {
            if (!direction.IsOpposite(Direction))
            {
                _nextDirection = direction;
            }
        }

        /// <summary>
        /// Vị trí đầu rắn ở bước kế tiếp (chưa di chuyển).
        /// </summary>
        public Point GetNextHead()
        {
            Point offset = _nextDirection.ToOffset();
            return new Point(Head.X + offset.X, Head.Y + offset.Y);
        }

        /// <summary>
        /// Di chuyển rắn một ô. Nếu grow = true thì giữ lại đuôi (rắn dài thêm).
        /// </summary>
        public void Move(bool grow)
        {
            Point newHead = GetNextHead();
            Direction = _nextDirection;
            _body.AddFirst(newHead);
            if (!grow)
            {
                _body.RemoveLast();
            }
        }

        public bool Contains(Point cell) => _body.Contains(cell);
    }
}
