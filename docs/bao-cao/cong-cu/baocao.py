"""Sinh cuốn báo cáo đồ án IT008 – Game Rắn săn mồi (bản nháp từ docs/GHI_CHU_BAO_CAO.md, đối chiếu code tag v1.0)."""
import sys
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.shared import Cm, Pt
from docbuild import Report

IMG, OUT = sys.argv[1], sys.argv[2]
R = Report(IMG)
d = R.doc

# =====================================================================================  BÌA
def center(text, size=13, bold=False, before=0, after=0, italic=False):
    par = d.add_paragraph(); par.alignment = WD_ALIGN_PARAGRAPH.CENTER
    par.paragraph_format.space_before = Pt(before); par.paragraph_format.space_after = Pt(after)
    par.paragraph_format.line_spacing = 1.15
    r = par.add_run(text); r.bold = bold; r.italic = italic; r.font.size = Pt(size)
    return par

center("ĐẠI HỌC QUỐC GIA THÀNH PHỐ HỒ CHÍ MINH", 14, True)
center("TRƯỜNG ĐẠI HỌC CÔNG NGHỆ THÔNG TIN", 14, True, after=2)
center("———————— ✦ ————————", 12, after=60)
center("BÁO CÁO ĐỒ ÁN CUỐI KỲ", 20, True, after=10)
center("MÔN: LẬP TRÌNH TRỰC QUAN", 15, True)
center("Lớp: IT008.R12", 14, after=40)
center("ĐỀ TÀI", 15, True, after=4)
center("GAME RẮN SĂN MỒI", 26, True, after=4)
center("nhiều chế độ chơi trộn được, nhiều người chơi, AI, chơi qua LAN và đánh boss", 13, italic=True, after=50)
par = d.add_paragraph(); par.paragraph_format.left_indent = Cm(3.5); par.paragraph_format.space_after = Pt(10)
r = par.add_run("Giảng viên hướng dẫn: "); r.bold = True; par.add_run("Nguyễn Tấn Toàn")
par = d.add_paragraph(); par.paragraph_format.left_indent = Cm(3.5); par.paragraph_format.space_after = Pt(4)
r = par.add_run("Sinh viên thực hiện:"); r.bold = True
t = d.add_table(rows=4, cols=2); t.alignment = 1
for i, (mssv, name) in enumerate([("25520276", "Nguyễn Hoàng Đạt (nhóm trưởng)"), ("25521464", "Trần Công Phước"),
                                  ("25520330", "Huỳnh Phúc Đức"), ("25520313", "Hồ Huy Doanh")]):
    t.cell(i, 0).text = mssv; t.cell(i, 1).text = name
    t.cell(i, 0).width = Cm(3.5); t.cell(i, 1).width = Cm(8)
center("Thành phố Hồ Chí Minh, tháng 12 năm 2026", 13, italic=True, before=80)

# =====================================================================================  PHẦN ĐẦU
sec = R.new_section(); R.page_numbers(sec, start=1, fmt="lowerRoman")

def front_title(text):
    par = d.add_paragraph(); par.alignment = WD_ALIGN_PARAGRAPH.CENTER
    par.paragraph_format.space_after = Pt(14)
    r = par.add_run(text); r.bold = True; r.font.size = Pt(16)

front_title("NHẬN XÉT CỦA GIẢNG VIÊN")
for _ in range(24):
    par = d.add_paragraph("." * 150); par.paragraph_format.space_after = Pt(4)
    par.runs[0].font.size = Pt(10)

R.page_break(); R.toc("MỤC LỤC", 'TOC \\o "1-2" \\h \\z \\u')
R.page_break(); R.toc("DANH MỤC HÌNH", 'TOC \\h \\z \\t "Hinh,1"')
R.page_break(); R.toc("DANH MỤC BẢNG", 'TOC \\h \\z \\t "Bang,1"')

R.page_break(); front_title("DANH MỤC TỪ VIẾT TẮT VÀ THUẬT NGỮ")
R.table(["Từ", "Ý nghĩa"], [
    ["Tick", "Một bước của vòng lặp game: mọi rắn cùng đi một ô, sau đó bàn chơi được vẽ lại"],
    ["Rule (luật)", "Một chế độ chơi, là một lớp cài interface `IGameRule`"],
    ["Bot", "Rắn do máy điều khiển (AI)"],
    ["BFS", "Breadth-First Search, tìm kiếm theo chiều rộng"],
    ["Chu trình Hamilton", "Đường đi khép kín qua mọi ô của bàn chơi đúng một lần"],
    ["Snapshot", "Ảnh chụp toàn bộ trạng thái ván chơi tại một tick, dùng để gửi qua mạng"],
    ["LAN", "Local Area Network, mạng cục bộ"],
    ["TCP", "Transmission Control Protocol, giao thức truyền tin cậy"],
    ["JSON", "JavaScript Object Notation, định dạng văn bản để lưu và gửi dữ liệu"],
    ["GDI+", "Thư viện vẽ 2D của Windows dùng trong WinForms (`System.Drawing`)"],
    ["MCI", "Media Control Interface, giao diện phát âm thanh có sẵn trong Windows"],
    ["P/Invoke", "Platform Invoke, cách gọi hàm của Windows (DLL) từ C#"],
    ["HUD", "Thanh thông tin trên màn chơi: điểm, hiệu ứng, máu boss, độ trễ mạng"],
    ["PR", "Pull Request, yêu cầu gộp nhánh trên GitHub, kèm review"],
], [4, 12])

# =====================================================================================  NỘI DUNG
sec = R.new_section(); R.page_numbers(sec, start=1, fmt="decimal")

# ------------------------------------------------------------------ CHƯƠNG 1
R.h1("Giới thiệu")
R.h2("1.1. Đề tài")
R.p("Rắn săn mồi (Snake) là trò chơi quen thuộc: người chơi điều khiển một con rắn đi trên bàn lưới, ăn mồi để "
    "dài ra, đụng tường hoặc thân mình thì thua. Vì luật chơi đơn giản và ai cũng biết, nhóm không dừng ở phiên "
    "bản cơ bản mà dùng đề tài này để giải những bài toán thật sự có nội dung kỹ thuật: nhiều rắn di chuyển cùng "
    "lúc, nhiều chế độ chơi trộn được với nhau, mồi có hiệu ứng theo thời gian, rắn do máy điều khiển, chơi qua "
    "mạng LAN và một trận đánh boss.")
R.p("Sản phẩm được viết bằng **C# WinForms trên .NET 10** theo yêu cầu của môn học, chỉ dùng các thành phần có sẵn "
    "của .NET và Windows; thư viện ngoài duy nhất là xUnit, dùng cho kiểm thử.")
R.h2("1.2. Mục tiêu")
R.p("Thầy chấp nhận hai kiểu đồ án: ít chức năng nhưng thật xuất sắc, hoặc nhiều chức năng mà chức năng nào cũng "
    "hoàn thiện và liên kết tốt với nhau. Nhóm chọn **kiểu thứ hai**, đồng thời chọn một chức năng làm điểm nhấn "
    "thuật toán là **AI ba mức** (BFS và chu trình Hamilton). Cụ thể, nhóm đặt các mục tiêu:")
R.bullets([
    "**Liên kết:** mọi chức năng có trong lõi game đều chọn được trên giao diện, thấy được khi chơi và kết hợp được "
    "với nhau (trộn chế độ + mồi đặc biệt + nhiều người + AI + LAN + boss).",
    "**Kiến trúc mở rộng được:** thêm một chế độ chơi, một loại mồi hay một kiểu bot là thêm một lớp mới, không sửa "
    "lõi game.",
    "**Đúng và kiểm chứng được:** phần lõi không phụ thuộc giao diện nên kiểm thử tự động được; phần ngẫu nhiên "
    "lặp lại được nhờ seed cố định.",
    "**Bám kiến thức môn học:** dùng tối đa kiến thức trong 8 chương bài giảng; chỗ nào dùng kiến thức ngoài thì ghi "
    "rõ (Chương 8).",
])
R.h2("1.3. Kết quả tổng quát")
R.table(["Hạng mục", "Kết quả (bản nộp, tag v1.0)"], [
    ["Chế độ chơi", "7 chế độ, trộn được với nhau, màn chọn tự làm mờ chế độ xung đột"],
    ["Mồi", "Mồi thường và 5 mồi đặc biệt (Vàng, Tia chớp, Băng, Khiên, Bóng ma); mồi độc, cổng, mồi đạn theo chế độ"],
    ["Người chơi", "1–2 người chung máy (mũi tên, WASD), đấu với 1–3 bot, xem máy chơi, chơi qua LAN 2 máy"],
    ["AI", "3 mức: Greedy, BFS, chu trình Hamilton; vẽ được đường đi dự tính lên bàn (phím V)"],
    ["Boss", "Chế độ đánh boss có đòn báo trước, mồi đạn, thanh máu, nổi giận dưới nửa máu, chơi chung"],
    ["Giao diện", "Phong cách retro neon tự vẽ bằng GDI+, toàn màn hình F11, tiếng hiệu ứng và nhạc nền"],
    ["Mã nguồn", "86 file C#, khoảng 13.000 dòng (không tính test)"],
    ["Kiểm thử", "396 hàm test xUnit, 536 ca chạy (535 qua, 1 ca lấy số liệu được bỏ qua)"],
    ["Làm nhóm", "308 commit, 44 Pull Request đã gộp, mỗi PR có review"],
], [3.5, 12.5], caption="Tóm tắt kết quả đồ án")

