# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

**Dự án:** Hệ thống Quản lý bán vé xe lửa Ga Nha Trang (Nhóm 8).

Tài liệu điều phối cho agent chính **Claude Code**. Mọi yêu cầu sản phẩm và kiến trúc chi tiết nằm tại `PRD.md` và `ARCHITECTURE.md` — **phải đọc hai file đó trước khi bắt đầu mỗi Phase/Feature**.

## 1. Quyết định kỹ thuật đã chốt

- **Nền tảng & ngôn ngữ:** C# / **.NET 10 LTS** (Clean Architecture 4 tầng trong `NhaTrangRailTicket.sln`).
- **Giao diện:** **Web nội bộ** bằng **ASP.NET Core Blazor Web App (Interactive Server)**, hỗ trợ **đặt vé theo từng toa tàu** (hiển thị sơ đồ ghế/giường theo `ViTriTang` T1/T2/T3 và cập nhật trạng thái real-time giữa các quầy).
- **CSDL & môi trường chạy:** **SQL Server** triển khai bằng **Docker Compose** (`docker-compose.yml` gồm `sqlserver` + `web`).
- **Tích hợp ngoài:** **Giả lập (mock)** qua `IPaymentGateway` (`MockPaymentGateway` cho VietQR) và `IInvoiceService` (`MockInvoiceService` cho mã tra cứu HĐĐT).
- **GitHub Repository:** **Public repo** — 4 thành viên là **collaborator** trên một repo chung, làm việc trên nhánh riêng và mở **Pull Request** vào `main`. Không dùng fork.

## 2. Quy tắc tối thượng: CẤM comment trong code

- **Tuyệt đối KHÔNG viết comment** (`//`, `/* */`, `///`, `<!-- -->` giải thích) trong mọi file mã nguồn (`.cs`, `.razor`, `.js`, `.css`, `.sql`) do agent tạo mới hoặc chỉnh sửa.
- Tự làm rõ ý nghĩa bằng **tên class, method, biến, DTO, enum rõ ràng** và tách hàm nhỏ gọn.
- Ngoại lệ duy nhất: directive bắt buộc của trình biên dịch/linter (ví dụ `#nullable enable`, `@page`, `@inject`, `@using`) hoặc chú thích pháp lý trong `LICENSE`.
- Nếu sửa file cũ có comment thừa do agent trước để lại trong phạm vi task, xóa luôn comment đó để giữ code sạch.

## 3. Ràng buộc chống ảo giác (Anti-Hallucination Guardrails)

1. **Đọc trước khi sửa:** Trước khi tạo hoặc sửa bất kỳ tính năng nào, bắt buộc đọc trực tiếp `PRD.md`, `ARCHITECTURE.md`, schema/migration và file code liên quan. Không đoán tên file, bảng, cột, method, route hoặc NuGet package chưa kiểm chứng.
2. **Không tự bịa nghiệp vụ:** Nếu yêu cầu còn thiếu hoặc mâu thuẫn với `PRD.md`/`ARCHITECTURE.md`, **DỪNG và hỏi người dùng** trước khi code. Không tự bịa field CSDL, API ngoài hay logic tính tiền ngầm.
3. **1 bước nhỏ = 1 kiểm chứng thật:** Sau mỗi thay đổi, chạy lệnh kiểm chứng thật (`dotnet build`, `dotnet test`, `docker compose config`) và chỉ báo cáo kết quả đã thấy trong output của turn hiện tại. Cấm nói "đã pass" khi chưa chạy.
4. **Không tự mở rộng phạm vi (No Scope Creep):** Chỉ chạm vào file phục vụ Issue hiện tại. Không tự thêm framework, thư viện hoặc refactor toàn repo khi không được yêu cầu.
5. **Trung thực khi lỗi:** Nếu lệnh build/test/docker lỗi, trích nguyên nhân gốc từ output thật và sửa tận gốc; không che lỗi bằng `catch` rỗng hay tắt test/warning.

## 4. Tóm tắt CSDL lõi & quy tắc nghiệp vụ

