# Hướng dẫn làm việc nhóm với GitHub + Visual Studio 2026

Tài liệu này dành cho các thành viên chưa quen GitHub. Tất cả thao tác đều làm **trong Visual Studio 2026**, không cần gõ lệnh.

---

## 0. Hiểu nhanh vài khái niệm

| Từ | Nghĩa dễ hiểu |
|---|---|
| **Repository (repo)** | Thư mục dự án được lưu trên GitHub. Repo của nhóm: https://github.com/Kunokui/IT008.R12-RanSanMoi |
| **Clone** | Tải repo về máy lần đầu |
| **Commit** | "Chụp" lại các thay đổi của mình kèm một dòng mô tả. Commit chỉ nằm trên máy mình |
| **Push** | Đẩy các commit từ máy mình lên GitHub |
| **Pull** | Tải các thay đổi mới của người khác từ GitHub về máy mình |
| **Branch (nhánh)** | Một bản sao riêng để mỗi người làm phần việc của mình mà không ảnh hưởng người khác |
| **`main`** | Nhánh chính, luôn chứa code **chạy được** của cả nhóm |
| **Pull Request (PR)** | Yêu cầu gộp nhánh của mình vào `main`, để cả nhóm xem trước khi gộp |
| **Conflict** | Hai người sửa cùng một chỗ trong cùng một file, Git không tự gộp được |

---

## 1. Chuẩn bị (làm một lần)

### 1.1. Tạo tài khoản GitHub
Vào https://github.com và đăng ký (nên dùng email trường). Gửi **tên tài khoản (username)** cho trưởng nhóm.

### 1.2. Chấp nhận lời mời vào repo
Sau khi trưởng nhóm thêm bạn, bạn sẽ nhận email *"invited you to collaborate"*.
Bấm **View invitation → Accept invitation**. Hoặc vào https://github.com/notifications để tìm lời mời.

> ⚠️ Lời mời hết hạn sau **7 ngày**. Chưa bấm Accept thì chưa vào được repo.

### 1.3. Cài Visual Studio 2026
Trong **Visual Studio Installer**, nhớ tick workload **.NET desktop development**.
Git đã có sẵn trong Visual Studio, không cần cài riêng.

### 1.4. Đăng nhập GitHub trong Visual Studio
Góc trên bên phải Visual Studio, bấm vào biểu tượng tài khoản → **Add another account → GitHub account** → đăng nhập trên trình duyệt.

### 1.5. Clone repo về máy
1. Mở Visual Studio → ở màn hình bắt đầu chọn **Clone a repository**
   (hoặc menu **Git → Clone Repository...**).
2. Ô **Repository location**: dán `https://github.com/Kunokui/IT008.R12-RanSanMoi.git`
3. Ô **Path**: chọn nơi lưu trên máy (tránh để trong thư mục OneDrive/Google Drive).
4. Bấm **Clone**.
5. Trong **Solution Explorer**, mở `game/SnakeGame.sln`. Nhấn **F5** để thử chạy.

### 1.6. Đặt tên và email cho commit (quan trọng để được tính đóng góp)
Thầy xem phần đóng góp của từng người trên GitHub. GitHub chỉ tính một commit là của bạn khi **email trong commit trùng với email trong tài khoản GitHub của bạn**. Sai email thì commit vẫn lên repo nhưng không hiện tên bạn trong mục **Contributors**.

1. Trên GitHub: bấm ảnh đại diện → **Settings → Emails**, xem email đang dùng (email trường hoặc email cá nhân đều được).
2. Trong Visual Studio: menu **Git → Settings → Source Control → Git Global Settings**.
3. Ô **User name**: họ tên của bạn. Ô **Email**: **đúng email ở bước 1**. Bấm **OK**.

> ⚠️ Ai mượn máy bạn khác để code thì phải đổi lại tên và email trước khi commit, nếu không commit sẽ tính cho chủ máy.

---

## 2. Các cửa sổ cần biết trong Visual Studio