R.h2("1.4. Thành viên và phân công")
R.p("Nhóm chia việc theo **tầng của kiến trúc** (Chương 3) để mỗi người làm chủ một phần code và ít sửa chung file "
    "với nhau. Interface giữa các phần được chốt trước khi chia việc, nhờ vậy bốn người làm song song được.")
R.table(["MSSV", "Họ tên", "Phụ trách"], [
    ["25520276", "Nguyễn Hoàng Đạt (nhóm trưởng)", "Lõi game: `GameEngine`, `Snake`, va chạm, 7 chế độ (`IGameRule`), khung boss, "
     "AI Hamilton, snapshot, giao diện retro, nhạc nền, phần lớn unit test, review và gộp PR; soạn slide thuyết trình"],
    ["25521464", "Trần Công Phước", "Sinh mồi, `GameSettings`, mồi đặc biệt và hiệu ứng (`IFoodEffect`, `TimedEffect`), "
     "chơi qua LAN (kết nối TCP, phiên, bộ đệm, sảnh), các đòn tấn công của boss; soạn slide thuyết trình"],
    ["25520330", "Huỳnh Phúc Đức", "`GameForm` (vòng lặp game, phím), `BoardControl` (vẽ GDI+), HUD, màn chọn chế độ, "
     "vẽ boss, màn kết quả nhiều người, âm thanh hiệu ứng; quay video demo; soạn file báo cáo"],
    ["25520313", "Hồ Huy Doanh", "Menu chính, màn thua và lưu điểm, bảng điểm cao, AI Greedy và BFS, đấu với máy, "
     "chế độ xem máy chơi; soạn file báo cáo"],
], [2.3, 4.2, 9.5], caption="Phân công thành viên")
R.h2("1.5. Quy trình làm việc nhóm")
R.bullets([
    "**Mã nguồn trên GitHub** (repo `Kunokui/IT008.R12-RanSanMoi`). Mỗi việc làm trên một nhánh riêng, xong thì mở "
    "Pull Request; nhóm trưởng review, build, chạy test và mở bản game của PR đó trước khi gộp vào `main`.",
    "**Issue theo tuần:** mỗi tuần một issue cho mỗi người, ghi rõ việc, nhánh gợi ý và hạn (cuối tuần).",
    "**Một người một file giao diện:** mỗi Form chỉ do một người sửa file `.Designer.cs` để tránh xung đột khi gộp.",
    "**Kiểm thử là điều kiện gộp:** PR làm hỏng test thì không gộp; tính năng mới của lõi đi kèm test.",
    "**Mốc thời gian:** bắt đầu 26/10/2026; ngừng thêm tính năng và gắn tag `v1.0` ngày 13/12/2026; từ đó chỉ sửa "
    "lỗi, quay video, viết báo cáo; nộp và báo cáo ngày 25/12/2026.",
])

# ------------------------------------------------------------------ CHƯƠNG 2
R.h1("Phân tích bài toán")
R.h2("2.1. Luật chơi cơ bản")
R.p("Bàn chơi là lưới ô vuông, có ba cỡ: Nhỏ 15 × 10, Vừa 26 × 17 và Lớn 35 × 24 ô. Mỗi rắn là một dãy ô liên "
    "tiếp, ô đầu tiên là đầu. Sau mỗi khoảng thời gian (một **tick**), mọi rắn cùng đi thêm một ô theo hướng hiện "
    "tại; người chơi đổi hướng bằng phím, không được quay ngược 180°. Ăn mồi thì rắn dài thêm và được điểm; cứ 5 mồi "
    "thì game nhanh thêm 10 ms một tick (ba mức tốc độ ban đầu 200, 150, 100 ms, nhanh nhất 50 ms). Rắn chết khi "
    "đâm tường, đâm thân mình hoặc thân rắn khác, hay đâm đầu vào rắn khác.")
R.h2("2.2. Các chức năng")
R.h3("2.2.1. Bảy chế độ chơi")
R.table(["Chế độ", "Luật", "Xung đột với"], [
    ["Cổ điển", "Đụng tường hoặc thân là thua", "Không viền, Thư giãn"],
    ["Không viền", "Đi ra khỏi cạnh thì xuất hiện ở cạnh đối diện", "Cổ điển, Thư giãn"],
    ["Thư giãn", "Không thể thua (xuyên cạnh, xuyên thân), dùng để luyện tập", "Cổ điển, Không viền, Mồi độc, Đánh boss"],
    ["Cổng dịch chuyển", "Ăn một đầu cổng thì hiện ra ở đầu kia", "—"],
    ["Mọc tường", "Mỗi lần ăn mồi, một ô tường mới xuất hiện (không mọc sát đầu rắn)", "—"],
    ["Mồi độc", "Mỗi lần ăn có thêm mồi độc, ăn phải là thua", "Thư giãn"],
    ["Đánh boss", "Boss 2 × 2 đi quanh bàn và ra đòn; ăn mồi đạn để bắn boss", "Thư giãn"],
], [3.3, 8.7, 4], caption="Bảy chế độ chơi và các cặp xung đột")
R.p("Người chơi được bật nhiều chế độ cùng lúc, ví dụ *Không viền + Mọc tường + Mồi độc + Cổng*. Chỉ những cặp mâu "
    "thuẫn về luật mới bị cấm (ví dụ Cổ điển và Không viền cùng quy định chuyện đi ra mép bàn); màn chọn chế độ tự "
    "làm mờ các chế độ không bật được.")
R.h3("2.2.2. Mồi đặc biệt")
R.table(["Mồi", "Tác dụng", "Thời hạn"], [
    ["Vàng", "+5 điểm; không ai ăn thì tự biến mất", "Mồi tồn tại 5 giây"],
    ["Tia chớp", "Ván nhanh hơn (mỗi tick còn 0,6 lần) và điểm nhân đôi", "5 giây"],
    ["Băng", "Một người: ván chậm lại 1,5 lần. Nhiều người: đóng băng các đối thủ", "5 giây / 2 giây"],
    ["Khiên", "Đỡ một lần va chạm (rắn đứng yên thay vì chết), sau đó bất tử 2 giây", "Tới khi dùng"],
    ["Bóng ma", "Đi xuyên thân mình, thân rắn khác và tường trong bàn", "5 giây"],
], [2.5, 10, 3.5], caption="Năm loại mồi đặc biệt")
R.h3("2.2.3. Các chức năng khác")
R.bullets([
    "**Nhiều người chơi:** hai người chung bàn phím (mũi tên và WASD), thêm 1–3 bot; chế độ **Xem máy chơi** chỉ có bot.",
    "**AI ba mức:** Dễ (tham lam), Trung bình (BFS), Khó (chu trình Hamilton); phím V vẽ đường đi dự tính của bot.",
    "**Chơi qua LAN:** một máy tạo phòng, máy kia nhập IP để vào; chủ phòng chọn chế độ, hai máy chơi chung một ván.",
    "**Đánh boss:** đòn báo trước, mồi đạn, thanh máu, boss nổi giận khi dưới nửa máu; nhiều người thì chơi chung.",
    "**Điểm cao:** nhập tên sau khi thua (có kiểm tra tên hợp lệ), lưu 10 điểm cao nhất vào file JSON.",
    "**Giao diện và âm thanh:** giao diện retro tự vẽ, toàn màn hình (F11), tiếng hiệu ứng và nhạc nền theo từng "
    "màn, tắt/bật bằng phím M.",
])
R.h2("2.3. Các thách thức kỹ thuật")
R.p("Khi phân tích các chức năng trên, nhóm thấy bảy bài toán cần giải thật sự, không chỉ là viết thêm giao diện. "
    "Mỗi bài được trình bày ở Chương 4 theo cùng một khuôn: **vấn đề → cách làm ngây thơ sai ở đâu → giải pháp của "
    "nhóm → bằng chứng (test)**.")
R.table(["#", "Bài toán", "Khó ở đâu"], [
    ["1", "Va chạm khi nhiều rắn đi cùng lúc", "Kết quả không được phụ thuộc thứ tự xét rắn; các ca đổi chỗ đầu, vào ô đuôi"],
    ["2", "Trộn nhiều chế độ chơi", "Mỗi chế độ đổi luật ở một chỗ khác nhau; tránh `if` rải khắp lõi game"],
    ["3", "Sinh mồi, tường ngẫu nhiên", "Không đè lên vật khác, không treo khi bàn gần kín, test phải lặp lại được"],
    ["4", "Hiệu ứng có thời hạn", "Nhiều hiệu ứng chồng nhau, đúng thời gian thật khi tốc độ ván thay đổi, tạm dừng"],
    ["5", "AI ba mức", "Bot phải ăn được mồi mà không tự nhốt mình; mức khó lấp kín được bàn"],
    ["6", "Chơi qua LAN", "Hai máy luôn thấy cùng một ván; mạng chậm, chập chờn, mất kết nối"],
    ["7", "Boss", "Thêm chế độ khó mà không sửa lõi, đòn luôn né được; chỉnh độ khó có căn cứ"],
], [0.8, 5, 10.2], caption="Bảy bài toán kỹ thuật chính", center_cols=(0,))

# ------------------------------------------------------------------ CHƯƠNG 3
R.h1("Cấu trúc hệ thống")
R.h2("3.1. Kiến trúc phân tầng")
R.p(f"Hệ thống gồm bốn phần: **Core** (lõi game), **AI**, **Network** và **UI** ({R.next_fig()}). Mũi tên chỉ hướng "
    "phụ thuộc: tầng trên biết tầng dưới, **tầng dưới không biết tầng trên**. Core không tham chiếu WinForms; AI và "
    "Network chỉ dùng Core; UI ghép tất cả lại.")