- **PDM ĐÃ KHÓA:** `docs/database/pdm_nhatrangrailticket.sql` đã nộp giảng viên và là nguồn sự thật duy nhất về CSDL. Cấm thêm, sửa, xóa bảng, cột, kiểu dữ liệu, ràng buộc, index hay trigger. Thiếu gì thì xử lý ở tầng Application hoặc hỏi người dùng.
- Trạng thái chỉ dùng đúng giá trị trong các `CHECK` của PDM. `VETAU` không có trạng thái "Hết hạn": vé giữ tạm quá hạn chuyển sang `Đã hủy`.

- **10 bảng PDM gốc:** `CHUYENTAU`, `TOAXE`, `CHONGOI`, `CHINHSACH_UUDAI`, `HANHKHACH`, `NHANVIEN`, `CATRUC`, `GIAODICH_TT`, `VETAU`, `BIENBAN_DOITRA`.
- **Phần kỹ thuật đã có sẵn trong PDM:**
  - `NHANVIEN`: `TenDangNhap`, `MatKhauHash`, `SoLanSaiMatKhau`, `BiKhoaDen`.
  - `CHONGOI`: `GiuTamHetHan`, `RowVersion`.
  - `BIENBAN_DOITRA`: `MaVeMoi` (FK nullable → `VETAU.MaVe`).
  - Bảng `NHATKY_HETHONG` (`AuditLog`).
  - Filtered Unique Index `UX_VETAU_ActiveSeat` trên `VETAU(MaChuyenTau, MaCho) WHERE TrangThaiVe IN (N'Giữ tạm', N'Đã in')`.
- **Quy tắc bắt buộc:** `BR-ASIS-01` (định danh hành khách), `BR-ASIS-02` (chống bán trùng ghế), `BR-ASIS-03` (snapshot giá bất biến), `BR-ASIS-04` (tối đa 1 biên bản đổi/trả cho mỗi vé), `BR-ASIS-05` (khóa giao dịch khi chốt ca).
- **Quy tắc bổ sung đã chốt:** `BR-APP-01` đến `BR-APP-08` trong `PRD.md` (POS, hoàn tiền, đổi vé, từ chối biên bản, điều kiện chốt ca, hạn đổi/trả vé, hạn bán vé, phôi hỏng).

### Luồng nghiệp vụ xuyên tầng (cần nắm trước khi sửa giữ chỗ, thanh toán, đổi trả hoặc ca)

