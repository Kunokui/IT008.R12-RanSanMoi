"""Vẽ các sơ đồ cho cuốn báo cáo (PNG, 200 dpi) vào docs/bao-cao/hinh."""
import sys
import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, FancyArrowPatch, Rectangle

OUT = sys.argv[1]
plt.rcParams["font.family"] = "Segoe UI"
plt.rcParams["font.size"] = 10

C = {  # màu từng tầng
    "ui": ("#e8f0fb", "#3b6fb6"), "ai": ("#fdf0e2", "#c77a1c"), "net": ("#f3e8fa", "#8a4cb3"),
    "core": ("#e6f4ea", "#2f8a4c"), "grey": ("#f2f2f2", "#666666"), "red": ("#fde8e8", "#c0392b"),
}


def new(w, h):
    fig, ax = plt.subplots(figsize=(w, h))
    ax.set_xlim(0, w * 10); ax.set_ylim(0, h * 10); ax.axis("off")
    return fig, ax


def box(ax, x, y, w, h, text, kind="grey", size=9.5, bold_first=True, align="center", r=0.8):
    fc, ec = C[kind]
    ax.add_patch(FancyBboxPatch((x, y), w, h, boxstyle=f"round,pad=0,rounding_size={r}", fc=fc, ec=ec, lw=1.3))
    lines = text.split("\n")
    sizes = [size if (i == 0 or not bold_first) else size - 1.2 for i in range(len(lines))]
    gaps = [sz * 1.42 / 7.2 for sz in sizes]  # 1 đơn vị = 0,1 inch = 7,2 pt
    total = sum(gaps)
    yy = y + h / 2 + total / 2
    for i, (ln, sz, g) in enumerate(zip(lines, sizes, gaps)):
        yy -= g / 2
        ax.text(x + w / 2, yy, ln, ha="center", va="center", fontsize=sz,
                weight="bold" if (bold_first and i == 0) else "normal", color="#222" if i == 0 else "#333")
        yy -= g / 2
    return (x, y, w, h)


def arrow(ax, p, q, text=None, style="-|>", ls="-", color="#444", tx=0, ty=0, size=8.5, rad=0.0, lw=1.3):
    a = FancyArrowPatch(p, q, arrowstyle=style, mutation_scale=13, color=color, lw=lw, linestyle=ls,
                        connectionstyle=f"arc3,rad={rad}", shrinkA=2, shrinkB=2)
    ax.add_patch(a)
    if text:
        ax.text((p[0] + q[0]) / 2 + tx, (p[1] + q[1]) / 2 + ty, text, fontsize=size, color=color, ha="center",
                va="center", bbox=dict(fc="white", ec="none", pad=1.0))


def band(ax, x, y, w, h, title, kind):
    fc, ec = C[kind]
    ax.add_patch(Rectangle((x, y), w, h, fc=fc, ec=ec, lw=1.6, ls="--", alpha=0.55))
    ax.text(x + 0.8, y + h - 1.2, title, fontsize=10.5, weight="bold", color=ec, va="top")


def save(fig, name):
    fig.savefig(f"{OUT}/{name}.png", dpi=200, bbox_inches="tight", pad_inches=0.08, facecolor="white")
    plt.close(fig)


