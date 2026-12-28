# ISSUES.md — Danh sách GitHub Issues cho Nhóm 8 (Clean Architecture)

Tài liệu backlog chuẩn để tạo trực tiếp **GitHub Issues** (hoặc dùng `gh issue create`) cho dự án **Hệ thống Quản lý bán vé xe lửa Ga Nha Trang** (Clean Architecture + .NET 10 LTS + Blazor Interactive Server + SQL Server + Docker Compose).

## Quy ước nhãn (Labels) & phân công

- **Agent phụ trách:** `agent:claude` (kiến trúc, DB/migration, concurrency, bảo mật, review PR), `agent:agy` (UI phụ, seed data, unit test, tài liệu, bug nhỏ).
- **Phase:** `phase-0-github`, `phase-1-foundation`, `phase-2-core`, `phase-3-ui`, `phase-4-qa-release`.
- **Loại:** `feat`, `fix`, `db`, `test`, `docs`, `chore`, `security`.
- **Luật vàng:** Mọi thành viên là collaborator trên repo chung → tạo nhánh theo đúng mã Issue → mở Pull Request về `main` → CI xanh, xử lý xong nhận xét → squash merge. PDM đã khóa, không đổi schema. Không viết comment trong code.

---

## Phase 0 — Khởi tạo & quản lý dự án trên GitHub

### `#1` — Thiết lập repo Public, cấu trúc chuẩn & file tài liệu nền
- **Labels:** `phase-0-github`, `chore`, `docs`, `agent:claude`
- **Phụ thuộc:** Không
- **Phạm vi:** Đẩy `README.md`, `LICENSE`, `.gitignore` (.NET + `.env`), `.env.example`, `PRD.md`, `ARCHITECTURE.md`, `CLAUDE.md`, `AGENTS.md`, `ISSUES.md`, `SECURITY.md`, `docs/database/pdm_nhatrangrailticket.sql`.
- **Tiêu chí hoàn thành:** Repo Public hiển thị mô tả ngắn, topics (`dotnet`, `csharp`, `blazor`, `sql-server`, `clean-architecture`), không có file bí mật hay dữ liệu thật.

### `#2` — Cấu hình bảo vệ nhánh `main`, CI & Templates
- **Labels:** `phase-0-github`, `security`, `chore`, `agent:claude`
- **Phụ thuộc:** `#1`
- **Phạm vi:** Tạo `.github/workflows/dotnet-ci.yml` (`dotnet restore`, `dotnet build -c Release`, `dotnet test -c Release`), PR template và Issue templates; tạo Ruleset cho `main` (bắt buộc PR, 0 approval, phải resolve thảo luận, chặn force push và xóa nhánh, không có bypass), bật Secret Scanning & Dependabot alerts. Ruleset bắt buộc check `build-test`; khi chưa có solution, CI chỉ kiểm tra file PDM không bị thay đổi.
- **Tiêu chí hoàn thành:** Push thử trực tiếp vào `main` bị chặn, kể cả với tài khoản chủ repo; mở PR thử thì workflow được kích hoạt.

### `#3` — Thiết lập GitHub Project Board & hướng dẫn làm việc theo nhánh cho 4 thành viên
- **Labels:** `phase-0-github`, `docs`, `agent:agy`
- **Phụ thuộc:** `#1`, `#2`
- **Phạm vi:** Tạo Project Board (`Backlog`, `In Progress`, `In Review`, `Blocked`, `Done`), tạo nhãn chuẩn, mời các thành viên làm collaborator quyền Write và hướng dẫn quy trình nhánh → Pull Request.
- **Tiêu chí hoàn thành:** Đủ 4 thành viên push được nhánh thử, mở được PR và nhận Issue đầu tiên trên Board.

---

## Phase 1 — Khung Clean Architecture, CSDL & Docker Compose

### `#4` — Khởi tạo solution Clean Architecture 4 tầng & 2 project test
- **Labels:** `phase-1-foundation`, `chore`, `agent:claude`
- **Phụ thuộc:** `#2`
- **Phạm vi:** Tạo `NhaTrangRailTicket.sln` với `Domain`, `Application`, `Infrastructure`, `Web`, `UnitTests`, `IntegrationTests` đúng sơ đồ tại `ARCHITECTURE.md`; cấu hình references đúng chiều phụ thuộc.
- **Tiêu chí hoàn thành:** `dotnet build -c Release` và `dotnet test -c Release` chạy xanh trên CI.