- **Phụ thuộc:** `Domain` ← `Application` ← `Infrastructure`; `Web` là Composition Root. Interface tích hợp đặt ở `Application/Abstractions`, cài đặt ở `Infrastructure`. File `.razor` không truy vấn EF Core trực tiếp. Trang mặc định render tĩnh (để đăng nhập cookie hoạt động); trang cần tương tác tự khai báo `@rendermode InteractiveServer`.
- **Giữ chỗ và lập vé là hai bước:** `SeatReservationService` chỉ cập nhật `CHONGOI` và trả `RowVersion` mới làm bằng chứng sở hữu chỗ. `TicketIssuingService` chỉ tạo `VETAU` khi đã có hành khách, ưu đãi và giá, với `RowVersion` khớp và chưa quá `GiuTamHetHan`. Lập vé không gia hạn giữ chỗ.
- **Giữ nhiều chỗ:** được tất cả hoặc không chỗ nào; ghế bị từ chối nằm trong `SeatHoldResult.UnavailableSeatIds`. Không đưa `RowVersion` vào sự kiện hay sơ đồ ghế, vì đó là bằng chứng sở hữu chỗ của quầy đang giữ.
- **Thứ tự khóa:** cập nhật `CHONGOI` trước rồi mới tới `VETAU`. service nào cần khóa thì theo thứ tự `CATRUC` → `CHONGOI` → `VETAU`, dùng `RowLocks`. Lập vé và thanh toán phải khóa dòng `CHONGOI`, nếu không vé mới có thể lọt qua lúc ghế đang bị nhả.
- **Thanh toán QR hai bước:** `CreateTransferRequestAsync` tạo mã `MOCK-...` theo tổng tiền, nhân viên xác nhận đã nhận tiền thì gọi `PayAsync` với mã đó. `MockPaymentGateway` giữ mã trong bộ nhớ, khởi động lại web thì phải tạo mã mới.
- **PDF thẻ lên tàu:** `BoardingPassService` lấy dữ liệu, `QuestPdfTicketGenerator` vẽ bằng font Lato đi kèm QuestPDF nên không cần cài font trong container. Dùng một mẫu chung cho `BM-01`/`BM-02` vì repo chưa có mẫu gốc. QuestPDF chạy theo giấy phép Community mà trưởng nhóm đã đồng ý.
- **Vé mới của biên bản đổi vé** được thu tiền khi Trực ban duyệt (`BR-APP-03`). `PaymentService` từ chối vé đang nằm ở `MaVeMoi` của biên bản `Chờ duyệt`. `TicketPaymentRecorder` là chỗ duy nhất tạo `GIAODICH_TT`, dùng chung cho bán vé và đổi vé.
- **Đổi/trả vé:** `TicketExchangeReturnService` dành cho NV bán vé (lập biên bản, thay vé mới, xác nhận cách thu tiền), `ExchangeReturnApprovalService` dành cho Trực ban (duyệt, từ chối). PDM không có cột cho phương thức thu tiền lúc chờ duyệt, nên lưu ở `NHATKY_HETHONG` với hành động `Xác nhận thu tiền đổi vé`; khi duyệt đọc dòng mới nhất và phải khớp `MaVeMoi`. Không xóa hay đổi định dạng các dòng này.
- **Chuyến đã khởi hành:** mọi bước bán vé và đổi/trả vé kiểm tra qua `TripDepartureGuard` (`BR-APP-06`, `BR-APP-07`), theo `NgayKhoiHanh` + `GioXuatPhat` giờ Việt Nam, không dựa vào `TrangThaiChuyen`.
- **Chống bán trùng:** transaction + `RowVersion` là lớp chính, `UX_VETAU_ActiveSeat` (bắt lỗi SQL `2601`/`2627`) là lớp chặn cuối. `SeatHoldExpiryService` quét mỗi 30 giây để nhả ghế quá hạn, nhưng khi giữ chỗ vẫn phải tự kiểm tra `GiuTamHetHan`.
- **Kiểm tra quyền trong service:** gọi `ICurrentEmployeeAccessor.RequireRoleAsync(...)` ở đầu thao tác nghiệp vụ; sai vai trò thì ném `UnauthorizedAccessException`.
- **Lỗi nghiệp vụ:** ném `BusinessRuleException` với mã trong `BusinessError` và thông báo tiếng Việt hiển thị được cho nhân viên; dữ liệu nhập sai thì ném `ValidationException` của FluentValidation.
- **Giao diện:** `WebPipeline` gom toàn bộ cấu hình middleware, dùng chung cho `Program.cs` và test trang (`WebTestSite`). Menu theo vai trò khai báo ở `RoleMenu`. Màu dùng biến CSS trong `app.css`, không thêm thư viện CSS. `RequiresAspNetWebAssets` trong file `.csproj` của `Web` là bắt buộc: thiếu nó thì image Docker không có `blazor.web.js` và trang tương tác không chạy.
- **Trang `/trips`:** render tĩnh, chuyến và toa đang chọn nằm trên URL (`chuyen`, `toa`; thiếu thì chọn tàu đầu tiên và toa đầu tiên còn chỗ, giá trị sai thì không chọn gì) nên chuyển trang bằng enhanced navigation của Blazor. Chỉ phần `SeatDesk` chạy Interactive Server và phải luôn được render ở cùng một vị trí, để chỗ đang giữ không mất khi đổi toa hay đổi chuyến. `CarriageSeatMap` đăng ký `SeatStateNotifier` trước rồi mới tải sơ đồ, trạng thái từ sự kiện luôn đè lên dữ liệu đã tải. `ReservedSeatStore` lưu chỗ đang giữ (kèm `RowVersion`, đã mã hóa) trong session storage của tab, tách theo nhân viên. Không chọn ngày thì ẩn chuyến đã khởi hành. `TrainPicker` gộp tàu theo ngày và chiều đi, `TrainConsist` vẽ đầu máy bên phải và toa 1 sát đầu máy, `CarriageLayout` tính vị trí ghế và khoang giường, `SeatCell` vẽ một chỗ. PDM không có giờ đến nên trang chỉ hiện giờ đi. CSS riêng của component đặt trong file `.razor.css`.
- **Component tương tác:** kế thừa `ServerActionComponent` và gọi service qua `RunAsync`, để chặn bấm hai lần và hiện lỗi nghiệp vụ bằng `ErrorNotice`. Lỗi ngoài dự kiến để Blazor xử lý, không bắt chung.
- **Hiển thị:** tiền, ngày giờ dùng `VietnameseFormat` (`LocalTime` đổi UTC sang giờ Việt Nam), nhãn enum dùng `VietnameseLabels`. Kiểu bảng, nút, thông báo dùng chung nằm trong `app.css`.
- **Bán vé trên `/trips`:** `SeatDesk` đi theo ba bước: nhập hành khách (`PassengerForm`), thu tiền (`UnpaidBooking`), biên nhận kèm link PDF (`SaleReceipt`). Vé đã lập mà chưa thu tiền đọc lại từ CSDL bằng `HeldTicketService`, nên tải lại trang không mất. `PaymentMethodForm` là khung chọn cách thu tiền dùng chung.
- **Tải PDF:** `GET /boarding-passes?ve=<MaVe>` (lặp `ve` cho nhiều vé), chỉ NV bán vé, trả 404 khi vé không in được. Tạo link bằng `BoardingPassEndpoints.BuildUrl`.
- **Mã QR:** ảnh QR trên PDF và trên màn hình thanh toán đều vẽ qua `IQrCodeRenderer`.
- **Trang `/exchanges`:** NV bán vé tra cứu vé (`TicketLookupService`), lập biên bản, xác nhận thu tiền hoặc thay vé mới; Trực ban chỉ thấy danh sách biên bản kèm nút duyệt, từ chối. Vé mới để đổi được lập ở `/trips`, chưa thu tiền, rồi chọn ở trang này. Danh sách lấy từ `ExchangeReturnQueryService`; biên bản bị từ chối đã xóa theo `BR-APP-04` nên không còn trong danh sách, chỉ còn trong `NHATKY_HETHONG`.
- **Trang `/shifts`:** ca đang xem nằm trên URL (`ca`), mặc định là ca đang mở đầu tiên. Dữ liệu tải lúc prerender được giữ lại bằng `[PersistentState]` để không tải hai lần.
- **Vé đã bán trong ca:** `ShiftTicketService` chỉ trả vé đã thu tiền trong ca của chính NV bán vé, kể cả vé đã hủy hoặc hỏng phôi. Kế toán không xem danh sách này vì có tên hành khách.
- **Phôi hỏng:** `DamagedTicketService` (Trực ban, trang `/damaged-tickets`) lưu vé cũ `Phôi hỏng` trước rồi mới thêm vé thay thế, vì `UX_VETAU_ActiveSeat` chỉ cho một vé hiệu lực trên một chỗ. Vì vậy một `GIAODICH_TT` có thể có tổng giá vé lớn hơn số tiền: tính tiền phải dựa vào `GIAODICH_TT`, không cộng từ `VETAU`. Tìm vé theo mã dùng chung `TicketSearch`.
- **Trang `/audit-log`:** Trực ban xem `NHATKY_HETHONG` qua `AuditLogQueryService`, chỉ đọc, render tĩnh, điều kiện lọc và số trang nằm trên URL. Thêm hành động mới thì khai báo ở `AuditLog`, thêm vào `AuditLogQueryService.Actions`, và thêm nhãn cột ở `AuditLogFormat`.
- **Đăng nhập:** form POST tới `/auth/login` (`userName`, `password`, `returnUrl`) và `/auth/logout`, bắt buộc có antiforgery token; đăng nhập lỗi quay về `/login?error=<LoginStatus>`. Trang nghiệp vụ gắn `[Authorize(Policy = AuthorizationPolicies.Require...)]`.
- **Truy cập dữ liệu trong service:** lấy `IAppDbContext` từ `IAppDbContextFactory`, mỗi thao tác một context, vì circuit Blazor sống lâu và có thể chạy nhiều thao tác cùng lúc.
- **Real-time:** `SeatStateNotifier` là singleton in-memory phát sự kiện cho các circuit Blazor, nên chỉ đúng khi chạy một container `web`.
- **`CATRUC` là điểm khóa chung:** thanh toán, duyệt biên bản và chốt ca phải khóa cùng dòng `CATRUC` trong transaction.
- **Ca trực:** `ShiftService` để NV bán vé mở ca, Kế toán đối soát và chốt ca. Mọi số tổng của ca lấy từ `ShiftCalculations.CalculateTotalsAsync`. Khoảng thời gian của ca tính cả hai đầu, nên ca kế tiếp luôn bắt đầu sau `GioKetThuc` của ca trước ít nhất 1 giây. `SoLuongVeHong` đếm vé `Phôi hỏng` có giao dịch thuộc ca.
- **Tiền hoàn không phải giao dịch:** lưu ở `BIENBAN_DOITRA.SoTienHoanTra`, không tạo `GIAODICH_TT` âm. Tiền `POS` tính bằng `SUM`, không có cột trong `CATRUC`.
- **Thời gian:** `datetime2` lưu UTC; ngày/giờ khởi hành theo giờ Việt Nam.