# ---------------------------------------------------------------- 1. Kiến trúc tầng
def kien_truc():
    fig, ax = new(10, 7.6)
    band(ax, 1, 51, 98, 24, "UI – WinForms: vẽ, nhận phím, ghép các phần", "ui")
    band(ax, 1, 30, 45, 19, "AI – chỉ dùng Core", "ai")
    band(ax, 54, 30, 45, 19, "Network – chỉ dùng Core", "net")
    band(ax, 1, 1, 98, 27, "Core – không tham chiếu WinForms", "core")
    box(ax, 3, 60, 16, 9, "MainMenuForm\nsố người, bot, mức", "ui", size=9)
    box(ax, 22, 60, 17, 9, "ModeSelectForm\ntrộn chế độ, cỡ bàn", "ui", size=9)
    box(ax, 42, 60, 18, 9, "GameForm\nTimer, ProcessCmdKey", "ui", size=9)
    box(ax, 63, 60, 16, 9, "BoardControl\nGDI+, DoubleBuffered", "ui", size=9)
    box(ax, 82, 60, 15, 9, "GameOverForm\nHighScore (JSON)", "ui", size=9)
    box(ax, 63, 53, 34, 4.6, "LanLobbyForm → LanGameForm (vẽ bằng BoardControl)", "ui", size=7.8, bold_first=False)
    arrow(ax, (19, 64.5), (22, 64.5)); arrow(ax, (39, 64.5), (42, 64.5)); arrow(ax, (60, 64.5), (63, 64.5))
    ax.text(40.5, 70.6, "GameSettings", fontsize=8, color="#2f6db3", ha="center")
    arrow(ax, (56, 69), (89, 69), rad=-0.25, color="#444")
    box(ax, 4, 34, 17, 9, "AiController\n: IController", "ai")
    box(ax, 25, 34, 19, 9, "IBotStrategy\nGreedy, BFS, Hamilton", "ai", size=9)
    arrow(ax, (21, 38.5), (25, 38.5))
    box(ax, 56, 33, 20, 11, "LanHost/ClientSession\nPing, SnapshotBuffer,\nNetworkController", "net", size=9)
    box(ax, 79, 34, 18, 9, "LineConnection\nTCP, luồng nền + lock", "net", size=9)
    arrow(ax, (76, 38.5), (79, 38.5))
    arrow(ax, (72, 53), (66, 44), color="#8a4cb3")
    box(ax, 3, 14, 15, 8, "IController\nKeyboardController", "core", size=9)
    box(ax, 20, 14, 15, 8, "IGameRule\n7 chế độ", "core", size=9)
    box(ax, 3, 3, 15, 7, "GameSettings", "core", size=8.8, bold_first=False)
    box(ax, 20, 3, 15, 7, "ModeCatalog\nthứ tự, xung đột", "core", size=8.8)
    box(ax, 38, 6, 24, 15, "GameEngine\nTick(), va chạm\nevent ScoreChanged, FoodEaten,\nSnakeDied, GameOver", "core", size=9.5)
    box(ax, 65, 14, 15, 8, "Foods\nIFoodEffect, TimedEffect", "core", size=9)
    box(ax, 65, 3, 15, 7, "BossRule : IGameRule", "core", size=8.5, bold_first=False)
    box(ax, 83, 14, 14, 8, "GameSnapshot\nJSON", "core", size=9)
    arrow(ax, (38, 18), (35, 18)); arrow(ax, (62, 18), (65, 18)); arrow(ax, (27.5, 10), (27.5, 14), "tạo", tx=2.4, size=7.5)
    arrow(ax, (38, 11), (12, 14), color="#444")
    arrow(ax, (60, 21), (90, 22), rad=-0.3, color="#444")
    arrow(ax, (49, 60), (49, 21), color="#2f6db3", lw=1.6)
    arrow(ax, (52, 21), (52, 60), color="#2f8a4c", ls="--", lw=1.6)
    ax.text(50.5, 40, "Tick() ↓\nevent ↑", fontsize=8.8, ha="center", va="center", color="#222",
            bbox=dict(fc="white", ec="#999", pad=2.0))
    arrow(ax, (12.5, 34), (11, 22), "cài", ls="--", color="#c77a1c", tx=2, size=8)
    arrow(ax, (66, 33), (88, 22), "gửi / áp snapshot", color="#8a4cb3", tx=2, ty=1, size=8)
    save(fig, "h-kien-truc")


