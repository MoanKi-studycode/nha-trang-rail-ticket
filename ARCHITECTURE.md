# ARCHITECTURE.md — Kiến trúc Hệ thống Bán vé Xe lửa Ga Nha Trang

## 1. Tổng quan kiến trúc

Dự án áp dụng **Clean Architecture** tinh gọn trên **.NET 10 LTS (C#)** kết hợp **ASP.NET Core Blazor Web App (Interactive Server)**, **SQL Server** và **Docker Compose**.

### Lý do chọn Blazor Interactive Server
- Tối ưu cho bài toán **web nội bộ dùng C# là chính** (giảm thiểu JavaScript).
- Duy trì kết nối thời gian thực giúp **sơ đồ ghế theo từng toa tàu** đồng bộ nhanh giữa nhiều cửa vé/tab trình duyệt mà không cần tách riêng frontend/backend quá sớm.
- Dễ đóng gói vào duy nhất 1 container ứng dụng cùng 1 container SQL Server.

## 2. Cấu trúc Solution

```text
NhaTrangRailTicket.sln
├── src/
│   ├── NhaTrangRailTicket.Domain/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Rules/
│   ├── NhaTrangRailTicket.Application/
│   │   ├── Abstractions/
│   │   ├── DTOs/
│   │   ├── Services/
│   │   └── Validators/
│   ├── NhaTrangRailTicket.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── Configurations/
│   │   │   ├── Migrations/
│   │   │   └── Seed/
│   │   ├── BackgroundJobs/
│   │   ├── Integrations/
│   │   │   ├── MockPaymentGateway.cs
│   │   │   └── MockInvoiceService.cs
│   │   ├── Pdf/
│   │   └── Security/
│   └── NhaTrangRailTicket.Web/
│       ├── Components/
│       │   ├── Layout/
│       │   ├── Pages/
│       │   ├── Trips/
│       │   ├── Sales/
│       │   ├── Tickets/
│       │   ├── Exchanges/
│       │   ├── Shifts/
│       │   └── Shared/
│       ├── Formatting/
│       ├── Navigation/
│       ├── Security/
│       ├── Tickets/
│       └── Program.cs
├── tests/
│   ├── NhaTrangRailTicket.UnitTests/
│   └── NhaTrangRailTicket.IntegrationTests/
├── docs/
│   ├── database/
│   │   └── pdm_nhatrangrailticket.sql
│   └── images/
├── .github/
│   ├── scripts/
│   └── workflows/
│       └── dotnet-ci.yml
├── docker-compose.yml
├── Dockerfile
├── .env.example
├── PRD.md
├── ARCHITECTURE.md
├── CLAUDE.md
└── AGENTS.md
```

### Quy tắc phụ thuộc giữa các tầng
- `Domain` **không** phụ thuộc tầng nào khác.
- `Application` chỉ phụ thuộc `Domain` (chứa interface như `IPaymentGateway`, `IInvoiceService`, `ITicketPdfGenerator`, `IAppDbContext`).
- `Infrastructure` phụ thuộc `Application` và `Domain`.
- `Web` (Blazor Server) là Composition Root: đăng ký DI từ `Application` + `Infrastructure`, **không** viết truy vấn SQL/EF Core trực tiếp trong file `.razor`.

## 3. Thiết kế CSDL (SQL Server) — ĐÃ KHÓA

`docs/database/pdm_nhatrangrailticket.sql` là nguồn sự thật duy nhất. Nếu mô tả dưới đây khác file SQL, file SQL đúng.

### 10 bảng lõi (giữ nguyên từ PDM Nhóm 8)
`CHUYENTAU`, `TOAXE`, `CHONGOI`, `CHINHSACH_UUDAI`, `HANHKHACH`, `NHANVIEN`, `CATRUC`, `GIAODICH_TT`, `VETAU`, `BIENBAN_DOITRA`.

### Phần kỹ thuật đã có sẵn trong PDM (đưa vào migration `InitialCreate`)
1. **`NHANVIEN`:** thêm `TenDangNhap` (`nvarchar(50) UNIQUE NOT NULL`), `MatKhauHash` (`nvarchar(255) NOT NULL`), `SoLanSaiMatKhau` (`int NOT NULL DEFAULT 0`), `BiKhoaDen` (`datetime2(0) NULL`).
2. **`CHONGOI`:** thêm `GiuTamHetHan` (`datetime2(0) NULL`) và `RowVersion` (`rowversion`).
3. **`BIENBAN_DOITRA`:** thêm `MaVeMoi` (`nvarchar(20) NULL FK -> VETAU.MaVe`).
4. **Bảng `NHATKY_HETHONG`:** `Id`, `MaNhanVien`, `ThoiGian`, `HanhDong`, `TenBang`, `KhoaBanGhi`, `DuLieuCu`, `DuLieuMoi`.
5. **Kiểu thời gian & tiền tệ:** `datetime2(0)` lưu giờ UTC, `date` + `time(0)` cho ngày/giờ khởi hành theo giờ Việt Nam, `decimal(18,2)` cho tiền.

### Ràng buộc & chống bán trùng ghế (`BR-ASIS-02`)
- **Filtered Unique Index** trên bảng `VETAU`:
  ```sql
  CREATE UNIQUE INDEX UX_VETAU_ActiveSeat
  ON VETAU (MaChuyenTau, MaCho)
  WHERE TrangThaiVe IN (N'Giữ tạm', N'Đã in');
  ```
- **CHECK constraints:**
  - `TOAXE.SoToa > 0`, `TOAXE.SoLuongCho > 0`
  - `CHONGOI.SoCho > 0`, `CHONGOI.DonGiaGoc >= 0`
  - `CHINHSACH_UUDAI.TyLeGiamGia BETWEEN 0 AND 100`
  - `BIENBAN_DOITRA.TyLeKhauTru BETWEEN 0 AND 100`, `SoTienKhauTru >= 0`, `SoTienHoanTra >= 0`
  - `VETAU.GiaVeGoc >= 0`, `TienGiamGia >= 0`, `ThanhTien >= 0`, `ThanhTien = GiaVeGoc - TienGiamGia`
  - `GIAODICH_TT.SoTienThanhToan > 0`
  - `CATRUC.TongTienMatThucThu >= 0`, `TongTienChuyenKhoan >= 0`, `SoLuongVeHong >= 0`

## 4. Mô hình đặt vé theo từng toa tàu & đồng thời

1. Người dùng chọn `CHUYENTAU` → tải danh sách `TOAXE` theo `SoToa`, vẽ thành đoàn tàu có toa 1 sát đầu máy. Ký hiệu như `NML56` ghép từ `LoaiToa` và `SoLuongCho` bằng `QuyTacToaXe`; toa `HC`, `CV` không bán chỗ.
2. Chọn 1 `TOAXE` → render sơ đồ `CHONGOI`: toa ngồi xếp ghế zigzag theo `SoCho`, toa nằm chia khoang theo `ViTriTang` (`T1`, `T2`, `T3`).
3. Khi giữ chỗ, `SeatReservationService` chỉ cập nhật `CHONGOI`:
   - Mở `Database Transaction` (`IsolationLevel.ReadCommitted` kết hợp `RowVersion`).
   - Kiểm tra `TrangThaiCho == Trống` (hoặc `Giữ tạm` đã quá `GiuTamHetHan`).
   - Nếu ghế đã quá hạn mà còn `VETAU` ở `Giữ tạm`, chuyển vé cũ sang `Đã hủy` trong cùng transaction.
   - Cập nhật `TrangThaiCho`, `GiuTamHetHan`, commit; trả `RowVersion` mới cho quầy đang giữ làm bằng chứng sở hữu chỗ.
   - Phát sự kiện nội bộ qua `SeatStateNotifier` (singleton event/channel in-memory) để tất cả circuit Blazor đang mở cùng toa cập nhật trạng thái ngay lập tức.
4. Khi đã có hành khách, ưu đãi và giá, `TicketIssuingService` tạo `VETAU` (`Giữ tạm`) trong transaction:
   - Yêu cầu `RowVersion` khớp và chưa quá `GiuTamHetHan`.
   - Lấy `MaChuyenTau` từ `CHONGOI → TOAXE`, không nhận từ giao diện.
   - Sinh `ChuoiQRCode` ngay lúc tạo vé vì cột này `NOT NULL`; vé chỉ có giá trị lên tàu khi `Đã in`.
   - Bắt lỗi `2601`/`2627` từ `UX_VETAU_ActiveSeat` làm lớp chặn cuối.
5. `PaymentService` kiểm tra lại hạn giữ chỗ và trạng thái ca trong cùng transaction với thanh toán.
6. `SeatHoldExpiryService` (`BackgroundService`) chạy mỗi 30 giây: giải phóng ghế quá `GiuTamHetHan` và chuyển vé `Giữ tạm` tương ứng sang `Đã hủy`.
7. `DamagedTicketService` cấp vé thay thế cho phôi hỏng (`BR-APP-08`): khóa `CATRUC` → `CHONGOI` → `VETAU`, lưu vé cũ `Phôi hỏng` trước rồi mới thêm vé mới, để không vi phạm `UX_VETAU_ActiveSeat`. Vé mới dùng lại `GIAODICH_TT` cũ nên tổng tiền của ca không đổi.

## 5. Tích hợp giả lập (Mock Adapters)

- **`IPaymentGateway` → `MockPaymentGateway`:**
  - Sinh chuỗi VietQR mẫu và `MaThamChieuNH` giả lập theo định dạng `MOCK-YYYYMMDD-XXXXXX`.
  - Hỗ trợ nút xác nhận thủ công trên UI quầy cho mục đích demo.
- **`IInvoiceService` → `MockInvoiceService`:**
  - Sinh `MaTraCuuHoaDon` giả lập dạng `HD-MOCK-XXXXXX` khi thanh toán thành công.
- **`ITicketPdfGenerator` → `QuestPdfTicketGenerator` + `QRCoder`:**
  - Sinh file PDF thẻ lên tàu (`BM-01`/`BM-02`) kèm ảnh QR từ `ChuoiQRCode`.

## 6. Triển khai bằng Docker Compose

Hai service tối thiểu trong `docker-compose.yml`:
- **`sqlserver`**: image `mcr.microsoft.com/mssql/server:2022-latest`, gắn named volume `sqlserver_data`, cấu hình healthcheck kiểm tra sẵn sàng trước khi `web` chạy.
- **`web`**: multi-stage `Dockerfile` trên `mcr.microsoft.com/dotnet/sdk:10.0` (build) và `mcr.microsoft.com/dotnet/aspnet:10.0` (runtime), nhận `ConnectionStrings__DefaultConnection` từ `.env`, chạy migration & seed an toàn khi khởi động ở môi trường Development/Demo.
- **Bảo mật Public Repo:** `.env` nằm trong `.gitignore`; chỉ commit `.env.example` với giá trị giả. Không bao giờ hardcode mật khẩu SQL Server trong `appsettings.json`.

## 7. Bảo mật & vận hành

- Xác thực cookie ASP.NET Core với `HttpOnly`, `SameSite=Lax`, phân quyền theo policy khai báo ở `AuthorizationPolicies`; service kiểm tra lại vai trò bằng `RequireRoleAsync`.
- Băm mật khẩu bằng `PasswordHasher<T>` của ASP.NET Core.
- Duyệt, từ chối biên bản, xác nhận thu tiền đổi vé và ghi phôi hỏng đều lưu vào `NHATKY_HETHONG` trong cùng transaction. Trực ban xem ở trang `/audit-log`, chỉ đọc.
- Không dùng SQL nối chuỗi; mọi truy vấn qua EF Core hoặc parameterized SQL.
- Ghi log cấu trúc ra stdout container để xem dễ qua `docker compose logs -f web`.

## 8. Kiểm tra tự động cho Pull Request

`.github/workflows/dotnet-ci.yml` chạy song song sáu bước cho mỗi PR và mỗi lần `main` thay đổi:

| Bước | Kiểm tra |
|---|---|
| `repository-rules` | PDM không đổi, chỉ một migration, không lộ secret, tiêu đề PR theo Conventional Commits |
| `code-format` | `dotnet format` |
| `vulnerable-packages` | Thư viện NuGet có lỗ hổng đã biết |
| `unit-tests` | Build và unit test |
| `integration-tests` | Test tích hợp với SQL Server thật |
| `docker-smoke` | Dựng bằng Docker Compose, mở thử các trang |

Check `build-test` chỉ xanh khi cả sáu bước thành công, và ruleset của `main` bắt buộc check này. Chưa có bước triển khai tự động.