## 5. Bảo mật cho Public Repo & Git Workflow (Phase 0)

- **Tuyệt đối không commit** `.env`, mật khẩu SQL Server thật, connection string thật, token, khóa ký hay dữ liệu cá nhân thật (`CCCD`, số điện thoại thật). Chỉ commit `.env.example` và seed dữ liệu giả.
- **Nhánh `main` được bảo vệ:** cấm push thẳng; mọi thay đổi đi qua Pull Request từ nhánh trong repo chung về `main`, bắt buộc CI xanh và xử lý xong mọi thảo luận trên PR. Không bắt buộc người approve và không dùng GitHub Copilot review: người làm PR tự kiểm tra toàn bộ diff rồi squash merge.
- **Conventional Commits:** `feat:`, `fix:`, `refactor:`, `test:`, `docs:`, `chore:`, `db:`.
- **Chỉ có một migration schema** (`InitialCreate`) khớp 100% với PDM. Sau khi merge vào `main`, không sửa và không tạo thêm migration schema.
- **Trọng tâm khi review PR:** lệch PDM, transaction giữ chỗ/thanh toán, công thức tiền, sửa giao dịch của ca đã chốt, thiếu kiểm tra vai trò ở server, lộ secrets.

## 6. Lệnh chuẩn

**Hiện trạng:** xong Issue `#1` đến `#24` và `#51` đến `#56`: Domain, `AppDbContext`, migration `InitialCreate`, seed dữ liệu demo, đăng nhập và phân quyền phía server, tra cứu chuyến/toa/chỗ, giữ chỗ 10 phút, kiểm tra hành khách, tính giá, lập vé, thanh toán giả lập, PDF thẻ lên tàu, đổi/trả vé, mở ca và chốt ca. Đã có layout chung, menu theo vai trò, trang `/login`, trang chính, trang `/trips` (tìm chuyến, chọn toa, giữ chỗ trên sơ đồ real-time, lập vé, thu tiền, tải PDF), trang `/exchanges` (lập biên bản đổi/trả vé, duyệt, từ chối), trang `/shifts` (mở ca, vé đã bán, đối soát, chốt ca), trang `/damaged-tickets` (ghi phôi hỏng) và trang `/audit-log` (nhật ký hệ thống). `Web` tự chạy migration khi khởi động ở môi trường `Development` và `Demo`, nên `dotnet run` cần có SQL Server. Xóa `.gitkeep` khi thư mục đã có file thật, và cập nhật đoạn này.