R.figure("h-kien-truc.png", "Kiến trúc phân tầng của hệ thống", 16)
R.bullets([
    "**Core không biết giao diện tồn tại.** Giao diện gọi xuống (`Tick()` mỗi lần Timer chạy), Core báo ngược lên "
    "bằng **event** (`ScoreChanged`, `FoodEaten`, `SnakeDied`, `GameOver`, theo mẫu `EventHandler<TEventArgs>` của "
    "chương 2). Nhờ vậy Core chạy được không cần cửa sổ: test tự động, bot chạy mô phỏng hàng trăm ván, máy chủ LAN "
    "đều dùng lại đúng một `GameEngine`.",
    "**`GameSettings` là thứ duy nhất đi từ màn chọn xuống engine:** cỡ bàn, tốc độ, số mồi, danh sách người chơi, "
    "danh sách chế độ.",
    "**Liên kết không cần sửa engine:** bot là một `IController` (giống bàn phím), nên chơi được ở mọi chế độ. Rắn của "
    "máy khách LAN cũng chỉ là một `IController` khác (`NetworkController`); máy khách vẽ bằng đúng `BoardControl`.",
])
R.h2("3.2. Các điểm mở rộng")
R.p("Kiến trúc có sáu điểm mở rộng. Mỗi chức năng mới là **một lớp mới cài một interface**, không sửa engine "
    "(nguyên lý đóng/mở).")
R.table(["Điểm mở rộng", "Ý nghĩa", "Các lớp cài"], [
    ["`IGameRule`", "Một chế độ chơi, cắm vào 7 điểm móc của tick", "7 chế độ, kể cả `BossRule`"],
    ["`IController`", "Ai điều khiển rắn", "`KeyboardController`, `AiController`, `NetworkController`"],
    ["`IBotStrategy`", "Cách bot chọn hướng (mẫu Strategy)", "`GreedyBot`, `BfsBot`, `HamiltonBot`"],
    ["`IFoodEffect`", "Tác dụng khi ăn mồi đặc biệt", "`GrantEffect`, `IceFoodEffect`"],
    ["`TimedEffect` (lớp trừu tượng)", "Hiệu ứng có thời hạn gắn trên rắn", "Tia chớp, Băng, Khiên, Bóng ma, Bất tử"],
    ["`IBossAttack`", "Một đòn của boss: chỉ chọn ô sẽ bị đánh", "Rơi đá, Quét hàng"],
], [3.8, 6, 6.2], caption="Sáu điểm mở rộng của kiến trúc")
R.h2("3.3. Sơ đồ lớp chính")
R.p(f"{R.next_fig()} chỉ vẽ các lớp và quan hệ cần để hiểu engine. `GameEngine` giữ 1–4 rắn, danh sách mồi, tường "
    "và danh sách rule. Mỗi rắn có một `IController` quyết định hướng đi và danh sách hiệu ứng đang có.")
R.figure("h-so-do-lop.png", "Sơ đồ lớp chính", 16)
R.p("Interface `IGameRule` dùng **cài đặt mặc định trong interface** (tính năng của C# 8 trở lên): mỗi điểm móc đã có "
    "thân rỗng hoặc trả giá trị mặc định, nên một rule chỉ viết đúng những hàm nó cần. Khi thêm điểm móc mới "
    "(`IsObstacle` cho boss ngày 4/12, `IsCooperative` ngày 9/12, `WrapEdge` ngày 13/12), các rule cũ không phải sửa.")
R.code("""public interface IGameRule
{
    string Ten { get; }
    void OnStart(GameEngine game) { }
    void OnTick(GameEngine game) { }
    void OnFoodEaten(GameEngine game, Snake snake, Food food) { }
    bool IsObstacle(GameEngine game, Point point) => false;
    bool IsCooperative => false;
    Point? WrapEdge(GameEngine game, Point outside) => null;
    bool OnCollision(GameEngine game, Snake snake, Collision collision) => false;
}""")
R.h2("3.4. Luồng một tick")
R.p(f"Toàn bộ luật chơi nằm trong hàm `GameEngine.Tick()`, chạy theo thứ tự cố định ở {R.next_fig()}. Đây là luồng "
    "mà cả bốn thành viên đều phải giải thích được.")
R.figure("h-luong-tick.png", "Luồng xử lý một tick", 16)
R.bullets([
    "**Bước 1:** hỏi `IController` của từng rắn hướng mới (bỏ lệnh quay đầu 180°), tính ô đầu kế tiếp `NextHead`.",
    "**Bước 2:** đầu ra ngoài bàn thì hỏi `WrapEdge` (Không viền, Thư giãn đưa sang mép đối diện), không ai nhận "
    "thì đó là va chạm tường. **2b–2c:** đâm tường trong bàn, đâm vào ô do rule chặn (boss).",
    "**Bước 3:** xác định rắn nào sắp ăn mồi; rắn ăn mồi thì đuôi đứng yên ở tick này.",
    "**Bước 4:** **tìm hết** va chạm thân và đầu của mọi rắn **rồi mới xử lý** (bài toán 1).",
    "**Bước 5–6:** rắn còn sống di chuyển, ăn mồi, gắn hiệu ứng, gọi `OnFoodEaten` của các rule.",
    "**Bước 7:** giảm thời hạn hiệu ứng, bù mồi, gọi `OnTick` của các rule, kiểm tra hết ván và phát event.",
    "Sau đó `GameForm` gọi `Invalidate()`, `BoardControl` vẽ lại trong `OnPaint`.",
])
R.h2("3.5. Tổ chức thư mục")
R.table(["Thư mục", "Nội dung", "Người"], [
    ["`Core/`", "`GameEngine`, `Snake`, `Point`, `Grid`, va chạm, `GameSnapshot`", "Đạt"],
    ["`Core/Modes/`", "`IGameRule`, 7 chế độ, `ModeCatalog` (thứ tự, xung đột)", "Đạt"],
    ["`Core/Foods/`", "`FoodSpawner`, `GameSettings`, mồi đặc biệt, hiệu ứng", "Phước"],
    ["`Core/Bosses/`", "`Boss`, `BossRule`, `Bullet`, `IBossAttack`, các đòn", "Đạt (khung), Phước (đòn)"],
    ["`AI/`", "`AiController`, `GreedyBot`, `BfsBot`, `HamiltonBot`", "Doanh, Đạt"],
    ["`Network/`", "Kết nối TCP, phiên máy chủ/máy khách, bộ đệm snapshot", "Phước"],
    ["`UI/`", "Các form, `BoardControl`, giao diện retro (`Retro*`), âm thanh, nhạc", "Đức, Doanh, Phước, Đạt"],
    ["`SnakeGame.Tests/`", "44 file test xUnit", "Mỗi người test phần mình"],
], [3.6, 8.9, 3.5], caption="Thư mục mã nguồn và người phụ trách")

# ------------------------------------------------------------------ CHƯƠNG 4
R.h1("Giải pháp và thuật toán")
R.p("Chương này trình bày bảy bài toán ở mục 2.3. Năm bài đầu là phần chính; bài 6 (LAN) và bài 7 (boss) là hai "
    "bài phụ, chủ yếu để chứng minh kiến trúc mở rộng được mà không sửa lõi.")

# Bài 1
R.h2("4.1. Bài 1 – Va chạm khi nhiều rắn di chuyển cùng lúc")
R.p("**Vấn đề.** Mỗi tick tất cả rắn cùng bước một ô. Phải quyết định ai chết cho đúng, kể cả khi hai rắn lao vào "
    "nhau.", indent=False)
R.p("**Cách ngây thơ.** Duyệt từng rắn, cho nó đi rồi kiểm tra ngay. Kết quả khi đó **phụ thuộc thứ tự** rắn trong "
    "danh sách: rắn A đi trước thấy vị trí mới của B, còn B lại thấy vị trí cũ của A. Ngoài ra nhiều bản Snake báo "
    "thua oan khi đầu đi vào ô đuôi, trong khi đuôi cũng dời đi đúng lúc đó.", indent=False)
R.p("**Giải pháp: hai pha.** Pha 1 tính `NextHead` của mọi rắn. Pha 2 **tìm hết va chạm** của mọi rắn, so với "
    "\"thân sau khi di chuyển\" của tất cả, **rồi mới xử lý**. Vì không rắn nào bị xử lý trước khi xét xong, thứ tự "
    "trong danh sách không còn ảnh hưởng.", indent=False)
R.code("""var collisions = new List<(Snake Snake, Collision Collision)>();
foreach (var snake in moving)
{
    var collision = FindBodyCollision(snake, obstacles, KeepsTail);
    if (collision is not null) collisions.Add((snake, collision));
}
// tìm xong hết rồi mới xử lý
foreach (var (snake, collision) in collisions)
    HandleCollision(snake, collision);""")
R.p(f"Hàm `BodyAfterMoveContains` tính thân sau khi đi: rắn không ăn mồi thì **bỏ đốt đuôi** vì đuôi sẽ dời đi. "
    f"{R.next_fig()} minh hoạ ba ca khó; {R.next_tab()} liệt kê đầy đủ các ca.")
