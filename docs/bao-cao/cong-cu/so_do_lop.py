"""Đọc mã nguồn C# của game, dựng trang HTML sơ đồ lớp (lớp nào nối tới lớp nào, thuộc tính, hàm, code).

Cách chạy (ở thư mục gốc repo):
    python docs/bao-cao/cong-cu/so_do_lop.py game/SnakeGame docs/bao-cao/SoDoLop_IT008_RanSanMoi.html

Không dùng thư viện ngoài: tự bóc comment, chuỗi rồi đếm ngoặc để tách kiểu và thành viên.
Đủ cho cách viết của đồ án (namespace có ngoặc hoặc kiểu file, record, lớp lồng, partial với .Designer.cs),
không phải trình phân tích C# đầy đủ.
"""
import html
import json
import os
import re
import sys

KEYWORDS_TYPE = ("class", "interface", "record", "struct", "enum")
MODIFIERS = {"public", "private", "protected", "internal", "static", "sealed", "abstract", "partial", "readonly",
             "virtual", "override", "async", "extern", "unsafe", "new", "const", "volatile", "file", "required"}
# Tên trùng với kiểu có sẵn mà WinForms tự using (System.Drawing.Point). Chỉ tính là kiểu của game khi file
# nằm trong namespace Core hoặc có alias "using Point = SnakeGame.Core.Point;".
AMBIGUOUS = {"Point"}


# ---------------------------------------------------------------- bóc comment và chuỗi

def mask_source(src):
    """Trả về chuỗi cùng độ dài, comment và nội dung chuỗi/ký tự thay bằng khoảng trắng (giữ xuống dòng)."""
    out = list(src)
    i, n = 0, len(src)

    def blank(a, b):
        for k in range(a, b):
            if out[k] != "\n":
                out[k] = " "

    while i < n:
        c = src[i]
        if src.startswith("//", i):
            j = src.find("\n", i)
            j = n if j < 0 else j
            blank(i, j)
            i = j
        elif src.startswith("/*", i):
            j = src.find("*/", i + 2)
            j = n if j < 0 else j + 2
            blank(i, j)
            i = j
        elif c == "'":
            j = i + 1
            while j < n and src[j] != "'":
                j += 2 if src[j] == "\\" else 1
            blank(i + 1, j)
            i = j + 1
        elif c in "$@\"":
            m = re.match(r'(\$@|@\$|\$|@)?"', src[i:i + 3])
            if not m:
                i += 1
                continue
            prefix = m.group(1) or ""
            verbatim = "@" in prefix
            interp = "$" in prefix
            j = i + len(m.group(0))
            start = j
            depth = 0
            while j < n:
                ch = src[j]
                if interp and ch == "{":
                    if src.startswith("{{", j):
                        j += 2
                        continue
                    depth += 1
                elif interp and ch == "}" and depth > 0:
                    depth -= 1
                elif depth == 0:
                    if verbatim and ch == '"':
                        if src.startswith('""', j):
                            j += 2
                            continue
                        break
                    if not verbatim and ch == "\\":
                        j += 2
                        continue
                    if ch == '"':
                        break
                elif depth > 0 and ch == '"':
                    # chuỗi lồng trong lỗ nội suy: bỏ qua tới dấu đóng
                    j += 1
                    while j < n and src[j] != '"':
                        j += 2 if src[j] == "\\" else 1
                j += 1
            blank(start, j)
            i = j + 1
        else:
            i += 1
    return "".join(out)


def match_close(masked, i, open_ch="{", close_ch="}"):
    depth = 0
    for j in range(i, len(masked)):
        if masked[j] == open_ch:
            depth += 1
        elif masked[j] == close_ch:
            depth -= 1
            if depth == 0:
                return j
    return len(masked) - 1


def top_level_find(text, targets, start=0):
    """Vị trí đầu tiên ở độ sâu 0 (ngoặc tròn, vuông, nhọn kiểu generic không tính) của một trong targets."""
    depth = 0
    i = start
    while i < len(text):
        c = text[i]
        if c in "([":
            depth += 1
        elif c in ")]":
            depth -= 1
        elif depth == 0:
            for t in targets:
                if text.startswith(t, i):
                    return i, t
        i += 1
    return -1, None