- Khi thêm project: tạo bằng `dotnet new <template> -f net10.0`, xóa comment mà template sinh ra, rồi chạy `dotnet sln NhaTrangRailTicket.sln add --include-references false <file.csproj>`. Chiều tham chiếu giữa các tầng được kiểm tra bởi `ProjectReferenceTests`.
- Docker: chép `.env.example` thành `.env`, điền cùng một mật khẩu mạnh vào hai dòng (tránh `$` và `;`), rồi chạy `docker compose up --build -d --wait`. Web ở `http://localhost:8080` (kiểm tra sức khỏe tại `/healthz`), SQL Server chỉ mở trên `127.0.0.1:1433`. Mật khẩu `sa` được ghi vào volume ở lần chạy đầu, đổi `.env` sau đó không đổi mật khẩu này.
- Chạy từ máy (ngoài Docker) thì đặt biến môi trường `ConnectionStrings__DefaultConnection` với `Server=127.0.0.1,1433`, vì tên `sqlserver` trong `.env` chỉ dùng được bên trong Compose.
- Mã loại toa: `TOAXE.LoaiToa` lưu mã (`NML`, `BnL`, `AnL`, `HC`, `CV`), tên và ký hiệu `NML56` lấy từ `QuyTacToaXe`. CSDL tạo trước bản 1.1.0 còn giá trị cũ như `Khoang 4`, hàm này trả lại nguyên văn. Khoang giường suy ra từ thứ tự `SoCho`, mỗi khoang có hai giường mỗi tầng.
- Dữ liệu mẫu: mỗi lần `Web` khởi động ở `Development`/`Demo`, mác tàu nào không còn chuyến cách ít nhất 2 ngày thì `DemoDataSeeder` thêm chuyến mới chạy sau 7 ngày, mã dạng `SE2-270109`. Chuyến đầu tiên có mã trùng mác tàu (`SE2`), test phụ thuộc vào mã này.
- `IntegrationTests` cần biến môi trường `NTRT_TEST_SQLSERVER` (connection string tới SQL Server, không cần `Database`); thiếu biến này thì test bị bỏ qua. CI tự bật SQL Server từ `docker-compose.yml` nên chạy đủ các test này. Mỗi test tự tạo và xóa CSDL tạm `NTRT_Test_*`. `SchemaMatchesPdmTests` so CSDL tạo từ migration với CSDL tạo từ file PDM.
- `SourceRuleTests` làm hỏng build khi có comment trong mã nguồn, có SQL ghép từ chuỗi (`FromSqlRaw`, `SqlCommand`...) hoặc trang nghiệp vụ thiếu `[Authorize]`. `FullShiftTests` chạy liền một ca: giành chỗ, bán, trả, đổi, từ chối, đối soát, chốt ca.
- Giá trị trạng thái tiếng Việt trong CSDL chỉ khai báo ở `DatabaseValues`; code nghiệp vụ dùng enum trong `Domain/Enums`.
- CI (`.github/workflows/dotnet-ci.yml`) chạy song song sáu bước cho mỗi PR: `repository-rules` (PDM, một migration, secret, tiêu đề PR theo Conventional Commits), `code-format`, `vulnerable-packages`, `unit-tests`, `integration-tests`, `docker-smoke`. Check bắt buộc `build-test` chỉ xanh khi cả sáu bước thành công, nên thêm bước mới thì phải thêm vào `needs` của nó.
- Trước khi push, chạy `dotnet format` và `bash .github/scripts/check-repository.sh`.
- **Phát hành:** gắn tag `v<major>.<minor>.<patch>` lên commit của `main` đã xanh CI, ghi chú viết bằng tiếng Việt. Trước đó chụp lại ảnh trong `docs/images` nếu giao diện đã đổi, bằng một bản Compose tạm (`-p <tên khác>`, cổng khác) để không đụng dữ liệu demo.
- Thư mục `setup/` là công cụ cục bộ của trưởng nhóm, nằm trong `.gitignore`; không commit.