### `#5` — Cài đặt `Dockerfile` & `docker-compose.yml` (Web + SQL Server)
- **Labels:** `phase-1-foundation`, `chore`, `agent:claude`
- **Phụ thuộc:** `#4`
- **Phạm vi:** Multi-stage `Dockerfile` (.NET 10 SDK/runtime), `docker-compose.yml` gồm `sqlserver` (named volume + healthcheck) và `web` đọc connection string từ `.env`.
- **Tiêu chí hoàn thành:** `docker compose config` hợp lệ; `docker compose up --build` lên cả 2 container healthy.

### `#6` — Khai báo Entities, Enums & Domain Rules (`BR-ASIS-01..05`)
- **Labels:** `phase-1-foundation`, `feat`, `agent:claude`
- **Phụ thuộc:** `#4`
- **Phạm vi:** Tạo 10 entity lõi (`CHUYENTAU`…`BIENBAN_DOITRA`) cùng entity `NHATKY_HETHONG` và các enum trạng thái trong `Domain/`.
- **Tiêu chí hoàn thành:** Không phụ thuộc EF Core/ASP.NET; build sạch, không có comment trong code.

### `#7` — Cấu hình EF Core Fluent API, Migration đầu tiên & Ràng buộc SQL
- **Labels:** `phase-1-foundation`, `db`, `agent:claude`
- **Phụ thuộc:** `#5`, `#6`
- **Phạm vi:** Tạo một migration `InitialCreate` khớp 100% `docs/database/pdm_nhatrangrailticket.sql` (`NHANVIEN` auth, `CHONGOI.GiuTamHetHan`, `RowVersion`, `BIENBAN_DOITRA.MaVeMoi`, `NHATKY_HETHONG`), tạo Filtered Unique Index `UX_VETAU_ActiveSeat` và toàn bộ `CHECK` constraints trong `ARCHITECTURE.md`.
- **Tiêu chí hoàn thành:** `dotnet ef database update` chạy sạch trên SQL Server container trống; bảng, cột, kiểu dữ liệu, ràng buộc và index khớp với CSDL tạo từ file PDM.

### `#8` — Viết Seed dữ liệu mẫu giả (chuyến tàu, toa xe, chỗ ngồi, ưu đãi, tài khoản demo)
- **Labels:** `phase-1-foundation`, `db`, `feat`, `agent:agy`
- **Phụ thuộc:** `#7`
- **Phạm vi:** Seed 4 chuyến tàu (`SE2`, `SE4`, `SNT2`, `SNT4`), mỗi chuyến 3–4 toa (`Ngồi mềm`, `Khoang 4`, `Khoang 6` có `ViTriTang` T1/T2/T3), 4 chính sách ưu đãi, 3 tài khoản demo (`NV bán vé`, `Kế toán`, `Trực ban` — dùng mật khẩu giả lập băm chuẩn). Idempotent (chạy lại không nhân đôi dữ liệu).
- **Tiêu chí hoàn thành:** Khởi động lại container vẫn giữ nguyên đúng số lượng bản ghi seed; không dùng thông tin cá nhân thật.

---

## Phase 2 — Nghiệp vụ cốt lõi (Application & Infrastructure)

### `#9` — Xác thực đăng nhập, băm mật khẩu & phân quyền theo `VaiTro`
- **Labels:** `phase-2-core`, `security`, `feat`, `agent:claude`
- **Phụ thuộc:** `#7`, `#8`
- **Phạm vi:** Cài đặt `AuthService`, ASP.NET Core Cookie Auth (`HttpOnly`, `SameSite=Lax`), khóa tạm sau nhiều lần sai mật khẩu, policy `RequireSeller`, `RequireAccountant`, `RequireSupervisor`.
- **Tiêu chí hoàn thành:** Test đăng nhập đúng/sai/khóa tài khoản và chặn truy cập trái quyền pass 100%.

