"""Dựng slide thuyết trình (9 slide) từ nội dung docs/bao-cao/NOI_DUNG_SLIDE.md.

Cách chạy:  python slide_pptx.py <thư mục hinh> <file ra .pptx>
Theme "Retro Neon Snake": màu và font lấy theo game. Sơ đồ vẽ bằng shape nên sửa được trong PowerPoint.
"""
import io
import random
import sys

import qrcode
from lxml import etree
from PIL import Image, ImageDraw, ImageFilter
from pptx import Presentation
from pptx.chart.data import CategoryChartData
from pptx.dml.color import RGBColor
from pptx.enum.chart import XL_CHART_TYPE, XL_LABEL_POSITION
from pptx.enum.dml import MSO_LINE_DASH_STYLE, MSO_THEME_COLOR as T
from pptx.enum.shapes import MSO_CONNECTOR, MSO_SHAPE
from pptx.enum.text import MSO_ANCHOR, PP_ALIGN
from pptx.oxml.ns import qn
from pptx.util import Inches, Pt

IMG, OUT = sys.argv[1:3]
REPO = "github.com/Kunokui/IT008.R12-RanSanMoi"
VIDEO = "https://drive.google.com/file/d/1hK_4yIzpY5lUZRJ1ZbcgykFgTpcMrJhp/view?usp=sharing"
TOTAL = 9

THEME = dict(name="Retro Neon Snake", head="Chakra Petch", body="Segoe UI", colors=dict(
    dk1="060906", lt1="E6FFE6", dk2="0E1A12", lt2="A3BFAB",
    accent1="00FF66", accent2="FF4D6D", accent3="FFCC00", accent4="00E5FF", accent5="FF3FD0", accent6="A06BFF",
    hlink="00E5FF", folHlink="A06BFF"))

BG, TEXT, PANEL, MUTED = T.BACKGROUND_1, T.TEXT_1, T.BACKGROUND_2, T.TEXT_2
GREEN, RED, YELLOW, CYAN, PINK, PURPLE = T.ACCENT_1, T.ACCENT_2, T.ACCENT_3, T.ACCENT_4, T.ACCENT_5, T.ACCENT_6


# ------------------------------------------------------------------ ảnh nền
def board_image(w, h, cell, cover=False):
    """Nền bàn chơi: lưới rất mờ; bản bìa có thêm rắn và mồi phát sáng như trong game."""
    im = Image.new("RGB", (w, h), (6, 9, 6))
    d = ImageDraw.Draw(im)
    for x in range(0, w, cell):
        d.line([(x, 0), (x, h)], fill=(10, 19, 13))
    for y in range(0, h, cell):
        d.line([(0, y), (w, y)], fill=(10, 19, 13))
    if not cover:
        return im
    glow = Image.new("RGB", (w, h), (0, 0, 0)); g = ImageDraw.Draw(glow)
    top = []

    def seg(c, r, col, head=False):
        box = [c * cell + 3, r * cell + 3, (c + 1) * cell - 3, (r + 1) * cell - 3]
        g.rectangle([box[0] - 6, box[1] - 6, box[2] + 6, box[3] + 6], fill=tuple(int(v * .62) for v in col))
        top.append((box, tuple(int(v + (255 - v) * .6) for v in col) if head else col))

    def path(points):
        cells = [points[0]]
        for (x1, y1), (x2, y2) in zip(points, points[1:]):
            while (x1, y1) != (x2, y2):
                x1 += (x2 > x1) - (x2 < x1); y1 += (y2 > y1) - (y2 < y1)
                cells.append((x1, y1))
        return cells

    snakes = [
        ((0, 255, 102), path([(31, 13), (31, 10), (25, 10), (25, 7), (30, 7), (30, 3), (23, 3), (23, 5), (21, 5)])),
        ((0, 229, 255), path([(21, 16), (21, 13), (27, 13), (27, 15), (28, 15)])),
    ]
    for col, cells in snakes:
        for i, (c, r) in enumerate(cells):
            seg(c, r, col, i == len(cells) - 1)
    foods = [(19, 5, (255, 42, 85)), (30, 15, (255, 204, 0)), (27, 1, (255, 42, 85))]
    for c, r, col in foods:
        cx, cy = (c + .5) * cell, (r + .5) * cell
        g.ellipse([cx - cell * .55, cy - cell * .55, cx + cell * .55, cy + cell * .55], fill=tuple(int(v * .7) for v in col))
    glow = glow.filter(ImageFilter.GaussianBlur(cell * .3))
    im = Image.fromarray(__import__("numpy").maximum(__import__("numpy").array(im), __import__("numpy").array(glow)))
    d = ImageDraw.Draw(im)
    for box, col in top:
        d.rectangle(box, fill=col)
        d.rectangle([box[0], box[1], box[2], box[1] + 6], fill=tuple(int(v + (255 - v) * .45) for v in col))
    for c, r, col in foods:
        cx, cy, q = (c + .5) * cell, (r + .5) * cell, cell * .3
        d.ellipse([cx - q, cy - q, cx + q, cy + q], fill=col)
        d.ellipse([cx - q * .5, cy - q * .6, cx - q * .05, cy - q * .15], fill=(255, 220, 225))
    return im


def png(im):
    b = io.BytesIO(); im.save(b, "PNG"); b.seek(0)
    return b


def set_background(part_owner, im):
    """Đặt ảnh làm nền của master hoặc layout (không phải hình rời, nên không bấm nhầm được)."""
    _, rid = part_owner.part.get_or_add_image_part(png(im))
    c = part_owner._element.find(qn("p:cSld"))
    old = c.find(qn("p:bg"))
    if old is not None:
        c.remove(old)
    c.insert(0, etree.fromstring(
        '<p:bg xmlns:p="http://schemas.openxmlformats.org/presentationml/2006/main" '
        'xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" '
        'xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><p:bgPr><a:blipFill>'
        f'<a:blip r:embed="{rid}"/><a:stretch><a:fillRect/></a:stretch></a:blipFill><a:effectLst/></p:bgPr></p:bg>'))


# ------------------------------------------------------------------ theme, master, layout
prs = Presentation()
prs.slide_width, prs.slide_height = 12192000, 6858000
master = prs.slide_master

theme_part = next(r.target_part for r in master.part.rels.values() if r.reltype.endswith("/theme"))
th = etree.fromstring(theme_part.blob)
th.set("name", THEME["name"])
clr = th.find(".//" + qn("a:clrScheme")); clr.set("name", THEME["name"])
for el in clr:
    for ch in list(el):
        el.remove(ch)
    etree.SubElement(el, qn("a:srgbClr")).set("val", THEME["colors"][etree.QName(el).localname])
fs = th.find(".//" + qn("a:fontScheme")); fs.set("name", THEME["name"])
for tag, face in (("a:majorFont", THEME["head"]), ("a:minorFont", THEME["body"])):
    f = fs.find(qn(tag)); f.find(qn("a:latin")).set("typeface", face)
    for extra in f.findall(qn("a:font")):
        f.remove(extra)
