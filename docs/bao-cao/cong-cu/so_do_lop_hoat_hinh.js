// ====================================================================================================
// Hoạt hình giải thích code (chế độ "Hoạt hình" của trang sơ đồ lớp).
// Chạy sau script chính của trang nên dùng lại các biến toàn cục: byName, pos, view, svg, vp, nodeEls,
// codeBlock, esc, docInline, select, highlight, draw, state, GROUPS, flashHint, $ ...
// Bài học (LESSONS) nằm ở file so_do_lop_bai_hoc.js, được so_do_lop.py chèn vào cùng chỗ.
// ====================================================================================================
const AN = (() => {
  const W = 560, H = 300;
  const COL = {
    bg: "#060906", board: "#09100a", line: "#2a432d", text: "#d8f5dc", dim: "#7f9a83",
    green: "#00ff66", cyan: "#00e5ff", pink: "#ff40c8", yellow: "#ffcc00", red: "#ff2a55", orange: "#ff8c42",
    violet: "#c77dff", gold: "#ffd700", ice: "#00bfff", shield: "#4169e1", ghost: "#9370db", poison: "#c85aff",
    poisonFill: "#340a46", wall: "#002e12", wallEdge: "#00b34a", dead: "#465248", boss: "#af55ff", danger: "#ff283c",
    bullet: "#00e5ff", portal: ["#00aaff", "#ebebff", "#ff7828", "#fff078"],
  };
  const SN = ["#00ff66", "#00e5ff", "#ff40c8", "#ffcc00"];
  let g = null; // context 2D, toạ độ logic 560 × 300

  // ------------------------------------------------------------------ vẽ cơ bản
  const lerp = (a, b, f) => a + (b - a) * f;
  const clamp01 = f => Math.max(0, Math.min(1, f));
  const ease = f => { f = clamp01(f); return f < .5 ? 2 * f * f : 1 - Math.pow(-2 * f + 2, 2) / 2; };
  function rr(x, y, w, h, r) { g.beginPath(); if (g.roundRect) g.roundRect(x, y, w, h, r); else g.rect(x, y, w, h); }
  function font(o) { return `${o.bold ? "700 " : ""}${o.size || 12}px ${o.mono ? "Consolas, 'Cascadia Mono', monospace" : "'Segoe UI', system-ui, sans-serif"}`; }
  function txt(s, x, y, o = {}) {
    g.save(); g.font = font(o); g.fillStyle = o.color || COL.text; g.textAlign = o.align || "left"; g.textBaseline = o.base || "middle";
    g.globalAlpha = o.alpha ?? 1; if (o.glow) { g.shadowColor = o.color || COL.text; g.shadowBlur = o.glow; }
    g.fillText(String(s), x, y); g.restore();
  }
  function tw(s, o = {}) { g.save(); g.font = font(o); const w = g.measureText(String(s)).width; g.restore(); return w; }
  // nhiều dòng, xuống dòng theo bề rộng
  function para(s, x, y, w, o = {}) {
    const lh = o.lh || (o.size || 12) * 1.35; let yy = y;
    for (const raw of String(s).split("\n")) {
      let cur = "";
      for (const word of raw.split(" ")) {
        const test = cur ? cur + " " + word : word;
        if (tw(test, o) > w && cur) { txt(cur, x, yy, o); yy += lh; cur = word; } else cur = test;
      }
      txt(cur, x, yy, o); yy += lh;
    }
    return yy;
  }
  function box(x, y, w, h, o = {}) {
    g.save(); g.globalAlpha = o.alpha ?? 1; rr(x, y, w, h, o.r ?? 6); g.fillStyle = o.fill || "#0b140c"; g.fill();
    if (o.glow) { g.shadowColor = o.color || COL.green; g.shadowBlur = o.glow; }
    g.lineWidth = o.lw || 1.4; g.strokeStyle = o.color || COL.line; if (o.dash) g.setLineDash(o.dash); g.stroke(); g.restore();
    if (o.title !== undefined) txt(o.title, x + (o.align === "left" ? 8 : w / 2), y + (o.ty ?? h / 2),
      { align: o.align || "center", color: o.tcolor || o.color || COL.text, size: o.size || 12, bold: o.bold ?? true, mono: o.mono, alpha: o.alpha });
  }
  function seg(x1, y1, x2, y2, o = {}) {
    g.save(); g.globalAlpha = o.alpha ?? 1; g.strokeStyle = o.color || COL.dim; g.lineWidth = o.lw || 1.5;
    if (o.dash) { g.setLineDash(o.dash); g.lineDashOffset = o.off || 0; }
    g.beginPath(); g.moveTo(x1, y1); g.lineTo(x2, y2); g.stroke(); g.restore();
  }
  function arrow(x1, y1, x2, y2, o = {}) {
    seg(x1, y1, x2, y2, o);
    const a = Math.atan2(y2 - y1, x2 - x1), s = o.head || 8;
    g.save(); g.globalAlpha = o.alpha ?? 1; g.fillStyle = o.color || COL.dim; g.beginPath(); g.moveTo(x2, y2);
    g.lineTo(x2 - s * Math.cos(a - .45), y2 - s * Math.sin(a - .45)); g.lineTo(x2 - s * Math.cos(a + .45), y2 - s * Math.sin(a + .45));
    g.closePath(); g.fill(); g.restore();
  }
  function dot(x, y, r, color, o = {}) {
    g.save(); g.globalAlpha = o.alpha ?? 1; g.fillStyle = color; if (o.glow !== 0) { g.shadowColor = color; g.shadowBlur = o.glow ?? 10; }
    g.beginPath(); g.arc(x, y, r, 0, Math.PI * 2); g.fill(); g.restore();
  }
  // gói tin / lời gọi chạy dọc đoạn thẳng
  function packet(x1, y1, x2, y2, f, label, color = COL.yellow, o = {}) {
    f = clamp01(f); const x = lerp(x1, x2, ease(f)), y = lerp(y1, y2, ease(f));
    if (label) {
      const w = tw(label, { size: 11, mono: true }) + 12;
      box(x - w / 2, y - 9, w, 18, { fill: "#050905", color, r: 4, glow: 8, title: label, tcolor: color, size: 11, mono: true, bold: false, alpha: o.alpha });
    } else dot(x, y, 5, color, o);
  }
  function key(x, y, label, down, o = {}) {
    const w = o.w || 30, h = o.h || 28;
    box(x, y + (down ? 2 : 0), w, h - (down ? 2 : 0), { fill: down ? "#1c3b22" : "#0d150e", color: down ? COL.green : "#3b5a40", r: 5,
      glow: down ? 10 : 0, title: label, tcolor: down ? COL.green : COL.text, size: o.size || 14, bold: true });
  }
  function chip(x, y, s, color, o = {}) {
    const w = tw(s, { size: o.size || 11, mono: o.mono }) + 14, h = o.h || 20;
    box(x, y, w, h, { fill: o.fill || "#070c07", color, r: h / 2, title: s, tcolor: o.tcolor || color, size: o.size || 11, mono: o.mono, bold: o.bold ?? false, alpha: o.alpha, glow: o.glow });
    return w;
  }
  function win(x, y, w, h, title, color, o = {}) {
    g.save(); g.globalAlpha = o.alpha ?? 1;
    rr(x, y, w, h, 6); g.fillStyle = "#0a110b"; g.fill(); g.shadowColor = color; g.shadowBlur = o.glow ?? 12; g.strokeStyle = color; g.lineWidth = 1.5; g.stroke();
    g.shadowBlur = 0; g.fillStyle = color + "33"; g.fillRect(x + 1, y + 1, w - 2, 20);
    g.restore();
    txt(title, x + 8, y + 11, { color, size: 11, bold: true, alpha: o.alpha });
    txt("✕", x + w - 12, y + 11, { color: COL.dim, size: 10, align: "center", alpha: o.alpha });
  }
  function caption(s, o = {}) { txt(s, W / 2, o.y ?? H - 12, { align: "center", color: o.color || COL.dim, size: o.size || 11.5, bold: o.bold }); }
  function title(s, color = COL.green) { txt(s, 14, 16, { color, size: 13, bold: true, glow: 6 }); }

  // ------------------------------------------------------------------ bàn chơi
  const Bd = (x, y, w, h, cs) => ({ x, y, w, h, cs });
  const cen = (b, p) => [b.x + (p[0] + .5) * b.cs, b.y + (p[1] + .5) * b.cs];
  function board(b, o = {}) {
    g.save(); g.fillStyle = COL.board; g.fillRect(b.x, b.y, b.w * b.cs, b.h * b.cs);
    g.strokeStyle = "rgba(0,255,102,.09)"; g.lineWidth = 1; g.beginPath();
    for (let i = 1; i < b.w; i++) { g.moveTo(b.x + i * b.cs + .5, b.y); g.lineTo(b.x + i * b.cs + .5, b.y + b.h * b.cs); }
    for (let j = 1; j < b.h; j++) { g.moveTo(b.x, b.y + j * b.cs + .5); g.lineTo(b.x + b.w * b.cs, b.y + j * b.cs + .5); }
    g.stroke(); g.strokeStyle = o.edge || COL.green; g.shadowColor = o.edge || COL.green; g.shadowBlur = 6; g.lineWidth = 1.5;
    g.strokeRect(b.x - .5, b.y - .5, b.w * b.cs + 1, b.h * b.cs + 1); g.restore();
    if (o.title) txt(o.title, b.x, b.y - 9, { color: o.tcolor || COL.dim, size: 11, bold: true });
  }
  function cell(b, p, color, o = {}) {
    const ins = o.ins ?? 1.5;
    g.save(); g.globalAlpha = o.alpha ?? 1; g.fillStyle = color;
    if (o.glow) { g.shadowColor = o.gcolor || color; g.shadowBlur = o.glow; }
    g.fillRect(b.x + p[0] * b.cs + ins, b.y + p[1] * b.cs + ins, b.cs - 2 * ins, b.cs - 2 * ins); g.restore();
  }
  function outline(b, p, color, o = {}) {
    const ins = o.ins ?? 1.5;
    g.save(); g.globalAlpha = o.alpha ?? 1; g.strokeStyle = color; g.lineWidth = o.lw || 2; if (o.dash !== false) g.setLineDash(o.dash || [4, 3]);
    g.lineDashOffset = o.off || 0; g.shadowColor = color; g.shadowBlur = o.glow ?? 6;
    g.strokeRect(b.x + p[0] * b.cs + ins, b.y + p[1] * b.cs + ins, b.cs - 2 * ins, b.cs - 2 * ins); g.restore();
  }
  function cross(b, p, color = COL.red, o = {}) {
    const [x, y] = cen(b, p), s = b.cs * .32;
    g.save(); g.globalAlpha = o.alpha ?? 1; g.strokeStyle = color; g.lineWidth = 3; g.shadowColor = color; g.shadowBlur = 8; g.lineCap = "round";
    g.beginPath(); g.moveTo(x - s, y - s); g.lineTo(x + s, y + s); g.moveTo(x + s, y - s); g.lineTo(x - s, y + s); g.stroke(); g.restore();
  }
  function check(b, p, color = COL.green, o = {}) {
    const [x, y] = cen(b, p), s = b.cs * .3;
    g.save(); g.globalAlpha = o.alpha ?? 1; g.strokeStyle = color; g.lineWidth = 3; g.shadowColor = color; g.shadowBlur = 8; g.lineCap = "round";
    g.beginPath(); g.moveTo(x - s, y); g.lineTo(x - s * .2, y + s * .8); g.lineTo(x + s, y - s * .7); g.stroke(); g.restore();
  }
  function num(b, p, s, color = COL.text, o = {}) { const [x, y] = cen(b, p); txt(s, x, y + .5, { align: "center", color, size: o.size || Math.max(9, b.cs * .42), bold: true, mono: true, alpha: o.alpha }); }
  const mix = (hex, f) => { const n = parseInt(hex.slice(1), 16); const r = n >> 16, gg = n >> 8 & 255, bb = n & 255;
    return `rgb(${Math.round(r + (255 - r) * f)},${Math.round(gg + (255 - gg) * f)},${Math.round(bb + (255 - bb) * f)})`; };
  function snake(b, body, color, o = {}) {
    const dead = o.dead, base = dead ? COL.dead : color;
    for (let i = body.length - 1; i >= 0; i--) {
      const head = i === 0;
      cell(b, body[i], head ? mix(base, .45) : base, { glow: dead ? 0 : head ? 10 : 5, gcolor: base, alpha: o.alpha ?? (o.ghost ? .45 : 1), ins: head ? 1 : 2 });
    }
    if (o.frozen) for (const p of body) cell(b, p, "#bfefff", { alpha: .35, ins: 2 });
    if (o.shield && body.length) { const [x, y] = cen(b, body[0]);
      g.save(); g.strokeStyle = COL.cyan; g.lineWidth = 2; g.shadowColor = COL.cyan; g.shadowBlur = 10; g.beginPath(); g.arc(x, y, b.cs * .72, 0, Math.PI * 2); g.stroke(); g.restore(); }
    if (o.label && body.length) { const [x, y] = cen(b, body[0]); txt(o.label, x, y - b.cs * .9, { align: "center", color: dead ? COL.dim : color, size: 10.5, bold: true }); }
  }
  const FOODC = { normal: COL.red, gold: COL.gold, lightning: "#ffff40", ice: COL.ice, shield: COL.shield, ghost: COL.ghost, poison: COL.poison, bullet: COL.bullet };
  function food(b, p, type = "normal", t = 0, o = {}) {
    const [x, y] = cen(b, p), r = b.cs * .3 * (1 + .08 * Math.sin(t / 180));
    if (type === "poison") { cell(b, p, COL.poisonFill, { ins: 2 }); outline(b, p, COL.poison, { dash: false, lw: 1.5 }); txt("☠", x, y + 1, { align: "center", color: COL.poison, size: b.cs * .55 }); return; }
    if (type === "portal") { const c = COL.portal[(o.pair || 0) % 4]; g.save(); g.strokeStyle = c; g.lineWidth = 2.5; g.shadowColor = c; g.shadowBlur = 10;
      g.beginPath(); g.arc(x, y, b.cs * .32, 0, Math.PI * 2); g.stroke(); g.beginPath(); g.arc(x, y, b.cs * .15, t / 200, t / 200 + 4); g.stroke(); g.restore(); return; }
    if (type === "bullet") { const c = COL.bullet; g.save(); g.fillStyle = c; g.shadowColor = c; g.shadowBlur = 10; g.beginPath();
      g.moveTo(x, y - r); g.lineTo(x + r * .8, y); g.lineTo(x, y + r); g.lineTo(x - r * .8, y); g.closePath(); g.fill(); g.restore(); return; }
    dot(x, y, r, FOODC[type] || COL.red, { glow: 12, alpha: o.alpha });
    const sym = { gold: "5", lightning: "ϟ", ice: "❄", shield: "◆", ghost: "◌" }[type];
    if (sym) txt(sym, x, y + .5, { align: "center", color: "#061006", size: b.cs * .42, bold: true, alpha: o.alpha });
  }
  function walls(b, list) { for (const p of list) { cell(b, p, COL.wall, { ins: 1 }); outline(b, p, COL.wallEdge, { dash: false, lw: 1, glow: 0, ins: 1 }); } }
  function boss(b, p, o = {}) {
    const x = b.x + p[0] * b.cs + 2, y = b.y + p[1] * b.cs + 2, s = b.cs * 2 - 4, c = o.enraged ? COL.red : COL.boss;
    box(x, y, s, s, { fill: c + "55", color: c, glow: 14, r: 5, lw: 2 });
    dot(x + s * .32, y + s * .38, s * .09, "#fff", { glow: 0 }); dot(x + s * .68, y + s * .38, s * .09, "#fff", { glow: 0 });
    seg(x + s * .3, y + s * .7, x + s * .7, y + s * .7, { color: "#fff", lw: 2 });
    if (o.hp !== undefined) { const w = b.cs * 2.4; box(x + s / 2 - w / 2, y - 10, w, 5, { fill: "#200", color: "#400", r: 2, lw: 1 });
      g.save(); g.fillStyle = c; g.fillRect(x + s / 2 - w / 2, y - 10, w * o.hp, 5); g.restore(); }
  }
  // vẽ một khung của mô phỏng
  function frame(b, f, t, o = {}) {
    if (f.walls) walls(b, f.walls);
    if (f.foods) for (const fd of f.foods) food(b, fd, fd[2] || "normal", t, { pair: fd[3] });
    (f.snakes || []).forEach((s, i) => {
      const blink = !s.alive && Math.floor(t / 160) % 2 === 0;
      snake(b, s.body, s.color || SN[i % 4], { dead: !s.alive, alpha: blink ? .35 : 1, shield: s.shield, ghost: s.ghost, frozen: s.frozen, label: o.labels?.[i] });
    });
  }

  // ------------------------------------------------------------------ mô phỏng rắn (giống luật của GameEngine.Tick, rút gọn)
  const DIR = { U: [0, -1], D: [0, 1], L: [-1, 0], R: [1, 0] };
  const OPP = { U: "D", D: "U", L: "R", R: "L" };
  const ORDER = ["U", "D", "L", "R"]; // thứ tự enum Direction
  const eq = (a, b) => a && b && a[0] === b[0] && a[1] === b[1];
  const has = (list, p) => list.some(q => eq(q, p));
  const add = (p, d) => [p[0] + d[0], p[1] + d[1]];
  const K = p => p[0] + "," + p[1];
  const inside = (p, st) => p[0] >= 0 && p[1] >= 0 && p[0] < st.w && p[1] < st.h;
  const mod = (v, n) => ((v % n) + n) % n;
  const wrapP = (p, st) => [mod(p[0], st.w), mod(p[1], st.h)];
  const dirTo = (a, b) => ORDER.find(d => eq(add(a, DIR[d]), b));

  function run(o) {
    const st = {
      w: o.w, h: o.h, wrap: !!o.wrap, tick: 0,
      walls: (o.walls || []).map(p => [...p]), foods: (o.foods || []).map(f => [...f]), spawn: (o.spawn || []).map(f => [...f]),
      snakes: o.snakes.map((s, i) => ({ id: i, body: s.body.map(p => [...p]), dir: s.dir, alive: true, score: 0, pend: 0, ctrl: s.ctrl, mi: 0, color: s.color, info: null })),
    };
    const frames = [snapS(st)];
    for (let k = 0; k < (o.steps || 60); k++) {
      const alive = st.snakes.filter(s => s.alive);
      if (!alive.length || (o.stopWhenDead && alive.length < st.snakes.length)) break;
      for (const s of alive) {
        let d = typeof s.ctrl === "string" ? s.ctrl[s.mi++] : s.ctrl ? s.ctrl(st, s) : null;
        if (typeof s.ctrl === "string" && s.mi > s.ctrl.length) { d = null; }
        if (d && d !== "." && d !== OPP[s.dir]) s.dir = d;
        s.next = add(s.body[0], DIR[s.dir]);
        if (st.wrap && !inside(s.next, st)) s.next = wrapP(s.next, st);
      }
      const eat = new Map();
      for (const s of alive) { const f = st.foods.find(f => eq(f, s.next)); if (f) eat.set(s, f); }
      const keeps = s => s.pend > 0 || (eat.has(s) && eat.get(s)[2] !== "poison");
      const die = [];
      for (const s of alive) {
        const n = s.next;
        if (!inside(n, st) || has(st.walls, n)) { die.push(s); continue; }
        for (const o2 of alive) {
          if (o2 !== s && eq(o2.next, n)) { die.push(s); break; }
          const cnt = keeps(o2) ? o2.body.length : o2.body.length - 1;
          if (o2.body.slice(0, cnt).some(p => eq(p, n))) { die.push(s); break; }
        }
      }
      die.forEach(s => s.alive = false);
      const eaten = [];
      for (const s of alive) if (s.alive) {
        const f = eat.get(s);
        if (f) { if (f[2] !== "poison") s.pend += 1; eaten.push([s, f]); }
        s.body.unshift(s.next); if (s.pend > 0) s.pend--; else s.body.pop();
      }
      for (const [s, f] of eaten) {
        st.foods.splice(st.foods.indexOf(f), 1);
        if (f[2] === "poison") { s.alive = false; continue; }
        s.score += f[2] === "gold" ? 5 : 1;
        if (o.onEat) o.onEat(st, s, f); else if (st.spawn.length) st.foods.push(st.spawn.shift());
      }
      st.tick++;
      frames.push(snapS(st, eaten));
    }
    return frames;
  }
  function snapS(st, eaten = []) {
    return { tick: st.tick, foods: st.foods.map(f => [...f]), walls: st.walls.map(p => [...p]), ate: eaten.map(([s]) => s.id),
      snakes: st.snakes.map(s => ({ body: s.body.map(p => [...p]), dir: s.dir, alive: s.alive, score: s.score, next: s.next && [...s.next],
        info: s.info && JSON.parse(JSON.stringify(s.info)), color: s.color })) };
  }
  // khung ứng với thời điểm t: mỗi khung `per` ms, dừng `hold` ms ở khung cuối rồi lặp
  function pick(frames, t, per = 420, hold = 1500) {
    const tot = frames.length * per + hold, tt = t % tot, i = Math.min(frames.length - 1, Math.floor(tt / per));
    return { f: frames[i], i, sub: (tt - i * per) / per, end: i === frames.length - 1 };
  }
  function phase(t, durs, loop = true) {
    const tot = durs.reduce((a, b) => a + b, 0); let tt = loop ? t % tot : Math.min(t, tot - 1);
    for (let i = 0; i < durs.length; i++) { if (tt < durs[i]) return { i, f: tt / durs[i] }; tt -= durs[i]; }
    return { i: durs.length - 1, f: 1 };
  }

  // ------------------------------------------------------------------ thuật toán của bot, viết lại bằng JS để mô phỏng
  function isSafe(st, s, n) { // AiController.IsSafe (bỏ phần boss)
    if (!inside(n, st) || has(st.walls, n)) return false;
    const f = st.foods.find(f => eq(f, n));
    if (f && f[2] === "poison") return false;
    const grow = s.pend > 0 || (f && f[2] !== "poison");
    for (const o of st.snakes) {
      if (!o.alive) continue;
      const keep = o === s ? grow : o.pend > 0, cnt = keep ? o.body.length : o.body.length - 1;
      for (let i = 0; i < cnt; i++) if (eq(o.body[i], n)) return false;
    }
    return true;
  }
  const validDirs = s => ORDER.filter(d => d !== OPP[s.dir]);
  function greedy(st, s) { // GreedyBot.ChooseDirection
    const goods = st.foods.filter(f => f[2] !== "poison"); let best = null, min = Infinity; const cands = [];
    for (const d of validDirs(s)) {
      const n = add(s.body[0], DIR[d]); const ok = isSafe(st, s, n); let dist = null;
      if (ok) {
        if (!goods.length && best === null) best = d;
        for (const f of goods) { const dd = Math.abs(n[0] - f[0]) + Math.abs(n[1] - f[1]);
          if (dist === null || dd < dist) dist = dd;
          if (dd < min || (dd === min && d === s.dir)) { min = dd; best = d; } }
      }
      cands.push({ p: n, ok, dist, d });
    }
    s.info = { cands, best }; return best || s.dir;
  }
  function blockedOf(st, self, tailFree = true) {
    const set = new Set(st.walls.map(K));
    for (const f of st.foods) if (f[2] === "poison") set.add(K(f));
    for (const o of st.snakes) { if (!o.alive) continue; const cnt = (tailFree && o.pend === 0) ? o.body.length - 1 : o.body.length;
      for (let i = 0; i < cnt; i++) set.add(K(o.body[i])); }
    return set;
  }
  function bfs(st, start, dir, targets, blocked) { // BfsBot.FindShortestPath + ReconstructPath, ghi lại thứ tự thăm để vẽ
    const vis = new Set([K(start)]), par = new Map(), dist = new Map([[K(start), 0]]), q = [], order = [];
    const done = n => { const path = []; let c = n; while (!eq(c, start)) { path.unshift(c); c = par.get(K(c)); } return { path, order }; };
    const visit = (c, d) => {
      const n = add(c, DIR[d]), k = K(n);
      if (!inside(n, st) || blocked.has(k) || vis.has(k)) return null;
      vis.add(k); par.set(k, c); dist.set(k, dist.get(K(c)) + 1); order.push([n, dist.get(k), c]);
      if (targets.has(k)) return n; q.push(n); return null;
    };
    for (const d of ORDER) { if (d === OPP[dir]) continue; const hit = visit(start, d); if (hit) return done(hit); }
    while (q.length) { const c = q.shift(); for (const d of ORDER) { const hit = visit(c, d); if (hit) return done(hit); } }
    return { path: null, order };
  }
  function virtualBody(s, path) { // BfsBot.CanReachTailAfterPath: thân rắn sau khi đi hết đường và ăn mồi
    const L = s.body.length + 1, vb = [];
    for (let i = path.length - 1; i >= 0 && vb.length < L; i--) vb.push(path[i]);
    for (let i = 0; i < s.body.length && vb.length < L; i++) vb.push(s.body[i]);
    return vb;
  }
  function tailCheck(st, s, path) {
    const vb = virtualBody(s, path), head = vb[0], tail = vb[vb.length - 1];
    const blocked = blockedOf(st, s); for (const p of s.body) blocked.delete(K(p));
    for (let i = 0; i < vb.length - 1; i++) blocked.add(K(vb[i])); blocked.delete(K(tail));
    const dir = path.length > 1 ? dirTo(path[path.length - 2], path[path.length - 1]) : dirTo(s.body[0], path[0]);
    const r = bfs(st, head, dir, new Set([K(tail)]), blocked);
    return { ok: !!r.path, vb, path: r.path };
  }
  function openCount(st, start, blocked) { // CountReachableCells: flood fill
    if (!inside(start, st) || blocked.has(K(start))) return 0;
    const vis = new Set([K(start)]), q = [start];
    while (q.length) { const c = q.shift(); for (const d of ORDER) { const n = add(c, DIR[d]); if (inside(n, st) && !blocked.has(K(n)) && !vis.has(K(n))) { vis.add(K(n)); q.push(n); } } }
    return vis.size;
  }
  function bfsBot(st, s) { // BfsBot.ChooseDirection (bỏ phần boss và đầu đối thủ)
    const blocked = blockedOf(st, s), foods = new Set(st.foods.filter(f => f[2] !== "poison").map(K));
    const r = bfs(st, s.body[0], s.dir, foods, blocked);
    s.info = { order: r.order.map(x => [x[0], x[1]]), path: r.path };
    if (r.path) { const tc = tailCheck(st, s, r.path); s.info.tail = tc; if (tc.ok) { s.info.mode = "an"; return dirTo(s.body[0], r.path[0]); } }
    // đi theo đuôi: hướng còn đường về đuôi dài nhất
    const tail = s.body[s.body.length - 1], free = new Set(blocked); free.delete(K(tail));
    let best = null, bestD = -1;
    for (const d of validDirs(s)) { const n = add(s.body[0], DIR[d]); if (!isSafe(st, s, n)) continue;
      const p = eq(n, tail) ? [] : bfs(st, n, d, new Set([K(tail)]), free).path; const dd = p ? p.length : -1; if (dd > bestD) { bestD = dd; best = d; } }
    if (best) { s.info.mode = "duoi"; return best; }
    let bestN = -1; const counts = [];
    for (const d of validDirs(s)) { const n = add(s.body[0], DIR[d]); const c = isSafe(st, s, n) ? openCount(st, n, blocked) : 0; counts.push([n, c]); if (c > bestN) { bestN = c; best = d; } }
    s.info.mode = "trong"; s.info.counts = counts; return best || s.dir;
  }
  function rowCycle(w, h) { // HamiltonBot.BuildRowCycle
    const c = []; for (let x = 0; x < w; x++) c.push([x, 0]);
    for (let y = 1; y < h; y++) { if (y % 2 === 1) for (let x = w - 1; x >= 1; x--) c.push([x, y]); else for (let x = 1; x < w; x++) c.push([x, y]); }
    for (let y = h - 1; y >= 1; y--) c.push([0, y]);
    return c;
  }
  function buildCycle(w, h) { if (w < 2 || h < 2) return null; if (h % 2 === 0) return rowCycle(w, h); if (w % 2 === 0) return rowCycle(h, w).map(p => [p[1], p[0]]); return null; }
  function hamBot(cycle, shortcuts = true) { // HamiltonBot.ChooseDirection
    const idx = new Map(cycle.map((p, i) => [K(p), i])), n = cycle.length, dist = (a, b) => ((b - a) % n + n) % n;
    return (st, s) => {
      const head = idx.get(K(s.body[0])), dTail = s.body.length === 1 ? n : dist(head, idx.get(K(s.body[s.body.length - 1])));
      let dFood = n; for (const f of st.foods) { const d = dist(head, idx.get(K(f))); if (d > 0 && d < dFood) dFood = d; }
      let limit = 1; if (shortcuts && s.body.length + s.pend <= n / 2) limit = Math.max(1, Math.min(dTail - 3 - s.pend, dFood));
      let best = null, bd = 0;
      for (const d of validDirs(s)) { const nx = add(s.body[0], DIR[d]); if (!isSafe(st, s, nx)) continue; const dd = dist(head, idx.get(K(nx)));
        if (dd >= 1 && dd <= limit && dd > bd) { best = d; bd = dd; } }
      s.info = { limit, jump: bd, dFood, dTail };
      return best || s.dir;
    };
  }

  // ------------------------------------------------------------------ cảnh dựng sẵn hay dùng
  // Mô phỏng chạy lặp trên một bàn. opt.sim: tham số run(); opt.over(b, k, t, c): vẽ thêm.
  function simScene(opt) {
    return (t, c) => {
      if (!c.frames) c.frames = run(opt.sim);
      const b = Bd(opt.x ?? 20, opt.y ?? 34, opt.sim.w, opt.sim.h, opt.cs ?? 22);
      board(b, { title: opt.title });
      const k = pick(c.frames, t, opt.per ?? 420, opt.hold ?? 1500);
      frame(b, k.f, t, { labels: opt.labels });
      opt.over && opt.over(b, k, t, c);
    };
  }

  // ------------------------------------------------------------------ trạng thái chế độ hoạt hình
  const T = { on: false, li: -1, si: 0, playing: true, speed: 1, stepStart: 0, sceneStart: 0, cache: {}, raf: 0, trail: new Set(), listing: true, cam: null, pausedAt: 0 };
  let cv, root, gT, LESSONS = [];

  const typeBy = n => byName.get(n);
  function memberBy(tn, mn, nth = 0) {
    const t = typeBy(tn); if (!t || !mn) return null;
    const list = t.members.filter(m => m.name === mn && !m.designer);
    return list[nth] || t.members.find(m => m.name === mn) || null;
  }
  // dòng cần tô sáng: chuỗi → mọi dòng chứa chuỗi; [a, b] → từ dòng đầu chứa a tới dòng đầu (sau đó) chứa b
  function hlLines(code, specs) {
    const ls = code.split("\n"), on = new Set();
    for (const sp of specs || []) {
      if (typeof sp === "string") ls.forEach((l, i) => { if (l.includes(sp)) on.add(i); });
      else { const a = ls.findIndex(l => l.includes(sp[0])); if (a < 0) continue;
        let b = ls.findIndex((l, i) => i >= a && l.includes(sp[1])); if (b < 0) b = a; for (let i = a; i <= b; i++) on.add(i); }
    }
    return on;
  }

  function build(lessons) {
    LESSONS = lessons;
    // nút trên thanh đầu trang
    const btn = document.createElement("button");
    btn.className = "hbtn tourbtn"; btn.id = "bTour"; btn.innerHTML = "▶ Hoạt hình giải thích";
    btn.title = "Xem từng bước game chạy: lớp nào gọi lớp nào, kèm bàn chơi mô phỏng và code thật";
    document.querySelector("header .spacer").after(btn);
    btn.onclick = () => T.on ? exit() : enter();

    root = document.createElement("div"); root.id = "tour"; root.className = "tour listing";
    root.innerHTML = `
      <div class="thead"><button class="hbtn" id="tList" title="Danh sách bài">☰ Các bài</button>
        <div class="tles" id="tLes"></div><button class="hbtn" id="tExit" title="Thoát hoạt hình (Esc)">Thoát ✕</button></div>
      <div class="tlist" id="tLessons"></div>
      <div class="tplay">
        <div class="tstage"><canvas id="tCv"></canvas><div class="tsim">mô phỏng</div></div>
        <div class="tctl">
          <button class="hbtn" id="tPrevL" title="Bài trước">⏮</button><button class="hbtn" id="tPrev" title="Bước trước (←)">◀</button>
          <button class="hbtn tplaybtn" id="tPlay" title="Tự chạy / dừng (Space)">⏸</button>
          <button class="hbtn" id="tNext" title="Bước sau (→)">▶</button><button class="hbtn" id="tNextL" title="Bài sau">⏭</button>
          <select id="tSpeed" title="Tốc độ hoạt hình"><option value=".5">0,5×</option><option value=".75">0,75×</option><option value="1" selected>1×</option><option value="1.5">1,5×</option><option value="2">2×</option></select>
          <span class="tcount" id="tCount"></span>
        </div>
        <div class="tprog"><div id="tBar"></div></div>
        <div class="tdots" id="tDots"></div>
        <div class="tinfo"><div class="tcall" id="tCall"></div><div class="ttext" id="tText"></div></div>
        <div class="tcode"><div class="tcodehead" id="tCodeHead"></div><div class="tcodebody" id="tCode"></div></div>
      </div>`;
    $("right").appendChild(root);
    cv = $("tCv"); g = cv.getContext("2d");
    new ResizeObserver(fitCanvas).observe(cv);
    $("tExit").onclick = exit;
    $("tList").onclick = () => showList(true);
    $("tPrev").onclick = () => go(T.si - 1);
    $("tNext").onclick = () => go(T.si + 1, true);
    $("tPrevL").onclick = () => openLesson(Math.max(0, T.li - 1));
    $("tNextL").onclick = () => openLesson(Math.min(LESSONS.length - 1, T.li + 1));
    $("tPlay").onclick = togglePlay;
    $("tSpeed").onchange = ev => { const now = performance.now(); const sc = sceneT(now); const st = stepT(now);
      T.speed = +ev.target.value; T.sceneStart = now - sc / T.speed; T.stepStart = now - st / T.speed; };
    $("tCode").addEventListener("wheel", () => { if (T.playing) togglePlay(); }, { passive: true });

    // lớp phủ trên sơ đồ: mũi tên lời gọi
    gT = mk("g", { id: "gtour" }, vp);
    const m = mk("marker", { id: "m-tour", viewBox: "0 0 12 12", refX: 11, refY: 6, markerWidth: 16, markerHeight: 16, orient: "auto-start-reverse", markerUnits: "userSpaceOnUse" }, $("defs"));
    mk("path", { d: "M1 1 L11 6 L1 11 Z", fill: "#ffcc00" }, m);

    // khi đang chạy hoạt hình: sơ đồ tô theo bước, bấm lớp không mở chi tiết
    const hl0 = highlight;
    highlight = function () { if (T.on) return paintNodes(); return hl0(); };
    const cd0 = closeDetail;
    closeDetail = function () { if (T.on) return; return cd0(); };
    const sel0 = select;
    select = function (full, center, member) {
      if (T.on && !T.leaving) { flashHint("Đang xem hoạt hình · bấm “Xem lớp này” dưới đoạn code, hoặc Thoát (Esc) để xem chi tiết lớp"); return; }
      return sel0(full, center, member);
    };
    document.addEventListener("keydown", ev => {
      if (!T.on || document.activeElement === $("q") || $("modal").classList.contains("show")) return;
      if (ev.key === "ArrowRight") { ev.preventDefault(); go(T.si + 1, true); }
      else if (ev.key === "ArrowLeft") { ev.preventDefault(); go(T.si - 1); }
      else if (ev.key === " " && !T.listing) { ev.preventDefault(); togglePlay(); }
      else if (ev.key === "Escape") exit();
    });
    renderList();
  }
  function fitCanvas() {
    const r = cv.getBoundingClientRect(); if (!r.width) return;
    const dpr = window.devicePixelRatio || 1;
    cv.width = Math.round(r.width * dpr); cv.height = Math.round(r.width * H / W * dpr);
  }

  function renderList() {
    $("tLessons").innerHTML = `<p class="tintro">Mỗi bài đi theo đúng đường chạy của code: mũi tên vàng trên sơ đồ là lời gọi hàm
      từ lớp này sang lớp kia, khung trên là bàn chơi mô phỏng (viết lại bằng JavaScript theo cùng luật), khung dưới là code thật
      trong game với các dòng đang nói tới được tô sáng. Phím: ← → đổi bước, Space dừng/chạy, Esc thoát.</p>` +
      LESSONS.map((l, i) => `<div class="tles-card" data-l="${i}"><div class="n">${i + 1}</div><div><b>${esc(l.title)}</b>
        <div class="d">${esc(l.desc)}</div><div class="s">${l.steps.length} bước</div></div></div>`).join("");
    $("tLessons").querySelectorAll(".tles-card").forEach(el => el.onclick = () => openLesson(+el.dataset.l));
  }
  function showList(on) {
    T.listing = on; root.classList.toggle("listing", on);
    if (on) { gT.innerHTML = ""; T.trail.clear(); paintNodes(true); $("tLes").textContent = "Chọn một bài"; }
  }

  function enter() {
    T.on = true; document.body.classList.add("touring"); $("bTour").classList.add("on");
    $("bTour").innerHTML = "■ Thoát hoạt hình";
    if (state.focus) { state.focus = false; $("bFocus").classList.remove("on"); layout(1, false); }
    let redraw = false;
    for (const gname of Object.keys(GROUPS)) if (!state.groups.has(gname)) { state.groups.add(gname); redraw = true; }
    if (redraw) { renderGroups(); }
    draw();
    const r = $("right"); r.classList.add("open");
    const w = parseFloat(getComputedStyle(r).getPropertyValue("--rw")) || 0;
    if (w < 620) r.style.setProperty("--rw", Math.min(innerWidth * .55, 640) + "px");
    showList(true);
    T.raf = requestAnimationFrame(loop);
  }
  function exit() {
    T.on = false; document.body.classList.remove("touring"); $("bTour").classList.remove("on");
    $("bTour").innerHTML = "▶ Hoạt hình giải thích";
    cancelAnimationFrame(T.raf); gT.innerHTML = "";
    for (const [, el] of nodeEls) el.classList.remove("t-cur", "t-from", "t-also", "t-trail");
    if (!state.sel) closeDetail();
    highlight();
  }
  function openLesson(i) {
    T.li = i; T.trail.clear(); showList(false);
    const L = LESSONS[i];
    $("tLes").innerHTML = `<b>Bài ${i + 1}.</b> ${esc(L.title)}`;
    $("tDots").innerHTML = L.steps.map((s, k) => `<span data-k="${k}" title="${esc(s.name || (s.at + (s.m ? "." + s.m : "")))}"></span>`).join("");
    $("tDots").querySelectorAll("span").forEach(el => el.onclick = () => go(+el.dataset.k));
    T.playing = true; $("tPlay").textContent = "⏸";
    go(0);
  }
  function togglePlay() {
    const now = performance.now();
    if (T.playing) { T.pausedAt = now; T.playing = false; $("tPlay").textContent = "▶ Chạy"; }
    else { T.stepStart += now - (T.pausedAt || now); T.playing = true; $("tPlay").textContent = "⏸"; }
    root.classList.toggle("paused", !T.playing);
  }
  const stepDur = s => (s.dur || Math.max(9000, 3200 + (s.text || "").replace(/<[^>]+>/g, "").length * 62));
  const sceneT = now => (now - T.sceneStart) * T.speed;
  const stepT = now => ((T.playing ? now : (T.pausedAt || now)) - T.stepStart) * T.speed;

  function go(k, auto) {
    const L = LESSONS[T.li]; if (!L) return;
    if (k >= L.steps.length) { if (auto && T.li < LESSONS.length - 1) { openLesson(T.li + 1); } return; }
    if (k < 0) return;
    T.si = k; T.cache = {}; const now = performance.now(); T.stepStart = now; T.sceneStart = now; T.pausedAt = now;
    const s = L.steps[k];
    // lớp đã đi qua trong bài: giữ sáng mờ
    T.trail.clear(); for (let j = 0; j < k; j++) { const p = L.steps[j]; [p.at, p.from, ...(p.also || [])].forEach(n => n && T.trail.add(n)); }
    $("tCount").textContent = `Bước ${k + 1}/${L.steps.length}`;
    $("tDots").querySelectorAll("span").forEach((el, j) => { el.classList.toggle("on", j === k); el.classList.toggle("done", j < k); });
    const from = s.from === undefined ? (k > 0 ? L.steps[k - 1].at : null) : s.from;
    s._from = from;
    const callLab = s.call || (s.m ? s.m + "()" : "");
    $("tCall").innerHTML = (from && from !== s.at ? `<span class="tc-from">${esc(from)}</span><span class="tc-arr">→</span>` : "") +
      `<span class="tc-at">${esc(s.at)}</span>${s.m ? `<span class="tc-m">.${esc(s.m)}</span>` : ""}` + (s.name ? `<span class="tc-name">${esc(s.name)}</span>` : "");
    $("tText").innerHTML = s.text;
    renderCode(s);
    paintNodes();
    drawCall(s, from, callLab);
    camera(s, from);
  }
  function renderCode(s) {
    const t = typeBy(s.at);
    // whole: hiện cả file của lớp (interface ngắn, lớp vài dòng) thay vì một hàm
    const m = s.whole && t ? { name: "", file: t.files[0].file, line: t.files[0].line, end: t.files[0].end, code: t.files[0].code } : memberBy(s.at, s.m, s.nth || 0);
    const head = $("tCodeHead"), body = $("tCode");
    if (!t) { head.innerHTML = ""; body.innerHTML = ""; return; }
    const goBtn = `<button class="hbtn" data-tgo="${esc(t.full)}" data-tm="${esc(m?.name || "")}">Xem lớp này</button>`;
    if (!m || !m.code) {
      head.innerHTML = `<span><b>${esc(t.name)}</b> · ${esc(t.files[0].file)}</span>${goBtn}`;
      body.innerHTML = t.doc?.summary ? `<div class="doc"><p>${docInline(t.doc.summary)}</p></div>` : "";
    } else {
      head.innerHTML = `<span><b>${esc(t.name)}${m.name ? "." + esc(m.name) : ""}</b> · ${esc(m.file)} · dòng ${m.line}–${m.end}</span>${goBtn}`;
      body.innerHTML = codeBlock(m.code, m.line);
      const on = hlLines(m.code, s.hl);
      const rows = body.querySelectorAll("tr");
      on.forEach(i => rows[i]?.classList.add("hl"));
      const first = Math.min(...on);
      requestAnimationFrame(() => { body.scrollTop = 0;
        if (isFinite(first) && rows[first]) body.scrollTop = Math.max(0, rows[first].offsetTop - 34); });
    }
    head.querySelector("[data-tgo]").onclick = ev => { const b = ev.currentTarget; const full = b.dataset.tgo, mm = b.dataset.tm;
      exit(); T.leaving = true; select(full, true, mm || undefined); T.leaving = false; };
  }

  // ------------------------------------------------------------------ sơ đồ: tô lớp, mũi tên lời gọi, camera
  function fullOf(n) { return typeBy(n)?.full; }
  function paintNodes(clear) {
    const s = !clear && !T.listing && LESSONS[T.li]?.steps[T.si];
    const cur = s && fullOf(s.at), from = s && s._from && fullOf(s._from);
    const also = new Set((s?.also || []).map(fullOf)), trail = new Set([...T.trail].map(fullOf));
    for (const [n, el] of nodeEls) {
      el.classList.remove("dim", "hover", "sel", "match");
      el.classList.toggle("t-cur", n === cur); el.classList.toggle("t-from", n === from && n !== cur);
      el.classList.toggle("t-also", also.has(n)); el.classList.toggle("t-trail", trail.has(n));
    }
    for (const el of edgeEls) { el.classList.remove("hl"); el.classList.remove("dim"); }
  }
  function drawCall(s, from, label) {
    gT.innerHTML = "";
    const b = pos.get(fullOf(s.at)); if (!b) return;
    const a = from && from !== s.at ? pos.get(fullOf(from)) : null;
    if (a) {
      const [x1, y1] = clip(a, b), [x2, y2] = clip(b, a), mx = (x1 + x2) / 2, my = (y1 + y2) / 2, d = Math.hypot(x2 - x1, y2 - y1) || 1;
      const bend = Math.min(80, d * .18), cxp = mx - (y2 - y1) / d * bend, cyp = my + (x2 - x1) / d * bend;
      const p = mk("path", { d: `M${x1},${y1} Q${cxp},${cyp} ${x2},${y2}`, class: "tpath", "marker-end": "url(#m-tour)" }, gT);
      T.callPath = p; T.callLen = p.getTotalLength();
    } else {
      mk("rect", { x: b.x - b.w / 2 - 8, y: b.y - b.h / 2 - 8, width: b.w + 16, height: b.h + 16, rx: 8, class: "tring" }, gT);
      T.callPath = null;
    }
    const lg = mk("g", { class: "tlabel" }, gT);
    const r = mk("rect", { rx: 4, height: 24 }, lg), tx = mk("text", { y: 16.5 }, lg);
    tx.textContent = label || s.at;
    const w = (label || s.at).length * 8.2 + 16; r.setAttribute("width", w); tx.setAttribute("x", 8);
    T.label = { g: lg, w };
    mk("circle", { r: 7, class: "tdot", id: "tDot" }, gT);
    if (!a) { lg.setAttribute("transform", `translate(${b.x - w / 2},${b.y - b.h / 2 - 40})`); $("tDot").style.display = "none"; }
  }
  function animCall(now) {
    const p = T.callPath, dotEl = $("tDot"); if (!p || !dotEl) return;
    const f = ((now - T.stepStart) * T.speed % 1800) / 1800, e = ease(Math.min(1, f * 1.25));
    const pt = p.getPointAtLength(T.callLen * e);
    dotEl.setAttribute("cx", pt.x); dotEl.setAttribute("cy", pt.y); dotEl.style.opacity = f > .85 ? (1 - f) / .15 : 1;
    const mid = p.getPointAtLength(T.callLen * .5);
    T.label.g.setAttribute("transform", `translate(${mid.x - T.label.w / 2},${mid.y - 34})`);
  }
  function camera(s, from) {
    const ns = [s.at, from, ...(s.also || [])].filter(Boolean).map(fullOf).filter(n => pos.get(n) && nodeEls.has(n));
    if (!ns.length) return;
    const ps = ns.map(n => pos.get(n));
    const x0 = Math.min(...ps.map(p => p.x - p.w / 2)) - 120, x1 = Math.max(...ps.map(p => p.x + p.w / 2)) + 120;
    const y0 = Math.min(...ps.map(p => p.y - p.h / 2)) - 110, y1 = Math.max(...ps.map(p => p.y + p.h / 2)) + 80;
    const Wv = svg.clientWidth, Hv = svg.clientHeight;
    const k = Math.max(.22, Math.min(1.05, Wv / (x1 - x0), Hv / (y1 - y0)));
    T.cam = { from: { ...view }, to: { k, x: Wv / 2 - (x0 + x1) / 2 * k, y: Hv / 2 - (y0 + y1) / 2 * k }, t0: performance.now() };
  }
  function animCamera(now) {
    const c = T.cam; if (!c) return;
    const f = ease((now - c.t0) / 750);
    view.k = lerp(c.from.k, c.to.k, f); view.x = lerp(c.from.x, c.to.x, f); view.y = lerp(c.from.y, c.to.y, f); applyView();
    if (f >= 1) T.cam = null;
  }
  svg.addEventListener("wheel", () => { if (T.on) T.cam = null; });
  svg.addEventListener("mousedown", () => { if (T.on) T.cam = null; });

  // ------------------------------------------------------------------ vòng lặp vẽ
  function loop(now) {
    if (!T.on) return;
    T.raf = requestAnimationFrame(loop);
    animCamera(now);
    if (T.listing) return;
    const L = LESSONS[T.li], s = L.steps[T.si];
    animCall(now);
    const sc = cv.width / W; g.setTransform(sc, 0, 0, sc, 0, 0);
    g.clearRect(0, 0, W, H); g.fillStyle = COL.bg; g.fillRect(0, 0, W, H);
    try { s.scene && s.scene(sceneT(now), T.cache); } catch (e) { console.error(e); txt("Lỗi cảnh: " + e.message, 20, 20, { color: COL.red }); }
    if (T.playing) {
      const f = stepT(now) / stepDur(s);
      $("tBar").style.width = Math.min(100, f * 100) + "%";
      if (f >= 1) go(T.si + 1, true);
    } else $("tBar").style.width = Math.min(100, stepT(now) / stepDur(s) * 100) + "%";
  }

  return { W, H, COL, SN, lerp, ease, clamp01, txt, tw, para, box, seg, arrow, dot, packet, key, chip, win, caption, title,
    Bd, cen, board, cell, outline, cross, check, num, mix, snake, food, walls, boss, frame,
    DIR, OPP, ORDER, eq, has, add, K, inside, wrapP, dirTo, run, pick, phase,
    isSafe, greedy, blockedOf, bfs, virtualBody, tailCheck, openCount, bfsBot, rowCycle, buildCycle, hamBot, simScene,
    build, get g() { return g; }, get lessons() { return LESSONS; }, dbg: { memberBy, hlLines, typeBy } };
})();