R.figure("h-va-cham.png", "Ba ca va chạm đặc biệt", 16)
R.table(["Ca", "Kết quả", "Lý do"], [
    ["Đầu đi vào ô đuôi cũ, tick đó không ăn", "Sống", "Đuôi dời đi cùng tick nên thân sau khi đi không còn ô đó"],
    ["Như trên nhưng rắn đang mọc dài", "Chết", "Đuôi đứng yên (`keepsTail`)"],
    ["Hai đầu vào cùng một ô", "Cả hai chết", "So `NextHead` của hai rắn với nhau"],
    ["Hai rắn đổi chỗ đầu cho nhau", "Cả hai chết", "Chỉ so ô đích sẽ bỏ sót vì hai đầu \"đi xuyên qua nhau\"; kiểm tra "
     "thêm `A.Next == B.Head && B.Next == A.Head`"],
    ["Hai rắn lao vào cùng một mồi", "Cả hai chết, mồi còn", "Bước ăn mồi bỏ qua rắn đã chết"],
    ["Rắn bị đóng băng / khiên vừa đỡ đòn", "Đứng yên, vẫn là chướng ngại", "`NextHead = Head`; đâm vào đầu rắn đứng "
     "yên tính là đâm thân"],
], [5, 3.2, 7.8], caption="Các ca va chạm và kết quả")
R.p("**Độ phức tạp.** Với k rắn dài n ô, mỗi tick tốn O(k²·n); bàn lớn nhất 840 ô nên luôn dưới 1 ms. "
    "**Bằng chứng:** `GameEngineTests`, `MultiSnakeTests` dựng đúng từng ca trên bằng `ScriptedController` (bộ điều "
    "khiển trả lần lượt các hướng cho sẵn).", indent=False)

# Bài 2
R.h2("4.2. Bài 2 – Nhiều chế độ chơi trộn được với nhau")
R.p("**Vấn đề.** Bảy chế độ, mỗi chế độ đổi luật ở một chỗ khác nhau (va chạm tường, ăn mồi, mỗi tick…), và người "
    "chơi được bật nhiều chế độ cùng lúc.", indent=False)
R.p("**Cách ngây thơ.** Viết `if (mode == ...)` rải khắp engine. Trộn n chế độ thì số tổ hợp `if` bùng nổ; thêm chế "
    "độ phải sửa engine; bốn người cùng sửa một file.", indent=False)
R.p("**Giải pháp.**", indent=False)
R.bullets([
    "Mỗi chế độ là một lớp cài `IGameRule` với 7 điểm móc (mục 3.3). Trộn chế độ đơn giản là **nhiều rule trong một "
    "danh sách**.",
    "Va chạm được xử lý theo mẫu **chuỗi trách nhiệm** (Chain of Responsibility): engine hỏi lần lượt hiệu ứng của rắn "
    "(Khiên, Bóng ma…) rồi đến các rule; ai trả `true` là đã xử lý; không ai nhận thì rắn chết.",
    "`ModeCatalog` cố định **thứ tự gọi rule** và giữ **bảng cặp xung đột**. Màn chọn chế độ gọi `GetBlocked` để làm "
    "mờ các chế độ không bật được.",
    "Chế độ Không viền dùng phép chia lấy dư dương `((v % n) + n) % n`, vì trong C# `-1 % 25 = -1`.",
])
R.figure("h-chuoi-trach-nhiem.png", "Va chạm xử lý theo chuỗi trách nhiệm", 16)
R.p("**Kết quả.** Thêm một chế độ là thêm 1 lớp và 1 dòng khai báo trong `ModeCatalog`, không sửa engine. Chế độ "
    "Đánh boss (thêm sau cùng) chứng minh điều này: cả trận đánh boss nằm trong một `IGameRule`. "
    "**Bằng chứng:** `ModeCatalogTests`, `Week4RulesTests`, `WrapEdgeTests` và bộ ghép thử **52 cách trộn chế độ** "
    "(mục 6.2).", indent=False)

# Bài 3
R.h2("4.3. Bài 3 – Sinh mồi và tường ngẫu nhiên nhưng đúng và kiểm thử được")
R.p("**Vấn đề.** Mồi và tường không được đè lên rắn, tường hay mồi khác; tường mới không được mọc ngay trước mũi "
    "rắn; và test phải lặp lại được dù có ngẫu nhiên.", indent=False)
R.p("**Cách ngây thơ.** Random một ô, trúng chỗ có vật thì random lại. Bàn gần kín thì thử rất lâu, kín hẳn thì "
    "**treo game**.", indent=False)
R.p("**Giải pháp.**", indent=False)
R.bullets([
    "Gom các ô bị chiếm vào `HashSet<Point>`, duyệt bàn lấy **danh sách ô trống**, rồi chọn ngẫu nhiên một chỉ số. "
    "Độ phức tạp O(W·H), luôn kết thúc; bàn kín thì không sinh.",
    "Tham số `Func<Point, bool> isBlocked` cho rule thêm điều kiện: Mọc tường và Mồi độc chặn các ô trong **vùng an "
    "toàn bán kính 2** quanh đầu rắn (khoảng cách Chebyshev, tính cả đường chéo); boss chặn các ô nó đang đứng.",
    "Engine nhận `Random` qua constructor. Test truyền `new Random(seed)`: cùng seed thì mồi và tường xuất hiện đúng "
    "cùng chỗ. Không bật mồi đặc biệt thì không rút thêm số ngẫu nhiên, nên ván cũ vẫn lặp lại y hệt.",
    "`Point` là `readonly record struct`: so sánh theo giá trị, dùng được làm khoá trong `HashSet`.",
])
R.code("""public static Food? Spawn(GameEngine game, Func<Point, bool>? isBlocked = null)
{
    var cells = GetEmptyCells(game, isBlocked);  // ô trống, trừ ô rule chặn
    if (cells.Count == 0) return null;           // bàn kín: không sinh, không treo
    var position = cells[game.Random.Next(cells.Count)];
    ...
}""")
R.p("**Bằng chứng:** test bàn gần kín chỉ sinh vào ô còn lại, bàn kín không treo, cùng seed cùng vị trí, tường "
    "không mọc sát đầu rắn.", indent=False)

# Bài 4
R.h2("4.4. Bài 4 – Hiệu ứng có thời hạn và tốc độ game")
R.p("**Vấn đề.** Năm loại mồi đặc biệt (Bảng 2.2), mỗi loại đổi luật theo một kiểu, có thời hạn, chồng lên nhau "
    "được, trong khi cả ván chỉ có **một Timer**.", indent=False)
R.p("**Cách ngây thơ.** Dùng đồng hồ thật (`DateTime`, `Stopwatch`) để đếm 5 giây, và rải `if (snake.HasShield)`, "
    "`if (snake.IsGhost)`… trong engine. Cách này sai khi tạm dừng (hiệu ứng vẫn trôi), khi chơi LAN (hai máy lệch "
    "đồng hồ), không test được, và mỗi mồi mới lại phải sửa engine.", indent=False)
R.p("**Giải pháp.**", indent=False)
R.bullets([
    "Thời hạn tính bằng **số tick**. Mỗi tick engine trừ `RemainingTicks` của mọi hiệu ứng, về 0 thì gỡ. Tạm dừng thì "
    "tick không chạy nên hiệu ứng tự dừng theo; chơi LAN chỉ cần gửi số tick còn lại.",
    "Lớp trừu tượng `TimedEffect` khai báo các \"núm\" mà engine đọc: `SpeedMultiplier`, `ScoreMultiplier`, "
    "`Freezes`, `OnCollision`. Mỗi hiệu ứng chỉ `override` núm của mình (**đa hình**); engine không biết có bao nhiêu "
    "loại hiệu ứng.",
    "Engine **nhân dồn** hệ số tốc độ của mọi rắn còn sống vào `Interval` chung, không dưới 20 ms. Tia chớp và Băng "
    "làm tick ngắn hoặc dài ra, nên số tick được tính lại để **thời gian thật** vẫn đúng 5 giây.",
    "Ăn lại cùng loại khi đang có hiệu ứng thì làm mới thời hạn (lấy cái dài hơn), không cộng dồn hai bản.",
    "Khiên và Bóng ma đỡ va chạm qua **cùng chuỗi trách nhiệm** với rule (bài 2). Khiên đặt `NextHead = Head` (đứng "
    "yên một tick) rồi tự vỡ và gắn hiệu ứng Bất tử 2 giây; Bóng ma nhận luôn va chạm nên đầu đi xuyên. Nhờ vậy khiên "
    "đỡ được cả tường của chế độ Mọc tường và đòn của boss mà không cần code riêng.",
    "Tác dụng **khi ăn** (`IFoodEffect`) tách khỏi hiệu ứng **đang có trên rắn** (`TimedEffect`). Tia chớp, Khiên, "
    "Bóng ma dùng chung `GrantEffect` (nhận một `Func<TimedEffect>` để tạo hiệu ứng mới); Băng cần lớp riêng vì một "
    "người và nhiều người có tác dụng khác nhau.",
    "Mỗi lúc **tối đa một mồi đặc biệt** trên bàn, để người chơi không bị rối.",
])
R.p("**Bằng chứng:** `TimedEffectTests`, `GoldFoodTests`, `LightningFoodTests`, `IceFoodTests`, `ShieldFoodTests`, "
    "`GhostFoodTests`, `SpecialFoodLimitTests`; bộ ghép thử chạy mọi chế độ với tỉ lệ mồi đặc biệt 50% không lỗi.",
    indent=False)

# Bài 5
R.h2("4.5. Bài 5 – AI rắn ba mức")
R.p("Đây là chức năng nhóm chọn làm điểm nhấn thuật toán. Ba bot cài `IBotStrategy`, gắn vào rắn qua "
    "`AiController : IController` (mẫu Strategy), nên engine không biết rắn do người hay máy điều khiển. **Mỗi mức "
    "sửa điểm yếu của mức trước.**")
