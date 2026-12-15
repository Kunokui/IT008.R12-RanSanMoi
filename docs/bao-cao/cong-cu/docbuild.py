"""Thư viện nhỏ dựng file Word bằng python-docx: tiêu đề, đoạn có **đậm** `code` *nghiêng*, bảng, hình, mục lục."""
import os
import re
from docx import Document
from docx.enum.section import WD_SECTION
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.enum.text import WD_ALIGN_PARAGRAPH, WD_BREAK, WD_LINE_SPACING
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Cm, Pt, RGBColor

FONT = "Times New Roman"
CODE_FONT = "Consolas"


def _set_font(style, name=FONT, size=None, bold=None, italic=None, color=None):
    style.font.name = name
    rpr = style.element.get_or_add_rPr()
    rfonts = rpr.find(qn("w:rFonts"))
    if rfonts is None:
        rfonts = OxmlElement("w:rFonts"); rpr.append(rfonts)
    for a in ("w:ascii", "w:hAnsi", "w:cs", "w:eastAsia"):
        rfonts.set(qn(a), name)
    for a in ("w:asciiTheme", "w:hAnsiTheme", "w:cstheme", "w:eastAsiaTheme"):
        if rfonts.get(qn(a)) is not None:
            del rfonts.attrib[qn(a)]
    if size: style.font.size = Pt(size)
    if bold is not None: style.font.bold = bold
    if italic is not None: style.font.italic = italic
    if color: style.font.color.rgb = RGBColor.from_string(color)


def _shade(cell_or_par, fill):
    el = cell_or_par._tc.get_or_add_tcPr() if hasattr(cell_or_par, "_tc") else cell_or_par._p.get_or_add_pPr()
    shd = OxmlElement("w:shd"); shd.set(qn("w:val"), "clear"); shd.set(qn("w:color"), "auto"); shd.set(qn("w:fill"), fill)
    el.append(shd)


def _field(par, instr, placeholder=""):
    r = par.add_run(); b = OxmlElement("w:fldChar"); b.set(qn("w:fldCharType"), "begin"); r._r.append(b)
    r = par.add_run(); t = OxmlElement("w:instrText"); t.set(qn("xml:space"), "preserve"); t.text = instr; r._r.append(t)
    r = par.add_run(); s = OxmlElement("w:fldChar"); s.set(qn("w:fldCharType"), "separate"); r._r.append(s)
    par.add_run(placeholder)
    r = par.add_run(); e = OxmlElement("w:fldChar"); e.set(qn("w:fldCharType"), "end"); r._r.append(e)