- **Git Changes** (menu **View → Git Changes**, hoặc `Ctrl+0, Ctrl+G`):
  nơi xem file đã sửa, viết commit, và có các nút **Fetch / Pull / Push** ở phía trên.
- **Thanh trạng thái** ở góc dưới bên phải: hiện **tên nhánh đang làm**. Bấm vào đó để đổi nhánh hoặc tạo nhánh mới.
- **Git Repository** (menu **Git → Manage Branches**): xem lịch sử commit và các nhánh.

> 💡 Luôn để ý tên nhánh ở góc dưới bên phải trước khi code, để biết mình đang làm trên nhánh nào.

---

## 3. Quy trình làm một tính năng (làm theo đúng thứ tự)

### Bước 1: Cập nhật `main` mới nhất
1. Chuyển về nhánh `main` (bấm tên nhánh ở góc dưới bên phải → chọn `main`).
2. Trong **Git Changes**, bấm **Pull** (mũi tên xuống).

### Bước 2: Tạo nhánh mới cho phần việc của mình
1. Bấm tên nhánh ở góc dưới bên phải → **New Branch**
   (hoặc menu **Git → New Branch...**).
2. Đặt tên theo mẫu `ten-ban/viec-can-lam`, viết **không dấu, không khoảng trắng**. Ví dụ:
   - `dat/game-engine`
   - `phuoc/sinh-moi`
   - `duc/ve-ban-choi`
   - `doanh/menu-chinh`
3. Ô **Based on**: chọn `main`. Tick **Checkout branch**. Bấm **Create**.

### Bước 3: Code và commit thường xuyên
1. Code như bình thường. Mỗi khi xong một phần nhỏ và **build chạy được**:
2. Mở **Git Changes**, viết mô tả ngắn **bằng tiếng Việt có dấu**, bắt đầu bằng động từ, nói rõ đã làm gì. Ví dụ:
   - ✅ `Thêm nút Bắt đầu vào menu chính`
   - ✅ `Sửa lỗi rắn quay đầu 180° khi bấm nhanh`
   - ❌ `update`, `sửa`, `abc`: thầy và nhóm đọc lịch sử sẽ không biết bạn đã làm gì.
3. Bấm **Commit All**.

> 💡 Commit nhỏ và thường xuyên (vài lần mỗi buổi) tốt hơn một commit khổng lồ cuối tuần.

### Bước 4: Push lên GitHub
Trong **Git Changes**, bấm **Push** (mũi tên lên).
Lần đầu push một nhánh mới, Visual Studio sẽ tự tạo nhánh đó trên GitHub.

> 💡 Nên push cuối mỗi buổi làm, kể cả khi chưa xong, để code được lưu trên GitHub (lỡ hỏng máy cũng không mất).

### Bước 5: Tạo Pull Request khi làm xong
1. Vào https://github.com/Kunokui/IT008.R12-RanSanMoi. GitHub sẽ hiện thanh vàng có nút **Compare & pull request**. Bấm vào đó.
   (Nếu không thấy: tab **Pull requests → New pull request**, chọn `base: main` ← `compare: nhánh-của-bạn`.)
2. Viết tiêu đề và mô tả mình đã làm gì, có ảnh chụp màn hình càng tốt.
3. Bấm **Create pull request**, rồi nhắn nhóm vào xem.

### Bước 6: Gộp (merge) vào `main`
- **Nhóm trưởng (Đạt) duyệt PR.** PR của Đạt thì một bạn khác duyệt. Người duyệt mở PR, xem code (tab **Files changed**), pull nhánh đó về chạy thử nếu cần. Ổn thì bấm **Merge pull request → Confirm merge**; chưa ổn thì để lại bình luận cho người viết sửa.
- **Không tự merge PR của mình**, trừ khi đã nhắn nhóm mà quá 1 ngày chưa ai xem.
- Sau khi merge, bấm **Delete branch** trên GitHub cho gọn.
- Quay lại **Bước 1** để làm việc tiếp theo.

---

## 4. Quy tắc của nhóm

