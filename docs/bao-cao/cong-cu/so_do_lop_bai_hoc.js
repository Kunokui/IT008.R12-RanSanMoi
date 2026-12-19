// ====================================================================================================
// Các bài của chế độ hoạt hình. Mỗi bước:
//   at, m     lớp và hàm đang chạy (code thật lấy từ dữ liệu của trang, tô sáng các dòng trong hl)
//   from      lớp gọi tới (mặc định là lớp của bước trước), call: nhãn trên mũi tên lời gọi
//   also      lớp liên quan, sáng lên trên sơ đồ
//   hl        dòng cần tô: "chuỗi" (mọi dòng chứa chuỗi) hoặc ["đầu", "cuối"] (khoảng dòng)
//   scene     hàm vẽ khung mô phỏng (t: ms từ đầu bước, c: chỗ nhớ riêng của bước)
// ====================================================================================================
(() => {
const {
  COL, SN, txt, para, box, seg, arrow, dot, packet, key, chip, win, caption, title, Bd, cen, board, cell, outline, cross, check,
  num, snake, food, walls, boss, frame, DIR, OPP, eq, add, K, run, pick, phase, ease, lerp, clamp01, isSafe, greedy, blockedOf,
  bfs, tailCheck, openCount, bfsBot, buildCycle, hamBot, simScene, inside, virtualBody,
} = AN;
const WW = AN.W, HH = AN.H;

// ------------------------------------------------------------------ khung cửa sổ dùng lại
const MENU = ["Chơi", "Chơi LAN", "Xem bot chơi", "Điểm Cao", "Hướng Dẫn", "Thoát"];
function menuWin(x, y, o = {}) {
  const w = 200, h = 232, a = o.alpha ?? 1;
  win(x, y, w, h, "MainMenuForm", COL.green, { alpha: a });
  txt("RẮN SĂN MỒI", x + w / 2, y + 40, { align: "center", color: COL.green, size: 15, bold: true, glow: 8, alpha: a });
  MENU.forEach((m, i) => {
    const on = o.press === i;
    box(x + 40, y + 60 + i * 27, w - 80, 21, { title: m, size: 11, bold: false, color: on ? COL.yellow : "#2f5a37", tcolor: on ? COL.yellow : COL.text,
      fill: on ? "#2a2a08" : "#0d1a0f", glow: on ? 10 : 0, alpha: a });
  });
}
function pointer(x, y, down) {
  const gx = AN.g; gx.save(); gx.fillStyle = "#fff"; gx.strokeStyle = "#000"; gx.lineWidth = 1; gx.shadowColor = "#000"; gx.shadowBlur = 4;
  const s = down ? .9 : 1; gx.translate(x, y); gx.scale(s, s);
  gx.beginPath(); gx.moveTo(0, 0); gx.lineTo(0, 17); gx.lineTo(4.5, 13); gx.lineTo(8, 20); gx.lineTo(10.5, 19); gx.lineTo(7, 12); gx.lineTo(12, 12); gx.closePath();
  gx.fill(); gx.stroke(); gx.restore();
  if (down) dot(x, y, 9, COL.yellow, { alpha: .35, glow: 12 });
}
const MODES = ["Cổ điển", "Không viền", "Thư giãn", "Cổng dịch chuyển", "Mọc tường", "Mồi độc", "Đánh boss"];
const CONFLICT = [[0, 1], [0, 2], [1, 2], [2, 5], [2, 6]]; // ModeCatalog.ConflictPairs
const blockedBy = sel => new Set(CONFLICT.flatMap(([a, b]) => sel.has(a) ? [b] : sel.has(b) ? [a] : []).filter(m => !sel.has(m)));
function modeWin(x, y, o = {}) {
  const w = 310, h = 236, a = o.alpha ?? 1, sel = o.sel || new Set(), bl = blockedBy(sel);
  win(x, y, w, h, "ModeSelectForm", COL.cyan, { alpha: a });
  txt("CHẾ ĐỘ", x + 14, y + 36, { color: COL.dim, size: 10, bold: true, alpha: a });
  MODES.forEach((m, i) => {
    const yy = y + 56 + i * 23, b = bl.has(i), ck = sel.has(i);
    box(x + 14, yy - 7, 14, 14, { fill: ck ? COL.cyan + "44" : "#050905", color: b ? "#2a3a2c" : COL.cyan, r: 3, alpha: a, lw: 1.2 });
    if (ck) txt("✓", x + 21, yy, { align: "center", color: COL.cyan, size: 12, bold: true, alpha: a });
    txt(m, x + 36, yy, { color: b ? "#3d4d40" : COL.text, size: 11.5, alpha: a });
    if (o.flash === i) box(x + 8, yy - 11, 150, 22, { fill: "rgba(0,0,0,0)", color: COL.yellow, glow: 8, alpha: a * .9 });
  });
  const rows = [["Cỡ bàn", "Vừa (26×17)"], ["Tốc độ", "Vừa"], ["Số mồi", "3"]];
  rows.forEach(([k, v], i) => { txt(k, x + 178, y + 50 + i * 40, { color: COL.dim, size: 10, alpha: a });
    box(x + 178, y + 58 + i * 40, 118, 20, { title: v + "  ▾", align: "left", size: 11, bold: false, color: "#2f5a37", tcolor: COL.text, alpha: a }); });
  box(x + 196, y + 196, 100, 26, { title: "Bắt đầu", color: o.press ? COL.yellow : COL.green, tcolor: o.press ? COL.yellow : COL.green, glow: o.press ? 12 : 4, alpha: a });
}
function settingsCard(x, y, rules, a = 1) {
  const lines = ["Width = 26, Height = 17", "Interval = 150 ms", "FoodCount = 3", "Rules = [", ...rules.map(r => "  " + r), "]", "Players = …"];
  box(x, y, 206, 30 + lines.length * 16, { color: COL.yellow, fill: "#141405", glow: 10, alpha: a });
  txt("GameSettings", x + 10, y + 14, { color: COL.yellow, size: 12, bold: true, mono: true, alpha: a });
  lines.forEach((s, i) => txt(s, x + 12, y + 33 + i * 16, { mono: true, size: 10.5, alpha: a, color: i >= 3 && i < 5 + rules.length ? COL.cyan : COL.text }));
}
function eventWire(x1, y1, x2, y2, label, t, period, color = COL.orange) {
  seg(x1, y1, x2, y2, { color, alpha: .45, dash: [4, 4], off: -t / 40 });
  const f = (t % period) / period;
  if (f < .6) packet(x1, y1, x2, y2, f / .6, label, color);
}
// bộ đếm thời gian của WinForms.Timer
function clock(x, y, t, per, lab) {
  const a = (t / per) * Math.PI * 2 - Math.PI / 2, pulse = (t % per) / per < .2;
  dot(x, y, 26, pulse ? "#1c3b22" : "#0b140c", { glow: pulse ? 14 : 0 });
  AN.g.save(); AN.g.strokeStyle = COL.green; AN.g.lineWidth = 2; AN.g.beginPath(); AN.g.arc(x, y, 26, 0, Math.PI * 2); AN.g.stroke(); AN.g.restore();
  seg(x, y, x + 20 * Math.cos(a), y + 20 * Math.sin(a), { color: COL.yellow, lw: 3 });
  dot(x, y, 3, COL.yellow, { glow: 0 });
  if (lab) txt(lab, x, y + 40, { align: "center", color: COL.dim, size: 10.5 });
}

// ------------------------------------------------------------------ bài 1: khởi động
const L1 = { title: "Từ lúc mở game tới lúc vào ván", desc: "Program.Main → menu → chọn chế độ → GameForm tạo GameEngine, rắn, controller, Timer → hết ván quay về menu.", steps: [
  { at: "Program", m: "Main", from: null, hl: ["ApplicationConfiguration", "Application.Run"],
    text: `Game bắt đầu ở <code>Program.Main</code>. Dòng <code>Application.Run(new MainMenuForm())</code> tạo menu chính và chạy
      <b>vòng lặp thông điệp</b> của Windows: chương trình đứng chờ sự kiện (bấm chuột, bấm phím, Timer tới giờ) rồi gọi đúng hàm xử lý.
      Toàn bộ game chạy trên luồng giao diện này. Đóng menu thì <code>Run</code> trả về và chương trình kết thúc.`,
    scene: t => {
      const p = phase(t, [800, 900, 4300]);
      box(14, 112, 140, 44, { title: "Program.Main()", color: COL.violet, mono: true, glow: 6 });
      if (p.i >= 1) arrow(158, 134, 244, 134, { color: COL.yellow, lw: 2, alpha: p.i === 1 ? p.f : 1 });
      if (p.i >= 1) { txt("Application.Run", 201, 120, { align: "center", color: COL.yellow, size: 10, mono: true }); menuWin(250, 22, { alpha: p.i === 1 ? ease(p.f) : 1 }); }
      // vòng lặp thông điệp
      const cx = 99, cy = 215, r = 30, a = t / 500;
      AN.g.save(); AN.g.strokeStyle = COL.green; AN.g.lineWidth = 2; AN.g.setLineDash([5, 5]); AN.g.beginPath(); AN.g.arc(cx, cy, r, 0, Math.PI * 2); AN.g.stroke(); AN.g.restore();
      dot(cx + r * Math.cos(a), cy + r * Math.sin(a), 5, COL.yellow);
      txt("vòng lặp", cx, cy - 5, { align: "center", size: 10, color: COL.dim }); txt("thông điệp", cx, cy + 8, { align: "center", size: 10, color: COL.dim });
      caption("Chờ sự kiện → gọi hàm xử lý → chờ tiếp, cho tới khi form chính đóng", { y: 288 });
    } },
  { at: "MainMenuForm", m: "Playbtt_Click", from: "MainMenuForm", call: "bấm “Chơi”", also: ["ModeSelectForm"], hl: [["using var modeForm", "return;"]],
    text: `Bấm nút <b>Chơi</b> làm WinForms gọi <code>Playbtt_Click</code>. Hàm tạo <code>ModeSelectForm</code> và mở bằng
      <code>ShowDialog</code>: form dạng hộp thoại, menu bị khoá cho tới khi hộp thoại đóng. Người chơi bấm huỷ thì kết quả không phải
      <code>OK</code> và hàm <code>return</code> luôn. <code>using var</code> bảo đảm form được giải phóng khi ra khỏi hàm.`,
    scene: t => {
      const p = phase(t, [900, 400, 900, 3800]);
      const dim = p.i >= 2 ? .35 : 1;
      menuWin(24, 30, { press: p.i === 1 || p.i === 2 ? 0 : undefined, alpha: dim });
      const px = p.i === 0 ? lerp(220, 120, ease(p.f)) : 120, py = p.i === 0 ? lerp(250, 100, ease(p.f)) : 100;
      if (p.i <= 2) pointer(px, py, p.i === 1);
      if (p.i >= 2) { modeWin(236, 40, { alpha: p.i === 2 ? ease(p.f) : 1 }); txt("ShowDialog(this)", 390, 290, { align: "center", color: COL.cyan, size: 11, mono: true }); }
      if (p.i >= 2) txt("menu bị khoá", 124, 280, { align: "center", color: COL.dim, size: 11 });
    } },
  { at: "ModeSelectForm", m: "btnBatDau_Click", from: "MainMenuForm", call: "ShowDialog()", also: ["GameSettings", "ModeCatalog"],
    hl: [["GameSettings settings = GameSettings.Create(", ");"], "ModeCatalog.Apply", "Settings = settings", "DialogResult = DialogResult.OK"],
    text: `Người chơi tích chế độ, chọn cỡ bàn, tốc độ, số mồi rồi bấm <b>Bắt đầu</b>. Hàm <code>btnBatDau_Click</code> gọi
      <code>GameSettings.Create(cỡ bàn, tốc độ, số mồi)</code> để có đối tượng cài đặt, rồi <code>ModeCatalog.Apply</code> đặt danh sách
      rule của các chế độ đã chọn vào <code>settings.Rules</code>. Gán <code>DialogResult = OK</code> làm form tự đóng, và
      <code>ShowDialog</code> ở menu trả về <code>OK</code>.`,
    scene: t => {
      const p = phase(t, [700, 700, 700, 500, 1000, 3200]);
      const sel = new Set(); if (p.i >= 1) sel.add(1); if (p.i >= 2) sel.add(4);
      modeWin(18, 30, { sel, press: p.i === 3, flash: p.i === 1 ? 1 : p.i === 2 ? 4 : undefined, alpha: p.i >= 4 ? .55 : 1 });
      if (p.i >= 4) { const a = p.i === 4 ? ease(p.f) : 1; arrow(329, 150, 329 + 9 * a, 150, { color: COL.yellow }); settingsCard(340, 56, ["BorderlessRule,", "WallGrowRule"], a); }
      caption(p.i < 3 ? "Tích “Không viền”: “Cổ điển” và “Thư giãn” mờ đi vì xung đột" : "GameSettings.Create(...) rồi ModeCatalog.Apply(settings, các chế độ)", { y: 288 });
    } },
  { at: "MainMenuForm", m: "TaoPlayers", from: "ModeSelectForm", call: "trả về OK", also: ["GameSettings"], hl: ["var players = new List<PlayerKind>", "players.Add(PlayerKind.Wasd)", "players.Add(botKind)", "return players"],
    text: `Về lại <code>Playbtt_Click</code>, menu điền <code>settings.Players = TaoPlayers()</code>. Hàm đọc các ô chọn trên menu
      (số người chơi, số bot, độ khó bot) và trả về một danh sách <code>PlayerKind</code>, ví dụ <code>[Arrows, BotMedium]</code>.
      Lúc này mới chỉ có dữ liệu: chưa có con rắn nào. Tối đa <code>GameSettings.MaxPlayers</code> = 4 rắn.`,
    scene: t => {
      const p = phase(t, [700, 900, 900, 900, 3000]);
      settingsCard(20, 40, ["…"], 1);
      const kinds = [["PlayerKind.Arrows", "người chơi 1 · phím mũi tên", COL.green], ["PlayerKind.Wasd", "người chơi 2 · W A S D", COL.cyan], ["PlayerKind.BotMedium", "bot Trung bình", COL.violet]];
      txt("TaoPlayers() →", 270, 52, { color: COL.yellow, mono: true, size: 12, bold: true });
      kinds.forEach(([k, d, c], i) => { if (p.i <= i) return; const a = p.i === i + 1 ? ease(p.f) : 1;
        box(270, 70 + i * 52, 260, 40, { color: c, fill: "#070c07", alpha: a, glow: 6 });
        txt(k, 282, 84 + i * 52, { mono: true, size: 12, bold: true, color: c, alpha: a }); txt(d, 282, 100 + i * 52, { size: 10.5, color: COL.dim, alpha: a }); });
      if (p.i >= 4) { arrow(230, 150, 265, 150, { color: COL.yellow }); txt("settings.Players", 123, 196, { align: "center", mono: true, size: 11, color: COL.yellow }); }
      caption("Chỉ là danh sách loại người chơi: GameForm mới là nơi tạo rắn", { y: 288 });
    } },
  { at: "GameForm", m: "GameForm", from: "MainMenuForm", call: "new GameForm(settings)", also: ["GameEngine"],
    hl: ["new GameEngine(settings", "_engine.SnakeDied +=", "_engine.FoodEaten +=", "_engine.GameOver +="],
    text: `Menu ẩn đi, tạo <code>new GameForm(settings)</code> rồi <code>ShowDialog()</code>. Hàm dựng của GameForm tạo
      <code>GameEngine</code>: lõi luật chơi, không biết gì về WinForms. Form <b>đăng ký event</b> của engine (<code>+=</code>):
      rắn chết, ăn mồi, hết ván. Engine chỉ phát event; form nghe event để phát âm thanh và đóng ván. Nhờ vậy lõi game chạy được
      trong test mà không cần cửa sổ nào.`,
    scene: t => {
      box(14, 30, 532, 240, { color: COL.teal || "#7fdbca", fill: "#070d08", title: "", r: 8 });
      txt("GameForm  (WinForms, giao diện)", 26, 46, { color: "#7fdbca", size: 12, bold: true });
      box(330, 90, 196, 150, { color: COL.green, fill: "#0b1a0e", glow: 10 });
      txt("GameEngine", 428, 108, { align: "center", color: COL.green, size: 13, bold: true, mono: true });
      txt("lõi luật chơi", 428, 126, { align: "center", color: COL.dim, size: 10.5 });
      ["event SnakeDied", "event FoodEaten", "event GameOver"].forEach((e, i) => txt(e, 346, 156 + i * 26, { mono: true, size: 11, color: COL.orange }));
      const hs = [["OnSnakeDied", "🔊 tiếng chết"], ["OnFoodEaten", "🔊 tiếng ăn"], ["OnGameOver", "chữ GAME OVER, đóng form"]];
      hs.forEach(([h, d], i) => { box(34, 140 + i * 40, 168, 30, { color: "#7fdbca", fill: "#070c07" });
        txt(h, 44, 150 + i * 40, { mono: true, size: 11, color: "#7fdbca", bold: true }); txt(d, 44, 163 + i * 40, { size: 9.5, color: COL.dim });
        eventWire(340, 156 + i * 26, 204, 155 + i * 40, "", t + i * 700, 2100); });
      txt("+=  đăng ký: engine gọi lại hàm của form", 34, 82, { color: COL.orange, size: 11, mono: true });
      caption("Engine phát event, form nghe: lõi game không phụ thuộc giao diện", { y: 288 });
    } },
  { at: "GameForm", m: "GameForm", from: "GameForm", call: "tạo controller", also: ["KeyboardController", "AiController", "GreedyBot", "BfsBot", "HamiltonBot", "IController"],
    hl: [["foreach (var player in settings.Players)", "_isWatchMode"]],
    text: `Duyệt <code>settings.Players</code>. Người chơi bàn phím thì tạo <code>KeyboardController</code>; bot thì tạo
      <code>AiController</code> bọc một chiến lược: <code>GreedyBot</code> (Dễ), <code>BfsBot</code> (Trung bình), <code>HamiltonBot</code> (Khó).
      Mỗi controller được đưa vào <code>_engine.AddSnake(...)</code>, engine đặt rắn ở vị trí xuất phát riêng. Engine chỉ biết
      interface <code>IController</code>, không phân biệt người hay bot: đó là <b>đa hình</b>.`,
    scene: t => {
      const p = phase(t, [600, 1100, 1100, 4000]);
      const b = Bd(272, 46, 16, 9, 17); board(b, { title: "bàn chơi 16 × 9" });
      const rows = [["PlayerKind.Arrows", "new KeyboardController()", COL.green], ["PlayerKind.BotMedium", "new AiController(new BfsBot())", COL.cyan]];
      rows.forEach(([k, c, col], i) => { if (p.i < i + 1) return; const a = p.i === i + 1 ? ease(p.f) : 1;
        txt(k, 16, 70 + i * 84, { mono: true, size: 11, color: COL.dim, alpha: a });
        box(16, 80 + i * 84, 236, 26, { title: c, mono: true, size: 10.5, bold: false, color: col, tcolor: col, alpha: a, glow: 6 });
        arrow(134, 108 + i * 84, 134, 122 + i * 84, { color: COL.yellow, alpha: a });
        txt("_engine.AddSnake(controller)", 134, 130 + i * 84, { align: "center", mono: true, size: 10.5, color: COL.yellow, alpha: a });
        const body = i === 0 ? [[4, 3], [3, 3], [2, 3]] : [[11, 5], [12, 5], [13, 5]];
        snake(b, body, col, { alpha: a, label: i === 0 ? "rắn 1" : "rắn 2" }); });
      caption("Engine chỉ gọi controller.GetDirection(...): bàn phím hay bot đều như nhau", { y: 288 });
    } },
  { at: "GameEngine", m: "Start", from: "GameForm", call: "_engine.Start()", also: ["IGameRule", "FoodSpawner"], hl: ["rule.OnStart(this)", "RefillFoods();"],
    text: `<code>_engine.Start()</code> chạy một lần: gọi <code>OnStart</code> của mọi rule (ví dụ chế độ Đánh boss đặt boss lên bàn,
      chế độ Cổng đặt các cặp cổng), rồi <code>RefillFoods()</code> sinh mồi cho đủ <code>FoodCount</code>. Form gọi sớm để trong lúc chờ
      người chơi bấm sẵn sàng đã thấy bàn chơi đầy đủ. Cờ <code>_started</code> bảo đảm không chạy hai lần.`,
    scene: t => {
      const p = phase(t, [500, 900, 500, 500, 500, 3200]);
      const b = Bd(196, 40, 16, 9, 22); board(b);
      snake(b, [[4, 3], [3, 3], [2, 3]], SN[0]); snake(b, [[11, 5], [12, 5], [13, 5]], SN[1]);
      if (p.i >= 1) txt("foreach rule:", 14, 70, { mono: true, size: 10.5, color: COL.cyan, alpha: p.i === 1 ? p.f : 1 });
      const fs = [[8, 1], [13, 2], [6, 7]];
      fs.forEach((f, i) => { if (p.i >= 2 + i) food(b, f, "normal", t, { alpha: p.i === 2 + i ? ease(p.f) : 1 }); });
      if (p.i >= 1) txt("rule.OnStart(this)", 14, 86, { mono: true, size: 10.5, color: COL.cyan, alpha: p.i === 1 ? p.f : 1 });
      if (p.i >= 2) txt("RefillFoods()", 14, 116, { mono: true, size: 10.5, color: COL.yellow });
      if (p.i >= 2) txt(`→ ${Math.min(3, p.i - 1)}/3 mồi`, 14, 134, { mono: true, size: 10.5, color: COL.dim });
      caption("Start(): OnStart của mọi rule, rồi sinh mồi cho đủ số đã chọn", { y: 288 });
    } },
  { at: "GameForm", m: "GameForm", from: "GameEngine", call: "trả về", also: ["BoardControl"], hl: ["new BoardControl(_engine)", "Controls.Add(_board)", "_timer"],
    text: `Form tạo <code>BoardControl</code>: một <code>Panel</code> tự vẽ, giữ tham chiếu tới engine để đọc trạng thái mỗi lần vẽ.
      Tiếp theo là <code>Timer</code> với <code>Interval = _engine.Interval</code> và handler <code>OnTimerTick</code>. Có người chơi thì
      Timer chưa chạy: bàn hiện chữ <b>NHẤN SPACE ĐỂ BẮT ĐẦU</b> (nhiều người thì mỗi người bấm phím của mình), đủ rồi mới
      <code>_timer.Start()</code>. Chế độ xem bot thì chạy ngay.`,
    scene: (t, c) => {
      if (!c.fr) c.fr = run({ w: 16, h: 9, snakes: [{ body: [[4, 3], [3, 3], [2, 3]], dir: "R", ctrl: "RRRRDDLLLLLLUURRRRRRR" }, { body: [[11, 5], [12, 5], [13, 5]], dir: "L", ctrl: "LLLLUUURRRRRDDDLLLL" }],
        foods: [[8, 1], [13, 2], [6, 7]], steps: 16 });
      const p = phase(t, [2600, 500, 5200]);
      const b = Bd(150, 40, 16, 9, 22); board(b);
      const k = p.i < 2 ? { f: c.fr[0] } : pick(c.fr, t - 3100, 300, 900);
      frame(b, k.f, t);
      if (p.i === 0) { AN.g.save(); AN.g.fillStyle = "rgba(0,0,0,.6)"; AN.g.fillRect(b.x, b.y, 352, 198); AN.g.restore();
        if (Math.floor(t / 450) % 2 === 0) txt("NHẤN SPACE ĐỂ BẮT ĐẦU", b.x + 176, b.y + 99, { align: "center", color: COL.green, size: 15, bold: true, glow: 10 }); }
      key(40, 200, "Space", p.i === 1, { w: 80 });
      clock(80, 110, p.i === 2 ? t : 0, 300, p.i === 2 ? "Timer đang chạy" : "Timer chờ");
      caption(p.i < 2 ? "Timer chưa chạy: chờ người chơi sẵn sàng" : "_timer.Start(): từ giờ cứ mỗi Interval ms là một tick", { y: 288 });
    } },
  { at: "MainMenuForm", m: "Playbtt_Click", from: "GameForm", call: "hết ván: DialogResult.OK", also: ["GameOverForm", "MultiplayerGameOverForm"], hl: [["while (choilai)", "this.Show();"]],
    text: `Hết ván, GameForm tự đóng và <code>ShowDialog</code> trả <code>OK</code>. Menu đọc kết quả qua thuộc tính của form
      (<code>FinalScore</code>, <code>Scores</code>, <code>Winner</code>). Một rắn thì mở <code>GameOverForm</code> (điểm, lưu điểm cao); nhiều rắn
      thì <code>MultiplayerGameOverForm</code> (ai thắng, điểm từng rắn). Bấm <b>Chơi lại</b> thì vòng <code>while (choilai)</code> tạo
      GameForm mới với cùng cài đặt; không thì <code>this.Show()</code> hiện lại menu.`,
    scene: t => {
      const nodes = [[30, 120, 150, "GameForm.ShowDialog()", "#7fdbca"], [250, 60, 170, "GameOverForm", COL.yellow], [250, 180, 170, "MultiplayerGameOverForm", COL.pink], [450, 120, 96, "menu.Show()", COL.green]];
      nodes.forEach(([x, y, w, s, c]) => box(x, y, w, 36, { title: s, mono: true, size: 10.5, color: c, tcolor: c, glow: 5 }));
      arrow(180, 132, 248, 82, { color: COL.dim }); arrow(180, 144, 248, 196, { color: COL.dim });
      txt("1 rắn", 205, 96, { color: COL.dim, size: 10 }); txt("nhiều rắn", 200, 184, { color: COL.dim, size: 10 });
      arrow(420, 80, 470, 118, { color: COL.dim }); arrow(420, 198, 470, 158, { color: COL.dim }); txt("Về menu", 452, 92, { color: COL.dim, size: 10 });
      // vòng chơi lại
      AN.g.save(); AN.g.strokeStyle = COL.yellow; AN.g.lineWidth = 1.6; AN.g.setLineDash([5, 4]); AN.g.lineDashOffset = -t / 30;
      AN.g.beginPath(); AN.g.moveTo(335, 60); AN.g.bezierCurveTo(330, 10, 110, 10, 105, 118); AN.g.stroke(); AN.g.restore();
      txt("Chơi lại → vòng while tạo GameForm mới", 220, 22, { align: "center", color: COL.yellow, size: 11 });
      const p = phase(t, [1200, 1200, 1200, 1200]);
      const route = [[105, 138, 335, 78], [335, 78, 105, 118], [105, 138, 335, 198], [335, 198, 498, 138]];
      const r = route[p.i]; packet(r[0], r[1], r[2], r[3], p.f, "", p.i === 1 ? COL.yellow : COL.green);
      caption("ShowDialog chặn tới khi form đóng, nên code menu viết tuần tự như kịch bản", { y: 288 });
    } },
] };

// ------------------------------------------------------------------ bài 2: một tick
const TICK_LOOP = "RRRRRRRRRRRDDDDDLLLLLLLLLLLUUUUU";
const L2 = { title: "Một nhịp game: GameEngine.Tick()", desc: "Timer gọi Tick mỗi Interval ms. Đi qua 7 bước trong Tick: hướng, va chạm tường, mồi, va chạm thân, di chuyển, ăn mồi, hết ván; rồi vẽ lại.", steps: [
  { at: "GameForm", m: "OnTimerTick", from: null, call: "Timer.Tick", hl: ["_engine.Tick();", "_board.Invalidate();", "ApplyTimerInterval();"],
    text: `Cứ mỗi <code>Interval</code> mili giây, <code>System.Windows.Forms.Timer</code> gọi <code>OnTimerTick</code> trên luồng giao diện.
      Mỗi lần gọi là <b>một tick</b>: <code>_engine.Tick()</code> cho mọi rắn đi đúng một ô. Sau đó form cập nhật nhạc, dòng điểm,
      gọi <code>_board.Invalidate()</code> để bàn chơi vẽ lại, và chép <code>Interval</code> mới của engine sang Timer (ăn mồi làm game nhanh dần).
      Toàn bộ luật chơi nằm trong <code>Tick()</code>: các bước sau đi vào bên trong hàm này.`,
    scene: simScene({ x: 168, y: 44, cs: 20, per: 450, hold: 0, sim: { w: 18, h: 10, snakes: [{ body: [[4, 2], [3, 2], [2, 2]], dir: "R", ctrl: (TICK_LOOP + TICK_LOOP).slice(0) }], foods: [], steps: 32 },
      over: (b, k, t) => { clock(80, 100, t, 450, ""); txt("Interval = 150 ms", 80, 150, { align: "center", mono: true, size: 11, color: COL.text });
        txt(`TickCount = ${k.f.tick}`, 80, 172, { align: "center", mono: true, size: 12, color: COL.yellow, bold: true });
        if (k.sub < .3) txt("OnTimerTick()", 80, 196, { align: "center", mono: true, size: 11, color: COL.green, glow: 8 });
        caption("Mô phỏng chạy chậm 3 lần cho dễ nhìn: mỗi tick rắn đi đúng một ô", { y: 288 }); } }) },
  { at: "GameEngine", m: "Tick", from: "GameForm", call: "_engine.Tick()", hl: [["if (State != GameState.Playing)", "var moving = alive"]],
    text: `<b>Bước 0.</b> Ván không ở trạng thái <code>Playing</code> (đang tạm dừng, đã hết) thì thoát ngay. Tăng <code>TickCount</code>
      (hiệu ứng có thời hạn đếm theo tick, không theo đồng hồ). Chia các rắn <b>còn sống</b> thành hai nhóm bằng <code>FindAll</code>:
      <code>frozen</code> (bị đóng băng, đứng yên tick này) và <code>moving</code> (sẽ di chuyển). Rắn đã chết không còn là chướng ngại.`,
    scene: t => {
      const b = Bd(20, 40, 13, 9, 22); board(b);
      const path = [[[6, 2], [5, 2], [4, 2]], [[7, 2], [6, 2], [5, 2]], [[8, 2], [7, 2], [6, 2]], [[9, 2], [8, 2], [7, 2]]];
      const i = Math.floor(t / 600) % 4;
      snake(b, path[i], SN[0], { label: "A" });
      snake(b, [[3, 6], [4, 6], [5, 6], [6, 6]], SN[1], { frozen: true, label: "B ❄" });
      snake(b, [[10, 5], [10, 6], [10, 7]], SN[2], { dead: true, label: "C" });
      const p = phase(t, [900, 900, 900, 900, 3000]);
      const rows = [["_snakes", "[A, B, C]", COL.text], ["alive", "[A, B]", COL.green], ["frozen", "[B]", COL.cyan], ["moving", "[A]", COL.yellow]];
      rows.forEach(([k, v, cc], j) => { if (p.i < j) return; txt(k, 330, 70 + j * 44, { mono: true, size: 13, color: COL.dim });
        chip(410, 59 + j * 44, v, cc, { mono: true, size: 12, h: 22 }); });
      caption("C đã chết: bỏ qua. B bị đóng băng: đứng yên nhưng vẫn là chướng ngại", { y: 288 });
    } },
  { at: "GameEngine", m: "Tick", from: "GameEngine", call: "bước 1: hướng", also: ["IController", "KeyboardController"],
    hl: [["// 1. Đổi hướng", "snake.NextHead = snake.Head.Move"]],
    text: `<b>Bước 1.</b> Hỏi controller của từng rắn đúng một lần: <code>snake.Controller?.GetDirection(this, snake)</code>.
      Lệnh quay đầu 180° bị bỏ qua (<code>direction != snake.Direction.Opposite()</code>), nên rắn không tự cắn cổ mình. Engine chỉ
      tính <code>NextHead</code> = ô đầu sắp tới, <b>chưa dời rắn</b>. Rắn thật sự đi ở bước 5, sau khi xét hết va chạm.`,
    scene: t => {
      const b = Bd(20, 40, 12, 8, 24); board(b);
      const p = phase(t, [900, 1200, 900, 1100, 1300, 1000]);
      const s0 = [[5, 4], [4, 4], [3, 4]], s1 = [[5, 3], [5, 4], [4, 4]], s2 = [[5, 2], [5, 3], [5, 4]];
      const body = p.i <= 1 ? s0 : p.i <= 4 ? s1 : s2;
      snake(b, body, SN[0]);
      box(330, 50, 210, 64, { color: COL.green, fill: "#070c07" }); txt("KeyboardController", 342, 64, { mono: true, size: 11, color: COL.green, bold: true });
      txt("GetDirection(game, snake)", 342, 84, { mono: true, size: 10.5, color: COL.dim });
      const ans = p.i <= 1 ? "Up" : "Down";
      if (p.i === 0 || p.i === 3) packet(330, 80, cen(b, body[0])[0] + 10, cen(b, body[0])[1], p.f, "GetDirection()", COL.yellow);
      if (p.i === 1 || p.i === 4) txt(`→ trả về ${ans}`, 342, 104, { mono: true, size: 11, color: COL.yellow, bold: true });
      if (p.i === 1) { outline(b, [5, 3], COL.yellow, { off: -t / 30 }); txt("NextHead", cen(b, [5, 3])[0] + 18, cen(b, [5, 3])[1], { color: COL.yellow, size: 11, bold: true }); }
      if (p.i === 4) { outline(b, [5, 2], COL.yellow, { off: -t / 30 }); cross(b, [5, 4], COL.red, { alpha: .9 });
        para("Down là quay đầu 180° → bỏ qua, giữ hướng Up", 330, 136, 214, { color: COL.red, size: 11 }); }
      if (p.i >= 1) para(p.i <= 2 ? "wanted = Up, khác hướng ngược (Left) → đổi hướng. NextHead = Head.Move(Up)" : "Rắn đang đi lên. Người chơi bấm xuống quá vội.", 330, 184, 214, { size: 11, color: COL.dim });
      caption("Bước 1 chỉ tính NextHead. Chưa rắn nào di chuyển", { y: 288 });
    } },
  { at: "GameEngine", m: "Tick", from: "GameEngine", call: "bước 2: cạnh bàn", also: ["IGameRule", "ClassicRule", "BorderlessRule"],
    hl: [["// 2. Đụng tường", "KillSnake(snake);"]],
    text: `<b>Bước 2.</b> Đầu sắp ra ngoài bàn (<code>!Grid.Contains(NextHead)</code>). Engine hỏi các rule qua <code>WrapEdge</code> trước:
      chế độ <b>Không viền</b> trả về ô ở cạnh đối diện, rắn đi xuyên sang, không tính là va chạm (khiên không bị vỡ). Chế độ
      <b>Cổ điển</b> trả về chính ô ngoài bàn: không ai cho xuyên, engine báo va chạm <code>Wall</code> qua <code>HandleCollision</code> và rắn chết.`,
    scene: t => {
      const p = phase(t, [900, 1100, 1300, 2600]);
      const L = Bd(24, 56, 8, 6, 26), R = Bd(304, 56, 8, 6, 26);
      board(L, { title: "Cổ điển (ClassicRule)" }); board(R, { title: "Không viền (BorderlessRule)" });
      const s0 = [[6, 2], [5, 2], [4, 2]], s1 = [[7, 2], [6, 2], [5, 2]];
      const bodyL = p.i === 0 ? s0 : s1, bodyR = p.i <= 2 ? (p.i === 0 ? s0 : s1) : [[0, 2], [7, 2], [6, 2]];
      const blink = p.i === 3 && Math.floor(t / 160) % 2 === 0;
      snake(L, bodyL, SN[0], { dead: p.i === 3, alpha: blink ? .35 : 1 }); snake(R, bodyR, SN[0]);
      if (p.i >= 1 && p.i <= 2) { outline(L, [8, 2], COL.red, { off: -t / 30 }); outline(R, [8, 2], COL.red, { off: -t / 30 });
        txt("NextHead ở ngoài bàn", 150, 240, { align: "center", color: COL.red, size: 11 }); txt("NextHead ở ngoài bàn", 430, 240, { align: "center", color: COL.red, size: 11 }); }
      if (p.i === 2) { cross(L, [8, 2]); txt("WrapEdge → ô ngoài bàn: va chạm Wall", 150, 258, { align: "center", color: COL.dim, size: 10.5 });
        const [x1, y1] = cen(R, [8, 2]), [x2, y2] = cen(R, [0, 2]); AN.g.save(); AN.g.strokeStyle = COL.yellow; AN.g.lineWidth = 2; AN.g.setLineDash([4, 4]);
        AN.g.beginPath(); AN.g.moveTo(x1, y1 - 10); AN.g.bezierCurveTo(x1, y1 - 70, x2, y2 - 70, x2, y2 - 10); AN.g.stroke(); AN.g.restore();
        txt("WrapEdge → (0, 2)", 430, 258, { align: "center", color: COL.yellow, size: 10.5 }); }
      if (p.i === 3) { txt("KillSnake", 150, 258, { align: "center", color: COL.red, size: 11, bold: true }); txt("đi xuyên sang cạnh trái", 430, 258, { align: "center", color: COL.green, size: 11 }); }
      caption("Cùng một tình huống, rule khác nhau cho kết quả khác nhau", { y: 288 });
    } },
  { at: "GameEngine", m: "Tick", from: "GameEngine", call: "bước 2b, 2c", also: ["BossRule", "WallGrowRule"],
    hl: [["// 2b. Đụng tường trong bàn", "CollisionType.Obstacle"], ["// 2c. Đâm vào vật cản", "CollisionType.RuleObstacle"]],
    text: `<b>Bước 2b.</b> Đầu đi vào ô có trong tập <code>Walls</code> (tường do chế độ Mọc tường thêm vào) là va chạm <code>Obstacle</code>.
      <b>Bước 2c.</b> Đầu đi vào ô mà một rule coi là vật cản (<code>IsRuleObstacle</code>, ví dụ 4 ô của boss) là va chạm <code>RuleObstacle</code>.
      Mọi loại va chạm đều đi qua cùng một hàm <code>HandleCollision</code>. Sau mỗi bước, rắn đã chết bị bỏ khỏi <code>moving</code>.`,
    scene: t => {
      const b = Bd(20, 40, 14, 8, 22); board(b);
      walls(b, [[9, 1], [9, 2], [9, 3]]); boss(b, [10, 5], { hp: .8 });
      const p = phase(t, [900, 1400, 1600, 1800]);
      const A = p.i === 3 ? [[8, 2], [7, 2], [6, 2]] : [[8, 2], [7, 2], [6, 2]], B = [[9, 6], [8, 6], [7, 6]];
      const blink = p.i === 3 && Math.floor(t / 160) % 2 === 0;
      snake(b, A, SN[0], { dead: p.i === 3, alpha: blink ? .35 : 1, label: "A" }); snake(b, B, SN[1], { dead: p.i === 3, alpha: blink ? .35 : 1, label: "B" });
      if (p.i >= 1 && p.i < 3) { outline(b, [9, 2], COL.red, { off: -t / 30 }); outline(b, [10, 6], COL.red, { off: -t / 30 }); }
      const lines = [["Walls.Contains(A.NextHead)", "→ Obstacle", COL.wallEdge], ["IsRuleObstacle(B.NextHead)", "→ RuleObstacle", COL.boss], ["HandleCollision(rắn, va chạm)", "→ không ai đỡ: KillSnake", COL.red]];
      lines.forEach(([a, r, cc], j) => { if (p.i < j + 1) return; txt(a, 340, 70 + j * 56, { mono: true, size: 10.5, color: COL.text }); txt(r, 352, 88 + j * 56, { mono: true, size: 10.5, color: cc, bold: true }); });
      caption("Tường xanh do Mọc tường thêm; khối tím là boss (rule chặn ô)", { y: 288 });
    } },
  { at: "GameEngine", m: "HandleCollision", from: "GameEngine", call: "HandleCollision()", also: ["TimedEffect", "ShieldEffect", "IGameRule", "ClassicRule"],
    hl: [["foreach (var effect in snake.Effects.ToList())", "KillSnake(snake);"]],
    text: `<code>HandleCollision</code> là một <b>chuỗi trách nhiệm</b>. Hỏi lần lượt các hiệu ứng của rắn (<code>effect.OnCollision</code>), rồi các rule
      theo thứ tự (<code>rule.OnCollision</code>). Ai trả <code>true</code> là đã tự xử lý, dừng luôn. Không ai nhận thì mặc định
      <code>KillSnake</code>. Ví dụ: khiên đỡ được mọi va chạm một lần; <code>ClassicRule</code> chỉ nhận va chạm tường; <code>BorderlessRule</code> nhận tường
      bằng cách đưa đầu sang cạnh đối diện. <code>ToList()</code> sao chép danh sách vì hiệu ứng có thể tự gỡ mình trong lúc duyệt.`,
    scene: t => {
      const sc = Math.floor(t / 5200) % 2, tt = t % 5200;
      const xs = [20, 150, 300, 440], labels = ["Va chạm", "Hiệu ứng của rắn", "Các rule (theo thứ tự)", "KillSnake"];
      xs.forEach((x, i) => box(x, 96, i === 2 ? 128 : 112, 46, { title: labels[i], size: 11, color: [COL.orange, COL.cyan, COL.yellow, COL.red][i], glow: 4 }));
      for (let i = 0; i < 3; i++) arrow(xs[i] + (i === 2 ? 128 : 112), 119, xs[i + 1] - 2, 119, { color: COL.dim });
      txt(sc === 0 ? "Tình huống 1: rắn có khiên đâm tường" : "Tình huống 2: rắn không có hiệu ứng, cắn thân (chế độ Cổ điển)", 20, 40, { color: COL.text, size: 12, bold: true });
      const p = phase(tt, [700, 900, 900, 2700], false);
      const stops = sc === 0 ? 1 : 3;
      const seq = [[76, 206], [206, 364], [364, 496]];
      if (p.i >= 1) { const j = Math.min(p.i - 1, stops - 1); const f = p.i - 1 >= stops ? 1 : p.f;
        for (let q = 0; q < j; q++) packet(seq[q][0], 160, seq[q][1], 160, 1, "", COL.dim, { alpha: .3 });
        packet(seq[j][0], 160, seq[j][1], 160, f, sc === 0 ? "Wall" : "Self", COL.orange); }
      if (sc === 0) {
        if (p.i >= 2) { txt("ShieldEffect.OnCollision → true", 206, 190, { align: "center", mono: true, size: 10.5, color: COL.green });
          para("NextHead = Head (đứng yên), khiên vỡ, bất tử 2 giây. Dừng chuỗi: rule không được hỏi, rắn không chết.", 150, 215, 260, { size: 11, color: COL.dim }); }
      } else {
        if (p.i >= 2) txt("không có hiệu ứng nào", 206, 190, { align: "center", size: 10.5, color: COL.dim });
        if (p.i >= 3) { txt("ClassicRule.OnCollision(Self) → false", 364, 210, { align: "center", mono: true, size: 10.5, color: COL.dim });
          txt("(chỉ nhận va chạm Wall)", 364, 228, { align: "center", size: 10, color: COL.dim }); txt("rắn chết", 496, 170, { align: "center", color: COL.red, size: 12, bold: true }); }
      }
      caption("Thêm loại hiệu ứng hay chế độ mới: không sửa HandleCollision", { y: 288 });
    } },
  { at: "GameEngine", m: "Tick", from: "GameEngine", call: "bước 3: sắp ăn", also: ["Food"], hl: [["// 3. Rắn nào sắp ăn mồi", "frozen.Contains(s) || s.PendingGrowth"]],
    text: `<b>Bước 3.</b> Ghi lại rắn nào có <code>NextHead</code> trùng một quả mồi vào từ điển <code>eaten</code> (chưa ăn ngay).
      Hàm cục bộ <code>KeepsTail</code> trả lời: tick này đuôi rắn có <b>đứng yên</b> không? Có, nếu rắn bị đóng băng, còn đốt chờ mọc, hoặc sắp ăn
      mồi làm dài. Thông tin này cần cho bước 4: đuôi đứng yên thì ô đuôi vẫn là chướng ngại.`,
    scene: t => {
      const b = Bd(20, 50, 12, 7, 26); board(b);
      const p = phase(t, [900, 1300, 1300, 1600]);
      const body = p.i < 3 ? [[5, 3], [4, 3], [3, 3]] : [[6, 3], [5, 3], [4, 3], [3, 3]];
      snake(b, body, SN[0]);
      if (p.i < 3) food(b, [6, 3], "normal", t);
      if (p.i >= 1 && p.i < 3) { outline(b, [6, 3], COL.yellow, { off: -t / 30 }); txt("eaten[rắn] = mồi", 360, 80, { mono: true, size: 12, color: COL.yellow, bold: true }); }
      if (p.i >= 2) { outline(b, [3, 3], COL.green, { off: -t / 30, dash: false }); txt("KeepsTail(rắn) = true", 360, 110, { mono: true, size: 12, color: COL.green, bold: true });
        para("đuôi đứng yên ở tick này, nên ô đuôi vẫn bị chiếm", 360, 134, 180, { size: 11, color: COL.dim }); }
      if (p.i === 3) txt("dài 3 → 4", 360, 190, { size: 13, color: COL.yellow, bold: true });
      caption("Ăn mồi: đầu tiến lên, đuôi giữ nguyên, rắn dài thêm 1 đốt", { y: 288 });
    } },
  { at: "GameEngine", m: "FindBodyCollision", from: "GameEngine", call: "bước 4: hai pha", hl: ["HeadOn", "Self", "OtherBody"],
    text: `<b>Bước 4: va chạm thân và đầu, làm hai pha.</b> Pha 1 chỉ <b>tìm</b> va chạm của mọi rắn (<code>FindBodyCollision</code>) và ghi vào danh sách.
      Pha 2 mới <b>xử lý</b> (gọi <code>HandleCollision</code>). Nếu vừa tìm vừa giết, rắn xét trước chết rồi thì rắn xét sau không còn đâm vào nó:
      kết quả phụ thuộc thứ tự rắn trong danh sách. Hai pha làm mọi rắn được xét như <b>cùng di chuyển một lúc</b>. Hai đầu lao vào cùng một ô
      là <code>HeadOn</code>: cả hai cùng chết.`,
    scene: t => {
      const b = Bd(20, 50, 11, 5, 28); board(b);
      const p = phase(t, [900, 1300, 1600, 2400]);
      const blink = p.i === 3 && Math.floor(t / 160) % 2 === 0;
      snake(b, [[4, 2], [3, 2], [2, 2]], SN[0], { dead: p.i === 3, alpha: blink ? .35 : 1, label: "A" });
      snake(b, [[6, 2], [7, 2], [8, 2]], SN[1], { dead: p.i === 3, alpha: blink ? .35 : 1, label: "B" });
      if (p.i >= 1 && p.i < 3) outline(b, [5, 2], COL.red, { off: -t / 30 });
      if (p.i >= 1) txt("A.NextHead = B.NextHead = (5, 2)", 345, 70, { mono: true, size: 10.5, color: COL.text });
      if (p.i >= 2) { txt("Pha 1 · tìm:", 345, 100, { size: 12, bold: true, color: COL.yellow });
        txt("collisions =", 345, 120, { mono: true, size: 10.5, color: COL.yellow }); txt("[(A, HeadOn), (B, HeadOn)]", 345, 136, { mono: true, size: 10.5, color: COL.yellow }); }
      if (p.i >= 3) { txt("Pha 2 · xử lý từng cặp:", 345, 164, { size: 12, bold: true, color: COL.red }); txt("A chết, B chết", 345, 184, { size: 11, color: COL.red }); }
      para("Nếu tìm và giết cùng lúc: A chết trước, lúc xét B thì A không còn chắn đường, B sống. Kết quả sai và tùy thứ tự.", 20, 222, 520, { size: 11, color: COL.dim });
      caption("Tìm hết rồi mới xử lý: công bằng cho mọi rắn", { y: 288 });
    } },
  { at: "GameEngine", m: "BodyAfterMoveContains", from: "GameEngine", call: "đuổi theo đuôi", hl: ["Length - 1", "keepsTail"],
    text: `Đi vào <b>ô đuôi cũ</b> có hợp lệ không? Có, nếu tick này rắn không mọc: đầu tiến vào ô đó đúng lúc đuôi dời đi.
      <code>BodyAfterMoveContains</code> chỉ xét <code>Length − 1</code> đốt đầu khi đuôi dời đi, và xét đủ <code>Length</code> đốt khi đuôi đứng yên
      (<code>KeepsTail</code>). Ở mô phỏng, rắn dài 4 chạy vòng quanh 4 ô: tick nào đầu cũng đi vào ô đuôi mà không chết.`,
    scene: simScene({ x: 60, y: 60, cs: 40, per: 650, hold: 0, sim: { w: 6, h: 4, snakes: [{ body: [[2, 2], [3, 2], [3, 1], [2, 1]], dir: "L", ctrl: "URDLURDLURDLURDLURDL" }], steps: 16 },
      over: (b, k, t) => { const s = k.f.snakes[0]; const tail = s.body[s.body.length - 1];
        outline(b, tail, COL.green, { off: -t / 30, lw: 2.5 }); txt("ô đuôi: sẽ dời đi", cen(b, tail)[0], cen(b, tail)[1] + 30, { align: "center", color: COL.green, size: 10.5 });
        txt("Xét Length − 1 = 3 đốt", 330, 90, { size: 13, bold: true, color: COL.yellow });
        para("Đốt đuôi không tính là chướng ngại vì cùng tick đó nó rời đi. Nếu rắn vừa ăn mồi thì đuôi đứng yên và cú đi này là tự cắn.", 330, 118, 210, { size: 11, color: COL.dim });
        caption("Rắn chạy vòng tròn đuổi theo chính đuôi mình mà không chết", { y: 288 }); } }) },
  { at: "Snake", m: "MoveTo", from: "GameEngine", call: "bước 5: MoveTo()", hl: ["_body.Insert(0, newHead)", "PendingGrowth--", "_body.RemoveAt(_body.Count - 1)"],
    text: `<b>Bước 5.</b> Rắn còn sống thì di chuyển. Nếu sắp ăn mồi thì gọi <code>snake.Grow(food.Growth)</code> trước (cộng vào <code>PendingGrowth</code>),
      rồi <code>snake.MoveTo(NextHead)</code>. Thân rắn là một <code>List&lt;Point&gt;</code>, phần tử 0 là đầu. <code>MoveTo</code> chèn đầu mới vào đầu danh sách;
      nếu còn đốt chờ mọc thì chỉ trừ <code>PendingGrowth</code>, không thì xoá phần tử cuối (đuôi). Rắn được khiên đỡ ở bước 4 thì đứng yên, không ăn mồi định ăn.`,
    scene: t => {
      const grow = Math.floor(t / 5600) % 2 === 1, tt = t % 5600;
      const p = phase(tt, [1100, 1400, 1500, 1600], false);
      const b = Bd(20, 40, 10, 4, 28); board(b, { title: grow ? "PendingGrowth = 1 (vừa ăn mồi)" : "PendingGrowth = 0" });
      const before = [[4, 2], [3, 2], [2, 2]], nh = [5, 2];
      const body = p.i >= 2 ? (grow ? [nh, ...before] : [nh, ...before.slice(0, 2)]) : before;
      snake(b, body, SN[0]); if (p.i === 1) outline(b, nh, COL.yellow, { off: -t / 30 });
      if (p.i === 2 && !grow) cell(b, [2, 2], COL.red, { alpha: .5 * (1 - p.f) });
      txt("_body", 20, 178, { mono: true, size: 12, color: COL.dim });
      const items = p.i >= 1 ? [nh, ...before] : before, x0 = 74;
      items.forEach((q, j) => {
        let a = 1, cc = COL.text, x = x0 + j * 88;
        if (p.i >= 1 && j === 0) { cc = COL.yellow; if (p.i === 1) { a = ease(p.f); x = lerp(x0 - 40, x0, ease(p.f)); } }
        if (j === items.length - 1 && p.i >= 2 && !grow) { a = p.i === 2 ? 1 - p.f : 0; cc = COL.red; }
        if (a <= 0) return;
        box(x, 164, 80, 28, { title: `(${q[0]}, ${q[1]})`, mono: true, size: 11, color: cc, tcolor: cc, alpha: a });
        txt(`[${j}]`, x + 40, 204, { align: "center", mono: true, size: 9.5, color: COL.dim, alpha: a });
      });
      if (p.i >= 1) txt("Insert(0, newHead)", 74, 232, { mono: true, size: 11, color: COL.yellow });
      if (p.i >= 2) txt(grow ? "PendingGrowth-- (giữ đuôi)" : "RemoveAt(Count − 1)", 300, 232, { mono: true, size: 11, color: grow ? COL.green : COL.red });
      caption(grow ? "Đang mọc: đầu thêm vào, đuôi giữ lại → dài thêm 1" : "Không mọc: thêm đầu, bỏ đuôi → độ dài giữ nguyên", { y: 288 });
    } },
  { at: "GameEngine", m: "UpdateEffects", from: "GameEngine", call: "UpdateEffects()", also: ["TimedEffect", "LightningEffect"], hl: ["effect.OnTick(this, snake)", "effect.RemainingTicks--", "RemoveEffect(snake, effect)"],
    text: `Sau khi di chuyển, <code>UpdateEffects()</code> duyệt hiệu ứng có thời hạn trên mỗi rắn sống: gọi <code>OnTick</code>, trừ
      <code>RemainingTicks</code> đi 1, về 0 thì <code>RemoveEffect</code> (gỡ khỏi rắn, gọi <code>OnExpired</code>, tính lại tốc độ).
      Thời hạn đếm bằng <b>tick</b>, không bằng đồng hồ, nên tạm dừng hay chơi qua LAN đều không lệch. Hiệu ứng nhận ở tick này còn nguyên thời hạn.`,
    scene: (t, c) => {
      const per = 600, k = Math.floor(t / per) % 12, rem = Math.max(0, 6 - k);
      const b = Bd(20, 50, 12, 6, 24); board(b);
      const path = [[3, 2], [4, 2], [5, 2], [6, 2], [7, 2], [8, 2], [9, 2], [10, 2], [10, 3], [9, 3], [8, 3], [7, 3], [6, 3]];
      const i = k % 10; snake(b, [path[i + 2], path[i + 1], path[i]], SN[0]);
      box(330, 60, 210, 70, { color: rem ? "#ffff40" : "#333", fill: "#0b0b03" });
      txt("Tia chớp (LightningEffect)", 342, 76, { size: 11.5, bold: true, color: rem ? "#ffff40" : COL.dim });
      box(342, 88, 186, 12, { fill: "#1a1a05", color: "#444", r: 3, lw: 1 });
      if (rem) { AN.g.save(); AN.g.fillStyle = "#ffff40"; AN.g.fillRect(343, 89, 184 * rem / 6, 10); AN.g.restore(); }
      txt(`RemainingTicks = ${rem}`, 342, 116, { mono: true, size: 11, color: COL.text });
      txt(`TickCount = ${k}`, 342, 150, { mono: true, size: 11, color: COL.dim });
      if (rem === 0) { txt("→ RemoveEffect: gỡ, OnExpired()", 342, 176, { mono: true, size: 10.5, color: COL.red });
        txt("Interval tính lại: tốc độ thường", 342, 196, { size: 10.5, color: COL.dim }); }
      else txt("mỗi tick: OnTick, RemainingTicks--", 342, 176, { mono: true, size: 10.5, color: COL.yellow });
      caption("Hiệu ứng sống đúng N lần di chuyển rồi tự gỡ", { y: 288 });
    } },
  { at: "GameEngine", m: "Tick", from: "GameEngine", call: "bước 6: ăn mồi", also: ["IFoodEffect", "IGameRule", "GameForm"], hl: [["// 6. Ăn mồi", "rule.OnFoodEaten(this, snake, food);"]],
    text: `<b>Bước 6.</b> Với mỗi cặp (rắn, mồi) đã ghi ở bước 3: bỏ mồi khỏi bàn, cộng điểm <code>food.Points × GetScoreMultiplier</code>
      (mồi tia chớp nhân đôi), tăng tốc qua <code>UpdateInterval()</code>, chạy tác dụng của mồi đặc biệt <code>food.Effect?.Apply(...)</code>,
      phát event <code>FoodEaten</code> (GameForm phát tiếng ăn), rồi gọi <code>OnFoodEaten</code> của từng rule (Mọc tường thêm tường, Mồi độc thêm mồi độc…).
      Hai rắn cùng lao vào một mồi thì đã chết vì đâm đầu ở bước 4, nên không có chuyện tranh mồi.`,
    scene: t => {
      const b = Bd(20, 50, 10, 6, 26); board(b);
      const p = phase(t, [800, 500, 900, 900, 900, 900, 1600]);
      const body = p.i === 0 ? [[4, 3], [3, 3], [2, 3]] : [[5, 3], [4, 3], [3, 3], [2, 3]];
      if (p.i === 0) food(b, [5, 3], "normal", t);
      snake(b, body, SN[0]);
      if (p.i >= 1 && p.i < 4) txt("+1", cen(b, [5, 3])[0], cen(b, [5, 3])[1] - 20 - 20 * ease(Math.min(1, (p.i - 1 + p.f) / 2)), { align: "center", color: COL.yellow, size: 15, bold: true, glow: 8 });
      const chain = [["Foods.Remove(food)", COL.text], ["AddScore(snake, 1 × hệ số)", COL.yellow], ["UpdateInterval(): nhanh dần", COL.cyan], ["food.Effect?.Apply(...)", COL.violet], ["FoodEaten → GameForm 🔊", COL.orange], ["rule.OnFoodEaten(...)", COL.green]];
      chain.forEach(([s, cc], j) => { if (p.i < j + 1) return; box(310, 40 + j * 38, 232, 28, { title: s, mono: true, size: 10.5, bold: false, align: "left", color: cc, tcolor: cc, glow: p.i === j + 1 ? 10 : 0 }); });
      caption("Thứ tự trong bước 6: điểm → tốc độ → tác dụng mồi → event → rule", { y: 288 });
    } },
  { at: "FoodSpawner", m: "SpawnFood", from: "GameEngine", call: "RefillFoods()", also: ["FoodFactory"], hl: ["GetEmptyCells(game, isBlocked)", "cells[game.Random.Next(cells.Count)]", "FoodFactory.PickType", "FoodFactory.Create"],
    text: `Cuối tick, <code>RefillFoods()</code> gọi <code>FoodSpawner.Refill</code> để sinh bù cho đủ <code>FoodCount</code>. Cách chọn ô:
      lập <b>danh sách mọi ô trống</b> (không thân rắn, không mồi, không tường, không ô boss) rồi rút ngẫu nhiên một phần tử.
      Không “random rồi thử lại”, nên bàn gần kín vẫn nhanh, bàn kín hẳn thì trả <code>null</code> chứ không treo.
      Loại mồi do <code>FoodFactory.PickType</code> chọn (khoảng 15% là mồi đặc biệt).`,
    scene: (t, c) => {
      const b = Bd(20, 40, 14, 8, 22); board(b);
      const wl = [[6, 2], [6, 3], [6, 4], [10, 5], [11, 5]], body = [[4, 5], [3, 5], [2, 5], [2, 4], [2, 3]];
      walls(b, wl); snake(b, body, SN[0]); food(b, [12, 1], "normal", t);
      if (!c.empty) { c.empty = []; for (let y = 0; y < 8; y++) for (let x = 0; x < 14; x++) { const p = [x, y]; if (!AN.has(wl, p) && !AN.has(body, p) && !eq(p, [12, 1])) c.empty.push(p); } }
      const p = phase(t, [900, 1300, 1500, 2600]);
      if (p.i >= 1) for (const q of c.empty) cell(b, q, COL.green, { alpha: .12, ins: 3 });
      if (p.i >= 1) txt(`cells.Count = ${c.empty.length}`, 350, 70, { mono: true, size: 12, color: COL.green });
      const target = c.empty[37];
      if (p.i === 2) { const j = Math.floor(t / 70) % c.empty.length; outline(b, c.empty[(j * 13) % c.empty.length], COL.yellow, { dash: false });
        txt("Random.Next(cells.Count)", 350, 100, { mono: true, size: 11, color: COL.yellow }); }
      if (p.i === 3) { food(b, target, "normal", t); outline(b, target, COL.yellow, { dash: false });
        txt("→ cells[37]", 350, 100, { mono: true, size: 11, color: COL.yellow }); txt("PickType: Normal", 350, 126, { mono: true, size: 11, color: COL.text }); }
      caption("Chỉ rút một số ngẫu nhiên, luôn trúng ô trống", { y: 288 });
    } },
  { at: "GameEngine", m: "CheckGameOver", from: "GameEngine", call: "bước 7: CheckGameOver()", also: ["IGameRule", "GameForm"], hl: ["IsCooperative", "Finish("],
    text: `Sau khi sinh mồi, engine gọi <code>OnTick</code> của mọi rule (boss di chuyển, đòn đánh…), rồi <b>bước 7</b> <code>CheckGameOver()</code>:
      không còn rắn sống thì hết ván; ván chơi chung (đánh boss) chỉ hết khi mọi người chơi đều chết; nhiều rắn mà còn đúng một con thì
      con đó thắng. <code>Finish</code> không dừng ngay mà hẹn thêm khoảng <code>GameOverDelayMs</code> (2 giây) để rắn chết kịp nhấp nháy,
      rồi phát event <code>GameOver</code>: GameForm hiện chữ và đóng form.`,
    scene: (t, c) => {
      if (!c.fr) c.fr = run({ w: 14, h: 8, snakes: [{ body: [[4, 5], [3, 5], [2, 5]], dir: "R", ctrl: "RRRRUUULLLLLLDDD" }, { body: [[10, 2], [11, 2], [12, 2]], dir: "L", ctrl: "LUUUU" }], steps: 9 });
      const b = Bd(20, 40, 14, 8, 22); board(b);
      const k = pick(c.fr, t, 420, 2600), alive = k.f.snakes.filter(s => s.alive).length;
      frame(b, k.f, t, { labels: ["rắn 1", "rắn 2"] });
      txt(`rắn còn sống: ${alive}`, 350, 70, { size: 12, color: COL.text, bold: true });
      if (alive === 1) { txt("chỉ còn 1 rắn → rắn 1 thắng", 350, 96, { size: 11.5, color: COL.green });
        txt("Finish(): chờ GameOverDelayMs", 350, 120, { mono: true, size: 10.5, color: COL.dim }); }
      if (k.end && (t % (c.fr.length * 420 + 2600)) - (c.fr.length - 1) * 420 > 1100) {
        AN.g.save(); AN.g.fillStyle = "rgba(0,0,0,.65)"; AN.g.fillRect(b.x, b.y, 308, 176); AN.g.restore();
        txt("GAME OVER", b.x + 154, b.y + 80, { align: "center", color: COL.red, size: 22, bold: true, glow: 12 });
        txt("Rắn 1 chiến thắng", b.x + 154, b.y + 108, { align: "center", color: COL.text, size: 12 });
        txt("event GameOver → GameForm.OnGameOver", 350, 150, { mono: true, size: 10.5, color: COL.orange });
      }
      caption("Rắn 2 đâm tường; ván nhiều rắn còn một con là hết", { y: 288 });
    } },
  { at: "BoardControl", m: "OnPaint", from: "GameForm", call: "_board.Invalidate()", hl: ["DrawBossRuleCells(", "DrawWall(", "DrawFood(", "DrawPlannedPaths(", "DrawSnake(", "DrawBullets(", "DrawBoss(", "DrawGrid(", "DrawOverlay("],
    text: `Quay lại <code>OnTimerTick</code>: <code>_board.Invalidate()</code> báo Windows là control cần vẽ lại, Windows gọi <code>OnPaint</code>.
      <code>BoardControl</code> vẽ bằng GDI+ theo thứ tự lớp: ô cảnh báo của boss → tường → mồi → đường đi của bot → rắn → đạn → boss → lưới → chữ phủ.
      <b>Vẽ sau che vẽ trước</b>. Form bật <code>DoubleBuffered</code> nên vẽ vào bộ đệm rồi mới đưa lên màn hình, không nháy. OnPaint chỉ <b>đọc</b> engine, không sửa gì.`,
    scene: t => {
      const b = Bd(20, 40, 14, 8, 22);
      const p = phase(t, [700, 700, 700, 700, 700, 700, 700, 700, 700, 2400]);
      const n = Math.min(9, p.i);
      const layers = ["nền bàn", "ô báo trước / nguy hiểm của boss", "tường", "mồi", "đường đi bot (phím V)", "rắn", "đạn", "boss", "lưới", "chữ phủ (TẠM DỪNG…)"];
      AN.g.save(); AN.g.fillStyle = COL.board; AN.g.fillRect(b.x, b.y, 308, 176); AN.g.restore();
      if (n >= 1) for (let x = 0; x < 14; x++) cell(b, [x, 6], COL.yellow, { alpha: .25 + .15 * Math.sin(t / 120) });
      if (n >= 2) walls(b, [[4, 2], [4, 3], [9, 1]]);
      if (n >= 3) { food(b, [7, 2], "normal", t); food(b, [11, 4], "lightning", t); }
      if (n >= 4) [[6, 4], [7, 4], [7, 3]].forEach(q => dot(...cen(b, q), 2.5, SN[1], { glow: 0 }));
      if (n >= 5) { snake(b, [[5, 4], [5, 5], [6, 5], [7, 5]], SN[1]); snake(b, [[2, 1], [1, 1], [0, 1]], SN[0]); }
      if (n >= 6) food(b, [8, 1], "bullet", t);
      if (n >= 7) boss(b, [11, 1], { hp: .6 });
      if (n >= 8) { AN.g.save(); AN.g.strokeStyle = "rgba(0,255,102,.16)"; AN.g.beginPath();
        for (let i = 1; i < 14; i++) { AN.g.moveTo(b.x + i * 22 + .5, b.y); AN.g.lineTo(b.x + i * 22 + .5, b.y + 176); }
        for (let j = 1; j < 8; j++) { AN.g.moveTo(b.x, b.y + j * 22 + .5); AN.g.lineTo(b.x + 308, b.y + j * 22 + .5); } AN.g.stroke(); AN.g.restore(); }
      if (n >= 9) { AN.g.save(); AN.g.fillStyle = "rgba(0,0,0,.5)"; AN.g.fillRect(b.x, b.y, 308, 176); AN.g.restore();
        txt("TẠM DỪNG", b.x + 154, b.y + 88, { align: "center", color: COL.yellow, size: 20, bold: true, glow: 10 }); }
      layers.forEach((s, j) => txt(`${j + 1}. ${s}`, 345, 48 + j * 22, { size: 11, color: j === Math.min(9, p.i) ? COL.yellow : j <= n ? COL.text : "#3d4d40", bold: j === Math.min(9, p.i) }));
      caption("Mỗi tick vẽ lại toàn bộ bàn từ trạng thái của engine", { y: 288 });
    } },
] };

// ------------------------------------------------------------------ bài 3: bàn phím
function queueBox(x, y, items, o = {}) {
  txt(o.label || "Queue<Direction>", x, y - 12, { mono: true, size: 10.5, color: COL.dim });
  for (let i = 0; i < 3; i++) box(x + i * 46, y, 40, 36, { color: "#2f5a37", fill: "#050905", r: 4 });
  items.forEach((d, i) => txt({ U: "↑", D: "↓", L: "←", R: "→" }[d], x + i * 46 + 20, y + 19, { align: "center", size: 20, bold: true, color: COL.green, glow: 6 }));
}
function arrows(x, y, down) {
  key(x + 34, y, "↑", down === "U"); key(x, y + 32, "←", down === "L"); key(x + 34, y + 32, "↓", down === "D"); key(x + 68, y + 32, "→", down === "R");
}
const L3 = { title: "Bấm phím → rắn đổi hướng", desc: "ProcessCmdKey bắt phím, KeyboardController giữ hàng đợi tối đa 3 lệnh, engine lấy đúng một lệnh mỗi tick. Interface IController cho phép thay bàn phím bằng bot hay mạng.", steps: [
  { at: "GameForm", m: "ProcessCmdKey", from: null, call: "phím bấm", also: ["KeyboardController"], hl: ["_keyboardArrows.Enqueue(", "_keyboardWasd.Enqueue("],
    text: `WinForms gọi <code>ProcessCmdKey</code> của form <b>trước</b> khi phím tới control con, nên form bắt được cả phím mũi tên (vốn dùng để chuyển focus).
      Mũi tên thì gọi <code>_keyboardArrows.Enqueue(hướng)</code>, W A S D thì <code>_keyboardWasd.Enqueue(hướng)</code>: hai người chơi chung một bàn phím,
      mỗi người một hàng đợi. Form <b>không</b> đổi hướng rắn trực tiếp: chỉ ghi lệnh lại, engine sẽ đọc ở tick sau.`,
    scene: t => {
      const p = phase(t, [600, 900, 600, 900, 2500]);
      const down = p.i === 1 ? "U" : p.i === 3 ? "L" : null;
      arrows(30, 70, down); txt("bàn phím", 80, 150, { align: "center", color: COL.dim, size: 10.5 });
      box(170, 90, 150, 34, { title: "ProcessCmdKey(keyData)", mono: true, size: 10, color: "#7fdbca" });
      if (p.i === 1 || p.i === 3) packet(140, 104, 168, 104, p.f, "", COL.yellow);
      const items = p.i >= 2 ? (p.i >= 4 ? ["U", "L"] : ["U"]) : [];
      queueBox(360, 90, items, { label: "_keyboardArrows" });
      if (p.i === 1 || p.i === 3) packet(320, 107, 360, 107, p.f, "Enqueue", COL.yellow);
      caption("Bấm nhanh ↑ rồi ← trong cùng một tick: cả hai lệnh được giữ lại", { y: 288 });
    } },
  { at: "KeyboardController", m: "Enqueue", from: "GameForm", call: "Enqueue(hướng)", hl: ["_directions.Count >= 3", "direction == _directions.Last()", "_directions.Enqueue(direction)"],
    text: `<code>KeyboardController.Enqueue</code> giữ một <code>Queue&lt;Direction&gt;</code> với hai luật: hàng đã có <b>3 lệnh</b> thì bỏ phím mới
      (tránh dồn quá nhiều lệnh cũ); lệnh <b>trùng lệnh cuối</b> thì bỏ (giữ phím lâu làm Windows lặp phím). Nhờ hàng đợi, bấm hai phím thật nhanh
      không bị mất phím nào: mỗi phím dùng ở một tick.`,
    scene: t => {
      const seq = [["U", ["U"], "thêm"], ["U", ["U"], "trùng lệnh cuối → bỏ"], ["L", ["U", "L"], "thêm"], ["D", ["U", "L", "D"], "thêm"], ["R", ["U", "L", "D"], "đã đủ 3 → bỏ"]];
      const p = phase(t, [1300, 1300, 1300, 1300, 1300, 1500]);
      const j = Math.min(p.i, 4), [d, items, note] = seq[j];
      arrows(30, 80, p.i < 5 && p.f < .4 ? d : null);
      queueBox(250, 96, p.i < 5 ? (j === 0 ? [] : seq[j - 1][1]).concat([]) : items);
      if (p.i < 5) { if (p.f > .4) { queueBox(250, 96, items); txt(`bấm ${({ U: "↑", D: "↓", L: "←", R: "→" })[d]}: ${note}`, 250, 160, { size: 12, color: note.includes("bỏ") ? COL.red : COL.green, bold: true }); } }
      else txt("Hàng đợi: ↑ ← ↓", 250, 160, { size: 12, color: COL.green, bold: true });
      seq.forEach(([dd, , n], q) => txt(`${q + 1}. ${({ U: "↑", D: "↓", L: "←", R: "→" })[dd]}  ${n}`, 400, 60 + q * 22, { size: 10.5, color: q <= j ? (n.includes("bỏ") ? COL.red : COL.text) : "#3d4d40" }));
      caption("Tối đa 3 lệnh, bỏ lệnh trùng lệnh cuối", { y: 288 });
    } },
  { at: "KeyboardController", m: "GetDirection", from: "GameEngine", call: "GetDirection()", also: ["GameEngine"], hl: ["TryDequeue"],
    text: `Đầu mỗi tick, engine gọi <code>GetDirection</code> đúng một lần. <code>TryDequeue</code> lấy lệnh đầu hàng; hàng rỗng thì trả <code>null</code>
      và rắn giữ hướng cũ. Bấm ↑ rồi ← trong cùng một tick thì tick này rắn đi lên, tick sau rẽ trái: không mất phím, cũng không bị
      “quay đầu” vì hai lệnh bị gộp.`,
    scene: t => {
      const b = Bd(250, 40, 11, 8, 24); board(b);
      const per = 1000, k = Math.floor(t / per) % 6;
      const states = [[["U", "L"], [[4, 5], [3, 5], [2, 5]], "R", ""], [["L"], [[4, 4], [4, 5], [3, 5]], "U", "lấy ↑"], [[], [[3, 4], [4, 4], [4, 5]], "L", "lấy ←"],
        [[], [[2, 4], [3, 4], [4, 4]], "L", "hàng rỗng → null, đi thẳng"], [[], [[1, 4], [2, 4], [3, 4]], "L", "null"], [[], [[1, 4], [2, 4], [3, 4]], "L", ""]];
      const [q, body, , note] = states[k];
      queueBox(30, 90, q); snake(b, body, SN[0]);
      txt(`tick ${k}`, 30, 160, { mono: true, size: 12, color: COL.yellow, bold: true });
      if (note) txt("GetDirection(): " + note, 30, 186, { size: 11, color: COL.text });
      caption("Mỗi tick lấy đúng một lệnh ra khỏi hàng đợi", { y: 288 });
    } },
  { at: "IController", m: "GetDirection", from: "GameEngine", call: "controller.GetDirection()", also: ["KeyboardController", "AiController", "NetworkController"], hl: ["GetDirection"],
    text: `Engine chỉ biết interface <code>IController</code> với một hàm <code>GetDirection(game, snake)</code>. Ba lớp cài interface này:
      <code>KeyboardController</code> (hàng đợi phím), <code>AiController</code> (bot tự tính hướng), <code>NetworkController</code> (phím gửi tới từ máy khác qua LAN).
      Thêm một kiểu điều khiển mới không phải sửa dòng nào trong engine. Đây là <b>đa hình qua interface</b>.`,
    scene: t => {
      box(150, 40, 260, 60, { color: COL.green, fill: "#0b1a0e", glow: 8 }); txt("GameEngine.Tick()", 280, 60, { align: "center", mono: true, size: 12, color: COL.green, bold: true });
      txt("snake.Controller?.GetDirection(this, snake)", 280, 82, { align: "center", mono: true, size: 10, color: COL.dim });
      const cs = [["KeyboardController", "Queue<Direction> từ bàn phím", COL.green], ["AiController", "bot: Greedy / BFS / Hamilton", COL.violet], ["NetworkController", "phím nhận qua mạng LAN", COL.orange]];
      const k = Math.floor(t / 1600) % 3;
      cs.forEach(([n, d, cc], i) => { const x = 30 + i * 176, on = i === k;
        box(x, 180, 164, 56, { color: cc, fill: on ? "#0f1f12" : "#070c07", glow: on ? 12 : 0 });
        txt(n, x + 82, 198, { align: "center", mono: true, size: 11, bold: true, color: cc }); txt(d, x + 82, 218, { align: "center", size: 10, color: COL.dim });
        seg(x + 82, 178, 280, 102, { color: on ? cc : "#2a3a2c", dash: [4, 4], lw: on ? 2 : 1 }); });
      const x = 30 + k * 176 + 82; packet(280, 102, x, 178, ((t % 1600) / 1600) * 1.3, "Direction?", cs[k][2]);
      txt("«interface» IController", 280, 140, { align: "center", mono: true, size: 11, color: COL.text });
      caption("Một chỗ cắm, nhiều loại điều khiển", { y: 288 });
    } },
] };

// ------------------------------------------------------------------ bài 4: bot
const POCKET = [[6, 1], [7, 1], [8, 1], [9, 1], [10, 1], [11, 1], [6, 3], [7, 3], [8, 3], [9, 3], [10, 3], [11, 3], [11, 2]];
const L4 = { title: "Bot tự chơi: Greedy, BFS, Hamilton", desc: "AiController là chỗ cắm chiến lược. Greedy nhìn một bước; BFS tìm đường ngắn nhất và kiểm tra còn đường về đuôi; Hamilton đi theo chu trình phủ kín bàn.", steps: [
  { at: "AiController", m: "GetDirection", from: "GameEngine", call: "GetDirection()", also: ["IBotStrategy", "GreedyBot", "BfsBot", "HamiltonBot", "IController"], hl: ["LoaiBot.ChooseDirection"],
    text: `<code>AiController</code> cài <code>IController</code> nên engine đối xử với bot như bàn phím. Bên trong nó giữ một <code>IBotStrategy</code>
      (trường <code>LoaiBot</code>) và chỉ chuyển tiếp: <code>return LoaiBot.ChooseDirection(game, snake)</code>. Đổi độ khó chỉ là truyền chiến lược khác vào
      hàm dựng: <code>new AiController(new BfsBot())</code>. Đây là <b>mẫu Strategy</b>.`,
    scene: t => {
      box(150, 50, 260, 120, { color: COL.violet, fill: "#100a16", glow: 8 }); txt("AiController : IController", 280, 70, { align: "center", mono: true, size: 12, color: COL.violet, bold: true });
      box(190, 96, 180, 54, { color: "#555", dash: [5, 4], fill: "#050505" }); txt("IBotStrategy LoaiBot", 280, 88, { align: "center", mono: true, size: 10, color: COL.dim });
      const bs = [["GreedyBot", "Dễ", COL.green], ["BfsBot", "Trung bình", COL.cyan], ["HamiltonBot", "Khó", COL.red]];
      const k = Math.floor(t / 2000) % 3, f = (t % 2000) / 2000;
      bs.forEach(([n, d, cc], i) => { const x = 40 + i * 170; const on = i === k;
        const y = on ? lerp(220, 100, ease(Math.min(1, f * 3))) : 220, xx = on ? lerp(x, 195, ease(Math.min(1, f * 3))) : x;
        box(xx, y, 170, 44, { color: cc, fill: "#070c07", glow: on ? 12 : 0 }); txt(n, xx + 85, y + 16, { align: "center", mono: true, size: 12, bold: true, color: cc }); txt("bot " + d, xx + 85, y + 32, { align: "center", size: 10, color: COL.dim }); });
      caption("Cùng một AiController, thay chiến lược là thay cách chơi", { y: 288 });
    } },
  { at: "AiController", m: "IsSafe", from: "GreedyBot", call: "IsSafe(ô kế)", also: ["GreedyBot", "BfsBot", "BossRule"], hl: ["!game.Grid.Contains(next)", "game.Walls.Contains(next)", "DangerCells", "FoodType.Poison", "int count = keepsTail ? other.Length : other.Length - 1"],
    text: `Cả ba bot dùng chung hàm tĩnh <code>AiController.IsSafe</code> để biết ô kế có đi được không. Năm kiểm tra: (1) ra ngoài bàn; (2) tường trong bàn;
      (3) ô boss hoặc ô đang bị boss đánh; (4) mồi độc; (5) thân rắn còn sống. Ở kiểm tra 5, rắn nào sẽ dời đuôi thì bỏ đốt đuôi, giống hệt cách engine
      xét ở <code>BodyAfterMoveContains</code>, nên bot không né nhầm ô đuôi. <code>GetValidDirections</code> chỉ cho 3 hướng (bỏ hướng quay đầu).`,
    scene: t => {
      const b = Bd(30, 40, 9, 7, 30); board(b);
      walls(b, [[4, 2]]); snake(b, [[4, 3], [3, 3], [2, 3], [2, 4]], SN[0], { label: "bot" }); snake(b, [[5, 2], [5, 3], [5, 4], [6, 4]], SN[1]);
      food(b, [4, 5], "poison", t);
      const cands = [[[4, 2], "↑ tường trong bàn", false], [[5, 3], "→ thân rắn khác", false], [[4, 4], "↓ an toàn", true]];
      const p = phase(t, [900, 1100, 1100, 1100, 2400]);
      cands.forEach(([q, s, ok], i) => { if (p.i < i + 1) { outline(b, q, COL.dim, { alpha: .5 }); return; }
        (ok ? check : cross)(b, q); txt(s, 330, 80 + i * 30, { size: 12, color: ok ? COL.green : COL.red, bold: true }); });
      txt("← bị bỏ: quay đầu 180°", 330, 180, { size: 11, color: COL.dim });
      txt("Mồi độc (☠) cũng là ô không an toàn", 330, 206, { size: 11, color: COL.poison });
      caption("Bot chỉ xét 3 hướng, mỗi hướng qua 5 kiểm tra", { y: 288 });
    } },
  { at: "GreedyBot", m: "ChooseDirection", from: "AiController", call: "ChooseDirection()", also: ["AiController"], hl: ["AiController.IsSafe", "TinhKhoangCach(game, nextPos, food.Position)", "dist < minDistance || (dist == minDistance && dir == snake.Direction)"],
    text: `<b>GreedyBot (Dễ)</b>: với mỗi hướng an toàn, tính khoảng cách Manhattan <code>|dx| + |dy|</code> từ ô kế tới mồi gần nhất, chọn hướng có số nhỏ nhất.
      Bằng nhau thì ưu tiên giữ hướng đang đi cho đỡ lượn. Chế độ xuyên mép thì mỗi trục lấy <code>Math.Min(d, kích thước − d)</code>.
      Số trên các ô là khoảng cách bot tính ở mỗi tick (ô ✗ là không an toàn). Chi phí O(F + L) mỗi tick.`,
    scene: simScene({ x: 20, y: 40, cs: 22, per: 520, hold: 900, sim: { w: 14, h: 8, snakes: [{ body: [[3, 4], [2, 4], [1, 4]], dir: "R", ctrl: greedy }],
      foods: [[10, 1]], spawn: [[2, 6], [11, 6], [6, 1], [12, 3]], steps: 46 },
      over: (b, k, t, c) => { const nx = c.frames[k.i + 1]; const info = nx && nx.snakes[0].info; if (!info || !k.f.snakes[0].alive) return;
        for (const cd of info.cands) { if (!cd.ok) { cross(b, cd.p, COL.red, { alpha: .7 }); continue; } num(b, cd.p, cd.dist, cd.d === info.best ? COL.yellow : COL.text); if (cd.d === info.best) outline(b, cd.p, COL.yellow, { dash: false }); }
        txt("Mỗi tick:", 345, 64, { size: 12, bold: true, color: COL.green });
        para("xét 3 ô kế, tính khoảng cách Manhattan tới mồi gần nhất, chọn số nhỏ nhất (ô viền vàng).", 345, 86, 200, { size: 11, color: COL.dim });
        txt(`Điểm: ${k.f.snakes[0].score}`, 345, 160, { size: 13, color: COL.yellow, bold: true }); caption("GreedyBot chạy bằng chính thuật toán trong GreedyBot.cs", { y: 288 }); } }) },
  { at: "GreedyBot", m: "ChooseDirection", from: "GreedyBot", call: "chỉ nhìn một bước", hl: ["bestDir ?? snake.Direction"],
    text: `Điểm yếu của Greedy: chỉ nhìn <b>một bước</b>, không biết phía trước là ngõ cụt. Mồi nằm cuối một hẻm rộng một ô: bot lao vào ăn, tới cuối hẻm
      thì cả 3 hướng đều không an toàn. <code>bestDir</code> vẫn là <code>null</code>, bot đi thẳng (<code>bestDir ?? snake.Direction</code>) và chết.
      Đây là lý do cần <code>BfsBot</code>.`,
    scene: simScene({ x: 20, y: 50, cs: 26, per: 480, hold: 1800, title: "hẻm cụt rộng 1 ô, mồi ở cuối hẻm",
      sim: { w: 12, h: 7, walls: POCKET, snakes: [{ body: [[3, 2], [2, 2], [1, 2], [0, 2]], dir: "R", ctrl: greedy }], foods: [[10, 2]], spawn: [[2, 5]], steps: 14 },
      over: (b, k) => { if (!k.f.snakes[0].alive) { txt("cả 3 hướng đều ✗ → đi thẳng → chết", 20, 250, { color: COL.red, size: 12, bold: true }); }
        caption("Ăn được mồi nhưng không còn đường ra", { y: 288 }); } }) },
  { at: "BfsBot", m: "FindShortestPath", from: "BfsBot", call: "BFS tới mồi", also: ["BfsBot"], hl: ["var queue = new Queue<Point>()", "visited.Add(next)", "parent[next] = current", "targets.Contains(next)"],
    text: `<b>BfsBot (Trung bình)</b> tìm đường bằng <b>BFS</b>. Bắt đầu từ đầu rắn, dùng <code>Queue&lt;Point&gt;</code> lan ra từng lớp: lớp 1 là các ô cách 1 bước,
      lớp 2 cách 2 bước… Ô mồi gặp <b>đầu tiên</b> chắc chắn là mồi gần nhất, đường tìm được là ngắn nhất. <code>visited</code> (HashSet) để mỗi ô vào hàng đợi
      một lần; <code>parent</code> (Dictionary) ghi ô cha để lần ngược ra đường đi. Độ phức tạp O(W·H).`,
    scene: (t, c) => {
      const st = { w: 15, h: 8, walls: [[5, 1], [5, 2], [5, 3], [5, 4], [9, 3], [9, 4], [9, 5], [9, 6], [9, 7]], foods: [[12, 2]], snakes: [{ body: [[2, 5], [1, 5], [0, 5]], dir: "R", alive: true, pend: 0 }] };
      if (!c.r) c.r = bfs(st, st.snakes[0].body[0], "R", new Set([K(st.foods[0])]), blockedOf(st, st.snakes[0]));
      const b = Bd(20, 40, 15, 8, 22); board(b); walls(b, st.walls); food(b, st.foods[0], "normal", t); snake(b, st.snakes[0].body, SN[1]);
      const ord = c.r.order, n = ord.length, per = 55, tot = n * per + 2600, tt = t % tot, shown = Math.min(n, Math.floor(tt / per));
      const maxd = ord[n - 1][1];
      for (let i = 0; i < shown; i++) { const [q, d] = ord[i]; cell(b, q, `hsl(${120 + d * 9},90%,45%)`, { alpha: .35, ins: 2 }); num(b, q, d, COL.text, { size: 9 }); }
      if (shown === n) c.r.path.forEach((q, i) => outline(b, q, COL.yellow, { dash: false, lw: 2.2, glow: 8 }));
      txt("Queue<Point>", 360, 62, { mono: true, size: 12, color: COL.cyan, bold: true });
      txt(`đã thăm: ${shown} ô`, 360, 86, { size: 11, color: COL.text });
      txt(`lớp hiện tại: ${shown ? ord[shown - 1][1] : 0}`, 360, 106, { size: 11, color: COL.text });
      if (shown === n) { txt(`gặp mồi ở lớp ${maxd}`, 360, 136, { size: 12, color: COL.yellow, bold: true });
        txt("lần ngược parent → đường đi", 360, 156, { size: 11, color: COL.yellow }); }
      caption("Số trên ô là khoảng cách tới đầu rắn; ô viền vàng là đường ngắn nhất", { y: 288 });
    } },
  { at: "BfsBot", m: "CanReachTailAfterPath", from: "BfsBot", call: "còn đường về đuôi?", hl: ["int newLength = snake.Length + 1", "Point newHead = virtualBody[0]", "Point newTail = virtualBody[^1]", "return pathToTail is not null"],
    text: `Tìm được đường tới mồi chưa đủ. BfsBot <b>giả lập</b> thân rắn sau khi đi hết đường và ăn mồi (thân ảo dài thêm 1), rồi BFS từ đầu mới tới đuôi mới.
      Còn đường về đuôi thì an toàn: ăn xong rắn luôn có thể đi theo đuôi mình (đuôi dời đi mỗi bước nên không bao giờ kẹt). Không còn thì <b>không ăn</b>,
      chuyển sang đi theo đuôi câu giờ (<code>ChooseDirectionTowardsTail</code>). Với hẻm cụt ở bài trước, thân ảo lấp kín hẻm: không có đường về đuôi.`,
    scene: (t, c) => {
      const st = { w: 12, h: 7, walls: POCKET, foods: [[10, 2]], snakes: [{ body: [[3, 2], [2, 2], [1, 2], [0, 2]], dir: "R", alive: true, pend: 0 }] };
      const s = st.snakes[0];
      if (!c.r) { c.r = bfs(st, s.body[0], "R", new Set([K(st.foods[0])]), blockedOf(st, s)); c.tc = tailCheck(st, s, c.r.path);
        c.fr = run({ w: 12, h: 7, walls: POCKET, snakes: [{ body: s.body, dir: "R", ctrl: bfsBot }], foods: [[10, 2]], steps: 26 }); }
      const p = phase(t, [1200, 1500, 1800, 26 * 360 + 600]);
      const b = Bd(20, 50, 12, 7, 26); board(b, { title: p.i < 3 ? "phân tích trước khi đi" : "BfsBot chạy thật trên bàn này" });
      if (p.i < 3) {
        walls(b, POCKET); food(b, [10, 2], "normal", t); snake(b, s.body, SN[1], { alpha: p.i >= 1 ? .4 : 1 });
        c.r.path.forEach(q => outline(b, q, COL.yellow, { dash: false, alpha: p.i === 0 ? 1 : .4 }));
        if (p.i >= 1) snake(b, c.tc.vb, COL.cyan, { ghost: true });
        if (p.i >= 1) txt("thân ảo sau khi ăn (dài 5)", 345, 80, { size: 11.5, color: COL.cyan, bold: true });
        if (p.i >= 2) { cross(b, c.tc.vb[c.tc.vb.length - 1], COL.red); para("BFS từ đầu mới tới đuôi mới: không có đường", 345, 106, 200, { size: 11, color: COL.red });
          txt("→ không ăn mồi này", 345, 150, { size: 12, color: COL.red, bold: true }); }
        if (p.i === 0) txt("1. BFS tìm đường tới mồi ✓", 345, 80, { size: 11.5, color: COL.yellow });
      } else { const k = pick(c.fr, t - 4500, 360, 600); frame(b, k.f, t); txt(`chế độ: ${({ an: "đi ăn", duoi: "đi theo đuôi", trong: "tìm chỗ rộng" })[k.f.snakes[0].info?.mode] || "…"}`, 345, 80, { size: 12, color: COL.cyan, bold: true });
        para("Mồi ở cuối hẻm không bao giờ an toàn, bot đi vòng ngoài chờ mồi khác.", 345, 106, 200, { size: 11, color: COL.dim }); }
      caption("Chỉ ăn khi sau khi ăn vẫn còn đường về đuôi", { y: 288 });
    } },
  { at: "BfsBot", m: "ChooseMostOpenDirection", from: "BfsBot", call: "bí: chọn chỗ rộng", hl: ["CountReachableCells"],
    text: `Bí hẳn (không ăn được, không còn đường về đuôi) thì <code>ChooseMostOpenDirection</code>: với mỗi hướng an toàn, <b>flood fill</b> đếm số ô trống
      đi tới được (<code>CountReachableCells</code>), chọn hướng có nhiều ô nhất để sống lâu nhất. Bot thử ba mức nới dần: tránh vùng đầu đối thủ; bỏ vùng đầu đối thủ;
      bỏ luôn ô báo trước của boss. Không hướng nào được thì đi thẳng.`,
    scene: (t, c) => {
      const st = { w: 10, h: 8, walls: [[0, 3], [1, 3], [2, 3], [3, 3], ...[0, 1, 2, 4, 5, 6, 7].map(y => [6, y]), ...[0, 1, 2, 3, 4, 5, 6, 7].map(y => [8, y])], foods: [], snakes: [{ body: [[5, 3], [4, 3], [4, 4], [4, 5]], dir: "R", alive: true, pend: 0 }] };
      const s = st.snakes[0];
      if (!c.regions) { const bl = blockedOf(st, s); c.regions = ["U", "D", "R"].map(d => { const n = add(s.body[0], DIR[d]); const vis = []; if (inside(n, st) && !bl.has(K(n))) {
          const seen = new Set([K(n)]), q = [n]; while (q.length) { const cc = q.shift(); vis.push(cc); for (const dd of AN.ORDER) { const m = add(cc, DIR[dd]); if (inside(m, st) && !bl.has(K(m)) && !seen.has(K(m))) { seen.add(K(m)); q.push(m); } } } }
          return { d, n, vis }; }); }
      const b = Bd(20, 40, 10, 8, 24); board(b); walls(b, st.walls); snake(b, s.body, SN[1]);
      const p = phase(t, [1600, 1600, 1600, 2400]);
      const cols = [COL.pink, COL.orange, COL.green];
      c.regions.forEach((r, i) => { if (p.i < i) return; const on = p.i === i || p.i === 3;
        r.vis.forEach(q => cell(b, q, cols[i], { alpha: on ? .22 : .08, ins: 2 }));
        if (r.vis.length) num(b, r.n, r.vis.length, cols[i]); else cross(b, r.n);
        txt(`${({ U: "↑", D: "↓", R: "→" })[r.d]}  ${r.vis.length} ô`, 350, 70 + i * 26, { size: 12, color: cols[i], bold: true }); });
      if (p.i === 3) { const best = c.regions.reduce((a, r) => r.vis.length > a.vis.length ? r : a); outline(b, best.n, COL.yellow, { dash: false, lw: 3 });
        txt(`chọn ${({ U: "↑", D: "↓", R: "→" })[best.d]}: rộng nhất`, 350, 160, { size: 12, color: COL.yellow, bold: true }); }
      caption("Flood fill: đếm ô liên thông sau mỗi lựa chọn", { y: 288 });
    } },
  { at: "HamiltonBot", m: "BuildRowCycle", from: "HamiltonBot", call: "dựng chu trình", also: ["HamiltonBot"], hl: ["cells.Add(new Point(x, 0))", "y % 2 == 1", "cells.Add(new Point(0, y))"],
    text: `<b>HamiltonBot (Khó)</b> đi theo một <b>chu trình Hamilton</b>: đường khép kín qua <b>mọi ô</b> của bàn đúng một lần. Dựng khi số hàng chẵn:
      đi hết hàng 0 sang phải, các hàng sau đi zíc zắc trong cột 1..W−1, cuối cùng đi ngược lên theo cột 0 về chỗ xuất phát. Số hàng lẻ mà số cột chẵn thì đổi vai
      hàng và cột. Cả hai cạnh lẻ thì <b>không có</b> chu trình: tô bàn như bàn cờ, mỗi bước đổi màu ô nên số ô phải chẵn.`,
    scene: t => {
      const w = 8, h = 6, cyc = buildCycle(w, h), b = Bd(30, 40, w, h, 30); board(b, { title: "bàn 8 × 6" });
      const n = cyc.length, per = 120, tt = t % (n * per + 2500), k = Math.min(n, Math.floor(tt / per));
      AN.g.save(); AN.g.strokeStyle = COL.red; AN.g.lineWidth = 3; AN.g.shadowColor = COL.red; AN.g.shadowBlur = 6; AN.g.beginPath();
      for (let i = 0; i < k; i++) { const [x, y] = cen(b, cyc[i]); i ? AN.g.lineTo(x, y) : AN.g.moveTo(x, y); }
      if (k === n) AN.g.closePath(); AN.g.stroke(); AN.g.restore();
      for (let i = 0; i < k; i++) num(b, cyc[i], i, COL.text, { size: 10 });
      const b3 = Bd(380, 70, 3, 3, 30); board(b3, { title: "bàn 3 × 3: không có" });
      for (let y = 0; y < 3; y++) for (let x = 0; x < 3; x++) cell(b3, [x, y], (x + y) % 2 ? "#ddd" : "#333", { alpha: .6 });
      txt("5 ô tối, 4 ô sáng", 425, 180, { align: "center", size: 11, color: COL.dim }); txt("mỗi bước đổi màu → không khép được", 425, 198, { align: "center", size: 10.5, color: COL.dim });
      caption("Số trên ô là thứ tự trên chu trình; HamiltonBot tra nhanh bằng mảng _index", { y: 288 });
    } },
  { at: "HamiltonBot", m: "ChooseDirection", from: "AiController", call: "ChooseDirection()", hl: ["int limit = 1;", "distToTail - TailBuffer - snake.PendingGrowth", "d >= 1 && d <= limit && d > bestDistance"],
    text: `Đi đúng chu trình thì rắn <b>không bao giờ tự cắn mình</b> và lấp kín được cả bàn, nhưng chậm. Khi rắn còn ngắn (không quá nửa bàn), bot được
      <b>đi tắt</b>: nhảy tới ô xa hơn trên chu trình, miễn không vượt qua mồi và còn cách đuôi ít nhất <code>TailBuffer</code> = 3 ô. Trong 3 hướng, chọn ô an toàn
      có số bước theo chu trình lớn nhất trong <code>[1, limit]</code>. Rắn dài quá nửa bàn thì <code>limit = 1</code>: đi đúng chu trình.`,
    scene: (t, c) => {
      const w = 8, h = 6, cyc = buildCycle(w, h);
      if (!c.fr) { const spots = [[5, 4], [2, 1], [6, 2], [1, 5], [4, 3], [7, 0], [3, 2], [6, 5], [1, 1], [5, 1], [2, 4], [7, 3], [3, 5], [4, 1], [6, 4], [2, 3]];
        c.fr = run({ w, h, snakes: [{ body: [[2, 0], [1, 0], [0, 0]], dir: "R", ctrl: hamBot(cyc) }], foods: [[6, 3]], spawn: spots, steps: 140, stopWhenDead: true }); }
      const b = Bd(30, 40, w, h, 30); board(b);
      AN.g.save(); AN.g.strokeStyle = "rgba(255,42,85,.28)"; AN.g.lineWidth = 2; AN.g.beginPath();
      cyc.forEach((q, i) => { const [x, y] = cen(b, q); i ? AN.g.lineTo(x, y) : AN.g.moveTo(x, y); }); AN.g.closePath(); AN.g.stroke(); AN.g.restore();
      const k = pick(c.fr, t, 210, 2000); frame(b, k.f, t);
      const nx = c.fr[k.i + 1], info = nx && nx.snakes[0].info, s = k.f.snakes[0];
      txt(`dài ${s.body.length} / ${w * h} ô`, 310, 64, { size: 13, color: COL.green, bold: true });
      if (info) { txt(`limit = ${info.limit}`, 310, 92, { mono: true, size: 12, color: info.limit > 1 ? COL.yellow : COL.text });
        txt(info.jump > 1 ? `đi tắt ${info.jump} ô` : "đi đúng chu trình", 310, 114, { size: 12, color: info.jump > 1 ? COL.yellow : COL.dim, bold: info.jump > 1 }); }
      para("Dài quá nửa bàn: limit = 1, bám chu trình tới khi lấp kín bàn.", 310, 150, 230, { size: 11, color: COL.dim });
      caption("HamiltonBot chạy bằng chính luật trong HamiltonBot.cs (bàn 8 × 6)", { y: 288 });
    } },
  { at: "HamiltonBot", m: "CanUseCycle", from: "HamiltonBot", call: "dùng được chu trình?", also: ["BfsBot", "WallGrowRule", "PoisonRule", "PortalRule", "BossRule"], hl: ["game.Walls.Count == 0", "WallGrowRule or PoisonRule", "FoodType.Poison or FoodType.Portal", "s != snake && s.IsAlive"],
    text: `Chu trình chỉ đúng trên bàn trống, một rắn. <code>CanUseCycle</code> từ chối khi có tường trong bàn, bật Mọc tường, Mồi độc, Cổng, Đánh boss,
      có mồi độc hay mồi cổng, hoặc còn rắn khác sống. Thân rắn không nằm đúng thứ tự trên chu trình (<code>IsBodyOrdered</code>) thì thử đảo chiều chu trình.
      Không được nữa thì <b>nhường</b> cho một <code>BfsBot</code> giữ sẵn bên trong (<code>_fallback</code>): kết hợp hai chiến lược bằng composition.`,
    scene: t => {
      const conds = ["không có tường trong bàn", "không bật Mọc tường / Mồi độc / Cổng / Boss", "không có mồi độc, mồi cổng", "không còn rắn khác sống", "bàn có chu trình (không hai cạnh lẻ)", "thân nằm đúng thứ tự trên chu trình"];
      const fail = Math.floor(t / 3000) % 2 === 1;
      box(30, 40, 180, 40, { title: "HamiltonBot", mono: true, color: COL.red, glow: 8 });
      conds.forEach((s, i) => { const bad = fail && i === 0; txt((bad ? "✗ " : "✓ ") + s, 40, 104 + i * 22, { size: 11.5, color: bad ? COL.red : COL.green }); });
      const tt = (t % 3000) / 3000;
      if (!fail) { box(330, 40, 200, 40, { title: "đi theo chu trình", color: COL.red, glow: 8 }); packet(212, 60, 328, 60, tt * 1.4, "", COL.red); }
      else { box(330, 40, 200, 40, { title: "_fallback: BfsBot", mono: true, color: COL.cyan, glow: 8 }); packet(212, 60, 328, 60, tt * 1.4, "", COL.cyan);
        txt("Mọc tường vừa thêm một ô tường", 330, 100, { size: 11, color: COL.dim }); }
      caption("Không đủ điều kiện thì nhường BfsBot", { y: 288 });
    } },
] };

// ------------------------------------------------------------------ bài 5: mồi và hiệu ứng
const FOODS = [["normal", "Thường", "1 điểm, dài 1"], ["gold", "Vàng", "5 điểm, mất sau 5 giây"], ["lightning", "Tia chớp", "nhanh hơn, điểm ×2, 5 giây"],
  ["ice", "Băng", "đóng băng đối thủ 2 giây (chơi một mình: chậm lại)"], ["shield", "Khiên", "đỡ một lần va chạm"], ["ghost", "Bóng ma", "đi xuyên thân, tường, 5 giây"]];
const L5 = { title: "Mồi đặc biệt và hiệu ứng có thời hạn", desc: "FoodFactory tạo mồi, IFoodEffect chạy lúc ăn, TimedEffect là lớp cha của mọi hiệu ứng: tốc độ, điểm, đóng băng, đỡ va chạm.", steps: [
  { at: "FoodFactory", m: "PickType", from: "FoodSpawner", call: "PickType()", also: ["FoodSpawner", "GameSettings"], hl: ["random.NextDouble() >= settings.SpecialFoodChance", "settings.SpecialFoods[random.Next"],
    text: `Mỗi lần sinh mồi, <code>FoodSpawner</code> hỏi <code>FoodFactory.PickType</code>: rút <code>random.NextDouble()</code>: lớn hơn hoặc bằng
      <code>SpecialFoodChance</code> (0,15) thì là mồi thường, nhỏ hơn thì lấy ngẫu nhiên một loại trong <code>SpecialFoods</code>. Trên bàn đã có mồi đặc biệt thì
      <code>allowSpecial = false</code>: mỗi lúc chỉ một quả. Ván không bật mồi đặc biệt thì không rút số ngẫu nhiên nào, nên cùng seed thì ván lặp lại y hệt.`,
    scene: t => {
      const k = Math.floor(t / 1800), f = (t % 1800) / 1800, vals = [.62, .09, .87, .41, .12, .73], v = vals[k % vals.length];
      txt("random.NextDouble()", 30, 40, { mono: true, size: 12, color: COL.text });
      box(30, 76, 500, 26, { color: "#2f5a37", fill: "#050905", r: 4 });
      AN.g.save(); AN.g.fillStyle = COL.yellow + "44"; AN.g.fillRect(31, 77, 498 * .15, 24); AN.g.restore();
      txt("0,15", 30 + 500 * .15, 116, { align: "center", size: 10.5, color: COL.yellow });
      const shown = f < .5 ? Math.random() : v;
      const x = 30 + 500 * shown; seg(x, 70, x, 108, { color: COL.green, lw: 3 }); txt(shown.toFixed(2), x, 64, { align: "center", mono: true, size: 11, color: COL.green });
      if (f >= .5) { const sp = v < .15, type = sp ? ["lightning", "shield", "ghost", "gold", "ice"][k % 5] : "normal";
        const b = Bd(240, 150, 1, 1, 50); food(b, [0, 0], type, t);
        txt(sp ? "< 0,15 → mồi đặc biệt" : "≥ 0,15 → mồi thường", 310, 176, { size: 13, color: sp ? COL.yellow : COL.text, bold: true }); }
      caption("Khoảng 15% số lần sinh mồi ra mồi đặc biệt", { y: 288 });
    } },
  { at: "FoodFactory", m: "Create", from: "FoodFactory", call: "Create(loại, ô)", also: ["Food", "GrantEffect", "LightningEffect", "ShieldEffect", "GhostEffect", "IceFoodEffect"], hl: ["FoodType.Normal", "FoodType.Gold", "FoodType.Lightning", "FoodType.Ice", "FoodType.Shield", "FoodType.Ghost", "NotSupportedException"],
    text: `<code>FoodFactory.Create</code> là <b>mẫu Factory</b>: một biểu thức <code>switch</code> theo loại, tạo <code>Food</code> với điểm, số đốt, thời gian tồn tại
      và <code>Effect</code> (tác dụng lúc ăn). Mồi tia chớp, khiên, bóng ma dùng chung <code>GrantEffect</code> với một lambda tạo hiệu ứng; mồi băng có lớp riêng
      <code>IceFoodEffect</code>. Mồi độc, cổng, đạn do rule tự tạo nên không có nhánh ở đây (ném <code>NotSupportedException</code>).`,
    scene: t => {
      const k = Math.floor(t / 900) % (FOODS.length + 3);
      FOODS.forEach(([ty, n, d], i) => { const x = 20 + (i % 3) * 180, y = 50 + Math.floor(i / 3) * 110, on = i === k;
        box(x, y, 170, 96, { color: on ? COL.yellow : "#2f5a37", fill: on ? "#101a08" : "#070c07", glow: on ? 10 : 0 });
        food(Bd(x + 10, y + 12, 1, 1, 34), [0, 0], ty, t); txt(n, x + 54, y + 28, { size: 13, bold: true, color: AN.mix ? COL.text : COL.text });
        para(d, x + 10, y + 62, 150, { size: 10.5, color: COL.dim }); });
      caption("Một chỗ duy nhất tạo mồi: thêm loại mới chỉ thêm một nhánh switch", { y: 288 });
    } },
  { at: "GrantEffect", m: "Apply", from: "GameEngine", call: "food.Effect?.Apply()", also: ["IFoodEffect", "LightningEffect", "GameEngine"], hl: ["game.AddEffect(snake, _create())"],
    text: `Ở bước 6 của Tick, engine gọi <code>food.Effect?.Apply(this, snake, food)</code>. <code>GrantEffect.Apply</code> chỉ có một dòng:
      <code>game.AddEffect(snake, _create())</code>. Nó lưu <b>hàm tạo</b> chứ không lưu sẵn hiệu ứng, nên mỗi lần ăn có một đối tượng hiệu ứng mới, không dùng chung
      giữa các rắn. <code>AddEffect</code> gắn hiệu ứng lên rắn; rắn đã có hiệu ứng cùng loại thì chỉ <b>làm mới thời hạn</b>, không cộng dồn hai bản.`,
    scene: t => {
      const b = Bd(20, 60, 10, 5, 26); board(b);
      const p = phase(t, [900, 800, 900, 900, 2600]);
      const body = p.i === 0 ? [[4, 2], [3, 2], [2, 2]] : [[5, 2], [4, 2], [3, 2], [2, 2]];
      if (p.i === 0) food(b, [5, 2], "lightning", t);
      snake(b, body, SN[0]);
      const ch = [["food.Effect?.Apply(...)", COL.violet], ["GrantEffect: _create()", COL.violet], ["new LightningEffect(...)", "#ffff40"], ["game.AddEffect(snake, e)", COL.green]];
      ch.forEach(([s, cc], i) => { if (p.i < i + 1) return; box(310, 50 + i * 44, 230, 30, { title: s, mono: true, size: 10.5, bold: false, color: cc, tcolor: cc, glow: p.i === i + 1 ? 10 : 0 });
        if (i) arrow(425, 50 + i * 44 - 13, 425, 50 + i * 44 - 1, { color: COL.dim }); });
      if (p.i >= 4) chip(20, 220, "ϟ Tia chớp · 33 tick", "#ffff40", { size: 12, h: 24, glow: 8 });
      caption("Mồi giữ hàm tạo hiệu ứng; ăn vào mới tạo đối tượng hiệu ứng", { y: 288 });
    } },
  { at: "LightningEffect", whole: true, from: "GameEngine", call: "đọc SpeedMultiplier", also: ["TimedEffect", "GameEngine"], hl: ["SpeedFactor =", "PointsFactor =", "override double SpeedMultiplier", "override int ScoreMultiplier", "DurationTicksFor("],
    text: `<code>TimedEffect</code> khai báo sẵn các “núm” <code>virtual</code> mà engine đọc: <code>SpeedMultiplier</code> (mặc định 1), <code>ScoreMultiplier</code> (1),
      <code>Freezes</code> (false), <code>OnCollision</code> (false). Lớp con chỉ <code>override</code> núm của mình. Tia chớp: tốc độ ×0,6 (mỗi tick ngắn lại, nhanh hơn
      khoảng 1,7 lần) và điểm ×2. <code>RecalculateInterval</code> nhân dồn hệ số của mọi hiệu ứng vào <code>Interval</code>, không nhỏ hơn 20 ms. Thời hạn tính
      <code>5 / 0,6</code> giây đổi ra tick để vẫn đúng khoảng 5 giây thật.`,
    scene: t => {
      const rows = [["bình thường", 150, 1, COL.green], ["có Tia chớp", 90, 2, "#ffff40"]];
      rows.forEach(([n, iv, mul, cc], i) => { const y = 50 + i * 110, b = Bd(150, y, 16, 3, 18); board(b, { title: n });
        const k = Math.floor(t / (iv * 3)); const x0 = k % 14; snake(b, [[x0 + 2, 1], [x0 + 1, 1], [x0, 1]], cc);
        clock(80, y + 30, t, iv * 3, ""); txt(`Interval = ${iv} ms`, 80, y + 78, { align: "center", mono: true, size: 11, color: cc });
        txt(`ăn mồi: +${mul}`, 450, y + 30, { size: 13, color: cc, bold: true }); });
      caption("150 × 0,6 = 90 ms; điểm mồi × 2 (mô phỏng chậm 3 lần)", { y: 288 });
    } },
  { at: "ShieldEffect", m: "OnCollision", from: "GameEngine", call: "HandleCollision → OnCollision", also: ["InvincibleEffect", "TimedEffect"], hl: ["snake.NextHead = snake.Head", "Break(game, snake, this)", "return true"],
    text: `Khiên không hết hạn theo thời gian (<code>UntilUsed = int.MaxValue</code>), chỉ mất khi đã đỡ. Khi va chạm, engine hỏi hiệu ứng trước rule:
      <code>ShieldEffect.OnCollision</code> đặt <code>NextHead = Head</code> (rắn đứng yên ở tick này), gọi <code>Break</code> (gỡ khiên, gắn <code>InvincibleEffect</code>
      2 giây để kịp đổi hướng) và trả <code>true</code>: rule không được hỏi, rắn không chết.`,
    scene: t => {
      const b = Bd(20, 50, 11, 6, 28); board(b);
      const p = phase(t, [1300, 900, 1800, 1300, 1400]);
      const bodies = [[[8, 2], [7, 2], [6, 2]], [[9, 2], [8, 2], [7, 2]], [[10, 2], [9, 2], [8, 2]], [[10, 3], [10, 2], [9, 2]], [[10, 4], [10, 3], [10, 2]]];
      const k = p.i === 0 ? (p.f < .5 ? 0 : 1) : p.i <= 2 ? 2 : p.i === 3 ? 3 : 4;
      const blink = p.i >= 2 && Math.floor(t / 120) % 2 === 0;
      snake(b, bodies[k], SN[0], { shield: p.i < 2, alpha: blink ? .45 : 1 });
      if (p.i === 1) { outline(b, [11, 2], COL.red, { off: -t / 30 }); txt("va chạm Wall", 345, 70, { size: 12, color: COL.red, bold: true }); }
      if (p.i === 2) { txt("ShieldEffect.OnCollision → true", 345, 70, { mono: true, size: 10.5, color: COL.cyan });
        txt("đứng yên: NextHead = Head", 345, 94, { size: 11.5, color: COL.text }); txt("khiên vỡ → bất tử 2 giây", 345, 116, { size: 11.5, color: COL.yellow }); }
      if (p.i >= 3) txt("đổi hướng, đi tiếp", 345, 70, { size: 12, color: COL.green, bold: true });
      caption("Khiên chặn chuỗi xử lý va chạm trước khi tới rule", { y: 288 });
    } },
  { at: "GhostEffect", m: "OnCollision", from: "GameEngine", call: "HandleCollision → OnCollision", also: ["BorderlessRule"], hl: ["CollisionType.RuleObstacle", "BorderlessRule.Wrap", "return true"],
    text: `Bóng ma xử lý theo loại va chạm: ô boss (<code>RuleObstacle</code>) trả <code>false</code> để khiên hoặc rule xử lý, không ai nhận thì vẫn chết;
      ra khỏi cạnh bàn (<code>Wall</code>) thì dùng lại <code>BorderlessRule.Wrap</code> đưa đầu sang cạnh đối diện; mọi va chạm khác (thân mình, thân rắn khác, tường,
      đối đầu) trả <code>true</code> và giữ <code>NextHead</code>: đi xuyên. Rắn khác đâm vào rắn bóng ma thì vẫn chết, vì bóng ma chỉ bảo vệ chủ.`,
    scene: simScene({ x: 20, y: 50, cs: 26, per: 380, hold: 600, sim: { w: 12, h: 6, snakes: [{ body: [[2, 2], [1, 2], [0, 2]], dir: "R", ctrl: "RRRRRRRRRRRRR" }], steps: 13 },
      over: (b, k, t) => { const other = [[6, 0], [6, 1], [6, 2], [6, 3], [6, 4]]; snake(b, other, SN[1]); const s = k.f.snakes[0]; snake(b, s.body, SN[0], { ghost: true });
        txt("rắn bóng ma đi xuyên thân rắn xanh lơ,", 345, 70, { size: 11, color: COL.ghost }); txt("ra cạnh phải thì hiện ở cạnh trái", 345, 88, { size: 11, color: COL.ghost });
        caption("Mô phỏng: đi thẳng 13 tick, không chết lần nào", { y: 288 }); } }) },
  { at: "IceFoodEffect", m: "Apply", from: "GameEngine", call: "food.Effect?.Apply()", also: ["IceEffect", "FrozenEffect"], hl: ["FrozenEffect", "IceEffect"],
    text: `Mồi băng có tác dụng khác nhau tùy ván. Còn đối thủ sống: gắn <code>FrozenEffect</code> (2 giây, <code>Freezes = true</code>) lên <b>tất cả đối thủ</b>:
      họ đứng yên, phím bị bỏ, nhưng vẫn là chướng ngại. Chơi một mình: gắn <code>IceEffect</code> lên chính mình, tốc độ ×1,5 (chậm lại) trong 5 giây, giúp thở.
      Engine không cần biết gì về băng: chỉ đọc <code>Freezes</code> ở bước 0 và <code>SpeedMultiplier</code> khi tính tốc độ.`,
    scene: t => {
      const p = phase(t, [900, 3200]);
      const b = Bd(20, 50, 12, 7, 24); board(b, { title: "nhiều rắn: đóng băng đối thủ" });
      const k = Math.floor(t / 450) % 6;
      snake(b, [[3 + k, 2], [2 + k, 2], [1 + k, 2]], SN[0], { label: "ăn băng" });
      snake(b, [[8, 5], [9, 5], [10, 5]], SN[1], { frozen: p.i === 1, label: p.i === 1 ? "❄ đứng yên" : "" });
      const b2 = Bd(340, 50, 8, 7, 24); board(b2, { title: "một mình: chậm lại" });
      const k2 = Math.floor(t / 700) % 4; snake(b2, [[2 + k2, 3], [1 + k2, 3], [k2, 3]], SN[0]);
      txt("Interval × 1,5", 436, 230, { align: "center", mono: true, size: 11, color: COL.ice });
      caption("Cùng một mồi, hai tác dụng: IceFoodEffect chọn lúc ăn", { y: 288 });
    } },
] };

// ------------------------------------------------------------------ bài 6: chế độ chơi
const L6 = { title: "Chế độ chơi cắm vào engine: IGameRule", desc: "Mỗi chế độ là một lớp cài IGameRule, chỉ viết lại các điểm móc mình cần. ModeCatalog trộn chế độ, chặn tổ hợp xung đột, xếp đúng thứ tự.", steps: [
  { at: "ModeCatalog", m: "GetBlocked", from: "ModeSelectForm", call: "GetBlocked(đã chọn)", also: ["ModeSelectForm"], hl: ["chosen.Any(c => Conflicts(c, m))"],
    text: `Bảy chế độ trộn được với nhau, trừ 5 cặp xung đột trong <code>ConflictPairs</code>: Cổ điển, Không viền, Thư giãn loại trừ nhau (cùng xử lý cạnh bàn);
      Thư giãn còn xung đột với Mồi độc và Đánh boss (Thư giãn hứa không thể thua). Mỗi lần tích, màn chọn chế độ gọi <code>ModeCatalog.GetBlocked</code> để làm mờ
      các ô không chọn chung được.`,
    scene: t => {
      const seq = [[], [1], [1, 4], [1, 4, 5], [1, 4, 5, 6]];
      const k = Math.floor(t / 1300) % (seq.length + 1), sel = new Set(seq[Math.min(k, seq.length - 1)]);
      modeWin(20, 30, { sel, flash: k < seq.length && k > 0 ? seq[k].at(-1) : undefined });
      const bl = blockedBy(sel);
      txt("GetBlocked(đã chọn) =", 345, 60, { mono: true, size: 11, color: COL.dim });
      [...bl].forEach((m, i) => txt("• " + MODES[m], 352, 84 + i * 20, { size: 11.5, color: COL.red }));
      if (!bl.size) txt("(không có)", 352, 84, { size: 11, color: COL.dim });
      caption("Tổ hợp hợp lệ: Không viền + Mọc tường + Mồi độc + Đánh boss", { y: 288 });
    } },
  { at: "ModeCatalog", m: "CreateRules", from: "ModeCatalog", call: "CreateRules()", also: ["IGameRule", "BorderlessRule", "WallGrowRule"], hl: ["Normalize(modes)", "throw new ArgumentException", "CreateRule()"],
    text: `<code>CreateRules</code> nhận các chế độ đã tích, <code>Normalize</code> bỏ trùng và xếp theo thứ tự chuẩn trong <code>All</code> (chế độ xử lý cạnh bàn trước,
      rồi Cổng, Mọc tường, Mồi độc, Đánh boss cuối). Người chơi tích theo thứ tự nào thì rule vẫn được gọi đúng thứ tự. Có cặp xung đột thì ném
      <code>ArgumentException</code>. Mỗi chế độ giữ một <code>Func&lt;IGameRule&gt;</code> như <code>() =&gt; new WallGrowRule()</code>, nên mỗi ván có đối tượng rule mới.`,
    scene: t => {
      const p = phase(t, [1200, 1400, 1600, 2400]);
      txt("tích theo thứ tự:", 30, 60, { size: 11, color: COL.dim });
      let x = 30; ["Mọc tường", "Không viền", "Mọc tường"].forEach(s => x += chip(x, 72, s, COL.cyan, { size: 11.5, h: 24 }) + 8);
      if (p.i >= 1) { txt("Normalize: bỏ trùng, xếp theo All", 30, 128, { size: 11, color: COL.dim }); x = 30; ["Không viền", "Mọc tường"].forEach(s => x += chip(x, 140, s, COL.green, { size: 11.5, h: 24 }) + 8); }
      if (p.i >= 2) { txt("Get(m).CreateRule()  →  List<IGameRule>", 30, 196, { mono: true, size: 11, color: COL.dim });
        box(30, 208, 150, 30, { title: "new BorderlessRule()", mono: true, size: 10.5, bold: false, color: COL.yellow }); box(190, 208, 150, 30, { title: "new WallGrowRule()", mono: true, size: 10.5, bold: false, color: COL.yellow }); }
      if (p.i >= 3) { arrow(350, 223, 380, 223, { color: COL.yellow }); box(384, 200, 150, 46, { title: "settings.Rules", mono: true, color: COL.green, glow: 8 }); }
      caption("Thứ tự rule quyết định ai được hỏi trước", { y: 288 });
    } },
  { at: "IGameRule", whole: true, from: "GameEngine", call: "gọi các điểm móc", also: ["GameEngine", "ClassicRule", "BorderlessRule", "WallGrowRule", "PoisonRule", "PortalRule", "BossRule"], hl: ["void OnStart(", "void OnTick(", "void OnFoodEaten(", "bool IsObstacle(", "bool IsCooperative", "Point? WrapEdge(", "bool OnCollision("],
    text: `<code>IGameRule</code> là interface có <b>cài đặt mặc định</b> (C# 8): mọi hàm đều có thân sẵn (<code>{ }</code>, <code>=&gt; false</code>, <code>=&gt; null</code>).
      Rule chỉ viết lại điểm móc mình cần: <code>ClassicRule</code> chỉ viết <code>WrapEdge</code> và <code>OnCollision</code>; <code>WallGrowRule</code> chỉ viết <code>OnFoodEaten</code>.
      Engine gọi các điểm móc ở đúng chỗ trong Tick (xem dải bên trên). Thêm điểm móc mới không bắt sửa rule cũ.`,
    scene: t => {
      const hooks = [["OnStart", "Start()", COL.violet], ["WrapEdge", "bước 2", COL.cyan], ["IsObstacle", "bước 2c", COL.boss], ["OnCollision", "HandleCollision", COL.red], ["OnFoodEaten", "bước 6", COL.yellow], ["OnTick", "cuối Tick", COL.green], ["IsCooperative", "bước 7", COL.orange]];
      seg(30, 120, 530, 120, { color: COL.line, lw: 3 }); txt("Start()", 30, 100, { size: 10, color: COL.dim }); txt("Tick()  →", 120, 100, { size: 10, color: COL.dim });
      const k = Math.floor(t / 900) % hooks.length;
      hooks.forEach(([h, w, cc], i) => { const x = 40 + i * 76, on = i === k; dot(x, 120, on ? 8 : 5, cc, { glow: on ? 14 : 4 });
        txt(h, x, 148 + (i % 2) * 34, { align: "center", mono: true, size: 10.5, color: on ? cc : COL.text, bold: on }); txt(w, x, 163 + (i % 2) * 34, { align: "center", size: 9.5, color: COL.dim }); });
      const who = { OnStart: "BossRule, PortalRule", WrapEdge: "ClassicRule, BorderlessRule, RelaxRule", IsObstacle: "BossRule (ô boss)", OnCollision: "ClassicRule, BorderlessRule, RelaxRule", OnFoodEaten: "WallGrowRule, PoisonRule, PortalRule, BossRule", OnTick: "PortalRule, BossRule", IsCooperative: "BossRule → true" }[hooks[k][0]];
      txt("rule viết lại điểm móc này:", 30, 240, { size: 11, color: COL.dim }); txt(who, 30, 258, { mono: true, size: 11, color: hooks[k][2] });
      caption("Một interface, bảy điểm móc, rule nào cần gì viết nấy", { y: 288 });
    } },
  { at: "BorderlessRule", whole: true, from: "GameEngine", call: "WrapEdge(ô ngoài)", hl: ["WrapEdge(GameEngine game, Point outside)", "new(Mod(point.X, grid.Width), Mod(point.Y, grid.Height))", "((value % size) + size) % size"],
    text: `<b>Không viền</b>: <code>WrapEdge</code> trả về <code>Wrap(ô ngoài bàn)</code>. <code>Mod</code> viết <code>((value % size) + size) % size</code> vì trong C#
      <code>-1 % 26</code> là <code>-1</code> chứ không phải <code>25</code>. Ví dụ bàn rộng 12: đi qua cạnh trái tới cột −1 thì <code>((−1 % 12) + 12) % 12 = 11</code>, xuất hiện ở cạnh phải.
      Hàm <code>static</code> nên bot (đoán đường) và bóng ma (đi xuyên mép) dùng lại được.`,
    scene: simScene({ x: 20, y: 60, cs: 24, per: 380, hold: 400, sim: { w: 12, h: 6, wrap: true, snakes: [{ body: [[3, 2], [4, 2], [5, 2]], dir: "L", ctrl: "LLLLLLLLLLLLLLLLDDDDDDDDD" }], steps: 25 },
      over: (b, k) => { const h0 = k.f.snakes[0].body[0];
        txt(`Head = (${h0[0]}, ${h0[1]})`, 326, 80, { mono: true, size: 12, color: COL.green, bold: true });
        txt("Mod(−1, 12)", 326, 110, { mono: true, size: 10.5, color: COL.yellow });
        txt("= ((−1 % 12) + 12) % 12 = 11", 326, 126, { mono: true, size: 10.5, color: COL.yellow });
        txt("Mod(6, 6) = 0", 326, 152, { mono: true, size: 10.5, color: COL.yellow });
        caption("Ra cạnh trái hiện ở cạnh phải, ra cạnh dưới hiện ở cạnh trên", { y: 288 }); } }) },
  { at: "WallGrowRule", m: "OnFoodEaten", from: "GameEngine", call: "OnFoodEaten()", also: ["FoodSpawner"], hl: ["GetEmptyCells(game, p => IsNearHead(game, p, SafeRadius))", "game.Walls.Add"],
    text: `<b>Mọc tường</b>: mỗi lần ăn mồi (trừ mồi độc) thêm một ô vào <code>game.Walls</code>, chọn ngẫu nhiên trong các ô trống <b>không</b> nằm trong vòng
      <code>SafeRadius</code> = 3 ô quanh đầu rắn nào (vùng sáng quanh đầu), để tường không mọc ngay trước mặt. Dùng lại <code>FoodSpawner.GetEmptyCells</code> với điều kiện chặn
      truyền vào bằng lambda. Bàn dần chật lại, càng chơi càng khó.`,
    scene: (t, c) => {
      if (!c.fr) { const wl = [[3, 6], [12, 1], [9, 6], [5, 1], [13, 5], [8, 3], [2, 2], [11, 4], [6, 5], [14, 3]]; let wi = 0;
        c.fr = run({ w: 16, h: 8, snakes: [{ body: [[3, 4], [2, 4], [1, 4]], dir: "R", ctrl: greedy }], foods: [[8, 4]], steps: 60,
          onEat: (st, s) => { while (wi < wl.length && (Math.abs(wl[wi][0] - s.body[0][0]) <= 3 && Math.abs(wl[wi][1] - s.body[0][1]) <= 3)) wi++; if (wi < wl.length) st.walls.push(wl[wi++]);
            const fs = [[13, 1], [2, 6], [10, 6], [6, 2], [14, 6], [1, 1], [9, 1], [4, 6]]; st.foods.push(fs[(s.score - 1) % fs.length]); } }); }
      const b = Bd(20, 40, 16, 8, 22); board(b);
      const k = pick(c.fr, t, 330, 1500); frame(b, k.f, t);
      const h = k.f.snakes[0].body[0]; AN.g.save(); AN.g.beginPath(); AN.g.rect(b.x, b.y, 16 * 22, 8 * 22); AN.g.clip(); AN.g.fillStyle = "rgba(0,255,102,.07)"; AN.g.strokeStyle = "rgba(0,255,102,.35)"; AN.g.setLineDash([3, 3]);
      AN.g.fillRect(b.x + (h[0] - 3) * 22, b.y + (h[1] - 3) * 22, 7 * 22, 7 * 22); AN.g.strokeRect(b.x + (h[0] - 3) * 22, b.y + (h[1] - 3) * 22, 7 * 22, 7 * 22); AN.g.restore();
      txt(`tường: ${k.f.walls.length}`, 384, 70, { size: 13, color: COL.wallEdge, bold: true }); txt(`điểm: ${k.f.snakes[0].score}`, 384, 94, { size: 13, color: COL.yellow, bold: true });
      para("Vùng sáng 7 × 7 quanh đầu: tường không được mọc ở đây.", 384, 124, 160, { size: 11, color: COL.dim });
      caption("Mỗi mồi ăn được thêm một ô tường", { y: 288 });
    } },
  { at: "PoisonRule", m: "OnFoodEaten", from: "GameEngine", call: "OnFoodEaten()", hl: ["game.KillSnake(snake)", "MaxPoison", "CreatePoison("],
    text: `<b>Mồi độc</b>: ăn mồi thường thì thêm một mồi độc (tối đa <code>MaxPoison</code>), cũng tránh vùng quanh đầu rắn. Ăn phải mồi độc thì
      <code>game.KillSnake(snake)</code>. Mồi độc có <code>Points = 0</code>, <code>Growth = 0</code>. Bot coi mồi độc là ô không an toàn (kiểm tra thứ 4 của <code>IsSafe</code>),
      nên bot không ăn nhầm; người chơi thì phải tự né.`,
    scene: (t, c) => {
      if (!c.fr) { const ps = [[9, 2], [6, 5], [12, 4]]; let pi = 0;
        c.fr = run({ w: 15, h: 7, snakes: [{ body: [[2, 3], [1, 3], [0, 3]], dir: "R", ctrl: "RRRRRUUURRRRRRDDDDLLL" }], foods: [[5, 3], [10, 0]], steps: 21,
          onEat: (st, s, f) => { if (pi < ps.length) st.foods.push([...ps[pi++], "poison"]); } }); }
      const b = Bd(20, 50, 15, 7, 24); board(b);
      const k = pick(c.fr, t, 380, 1800); frame(b, k.f, t);
      if (!k.f.snakes[0].alive) txt("ăn phải mồi độc → KillSnake", 20, 236, { size: 12, color: COL.poison, bold: true });
      caption("Ăn mồi thường sinh thêm mồi độc; ăn mồi độc là thua", { y: 288 });
    } },
  { at: "PortalRule", m: "OnFoodEaten", from: "GameEngine", call: "OnFoodEaten()", also: ["Snake"], hl: ["FindPartner(game, food)", "game.Foods.Remove(partner)", "snake.TeleportHead(partner.Position)"],
    text: `<b>Cổng dịch chuyển</b>: trên bàn có các cặp mồi cổng cùng <code>PairId</code> (cùng màu). Ăn một đầu thì <code>FindPartner</code> tìm đầu kia, bỏ nó khỏi bàn
      và <code>snake.TeleportHead(partner.Position)</code>: chỉ đặt <b>đầu</b> sang ô mới, các đốt khác giữ nguyên chỗ và đi theo đầu ở các tick sau. Cuối mỗi tick
      <code>OnTick</code> sinh bù cặp cổng mới.`,
    scene: (t, c) => {
      if (!c.fr) c.fr = run({ w: 15, h: 7, snakes: [{ body: [[3, 2], [2, 2], [1, 2]], dir: "R", ctrl: "RRRRRRRRRRRRRRR" }], foods: [[6, 2, "portal", 0], [9, 5, "portal", 0]], steps: 10,
        onEat: (st, s, f) => { if (f[2] === "portal") { const pi = st.foods.findIndex(q => q[2] === "portal" && q[3] === f[3]); if (pi >= 0) { const q = st.foods.splice(pi, 1)[0]; s.body[0] = [q[0], q[1]]; } } } });
      const b = Bd(20, 50, 15, 7, 24); board(b);
      const k = pick(c.fr, t, 520, 1600); frame(b, k.f, t);
      if (k.f.foods.length === 2) { const [x1, y1] = cen(b, [6, 2]), [x2, y2] = cen(b, [9, 5]); seg(x1, y1, x2, y2, { color: COL.portal[0], dash: [3, 5], alpha: .5 }); }
      caption("Đầu nhảy sang cổng kia, thân đi theo sau vài tick", { y: 288 });
    } },
] };

// ------------------------------------------------------------------ bài 7: boss
function bossBoard(t, o = {}) {
  const b = Bd(20, 40, 16, 9, 21); board(b); return b;
}
const L7 = { title: "Chế độ Đánh boss: BossRule", desc: "Boss là một rule lớn: đặt boss, máy trạng thái đòn đánh, boss di chuyển, mồi đạn, trừ máu, nổi giận. Ván chơi chung: cả đội thắng hoặc thua.", steps: [
  { at: "BossRule", m: "OnStart", from: "GameEngine", call: "OnStart()", also: ["Boss"], hl: ["new Boss(", "Phase = BossPhase.Idle", "PhaseTicksLeft = TicksFor(game, StartDelaySeconds)", "EnsureBulletFood"],
    text: `Đầu ván, <code>BossRule.OnStart</code> tạo <code>Boss</code> (khối 2 × 2, 50 máu) ở chỗ xa người chơi, đặt <code>Phase = Idle</code> chờ
      <code>StartDelaySeconds</code> = 3 giây (đổi ra tick theo <code>Interval</code> hiện tại bằng <code>TicksFor</code>), chọn hướng chéo ngẫu nhiên, rồi sinh mồi đạn.
      Bốn ô của boss là vật cản: <code>IsObstacle</code> trả <code>true</code>, đầu rắn đâm vào là va chạm <code>RuleObstacle</code>.`,
    scene: t => {
      const b = bossBoard(t); const p = phase(t, [700, 900, 900, 3000]);
      snake(b, [[3, 6], [2, 6], [1, 6]], SN[0]); snake(b, [[3, 2], [2, 2], [1, 2]], SN[1]);
      if (p.i >= 1) boss(b, [11, 3], { hp: 1 });
      if (p.i >= 2) [[7, 1], [9, 7]].forEach(q => food(b, q, "bullet", t));
      if (p.i >= 1) { txt("Boss: 50 / 50 máu", 370, 64, { size: 12, color: COL.boss, bold: true }); txt("Phase = Idle", 370, 88, { mono: true, size: 11, color: COL.text }); }
      if (p.i >= 3) txt(`bắt đầu đánh sau ${Math.max(0, 3 - Math.floor((t % 5500 - 2500) / 1000))} giây`, 370, 112, { size: 11, color: COL.yellow });
      if (p.i >= 2) txt("◆ mồi đạn", 370, 140, { size: 11, color: COL.bullet });
      caption("OnStart: đặt boss, đếm ngược, sinh mồi đạn", { y: 288 });
    } },
  { at: "BossRule", m: "MoveBoss", from: "BossRule", call: "OnTick → MoveBoss", hl: ["_dx", "_dy"],
    text: `Mỗi tick, <code>OnTick</code> làm theo thứ tự: <code>MoveBoss</code> (boss đi chéo một ô mỗi <code>MoveSeconds</code> = 0,4 giây, chạm cạnh hay tường thì bật lại),
      <code>MoveBullets</code> (đạn bay, trúng thì trừ máu), bỏ mồi nằm dưới boss và sinh bù mồi đạn, trừ <code>PhaseTicksLeft</code> để chuyển giai đoạn đòn đánh,
      rồi <code>HitSnakesInDanger</code>. Boss không bao giờ đè lên đầu rắn.`,
    scene: t => {
      const b = bossBoard(t); const k = Math.floor(t / 400);
      let x = 6, y = 2, dx = 1, dy = 1; for (let i = 0; i < k % 60; i++) { if (x + dx < 0 || x + dx > 14) dx = -dx; if (y + dy < 0 || y + dy > 7) dy = -dy; x += dx; y += dy; }
      boss(b, [x, y], { hp: .9 }); arrow(...cen(b, [x + .5, y + .5]), ...cen(b, [x + .5 + dx * 1.6, y + .5 + dy * 1.6]), { color: COL.boss, alpha: .7 });
      txt("đi chéo, chạm cạnh thì bật", 370, 70, { size: 11.5, color: COL.boss, bold: true });
      caption("MoveBoss: (_dx, _dy) đổi dấu khi chạm cạnh", { y: 288 });
    } },
  { at: "BossRule", m: "OnTick", from: "BossRule", call: "máy trạng thái đòn", also: ["IBossAttack", "LineSweepAttack", "RockFallAttack"], hl: ["PhaseTicksLeft--", "BeginWarning", "BeginAttack", "EndAttack", "HitSnakesInDanger(game)"],
    text: `Đòn đánh là một <b>máy trạng thái</b> 4 giai đoạn: <code>Idle</code> → <code>Warning</code> (1,5 giây, các ô sắp bị đánh nhấp nháy vàng) → <code>Attacking</code>
      (0,5 giây, ô đỏ: đầu rắn ở đó là chết) → <code>Cooldown</code> (1,5 giây) → <code>Warning</code>… Mỗi tick trừ <code>PhaseTicksLeft</code>, về 0 thì sang giai đoạn kế.
      Ô bị đánh do <code>IBossAttack.ChooseCells</code> chọn: <code>LineSweepAttack</code> quét hàng/cột, <code>RockFallAttack</code> rơi đá đón đầu rắn. Các đòn thay phiên vòng tròn.`,
    scene: t => {
      const ph = [["Idle", 1600, COL.dim], ["Warning", 1800, COL.yellow], ["Attacking", 900, COL.red], ["Cooldown", 1400, COL.cyan]];
      const tot = ph.reduce((a, q) => a + q[1], 0), tt = t % tot; let i = 0, acc = 0; while (tt >= acc + ph[i][1]) { acc += ph[i][1]; i++; }
      const b = Bd(20, 40, 14, 9, 22); board(b); boss(b, [10, 3], { hp: .7 }); snake(b, [[5, 2], [4, 2], [3, 2]], SN[0]);
      const row = 6;
      if (i === 1) for (let x = 0; x < 14; x++) cell(b, [x, row], COL.yellow, { alpha: .2 + .25 * (Math.floor(t / 150) % 2) });
      if (i === 2) for (let x = 0; x < 14; x++) cell(b, [x, row], COL.danger, { alpha: .65, glow: 10 });
      const cx0 = 450, cy0 = 140, R = 62;
      ph.forEach(([n, , cc], j) => { const a = -Math.PI / 2 + j * Math.PI / 2, x = cx0 + R * Math.cos(a), y = cy0 + R * Math.sin(a), on = j === i;
        box(x - 42, y - 14, 84, 28, { title: n, mono: true, size: 11, color: on ? cc : "#2f5a37", tcolor: on ? cc : COL.dim, glow: on ? 12 : 0, fill: on ? "#111a0f" : "#070c07" }); });
      for (let j = 0; j < 4; j++) { const a1 = -Math.PI / 2 + j * Math.PI / 2 + .45, a2 = a1 + Math.PI / 2 - .9;
        arrow(cx0 + R * Math.cos(a1), cy0 + R * Math.sin(a1), cx0 + R * Math.cos(a2), cy0 + R * Math.sin(a2), { color: COL.dim, alpha: .6 }); }
      txt("LineSweepAttack: quét hàng 6", 340, 250, { size: 11, color: COL.text });
      caption("Báo trước bằng ô vàng, rồi mới đánh ô đỏ: người chơi có thời gian né", { y: 288 });
    } },
  { at: "BossRule", m: "HitSnakesInDanger", from: "BossRule", call: "HitSnakesInDanger()", also: ["ShieldEffect", "InvincibleEffect"], hl: ["_dangerCells.Contains(snake.Head)", "OfType<InvincibleEffect>", "ShieldEffect.Break", "game.KillSnake(snake)"],
    text: `<code>HitSnakesInDanger</code> chạy <b>sau</b> khi đổi giai đoạn, nên tick đầu của đòn đã đánh trúng. Rắn có đầu nằm trong <code>DangerCells</code>:
      đang bất tử thì bỏ qua; có khiên thì khiên vỡ (<code>ShieldEffect.Break</code>, dùng chung với va chạm thường) và được bất tử ngắn; không thì
      <code>game.KillSnake</code>. Rắn đã được khiên che trong một đòn thì không bị đòn đó đánh lại.`,
    scene: t => {
      const p = phase(t, [1300, 1300, 2600]);
      const b = Bd(20, 50, 14, 7, 24); board(b); boss(b, [11, 1], { hp: .7 });
      for (let x = 0; x < 14; x++) cell(b, [x, 4], p.i === 0 ? COL.yellow : COL.danger, { alpha: p.i === 0 ? .2 + .25 * (Math.floor(t / 150) % 2) : .6 });
      const blink = p.i === 2 && Math.floor(t / 160) % 2 === 0;
      snake(b, [[3, 4], [2, 4], [1, 4]], SN[0], { dead: p.i === 2, alpha: blink ? .35 : 1, label: "không khiên" });
      snake(b, [[8, 4], [7, 4], [6, 4]], SN[1], { shield: p.i < 2, alpha: p.i === 2 && blink ? .5 : 1, label: p.i === 2 ? "khiên vỡ, bất tử" : "có khiên" });
      caption("Cùng trúng đòn: rắn có khiên sống, rắn không khiên chết", { y: 288 });
    } },
  { at: "BossRule", m: "OnFoodEaten", from: "GameEngine", call: "ăn mồi đạn", also: ["Bullet"], hl: ["FoodType.Bullet", "new Bullet(", "DamageFor(snake)"],
    text: `Rắn ăn mồi đạn thì <code>OnFoodEaten</code> tạo một <code>Bullet</code> ở đầu rắn, bay theo hướng rắn đang đi, <code>BulletSpeed</code> = 2 ô mỗi tick.
      Sát thương <code>DamageFor(snake)</code> = <code>BulletDamage × max(1, Length / 3)</code>: rắn càng dài bắn càng mạnh. <code>MoveBullets</code> đi từng ô một để không
      bay xuyên qua boss; trúng thì <code>DamageBoss</code>, phát event <code>BossDamaged</code> (GameForm phát tiếng trúng).`,
    scene: t => {
      const p = phase(t, [900, 1600, 900, 1800]);
      const b = Bd(20, 50, 16, 7, 21); board(b);
      const hp = p.i >= 2 ? .64 : .7; boss(b, [12, 2], { hp });
      snake(b, p.i === 0 ? [[3, 3], [2, 3], [1, 3]] : [[4, 3], [3, 3], [2, 3], [1, 3]], SN[0]); if (p.i === 0) food(b, [4, 3], "bullet", t);
      if (p.i === 1) { const x = lerp(5, 11.4, p.f); const [px, py] = cen(b, [x, 3]); dot(px, py, 5, COL.bullet, { glow: 14 }); }
      if (p.i === 2) { const [px, py] = cen(b, [12, 3]); dot(px, py, 18 * (1 - p.f) + 4, COL.bullet, { alpha: 1 - p.f, glow: 20 }); txt("−3", px, py - 30, { align: "center", color: COL.red, size: 15, bold: true }); }
      txt("rắn dài 4 → sát thương 1 × max(1, 4/3) = 1", 20, 236, { size: 10.5, color: COL.dim });
      txt(p.i >= 2 ? "DamageBoss → BossDamaged 🔊" : "Bullet: 2 ô / tick", 20, 216, { size: 11, color: p.i >= 2 ? COL.orange : COL.bullet, bold: true });
      caption("Ăn mồi đạn để bắn boss", { y: 288 });
    } },
  { at: "BossRule", m: "DamageBoss", from: "BossRule", call: "DamageBoss()", also: ["Boss", "GameEngine"], hl: ["BossEnraged", "BossDefeated", "game.EndGame(attacker)"],
    text: `<code>DamageBoss</code> trừ máu. Vừa xuống dưới nửa máu thì boss <b>nổi giận</b> (<code>IsEnraged</code>, phát <code>BossEnraged</code>): báo trước ngắn lại
      (chia 1,875, ít nhất 6 tick), đi nhanh hơn 2,55 lần, hồi chiêu nhanh hơn 2,5 lần. Hết máu thì xoá ô nguy hiểm và đạn, phát <code>BossDefeated</code> rồi
      <code>game.EndGame(attacker)</code>: rule tự kết thúc ván, người bắn phát cuối là người thắng.`,
    scene: t => {
      const p = phase(t, [2200, 2000, 2600]);
      const hp = p.i === 0 ? lerp(.62, .48, p.f) : p.i === 1 ? lerp(.48, 0, p.f) : 0;
      const b = Bd(20, 50, 13, 7, 24); board(b);
      if (hp > 0) boss(b, [9, 2], { hp, enraged: hp < .5 });
      box(348, 60, 190, 16, { fill: "#200", color: "#400", r: 3 }); AN.g.save(); AN.g.fillStyle = hp < .5 ? COL.red : COL.boss; AN.g.fillRect(349, 61, 188 * hp, 14); AN.g.restore();
      txt(`máu: ${Math.round(hp * 50)} / 50`, 348, 92, { size: 12, color: COL.text, bold: true });
      if (hp < .5 && hp > 0) txt("NỔI GIẬN: đòn nhanh hơn", 348, 118, { size: 12, color: COL.red, bold: true });
      if (p.i === 2) { AN.g.save(); AN.g.fillStyle = "rgba(0,0,0,.55)"; AN.g.fillRect(b.x, b.y, 312, 168); AN.g.restore();
        txt("HẠ ĐƯỢC BOSS!", b.x + 156, b.y + 84, { align: "center", color: COL.green, size: 20, bold: true, glow: 12 }); txt("game.EndGame(attacker)", 348, 150, { mono: true, size: 11, color: COL.green }); }
      caption("Dưới nửa máu boss nổi giận; hết máu rule tự kết thúc ván", { y: 288 });
    } },
  { at: "BossRule", m: "IsCooperative", from: "GameEngine", call: "CheckGameOver đọc", also: ["GameEngine", "BfsBot"], hl: ["IsCooperative"],
    text: `<code>BossRule.IsCooperative</code> trả <code>true</code>: ván <b>chơi chung</b>. <code>CheckGameOver</code> không lấy “còn một rắn là thắng” nữa:
      một người chết thì đồng đội chơi tiếp, chỉ khi mọi người chơi (không tính bot) đều chết mới thua. Thắng chỉ khi hạ được boss. Bot BFS đọc
      <code>WarningCells</code> và <code>DangerCells</code> để né đòn, và ưu tiên đi ăn mồi đạn.`,
    scene: t => {
      const p = phase(t, [1600, 3400]);
      const b = Bd(20, 50, 14, 7, 22); board(b); boss(b, [10, 1], { hp: .55 });
      const blink = p.i === 1 && Math.floor(t / 160) % 2 === 0;
      snake(b, [[3, 5], [2, 5], [1, 5]], SN[0], { dead: p.i === 1, alpha: blink ? .35 : 1, label: "người 1" });
      const k = Math.floor(t / 450) % 6; snake(b, [[4 + k, 2], [3 + k, 2], [2 + k, 2]], SN[1], { label: "người 2" });
      txt(p.i === 1 ? "người 1 chết: ván chưa hết" : "hai người cùng đánh một boss", 360, 70, { size: 12, color: p.i ? COL.yellow : COL.green, bold: true });
      txt("hết ván khi: hạ boss, hoặc", 360, 100, { size: 11, color: COL.dim }); txt("mọi người chơi đều chết", 360, 118, { size: 11, color: COL.dim });
      caption("Ván chơi chung: cả đội thắng hoặc cả đội thua", { y: 288 });
    } },
] };

// ------------------------------------------------------------------ bài 8: LAN
function pc(x, y, name, color, o = {}) {
  box(x, y, 150, 100, { color, fill: "#070c07", glow: 6 }); box(x + 50, y + 100, 50, 8, { color, fill: "#070c07", r: 2 });
  txt(name, x + 75, y + 14, { align: "center", size: 12, bold: true, color });
  if (o.sub) txt(o.sub, x + 75, y + 32, { align: "center", size: 10, color: COL.dim, mono: true });
}
const L8 = { title: "Chơi qua mạng LAN", desc: "Máy chủ chạy engine thật, máy khách chỉ gửi phím và vẽ lại trạng thái nhận về. Gói tin là JSON, mỗi gói một dòng qua TCP. Bộ đệm làm hình mượt khi Wi-Fi giật.", steps: [
  { at: "LanLobbyForm", m: "OnHostClick", from: null, call: "Tạo phòng / Vào phòng", also: ["LanHost", "LineConnection", "LanHostSession", "LanClientSession"], hl: ["LanHost.Start"],
    text: `Trong sảnh LAN, một máy bấm <b>Tạo phòng</b>: <code>LanHost.Start(port)</code> mở <code>TcpListener</code> ở cổng 5050 và chờ. Máy kia nhập IP rồi bấm
      <b>Vào phòng</b>: <code>LineConnection.Connect(ip, port)</code> mở kết nối TCP, tạo <code>LanClientSession</code> và gửi <code>Hello</code> (kèm tên máy).
      Máy chủ nhận kết nối, tạo <code>LanHostSession</code> và trả <code>Welcome</code> cho biết khách điều khiển rắn số mấy.`,
    scene: t => {
      pc(30, 60, "Máy chủ", COL.orange, { sub: "LanHost :5050" }); pc(380, 60, "Máy khách", COL.cyan, { sub: "Connect(ip, 5050)" });
      seg(180, 110, 380, 110, { color: COL.line, lw: 2, dash: [6, 4] });
      const p = phase(t, [800, 1300, 1300, 2600]);
      if (p.i === 1) packet(380, 100, 180, 100, p.f, "Hello", COL.cyan);
      if (p.i === 2) packet(180, 124, 380, 124, p.f, "Welcome", COL.orange);
      if (p.i >= 3) { seg(180, 110, 380, 110, { color: COL.green, lw: 3 }); txt("đã kết nối TCP", 280, 96, { align: "center", color: COL.green, size: 11, bold: true }); }
      txt("TcpListener chờ khách", 105, 200, { align: "center", size: 10.5, color: COL.dim }); txt("TcpClient", 455, 200, { align: "center", size: 10.5, color: COL.dim });
      caption("Một máy làm chủ phòng, máy kia kết nối vào bằng IP", { y: 288 });
    } },
  { at: "LineConnection", m: "ReadLoop", from: "LanSession", call: "luồng nền đọc", also: ["LanMessage", "LanSession"], hl: ["ReadLine", "_inbox.Enqueue(message)", "lock"],
    text: `Mỗi gói tin là một <code>LanMessage</code> đổi sang <b>JSON</b>, ghi thành <b>một dòng</b> (kết thúc bằng xuống dòng): TCP là dòng byte liên tục, dấu xuống dòng
      cho biết một gói kết thúc ở đâu. Một <b>luồng nền</b> (<code>ReadLoop</code>) đọc từng dòng, đổi ngược JSON thành <code>LanMessage</code>, bỏ vào hàng đợi
      <code>_inbox</code> có <code>lock</code>. Luồng giao diện gọi <code>Poll()</code> theo Timer để lấy hết ra xử lý: không chạm control WinForms từ luồng khác.`,
    scene: t => {
      const msgs = ['{"Type":"Input","Move":"Up"}', '{"Type":"Ping","Time":81233}', '{"Type":"Ready"}'];
      box(20, 60, 520, 34, { color: COL.line, fill: "#050905" }); txt("socket TCP: dòng byte", 26, 50, { size: 10.5, color: COL.dim });
      const off = (t / 25) % 600;
      AN.g.save(); AN.g.beginPath(); AN.g.rect(22, 62, 516, 30); AN.g.clip();
      msgs.forEach((m, i) => { const x = 540 - ((off + i * 200) % 600) - 60; txt(m + " ⏎", x, 77, { mono: true, size: 10, color: COL.cyan }); });
      AN.g.restore();
      box(30, 130, 150, 50, { title: "ReadLoop (luồng nền)", size: 11, color: COL.violet }); arrow(105, 96, 105, 128, { color: COL.violet });
      box(220, 130, 130, 50, { title: "_inbox + lock", mono: true, size: 11, color: COL.yellow }); arrow(182, 155, 218, 155, { color: COL.yellow });
      box(390, 130, 150, 50, { title: "Poll() trên Timer", size: 11, color: COL.green }); arrow(352, 155, 388, 155, { color: COL.green });
      const k = Math.floor(t / 900) % 3; for (let i = 0; i <= k; i++) dot(240 + i * 18, 196, 6, COL.yellow);
      caption("Một gói một dòng JSON; đọc ở luồng nền, xử lý ở luồng giao diện", { y: 288 });
    } },
  { at: "LanHostSession", m: "Handle", from: "LanClientSession", call: "gói Input", also: ["NetworkController", "LanGameForm", "LanClientSession"], hl: ["LanMessageType.Input when message.Move is Direction move", "GuestInput.Enqueue(move)"],
    text: `Người chơi máy khách bấm phím: <code>LanGameForm.ProcessCmdKey</code> gọi <code>_client.SendInput(hướng)</code>, gửi gói <code>Input</code>. Máy chủ nhận,
      <code>LanHostSession.Handle</code> đẩy hướng vào <code>GuestInput</code>, là một <code>NetworkController</code>: cũng cài <code>IController</code> và có hàng đợi
      như bàn phím. Với engine trên máy chủ, rắn của khách không khác gì rắn điều khiển bằng bàn phím tại chỗ.`,
    scene: t => {
      pc(30, 40, "Máy chủ", COL.orange); pc(380, 40, "Máy khách", COL.cyan);
      const p = phase(t, [700, 1300, 900, 2600]);
      key(437, 160, "↑", p.i === 0, { w: 36, h: 30 });
      if (p.i === 1) packet(380, 90, 180, 90, p.f, "Input: Up", COL.cyan);
      box(40, 70, 130, 26, { title: "NetworkController", mono: true, size: 10, bold: false, color: COL.orange });
      if (p.i >= 2) { box(60, 104, 34, 26, { color: COL.green, fill: "#050905" }); txt("↑", 77, 118, { align: "center", size: 16, bold: true, color: COL.green }); }
      const b = Bd(220, 170, 8, 4, 16); board(b); snake(b, p.i === 3 ? [[4, 1], [4, 2], [3, 2]] : [[4, 2], [3, 2], [2, 2]], SN[1]);
      txt("rắn 2 trên engine máy chủ", 284, 250, { align: "center", size: 10, color: COL.dim });
      caption("Phím của khách đi qua mạng rồi vào cùng hàng đợi như bàn phím", { y: 288 });
    } },
  { at: "LanGameForm", m: "OnHostTick", from: "LanGameForm", call: "Timer máy chủ", also: ["GameEngine", "LanHostSession"], hl: ["host.Poll(now)", "_engine.Tick();", "host.SendState(_engine.CreateSnapshot())"],
    text: `Chỉ <b>máy chủ</b> chạy luật chơi. Mỗi tick: <code>host.Poll(now)</code> lấy phím mới nhất của khách, <code>_engine.Tick()</code> như chơi một máy, rồi
      <code>host.SendState(_engine.CreateSnapshot())</code> gửi trạng thái cả bàn cho khách. Máy khách không có random, không tự tính va chạm, nên hai máy không bao giờ
      lệch nhau: máy chủ là nguồn sự thật duy nhất.`,
    scene: t => {
      pc(30, 40, "Máy chủ", COL.orange, { sub: "GameEngine thật" }); pc(380, 40, "Máy khách", COL.cyan, { sub: "chỉ vẽ" });
      const per = 900, k = Math.floor(t / per), f = (t % per) / per;
      clock(105, 200, t, per, "");
      txt(`Tick ${k}`, 105, 250, { align: "center", mono: true, size: 11, color: COL.yellow });
      const b = Bd(403, 80, 8, 3, 13); board(b); const x = k % 6; snake(b, [[x + 2, 1], [x + 1, 1], [x, 1]], SN[0]);
      packet(180, 110, 380, 110, f * 1.3, `State #${k}`, COL.orange);
      caption("Máy chủ tick rồi gửi; máy khách nhận rồi vẽ", { y: 288 });
    } },
  { at: "GameEngine", m: "CreateSnapshot", from: "LanGameForm", call: "CreateSnapshot()", also: ["GameSnapshot"], hl: ["new SnakeSnapshot(", "new EffectSnapshot(", "new FoodSnapshot(", "var walls", "CreateSnapshot();", "return new GameSnapshot(", "snakes, foods, walls, boss"],
    text: `<code>CreateSnapshot</code> (ở file <code>GameEngine.Snapshot.cs</code>, nửa còn lại của <code>partial class GameEngine</code>) chụp lại mọi thứ cần để vẽ:
      thân và điểm từng rắn, hiệu ứng (tên lớp và số tick còn lại), mồi, tường, trạng thái boss, <code>TickCount</code>, <code>Interval</code>. <code>GameSnapshot.ToJson</code>
      đổi thành JSON bằng <code>System.Text.Json</code>. Máy khách gọi <code>ApplySnapshot</code> lên một engine “chỉ để xem” rồi đưa cho <code>BoardControl</code> vẽ như thường.`,
    scene: t => {
      const fields = [["TickCount", "128"], ["State", "Playing"], ["Interval", "120"], ["Snakes[0]", "Body [[5,3],[4,3],[3,3]] · Score 7"], ["Snakes[1]", "Body [[9,6],[9,7],[8,7]] · Effects [Shield]"], ["Foods", "[[2,1] Normal, [12,4] Lightning]"], ["Walls", "[[6,2],[6,3]]"], ["Boss", "{ Health 31, Phase Warning, … }"]];
      box(20, 30, 520, 220, { color: COL.orange, fill: "#0d0905", glow: 6 }); txt("GameSnapshot", 34, 48, { mono: true, size: 13, bold: true, color: COL.orange });
      const k = Math.floor(t / 500) % (fields.length + 4);
      fields.forEach(([a, v], i) => { if (i > k) return; txt(a, 40, 76 + i * 22, { mono: true, size: 11, color: COL.cyan }); txt(v, 150, 76 + i * 22, { mono: true, size: 11, color: COL.text }); });
      caption("Gửi trạng thái, không gửi lệnh: máy khách không cần biết luật chơi", { y: 288 });
    } },
  { at: "SnapshotBuffer", m: "Next", from: "LanGameForm", call: "Buffer.Next(now)", also: ["LanClientSession", "LanGameForm"], hl: ["_buffering", "Target", "Underruns", "CatchUpPercent"],
    text: `Qua Wi-Fi, gói tới <b>không đều</b>: lúc dồn 2–3 gói, lúc khựng. Vẽ ngay gói vừa tới thì rắn giật cục. <code>SnapshotBuffer</code> là <b>bộ đệm chống giật</b>:
      giữ sẵn <code>Target</code> gói (1–4) rồi mới phát, mỗi gói phát cách nhau đúng <code>Interval</code>. Hết gói giữa chừng (mạng khựng) thì tăng <code>Target</code> một nấc;
      chạy êm 5 giây thì giảm lại. Đầy quá thì phát nhanh hơn (75% interval) để đuổi kịp, đổi lại trễ thêm một chút.`,
    scene: t => {
      const arr = [0, 300, 380, 420, 1400, 1480, 1900, 2000, 2050, 2900, 3300, 3350, 3400, 4400, 4800];
      const per = 400, T0 = t % 5400;
      txt("gói tới (không đều)", 20, 52, { size: 11, color: COL.dim });
      seg(20, 70, 540, 70, { color: COL.line }); arr.forEach(a => { const x = 20 + a / 5400 * 520; if (a <= T0) dot(x, 70, 5, COL.orange, { glow: 6 }); });
      txt("phát ra (đều nhịp)", 20, 196, { size: 11, color: COL.dim });
      seg(20, 214, 540, 214, { color: COL.line });
      let played = 0; for (let k = 0; k * per + 500 <= T0; k++) { const x = 20 + (k * per + 500) / 5400 * 520; dot(x, 214, 5, COL.green, { glow: 6 }); played++; }
      const got = arr.filter(a => a <= T0).length, inBuf = Math.max(0, got - played);
      box(220, 110, 200, 46, { color: COL.yellow, fill: "#0d0d05" }); txt("SnapshotBuffer", 230, 122, { mono: true, size: 11, color: COL.yellow });
      for (let i = 0; i < Math.min(inBuf, 6); i++) box(230 + i * 30, 132, 24, 18, { color: COL.orange, fill: "#1a0d05", r: 3 });
      txt(`đang giữ ${inBuf} gói`, 430, 134, { size: 11, color: COL.text });
      seg(20 + T0 / 5400 * 520, 40, 20 + T0 / 5400 * 520, 230, { color: COL.yellow, alpha: .5 });
      caption("Đổi một chút độ trễ lấy chuyển động mượt", { y: 288 });
    } },
  { at: "LanSession", m: "Poll", from: "LanGameForm", call: "Poll(now)", also: ["LineConnection"], hl: ["PingIntervalMs", "TimeoutMs", "Disconnect("],
    text: `Rút dây mạng hay tắt Wi-Fi thì TCP <b>không báo ngay</b>. Vì vậy mỗi bên tự gửi <code>Ping</code> mỗi giây (<code>PingIntervalMs</code>), bên kia trả <code>Pong</code>,
      đo được độ trễ hiện trên màn chơi. Quá <code>TimeoutMs</code> = 5 giây không nhận được gì thì <code>Disconnect</code> với lời giải thích, form đóng ván và báo mất kết nối.
      Hết ván, máy chủ gửi gói <code>State</code> cuối rồi <code>Result</code>; bấm Chơi lại thì khách gửi <code>Ready</code>, đủ người thì máy chủ mở ván mới.`,
    scene: t => {
      pc(30, 50, "Máy chủ", COL.orange); pc(380, 50, "Máy khách", COL.cyan);
      const cut = (t % 9000) > 4500, tt = t % 1000, ago = ((t % 9000) - 4500) / 1000;
      seg(180, 100, 380, 100, { color: cut ? COL.red : COL.line, dash: [6, 4], lw: 2 });
      if (!cut) { if (tt < 500) packet(180, 92, 380, 92, tt / 500, "Ping", COL.orange); else packet(380, 108, 180, 108, (tt - 500) / 500, "Pong", COL.cyan);
        txt("ping 12 ms", 280, 140, { align: "center", size: 12, color: COL.green }); }
      else { cross({ x: 265, y: 85, cs: 30 }, [0, 0], COL.red); txt(`không nhận được gì: ${ago.toFixed(1)} giây`, 280, 150, { align: "center", size: 12, color: ago > 5 ? COL.red : COL.yellow, bold: true });
        if (ago > 4.5) txt("> 5 giây → Disconnect: “mất kết nối”", 280, 176, { align: "center", size: 12, color: COL.red }); }
      caption("Ping mỗi giây; im lặng 5 giây là coi như mất kết nối", { y: 288 });
    } },
] };

AN.build([L1, L2, L3, L4, L5, L6, L7, L8]);
})();
