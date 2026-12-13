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
    /// Ô <paramref name="point"/> có phải vật cản do rule này đặt không (ví dụ ô của boss). Đầu rắn đi vào ô đó thì
    /// engine báo va chạm <see cref="CollisionType.RuleObstacle"/>; mồi và tường mới không sinh vào ô đó.
    /// </summary>
    bool IsObstacle(GameEngine game, Point point) => false;

    /// <summary>
    /// Ván chơi chung: mọi rắn cùng một phe (ví dụ cùng đánh boss). Có rule nào bật thì ván nhiều rắn
    /// <b>không</b> hết khi chỉ còn một con sống; ván hết khi mọi rắn chết, khi mọi người chơi (không tính bot) đều chết,
    /// hoặc khi rule tự gọi <see cref="GameEngine.EndGame"/> (hạ được boss).
    /// </summary>
    bool IsCooperative => false;

    /// <summary>
    /// Đầu rắn sắp ra ngoài bàn tại ô <paramref name="outside"/>. Rule cho đi xuyên cạnh (Không viền, Thư giãn) trả về
    /// ô tương ứng trong bàn; khi đó đi qua mép <b>không phải va chạm</b>: engine không hỏi hiệu ứng (khiên không bị
    /// vỡ) và không gọi <see cref="OnCollision"/>. Rule trả về chính ô ngoài bàn (như Cổ điển) thì cạnh là tường và
    /// các rule sau không được hỏi nữa. Mặc định <c>null</c>: để rule sau quyết định; không ai quyết thì là va chạm tường.
    /// </summary>
    Point? WrapEdge(GameEngine game, Point outside) => null;

    /// <summary>
    /// Trả về <c>true</c> nếu rule đã tự xử lý va chạm (ví dụ: đi xuyên tường thì sửa <see cref="Snake.NextHead"/>,
    /// hoặc tự gọi <see cref="GameEngine.KillSnake"/>); các rule sau không được gọi nữa.
    /// Nếu không rule nào nhận xử lý thì rắn chết.
    /// </summary>
    bool OnCollision(GameEngine game, Snake snake, Collision collision) => false;
}