class Report:
    def __init__(self, img_dir):
        self.img_dir = img_dir
        self.doc = d = Document()
        sec = d.sections[0]
        sec.page_width, sec.page_height = Cm(21), Cm(29.7)
        sec.top_margin, sec.bottom_margin = Cm(2), Cm(2)
        sec.left_margin, sec.right_margin = Cm(3), Cm(2)
        st = d.styles
        _set_font(st["Normal"], size=13)
        pf = st["Normal"].paragraph_format
        pf.line_spacing = 1.3; pf.space_after = Pt(6); pf.space_before = Pt(0)
        for name, size, before, after in (("Heading 1", 16, 0, 18), ("Heading 2", 14, 12, 6), ("Heading 3", 13, 10, 4)):
            s = st[name]; _set_font(s, size=size, bold=True, color="000000")
            s.font.italic = name == "Heading 3"
            s.paragraph_format.space_before = Pt(before); s.paragraph_format.space_after = Pt(after)
            s.paragraph_format.keep_with_next = True; s.paragraph_format.line_spacing = 1.2
        st["Heading 1"].paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
        st["Heading 1"].paragraph_format.page_break_before = True
        for name in ("List Bullet", "List Number", "List Bullet 2"):
            _set_font(st[name], size=13); st[name].paragraph_format.space_after = Pt(3)
            st[name].paragraph_format.line_spacing = 1.3
        for name in ("Hinh", "Bang"):
            s = st.add_style(name, 1); s.base_style = st["Normal"]
            _set_font(s, size=12, italic=True, bold=False)
            s.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.CENTER
            s.paragraph_format.space_after = Pt(10 if name == "Hinh" else 4)
            s.paragraph_format.space_before = Pt(2 if name == "Hinh" else 8)
            if name == "Bang": s.paragraph_format.keep_with_next = True
        s = st.add_style("Code", 1); s.base_style = st["Normal"]; _set_font(s, CODE_FONT, size=9.5)
        s.paragraph_format.line_spacing = 1.0; s.paragraph_format.space_after = Pt(0)
        s.paragraph_format.left_indent = Cm(0.3)
        s = st.add_style("CellText", 1); s.base_style = st["Normal"]; _set_font(s, size=11)
        s.paragraph_format.line_spacing = 1.1; s.paragraph_format.space_after = Pt(0)
        # Kiểu chữ mục lục: tạo sẵn kiểu tên "toc 1", "toc 2", "table of figures" để Word dùng khi cập nhật trường TOC
        for name, bold, ind in (("toc 1", True, 0), ("toc 2", False, 0.6), ("table of figures", False, 0)):
            s = st.add_style(name, 1); s.base_style = st["Normal"]; _set_font(s, size=13, bold=bold)
            s.paragraph_format.space_after = Pt(2); s.paragraph_format.line_spacing = 1.15
            s.paragraph_format.left_indent = Cm(ind); s.paragraph_format.first_line_indent = Cm(0)
        self.chapter = 0; self.fig = 0; self.tab = 0

    # ---------- chữ có định dạng
    def runs(self, par, text, size=None, bold=False):
        for part in re.split(r"(\*\*[^*]+\*\*|`[^`]+`|\*[^*]+\*)", text):
            if not part:
                continue
            if part.startswith("**"):
                self.runs(par, part[2:-2], size, bold=True); continue
            elif part.startswith("`"):
                r = par.add_run(part[1:-1]); r.font.name = CODE_FONT
                r._r.get_or_add_rPr().get_or_add_rFonts().set(qn("w:hAnsi"), CODE_FONT)
                r.font.size = Pt((size or 13) - 1.5)
            elif part.startswith("*"):
                r = par.add_run(part[1:-1]); r.italic = True
            else:
                r = par.add_run(part)
            if bold: r.bold = True
            if size and not part.startswith("`"):
                r.font.size = Pt(size)
        return par

    def p(self, text, align="justify", style=None, size=None, before=None, after=None, indent=True):
        par = self.doc.add_paragraph(style=style)
        if align == "justify": par.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        elif align == "center": par.alignment = WD_ALIGN_PARAGRAPH.CENTER
        elif align == "right": par.alignment = WD_ALIGN_PARAGRAPH.RIGHT
        if indent and style is None and align == "justify":
            par.paragraph_format.first_line_indent = Cm(1)
        if before is not None: par.paragraph_format.space_before = Pt(before)
        if after is not None: par.paragraph_format.space_after = Pt(after)
        return self.runs(par, text, size)

    def bullets(self, items, numbered=False, align="justify"):
        for it in items:
            sub = it.startswith("  ")
            style = "List Number" if numbered else ("List Bullet 2" if sub else "List Bullet")
            par = self.doc.add_paragraph(style=style)
            par.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY if align == "justify" else WD_ALIGN_PARAGRAPH.LEFT
            self.runs(par, it.strip())

    # ---------- tiêu đề
    def h1(self, title, numbered=True):
        if numbered:
            self.chapter += 1; self.fig = 0; self.tab = 0
            text = f"CHƯƠNG {self.chapter}. {title.upper()}"
        else:
            text = title.upper()
        return self.doc.add_heading(text, level=1)

    def h2(self, text):
        return self.doc.add_heading(text, level=2)

    def h3(self, text):
        return self.doc.add_heading(text, level=3)

    # ---------- hình, bảng, code
    def figure(self, name, caption, width_cm=15.5):
        self.fig += 1
        path = os.path.join(self.img_dir, name)
        par = self.doc.add_paragraph(); par.alignment = WD_ALIGN_PARAGRAPH.CENTER
        par.paragraph_format.keep_with_next = True; par.paragraph_format.space_after = Pt(2)
        par.paragraph_format.line_spacing = 1.0
        if os.path.exists(path):
            par.add_run().add_picture(path, width=Cm(width_cm))
        else:
            r = par.add_run(f"[CHÈN ẢNH: {name}]"); r.bold = True; r.font.color.rgb = RGBColor(0xC0, 0x39, 0x2B)
        cap = self.doc.add_paragraph(style="Hinh")
        self.runs(cap, f"Hình {self.chapter}.{self.fig}. {caption}")
        return f"Hình {self.chapter}.{self.fig}"

    def next_fig(self):
        return f"Hình {self.chapter}.{self.fig + 1}"

    def next_tab(self):
        return f"Bảng {self.chapter}.{self.tab + 1}"

    def table(self, header, rows, widths, caption=None, size=11, center_cols=()):
        if caption:
            self.tab += 1
            cap = self.doc.add_paragraph(style="Bang")
            self.runs(cap, f"Bảng {self.chapter}.{self.tab}. {caption}")
        t = self.doc.add_table(rows=1 + len(rows), cols=len(header))
        t.style = "Table Grid"; t.alignment = WD_TABLE_ALIGNMENT.CENTER
        t.autofit = False
        for i, row in enumerate([header] + rows):
            for j, val in enumerate(row):
                c = t.cell(i, j); c.width = Cm(widths[j])
                par = c.paragraphs[0]; par.style = self.doc.styles["CellText"]
                if i == 0 or j in center_cols:
                    par.alignment = WD_ALIGN_PARAGRAPH.CENTER
                self.runs(par, f"**{val}**" if i == 0 and val else str(val), size=size)
                if i == 0: _shade(c, "D9E2F3")
        # giữ bảng liền một khối: không tách hàng, mỗi hàng dính với hàng sau
        for i, row in enumerate(t.rows):
            trpr = row._tr.get_or_add_trPr(); cs = OxmlElement("w:cantSplit"); trpr.append(cs)
            if i < len(t.rows) - 1:
                for c in row.cells:
                    for par in c.paragraphs: par.paragraph_format.keep_with_next = True
        # nhắc lại hàng tiêu đề khi bảng sang trang
        trpr = t.rows[0]._tr.get_or_add_trPr(); h = OxmlElement("w:tblHeader"); h.set(qn("w:val"), "true"); trpr.append(h)
        after = self.doc.add_paragraph(); after.paragraph_format.space_after = Pt(4)
        after.paragraph_format.line_spacing = 1.0
        return t

    def code(self, lines):
        for i, ln in enumerate(lines.strip("\n").split("\n")):
            par = self.doc.add_paragraph(style="Code")
            par.add_run(ln if ln else " ")
            _shade(par, "F3F3F3")
            par.paragraph_format.keep_with_next = True   # khối code không bị tách trang
            if i == 0: par.paragraph_format.space_before = Pt(4)
        self.doc.paragraphs[-1].paragraph_format.space_after = Pt(8)
        self.doc.paragraphs[-1].paragraph_format.keep_with_next = False

    def page_break(self):
        self.doc.add_paragraph().add_run().add_break(WD_BREAK.PAGE)

    def toc(self, title, instr):
        par = self.doc.add_paragraph(); par.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r = par.add_run(title); r.bold = True; r.font.size = Pt(16)
        par.paragraph_format.space_after = Pt(12)
        _field(self.doc.add_paragraph(), instr, "Nhấn chuột phải, chọn Update Field để cập nhật.")

    def page_numbers(self, section, start=None, fmt=None):
        footer = section.footer; footer.is_linked_to_previous = False
        par = footer.paragraphs[0]; par.alignment = WD_ALIGN_PARAGRAPH.CENTER
        for r in list(par.runs): r._r.getparent().remove(r._r)
        _field(par, "PAGE", "1")
        sp = section._sectPr
        pg = sp.find(qn("w:pgNumType"))
        if pg is None: pg = OxmlElement("w:pgNumType"); sp.append(pg)
        if start is not None: pg.set(qn("w:start"), str(start))
        if fmt: pg.set(qn("w:fmt"), fmt)

    def new_section(self):
        sec = self.doc.add_section(WD_SECTION.NEW_PAGE)
        return sec

    def save(self, path):
        self.doc.save(path)