# ---------------------------------------------------------------- tách kiểu và thành viên

class Ctx:
    def __init__(self, path, rel, src):
        self.path, self.rel, self.src = path, rel, src
        self.masked = mask_source(src)
        self.line_starts = [0]
        for k, ch in enumerate(src):
            if ch == "\n":
                self.line_starts.append(k + 1)

    def line_of(self, pos):
        lo, hi = 0, len(self.line_starts) - 1
        while lo < hi:
            mid = (lo + hi + 1) // 2
            if self.line_starts[mid] <= pos:
                lo = mid
            else:
                hi = mid - 1
        return lo + 1


def doc_before(ctx, pos):
    """Comment /// ngay trên vị trí pos: trả (vị trí bắt đầu khối comment + attribute, text summary)."""
    lines_start = ctx.line_of(pos)
    k = lines_start - 2  # chỉ số dòng ngay trên (0-based)
    doc_lines = []
    first = ctx.line_starts[lines_start - 1]
    while k >= 0:
        a = ctx.line_starts[k]
        b = ctx.line_starts[k + 1] - 1 if k + 1 < len(ctx.line_starts) else len(ctx.src)
        line = ctx.src[a:b].strip()
        if line.startswith("///"):
            doc_lines.insert(0, line[3:].strip())
            first = a
            k -= 1
        elif line.startswith("[") and line.endswith("]"):
            first = a
            k -= 1
        else:
            break
    raw = " ".join(doc_lines)
    return first, clean_doc(raw)


def clean_doc(raw):
    if not raw:
        return {}
    raw = re.sub(r'<(see|seealso)\s+(cref|langword|href)="([^"]+)"\s*/>',
                 lambda m: "`" + re.sub(r"^[A-Z]:", "", m.group(3)).split("(")[0] + "`", raw)
    raw = re.sub(r'<paramref\s+name="([^"]+)"\s*/>', r"`\1`", raw)
    raw = re.sub(r'<typeparamref\s+name="([^"]+)"\s*/>', r"`\1`", raw)
    raw = re.sub(r"<c>(.*?)</c>", r"`\1`", raw)
    parts = {}
    for tag in ("summary", "remarks", "returns"):
        m = re.search(rf"<{tag}>(.*?)</{tag}>", raw, re.S)
        if m:
            parts[tag] = norm_text(m.group(1))
    params = re.findall(r'<param name="([^"]+)">(.*?)</param>', raw, re.S)
    if params:
        parts["params"] = [[a, norm_text(b)] for a, b in params]
    if not parts and raw.strip():
        parts["summary"] = norm_text(raw)
    return parts


def norm_text(s):
    s = re.sub(r"<para>|</para>|<br\s*/>", " ", s)
    s = re.sub(r"<list[^>]*>|</list>|<item>|</item>|<description>|</description>|<term>|</term>", " ", s)
    s = re.sub(r"<[^>]+>", "", s)
    return html.unescape(re.sub(r"\s+", " ", s)).strip()


def strip_attrs(header):
    h = header.strip()
    while h.startswith("["):
        j = match_close(h, 0, "[", "]")
        h = h[j + 1:].strip()
    return h


TYPE_RE = re.compile(r"^((?:\w+\s+)*?)(class|interface|record\s+struct|record\s+class|record|struct|enum)\s+(\w+)")


