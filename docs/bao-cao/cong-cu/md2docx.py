"""Chuyển một file markdown (kiểu nhóm dùng trong docs/bao-cao) thành file Word.

Cách dùng: python md2docx.py <file.md> <thư mục hình> <file.docx> [--toc]
  # tiêu đề tài liệu · ## mục lớn (sang trang mới) · ### mục con · gạch đầu dòng, danh sách số, bảng, khối ```code```.
  --toc: chèn mục lục trước mục lớn đầu tiên.
"""
import os, re, sys
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor
from PIL import Image
from docbuild import Report, _set_font

args = [a for a in sys.argv[1:] if not a.startswith("--")]
md_path, img_dir, out = args[:3]
want_toc = "--toc" in sys.argv
rep = Report(img_dir); doc = rep.doc
st = doc.styles
_set_font(st["Normal"], size=12)
st["Normal"].paragraph_format.line_spacing = 1.2
for name in ("List Bullet", "List Bullet 2", "List Bullet 3", "List Number"):
    _set_font(st[name], size=12); st[name].paragraph_format.space_after = Pt(2)
    st[name].paragraph_format.line_spacing = 1.2
st["Heading 1"].paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
_set_font(st["Heading 1"], size=16, bold=True, color="00803A")
_set_font(st["Heading 2"], size=13.5, bold=True, color="000000")
_set_font(st["Code"], "Consolas", size=8.5)
for s in doc.sections:
    s.left_margin = s.right_margin = Cm(2.2)
rep.page_numbers(doc.sections[0])
WIDTH = 21 - 4.4
COLORS = {"đỏ": "C8102E", "xanh": "00803A", "vàng": "B8860B"}


def clean(t):
    t = re.sub(r"\[([^\]]+)\]\([^)]+\)", r"\1", t)
    return t.replace("[ ] ", "☐ ")


def add_runs(par, text, size=None):
    m = re.match(r"\((đỏ|xanh|vàng)\)\s*(.*)", text)
    if m:
        r = par.add_run("■ "); r.font.color.rgb = RGBColor.from_string(COLORS[m.group(1)])
        text = m.group(2)
    rep.runs(par, text, size)


def images(names):
    names = [n for n in dict.fromkeys(names) if os.path.exists(os.path.join(img_dir, n))]
    if not names: return
    per_row = 3 if len(names) >= 5 else min(2, len(names))
    for k in range(0, len(names), per_row):
        row = names[k:k + per_row]
        ratios = [a / b for a, b in (Image.open(os.path.join(img_dir, n)).size for n in row)]
        h = min(7.0 if len(row) > 1 else 6.0, (WIDTH - 0.5 * len(row)) / sum(ratios))
        par = doc.add_paragraph(); par.alignment = WD_ALIGN_PARAGRAPH.CENTER
        par.paragraph_format.space_after = Pt(4); par.paragraph_format.line_spacing = 1.0
        for n in row:
            par.add_run().add_picture(os.path.join(img_dir, n), height=Cm(h)); par.add_run("  ")


def table(lines):
    rows = [[clean(c.strip()) for c in l.strip().strip("|").split("|")] for l in lines]
    rows = [r for r in rows if not all(re.fullmatch(r":?-+:?", c) for c in r)]
    ncol = len(rows[0])
    lens = [min(max(max(len(r[j]) if j < len(r) else 0 for r in rows), 6), 60) for j in range(ncol)]
    widths = [max(1.2, l * 0.2 + 0.5) for l in lens]
    if sum(widths) > WIDTH:
        widths = [w * WIDTH / sum(widths) for w in widths]
    t = rep.table(rows[0], [r + [""] * (ncol - len(r)) for r in rows[1:]], widths, size=10.5)
    t.alignment = WD_TABLE_ALIGNMENT.CENTER


lines = open(md_path, encoding="utf-8").read().split("\n")
i = 0; pending = []; toc_done = not want_toc
while i < len(lines):
    raw = lines[i]; s = raw.strip()
    if s.startswith("```"):                                   # khối code
        block = []; i += 1
        while i < len(lines) and not lines[i].strip().startswith("```"):
            block.append(lines[i].rstrip()); i += 1
        if doc.paragraphs: doc.paragraphs[-1].paragraph_format.keep_with_next = True
        indent = len(raw) - len(raw.lstrip())
        rep.code("\n".join(l[indent:] if l[:indent].strip() == "" else l for l in block))
        i += 1; continue
    if not s or s == "---":
        i += 1; continue
    if s.startswith(">"):                                     # trích dẫn (lời nói): thụt vào, kẻ viền trái
        q = s[1:].strip()
        if not q:
            i += 1; continue
        bullet = q.startswith("- ")
        par = doc.add_paragraph(style="List Bullet 2" if bullet else None)
        pf = par.paragraph_format; pf.left_indent = Cm(1.4 if bullet else 0.8); pf.space_after = Pt(4)
        if not bullet: par.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        bdr = OxmlElement("w:pBdr"); left = OxmlElement("w:left")
        for k, v in (("w:val", "single"), ("w:sz", "18"), ("w:space", "8"), ("w:color", "00803A")):
            left.set(qn(k), v)
        bdr.append(left); par._p.get_or_add_pPr().append(bdr)
        add_runs(par, clean(q[2:] if bullet else q))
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
        if pending: images(pending); pending.clear()
        if not toc_done:
            rep.page_break(); rep.toc("MỤC LỤC", 'TOC \\o "1-2" \\h \\z \\u'); toc_done = True
        doc.add_heading(clean(s[3:]), level=1)
    elif s.startswith("### "):
        doc.add_heading(clean(s[4:]), level=2)
    elif re.match(r"^\s*(- |\d+\. )", raw):
        indent = len(raw) - len(raw.lstrip())
        numbered = re.match(r"^\s*\d+\. ", raw) is not None
        text = clean(re.sub(r"^\s*(- |\d+\. )", "", raw))
        lvl = min((indent + 1) // 3 if indent % 2 else indent // 2, 2)
        if lvl == 0 and pending:
            images(pending); pending.clear()
        if lvl > 0:
            pending += re.findall(r"`([\w.-]+\.png)`", text)
        if numbered and lvl == 0:
            par = doc.add_paragraph(); par.paragraph_format.left_indent = Cm(0.63)
            par.paragraph_format.first_line_indent = Cm(-0.63); par.paragraph_format.space_after = Pt(2)
            text = re.match(r"^\s*(\d+)\.", raw).group(1) + ".\t" + text
        else:
            par = doc.add_paragraph(style=["List Bullet", "List Bullet 2", "List Bullet 3"][lvl])
        add_runs(par, text)
        if text.startswith("**Hình:**"): images(re.findall(r"`([\w.-]+\.png)`", text))
    else:
        par = doc.add_paragraph(); par.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        if raw.startswith(" "): par.paragraph_format.left_indent = Cm(0.63)   # đoạn tiếp theo của một mục
        add_runs(par, clean(s))
    i += 1
if pending: images(pending)
rep.save(out); print("saved", out)