1. **Không code trực tiếp trên `main`.** Luôn tạo nhánh riêng.
2. **Pull trước khi bắt đầu làm** mỗi buổi.
3. **Chỉ commit code build được.** Nhấn `Ctrl+Shift+B` để build thử trước khi commit.
4. **Mỗi form chỉ một người sửa tại một thời điểm.** File `*.Designer.cs` do Visual Studio tự sinh ra nên gần như không thể gộp tay khi bị conflict. Ai muốn sửa form nào thì báo nhóm trước.
5. **Không commit file rác.** Các thư mục `bin/`, `obj/`, `.vs/` đã được `.gitignore` tự bỏ qua. Nếu thấy chúng xuất hiện trong Git Changes thì báo nhóm.
6. **Không đổi tên / di chuyển file của người khác** mà chưa hỏi.
7. **Ảnh, âm thanh** cho game đặt trong thư mục `game/SnakeGame/Resources/`, dung lượng mỗi file nên dưới 5 MB.
8. **Ai code phần nào thì người đó tự commit và push** bằng tài khoản của mình. Không gửi code qua Zalo/Messenger để người khác commit hộ, vì như vậy đóng góp sẽ tính cho người commit.
9. **Không force push lên `main`** và không bấm các nút có chữ *Reset*, *Rebase* trên `main` khi chưa hỏi nhóm trưởng.
10. **Mỗi PR một việc**, không quá lớn. Hạn của mọi issue là **cuối tuần**: mở PR trước **hết chủ nhật**. Thứ 2 tuần sau nhóm trưởng duyệt, merge, rồi cả nhóm chơi thử bản ghép.

### Ai phụ trách thư mục / form nào

Chỉ người phụ trách được sửa file `*.Designer.cs` của form đó. Muốn sửa file của người khác (kể cả sửa lỗi nhỏ) thì nhắn người đó trước. File dùng chung (`GameEngine`, `GameSettings`, các interface) chỉ sửa qua PR có Đạt duyệt.

| Thành viên | Phụ trách |
|---|---|
| Nguyễn Hoàng Đạt (nhóm trưởng) | `Core/`, `Modes/`, `Tests/` |
| Trần Công Phước | `Foods/`, `Network/`, sảnh LAN |
| Huỳnh Phúc Đức | `GameForm`, `BoardControl`, HUD, màn hình chọn chế độ, âm thanh |
| Hồ Huy Doanh | `MainMenuForm`, `HighScoreForm`, `AI/` |

Việc từng tuần: xem mục 9 trong [docs/Y_TUONG.md](docs/Y_TUONG.md).

---

## 5. Xử lý sự cố thường gặp

### "Push bị từ chối" (rejected / non-fast-forward)
Có người đã push lên cùng nhánh trước bạn. Bấm **Pull** trước, rồi **Push** lại.

### Bị conflict khi Pull hoặc khi gộp nhánh
1. **Git Changes** sẽ hiện mục **Unmerged Changes** với danh sách file bị conflict.
2. Double-click từng file để mở **Merge Editor**. Bên trái là code của người khác (**Incoming**), bên phải là của bạn (**Current**), phía dưới là kết quả.
3. Tick chọn phần muốn giữ (có thể giữ cả hai), rồi bấm **Accept Merge**.
4. Khi hết file conflict, bấm **Commit Merge** rồi **Push**.
5. Nếu file bị conflict là `*.Designer.cs`, hoặc bạn không chắc chọn bên nào: **dừng lại và nhờ người viết đoạn code kia**, đừng đoán.

### PR trên GitHub báo "This branch has conflicts"
Trên máy, đang ở nhánh của bạn: menu **Git → Manage Branches**, chuột phải vào `origin/main` → **Merge 'origin/main' into '<nhánh của bạn>'**. Sửa conflict như trên, rồi Push. PR sẽ tự cập nhật.

### Lỡ code trên `main` mà chưa commit
Đừng lo. Tạo nhánh mới ngay (**Bước 2**). Các thay đổi chưa commit sẽ đi theo sang nhánh mới.