def parse_body(ctx, start, end, namespace, outer, types):
    """Duyệt vùng [start, end) của masked: gặp namespace/kiểu thì tách tiếp, trong kiểu thì gom thành viên."""
    m = ctx.masked
    i = start
    while i < end:
        while i < end and m[i] in " \t\r\n;":
            i += 1
        if i >= end:
            break
        # #region, #if...: bỏ cả dòng
        if m[i] == "#":
            j = m.find("\n", i)
            i = end if j < 0 else j + 1
            continue
        # tìm điểm kết thúc header: '{' hoặc ';' hoặc '=>' ở độ sâu 0
        j = i
        depth = 0
        stop = None
        while j < end:
            c = m[j]
            if c in "([":
                depth += 1
            elif c in ")]":
                depth -= 1
            elif depth == 0 and c == "{":
                stop = "{"
                break
            elif depth == 0 and c == ";":
                stop = ";"
                break
            elif depth == 0 and m.startswith("=>", j):
                stop = "=>"
                break
            elif depth == 0 and c == "=" and outer is not None and not m.startswith("==", j):
                stop = "="
                break
            j += 1
        if stop is None:
            break
        header_masked = m[i:j]
        header = strip_attrs(header_masked)
        hs = header.strip()

        if outer is None or outer.get("kind") is None:
            pass

        # namespace
        if hs.startswith("namespace "):
            ns = hs[len("namespace "):].strip()
            if stop == "{":
                close = match_close(m, j)
                parse_body(ctx, j + 1, close, ns, outer, types)
                i = close + 1
            else:
                namespace = ns
                i = j + 1
            continue
        if hs.startswith("using ") or hs.startswith("global using") or hs.startswith("extern alias"):
            i = j + 1 if stop == ";" else m.find(";", j) + 1
            continue

        tm = TYPE_RE.match(hs)
        if tm and not re.search(r"\bdelegate\b", tm.group(1) or ""):
            mods = (tm.group(1) or "").split()
            kind = re.sub(r"\s+", " ", tm.group(2))
            name = tm.group(3)
            rest = hs[tm.end():]
            # tham số kiểu, hàm dựng chính, danh sách kế thừa
            generic = ""
            if rest.startswith("<"):
                gclose = match_close(rest, 0, "<", ">")
                generic = rest[:gclose + 1]
                rest = rest[gclose + 1:]
            prim = ""
            rs = rest.lstrip()
            if rs.startswith("("):
                pclose = match_close(rs, 0, "(", ")")
                prim = rs[1:pclose]
                rest = rs[pclose + 1:]
            bases = []
            bm = re.match(r"\s*:\s*(.*)", rest, re.S)
            if bm:
                blist = re.split(r"\bwhere\b", bm.group(1))[0]
                bases = [b.strip() for b in split_top(blist, ",") if b.strip()]
                bases = [re.sub(r"\(.*\)$", "", b, flags=re.S).strip() for b in bases]
            full = (outer["full"] + "." + name) if outer else name
            doc_start, doc = doc_before(ctx, i + (len(header_masked) - len(header_masked.lstrip())))
            t = types.setdefault(full, {
                "name": name, "full": full, "kind": kind, "modifiers": [], "namespace": namespace,
                "files": [], "bases": [], "primary": "", "doc": {}, "members": [], "outer": outer["full"] if outer else None,
                "generic": generic,
            })
            for md in mods:
                if md not in t["modifiers"]:
                    t["modifiers"].append(md)
            if bases:
                t["bases"] = bases
            if prim:
                t["primary"] = re.sub(r"\s+", " ", ctx.src[i:j][ctx.src[i:j].find("(") + 1:][:len(prim)]).strip()
                for p in split_top(prim, ","):
                    pt = p.strip().split("=")[0].strip()
                    pm = re.match(r"(.+?)\s+(\w+)$", pt)
                    if pm:
                        t["members"].append(member(ctx, i, j, "param", pm.group(2), pm.group(1).strip(), doc={},
                                                   designer=ctx.rel.endswith(".Designer.cs"), sig=pt, primary=True))
            if doc and (not t["doc"] or not ctx.rel.endswith(".Designer.cs")):
                t["doc"] = doc
            if stop == "{":
                close = match_close(m, j)
                t["files"].append({"file": ctx.rel, "line": ctx.line_of(doc_start), "end": ctx.line_of(close),
                                   "code": ctx.src[doc_start:close + 1]})
                if kind == "enum":
                    parse_enum(ctx, j + 1, close, t)
                else:
                    parse_body(ctx, j + 1, close, namespace, t, types)
                i = close + 1
            else:
                k = m.find(";", j) if stop != ";" else j
                t["files"].append({"file": ctx.rel, "line": ctx.line_of(doc_start), "end": ctx.line_of(k),
                                   "code": ctx.src[doc_start:k + 1]})
                i = k + 1
            continue

        if outer is None:
            # thứ khác ở cấp namespace (delegate...)
            i = (match_close(m, j) + 1) if stop == "{" else (m.find(";", j) + 1 if stop != ";" else j + 1)
            continue

        # ---- thành viên của kiểu
        member_start = i + (len(header_masked) - len(header_masked.lstrip()))
        doc_start, doc = doc_before(ctx, member_start)
        paren = top_level_paren(hs)
        is_method = paren >= 0 and stop in ("{", "=>", ";")
        if stop == "=":
            is_method = False
        # kết thúc thành viên
        if stop == "{":
            close = match_close(m, j)
            endpos = close
            nxt = close + 1
            while nxt < end and m[nxt] in " \t\r\n":
                nxt += 1
            if not is_method and nxt < end and m[nxt] == "=" and not m.startswith("=>", nxt):
                endpos = find_semicolon(m, nxt, end)
        elif stop == ";":
            endpos = j
        else:  # => hoặc =
            endpos = find_semicolon(m, j, end)
        code = ctx.src[doc_start:endpos + 1]
        designer = ctx.rel.endswith(".Designer.cs")
        sig_src = re.sub(r"\s+", " ", strip_attrs(ctx.src[member_start:j])).strip()

        if re.search(r"\bevent\b", hs):
            em = re.match(r"(.*)\bevent\s+(.+?)\s+(\w+)\s*$", hs, re.S)
            if em:
                t_ = em.group(2).strip()
                outer["members"].append(member(ctx, doc_start, endpos, "event", em.group(3), t_, doc, designer, sig_src, code=code))
        elif re.match(r"^(\w+\s+)*delegate\b", hs):
            dm = re.search(r"delegate\s+(.+?)\s+(\w+)\s*(<[^>]*>)?\s*\(", hs)
            if dm:
                outer["members"].append(member(ctx, doc_start, endpos, "delegate", dm.group(2), dm.group(1), doc, designer, sig_src, code=code))
        elif is_method:
            before = hs[:paren].strip()
            words = before.split()
            name = words[-1] if words else "?"
            gen = ""
            gm = re.match(r"(.*?)(\w+)\s*(<.*>)$", before, re.S)
            if gm and not before.endswith("operator"):
                gen = gm.group(3)
                name = gm.group(2)
                words = (gm.group(1) + name).split()
            ret = " ".join(w for w in words[:-1] if w not in MODIFIERS)
            kindm = "method"
            if name == outer["name"] and not ret:
                kindm = "ctor"
            elif name.startswith("~"):
                kindm = "dtor"
            elif "operator" in words:
                kindm = "operator"
                name = "operator " + before.split("operator", 1)[1].strip()
            mods = [w for w in words[:-1] if w in MODIFIERS]
            pclose = match_close(hs, paren, "(", ")")
            params = hs[paren + 1:pclose]
            mem = member(ctx, doc_start, endpos, kindm, name, ret, doc, designer, sig_src, code=code)
            mem["params"] = [p.strip() for p in split_top(params, ",") if p.strip()]
            mem["mods"] = mods
            outer["members"].append(mem)
        else:
            # thuộc tính, indexer hoặc trường
            words = hs.split()
            mods = [w for w in words if w in MODIFIERS]
            core_ = " ".join(w for w in words if w not in MODIFIERS)
            if stop in ("{", "=>") and not (stop == "{" and "=" in core_):
                pm = re.match(r"(.+?)\s+([\w.]+|this\s*\[.*\])\s*$", core_, re.S)
                if pm:
                    mem = member(ctx, doc_start, endpos, "property", pm.group(2), pm.group(1), doc, designer, sig_src, code=code)
                    mem["mods"] = mods
                    outer["members"].append(mem)
            else:
                # trường: có thể khai báo nhiều tên cùng lúc
                decl = core_
                fm = re.match(r"(.+?)\s+(\w+)\s*$", decl, re.S)
                if fm:
                    names = [fm.group(2)]
                    ftype = fm.group(1)
                    if "," in ftype and "<" not in ftype and "(" not in ftype:
                        parts = [p.strip() for p in decl.split(",")]
                        fm2 = re.match(r"(.+?)\s+(\w+)$", parts[0])
                        if fm2:
                            ftype = fm2.group(1)
                            names = [fm2.group(2)] + parts[1:]
                    for nm in names:
                        kindf = "const" if "const" in mods else "field"
                        mem = member(ctx, doc_start, endpos, kindf, nm, ftype, doc, designer, sig_src, code=code)
                        mem["mods"] = mods
                        outer["members"].append(mem)
        i = endpos + 1