theme_part._blob = etree.tostring(th, xml_declaration=True, encoding="UTF-8", standalone=True)

cm = master._element.find(qn("p:clrMap"))
for k, v in dict(bg1="dk1", tx1="lt1", bg2="dk2", tx2="lt2").items():
    cm.set(k, v)
set_background(master, board_image(1920, 1080, 54))

keep = {"Title Slide": "Bìa", "Title and Content": "Chữ trái, hình phải", "Title Only": "Chỉ tiêu đề", "Section Header": "Demo"}
for lay in list(prs.slide_layouts):
    if lay.name not in keep:
        prs.slide_layouts.remove(lay)
L = {}
for lay in prs.slide_layouts:
    L[keep[lay.name]] = lay
    lay._element.find(qn("p:cSld")).set("name", keep[lay.name])
set_background(L["Bìa"], board_image(1920, 1080, 60, cover=True))


def place(s, x, y, w, h):
    s.left, s.top, s.width, s.height = Inches(x), Inches(y), Inches(w), Inches(h)


def zero_inset(s, anchor):
    s.text_frame.margin_left = s.text_frame.margin_right = s.text_frame.margin_top = s.text_frame.margin_bottom = 0
    s.text_frame.vertical_anchor = anchor


def style_levels(style, size, color, bold=False):
    """Sửa titleStyle/bodyStyle của master: cỡ chữ, màu, bỏ dấu đầu dòng, canh trái."""
    for lvl in style:
        if not etree.QName(lvl).localname.startswith("lvl"):
            continue
        lvl.set("algn", "l"); lvl.set("marL", "0"); lvl.set("indent", "0")
        for b in ("a:buChar", "a:buFont", "a:buAutoNum", "a:buNone"):
            for e in lvl.findall(qn(b)):
                lvl.remove(e)
        rpr = lvl.find(qn("a:defRPr"))
        rpr.addprevious(etree.Element(qn("a:buNone")))
        rpr.set("sz", str(size * 100)); rpr.set("b", "1" if bold else "0")
        fill = rpr.find(qn("a:solidFill"))
        for ch in list(fill):
            fill.remove(ch)
        etree.SubElement(fill, qn("a:schemeClr")).set("val", color)


tx = master._element.find(qn("p:txStyles"))
style_levels(tx.find(qn("p:titleStyle")), 34, "accent1", True)
style_levels(tx.find(qn("p:bodyStyle")), 18, "tx1")

TITLE_BOX = (0.6, 0.42, 12.1, 0.75)
for owner in [master, *prs.slide_layouts]:
    for s in list(owner.placeholders):
        t = s.placeholder_format.type
        n = int(t)
        if n == 16:                                   # ngày: không dùng
            s._element.getparent().remove(s._element)
        elif n == 15:                                 # chân trang
            place(s, 0.6, 6.98, 5, 0.25); zero_inset(s, MSO_ANCHOR.MIDDLE)
            s.text_frame.text = "Rắn săn mồi · IT008.R12"
            p = s.text_frame.paragraphs[0]; p.alignment = PP_ALIGN.LEFT
            p.runs[0].font.size = Pt(11); p.runs[0].font.color.theme_color = MUTED
        elif n == 13:                                 # số trang
            place(s, 12.28, 6.98, 0.45, 0.25); zero_inset(s, MSO_ANCHOR.MIDDLE)
            p = s.text_frame.paragraphs[0]; p.alignment = PP_ALIGN.RIGHT
            for r in s._element.iter(qn("a:rPr")):
                r.set("sz", "1100")
        elif n in (1, 3):
            place(s, *TITLE_BOX); zero_inset(s, MSO_ANCHOR.MIDDLE)
        elif n in (2, 7):
            place(s, 0.6, 1.5, 4.4, 5.1); zero_inset(s, MSO_ANCHOR.TOP)
        elif n == 4:
            place(s, 0.6, 3.6, 6.6, 1.0); zero_inset(s, MSO_ANCHOR.TOP)


def layout_text(lay, idx, box, size, color=None, anchor=MSO_ANCHOR.TOP):
    s = next(p for p in lay.placeholders if p.placeholder_format.idx == idx)
    place(s, *box); zero_inset(s, anchor)
    for e in s._element.iter(qn("a:lstStyle")):
        for ch in list(e):
            e.remove(ch)
        lv = etree.SubElement(e, qn("a:lvl1pPr")); lv.set("algn", "l"); lv.set("marL", "0"); lv.set("indent", "0")
        etree.SubElement(lv, qn("a:buNone"))
        r = etree.SubElement(lv, qn("a:defRPr")); r.set("sz", str(size * 100))
        if color:
            etree.SubElement(etree.SubElement(r, qn("a:solidFill")), qn("a:schemeClr")).set("val", color)


layout_text(L["Bìa"], 0, (0.6, 1.75, 6.6, 1.3), 66, "accent1", MSO_ANCHOR.BOTTOM)
layout_text(L["Bìa"], 1, (0.6, 3.25, 5.9, 0.9), 20, "tx1")
layout_text(L["Demo"], 0, (0.6, 1.3, 4.4, 1.3), 80, "accent1", MSO_ANCHOR.BOTTOM)
layout_text(L["Demo"], 1, (0.6, 2.8, 4.4, 0.8), 18, "tx1")


# ------------------------------------------------------------------ công cụ vẽ
def new_slide(layout, title, notes, number):
    s = prs.slides.add_slide(L[layout])
    s.shapes.title.text = title
    s.notes_slide.notes_text_frame.text = notes
    if layout != "Bìa":
        for p in L[layout].placeholders:              # chép chân trang + số trang từ layout
            if int(p.placeholder_format.type) in (13, 15):
                s.shapes._spTree.append(etree.fromstring(etree.tostring(p._element)))
        progress(s, number)
    return s


def fill(shape, color, line=None, width=1.25, brightness=0, dash=None):
    if color is None:
        shape.fill.background()
    else:
        shape.fill.solid(); shape.fill.fore_color.theme_color = color
        if brightness:
            shape.fill.fore_color.brightness = brightness
    if line is None:
        shape.line.fill.background()
    else:
        shape.line.color.theme_color = line; shape.line.width = Pt(width)
        if dash:
            shape.line.dash_style = dash
    st = shape._element.find(qn("p:style"))           # bỏ bóng/hiệu ứng mặc định của theme
    if st is not None:
        shape._element.remove(st)


def rect(par, x, y, w, h, color, line=None, name=None, **kw):
    s = par.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(x), Inches(y), Inches(w), Inches(h))
    fill(s, color, line, **kw)
    if name:
        s.name = name
    return s