### `#10` — Service tra cứu chuyến tàu, danh sách toa xe & sơ đồ chỗ ngồi
- **Labels:** `phase-2-core`, `feat`, `agent:agy`
- **Phụ thuộc:** `#7`, `#8`
- **Phạm vi:** `TrainScheduleService` trong `Application/` lọc theo `GaDi`, `GaDen`, `NgayKhoiHanh`, `MacTau`; trả về danh sách toa kèm số chỗ trống và chi tiết chỗ theo từng tầng `T1/T2/T3`.
- **Tiêu chí hoàn thành:** DTO rõ ràng, có unit test lọc ngày/ga/toa trống.

### `#11` — Service giữ chỗ tạm thời 10 phút & chống bán trùng ghế (`BR-ASIS-02`)
- **Labels:** `phase-2-core`, `feat`, `security`, `agent:claude`
- **Phụ thuộc:** `#7`, `#10`
- **Phạm vi:** `SeatReservationService` chạy trong `Transaction` + `RowVersion`, chỉ cập nhật `CHONGOI` (chưa tạo `VETAU`), chuyển vé `Giữ tạm` quá hạn sang `Đã hủy`, phát sự kiện qua `SeatStateNotifier` và `SeatHoldExpiryService` quét mỗi 30 giây.
- **Tiêu chí hoàn thành:** Integration test chạy 2 request giữ cùng 1 ghế đồng thời chỉ đúng 1 request thành công.

### `#12` — Service quản lý hành khách, ưu đãi & tính giá snapshot (`BR-ASIS-01`, `BR-ASIS-03`)
- **Labels:** `phase-2-core`, `feat`, `agent:agy`
- **Phụ thuộc:** `#6`, `#7`
- **Phạm vi:** `PassengerService`, `PricingService`, FluentValidation kiểm tra CCCD/Hộ chiếu/Ngày sinh trẻ em và tính `GiaVeGoc`, `TienGiamGia`, `ThanhTien` bằng kiểu `decimal`.
- **Tiêu chí hoàn thành:** Unit test đầy đủ cho 4 mức ưu đãi và biên làm tròn tiền VNĐ.

### `#13` — Mock Payment Gateway, Mock Invoice & thanh toán nhiều vé theo đoàn
- **Labels:** `phase-2-core`, `feat`, `agent:claude`
- **Phụ thuộc:** `#11`, `#12`
- **Phạm vi:** `IPaymentGateway` → `MockPaymentGateway`, `IInvoiceService` → `MockInvoiceService`, `TicketIssuingService` tạo `VETAU` (`Giữ tạm`, sinh `ChuoiQRCode`, bắt lỗi `2601/2627`), `PaymentService` gắn 1 hoặc nhiều vé giữ tạm vào 1 `GIAODICH_TT`, cập nhật `TrangThaiVe = 'Đã in'`, `CHONGOI.TrangThaiCho = 'Đã bán'`, sinh `MaTraCuuHoaDon`.
- **Tiêu chí hoàn thành:** Thanh toán 1 vé và đoàn 3 vé đều tạo đúng tổng tiền; giao dịch QR có mã tham chiếu `MOCK-...`; từ chối thanh toán khi giữ chỗ đã hết hạn hoặc ca đã chốt.

### `#14` — Xuất PDF thẻ lên tàu kèm mã QR (`BM-01`, `BM-02`)
- **Labels:** `phase-2-core`, `feat`, `agent:agy`
- **Phụ thuộc:** `#13`
- **Phạm vi:** `QuestPdfTicketGenerator` kết hợp `QRCoder` xuất file PDF thẻ lên tàu rõ nét, hiển thị đầy đủ hành khách, chuyến, toa, ghế/tầng, giá snapshot và mã QR.
- **Tiêu chí hoàn thành:** Sinh được file PDF hợp lệ, không lỗi font tiếng Việt có dấu.

### `#15` — Service đổi / trả vé & phê duyệt biên bản `BM-04` (`BR-ASIS-04`, `BR-APP-02..04`)
- **Labels:** `phase-2-core`, `feat`, `agent:claude`
- **Phụ thuộc:** `#13`
- **Phạm vi:** `TicketExchangeReturnService` kiểm tra ràng buộc 1 vé tối đa 1 biên bản, tính `SoTienKhauTru` và `SoTienHoanTra`, liên kết `MaVeMoi` khi đổi vé, duyệt và từ chối theo `BR-APP-02..04`, ghi `NHATKY_HETHONG`.
- **Tiêu chí hoàn thành:** Unit/integration test pass cho cả luồng trả vé, đổi vé và từ chối tạo biên bản thứ 2 trên cùng `MaVe`; biên bản bị từ chối được lưu nhật ký và vé lập lại được biên bản mới.

