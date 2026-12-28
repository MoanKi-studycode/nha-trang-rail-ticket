# AGENTS.md — Hướng dẫn cho thành viên dùng `agy` (Antigravity CLI)

Tài liệu đồng bộ với `CLAUDE.md`, `PRD.md` và `ARCHITECTURE.md` dành cho các thành viên khác của **Nhóm 8** đóng góp vào **GitHub Public repo** bằng mô hình **nhánh riêng → Pull Request** trên một repo chung.

## 1. Phạm vi công việc của `agy`

- **Công nghệ dự án:** C# / .NET 10 LTS (**Blazor Web App Interactive Server**) + **SQL Server** qua **Docker Compose** + tích hợp **mock** VietQR/HĐĐT.
- **Nên giao cho `agy`:**
  - Màn hình/component Blazor phụ theo đúng layout và DTO đã định nghĩa sẵn.
  - Seed dữ liệu mẫu giả (chuyến tàu SE/SNT, toa xe, chỗ ngồi T1/T2/T3, chính sách ưu đãi).
  - Unit test, validation đầu vào tiếng Việt, sửa bug giao diện nhỏ, định dạng tiền VNĐ.
  - Cập nhật tài liệu hướng dẫn cài đặt và kịch bản kiểm thử.
- **Cấm tuyệt đối:** thay đổi schema hoặc tạo migration schema. PDM tại `docs/database/pdm_nhatrangrailticket.sql` đã nộp giảng viên và đã khóa.
- **Không tự ý làm khi chưa trao đổi với trưởng nhóm / Claude:**
  - Sửa logic giữ chỗ đồng thời (`SeatReservationService`), tính tiền/snapshot, chốt ca hoặc phân quyền.
  - Sửa `.github/workflows/*`, `Dockerfile`, `docker-compose.yml` hoặc cấu hình bảo mật.

## 2. Quy tắc tối thượng: CẤM comment trong code

- **Tuyệt đối KHÔNG thêm comment** (`//`, `/* */`, `///`, `<!-- -->` giải thích) trong bất kỳ file `.cs`, `.razor`, `.js`, `.css`, `.sql` nào.
- Đặt tên hàm, biến, component tự giải thích rõ mục đích thay cho comment.
- Không giữ lại các đoạn code cũ bị comment out.

## 3. Ràng buộc chống ảo giác (Anti-Hallucination Guardrails)

1. **Đọc tài liệu thật trước khi code:** Luôn đọc `PRD.md`, `ARCHITECTURE.md`, `CLAUDE.md` và đúng file cần sửa trước khi viết dòng code đầu tiên. Không đoán tên bảng, cột, route, component hoặc hàm.
2. **Thiếu thông tin thì hỏi:** Nếu Issue chưa rõ hoặc khác với `PRD.md`/`ARCHITECTURE.md`, dừng lại hỏi trưởng nhóm — không tự bịa field hay hành vi ngầm.
3. **Không sửa ngoài phạm vi:** Chỉ sửa các file thuộc Issue được giao. Không tự cài thêm NuGet package mới khi chưa được duyệt.
4. **Bắt buộc kiểm chứng bằng lệnh thật:** Trước khi báo xong, phải chạy `dotnet build -c Release` và `dotnet test -c Release` và xác nhận xanh 100% trong output thực tế.
5. **Không dùng dữ liệu thật:** Vì repo để **Public**, tuyệt đối không commit `.env`, mật khẩu thật, số CCCD thật, số điện thoại thật hay thông tin tài khoản ngân hàng thật.

## 4. Quy trình Nhánh & Pull Request

1. Nhận lời mời collaborator rồi clone repo chung của nhóm về máy (chỉ làm một lần).
2. Trước mỗi Issue mới, cập nhật `main` rồi tạo nhánh riêng:
   ```bash
   git switch main
   git pull
   git switch -c feat/<so-issue>-<mo-ta-ngan>
   ```
3. Kiểm tra trước khi push:
   ```bash
   dotnet format
   dotnet build -c Release
   dotnet test -c Release
   bash .github/scripts/check-repository.sh
   git diff --stat
   ```
4. Push nhánh lên repo chung, mở **Pull Request** vào `main`, tiêu đề theo Conventional Commits (ví dụ `feat: giữ chỗ 10 phút`, sai thì CI báo lỗi), kèm:
   - `Closes #<so-issue>`
   - Danh sách file thay đổi + ảnh chụp màn hình (nếu có UI).
   - Xác nhận **không có comment trong code**, không lộ secrets, `dotnet build` và `dotnet test` đã pass.
5. Tự xem lại toàn bộ diff theo "Trọng tâm khi review PR" trong `CLAUDE.md`; sửa hoặc trả lời mọi nhận xét rồi mới resolve. CI xanh thì tự **Squash and merge**.

## 5. Prompt mẫu an toàn khi giao việc cho `agy`

> "Đọc `CLAUDE.md`, `AGENTS.md`, `PRD.md` và `ARCHITECTURE.md`. Làm Issue `#<số>` trên nhánh `feat/<số>-<tên>`. Chỉ sửa trong `<thư mục/file>`. Tuyệt đối không viết comment trong code, không đoán tên bảng/cột/API chưa đọc thực tế, không tự thêm NuGet package. Chạy `dotnet build -c Release` và `dotnet test -c Release` trước khi báo hoàn thành."
