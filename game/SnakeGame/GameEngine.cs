using SnakeGame.Models;

namespace SnakeGame
{
    public enum GameState
    {
        Ready,
        Running,
        Paused,
        GameOver
    }

    /// <summary>
    /// Xử lý luật chơi: di chuyển rắn, ăn mồi, va chạm, tính điểm.
    /// Không phụ thuộc vào giao diện để dễ mở rộng và kiểm thử.
    /// </summary>
    public class GameEngine
    {
        private const int InitialLength = 3;
        private const int PointsPerFood = 10;

        private readonly Random _random = new();

        public int Columns { get; }
        public int Rows { get; }
        public Snake Snake { get; private set; } = null!;
        public Point Food { get; private set; }
        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public GameState State { get; private set; }

        /// <summary>
        /// Phát sinh khi rắn ăn được mồi (dùng để tăng tốc, phát âm thanh...).
        /// </summary>
        public event EventHandler? FoodEaten;

        public GameEngine(int columns, int rows)
        {
            Columns = columns;
            Rows = rows;
            Reset();
        }

        public void Reset()
        {
            Snake = new Snake(new Point(Columns / 2, Rows / 2), InitialLength, Direction.Right);
            Score = 0;
            SpawnFood();
            State = GameState.Ready;
        }

        public void Start()
        {
            if (State == GameState.Ready || State == GameState.Paused)
            {
                State = GameState.Running;
            }
        }

        public void TogglePause()
        {
            if (State == GameState.Running)
            {
                State = GameState.Paused;
            }
            else if (State == GameState.Paused)
            {
                State = GameState.Running;
            }
        }

        public void ChangeDirection(Direction direction)
        {
            if (State == GameState.Ready)
            {
                Start();
            }
            if (State == GameState.Running)
            {
                Snake.ChangeDirection(direction);
            }
        }

        /// <summary>
        /// Cập nhật trò chơi một bước (gọi mỗi tick của Timer).
        /// </summary>
        public void Update()
        {
            if (State != GameState.Running)
            {
                return;
            }

            Point next = Snake.GetNextHead();
            bool willEat = next == Food;

            // Đâm tường
            if (next.X < 0 || next.X >= Columns || next.Y < 0 || next.Y >= Rows)
            {
                EndGame();
                return;
            }

            // Cắn vào thân (ô đuôi sẽ được giải phóng nếu rắn không dài thêm)
            if (Snake.Contains(next) && (willEat || next != Snake.Tail))
            {
                EndGame();
                return;
            }

            Snake.Move(willEat);

            if (willEat)
            {
                Score += PointsPerFood;
                SpawnFood();
                FoodEaten?.Invoke(this, EventArgs.Empty);
            }
        }

        private void EndGame()
        {
            State = GameState.GameOver;
            if (Score > HighScore)
            {
                HighScore = Score;
            }
        }

        private void SpawnFood()
        {
            var freeCells = new List<Point>();
            for (int x = 0; x < Columns; x++)
            {
                for (int y = 0; y < Rows; y++)
                {
                    var cell = new Point(x, y);
                    if (!Snake.Contains(cell))
                    {
                        freeCells.Add(cell);
                    }
                }
            }

            if (freeCells.Count == 0)
            {
                // Rắn đã lấp kín bản đồ
                EndGame();
                return;
            }

            Food = freeCells[_random.Next(freeCells.Count)];
        }
    }
}