def write(tf, paras, align=PP_ALIGN.LEFT, anchor=MSO_ANCHOR.TOP, inset=0.0):
    """paras: danh sách đoạn; mỗi đoạn là danh sách (chữ, cỡ, màu, đậm, font tiêu đề?) hoặc dict(space=…, runs=[…])."""
    tf.word_wrap = True; tf.vertical_anchor = anchor
    tf.margin_left = tf.margin_right = Inches(inset); tf.margin_top = tf.margin_bottom = Inches(min(inset, 0.04))
    for i, para in enumerate(paras):
        space = 0
        if isinstance(para, dict):
            space, para = para.get("space", 0), para["runs"]
        p = tf.paragraphs[0] if i == 0 else tf.add_paragraph()
        p.alignment = align
        if space:
            p.space_before = Pt(space)
        for run in para:
            txt, size, color, bold, *head = run
            r = p.add_run(); r.text = txt
            r.font.size = Pt(size) if size else None
            if bold:
                r.font.bold = True
            if color is not None:
                r.font.color.theme_color = color
            if head and head[0]:
                r.font.name = "+mj-lt"
    return tf


def text(par, x, y, w, h, paras, align=PP_ALIGN.LEFT, anchor=MSO_ANCHOR.TOP, name=None):
    s = par.shapes.add_textbox(Inches(x), Inches(y), Inches(w), Inches(h))
    write(s.text_frame, paras, align, anchor)
    if name:
        s.name = name
    return s


def box(par, x, y, w, h, title, sub=None, line=GREEN, size=15, sub_size=13, color=PANEL, name=None, width=1.5):
    s = rect(par, x, y, w, h, color, line, name or title, width=width)
    paras = [[(title, size, TEXT, True)]]
    for t in (sub.split("\n") if sub else []):
        paras.append([(t, sub_size, MUTED, False)])
    write(s.text_frame, paras, PP_ALIGN.CENTER, MSO_ANCHOR.MIDDLE, 0.01)
    return s


def arrow(par, x1, y1, x2, y2, color=TEXT, width=2.0, dash=None, both=False, name="Mũi tên"):
    c = par.shapes.add_connector(MSO_CONNECTOR.STRAIGHT, Inches(x1), Inches(y1), Inches(x2), Inches(y2))
    c.line.color.theme_color = color; c.line.width = Pt(width); c.name = name
    if dash:
        c.line.dash_style = dash
    ln = c.line._get_or_add_ln()
    if both:
        e = etree.SubElement(ln, qn("a:headEnd")); e.set("type", "triangle")
    e = etree.SubElement(ln, qn("a:tailEnd")); e.set("type", "triangle"); e.set("w", "med"); e.set("len", "med")
    st = c._element.find(qn("p:style"))
    if st is not None:
        c._element.remove(st)
    return c


def glow(shape, color="accent1", rad=12, alpha=45):
    """Quầng sáng cho chữ tiêu đề, giống tiêu đề trong game."""
    for rpr in [r.get_or_add_rPr() for p in shape.text_frame.paragraphs for r in p._p.findall(qn("a:r"))]:
        e = etree.fromstring(
            '<a:effectLst xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main">'
            f'<a:glow rad="{rad * 12700}"><a:schemeClr val="{color}"><a:alpha val="{alpha * 1000}"/></a:schemeClr></a:glow></a:effectLst>')
        before = [c for c in rpr if etree.QName(c).localname in ("ln", "solidFill")]
        (before[-1].addnext(e) if before else rpr.insert(0, e))


def progress(slide, n):
    """Thanh tiến độ là con rắn: dài thêm một đốt mỗi slide, đuổi theo mồi ở ô cuối."""
    g = slide.shapes.add_group_shape(); g.name = f"Tiến độ {n}/{TOTAL}"
    c, x0, y = 0.15, 10.35, 7.03
    for i in range(TOTAL):
        x = x0 + i * (c + 0.03)
        if i < n:
            s = rect(g, x, y, c, c, GREEN, brightness=0.55 if i == n - 1 else 0)
        elif i == TOTAL - 1:
            s = g.shapes.add_shape(MSO_SHAPE.OVAL, Inches(x + .02), Inches(y + .02), Inches(c - .04), Inches(c - .04)); fill(s, RED)
        else:
            s = rect(g, x, y, c, c, PANEL)


def picture(slide, file, x, y, w, h, alt, crop_anchor=0.5):
    """Ảnh chụp game, cắt cho đúng tỉ lệ khung, viền mảnh và hai góc pixel như khung trong game."""
    im = Image.open(f"{IMG}/{file}")
    p = slide.shapes.add_picture(f"{IMG}/{file}", Inches(x), Inches(y), Inches(w), Inches(h))
    r, want = im.width / im.height, w / h
    if r > want:
        c = 1 - want / r; p.crop_left = c * crop_anchor; p.crop_right = c * (1 - crop_anchor)
    else:
        c = 1 - r / want; p.crop_top = c * crop_anchor; p.crop_bottom = c * (1 - crop_anchor)
    p.line.color.theme_color = GREEN; p.line.width = Pt(1); p.name = alt
    p._element.nvPicPr.cNvPr.set("descr", alt)
    q = 0.11
    rect(slide, x - q / 2, y - q / 2, q, q, GREEN, name="Góc pixel")
    rect(slide, x + w - q / 2, y + h - q / 2, q, q, GREEN, name="Góc pixel")
    return p


class Board:
    """Bàn cờ nhỏ vẽ bằng shape, gộp thành một nhóm."""

    def __init__(self, slide, x, y, cell, cols, rows, name):
        self.g = slide.shapes.add_group_shape(); self.g.name = name
        self.x, self.y, self.c, self.cols, self.rows = x, y, cell, cols, rows
        for r in range(rows):
            for c in range(cols):
                s = rect(self.g, x + c * cell, y + r * cell, cell, cell, PANEL, PANEL, width=0.75)
                s.line.color.brightness = 0.12

    def mid(self, c, r):
        return self.x + (c + .5) * self.c, self.y + (r + .5) * self.c

    def cell(self, c, r, color, label=None, head=False, size=14):
        m = 0.03
        s = rect(self.g, self.x + c * self.c + m, self.y + r * self.c + m, self.c - 2 * m, self.c - 2 * m, color,
                 brightness=0.6 if head else 0)
        if label:
            write(s.text_frame, [[(label, size, BG, True)]], PP_ALIGN.CENTER, MSO_ANCHOR.MIDDLE)
            s.text_frame.word_wrap = False

    def food(self, c, r, color=RED):
        x, y = self.mid(c, r); q = self.c * .3
        s = self.g.shapes.add_shape(MSO_SHAPE.OVAL, Inches(x - q), Inches(y - q), Inches(2 * q), Inches(2 * q)); fill(s, color)

    def line(self, pts, color, width=2.5, dash=None, end=True):
        P = [self.mid(*p) for p in pts]
        for i, (a, b) in enumerate(zip(P, P[1:])):
            if end and i == len(P) - 2:
                arrow(self.g, *a, *b, color=color, width=width, dash=dash)
            else:
                c = self.g.shapes.add_connector(MSO_CONNECTOR.STRAIGHT, *[Inches(v) for v in (*a, *b)])
                c.line.color.theme_color = color; c.line.width = Pt(width)
                if dash:
                    c.line.dash_style = dash
                st = c._element.find(qn("p:style"))
                if st is not None:
                    c._element.remove(st)


def body(slide, paras):
    s = next(p for p in slide.placeholders if p.placeholder_format.idx == 1)
    write(s.text_frame, paras)
    return s