### `#16` — Service mở ca, tổng hợp doanh thu & chốt ca đối soát (`BR-ASIS-05`, `BR-APP-01`, `BR-APP-05`)
- **Labels:** `phase-2-core`, `feat`, `agent:claude`
- **Phụ thuộc:** `#13`
- **Phạm vi:** `ShiftService` xử lý mở ca (`MaNV_KeToan = NULL`), tính tổng tiền mặt/chuyển khoản/POS/tiền hoàn/phôi hỏng, Kế toán đối soát `GIAODICH_TT` và chốt ca khóa sửa đổi giao dịch.
- **Tiêu chí hoàn thành:** Test chứng minh không thể thêm/sửa giao dịch vào ca đã chốt, không chốt được ca còn biên bản `Chờ duyệt`, và tiền mặt bàn giao = thu - hoàn.

---

## Phase 3 — Giao diện Web nội bộ Blazor (Đặt vé theo toa tàu)

### `#17` — Layout chung, điều hướng theo vai trò & trang Đăng nhập
- **Labels:** `phase-3-ui`, `feat`, `agent:agy`
- **Phụ thuộc:** `#9`
- **Phạm vi:** `MainLayout.razor`, thanh menu lọc theo `VaiTro`, trang `/login` thông báo lỗi tiếng Việt rõ ràng.
- **Tiêu chí hoàn thành:** Đăng nhập 3 vai trò thấy đúng menu được phép.

### `#18` — Màn hình tra cứu chuyến tàu & chọn toa xe
- **Labels:** `phase-3-ui`, `feat`, `agent:agy`
- **Phụ thuộc:** `#10`, `#17`
- **Phạm vi:** Trang `/trips` tìm kiếm theo ga đi/đến/ngày/mác tàu, danh sách toa dạng thẻ ngang kèm `SoToa`, `LoaiToa`, số chỗ trống.
- **Tiêu chí hoàn thành:** Chọn chuyến tải đúng danh sách toa và chuyển mượt sang sơ đồ chỗ.

### `#19` — Sơ đồ chỗ ngồi theo từng toa (T1/T2/T3) & đồng bộ real-time
- **Labels:** `phase-3-ui`, `feat`, `agent:claude`
- **Phụ thuộc:** `#11`, `#18`
- **Phạm vi:** Component `CarriageSeatMap.razor` hiển thị màu trạng thái `Trống / Giữ tạm (đếm ngược 10 phút) / Đã bán`, đăng ký nhận sự kiện từ `SeatStateNotifier`.
- **Tiêu chí hoàn thành:** Mở 2 tab trình duyệt cùng 1 toa — tab 1 giữ ghế thì tab 2 đổi màu ngay lập tức.

### `#20` — Luồng lập vé, thanh toán giả lập QR & tải PDF thẻ lên tàu
- **Labels:** `phase-3-ui`, `feat`, `agent:agy`
- **Phụ thuộc:** `#12`, `#13`, `#14`, `#19`
- **Phạm vi:** Form nhập hành khách + chọn ưu đãi, hiển thị tổng tiền tự động, khung xác nhận thanh toán tiền mặt/QR mock và nút tải PDF thẻ lên tàu.
- **Tiêu chí hoàn thành:** Hoàn tất trọn luồng từ chọn ghế → thanh toán → tải PDF không lỗi console.

### `#21` — Màn hình Đổi / Trả vé & duyệt biên bản `BM-04`
- **Labels:** `phase-3-ui`, `feat`, `agent:agy`
- **Phụ thuộc:** `#15`, `#17`
- **Phạm vi:** Trang `/exchanges` cho phép tra cứu vé, nhập lý do & tỷ lệ khấu trừ, xem trước tiền hoàn và nút phê duyệt dành riêng cho `Trực ban`.
- **Tiêu chí hoàn thành:** `NV bán vé` không bấm được phê duyệt; sau duyệt trạng thái cập nhật đúng.

