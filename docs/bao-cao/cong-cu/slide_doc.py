"""Chuyển docs/bao-cao/NOI_DUNG_SLIDE.md thành file Word: mỗi slide một trang, kèm ảnh thu nhỏ của hình được nhắc tới."""
import os, re, sys
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Cm, Pt, RGBColor
from PIL import Image
from docbuild import Report, _set_font

md_path, img_dir, out = sys.argv[1:4]
rep = Report(img_dir); doc = rep.doc
st = doc.styles
_set_font(st["Normal"], size=12)
st["Normal"].paragraph_format.line_spacing = 1.2
for name in ("List Bullet", "List Bullet 2", "List Bullet 3", "List Number"):
    _set_font(st[name], size=12); st[name].paragraph_format.space_after = Pt(2)
    st[name].paragraph_format.line_spacing = 1.2
st["Heading 1"].paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
_set_font(st["Heading 1"], size=16, bold=True, color="00803A")
_set_font(st["Heading 2"], size=13, bold=True, color="000000")
for s in doc.sections:
    s.left_margin = s.right_margin = Cm(2.2)
rep.page_numbers(doc.sections[0])
WIDTH = 21 - 4.4
COLORS = {"đỏ": "C8102E", "xanh": "00803A", "vàng": "B8860B"}


def clean(t):
    t = re.sub(r"\[([^\]]+)\]\([^)]+\)", r"\1", t)          # link → chữ
    return t.replace("[ ] ", "☐ ")


def add_runs(par, text, size=None):
    m = re.match(r"\((đỏ|xanh|vàng)\)\s*(.*)", text)
    if m:   # nhãn màu: đỏ = cách ngây thơ, xanh = cách làm, vàng = kết quả
        r = par.add_run("■ "); r.font.color.rgb = RGBColor.from_string(COLORS[m.group(1)])
        text = m.group(2)
    rep.runs(par, text, size)


def images(line):
    names = [n for n in re.findall(r"`([\w.-]+\.png)`", line) if os.path.exists(os.path.join(img_dir, n))]
    if not names: return
    names = list(dict.fromkeys(names))
    per_row = 3 if len(names) >= 5 else min(2, len(names))
    for k in range(0, len(names), per_row):
        row = names[k:k + per_row]
        ratios = [Image.open(os.path.join(img_dir, n)).size for n in row]
        ratios = [a / b for a, b in ratios]
        # cùng chiều cao cho cả hàng, vừa bề ngang trang, không cao quá 7 cm
        h = min(7.0 if len(row) > 1 else 6.0, (WIDTH - 0.5 * len(row)) / sum(ratios))
        par = doc.add_paragraph(); par.alignment = WD_ALIGN_PARAGRAPH.CENTER
        par.paragraph_format.space_after = Pt(4); par.paragraph_format.line_spacing = 1.0
        for n in row:
            par.add_run().add_picture(os.path.join(img_dir, n), height=Cm(h)); par.add_run("  ")


def table(lines):
    rows = [[clean(c.strip()) for c in l.strip().strip("|").split("|")] for l in lines]
    rows = [r for r in rows if not all(re.fullmatch(r":?-+:?", c) for c in r)]
    ncol = len(rows[0])
    lens = [max(len(r[j]) if j < len(r) else 0 for r in rows) for j in range(ncol)]
    lens = [min(max(l, 6), 60) for l in lens]
    widths = [max(1.2, l * 0.2 + 0.5) for l in lens]
    if sum(widths) > WIDTH:
        widths = [w * WIDTH / sum(widths) for w in widths]
    t = rep.table(rows[0], [r + [""] * (ncol - len(r)) for r in rows[1:]], widths, size=10.5)
    t.alignment = WD_TABLE_ALIGNMENT.CENTER


lines = open(md_path, encoding="utf-8").read().split("\n")
i = 0; first_slide = True
pending = []   # ảnh nhắc tới trong gạch đầu dòng con (lưới ảnh của slide 2): chèn khi hết danh sách con
while i < len(lines):
    raw = lines[i]; s = raw.strip()
    if not s or s == "---":
        i += 1; continue
    if s.startswith("|"):
        block = []
        while i < len(lines) and lines[i].strip().startswith("|"):
            block.append(lines[i]); i += 1
        table(block); continue
    if s.startswith("# "):
        par = doc.add_paragraph(); par.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = par.add_run(s[2:].upper()); r.bold = True; r.font.size = Pt(17)
        r.font.color.rgb = RGBColor.from_string("00803A")
        par.paragraph_format.space_after = Pt(12)
    elif s.startswith("## "):
        title = s[3:]
        if title.startswith("Slide") or title.startswith("Việc"):
            h = doc.add_heading(clean(title), level=1)
        else:
            h = doc.add_heading(clean(title), level=2)
    elif re.match(r"^\s*(- |\d+\. )", raw):
        indent = len(raw) - len(raw.lstrip())
        numbered = re.match(r"^\s*\d+\. ", raw) is not None
        text = clean(re.sub(r"^\s*(- |\d+\. )", "", raw))
        lvl = min(indent // 2, 2)
        if lvl == 0 and pending:
            images(" ".join(f"`{n}`" for n in pending)); pending.clear()
        if lvl > 0:
            pending += re.findall(r"`([\w.-]+\.png)`", text)
        style = "List Number" if numbered and lvl == 0 else ["List Bullet", "List Bullet 2", "List Bullet 3"][lvl]
        if numbered and lvl == 0:   # danh sách đánh số: tự ghi số, thụt lề như gạch đầu dòng
            par = doc.add_paragraph(); par.paragraph_format.left_indent = Cm(0.63)
            par.paragraph_format.first_line_indent = Cm(-0.63); par.paragraph_format.space_after = Pt(2)
            text = re.match(r"^\s*(\d+)\.", raw).group(1) + ".\t" + text
        else:
            par = doc.add_paragraph(style=style)
        add_runs(par, text)
        if text.startswith("**Hình:**"): images(text)
    else:
        par = doc.add_paragraph(); par.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        add_runs(par, clean(s))
    i += 1
rep.save(out); print("saved", out)