def label(txt, color):
    return [(txt, 20, color, True, True)]


# ================================================================== 1. Bìa
s = new_slide("Bìa", "RẮN SĂN MỒI", """Người nói: Đạt · 0:20

"Rắn săn mồi là đề tài quen thuộc, nên nhóm em không dừng ở 'ăn mồi, đụng tường thì thua'. Nhóm chọn hướng nhiều chức năng nhưng liên kết tốt với nhau, và chọn AI làm điểm nhấn thuật toán.\"""", 1)
glow(s.shapes.title, rad=14, alpha=40)
body(s, [[("Đồ án Lập trình trực quan – IT008.R12", 20, TEXT, True)], {"space": 4, "runs": [("GVHD: Nguyễn Tấn Toàn", 18, MUTED, False)]}])
text(s, 0.6, 5.1, 6, 1.5, [
    [("Nguyễn Hoàng Đạt", 18, TEXT, False)], [("Trần Công Phước", 18, TEXT, False)],
    [("Huỳnh Phúc Đức", 18, TEXT, False)], [("Hồ Huy Doanh", 18, TEXT, False)]], name="Thành viên nhóm")

# ================================================================== 2. Sản phẩm
s = new_slide("Chỉ tiêu đề", "Nhiều chức năng, kết hợp được với nhau", """Người nói: Đức · 1:00

- Mọi chức năng đều chọn được trên giao diện và kết hợp được với nhau.
- Ví dụ: trộn 4 chế độ, bật mồi đặc biệt, rồi đấu với bot.
- Giao diện tự vẽ bằng GDI+ (DoubleBuffered, không nháy), chỉ dùng thư viện có sẵn của .NET. xUnit chỉ dùng cho project test.
- Số liệu: khoảng 13.000 dòng code không tính test; 536 ca test; 44 Pull Request đã merge (tính tới tag v1.0).""", 2)
shots = [("s-mode-select.png", "7 chế độ trộn được", .5), ("s-special-food.png", "5 mồi đặc biệt", .5), ("s-multi-snake.png", "1–4 rắn, người và bot", .5),
         ("s-ai-path.png", "AI ba mức", .5), ("s-lan-lobby.png", "Chơi qua LAN", .3), ("s-boss.png", "Đánh boss", .4)]
