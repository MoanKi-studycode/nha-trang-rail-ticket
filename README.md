# Hệ thống Quản lý bán vé xe lửa Ga Nha Trang

Ứng dụng web nội bộ quản lý bán vé tại quầy. Đồ án môn PTTK-HTTT, Nhóm 8, lớp 66.CNPM, Trường Đại học Nha Trang.

**Trạng thái:** Phase 1, đã có khung solution, Docker, CSDL, dữ liệu mẫu, đăng nhập, tra cứu, giữ chỗ, lập vé, thanh toán, PDF thẻ lên tàu, đổi/trả vé và chốt ca phía server; đã có trang đăng nhập, menu theo vai trò, trang tra cứu chuyến tàu, sơ đồ giữ chỗ real-time, màn hình lập vé và thanh toán, trang ca trực; chưa có màn hình đổi/trả vé. Thanh toán và hóa đơn điện tử là giả lập.

| Tài liệu | Nội dung |
|---|---|
| [PRD.md](PRD.md) | Yêu cầu và quy tắc nghiệp vụ |
| [ARCHITECTURE.md](ARCHITECTURE.md) | Kiến trúc và công nghệ |
| [ISSUES.md](ISSUES.md) | Kế hoạch 24 issue |
| [docs/database](docs/database) | PDM đã nộp giảng viên, không thay đổi |
| [CLAUDE.md](CLAUDE.md), [AGENTS.md](AGENTS.md) | Quy tắc cho AI agent |

## Chuẩn bị máy (làm một lần)

1. Cài Git, [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0) trở lên và Docker Desktop.
2. Bật **Keep my email addresses private** trong [cài đặt email GitHub](https://github.com/settings/emails), vì repo là Public.
3. Clone repo chung, không fork: `git clone https://github.com/MoanKi-studycode/nha-trang-rail-ticket.git`
4. Chép `.env.example` thành `.env`, điền cùng một mật khẩu mạnh vào hai dòng (tránh `$` và `;`). Không commit `.env`.
5. Chạy `docker compose up --build -d --wait` rồi mở `http://localhost:8080`.

## Cách đóng góp

1. Nhận một issue trên [Project Board](https://github.com/users/MoanKi-studycode/projects/1) và kéo sang `In Progress`.
2. Tạo nhánh từ `main` mới nhất, tên theo số issue:
   ```bash
   git switch main
   git pull
   git switch -c feat/11-giu-cho
   ```
3. Chạy `dotnet build -c Release` và `dotnet test -c Release` trước khi push.
4. Push nhánh, mở Pull Request có `Closes #11`, kéo issue sang `In Review`.
5. Tự xem lại toàn bộ diff và xử lý mọi nhận xét. CI xanh thì **Squash and merge**, rồi kéo issue sang `Done`.

Bị vướng thì kéo issue sang `Blocked` và ghi lý do trong issue. Không ai push thẳng vào `main`, kể cả chủ repo.