def find_semicolon(m, start, end):
    depth = 0
    for k in range(start, end):
        c = m[k]
        if c in "({[":
            depth += 1
        elif c in ")}]":
            depth -= 1
        elif c == ";" and depth == 0:
            return k
    return end - 1


def top_level_paren(hs):
    """Vị trí '(' của danh sách tham số (trước dấu '=' đầu tiên), -1 nếu không có.

    Ngoặc của danh sách tham số đứng sát tên hàm (`Tick(`, `Get<T>(`); ngoặc của kiểu tuple trả về
    thì đứng sau khoảng trắng (`private (int A, int B) Ham(`), nên bỏ qua.
    """
    depth_angle = 0
    depth_paren = 0
    for k, c in enumerate(hs):
        if c == "<":
            depth_angle += 1
        elif c == ">":
            depth_angle -= 1
        elif c == "=" and depth_paren == 0:
            return -1
        elif c == "(":
            if depth_angle <= 0 and depth_paren == 0 and k > 0 and (hs[k - 1].isalnum() or hs[k - 1] in "_>"):
                return k
            depth_paren += 1
        elif c == ")":
            depth_paren -= 1
    return -1


def split_top(text, sep):
    parts, depth, cur = [], 0, []
    for c in text:
        if c in "(<[{":
            depth += 1
        elif c in ")>]}":
            depth -= 1
        if c == sep and depth == 0:
            parts.append("".join(cur))
            cur = []
        else:
            cur.append(c)
    parts.append("".join(cur))
    return parts