W, H = 2.8, 1.96
for i, (f, cap, an) in enumerate(shots):
    x, y = 0.6 + (i % 3) * (W + .3), 1.5 + (i // 3) * (H + .72)
    picture(s, f, x, y, W, H, f"Ảnh chụp game: {cap}", an)
    text(s, x, y + H + .08, W, .36, [[(cap, 16, TEXT, True)]], name=cap)
for i, (n, t) in enumerate([("13.000", "dòng code C#"), ("536", "ca test tự động"), ("44", "Pull Request")]):
    text(s, 10.2, 1.4 + i * 1.32, 2.6, 1.2, [[(n, 44, YELLOW, True, True)], [(t, 16, TEXT, False)]], name=t)
text(s, 10.2, 5.5, 2.55, 1.1, [[("C# WinForms, .NET 10", 16, TEXT, True)], [("Vẽ bằng GDI+, chỉ dùng thư viện có sẵn", 16, MUTED, False)]], name="Công nghệ")

# ================================================================== 3. Cấu trúc hệ thống
s = new_slide("Chỉ tiêu đề", "Cấu trúc hệ thống: Core không biết WinForms", """Người nói: Đạt · 1:15

- Mũi tên chỉ hướng phụ thuộc: tầng dưới không biết tầng trên. UI gọi Tick(), Core báo lại bằng event.
- Ô viền vàng là 6 điểm mở rộng. Ví dụ liên kết tốt:
  + bot chỉ là một IController, giống bàn phím, nên chơi được ở mọi chế độ;
  + rắn của máy khách LAN cũng chỉ là một IController khác (NetworkController);
  + cả trận boss nằm trong một lớp IGameRule (BossRule).
- Nếu hỏi "có thật là không sửa engine không": khi làm boss, nhóm thêm vào IGameRule vài điểm móc dùng chung (IsObstacle, IsCooperative), không có dòng nào riêng cho boss trong vòng tick.""", 3)


def band(x, y, w, h, title, note, color):
    rect(s, x, y, w, h, None, color, f"Tầng {title}", width=1.5, dash=MSO_LINE_DASH_STYLE.DASH)
    text(s, x + .15, y + .07, w - .3, .34, [[(title, 17, color, True, True), (note, 13, MUTED, False)]], name=f"Nhãn {title}")


band(.6, 1.4, 8.5, 1.4, "UI", "   WinForms: vẽ, nhận phím, ghép các phần", CYAN)
for i, t in enumerate(["MainMenuForm", "ModeSelectForm", "GameForm", "BoardControl", "LanGameForm"]):
    box(s, .78 + i * 1.65, 1.9, 1.54, .7, t, line=CYAN, size=13)
band(.6, 3.25, 3.35, 1.3, "AI", "   chỉ dùng Core", PINK)
box(s, .78, 3.73, 1.42, .64, "AiController", line=PINK, size=13)
box(s, 2.35, 3.73, 1.42, .64, "IBotStrategy", line=YELLOW, size=13, width=2.25)
band(5.75, 3.25, 3.35, 1.3, "Network", "   chỉ dùng Core", PURPLE)
box(s, 5.93, 3.73, 1.42, .64, "LanSession", line=PURPLE, size=13)
box(s, 7.5, 3.73, 1.42, .64, "LineConnection", line=PURPLE, size=13)
band(.6, 5.0, 8.5, 1.72, "Core", "   không tham chiếu WinForms, chạy được không cần mở cửa sổ", GREEN)
box(s, .78, 5.48, 2.2, 1.08, "GameEngine", "Tick(), va chạm, event", size=17)
for i, t in enumerate(["IController", "IGameRule", "IFoodEffect", "TimedEffect", "IBossAttack", "GameSnapshot"]):
    ext = t != "GameSnapshot"
    box(s, 3.2 + (i % 3) * 1.93, 5.48 + (i // 3) * .58, 1.8, .5, t, line=YELLOW if ext else GREEN, size=13, width=2.25 if ext else 1.5)
arrow(s, 2.27, 2.8, 2.27, 3.25, PINK); arrow(s, 7.42, 2.8, 7.42, 3.25, PURPLE)
arrow(s, 2.27, 4.55, 2.27, 5.0, PINK); arrow(s, 7.42, 4.55, 7.42, 5.0, PURPLE)
arrow(s, 4.35, 2.8, 4.35, 5.0, CYAN, 2.5); arrow(s, 5.35, 5.0, 5.35, 2.8, GREEN, 2.5, MSO_LINE_DASH_STYLE.DASH)
text(s, 4.4, 3.42, .92, .34, [[("Tick()", 14, CYAN, True)]], PP_ALIGN.CENTER, name="Tick")
text(s, 4.4, 3.98, .92, .34, [[("event", 14, GREEN, True)]], PP_ALIGN.CENTER, name="event")
text(s, 9.5, 1.4, 3.25, 1.6, [label("Một engine dùng chung", GREEN), {"space": 4, "runs": [("AI, LAN, test và mô phỏng đều chạy trên cùng một GameEngine.", 16, TEXT, False)]}], name="Một engine")
text(s, 9.5, 3.25, 3.25, 1.6, [label("6 điểm mở rộng", YELLOW), {"space": 4, "runs": [("Thêm chức năng là thêm một lớp mới, hầu như không sửa engine.", 16, TEXT, False)]}], name="Điểm mở rộng")
text(s, 9.5, 5.0, 3.25, 1.7, [label("Ghép được với nhau", GREEN), {"space": 4, "runs": [("Bàn phím, bot, máy khách LAN đều là IController, nên đổi người điều khiển không đụng tới luật chơi.", 16, TEXT, False)]}], name="Ghép được")

# ================================================================== 4. Va chạm
s = new_slide("Chữ trái, hình phải", "Bài toán 1: nhiều rắn va chạm cùng lúc", """Người nói: Đạt · 1:00

- Mở bằng câu hỏi: "Rắn đi vào đúng ô đuôi của chính nó thì có thua không?" Không, vì đuôi dời đi cùng lúc (trừ khi vừa ăn mồi, đuôi đứng yên).
- Ca khó: hai rắn đổi chỗ đầu. Nếu chỉ so ô đích thì bỏ sót, vì hai đầu "đi xuyên qua nhau".
- Hai đầu vào cùng ô có mồi: cả hai chết, không ai được ăn, mồi còn nguyên.
- Bằng chứng: MultiSnakeTests (đổi chỗ đầu, cùng lao vào một mồi, đuôi rắn khác) và GameEngineTests (đuôi của chính mình) dựng đúng từng ca.""", 4)
body(s, [label("Cách ngây thơ", RED),
         {"space": 4, "runs": [("Cho từng rắn đi rồi kiểm tra ngay. Kết quả phụ thuộc rắn nào được xét trước.", 18, TEXT, False)]},
         {"space": 26, "runs": label("Giải pháp: chia pha", GREEN)},
         {"space": 4, "runs": [("1.  Tính ô đầu mới của mọi rắn", 18, TEXT, False)]},
         {"space": 4, "runs": [("2.  Tìm hết va chạm với thân sau khi đi", 18, TEXT, False)]},
         {"space": 4, "runs": [("3.  Xử lý một lượt, rồi mới di chuyển", 18, TEXT, False)]},
         {"space": 26, "runs": label("Kiểm chứng", YELLOW)},
         {"space": 4, "runs": [("Mỗi ca bên phải có test dựng sẵn đúng tình huống đó.", 18, TEXT, False)]}])
C = .58
cols = [5.45, 7.93, 10.41]
heads = ["Đầu vào ô đuôi", "Hai đầu đổi chỗ", "Cùng vào một ô"]
verdict = [("SỐNG", GREEN, "Đuôi dời đi cùng lúc"), ("CẢ HAI CHẾT", RED, "Chỉ so ô đích là bỏ sót"), ("CẢ HAI CHẾT", RED, "Không ai ăn được mồi")]
for x, h, (v, col, why) in zip(cols, heads, verdict):
    text(s, x, 1.5, 2.32, .4, [[(h, 17, TEXT, True)]], PP_ALIGN.CENTER, name=h)
    text(s, x - .04, 4.6, 2.4, 1.2, [[(v, 22, col, True, True)], {"space": 3, "runs": [(why, 15, TEXT, False)]}], PP_ALIGN.CENTER, name=f"{h}: {v}")
b = Board(s, cols[0], 2.08, C, 4, 4, "Bàn: đầu vào ô đuôi")
for c, r, t, hd in [(1, 1, "đuôi", 0), (2, 1, None, 0), (2, 2, None, 0), (1, 2, "đầu", 1)]:
    b.cell(c, r, GREEN, t, hd, 11)
b.line([(0, 2.2), (0, .85)], TEXT, 3)
b = Board(s, cols[1], 2.08, C, 4, 4, "Bàn: hai đầu đổi chỗ")
b.cell(0, 1, GREEN); b.cell(1, 1, GREEN, "A", True); b.cell(2, 1, CYAN, "B", True); b.cell(3, 1, CYAN)
b.line([(1, 2), (2, 2)], GREEN, 3); b.line([(2, 2.45), (1, 2.45)], CYAN, 3)
b = Board(s, cols[2], 2.08, C, 4, 4, "Bàn: hai đầu cùng vào một ô")
b.cell(0, 1, GREEN); b.cell(1, 1, GREEN, "A", True); b.food(2, 1); b.cell(3, 1, CYAN, "B", True); b.cell(3, 2, CYAN)
b.line([(1.5, 1), (1.82, 1)], GREEN, 3); b.line([(2.5, 1), (2.18, 1)], CYAN, 3)

# ================================================================== 5. Trộn chế độ
s = new_slide("Chỉ tiêu đề", "Bài toán 2: trộn nhiều chế độ chơi", """Người nói: Đạt · 1:00

- ModeCatalog giữ thứ tự gọi rule và bảng xung đột. 7 chế độ cho 52 cách trộn hợp lệ.
- Khiên của mồi đặc biệt đỡ va chạm qua cùng chuỗi này, nên tự đỡ được cả tường của Mọc tường lẫn boss, không cần viết code riêng.
- Đi qua mép bàn ở Không viền không phải va chạm: engine hỏi WrapEdge trước, nên khiên không bị vỡ oan.
- Câu chuyển: "Phần điểm nhấn thuật toán là AI, mời bạn Doanh.\"""", 5)
y, h = 1.6, 1.15
box(s, .6, y, 2.1, h, "Va chạm", "tường, thân, boss", line=MUTED, size=17, sub_size=14)
box(s, 3.45, y, 2.5, h, "Hiệu ứng của rắn", "Khiên, Bóng ma, Bất tử", size=17, sub_size=14)
box(s, 6.7, y, 3.35, h, "Các rule theo thứ tự", "Cạnh bàn → Cổng → Mọc tường\n→ Mồi độc → Boss", size=17, sub_size=14)
box(s, 10.8, y, 1.93, h, "Rắn chết", "không ai nhận", line=RED, size=17, sub_size=14)
for a, c in [(2.7, 3.45), (5.95, 6.7), (10.05, 10.8)]:
    arrow(s, a + .05, y + h / 2, c - .05, y + h / 2, TEXT, 2.25)
for x, w in [(3.45, 2.5), (6.7, 3.35)]:
    text(s, x, y + h + .08, w, .34, [[("Nhận thì dừng tại đây", 14, GREEN, False)]], PP_ALIGN.CENTER, name="Dừng chuỗi")
text(s, .6, 3.65, 3.55, 2.9, [label("Cách ngây thơ", RED),
     {"space": 4, "runs": [("if (mode == …) rải khắp engine. Thêm một chế độ là phải xét lại mọi tổ hợp.", 18, TEXT, False)]}], name="Cách ngây thơ")
text(s, 4.5, 3.65, 3.75, 2.9, [label("Giải pháp", GREEN),
     {"space": 4, "runs": [("Mỗi chế độ là một lớp IGameRule. Trộn chế độ là ghép danh sách rule.", 18, TEXT, False)]},
     {"space": 12, "runs": [("52 cách trộn", 18, YELLOW, True), (" từ 7 chế độ. Boss thêm sau cùng mà gần như không sửa engine.", 18, TEXT, False)]}], name="Giải pháp")
picture(s, "s-mode-select.png", 9.16, 3.7, 3.57, 2.4, "Màn chọn chế độ: chế độ xung đột bị làm mờ", .25)
text(s, 9.16, 6.2, 3.6, .55, [[("Đã chọn Không viền thì Cổ điển và Thư giãn bị làm mờ", 14, MUTED, False)]], name="Chú thích ảnh")

# ================================================================== 6. AI
s = new_slide("Chỉ tiêu đề", "Bài toán 3: AI ba mức, mức sau sửa lỗi mức trước", """Người nói: Doanh · 2:00 (điểm nhấn)

- Greedy nhìn đúng một bước nên tự chui vào ngõ cụt.
- BFS tìm đường ngắn nhất tới mồi, rồi giả lập thân rắn sau khi ăn và tìm đường về đuôi. Không còn đường thì đi theo đuôi: đuôi luôn dời đi nên không kẹt. BFS không chết nhưng hay câu giờ, 18/20 ván hết 10.000 tick mà chưa lấp kín bàn.
- Hamilton đánh số ô theo chu trình. Từ đuôi tới đầu số luôn tăng, nên phía trước đầu luôn trống.
- Câu hỏi hay: "Vì sao bàn Vừa phải đổi từ 25 × 17 thành 26 × 17?" Tô bàn như bàn cờ thì mỗi bước đổi màu, nên chu trình cần số ô chẵn; 425 ô là số lẻ.
- Có đường tắt thì bàn Nhỏ lấp kín sau khoảng 3.100 tick thay vì 5.400.
- Giới hạn (nếu hỏi): có tường, mồi độc, cổng, boss hoặc rắn khác thì Hamilton nhường cho BFS.
- Câu chuyển: "Phần chơi qua LAN, mời bạn Phước."

Số liệu: bàn Nhỏ 15 × 10, chế độ Cổ điển, 20 ván (seed 1–20), tối đa 10.000 tick mỗi ván.""", 6)
X = [2.35, 5.95, 9.55]; CW = 3.18
names = [("Dễ: Greedy", RED), ("Trung bình: BFS", CYAN), ("Khó: Hamilton", GREEN)]
desc = ["Luôn đi về ô gần mồi nhất, nên tự chui vào ngõ cụt.",
        "Ăn xong còn đường về đuôi không? Không thì đi theo đuôi.",
        "Đi vòng kín qua mọi ô đúng một lần, nên không tự cắn."]
for x, (n, col), t in zip(X, names, desc):
    text(s, x, 1.4, CW, .42, [[(n, 21, col, True, True)]], name=n)
    text(s, x, 3.83, CW, .85, [[(t, 16, TEXT, False)]], name=f"Ý chính {n}")
C = .44
b = Board(s, X[0], 1.95, C, 7, 4, "Greedy chui ngõ cụt")
for c, r in [(6, 3), (5, 3), (4, 3), (3, 3), (2, 3), (1, 3), (1, 2), (1, 1), (1, 0), (2, 0), (3, 0), (4, 0), (5, 0), (5, 1), (4, 1), (4, 2)]:
    b.cell(c, r, GREEN, head=(c, r) == (4, 2))
b.food(2, 1); b.line([(3.6, 2), (2, 2), (2, 1.35)], RED, 2.5)
b = Board(s, X[1], 1.95, C, 7, 4, "BFS tìm mồi rồi về đuôi")
for c, r in [(3, 3), (2, 3), (1, 3), (1, 2), (1, 1)]:
    b.cell(c, r, GREEN, "đuôi" if (c, r) == (3, 3) else None, (c, r) == (1, 1), 10)
b.food(5, 1); b.line([(1.6, 1), (4.6, 1)], CYAN, 2.5); b.line([(5, 1.4), (5, 3), (3.6, 3)], YELLOW, 2.5, MSO_LINE_DASH_STYLE.SQUARE_DOT)
b = Board(s, X[2], 1.95, C, 7, 4, "Chu trình Hamilton 7 × 4")
for c in range(3):
    b.cell(c, 0, GREEN, head=c == 2)
b.line([(2, 0), (6, 0), (6, 1), (1, 1), (1, 2), (6, 2), (6, 3), (0, 3), (0, .6)], YELLOW, 2.5)
rows = [("Lấp kín bàn", "0/20", "2/20", "20/20"), ("Tự chết", "20/20", "0/20", "0/20"), ("Độ dài cuối ván", "16%", "98%", "100%")]
gf = s.shapes.add_table(3, 4, Inches(.6), Inches(4.85), Inches(12.13), Inches(1.5)); gf.name = "Bảng so sánh ba mức AI"
tb = gf.table
tblPr = tb._tbl.tblPr
for k in ("firstRow", "bandRow"):
    tblPr.set(k, "0")
sid = tblPr.find(qn("a:tableStyleId"))
sid.text = "{2D5ABB26-0587-4C30-8999-92F81FD0307C}"          # No Style, No Grid
for i, w in enumerate([1.75, 3.6, 3.6, 3.18]):
    tb.columns[i].width = Inches(w)
for r, row in enumerate(rows):
    tb.rows[r].height = Inches(.5)
    for c, v in enumerate(row):
        cell = tb.cell(r, c); cell.fill.solid(); cell.fill.fore_color.theme_color = PANEL if r % 2 == 0 else BG
        cell.margin_left = Inches(.1 if c == 0 else 0); cell.margin_right = 0; cell.margin_top = cell.margin_bottom = Inches(.02)
        cell.vertical_anchor = MSO_ANCHOR.MIDDLE
        run = cell.text_frame.paragraphs[0].add_run(); run.text = v
        run.font.size = Pt(15 if c == 0 else 24); run.font.bold = c > 0
        good = v in ("20/20", "0/20", "100%") and not (c == 1)
        run.font.color.theme_color = TEXT if c == 0 else (YELLOW if good else TEXT)
        if c:
            run.font.name = "+mj-lt"
text(s, .6, 6.45, 12.13, .34, [[("Bàn Nhỏ 15 × 10, chế độ Cổ điển, 20 ván mỗi mức, tối đa 10.000 tick mỗi ván", 13, MUTED, False)]], name="Điều kiện đo")

# ================================================================== 7. LAN
s = new_slide("Chỉ tiêu đề", "Bài toán 4: chơi qua LAN, hai máy khớp nhau", """Người nói: Phước · 1:15

"Chỉ máy chủ chạy game. Máy khách gửi phím, nhận ảnh chụp trạng thái mỗi tick rồi vẽ. Một luồng riêng đọc mạng, bỏ vào hàng đợi có khoá, Timer lấy ra. Ping mỗi giây, 5 giây im lặng là mất kết nối. Mạng giật thì máy khách giữ vài gói rồi phát đều."

- Nói rõ: TCP và JSON là kiến thức ngoài slide bài giảng; luồng và lock là chương 8.
- Bộ đệm tự chỉnh từ 1 tới 4 gói: mạng khựng thì tăng, êm 5 giây thì giảm.
- Phím của máy khách vào engine qua NetworkController, cũng là một IController, nên không sửa engine.""", 7)
for x, t, note, col in [(.6, "Máy chủ", "   chạy engine", GREEN), (7.93, "Máy khách", "   chỉ gửi phím và vẽ", CYAN)]:
    rect(s, x, 1.45, 4.8, 3.3, None, col, t, width=1.5, dash=MSO_LINE_DASH_STYLE.DASH)
    text(s, x + .2, 1.55, 4.4, .4, [[(t, 20, col, True, True), (note, 15, MUTED, False)]], name=f"Nhãn {t}")
box(s, .8, 2.15, 2.05, .95, "GameEngine", "Tick() thật", size=16, sub_size=14)
box(s, 3.15, 2.15, 2.05, .95, "GameSnapshot", "trạng thái cả ván", size=16, sub_size=14)
box(s, .8, 3.55, 2.05, .95, "NetworkController", "một IController", size=14, sub_size=14)
box(s, 3.15, 3.55, 2.05, .95, "Hàng đợi + lock", "luồng nền đọc mạng", size=16, sub_size=14)
arrow(s, 2.85, 2.62, 3.15, 2.62, GREEN); arrow(s, 3.15, 4.02, 2.85, 4.02, YELLOW); arrow(s, 1.82, 3.55, 1.82, 3.1, YELLOW)
box(s, 8.13, 2.15, 2.05, .95, "Hàng đợi + lock", "luồng nền đọc mạng", line=CYAN, size=16, sub_size=14)
box(s, 10.48, 2.15, 2.05, .95, "SnapshotBuffer", "phát đều nhịp", line=CYAN, size=16, sub_size=14)
box(s, 8.13, 3.55, 2.05, .95, "Phím bấm", "mũi tên, WASD", line=CYAN, size=16, sub_size=14)
box(s, 10.48, 3.55, 2.05, .95, "BoardControl", "vẽ như máy chủ", line=CYAN, size=16, sub_size=14)
arrow(s, 10.18, 2.62, 10.48, 2.62, GREEN); arrow(s, 11.5, 3.1, 11.5, 3.55, GREEN)
arrow(s, 5.2, 2.62, 8.13, 2.62, GREEN, 3); arrow(s, 8.13, 4.02, 5.2, 4.02, YELLOW, 3)
text(s, 5.45, 1.86, 2.43, .65, [[("Snapshot", 16, GREEN, True)], [("JSON, mỗi tick", 14, TEXT, False)]], PP_ALIGN.CENTER, MSO_ANCHOR.BOTTOM, name="Chiều đi")
text(s, 5.45, 4.08, 2.43, .6, [[("Phím của khách", 16, YELLOW, True)]], PP_ALIGN.CENTER, name="Chiều về")
for x, n, t in [(.6, "1 nguồn sự thật", "Chỉ máy chủ tính luật chơi, nên hai máy luôn cùng một ván"),
                (4.85, "5 giây im lặng", "thì coi là mất kết nối. Ping mỗi giây để phát hiện rút dây, tắt Wi-Fi"),
                (9.1, "1–4 gói đệm", "Mạng giật thì giữ thêm gói rồi phát đều, rắn không nhảy ô")]:
    text(s, x, 5.2, 3.63, 1.5, [[(n, 24, YELLOW, True, True)], {"space": 3, "runs": [(t, 16, TEXT, False)]}], name=n)

# ================================================================== 8. Kiểm thử và mô phỏng
s = new_slide("Chỉ tiêu đề", "Bằng chứng: kiểm thử và mô phỏng", """Người nói: Đạt · 1:20

- Vì Core tách khỏi giao diện nên chạy được hàng trăm ván mà không cần mở cửa sổ. Nhóm có số liệu làm căn cứ thay vì cảm tính.
- 536 ca: 535 ca qua, 1 ca để bỏ qua có chủ ý vì nó chỉ chạy khi cần lấy số liệu so sánh BFS với Greedy.
- Ghép thử: 52 cách trộn × 1/2/4 rắn × bàn Nhỏ/Vừa = 312 ván, sau mỗi tick kiểm các điều luôn phải đúng (mồi không đè tường, thân không ra ngoài bàn…).
- Ví dụ boss: đòn rơi đá ban đầu nhắm đúng chỗ đầu rắn nên gần như vô hại, vì rắn không đứng yên. Nhóm thêm hệ số nhắm trước, chọn 0,7 vì ở đó rắn không né thắng ít nhất.
- Với 0,7 (200 ván, bàn Vừa): mỗi đòn trúng rắn không né tăng từ 2,6% lên 6,7%, còn bot biết né vẫn thắng 98%. Nghĩa là đòn đáng sợ hơn mà vẫn công bằng.
- Nếu hỏi: các số này đo ngày 9/12 khi boss còn 10 máu, trước khi làm boss nổi giận mạnh hơn. Bản v1.0 boss có 50 máu và khó hơn nhiều.
- Chuyển sang demo.""", 8)
rect(s, .6, 1.5, 5.9, 1.75, PANEL, GREEN, "Khung kết quả test", width=1)
t = text(s, .8, 1.62, 5.5, 1.5, [
    [("> dotnet test game/SnakeGame.sln", 15, MUTED, False)],
    {"space": 6, "runs": [("Passed!", 20, GREEN, True)]},
    {"space": 4, "runs": [("Failed: 0,  Passed: 535,  Skipped: 1", 16, TEXT, False)]},
    {"space": 2, "runs": [("Total: 536,  Duration: 33 s", 16, TEXT, False)]}], name="Kết quả dotnet test")
for r in t._element.iter(qn("a:rPr")):
    etree.SubElement(r, qn("a:latin")).set("typeface", "Consolas")
text(s, .6, 3.7, 5.9, .4, [label("Ghép thử mọi tổ hợp chế độ", GREEN)], name="Ghép thử")
xs = [(.6, "52", "cách trộn"), (2.15, "3", "mức số rắn"), (3.5, "2", "cỡ bàn"), (4.9, "312", "ván tự chạy")]
for (x, n, t), op in zip(xs, ["×", "×", "=", ""]):
    text(s, x, 4.2, 1.6, 1.05, [[(n, 38, YELLOW, True, True)], [(t, 15, TEXT, False)]], name=f"{n} {t}")
    if op:
        text(s, x + (1.02 if n == "52" else .78), 4.32, .4, .5, [[(op, 24, MUTED, False)]], name="Phép tính")
text(s, .6, 5.6, 5.9, .9, [[("Sau mỗi tick kiểm tra: mồi không đè tường, thân không ra ngoài bàn, không rắn nào nằm trong boss.", 16, TEXT, False)]], name="Bất biến")
text(s, 7.05, 1.42, 5.7, .8, [label("Chỉnh đòn boss bằng mô phỏng", GREEN), {"space": 2, "runs": [("Tỉ lệ thắng của rắn không né, theo hệ số nhắm trước", 15, TEXT, False)]}], name="Mô phỏng boss")
cd = CategoryChartData(); cd.categories = ["0,2", "0,5", "0,7", "1", "2"]
cd.add_series("Rắn không né: tỉ lệ thắng", (.54, .43, .37, .43, .47))
gf = s.shapes.add_chart(XL_CHART_TYPE.COLUMN_CLUSTERED, Inches(6.95), Inches(2.25), Inches(5.8), Inches(3.0), cd); gf.name = "Biểu đồ chọn hệ số nhắm trước"
ch = gf.chart; ch.has_legend = False; ch.has_title = False
pl = ch.plots[0]; pl.gap_width = 55; pl.has_data_labels = True
dl = pl.data_labels; dl.number_format = "0%"; dl.number_format_is_linked = False; dl.position = XL_LABEL_POSITION.OUTSIDE_END
dl.font.size = Pt(16); dl.font.bold = True; dl.font.color.theme_color = TEXT
ch.value_axis.visible = False; ch.value_axis.has_major_gridlines = False; ch.value_axis.minimum_scale = 0; ch.value_axis.maximum_scale = .62
ca = ch.category_axis; ca.tick_labels.font.size = Pt(15); ca.tick_labels.font.color.theme_color = TEXT
ca.format.line.color.theme_color = MUTED; ca.has_major_gridlines = False
ser = pl.series[0]; ser.format.fill.solid(); ser.format.fill.fore_color.theme_color = MUTED; ser.format.fill.fore_color.brightness = -.5
pt = ser.points[2]; pt.format.fill.solid(); pt.format.fill.fore_color.theme_color = YELLOW
text(s, 7.05, 5.3, 5.7, 1.0, [[("Chọn 0,7: ", 18, YELLOW, True), ("đòn trúng nhiều gấp 2,5 lần, mà bot biết né vẫn thắng 98%.", 18, TEXT, False)]], name="Kết luận")
text(s, 7.05, 6.2, 5.7, .5, [[("Đo 9/12, boss 10 máu, bàn Vừa: biểu đồ 100 ván/cột, kết luận 200 ván", 12, MUTED, False)]], name="Điều kiện đo")

# ================================================================== 9. Demo
s = new_slide("Demo", "DEMO", """Điều khiển: Đức · 3:00

1. Màn chọn chế độ: chọn Không viền thì Cổ điển và Thư giãn bị làm mờ; trộn 4 chế độ rồi chơi. (Đạt nói)
2. Hai người, cố ý đâm đầu nhau, ra màn kết quả. (Đạt nói)
3. Đấu với bot BFS, bấm V xem đường đi. (Doanh nói)
4. Đánh boss: ô báo trước, ăn mồi đạn bắn boss. (Đạt nói)
5. Nếu có 2 máy: LAN qua điểm phát điện thoại. (Phước nói) Không có thì bỏ bước này.
6. Thua, nhập tên sai (ErrorProvider), nhập tên đúng, xem bảng điểm cao. (Doanh nói)

Khi demo lỗi: nói "Phần này nhóm em có quay trong video" và mở đoạn video đã tua sẵn.
Vấn đáp: mở sẵn solution trong Visual Studio. Mỗi người mở nhanh được code của mình (Ctrl+T, F12) và giải thích được luồng một tick.

Mã QR bên trái mở repo GitHub, bên phải mở video demo trên Google Drive.""", 9)
glow(s.shapes.title, rad=14, alpha=40)
body(s, [[("và hỏi đáp", 24, TEXT, False)]])
q = qrcode.QRCode(border=2, box_size=12, error_correction=qrcode.constants.ERROR_CORRECT_M); q.add_data("https://" + REPO); q.make()
p = s.shapes.add_picture(png(q.make_image(fill_color="#060906", back_color="#E6FFE6").convert("RGB")), Inches(.6), Inches(3.85), Inches(1.9), Inches(1.9))
p.name = "Mã QR repo"; p._element.nvPicPr.cNvPr.set("descr", "Mã QR mở repo GitHub của nhóm")
t = text(s, .6, 5.9, 2.3, .7, [[("Mã nguồn", 14, MUTED, False)], [("GitHub", 14, CYAN, True)]], name="Link repo")
t.text_frame.paragraphs[1].runs[0].hyperlink.address = "https://" + REPO
q = qrcode.QRCode(border=2, box_size=12, error_correction=qrcode.constants.ERROR_CORRECT_M); q.add_data(VIDEO); q.make()
p = s.shapes.add_picture(png(q.make_image(fill_color="#060906", back_color="#E6FFE6").convert("RGB")), Inches(3.1), Inches(3.85), Inches(1.9), Inches(1.9))
p.name = "Mã QR video"; p._element.nvPicPr.cNvPr.set("descr", "Mã QR mở video demo của nhóm trên Google Drive")
t = text(s, 3.1, 5.9, 2.3, .7, [[("Video demo", 14, MUTED, False)], [("Google Drive", 14, CYAN, True)]], name="Link video")
t.text_frame.paragraphs[1].runs[0].hyperlink.address = VIDEO
steps = [("Trộn 4 chế độ", "chế độ xung đột tự làm mờ"), ("Hai người đâm đầu nhau", "cả hai cùng chết"), ("Đấu với bot BFS", "phím V vẽ đường đi dự tính"),
         ("Đánh boss", "né ô đỏ, ăn mồi đạn để bắn"), ("Chơi qua LAN", "hai máy cùng một ván"), ("Nhập tên, bảng điểm cao", "báo lỗi ngay khi tên sai")]
for i, (a, d) in enumerate(steps):
    y = 1.3 + i * .9
    n = rect(s, 6.1, y, .62, .62, GREEN, name=f"Bước {i + 1}")
    write(n.text_frame, [[(str(i + 1), 24, BG, True, True)]], PP_ALIGN.CENTER, MSO_ANCHOR.MIDDLE)
    text(s, 7.0, y - .05, 5.7, .75, [[(a, 20, TEXT, True)], [(d, 16, MUTED, False)]], anchor=MSO_ANCHOR.MIDDLE, name=a)

# ------------------------------------------------------------------ thông tin file
cp = prs.core_properties
cp.title = "Game Rắn săn mồi – IT008.R12"; cp.author = "Nhóm IT008.R12"; cp.subject = "Slide thuyết trình đồ án Lập trình trực quan"
cp.language = "vi-VN"; cp.keywords = ""; cp.comments = ""
for sl in prs.slides:
    ids = set()
    for k, e in enumerate(sl._element.iter(qn("p:cNvPr")), 2):  # id không trùng sau khi chép chân trang
        e.set("id", str(k))
    for r in sl._element.iter(qn("a:rPr")):
        r.set("lang", "vi-VN")
prs.save(OUT)
print("Đã tạo", OUT)