# ---------------------------------------------------------------- 2. Luồng một tick
def luong_tick():
    fig, ax = new(10, 3.6)
    steps = [
        ("Timer.Tick", "GameForm gọi\nengine.Tick()", "ui"),
        ("1. Hỏi IController", "tính ô đầu mới,\nbỏ lệnh quay 180°", "core"),
        ("2. Ra ngoài bàn?", "WrapEdge, rồi hỏi\nhiệu ứng → rule", "core"),
        ("2b–2c. Tường, boss", "tường trong bàn,\nIsObstacle", "core"),
        ("3. Ai sắp ăn mồi?", "rắn ăn thì đuôi\nđứng yên tick này", "core"),
        ("4. TÌM hết va chạm", "so với thân sau khi đi\nrồi mới XỬ LÝ", "red"),
        ("5–6. Di chuyển, ăn", "hiệu ứng mồi,\nOnFoodEaten", "core"),
        ("7. Bù mồi, OnTick", "kiểm tra hết ván,\nphát event", "core"),
        ("Invalidate()", "OnPaint vẽ lại\nbàn chơi", "ui"),
    ]
    w, h, gap = 16.6, 11, 3.4
    pos = []
    for i, (t, d, k) in enumerate(steps):
        row, col = divmod(i, 5)
        x = 1 + col * (w + gap) if row == 0 else 1 + (4 - col) * (w + gap) - (w + gap) / 2
        y = 22 if row == 0 else 3
        box(ax, x, y, w, h, f"{t}\n{d}", k, size=9)
        pos.append((x, y))
    for i in range(len(pos) - 1):
        (x1, y1), (x2, y2) = pos[i], pos[i + 1]
        if y1 == y2:
            if x2 > x1: arrow(ax, (x1 + w, y1 + h / 2), (x2, y2 + h / 2))
            else: arrow(ax, (x1, y1 + h / 2), (x2 + w, y2 + h / 2))
        else:
            arrow(ax, (x1 + w / 2, y1), (x2 + w / 2 + 3, y2 + h), rad=-0.2)
    save(fig, "h-luong-tick")


# ---------------------------------------------------------------- 3. Sơ đồ lớp
def uml(ax, x, y, w, name, members, stereo=None, kind="core"):
    fc, ec = C[kind]
    lh = 2.45
    h = 3.4 + (1.9 if stereo else 0) + lh * len(members) + 0.8
    ax.add_patch(Rectangle((x, y - h), w, h, fc=fc, ec=ec, lw=1.3))
    top = y - 0.6
    if stereo:
        ax.text(x + w / 2, top - 0.7, f"«{stereo}»", ha="center", va="center", fontsize=7.8, style="italic", color="#555")
        top -= 1.9
    ax.text(x + w / 2, top - 1.1, name, ha="center", va="center", fontsize=9.5, weight="bold")
    yl = top - 2.6
    ax.plot([x, x + w], [yl, yl], color=ec, lw=1)
    for i, m in enumerate(members):
        ax.text(x + 0.8, yl - 1.4 - i * lh, m, ha="left", va="center", fontsize=7.9, family="Consolas")
    return (x, y - h, w, h)


