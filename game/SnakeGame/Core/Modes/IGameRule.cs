using SnakeGame.Core.Foods;

namespace SnakeGame.Core.Modes;

/// <summary>
/// Một chế độ chơi, cắm vào các "điểm móc" của <see cref="GameEngine"/>. Engine gọi các rule theo thứ tự
/// trong <see cref="GameEngine.Rules"/>. Chỉ cần viết lại hàm nào rule dùng tới, các hàm khác đã có sẵn bản rỗng.
/// </summary>
public interface IGameRule
{
    string Ten { get; }

    /// <summary>Gọi một lần trước tick đầu tiên.</summary>
    void OnStart(GameEngine game) { }

    /// <summary>Gọi cuối mỗi tick, sau khi rắn đã di chuyển và ăn mồi.</summary>
    void OnTick(GameEngine game) { }

    void OnFoodEaten(GameEngine game, Snake snake, Food food) { }

    /// <summary>
    /// Trả về <c>true</c> nếu rule đã tự xử lý va chạm (ví dụ: đi xuyên tường thì sửa <see cref="Snake.NextHead"/>,
    /// hoặc tự gọi <see cref="GameEngine.KillSnake"/>); các rule sau không được gọi nữa.
    /// Nếu không rule nào nhận xử lý thì rắn chết.
    /// </summary>
    bool OnCollision(GameEngine game, Snake snake, Collision collision) => false;
}
