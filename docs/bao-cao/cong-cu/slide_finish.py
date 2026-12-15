"""Mở file .pptx bằng PowerPoint, nhúng font Chakra Petch rồi lưu lại, xuất PDF và ảnh từng slide để soát.

Cách chạy:  python slide_finish.py <vào.pptx> <ra.pptx> <ra.pdf> <thư mục ảnh> <thư mục font>
Font chỉ nạp tạm cho phiên Windows hiện tại (AddFontResource), không cài vào máy.
"""
import ctypes
import os
import sys

import win32com.client

src, dst, pdf, shots, fonts = [os.path.abspath(a) for a in sys.argv[1:6]]
gdi, user = ctypes.windll.gdi32, ctypes.windll.user32
files = [os.path.join(fonts, f) for f in os.listdir(fonts) if f.lower().endswith(".ttf")]
for f in files:
    gdi.AddFontResourceW(f)
user.SendMessageTimeoutW(0xFFFF, 0x1D, 0, 0, 2, 1000, None)     # WM_FONTCHANGE
app = win32com.client.DispatchEx("PowerPoint.Application")
already_open = app.Presentations.Count
try:
    pres = app.Presentations.Open(src, ReadOnly=True, Untitled=False, WithWindow=False)
    pres.SaveAs(dst, 24, -1)                                    # 24 = .pptx, -1 = nhúng font
    pres.SaveCopyAs(pdf, 32)
    os.makedirs(shots, exist_ok=True)
    for i, s in enumerate(pres.Slides, 1):
        s.Export(os.path.join(shots, f"slide-{i}.png"), "PNG", 1600, 900)
    pres.Close()
finally:
    if already_open == 0:
        app.Quit()
    for f in files:
        gdi.RemoveFontResourceW(f)
print("Xong:", dst, os.path.getsize(dst) // 1024, "KB")