```bash
(cd docs/database && sha256sum --check pdm_nhatrangrailticket.sql.sha256)

dotnet restore
dotnet build --no-restore -c Release
dotnet test --no-build -c Release --verbosity normal
dotnet test tests/NhaTrangRailTicket.UnitTests -c Release --filter "FullyQualifiedName~<TenClassHoacTenTest>"
docker compose config
docker compose up --build -d

dotnet ef migrations has-pending-model-changes \
  --project src/NhaTrangRailTicket.Infrastructure \
  --startup-project src/NhaTrangRailTicket.Web

dotnet ef database update \
  --project src/NhaTrangRailTicket.Infrastructure \
  --startup-project src/NhaTrangRailTicket.Web
```

## 7. Phối hợp với `AGENTS.md` (`agy`)

- **Claude (agent chính):** Thiết lập Phase 0 (CI, templates, docs), kiến trúc Clean Architecture, EF Core migrations, đặt vé theo toa & kiểm soát đồng thời, tính tiền/đổi trả/chốt ca, bảo mật và hỗ trợ review PR.
- **`agy` (thành viên khác):** Màn hình UI phụ, seed dữ liệu mẫu giả, viết unit test/validator, sửa bug nhỏ, cập nhật tài liệu trên **nhánh riêng**.
- Trước khi hoàn thành mỗi PR, đảm bảo 100% file mới/sửa **không có comment trong code** và tuân thủ `PRD.md` + `ARCHITECTURE.md`.