def so_do_lop():
    fig, ax = new(10, 9.6)
    T = 95
    snake = uml(ax, 3, T, 24, "Snake", ["+Id, Body, Direction", "+Effects : List<TimedEffect>", "+Controller",
                                        "+IsAlive"])
    eng = uml(ax, 33, T, 30, "GameEngine", ["+Snakes, Foods, Walls", "+Rules : List<IGameRule>", "+State, Interval",
                                            "+Tick()", "+CreateSnapshot() / ApplySnapshot()",
                                            "+event ScoreChanged, FoodEaten,", "   SnakeDied, GameOver"])
    rule = uml(ax, 69, T, 29, "IGameRule", ["+OnStart / OnTick(game)", "+OnFoodEaten(game, snake, food)",
                                            "+OnCollision(...) : bool", "+IsObstacle(game, p) : bool",
                                            "+IsCooperative : bool", "+WrapEdge(game, p) : Point?"], "interface")
    rb = rule[1]
    for i, r in enumerate(["Classic", "Borderless", "Relax", "Portal", "WallGrow", "Poison", "BossRule"]):
        x = 69 + (i % 4) * 7.4; y = rb - 9 - (i // 4) * 5.4
        box(ax, x, y, 6.9, 4.3, r, "core", size=7.2, bold_first=False)
        if i < 4: arrow(ax, (x + 3.45, y + 4.3), (x + 3.45, rb), ls="--")
    ax.text(83.5, rb - 15.8, "7 chế độ cài IGameRule", fontsize=7.6, color="#2f8a4c", ha="center")
    R2 = 52
    ctrl = uml(ax, 3, R2, 24, "IController", ["+GetDirection(game, snake)"], "interface")
    eff = uml(ax, 33, R2, 30, "TimedEffect", ["+RemainingTicks", "+SpeedMultiplier, ScoreMultiplier",
                                              "+Freezes", "+OnCollision(...) : bool"], "abstract")
    food = uml(ax, 69, R2, 13, "Food", ["+Type, Position"])
    fe = uml(ax, 85, R2, 13, "IFoodEffect", ["+Apply(...)"], "interface")
    for i, (n, k) in enumerate([("Keyboard", "core"), ("Network", "net"), ("AiController", "ai")]):
        x = 3 + i * 8.1
        box(ax, x, ctrl[1] - 9, 7.6, 4.4, n, k, size=7.2, bold_first=False)
        arrow(ax, (x + 3.8, ctrl[1] - 4.6), (x + 3.8, ctrl[1]), ls="--")
    for i, e in enumerate(["Lightning", "Ice", "Shield", "Ghost", "Invincible"]):
        x = 33 + i * 6.1
        box(ax, x, eff[1] - 9, 5.7, 4.4, e, "core", size=6.9, bold_first=False)
        arrow(ax, (x + 2.85, eff[1] - 4.6), (x + 2.85, eff[1]))
    ax.text(48, eff[1] - 11.5, "Hiệu ứng có thời hạn kế thừa TimedEffect", fontsize=7.6, color="#2f8a4c", ha="center")
    for x, n in ((69, "GrantEffect"), (85, "IceFoodEffect")):
        box(ax, x, fe[1] - 10, 13, 4.6, n, "core", size=7.8, bold_first=False)
        arrow(ax, (x + 6.5, fe[1] - 5.4), (91.5, fe[1]), ls="--")
    bot = uml(ax, 3, 26, 24, "IBotStrategy", ["+ChooseDirection(...)", "+PlannedPath"], "interface", "ai")
    for i, n in enumerate(["GreedyBot", "BfsBot", "HamiltonBot"]):
        x = 36 + i * 10
        box(ax, x, 15, 9, 4.6, n, "ai", size=7.8, bold_first=False)
    arrow(ax, (36, 17.3), (27, 17.3), ls="--")
    ax.text(51, 21.5, "ba mức AI cài IBotStrategy", fontsize=7.6, color="#c77a1c", ha="center")
    arrow(ax, (3 + 2 * 8.1 + 3.8, ctrl[1] - 9), (21, 26), "dùng", tx=2.6, size=7.8)
    arrow(ax, (33, 88), (27, 88), "1..4", ty=1.6, size=8)
    arrow(ax, (63, 88), (69, 88), "*", ty=1.6, size=8)
    arrow(ax, (12, snake[1]), (12, R2), "Controller", tx=-0.2, size=7.8)
    arrow(ax, (24, snake[1]), (40, R2), "Effects *", rad=0.12, tx=2, size=7.8)
    arrow(ax, (61, eng[1]), (71, R2), "Foods *", tx=-3.5, size=7.8)
    arrow(ax, (82, R2 - 3.5), (85, R2 - 3.5))
    ax.text(50, 5.5, "Mũi tên liền: kết hợp hoặc kế thừa; mũi tên đứt: cài đặt interface", fontsize=8, color="#555",
            ha="center")
    save(fig, "h-so-do-lop")


# ---------------------------------------------------------------- 4. Ca va chạm
def grid_panel(ax, ox, oy, cols, rows, cell, cells, arrows_, title, verdict, ok):
    for c in range(cols):
        for r in range(rows):
            ax.add_patch(Rectangle((ox + c * cell, oy + r * cell), cell, cell, fc="#fafafa", ec="#cfcfcf", lw=0.8))
    for (c, r, col, label) in cells:
        ax.add_patch(Rectangle((ox + c * cell + 0.25, oy + r * cell + 0.25), cell - 0.5, cell - 0.5, fc=col, ec="none"))
        if label:
            ax.text(ox + (c + 0.5) * cell, oy + (r + 0.5) * cell, label, ha="center", va="center", fontsize=8,
                    color="white", weight="bold")
    for (c1, r1, c2, r2, col) in arrows_:
        arrow(ax, (ox + (c1 + 0.5) * cell, oy + (r1 + 0.5) * cell), (ox + (c2 + 0.5) * cell, oy + (r2 + 0.5) * cell),
              color=col, lw=2.2)
    ax.text(ox + cols * cell / 2, oy + rows * cell + 2.4, title, ha="center", fontsize=9.5, weight="bold")
    ax.text(ox + cols * cell / 2, oy - 2.6, verdict, ha="center", fontsize=9.5, weight="bold",
            color="#2f8a4c" if ok else "#c0392b")


def va_cham():
    fig, ax = new(10, 3.5)
    g, b, o = "#2e9e5b", "#2f6db3", "#d35400"
    # a) vào ô đuôi
    cells = [(1, 1, g, "Đ"), (2, 1, g, ""), (2, 2, g, ""), (1, 2, g, "đuôi")]
    grid_panel(ax, 2, 6, 4, 4, 5, cells, [(1, 1, 1, 2, "#111")], "a) Đầu đi vào ô đuôi", "Sống: đuôi dời đi cùng tick", True)
    # b) đổi chỗ đầu
    cells = [(0, 1, g, ""), (1, 1, g, "A"), (2, 1, b, "B"), (3, 1, b, "")]
    grid_panel(ax, 36, 6, 4, 4, 5, cells, [(1, 1.15, 2, 1.15, g), (2, 0.85, 1, 0.85, b)], "b) Hai đầu đổi chỗ",
               "Cả hai chết (A.Next = B.Head và ngược lại)", False)
    # c) cùng một ô
    cells = [(0, 1, g, ""), (1, 1, g, "A"), (3, 1, b, "B"), (4, 1, b, ""), (2, 1, o, "M")]
    grid_panel(ax, 66, 6, 5, 4, 5, cells, [(1, 1, 1.9, 1, g), (3, 1, 2.1, 1, b)], "c) Hai đầu vào cùng ô (có mồi)",
               "Cả hai chết, mồi còn nguyên", False)
    save(fig, "h-va-cham")


# ---------------------------------------------------------------- 5. Chuỗi trách nhiệm va chạm
def chuoi_trach_nhiem():
    fig, ax = new(10, 2.4)
    items = [("Va chạm", "tường, thân, boss…", "grey"), ("Hiệu ứng của rắn", "Khiên, Bóng ma, Bất tử", "core"),
             ("Rule theo thứ tự", "Cạnh bàn → Cổng → Mọc tường\n→ Mồi độc → Boss", "core"),
             ("Không ai nhận", "KillSnake → SnakeDied", "red")]
    xs = [1, 24, 50, 80]; ws = [19, 22, 26, 19]
    for (t, d, k), x, w in zip(items, xs, ws):
        box(ax, x, 5, w, 13, f"{t}\n{d}", k, size=9.5)
    for i in range(3):
        arrow(ax, (xs[i] + ws[i], 11.5), (xs[i + 1], 11.5), "trả false" if i else None, ty=2.2)
    ax.text(35, 2.2, "trả true: đã xử lý (đứng yên, đi xuyên, sang mép kia…)", fontsize=8.5, color="#2f8a4c",
            ha="center")
    save(fig, "h-chuoi-trach-nhiem")


# ---------------------------------------------------------------- 6. Hamilton
def hamilton():
    fig, ax = new(10, 4.2)
    cols, rows, cell, ox, oy = 6, 4, 6, 2, 5
    # chu trình theo cách dựng của HamiltonBot: hàng 0 đi hết, các hàng sau zíc zắc trong cột 1..W-1, về theo cột 0
    path = [(c, 0) for c in range(cols)]
    for r in range(1, rows):
        rng = range(cols - 1, 0, -1) if r % 2 == 1 else range(1, cols)
        path += [(c, r) for c in rng]
    path += [(0, r) for r in range(rows - 1, 0, -1)]
    for c in range(cols):
        for r in range(rows):
            ax.add_patch(Rectangle((ox + c * cell, oy + r * cell), cell, cell, fc="#fafafa", ec="#cfcfcf"))
    for i, (c, r) in enumerate(path):
        ax.text(ox + c * cell + 0.6, oy + (r + 1) * cell - 0.6, str(i), ha="left", va="top", fontsize=7, color="#888")
    xs = [ox + (c + 0.5) * cell for c, r in path] + [ox + 0.5 * cell]
    ys = [oy + (r + 0.5) * cell for c, r in path] + [oy + 0.5 * cell]
    ax.plot(xs, ys, color="#2e9e5b", lw=2.6)
    ax.text(ox + cols * cell / 2, oy + rows * cell + 2.5, "a) Chu trình Hamilton trên bàn 6 × 4 (số = thứ tự ô)",
            ha="center", fontsize=9.5, weight="bold")
    # bàn cờ lẻ
    cols2, rows2, ox2 = 5, 3, 58
    for c in range(cols2):
        for r in range(rows2):
            dark = (c + r) % 2 == 0
            ax.add_patch(Rectangle((ox2 + c * cell, oy + 3 + r * cell), cell, cell, fc="#555" if dark else "#f4f4f4",
                                   ec="#999"))
    ax.text(ox2 + cols2 * cell / 2, oy + 3 + rows2 * cell + 2.5, "b) Bàn 5 × 3: 8 ô tối, 7 ô sáng", ha="center",
            fontsize=9.5, weight="bold")
    ax.text(ox2 + cols2 * cell / 2, oy - 1.5,
            "Mỗi bước đổi màu ô, nên chu trình qua mọi ô\ncần số ô tối = số ô sáng → tổng số ô phải chẵn",
            ha="center", fontsize=8.8, color="#c0392b")
    save(fig, "h-hamilton")


# ---------------------------------------------------------------- 7. Boss: máy trạng thái
def boss_state():
    fig, ax = new(10, 3.2)
    st = [("Chờ", "chọn đòn kế tiếp", "grey"), ("Báo trước", "ô viền đỏ nhấp nháy\n1,5 giây (nổi giận 0,8 giây,\nít nhất 6 tick)", "red"),
          ("Tấn công", "0,5 giây, ô đỏ đặc:\nđầu rắn trong ô là chết", "red"), ("Hồi chiêu", "nghỉ 1,5 giây\n(nổi giận 0,6 giây)", "core")]
    xs = [3, 27, 53, 77]
    for (t, d, k), x in zip(st, xs):
        box(ax, x, 9, 20, 14, f"{t}\n{d}", k, size=9.5)
    for i in range(3):
        arrow(ax, (xs[i] + 20, 16), (xs[i + 1], 16))
    arrow(ax, (87, 9), (13, 9), rad=-0.18, color="#555")
    ax.text(50, 27.5, "Thời gian khai bằng giây, đổi ra tick theo tốc độ ván ngay lúc ra đòn", ha="center", fontsize=8.8,
            color="#555")
    save(fig, "h-boss-trang-thai")


# ---------------------------------------------------------------- 8. LAN
def lan():
    fig, ax = new(10, 4.6)
    band(ax, 1, 2, 44, 42, "Máy chủ (chạy engine)", "ui")
    band(ax, 55, 2, 44, 42, "Máy khách (chỉ vẽ)", "net")
    box(ax, 4, 28, 18, 9, "GameEngine\nTick() thật", "core")
    box(ax, 25, 28, 17, 9, "LanHostSession\nPing, hết giờ 5 s", "ui")
    box(ax, 4, 14, 18, 9, "NetworkController\nphím của khách", "core")
    box(ax, 25, 14, 17, 9, "LineConnection\nluồng nền đọc", "net")
    box(ax, 4, 4, 38, 6.5, "Timer (luồng giao diện): lấy hàng đợi, Tick, gửi snapshot", "grey", size=7.8,
        bold_first=False)
    box(ax, 58, 28, 18, 9, "LineConnection\nluồng nền → hàng đợi lock", "net", size=9)
    box(ax, 79, 28, 17, 9, "SnapshotBuffer\nđệm, phát đều nhịp", "net")
    box(ax, 58, 14, 18, 9, "GameEngine (vẽ)\nApplySnapshot, không Tick", "core", size=9)
    box(ax, 79, 14, 17, 9, "BoardControl\nvẽ như máy chủ", "ui")
    box(ax, 58, 4, 38, 6.5, "Phím của khách → gửi lên máy chủ", "grey", size=8.4, bold_first=False)
    arrow(ax, (42, 34), (58, 34), "GameSnapshot (JSON, mỗi tick)", ty=3.6, color="#8a4cb3")
    arrow(ax, (58, 7), (42, 18), "Input", color="#c77a1c", ty=1.8)
    arrow(ax, (42, 24.5), (58, 24.5), "Ping mỗi giây", style="<|-|>", ty=1.8, color="#555")
    arrow(ax, (76, 32.5), (79, 32.5)); arrow(ax, (87, 28), (70, 23)); arrow(ax, (76, 18.5), (79, 18.5))
    arrow(ax, (22, 18.5), (13, 28), rad=0)
    save(fig, "h-lan")


# ---------------------------------------------------------------- 9. Luồng form
def luong_form():
    fig, ax = new(10, 3.6)
    box(ax, 2, 14, 17, 9, "MainMenuForm\nsố người, bot", "ui")
    box(ax, 24, 14, 18, 9, "ModeSelectForm\nchế độ, cỡ bàn, tốc độ", "ui", size=9)
    box(ax, 47, 14, 15, 9, "GameForm\nván chơi", "ui")
    box(ax, 67, 22, 15, 8, "GameOverForm\nlưu điểm", "ui", size=9)
    box(ax, 67, 9, 15, 8, "Multiplayer\nGameOverForm", "ui", size=9)
    box(ax, 86, 22, 13, 8, "HighScoreForm\nListView", "ui", size=9)
    box(ax, 24, 1, 18, 8, "LanLobbyForm\ntạo / vào phòng", "net", size=9)
    box(ax, 47, 1, 15, 8, "LanGameForm", "net", size=9, bold_first=False)
    box(ax, 2, 1, 17, 8, "HelpForm\nHighScoreForm", "ui", size=8.5, bold_first=False)
    arrow(ax, (19, 18.5), (24, 18.5), "ShowDialog", ty=2, size=7.5)
    arrow(ax, (42, 18.5), (47, 18.5), "Settings", ty=2, size=7.5)
    arrow(ax, (62, 20), (67, 26), "1 người", size=7.5, tx=-1.5, ty=1.5)
    arrow(ax, (62, 17), (67, 13), "nhiều người", size=7.5, tx=2.5, ty=-2.5)
    arrow(ax, (82, 26), (86, 26))
    arrow(ax, (12, 14), (28, 9), rad=0.15)
    arrow(ax, (10.5, 14), (10.5, 9))
    arrow(ax, (42, 5), (47, 5))
    ax.text(50, 30.5, "Chơi lại: vòng while quanh ShowDialog, dữ liệu truyền qua constructor và thuộc tính",
            fontsize=8.3, color="#555", ha="center")
    save(fig, "h-luong-form")


for f in (kien_truc, luong_tick, so_do_lop, va_cham, chuoi_trach_nhiem, hamilton, boss_state, lan, luong_form):
    f()
print("ok")