R.h3("4.5.1. Mức Dễ – GreedyBot (tham lam)")
R.p("Mỗi tick chọn hướng làm khoảng cách Manhattan tới mồi nhỏ nhất mà không đâm ngay (chế độ xuyên cạnh thì tính "
    "khoảng cách vòng qua cạnh). Bot chỉ nhìn một bước nên **tự chui vào ngõ cụt**: đây là ví dụ mở đầu cho việc cần "
    "thuật toán tốt hơn.")
R.h3("4.5.2. Mức Trung bình – BfsBot")
R.bullets([
    "BFS tìm đường ngắn nhất tới mồi, O(W·H) mỗi tick (đo được 0,2–0,4 ms).",
    "**Giả lập thân rắn sau khi ăn** rồi BFS lần nữa xem đầu còn đường tới đuôi không. Không còn thì **đi theo đuôi để "
    "câu giờ**: đuôi luôn dời đi nên đi theo đuôi không bao giờ kẹt.",
    "Không có đường cả hai thì chọn hướng có nhiều ô trống đi được nhất (flood fill). Có đối thủ thì tránh các ô ngay "
    "trước đầu đối thủ; có boss thì coi ô boss, ô cảnh báo và ô đang bị đánh là ô cấm.",
])
R.h3("4.5.3. Mức Khó – HamiltonBot")
R.p(f"**Chu trình Hamilton** là đường khép kín đi qua mọi ô đúng một lần ({R.next_fig()}a). Bot dựng chu trình trực "
    "tiếp: số hàng chẵn thì đi hết hàng 0, các hàng sau đi zíc zắc trong cột 1..W−1, rồi theo cột 0 về chỗ cũ; số "
    "hàng lẻ mà số cột chẵn thì đổi vai hàng và cột.")
R.bullets([
    f"**Vì sao cần một cạnh chẵn** ({R.next_fig()}b): tô bàn như bàn cờ vua, mỗi bước đi đổi màu ô, nên chu trình qua "
    "mọi ô phải có số ô tối bằng số ô sáng, tức tổng số ô chẵn. Bàn Vừa cũ 25 × 17 = 425 ô (lẻ) nên **không thể** có "
    "chu trình; nhóm đổi thành 26 × 17.",
    "**Bất biến an toàn:** đánh số ô theo chu trình; từ đuôi tới đầu, số thứ tự các đốt luôn tăng (theo vòng). Khi đó "
    "mọi ô phía trước đầu, tới trước đuôi, đều trống, nên đi theo chu trình **không bao giờ tự cắn**.",
    "**Đường tắt:** được nhảy sang ô kề có số thứ tự xa hơn, miễn vẫn trước đuôi một khoảng đệm và không vượt qua "
    "mồi; rắn dài quá nửa bàn thì thôi đi tắt. Bất biến vẫn giữ nên vẫn an toàn mà nhanh hơn: bàn Nhỏ lấp kín sau "
    "khoảng 3.100 tick thay vì 5.400.",
    "**Giới hạn:** chu trình chỉ an toàn khi không có gì khác chặn đường. Có tường trong, mồi độc, cổng, rắn khác hay "
    "boss thì bot nhường cho `BfsBot`.",
])
R.figure("h-hamilton.png", "Chu trình Hamilton và lý do cần số ô chẵn", 15)
R.code("""public static Point[]? BuildCycle(int width, int height)
{
    if (width < 2 || height < 2) return null;
    if (height % 2 == 0) return BuildRowCycle(width, height);
    if (width % 2 == 0)                  // đổi vai hàng và cột
        return BuildRowCycle(height, width)
            .Select(p => new Point(p.Y, p.X)).ToArray();
    return null;                         // hai cạnh đều lẻ: không có chu trình
}""")
R.h3("4.5.4. So sánh ba mức")
R.p("Nhóm chạy bot không giao diện, seed 1–20 cố định, bàn Nhỏ 15 × 10, chế độ Cổ điển, tối đa 10.000 tick. Cả ba "
    "bot đều có thuộc tính `PlannedPath` (đường đi dự tính) để vẽ lên bàn khi người xem bấm V.")
R.table(["Mức", "Độ dài cuối ván (% bàn)", "Lấp kín bàn", "Tự chết", "Số tick TB", "ms/tick"], [
    ["Dễ (Greedy)", "16,2%", "0/20", "20/20", "214", "0,027"],
    ["Trung bình (BFS)", "98,1%", "2/20", "0/20", "9.343", "0,047"],
    ["Khó (Hamilton)", "100%", "20/20", "0/20", "3.159", "0,015"],
], [3.4, 3.4, 2.3, 2, 2.4, 2.1], caption="So sánh ba mức AI trên bàn Nhỏ (20 ván)", center_cols=(1, 2, 3, 4, 5))
R.p("Trên bàn Vừa (20 ván, tối đa 3.000 tick), điểm trung bình từ Greedy lên BFS: Cổ điển 38 → 152, Không viền "
    "40 → 209, Mọc tường 31 → 73, Mồi độc 39 → 150, Cổng 55 → 152. **Bằng chứng:** `BfsBotTests` (thế dựng sẵn mà "
    "Greedy chết còn BFS sống), `HamiltonBotTests` (chu trình đi qua mọi ô một lần và khép kín ở cả 3 cỡ bàn, lấp kín "
    "bàn Nhỏ không chết, đường tắt nhanh hơn, nhường BFS đúng lúc).")

# Bài 6
R.h2("4.6. Bài 6 – Chơi qua LAN: giữ hai máy giống hệt nhau")
R.p(f"Chơi LAN là bài phụ, nhấn vào chỗ **không phải sửa engine**: rắn của máy khách chỉ là một `IController` khác, "
    f"trạng thái gửi đi là `GameSnapshot` vốn có sẵn. {R.next_fig()} là sơ đồ hai máy; {R.next_tab()} trình bày bốn "
    "vấn đề chính.")
R.figure("h-lan.png", "Kiến trúc chơi qua LAN", 16)
R.table(["Vấn đề", "Cách ngây thơ sai ở đâu", "Cách nhóm làm"], [
    ["Hai máy phải thấy cùng một ván", "Mỗi máy tự chạy engine và gửi phím cho nhau: lệch một số ngẫu nhiên hay một "
     "gói tới trễ là hai ván tách hẳn", "**Máy chủ là nguồn sự thật duy nhất:** chỉ máy chủ chạy `GameEngine`. Máy khách "
     "gửi phím lên; mỗi tick máy chủ gửi toàn bộ `GameSnapshot` (JSON một dòng). Máy khách áp snapshot vào một engine "
     "chỉ để vẽ, không bao giờ gọi `Tick()`"],
    ["Đọc mạng mà giao diện không đơ", "Đọc socket trong Timer: chưa có dữ liệu là treo form. Đọc ở luồng khác rồi sửa "
     "control: lỗi cross-thread", "**Producer–consumer** (chương 8): luồng nền chỉ đọc từng dòng, đẩy vào hàng đợi có "
     "`lock`; Timer trên luồng giao diện lấy hết ra mỗi tick. Luồng nền không chạm vào control"],
    ["Biết khi máy kia mất kết nối", "Chờ TCP báo lỗi: rút dây mạng hay tắt Wi-Fi thì TCP im lặng nhiều phút",
     "Hai máy gửi **Ping mỗi giây** (đo luôn độ trễ, hiện trên HUD); **5 giây** không nhận được gì thì báo mất kết nối "
     "và về menu"],
    ["Mạng chập chờn làm rắn ở máy khách giật", "Gói nào tới thì vẽ ngay: gói dồn rồi khựng, rắn nhảy vài ô rồi đứng",
     "**Bộ đệm phát đều nhịp** (`SnapshotBuffer`): giữ sẵn vài gói, nhả mỗi gói đúng một nhịp; hết gói thì tăng độ đệm, "
     "êm 10 giây thì giảm lại, dồn quá nhiều thì bỏ gói cũ"],
], [3.3, 5.2, 7.5], caption="Bốn vấn đề của chơi qua LAN", size=10.5)
R.p("Snapshot cần gửi cả **hiệu ứng** trên rắn, mà hiệu ứng là đối tượng có code, không gửi qua mạng được. Nhóm gửi "
    "**tên lớp và số tick còn lại**, máy nhận tạo lại đúng lớp; một test duyệt mọi lớp con của `TimedEffect` bằng "
    "reflection để quên đăng ký lớp mới là test báo ngay. Áp snapshot theo kiểu **nguyên tử**: dựng xong trạng thái mới "
    "mới thay, gặp dữ liệu lạ thì báo lỗi trước khi đụng vào trạng thái cũ.")
R.code("""// Chạy trên luồng nền (IsBackground = true), không chạm vào control nào
private void ReadLoop()
{
    while (!_closed)
    {
        string? line = _reader.ReadLine();  // chờ ở đây không làm đơ giao diện
        if (line is null) break;            // bên kia đã đóng kết nối
        var message = LanMessage.FromJson(line);
        lock (_inboxSync)                   // producer: đẩy vào hàng đợi có khoá
        {
            _inbox.Enqueue(message);
            Monitor.PulseAll(_inboxSync);
        }
    }
}""")
R.p("**Bằng chứng:** `NetworkTests` (gửi nhận TCP thật qua 127.0.0.1), `LanSessionTests` (kết nối giả trong bộ nhớ: "
    "mất kết nối, hết giờ, chơi lại), `SnapshotBufferTests` (gói dồn, khựng, tạm dừng); bộ ghép thử kiểm tra snapshot "
    "của mọi tổ hợp dựng lại y hệt. Nhóm đã chơi trên hai máy thật ngày 11/12: chạy được nhưng máy khách thấy trễ, nên "
    "giảm bộ đệm và phát nhanh hơn khi gói dồn (PR #64).")