def parse_enum(ctx, start, end, t):
    m = ctx.masked
    k = start
    for piece in split_top(m[start:end], ","):
        seg_start = k
        k += len(piece) + 1
        name = piece.strip()
        if not name:
            continue
        name = strip_attrs(name)
        nm = re.match(r"(\w+)", name)
        if not nm:
            continue
        pos = seg_start + (len(piece) - len(piece.lstrip()))
        doc_start, doc = doc_before(ctx, pos)
        code = ctx.src[doc_start:seg_start + len(piece)].rstrip()
        t["members"].append(member(ctx, doc_start, seg_start + len(piece) - 1, "enumval", nm.group(1), "",
                                   doc, False, re.sub(r"\s+", " ", ctx.src[pos:seg_start + len(piece)]).strip(), code=code))


def member(ctx, a, b, kind, name, typ, doc, designer, sig, code=None, primary=False):
    return {"kind": kind, "name": name, "type": re.sub(r"\s+", " ", typ or "").strip(), "doc": doc,
            "designer": designer, "sig": sig, "file": ctx.rel, "line": ctx.line_of(a), "end": ctx.line_of(b),
            "code": code if code is not None else "", "primary": primary}


# ---------------------------------------------------------------- quan hệ giữa các kiểu

def group_of(t):
    ns = t["namespace"] or ""
    parts = ns.split(".")
    if len(parts) >= 3 and parts[1] == "Core":
        return "Core/" + parts[2]
    if len(parts) >= 2:
        return parts[1]
    return "Khác"


def ident_tokens(text):
    return re.findall(r"\b[A-Z]\w*\b", text)


