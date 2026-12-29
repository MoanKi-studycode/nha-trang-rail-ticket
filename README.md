# Hệ thống Quản lý bán vé xe lửa Ga Nha Trang

Ứng dụng web nội bộ quản lý bán vé tại quầy: tra cứu chuyến tàu, giữ chỗ trên sơ đồ toa, bán vé, đổi/trả vé và chốt ca. Đồ án môn PTTK-HTTT, Nhóm 8, lớp 66.CNPM, Trường Đại học Nha Trang.

Viết bằng ASP.NET Core Blazor (.NET 10) và SQL Server. Thanh toán QR và hóa đơn điện tử là **giả lập**, không có tiền thật.

![Đoàn tàu SE1 và sơ đồ toa 1: hai chỗ đang giữ, hai chỗ đang chọn](docs/images/so-do-cho.jpg)

Bản mới nhất và các thay đổi nằm ở trang [Releases](https://github.com/MoanKi-studycode/nha-trang-rail-ticket/releases).

## Chức năng

- **Đặt vé theo toa tàu:** chọn tàu, chọn toa trên hình đoàn tàu (`NML56`, `BnL42`, `AnL28`...), giữ một hoặc nhiều chỗ trong 10 phút. Các quầy thấy chỗ đổi trạng thái ngay, hai người giữ cùng một chỗ thì chỉ một người được.
- **Thu tiền và in vé:** áp dụng ưu đãi, thu tiền mặt, QR giả lập hoặc POS, tải thẻ lên tàu dạng PDF có mã QR.
- **Đổi, trả vé:** nhân viên bán vé lập biên bản, Trực ban duyệt hoặc từ chối.
- **Phôi vé hỏng:** Trực ban ghi nhận phôi hỏng, hệ thống cấp ngay vé thay thế mà tiền trong ca không đổi.
- **Ca trực:** mở ca, xem và in lại vé đã bán, đối soát giao dịch, tính tiền mặt phải bàn giao, chốt ca.
- **Nhật ký hệ thống:** Trực ban xem ai đã duyệt, từ chối, thu tiền đổi vé hoặc ghi phôi hỏng.

## Chạy thử

Cần [Git](https://git-scm.com/downloads) và [Docker Desktop](https://www.docker.com/products/docker-desktop/) đang mở. Không cần cài .NET hay SQL Server.

1. Clone repo và tạo file `.env` (các lệnh dưới đây chạy trong PowerShell):

   ```powershell
   git clone https://github.com/MoanKi-studycode/nha-trang-rail-ticket.git
   cd nha-trang-rail-ticket
   Copy-Item .env.example .env
   notepad .env
   ```

2. Trong `.env`, thay cả hai chỗ `<...>` (kể cả dấu ngoặc nhọn) bằng **cùng một mật khẩu** do bạn tự đặt, rồi lưu lại. Mật khẩu cần ít nhất 8 ký tự, có chữ hoa, chữ thường và số, không chứa `$` hoặc `;`.

3. Khởi động:

   ```powershell
   docker compose up --build -d --wait
   ```

   Lần đầu Docker phải tải image nên sẽ lâu hơn. Khi lệnh chạy xong, mở <http://localhost:8080>.

CSDL và dữ liệu mẫu được tạo tự động. File `docker-compose.yml` chạy SQL Server bản Developer, tức là bạn đồng ý với [điều khoản của Microsoft](https://go.microsoft.com/fwlink/?linkid=857698).

### Tài khoản demo

Cả ba tài khoản dùng chung mật khẩu `Demo@123456`.

| Tên đăng nhập | Vai trò | Làm được gì |
|---|---|---|
| `banve` | Nhân viên bán vé | Mở ca, giữ chỗ, bán vé, tải thẻ lên tàu, xem vé đã bán trong ca, lập biên bản đổi/trả vé |
| `trucban` | Trực ban | Xem chuyến tàu, duyệt hoặc từ chối biên bản, ghi nhận phôi vé hỏng, xem nhật ký hệ thống |
| `ketoan` | Kế toán | Đối soát giao dịch, chốt ca |

Mật khẩu này ai cũng xem được, nên chỉ chạy bản demo trên máy cá nhân, không đưa lên Internet.

### Đi thử một ca

1. Đăng nhập `banve`, vào **Ca trực** và mở ca.
2. Vào **Đặt vé**, chọn tàu, chọn toa (toa `HC` và `CV` không bán chỗ), bấm vào các chỗ trống rồi giữ chỗ. Mở thêm một tab để thấy chỗ đổi màu ngay.
3. Nhập hành khách (giấy tờ dùng số giả, ví dụ `000000000001`), lập vé, thu tiền rồi tải PDF.
4. Vào **Đổi / trả vé**, nhập mã vé vừa bán để lập biên bản trả vé.
5. Đăng nhập `trucban`, vào **Đổi / trả vé** để duyệt biên bản. Vào **Phôi hỏng**, nhập mã một vé khác để cấp vé thay thế, rồi xem lại cả hai việc trong **Nhật ký**.
6. Đăng nhập lại `banve`, vào **Ca trực** để in vé thay thế từ danh sách vé đã bán.
7. Đăng nhập `ketoan`, vào **Ca trực**, đánh dấu các giao dịch đã khớp rồi chốt ca.

| Thu tiền bằng QR giả lập | Trực ban duyệt đổi vé |
|---|---|
| ![Màn hình thu tiền có mã QR](docs/images/thu-tien-qr.jpg) | ![Biên bản đổi vé chờ duyệt](docs/images/duyet-doi-ve.jpg) |

| Vé đã bán trong ca | Kế toán đối soát ca |
|---|---|
| ![Danh sách vé đã bán, có vé phôi hỏng và vé thay thế](docs/images/ve-trong-ca.jpg) | ![Số liệu tiền của ca trực](docs/images/doi-soat-ca.jpg) |

| Nhật ký hệ thống |
|---|
| ![Nhật ký có một dòng ghi nhận phôi hỏng đang mở chi tiết](docs/images/nhat-ky.jpg) |

### Dừng và xử lý sự cố

| Tình huống | Cách làm |
|---|---|
| Dừng, giữ lại dữ liệu | `docker compose down` |
| Xóa sạch dữ liệu để làm lại từ đầu | `docker compose down -v` |
| Cập nhật lên bản mới, giữ dữ liệu | `git pull` rồi `docker compose up --build -d --wait` |
| Có chuyến không hiện mã toa như `NML56` | Đó là dữ liệu mẫu của bản 1.0.0, vẫn dùng được. Muốn mọi chuyến có mã toa thì xóa sạch dữ liệu rồi khởi động lại |
| Báo thiếu `MSSQL_SA_PASSWORD` | Chưa có file `.env` trong thư mục repo, làm lại bước 1 |
| Báo `sqlserver ... is unhealthy` ở lần chạy đầu | Mật khẩu quá yếu. Sửa `.env`, chạy `docker compose down -v` rồi khởi động lại |
| Báo `sqlserver ... is unhealthy` sau khi đổi mật khẩu trong `.env` | SQL Server vẫn giữ mật khẩu của lần chạy đầu. Dùng lại mật khẩu cũ, hoặc xóa sạch dữ liệu như trên |
| Cổng `8080` hoặc `1433` đã bị chiếm | Tắt chương trình đang dùng cổng đó, thường là SQL Server cài sẵn trên máy |
| Cần xem lỗi | `docker compose logs web` |

## Giới hạn

- Trang đặt vé chỉ hiện giờ đi, vì PDM không có cột giờ đến.
- Không bỏ giữ chỗ trước hạn được, chỗ tự trống lại sau 10 phút.
- Chỉ chạy một container `web`, vì đồng bộ sơ đồ chỗ nằm trong bộ nhớ của ứng dụng.

## Tài liệu

| Tài liệu | Nội dung |
|---|---|
| [PRD.md](PRD.md) | Yêu cầu và quy tắc nghiệp vụ |
| [ARCHITECTURE.md](ARCHITECTURE.md) | Kiến trúc và công nghệ |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Cách tạo issue báo lỗi, đề xuất chức năng, có ví dụ điền sẵn |
| [ISSUES.md](ISSUES.md) | Kế hoạch issue theo từng phase |
| [docs/database](docs/database) | PDM đã nộp giảng viên, không thay đổi |
| [SECURITY.md](SECURITY.md) | Quy tắc bảo mật và cách báo lỗ hổng |
| [CLAUDE.md](CLAUDE.md), [AGENTS.md](AGENTS.md) | Quy tắc cho AI agent |

## Dành cho thành viên nhóm

### Chuẩn bị máy

1. Cài thêm [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0).
2. Bật **Keep my email addresses private** trong [cài đặt email GitHub](https://github.com/settings/emails), vì repo là Public.
3. Clone thẳng repo chung, không fork. Không commit `.env`.

### Chạy test

Test tích hợp cần SQL Server trong Docker đang chạy. Thiếu biến `NTRT_TEST_SQLSERVER` thì các test này bị bỏ qua.

```powershell
$env:NTRT_TEST_SQLSERVER = "Server=127.0.0.1,1433;User Id=sa;Password=<MAT_KHAU_TRONG_ENV>;TrustServerCertificate=True"
dotnet build -c Release
dotnet test --no-build -c Release
```

### Quy trình đóng góp

Chưa có issue cho việc muốn làm thì tạo theo [CONTRIBUTING.md](CONTRIBUTING.md).

1. Nhận một issue trên [Project Board](https://github.com/users/MoanKi-studycode/projects/1) và kéo sang `In Progress`.
2. Tạo nhánh từ `main` mới nhất, tên theo số issue:

   ```powershell
   git switch main
   git pull
   git switch -c feat/11-giu-cho
   ```

3. Chạy `dotnet format`, build, test và `bash .github/scripts/check-repository.sh` (trong Git Bash) trước khi push.
4. Push nhánh, mở Pull Request có `Closes #11`, tiêu đề dạng `feat: giữ chỗ 10 phút`, kéo issue sang `In Review`. CI tự kiểm tra quy tắc repo, định dạng code, lỗ hổng NuGet, unit test, integration test và chạy thử bằng Docker; một bước lỗi thì không merge được.
5. Tự xem lại toàn bộ diff và xử lý mọi nhận xét. CI xanh thì **Squash and merge**, rồi kéo issue sang `Done`.

Bị vướng thì kéo issue sang `Blocked` và ghi lý do trong issue. Không ai push thẳng vào `main`, kể cả chủ repo.

## Giấy phép

[MIT](LICENSE)