# Bài 7
R.h2("4.7. Bài 7 – Boss: thêm chế độ khó mà không sửa lõi, vẫn công bằng")
R.p("Boss là chế độ thứ bảy, làm thành **một `IGameRule`** (`BossRule`). Bài này tiếp nối ý \"mở rộng không sửa "
    "engine\" của bài 2, và thêm một câu hỏi mới: làm sao để đòn đánh khó mà người chơi luôn kịp phản ứng.")
R.figure("h-boss-trang-thai.png", "Máy trạng thái của một đòn boss", 16)
R.table(["Vấn đề", "Cách ngây thơ sai ở đâu", "Cách nhóm làm"], [
    ["Đòn phải né được", "Đánh ngay vào ô ngẫu nhiên: chết mà không kịp thấy. Đếm báo trước bằng tick: ván nhanh lên "
     "thì 15 tick chỉ còn chưa tới 1 giây", "**Máy trạng thái** Chờ → Báo trước → Tấn công → Hồi chiêu. Thời gian khai "
     "bằng **giây**, đổi ra tick theo tốc độ **lúc ra đòn**. Đòn luôn chừa lối né; chỉ tính **đầu** rắn"],
    ["Thêm boss mà không rải `if (boss)`", "Viết thẳng vào `Tick()`: đâm boss, khiên đỡ boss, mồi không sinh vào boss… "
     "mỗi chỗ một nhánh", "Engine chỉ thêm **một điểm móc chung** `IsObstacle`. Đâm boss đi qua **đúng đường va chạm cũ** "
     "nên khiên tự đỡ được; mồi, tường, cổng chọn chỗ từ `GetEmptyCells` nên tự tránh ô boss"],
    ["Boss đi mà không kẹt, không đè rắn", "Đi ngẫu nhiên: đè lên rắn, kẹt ở góc", "Kiểu **logo DVD**: đi chéo, trục "
     "nào bị chặn thì đổi dấu trục đó; vẫn kẹt thì đứng yên một lượt"],
    ["Bắn trúng boss đang chạy", "Đạn bay thẳng theo hướng rắn: boss đi chéo nên khó trúng", "Đạn **tự bay về ô gần "
     "nhất của boss**, đi từng ô một để không bay vọt qua boss"],
    ["Nhiều người: một người chết là hết ván", "Thêm `if (có boss)` vào kiểm tra hết ván", "Điểm móc `IsCooperative`: "
     "ván chơi chung, còn người sống thì chơi tiếp; engine không biết gì về boss"],
    ["Càng về cuối càng phải khó", "Tăng sát thương hay đánh không báo trước: chết oan", "Dưới nửa máu boss **nổi "
     "giận**: đi nhanh 2,55 lần, đòn to hơn và chặn trước mặt, báo trước còn 0,8 giây nhưng **không dưới 6 tick**, "
     "đạn chỉ còn nửa sát thương (trận dài hơn)"],
], [3.3, 5.2, 7.5], caption="Các vấn đề của chế độ boss", size=10.5)
R.p("**Chỉnh độ khó bằng mô phỏng.** Chơi tay vài ván thì ít và mỗi người chơi một khác, nên nhóm chạy ván đánh boss "
    "bằng bot, không giao diện, 200 ván mỗi cấu hình, với hai kiểu bot: *không né* (Greedy, chỉ chạy tới mồi) để đo "
    "đòn nguy hiểm tới đâu, và *biết né* (BFS coi ô cảnh báo như tường, nhưng 0,6 giây đầu chưa \"nhìn thấy\" để giống "
    "phản xạ người) để đo đòn có công bằng không. Ví dụ, đòn Rơi đá ban đầu nhắm đúng chỗ đầu rắn lúc báo trước, nhưng "
    "rắn không đứng yên nên đòn gần như vô hại (rắn không né chỉ trúng 2,6% số đòn). Nhóm thêm hệ số **nhắm trước** "
    "0,7, chọn bằng mô phỏng:")
R.table(["Cỡ bàn", "Nhắm trước", "Không né: thắng", "Không né: mỗi đòn trúng", "Biết né: thắng"], [
    ["Nhỏ 15 × 10", "0 (cũ)", "41%", "6,6%", "96%"], ["Nhỏ 15 × 10", "0,7", "33%", "7,6%", "98%"],
    ["Vừa 26 × 17", "0 (cũ)", "58%", "2,6%", "99%"], ["Vừa 26 × 17", "0,7", "41%", "6,7%", "98%"],
    ["Lớn 35 × 24", "0 (cũ)", "55%", "2,7%", "100%"], ["Lớn 35 × 24", "0,7", "33%", "5,9%", "99%"],
], [3.2, 2.6, 3.2, 3.8, 3.2], caption="Ảnh hưởng của hệ số nhắm trước (200 ván mỗi dòng)", center_cols=(1, 2, 3, 4))
R.p("Đòn trúng rắn không né nhiều hơn khoảng 2,5 lần, trong khi bot biết né vẫn thắng 98–100%: đòn đáng sợ hơn mà "
    "vẫn công bằng. Các lần chỉnh sau (máu boss, thời gian nghỉ, nổi giận) đều đi qua cùng quy trình đo này. "
    "**Bằng chứng:** `BossRuleTests`, `BossAttackTests`, `BossDamageTests`, `BossEnrageTests`, "
    "`BossEnragedDamageTests`, `BossCoopTests`, `BossMoveTests`, `BossBulletTests`, `BossObstacleTests`, "
    "`BossSnapshotTests`.")

# ------------------------------------------------------------------ CHƯƠNG 5
R.h1("Giao diện và liên kết chức năng")
R.h2("5.1. Luồng màn hình")
R.p(f"Các màn hình mở nhau bằng `ShowDialog` và trả kết quả qua `DialogResult`; dữ liệu truyền qua constructor và "
    f"thuộc tính ({R.next_fig()}). Chơi lại là một vòng `while` quanh `ShowDialog`. Đóng cửa sổ chính thì hỏi xác nhận "
    "(chỉ khi người dùng tự đóng, `CloseReason.UserClosing`).")
R.figure("h-luong-form.png", "Luồng các màn hình", 16)
R.h2("5.2. Các màn hình chính")
for name, cap, w in [
    ("s-menu.png", "Menu chính: chọn số người, số bot và mức bot", 13),
    ("s-mode-select.png", "Màn chọn chế độ: trộn chế độ, chế độ xung đột bị làm mờ", 13),
    ("s-classic.png", "Ván Cổ điển một người, thanh thông tin phía trên", 14),
    ("s-mixed-modes.png", "Trộn bốn chế độ: tường mọc, mồi độc, cổng", 14),
    ("s-special-food.png", "Rắn đang có Khiên và Tia chớp (viền khiên quanh rắn, thời gian còn lại trên thanh thông tin)", 14),
    ("s-multi-snake.png", "Nhiều rắn trên một bàn: người chơi và bot", 14),
    ("s-ai-path.png", "Bot vẽ đường đi dự tính (phím V)", 14),
    ("s-hamilton-full.png", "Bot Hamilton dài 144/150 ô trên bàn Nhỏ, chỉ còn chỗ của mồi", 13),
    ("s-boss.png", "Đánh boss: cột ô cảnh báo, viên đạn đang bay về boss, mồi đạn và thanh máu", 14),
    ("s-boss-enraged.png", "Boss nổi giận (đỏ) khi còn dưới nửa máu", 14),
    ("s-game-over-error.png", "Màn thua: tên không hợp lệ bị ErrorProvider báo lỗi", 11),
    ("s-multi-result.png", "Kết quả ván nhiều người", 11),
    ("s-high-score.png", "Bảng điểm cao (ListView dạng Details)", 12),
    ("s-lan-lobby.png", "Sảnh chơi LAN: tạo phòng và vào phòng", 13),
]:
    R.figure(name, cap, w)