### Muốn bỏ hết thay đổi trong một file, quay về bản cũ
Trong **Git Changes**, chuột phải vào file → **Undo Changes**.
⚠️ Không lấy lại được sau khi bấm.

### Không thấy code mới của bạn khác
Kiểm tra: (1) bạn kia đã **Push** chưa, (2) PR đã **Merge** vào `main` chưa, (3) bạn đã chuyển về `main` và **Pull** chưa.

### Đã clone repo trước ngày 9/11/2026
Ngày 9/11 nhóm trưởng đã sửa lại lịch sử commit trên GitHub, nên bản trên máy bạn không khớp nữa (Pull sẽ báo lỗi hoặc đòi merge lạ). Lúc đó repo mới có tài liệu, nên cách đơn giản nhất:

1. Đóng Visual Studio.
2. Xoá thư mục repo cũ trên máy.
3. Clone lại theo mục **1.5**.

Nếu bạn đã lỡ code gì trong thư mục cũ, chép các file đó ra chỗ khác trước khi xoá, rồi chép vào lại sau khi clone.

### Commit hiện tên lạ, hoặc không hiện trong mục Contributors
Email trong commit không trùng với tài khoản GitHub. Làm lại mục **1.6**. Các commit sau sẽ đúng; commit cũ thì báo nhóm trưởng.

### Mở solution bị lỗi thiếu .NET / thiếu workload
Mở **Visual Studio Installer → Modify**, tick **.NET desktop development**, bấm **Modify**.

---

## 6. Tạo bản phát hành (chạy trên máy không cài .NET)

Bản phát hành là **một file `SnakeGame.exe` đã gói sẵn .NET bên trong** (self-contained, Windows 64-bit), kèm thư mục `Resources\Audio\` chứa 8 file tiếng hiệu ứng và 4 bài nhạc nền (`music-*`). Máy chơi không cần cài .NET hay Visual Studio.

**Cách nhanh:** mở PowerShell ở thư mục gốc repo, chạy

```powershell
powershell -ExecutionPolicy Bypass -File .\phat-hanh.ps1
```

Script chạy lệnh dưới đây, kiểm tra đủ 8 file tiếng và 4 bài nhạc rồi nén thành `publish\RanSanMoi-win-x64.zip`.

**Lệnh đầy đủ** (nếu muốn tự chạy):

```powershell
dotnet publish game\SnakeGame\SnakeGame.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=None -o publish\RanSanMoi-win-x64
```

| Tham số | Ý nghĩa |
|---|---|
| `-c Release` | Bản tối ưu, không phải bản gỡ lỗi |
| `-r win-x64 --self-contained true` | Gói luôn .NET cho Windows 64-bit vào bản phát hành |
| `-p:PublishSingleFile=true`, `IncludeNativeLibrariesForSelfExtract=true` | Gộp hết vào một file exe |
| `-p:EnableCompressionInSingleFile=true` | Nén exe (khoảng 50 MB thay vì khoảng 115 MB); file zip để gửi khoảng 45 MB |
| `-p:DebugType=None` | Không kèm file `.pdb` gỡ lỗi |

**Lưu ý:**
- Lần đầu chạy, `dotnet` tự tải gói runtime .NET cho win-x64 từ nuget.org (khoảng 90 MB, lưu ở bộ nhớ đệm NuGet, các lần sau không tải lại).
- Gửi **cả thư mục** (hoặc file zip), không gửi riêng file exe: thiếu `Resources\Audio\` thì game vẫn chạy nhưng không có tiếng.
- Điểm cao (`highscore.json`) và lựa chọn tắt tiếng (`settings.json`) lưu cạnh file exe, nên giải nén vào thư mục ghi được (Desktop, Documents), đừng để trong `C:\Program Files`.
- Thư mục `publish/` đã nằm trong `.gitignore`, không commit bản phát hành lên repo.

---

## 7. Tóm tắt một dòng

> **Pull `main` → tạo nhánh → code → Commit → Push → tạo Pull Request → Đạt duyệt → Merge.**
