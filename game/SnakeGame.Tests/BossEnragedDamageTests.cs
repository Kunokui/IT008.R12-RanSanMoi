using SnakeGame.Core;
using SnakeGame.Core.Bosses;
using SnakeGame.Core.Foods;

namespace SnakeGame.Tests;

// Boss nổi giận chỉ nhận nửa sát thương từ đạn; phần lẻ cộng dồn cho viên sau (máu là số nguyên).
public class BossEnragedDamageTests
{
    // Bàn 10 × 10, boss đứng yên ở (4, 4) – (5, 5), máu 10. Rắn dài 1 đốt ở (0, 0) đi xuống theo cột 0, không đụng boss.
    private static (GameEngine Game, BossRule Rule, Snake Snake) Create()
    {
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MaxHealth = 10, MoveSeconds = 0 };
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(0, Direction.Down, null, new Point(0, 0));
        game.Start();
        Assert.Equal(new Point(4, 4), rule.Boss!.Position);
        return (game, rule, snake);
    }

    // Đặt mồi đạn ngay trước đầu rắn, tick cho tới khi viên đạn bay trúng boss; mồi đạn mới dời ra góc.
    private static void ShootOnce(GameEngine game, BossRule rule, Snake snake)
    {
        var food = Assert.Single(game.Foods, f => f.Type == FoodType.Bullet);
        food.Position = snake.Head.Move(snake.Direction);
        game.Tick();
        Assert.Single(rule.Bullets);
        Assert.Single(game.Foods, f => f.Type == FoodType.Bullet).Position = new Point(9, 9);
        for (int i = 0; i < 10 && rule.Bullets.Count > 0; i++)
        {
            game.Tick();
        }

        Assert.Empty(rule.Bullets);
    }

    [Fact]
    public void ChuaNoiGian_MoiVienTruDuMotMau()
    {
        var (game, rule, snake) = Create();

        ShootOnce(game, rule, snake);

        Assert.Equal(9, rule.Boss!.Health);
    }

    [Fact]
    public void NoiGian_HaiVienMoiMatMotMau_VienDauVanBaoTrung()
    {
        var (game, rule, snake) = Create();
        rule.DamageBoss(game, 6); // Còn 4/10: dưới một nửa, nổi giận.
        Assert.True(rule.Boss!.IsEnraged);
        var hits = new List<BossDamagedEventArgs>();
        rule.BossDamaged += (_, e) => hits.Add(e);

        ShootOnce(game, rule, snake);

        Assert.Equal(4, rule.Boss.Health);
        Assert.Equal(0, Assert.Single(hits).Damage); // Chưa trừ máu nhưng vẫn báo trúng (để có tiếng).

        ShootOnce(game, rule, snake);

        Assert.Equal(3, rule.Boss.Health);
        Assert.Equal(1, hits[1].Damage);
    }

    [Fact]
    public void NoiGian_DanManh_ChiaDoi()
    {
        // Đạn 2 sát thương (rắn dài) lúc boss nổi giận: mỗi viên trừ đúng 1 máu.
        var rule = new BossRule(Array.Empty<IBossAttack>()) { MaxHealth = 10, MoveSeconds = 0, BulletDamage = 2, LengthPerDamage = 0 };
        var settings = new GameSettings { Width = 10, Height = 10, FoodCount = 0, Interval = 100 };
        settings.Rules.Add(rule);
        var game = new GameEngine(settings, new Random(1));
        var snake = game.AddSnake(0, Direction.Down, null, new Point(0, 0));
        game.Start();
        rule.DamageBoss(game, 6);

        ShootOnce(game, rule, snake);
        Assert.Equal(3, rule.Boss!.Health);
        ShootOnce(game, rule, snake);
        Assert.Equal(2, rule.Boss.Health);
    }
}