R.h2("5.3. Vòng lặp game và nhận phím")
R.bullets([
    "**Game loop** dùng `System.Windows.Forms.Timer`: chạy trên luồng giao diện nên không cần `lock`, không lỗi "
    "cross-thread. Mỗi lần Timer chạy, `GameForm` gọi `engine.Tick()`, `Invalidate()` và gán lại `Interval` (tốc độ "
    "thay đổi theo mồi đã ăn và hiệu ứng). Không dùng `Thread.Sleep`.",
    "**Trạng thái ván** là một máy trạng thái `Playing ⇄ Paused → GameOver`; `Tick()` không làm gì khi không ở `Playing`.",
    "**Nhận phím** bằng `ProcessCmdKey`, vì phím mũi tên bị control đang có focus dùng để chuyển focus nên không tới "
    "`KeyDown`. Mỗi bộ phím (mũi tên, WASD) có một `KeyboardController` với **hàng đợi phím**: mỗi tick lấy đúng một "
    "lệnh, nên bấm nhanh hai phím không làm rắn quay 180° tự cắn mình (giới hạn 4 lệnh, bỏ lệnh trùng).",
])
R.h2("5.4. Vẽ bàn chơi bằng GDI+")
R.bullets([
    "`BoardControl` kế thừa `Panel` để bật `DoubleBuffered` (thuộc tính protected), nên bàn chơi không nháy. Mọi thứ "
    "được vẽ trong `OnPaint`; Core đổi trạng thái rồi giao diện gọi `Invalidate()`.",
    "Ô luôn vuông: `cellSize = min(rộng / số cột, cao / số hàng)`, căn giữa bằng độ lệch; `ResizeRedraw` để vẽ lại khi "
    "đổi cỡ cửa sổ. Pen, Brush, Font tạo mới đều bọc `using`.",
    "Màu bàn chơi gom vào `BoardPalette`. Rắn vẽ hai lượt: lượt đầu là quầng sáng, lượt sau là từng đốt có mép sáng "
    "mép tối như nút bấm. GDI+ không có bộ lọc làm mờ nên quầng sáng được giả bằng ba lớp trong suốt to dần, mờ dần.",
    "Boss là quái vật pixel tự vẽ, đổi sang màu đỏ khi nổi giận; ô cảnh báo viền đỏ nhấp nháy, ô đang bị đánh tô đỏ.",
])
R.h2("5.5. Giao diện retro dùng chung")
R.p("Mọi form kế thừa lớp `RetroForm : Form` thay vì `Form`. `RetroForm.OnLoad` chạy ba bước trước khi form hiện: "
    "chuẩn bị (cỡ chữ, control phụ), tô màu (một hàm đệ quy đi qua cây control, `switch` theo kiểu control) và đặt lại "
    "bố cục. Nhờ vậy giao diện mới áp cho mọi màn hình mà **không sửa file `.Designer.cs` nào** của các thành viên.")
R.bullets([
    "**Font** Chakra Petch (giấy phép SIL OFL, đủ dấu tiếng Việt) nhúng vào exe, nạp bằng `PrivateFontCollection`.",
    "**Nút tự vẽ:** vẫn là `Button` của Designer, chỉ nghe sự kiện `Paint` để vẽ đè nền chuyển màu "
    "(`LinearGradientBrush`), viền, vát cạnh; rê chuột và bấm giữ có hình khác nhau.",
    "**Tiêu đề phát sáng:** chữ được chuyển thành `GraphicsPath`, tô viền nhiều lớp làm quầng sáng; một `Timer` đổi độ "
    "sáng theo hình sin.",
    "**Toàn màn hình (F11):** các màn có bố cục cố định được phóng đều theo tỉ lệ màn hình rồi đặt giữa.",
    "**Hộp thoại retro** (`RetroMessageBox`) thay cho `MessageBox` của Windows để đồng bộ phong cách.",
])
R.figure("s-retro-msgbox.png", "Hộp thoại retro khi lưu điểm thành công", 10)
R.h2("5.6. Âm thanh và nhạc nền")
R.bullets([
    "**Tiếng hiệu ứng:** `GameAudio` nạp sẵn mỗi file WAV vào một `SoundPlayer`. Giao diện **nghe event** của Core "
    "(`FoodEaten`, `SnakeDied`, `BossDamaged`, `GameOver`…) rồi phát âm; Core không biết có âm thanh (mẫu Observer).",
    "**Nhạc nền:** `SoundPlayer` chỉ phát một âm mỗi lúc, nên nhạc phát bằng **MCI của Windows** (`mciSendString` "
    "trong `winmm.dll`, gọi bằng P/Invoke), chạy song song với tiếng hiệu ứng. Bài nhạc được chọn bằng một hàm thuần "
    "`GameMusic.ForGame(...)` theo trạng thái ván, nên kiểm thử được mà không cần loa. Tạm dừng thì nhạc dừng tại chỗ; "
    "rắn chết thì tắt; boss nổi giận thì chuyển sang bản nhạc gấp hơn ở đúng vị trí đang phát.",
])
R.h2("5.7. Điểm cao")
R.bullets([
    "Tên người chơi kiểm tra bằng biểu thức chính quy `^[\\p{L}\\p{N}_\\s]{1,20}$` (`\\p{L}` nhận cả chữ tiếng Việt có "
    "dấu); sai thì `ErrorProvider` hiện biểu tượng lỗi cạnh ô nhập.",
    "Điểm lưu bằng JSON (`System.Text.Json`); `HighScoreEntry` cài `IComparable` (điểm giảm dần, bằng điểm thì ai đạt "
    "trước xếp trên), giữ 10 dòng; file hỏng thì coi như danh sách rỗng, không làm sập game.",
])

# ------------------------------------------------------------------ CHƯƠNG 6
R.h1("Kiểm thử")
R.h2("6.1. Cách tổ chức kiểm thử")
R.bullets([
    "Project `SnakeGame.Tests` dùng **xUnit**, gồm 44 file và 396 hàm test; tính cả các ca của test có tham số "
    "(`[Theory]`) là 536 ca. Lần chạy trên bản v1.0: **535 ca qua, 1 ca bỏ qua** (ca lấy số liệu so sánh AI, chỉ bật "
    "khi cần đo).",
    "Vì Core không phụ thuộc WinForms, hầu hết test chạy engine trực tiếp, không mở cửa sổ.",
    "**Tình huống dựng sẵn:** `ScriptedController` trả lần lượt các hướng cho trước, nên dựng được chính xác các ca "
    "va chạm khó (đổi chỗ đầu, vào ô đuôi khi rắn kia đang ăn…).",
    "**Ngẫu nhiên lặp lại được:** engine nhận `Random` qua constructor; test truyền seed cố định.",
    "**Thời gian giả:** các phần phụ thuộc thời gian (hết giờ mạng, bộ đệm snapshot) nhận thời gian từ ngoài vào, "
    "nên test giả lập được 5 giây im lặng mà không phải chờ thật.",
])
R.h2("6.2. Ghép thử mọi tổ hợp")
R.p("Để chứng minh các chức năng **liên kết tốt** với nhau, nhóm viết một bộ test sinh **mọi cách trộn chế độ bật "
    "được trên màn chọn**: duyệt mọi tập con của 7 chế độ, bỏ các tập có cặp xung đột, còn **52 cách**. Mỗi cách chạy "
    "với 1, 2, 4 rắn bot × bàn Nhỏ, Vừa × mồi đặc biệt 50%, tổng 312 ván, tới 1.000 tick mỗi ván. Sau mỗi tick kiểm "
    "tra các **bất biến**:")
R.bullets([
    "Tối đa một mồi đặc biệt; mồi không đè tường, thân rắn hay mồi khác; thân rắn không ra ngoài bàn.",
    "Thân không tự chồng hay nằm trên tường (trừ hai trường hợp được phép: Thư giãn và rắn vừa hết Bóng ma).",
    "Chế độ boss: rắn, tường, mồi, đạn không bao giờ nằm trong boss; tối đa một mồi đạn.",
    "Cứ 25 tick gửi trạng thái qua JSON và dựng lại như máy khách LAN, phải ra đúng chuỗi JSON cũ.",
])
R.h2("6.3. Mô phỏng để lấy số liệu")
R.p("Ngoài test đúng/sai, nhóm dùng chính engine không giao diện để **đo**: so sánh ba mức AI (Bảng 4.4) và chỉnh độ "
    "khó boss (Bảng 4.6). Đây là lợi ích trực tiếp của việc tách Core khỏi giao diện: chạy hàng nghìn ván trong vài "
    "giây, có số liệu làm căn cứ thay vì cảm tính.")
R.h2("6.4. Thử trên máy thật")
R.bullets([
    "Bản phát hành tạo bằng `dotnet publish` thành một file `SnakeGame.exe` đã gói sẵn .NET 10, chạy trên máy không "
    "cài .NET hay Visual Studio.",
    "LAN: thử hai cửa sổ trên một máy (ping 16–32 ms) và hai máy thật ngày 11/12; phát hiện máy khách trễ và đã sửa "
    "trong PR #64.",
    "Mỗi PR được build và mở bản game của PR đó để chơi thử trước khi gộp.",
])

# ------------------------------------------------------------------ CHƯƠNG 7
R.h1("Kết quả, hạn chế và hướng phát triển")
R.h2("7.1. Kết quả đạt được")
R.bullets([
    "Hoàn thành mọi chức năng đã đặt ra (Bảng 1.1); mọi chức năng đều chọn được từ giao diện và kết hợp được với nhau.",
    "Kiến trúc tách lõi khỏi giao diện, sáu điểm mở rộng; chế độ boss và chơi LAN được thêm vào mà gần như không sửa "
    "engine.",
    "Bảy bài toán kỹ thuật đều có lời giải, có test hoặc số liệu chứng minh.",
    "Bộ test 536 ca, kể cả ghép thử 52 cách trộn chế độ.",
])
R.h2("7.2. Hạn chế")
R.bullets([
    "**BFS ở chế độ Cổng vẫn có thể tự nhốt mình** (sau trung bình hơn 1.300 tick): đi qua cổng làm thân rắn tách làm "
    "hai đoạn, nên chiến thuật đi theo đuôi không còn bảo đảm. Cần BFS hiểu cổng là cạnh nối hai ô và kiểm tra đường "
    "về đuôi trên thân đã tách.",
    "**Hamilton chỉ đi chu trình khi chơi một mình**; có tường, cổng, mồi độc hay rắn khác thì nhường BFS.",
    "**Máy khách LAN trễ ít nhất một nhịp + ping**, vì chỉ máy chủ chạy engine (không đoán trước nước đi ở máy khách).",
    "**Tiếng hiệu ứng chỉ một kênh:** `SoundPlayer` không phát chồng hai âm; nhạc nền đi kênh riêng nên không bị ảnh "
    "hưởng. Muốn phát chồng phải dùng thư viện âm thanh ngoài, nhóm chọn không thêm.",
    "Thân rắn dùng `List.Insert(0)` là O(n) mỗi bước; không đáng kể với bàn 840 ô, có thể tối ưu bằng hàng đợi hai đầu.",
    "Bố cục retro đặt lúc chạy nên mở Designer vẫn thấy bố cục cũ; ván 4 rắn có nhiều hiệu ứng thì thanh điểm có thể "
    "bị cắt chữ.",
])
R.h2("7.3. Hướng phát triển")
R.bullets([
    "BFS hiểu cổng dịch chuyển; Hamilton có đường tắt khi bàn có vật cản.",
    "Dự đoán nước đi ở máy khách LAN để bớt trễ; chơi LAN nhiều hơn hai máy.",
    "Thêm màn chơi boss có nhiều giai đoạn, nhiều loại đòn; bảng điểm cao riêng cho từng chế độ.",
    "Trình chỉnh bàn chơi (vẽ tường) và lưu lại thành màn chơi.",
])