### `#22` — Màn hình Ca trực, đối soát thanh toán & báo cáo doanh thu
- **Labels:** `phase-3-ui`, `feat`, `agent:agy`
- **Phụ thuộc:** `#16`, `#17`
- **Phạm vi:** Trang `/shifts` mở/xem ca cho `NV bán vé`, bảng đối soát giao dịch và xác nhận chốt ca cho `Kế toán`.
- **Tiêu chí hoàn thành:** Số liệu hiển thị định dạng VNĐ chuẩn (`#,##0 đ`), khớp với tổng `GIAODICH_TT`.

---

## Phase 4 — Kiểm thử toàn diện, bảo mật & đóng gói

### `#23` — Kiểm thử hồi quy E2E & rà soát bảo mật Public Repo
- **Labels:** `phase-4-qa-release`, `test`, `security`, `agent:claude`
- **Phụ thuộc:** `#19`, `#20`, `#21`, `#22`
- **Phạm vi:** Chạy lại toàn bộ kịch bản bán vé → giữ chỗ trùng → đổi/trả → chốt ca; kiểm tra không lộ secrets/connection string, không còn comment trong code, không SQL nối chuỗi.
- **Tiêu chí hoàn thành:** `dotnet test -c Release` xanh 100%, zero cảnh báo Secret Scanning.

### `#24` — Hoàn thiện `README.md`, hướng dẫn chạy Docker & phát hành `v1.0.0`
- **Labels:** `phase-4-qa-release`, `docs`, `chore`, `agent:agy`
- **Phụ thuộc:** `#23`
- **Phạm vi:** Viết hướng dẫn chạy 1 lệnh `docker compose up --build`, liệt kê tài khoản demo giả, ảnh chụp màn hình chính, tạo tag release `v1.0.0`.
- **Tiêu chí hoàn thành:** Thành viên clone repo vào máy sạch chạy lên hệ thống thành công chỉ theo `README.md`.

---

## Phase 5 — Hoàn thiện theo PRD (`v1.1.0`)

### `#51` — Pipeline kiểm tra tự động cho mọi Pull Request
- **Phạm vi:** Tách CI thành các bước chạy song song, check `build-test` tổng hợp kết quả.
- **Tiêu chí hoàn thành:** Một bước hỏng thì không merge được PR.

### `#52` — Mã loại toa và đoàn tàu mẫu theo quy ước đường sắt
- **Phạm vi:** Toa đánh số thứ tự kèm mã loại toa (`NML56`, `BnL42`, `AnL28`, `HC`, `CV`), không đổi PDM.
- **Tiêu chí hoàn thành:** Mã toa hiện trên trang đặt vé và thẻ lên tàu; toa hàng ăn, toa công vụ không bán chỗ.

### `#53` — Thiết kế lại trang đặt vé
- **Phụ thuộc:** `#52`
- **Phạm vi:** Chọn tàu theo chiều đi, đoàn tàu đúng thứ tự toa, sơ đồ ghế có lối đi, sơ đồ giường theo khoang và tầng.
- **Tiêu chí hoàn thành:** Giữ chỗ, đếm ngược và cập nhật real-time vẫn hoạt động.

### `#54` — Xem vé đã bán trong ca
- **Phạm vi:** Nhân viên bán vé xem vé đã thu tiền trong ca của mình và in lại thẻ lên tàu.
- **Tiêu chí hoàn thành:** Không xem được vé trong ca của nhân viên khác.

### `#55` — Ghi nhận phôi vé hỏng và cấp vé thay thế
- **Phụ thuộc:** `#54`
- **Phạm vi:** Trực ban ghi nhận phôi hỏng, hệ thống lập ngay vé thay thế theo `BR-APP-08`.
- **Tiêu chí hoàn thành:** Tiền trong ca không đổi, `SoLuongVeHong` tăng 1, có dòng trong `NHATKY_HETHONG`.

### `#56` — Trang nhật ký hệ thống cho Trực ban
- **Phạm vi:** Xem `NHATKY_HETHONG`, lọc theo hành động, ngày và mã bản ghi.
- **Tiêu chí hoàn thành:** Chỉ xem, không sửa; vai trò khác nhận 403.