def build(root):
    types = {}
    file_alias = {}
    for dp, dn, fn in os.walk(root):
        dn[:] = [d for d in dn if d not in ("bin", "obj")]
        for f in sorted(fn):
            if not f.endswith(".cs"):
                continue
            path = os.path.join(dp, f)
            rel = os.path.relpath(path, root).replace("\\", "/")
            src = open(path, encoding="utf-8-sig").read().replace("\r\n", "\n")
            ctx = Ctx(path, rel, src)
            parse_body(ctx, 0, len(ctx.masked), None, None, types)
            file_alias[rel] = (src, ctx.masked)

    simple = {}
    for full, t in types.items():
        simple.setdefault(t["name"], []).append(full)
    for full, t in types.items():
        t["group"] = group_of(t)
        t["loc"] = sum(f["end"] - f["line"] + 1 for f in t["files"])

    def resolve(name, from_type, rel):
        cands = simple.get(name)
        if not cands:
            return None
        if name in AMBIGUOUS:
            src = file_alias.get(rel, ("", ""))[0]
            ns = from_type["namespace"] or ""
            if not (ns.startswith("SnakeGame.Core") or re.search(rf"using\s+{name}\s*=\s*SnakeGame", src)):
                return None
        if len(cands) == 1:
            return cands[0]
        # ưu tiên kiểu lồng trong chính lớp đang xét
        for c in cands:
            if c.startswith(from_type["full"] + "."):
                return c
        return cands[0]

    edges = {}

    def add(a, b, kind, why):
        if a == b or b is None:
            return
        key = (a, b, kind)
        e = edges.setdefault(key, {"from": a, "to": b, "kind": kind, "why": []})
        if why not in e["why"] and len(e["why"]) < 12:
            e["why"].append(why)

    for full, t in types.items():
        rel0 = t["files"][0]["file"] if t["files"] else ""
        for b in t["bases"]:
            bname = re.sub(r"<.*", "", b).split(".")[-1].strip()
            r = resolve(bname, t, rel0)
            if r:
                kind = "implements" if types[r]["kind"] == "interface" and t["kind"] != "interface" else "inherits"
                add(full, r, kind, b)
            for g in ident_tokens(b[b.find("<"):] if "<" in b else ""):
                add(full, resolve(g, t, rel0), "uses", "tham số kiểu của " + b)
        if t["outer"]:
            add(full, t["outer"], "nested", "lồng trong " + t["outer"])
        for mem in t["members"]:
            rel = mem["file"]
            if mem["kind"] in ("field", "property", "const", "event", "param"):
                for tok in ident_tokens(mem["type"]):
                    r = resolve(tok, t, rel)
                    if r:
                        add(full, r, "has", f"{mem['name']}: {mem['type']}")
            code_masked = mask_source(mem["code"])
            for nm in re.findall(r"\bnew\s+([A-Z]\w*)", code_masked):
                r = resolve(nm, t, rel)
                if r:
                    add(full, r, "creates", f"{mem['name']}: new {nm}")
            for tok in set(ident_tokens(code_masked)):
                r = resolve(tok, t, rel)
                if r:
                    add(full, r, "uses", mem["name"])

    # bỏ "dùng" khi đã có quan hệ mạnh hơn cùng chiều
    strong = {(e["from"], e["to"]) for e in edges.values() if e["kind"] != "uses"}
    out_edges = [e for e in edges.values() if not (e["kind"] == "uses" and (e["from"], e["to"]) in strong)]
    # "chứa" và "tạo" cùng cặp: giữ cả hai (khác ý nghĩa)
    return types, out_edges


def main():
    root, out = sys.argv[1], sys.argv[2]
    types, edges = build(root)
    here = os.path.dirname(os.path.abspath(__file__))
    tpl = open(os.path.join(here, "so_do_lop_mau.html"), encoding="utf-8").read()
    data = {"types": list(types.values()), "edges": edges}
    payload = json.dumps(data, ensure_ascii=False).replace("</", "<\\/")
    # chế độ hoạt hình: lõi và các bài nằm ở hai file JS riêng, chèn thẳng vào trang
    tour = "\n".join(open(os.path.join(here, f), encoding="utf-8").read()
                     for f in ("so_do_lop_hoat_hinh.js", "so_do_lop_bai_hoc.js")).replace("</script", "<\\/script")
    html = tpl.replace("/*__DATA__*/null", payload).replace("/*__TOUR__*/", tour)
    open(out, "w", encoding="utf-8").write(html)
    kinds = {}
    for e in edges:
        kinds[e["kind"]] = kinds.get(e["kind"], 0) + 1
    print(f"{len(types)} kiểu, {sum(len(t['members']) for t in types.values())} thành viên, {len(edges)} quan hệ {kinds}")
    print("->", out)


if __name__ == "__main__":
    main()