# ------------------------------------------------------------------ CHƯƠNG 8
R.h1("Đối chiếu kiến thức môn học")
R.h2("8.1. Kiến thức trong bài giảng và chỗ dùng")
R.table(["Chương", "Kiến thức", "Dùng trong đồ án"], [
    ["1. Tổng quan", "Lập trình hướng sự kiện, `Application.Run`", "Toàn bộ game điều khiển bằng sự kiện: Timer, phím, "
     "event của Core"],
    ["2. C#", "interface, abstract/virtual/override, delegate và event, `IComparable`, `Regex`, exception",
     "`IGameRule`, `IController`, `IFoodEffect`; `TimedEffect` trừu tượng; event `ScoreChanged`, `GameOver`…; sắp xếp "
     "điểm cao; kiểm tra tên"],
    ["3. GUI", "Form, control chuẩn, `ShowDialog` + `DialogResult`, Anchor/Dock, `ListView`, `ErrorProvider`",
     "Luồng các màn hình, bảng điểm cao, báo lỗi tên, `FormClosing` hỏi xác nhận thoát"],
    ["4. Bàn phím, chuột, Timer", "`KeyEventArgs`, sự kiện chuột, `Timer.Tick/Interval`", "Vòng lặp game, điều khiển "
     "rắn, hàng đợi phím, nút tự vẽ đổi hình khi rê và bấm chuột"],
    ["5. GDI+", "Vẽ trong `OnPaint` rồi `Invalidate()`, double buffer, Brush, `GraphicsPath`, `SoundPlayer`",
     "`BoardControl` không nháy, nút và tiêu đề tự vẽ, tiếng hiệu ứng"],
    ["6. Font và chuỗi", "`Font`, `StringFormat`, đo chuỗi", "Font nhúng, chữ căn giữa trên bàn (\"TẠM DỪNG\", \"GAME "
     "OVER\"), chữ tự thu nhỏ cho vừa nút"],
    ["7. MDI", "`IsMdiContainer`, `MdiParent`", "Không dùng: game là chuỗi hộp thoại một cửa sổ, nhóm chọn "
     "`ShowDialog` cho rõ luồng"],
    ["8. Đa tiến trình", "`Thread`, `IsBackground`, `lock`, `Monitor.Wait/Pulse`, producer–consumer",
     "Luồng nền đọc dữ liệu LAN đẩy vào hàng đợi có `lock`, Timer lấy ra xử lý"],
], [3, 5.5, 7.5], caption="Kiến thức bài giảng dùng trong đồ án", size=10.5)
R.h2("8.2. Kiến thức ngoài bài giảng")
R.bullets([
    "`List<T>`, `Dictionary<K, V>`, `HashSet<T>`, lambda, `record struct` (bài giảng dùng `ArrayList`, `Hashtable`).",
    "Cài đặt mặc định trong interface (C# 8 trở lên) cho các điểm móc của `IGameRule`.",
    "Lưu dữ liệu và gửi trạng thái bằng JSON (`System.Text.Json`).",
    "Mạng: `TcpListener`, `TcpClient` (bài giảng chỉ nhắc tên namespace `System.Net`).",
    "Kiểm thử đơn vị bằng xUnit.",
    "`ProcessCmdKey` để nhận phím mũi tên khi có control khác đang giữ focus.",
    "Gọi hàm Windows bằng P/Invoke: `mciSendString` (nhạc nền), `DwmSetWindowAttribute` (thanh tiêu đề tối), "
    "`AddFontMemResourceEx` (font nhúng).",
])
R.h2("8.3. Mã mẫu trong bài giảng cần đổi khi dùng .NET 10")
R.bullets([
    "`MainMenu`, `ContextMenu`, `StatusBar`, `DataGrid` đã bị gỡ khỏi WinForms; thay bằng `MenuStrip`, "
    "`ContextMenuStrip`, `StatusStrip`, `DataGridView`.",
    "`Thread.Abort`, `Suspend`/`Resume` báo lỗi `PlatformNotSupportedException`; nhóm dừng luồng bằng cờ `volatile` và "
    "đóng socket.",
    "Cập nhật control thẳng từ luồng khác gây lỗi cross-thread; nhóm dùng hàng đợi producer–consumer.",
    "Vẽ bằng `CreateGraphics()` làm mất hình khi form vẽ lại; nhóm luôn vẽ trong `OnPaint`.",
    "`DoubleBuffered` của `Panel` là protected nên phải viết lớp kế thừa (`BoardControl`).",
    "Project bật `ImplicitUsings` nên phải ghi rõ `System.Windows.Forms.Timer` để không trùng với "
    "`System.Threading.Timer`.",
])

# ------------------------------------------------------------------ PHỤ LỤC
R.h1("Phụ lục", numbered=False)
R.chapter = "PL"
R.h2("A. Hướng dẫn cài đặt và chạy")
R.p("**Chạy bản phát hành (không cần cài .NET):** giải nén `RanSanMoi-win-x64.zip`, giữ nguyên thư mục "
    "`Resources\\Audio` cạnh `SnakeGame.exe`, rồi chạy `SnakeGame.exe`. Yêu cầu Windows 10 hoặc 11, 64-bit. Nếu "
    "Windows hiện cảnh báo SmartScreen (file chưa ký số), chọn *More info → Run anyway*.", indent=False)
R.p("**Chạy từ mã nguồn:** cài .NET 10 SDK (hoặc Visual Studio 2026 với workload .NET desktop development), rồi:",
    indent=False)
R.code("""git clone https://github.com/Kunokui/IT008.R12-RanSanMoi.git
cd IT008.R12-RanSanMoi
dotnet run --project game/SnakeGame
dotnet test game/SnakeGame.sln      # chạy toàn bộ test""")
R.p("**Chơi LAN:** hai máy cùng mạng (cùng Wi-Fi hoặc điểm phát điện thoại). Máy chủ chọn *Chơi LAN → Tạo phòng*, "
    "máy khách nhập IP của máy chủ. Lần đầu Windows hỏi tường lửa thì cho phép với mạng đang dùng.", indent=False)
R.table(["Phím", "Tác dụng"], [
    ["Mũi tên / WASD", "Di chuyển (người 1 / người 2)"], ["P", "Tạm dừng"], ["Esc", "Về menu"],
    ["V", "Bật/tắt vẽ đường đi của bot"], ["M", "Tắt/bật âm thanh và nhạc"], ["F11", "Toàn màn hình"],
    ["+ / −", "Đổi tốc độ khi xem máy chơi"],
], [4, 8])
R.h2("B. Đường dẫn")
R.bullets([
    "Mã nguồn: https://github.com/Kunokui/IT008.R12-RanSanMoi (bản nộp: tag `v1.0`).",
    "Video demo: *(bổ sung đường dẫn khi quay xong)*.",
])
R.h2("C. Nguồn tài nguyên")
R.table(["Tài nguyên", "Nguồn", "Giấy phép"], [
    ["Font Chakra Petch", "Google Fonts", "SIL Open Font License"],
    ["8 tiếng hiệu ứng (.wav)", "Mixkit", "Mixkit Sound Effects Free License"],
    ["Nhạc menu \"Gravy\"", "Pro Sensory (Alex McCulloch), OpenGameArt.org", "CC0"],
    ["Nhạc ván thường \"Interlude Normal\" (Chiptune Interlude Pack)", "3xBlast, OpenGameArt.org", "CC-BY 3.0"],
    ["Nhạc boss \"As fast as you can\"", "Centurion_of_war, OpenGameArt.org", "CC0"],
], [5.8, 6, 4.2])
R.h2("D. Tài liệu tham khảo")
R.bullets([
    "Bài giảng môn Lập trình trực quan (IT008), 8 chương, Trường Đại học Công nghệ Thông tin – ĐHQG-HCM.",
    "Microsoft, *Windows Forms documentation for .NET*, learn.microsoft.com/dotnet/desktop/winforms.",
    "Microsoft, *C# language reference: default interface methods, records*, learn.microsoft.com/dotnet/csharp.",
    "Microsoft, *Media Control Interface (MCI) – mciSendString*, learn.microsoft.com/windows/win32/multimedia.",
    "xUnit.net documentation, xunit.net.",
    "E. Gamma, R. Helm, R. Johnson, J. Vlissides, *Design Patterns: Elements of Reusable Object-Oriented Software*, "
    "Addison-Wesley, 1994 (Strategy, Observer, Chain of Responsibility).",
], align="left")

R.save(OUT)
print("saved", OUT)
