# PRD.md — Hệ thống Quản lý bán vé xe lửa Ga Nha Trang (Nhóm 8)

## 1. Mục tiêu & phạm vi sản phẩm

- **Sản phẩm:** Ứng dụng **Web nội bộ** quản lý bán vé xe lửa tại quầy cho Ga Nha Trang (môn PTTK-HTTT, lớp 66.CNPM — Trường Đại học Nha Trang).
- **Công nghệ cốt lõi:** C# / .NET 10 LTS (**ASP.NET Core Blazor Web App — Interactive Server**), CSDL **SQL Server**, triển khai bằng **Docker Compose**.
- **Hình thức phân phối mã nguồn:** **GitHub Public repository** cho phép thành viên nhóm làm việc trên nhánh riêng, mở Pull Request đóng góp và giảng viên chấm điểm dễ dàng.

### Ngoài phạm vi (Out of Scope cho MVP)
- Không bán vé trực tuyến công khai cho hành khách tự đặt ngoài Internet.
- Không tích hợp cổng ngân hàng thật hoặc nhà cung cấp hóa đơn điện tử thật (chỉ dùng **giả lập / mock**).
- Không triển khai ứng dụng di động (iOS/Android) hay đồng bộ với hệ thống Đường sắt Việt Nam.

## 2. Vai trò người dùng (Actors)

| Vai trò (`NHANVIEN.VaiTro`) | Quyền chính trong hệ thống |
| :--- | :--- |
| **NV bán vé** | Mở ca trực, tra cứu chuyến tàu, chọn toa & chỗ ngồi theo sơ đồ, giữ chỗ 10 phút, lập vé, xác nhận thanh toán giả lập, in thẻ lên tàu (QR), xem lịch sử vé trong ca mình. |
| **Trực ban** | Xem toàn bộ chuyến/toa/chỗ, xử lý & phê duyệt biên bản đổi/trả vé (`BM-04`), ghi nhận phôi vé hỏng, xem nhật ký hệ thống. |
| **Kế toán** | Xem giao dịch thanh toán & doanh thu theo ca, đối soát mã tham chiếu ngân hàng (mock), xác nhận chốt ca & nhận bàn giao từ nhân viên bán vé (`BR-ASIS-05`). |

## 3. Yêu cầu chức năng (Functional Requirements)

### FR-01: Xác thực & phân quyền
- Đăng nhập bằng `TenDangNhap` và mật khẩu đã băm (`MatKhauHash`), khóa tạm tài khoản khi nhập sai vượt ngưỡng: **5 lần liên tiếp thì khóa 15 phút** (`BiKhoaDen`).
- Chỉ tài khoản có `TrangThaiLamViec = 'Đang làm việc'` được đăng nhập.
- Mọi thao tác nghiệp vụ phải kiểm tra `VaiTro` ở tầng Application/Server (không chỉ ẩn nút trên giao diện).

### FR-02: Tra cứu chuyến tàu & đặt vé theo từng toa tàu
- Tìm kiếm chuyến tàu (`CHUYENTAU`) theo `GaDi`, `GaDen`, `NgayKhoiHanh`, `MacTau` (SE, SNT...).
- Hiển thị danh sách toa xe (`TOAXE`) của chuyến đã chọn, sắp xếp theo `SoToa` kèm mã loại toa và số chỗ còn trống.
  - **Mác tàu** gồm chữ (`SE` tàu nhanh Bắc Nam, `TN` tàu thường Bắc Nam, `SNT` Sài Gòn - Nha Trang...) và số: số lẻ chạy hướng Bắc vào Nam, số chẵn chạy hướng Nam ra Bắc.
  - **Toa** đánh số thứ tự (`SoToa`) kèm mã loại toa. `LoaiToa` lưu mã loại: `NC`, `NM` (ngồi cứng, ngồi mềm), `NCL`, `NML` (có điều hòa), `Bn`, `BnL` (nằm cứng, khoang 6 giường 3 tầng), `An`, `AnL` (nằm mềm, khoang 4 giường 2 tầng), `VIP` (khoang 2 giường), `HC` (toa hàng ăn), `CV` (toa công vụ).
  - Ký hiệu hiển thị là mã loại ghép với `SoLuongCho`, ví dụ `NML56`. Toa `HC` và `CV` có trong đoàn tàu nhưng không bán chỗ, nên không có dòng `CHONGOI`.
- Hiển thị **sơ đồ ghế/giường trực quan theo từng toa** (`CHONGOI`):
  - Phân biệt rõ **tầng** (`ViTriTang`: T1, T2, T3) đối với toa giường nằm và số thứ tự ghế (`SoCho`).
  - Phân biệt màu trạng thái: `Trống`, `Giữ tạm` (kèm đếm ngược 10 phút), `Đã bán`.
  - Cập nhật trạng thái chỗ ngồi theo thời gian thực giữa các cửa vé/tab trình duyệt.
- Cho phép nhân viên chọn 1 hoặc nhiều chỗ ngồi trong cùng giao dịch (hỗ trợ khách đi theo đoàn).

### FR-03: Giữ chỗ tạm thời (10 phút)
- Khi nhân viên bấm giữ chỗ, hệ thống chuyển `CHONGOI.TrangThaiCho` sang `Giữ tạm`, đặt `GiuTamHetHan = giờ UTC hiện tại + 10 phút`. Bước này **chưa** tạo `VETAU`, vì PDM bắt buộc vé phải có hành khách, ưu đãi và giá.
- Sau khi nhập hành khách và ưu đãi (FR-04), hệ thống tạo `VETAU` với `TrangThaiVe = 'Giữ tạm'`; thời hạn giữ chỗ không được tính lại.
- Job nền tự động quét và giải phóng ghế hết hạn chưa thanh toán, chuyển vé `Giữ tạm` tương ứng (nếu đã tạo) sang `Đã hủy`.

### FR-04: Nhập hành khách, áp dụng ưu đãi & tính giá snapshot
- Ghi nhận thông tin định danh hành khách (`HANHKHACH`: `HoTen`, `LoaiGiayTo`, `SoGiayTo_NgaySinh`, `SoDienThoai`).
  - `LoaiGiayTo` nhận `CCCD` (12 chữ số), `Hộ chiếu` (6 đến 9 chữ cái hoặc chữ số) hoặc `Ngày sinh` (`dd/MM/yyyy`, dùng cho trẻ em).
- Chọn 1 chính sách ưu đãi đang áp dụng (`CHINHSACH_UUDAI`: Toàn vé, Sinh viên, Người cao tuổi, Trẻ em).
- Lưu **snapshot giá bất biến** trên `VETAU`: `GiaVeGoc`, `TienGiamGia`, `ThanhTien = GiaVeGoc - TienGiamGia`.
  - `TienGiamGia` = `GiaVeGoc` x `TyLeGiamGia` / 100, làm tròn đến đồng, 0,5 làm tròn lên.

### FR-05: Thanh toán giả lập (Mock) & phát hành thẻ lên tàu
- Hỗ trợ chọn `PhuongThucTT`: `Tiền mặt`, `Chuyển khoản QR` (sinh mã QR giả lập + nút xác nhận đã nhận tiền), `POS`.
- Tự động sinh `MaThamChieuNH` giả lập cho giao dịch QR và `MaTraCuuHoaDon` giả lập cho vé đã thanh toán.
- Cho phép gắn nhiều vé vào cùng 1 `GIAODICH_TT` (khách đi theo đoàn).
- Xuất/xem bản in thẻ lên tàu (`BM-01`, `BM-02`) dưới dạng PDF có mã QR (`ChuoiQRCode`).

### FR-06: Đổi / trả vé (`BM-04`)
- Lập biên bản `BIENBAN_DOITRA` cho vé hợp lệ (`TrangThaiVe = 'Đã in'`).
- Mỗi vé chỉ phát sinh tối đa **1 biên bản** (`UNIQUE` trên `MaVe`).
- Tính tự động `SoTienKhauTru` và `SoTienHoanTra` dựa trên `TyLeKhauTru` (`0..100`).
- Nếu là nghiệp vụ **Đổi vé**, liên kết vé mới qua `MaVeMoi` và giải phóng chỗ của vé cũ theo quy trình phê duyệt của Trực ban.

### FR-07: Quản lý ca trực & đối soát bàn giao
- Nhân viên bán vé mở ca (`CATRUC`) với `MaNV_KeToan = NULL`, `GioKetThuc = NULL`, `TrangThaiChotCa = 'Đang mở'`.
- Tổng hợp tự động `TongTienMatThucThu`, `TongTienChuyenKhoan`, `SoLuongVeHong`.
- Kế toán xác nhận đối soát các `GIAODICH_TT` trong ca và chốt ca (`TrangThaiChotCa = 'Đã chốt bàn giao'`), khóa chỉnh sửa giao dịch thuộc ca đã chốt.
- Nhân viên bán vé xem các vé đã thu tiền trong ca của mình, kể cả vé đã hủy hoặc hỏng phôi, và in lại thẻ lên tàu của vé `Đã in`. Kế toán không xem danh sách này vì có tên hành khách.

### FR-08: Phôi vé hỏng & nhật ký hệ thống
- Trực ban tìm vé, ghi lý do hỏng phôi và cấp ngay vé thay thế theo `BR-APP-08`.
- Trực ban xem `NHATKY_HETHONG`, lọc theo hành động, ngày và mã bản ghi, xem dữ liệu trước và sau. Chỉ xem, không sửa.

## 4. Quy tắc nghiệp vụ bắt buộc

- **BR-ASIS-01:** Mỗi vé bắt buộc gắn với đúng 1 hành khách đã định danh (CCCD, Hộ chiếu, hoặc Ngày sinh cho trẻ em).
- **BR-ASIS-02:** Không tồn tại đồng thời 2 vé hợp lệ (`Giữ tạm` hoặc `Đã in`) trên cùng `(MaChuyenTau, MaCho)`.
- **BR-ASIS-03:** Mỗi vé áp dụng đúng 1 chính sách ưu đãi; giá vé đã bán là snapshot bất biến.
- **BR-ASIS-04:** Một vé phát sinh tối đa 1 biên bản đổi/trả; các khoản tiền `>= 0`, tỷ lệ khấu trừ/giảm giá trong `0..100`.
- **BR-ASIS-05:** Ca trực đang mở chưa có Kế toán đối soát; sau khi chốt ca không được sửa/xóa giao dịch thuộc ca đó.

### Quy tắc bổ sung (đã chốt, thực hiện ở tầng Application, không đổi PDM)

**BR-APP-01: Thu tiền và POS**
- `TongTienMatThucThu` = tổng `GIAODICH_TT` phương thức `Tiền mặt` của ca. `TongTienChuyenKhoan` = tổng phương thức `Chuyển khoản QR`.
- Tiền `POS` không có cột trong `CATRUC`: tính bằng `SUM` từ `GIAODICH_TT`, hiển thị thành dòng riêng khi đối soát, không cộng vào chuyển khoản.
- Tổng thu của ca = Tiền mặt + Chuyển khoản QR + POS, phải bằng tổng mọi `GIAODICH_TT` của ca.
- Vì `SoTienThanhToan > 0`, không lập giao dịch có tổng tiền bằng 0; dữ liệu ưu đãi không dùng mức giảm 100%.

**BR-APP-02: Hoàn tiền**
- Tiền hoàn luôn chi bằng **tiền mặt** tại quầy, lưu ở `BIENBAN_DOITRA.SoTienHoanTra`. Không tạo giao dịch âm và không sửa giao dịch gốc.
- `BIENBAN_DOITRA.MaNhanVien` là NV bán vé lập biên bản, phải đang có ca mở. Tiền hoàn thuộc ca của người này, xác định bằng `ThoiGianYeuCau` nằm trong giờ của ca.
- Tiền mặt phải bàn giao = `TongTienMatThucThu` - tổng tiền đã hoàn trong ca. Màn hình chốt ca hiển thị cả ba số.
- Chỉ duyệt khi tiền mặt còn lại trong ca (tính cả khoản thu của giao dịch đổi vé) đủ để hoàn.
- `SoTienKhauTru` = `ThanhTien` x `TyLeKhauTru` / 100, làm tròn đến đồng, 0,5 làm tròn lên. `SoTienHoanTra` = `ThanhTien` - `SoTienKhauTru`.

**BR-APP-03: Đổi vé chênh lệch giá**
- Đổi vé = hoàn vé cũ theo BR-APP-02 + bán vé mới đúng giá đầy đủ bằng một `GIAODICH_TT` mới. Màn hình hiển thị số tiền chênh lệch để NV thu thêm hoặc trả lại khách.
- Lập biên bản `Chờ duyệt` sau khi vé mới đã ở `Giữ tạm` và gắn vào `MaVeMoi`. Trực ban duyệt là bước cuối, sau khi NV xác nhận phương thức thanh toán.
- Khi duyệt, mọi thay đổi nằm trong một transaction: tạo giao dịch mới, vé mới `Đã in`, chỗ mới `Đã bán`, vé cũ `Đã hủy`, chỗ cũ `Trống`, biên bản `Đã đổi vé`.
- Trả vé: vé cũ `Đã hủy`, chỗ cũ `Trống`, biên bản `Đã hoàn tiền`, cũng trong một transaction.
- Vé mới hết hạn giữ chỗ khi chưa duyệt thì không được duyệt; NV giữ chỗ lại và cập nhật `MaVeMoi` trên biên bản đang chờ.

**BR-APP-04: Từ chối biên bản**
- PDM không có trạng thái từ chối và mỗi vé chỉ có một biên bản. Khi Trực ban từ chối: ghi toàn bộ biên bản và lý do vào `NHATKY_HETHONG`, rồi xóa biên bản `Chờ duyệt`, trong cùng transaction. Vé cũ giữ nguyên `Đã in`; vé mới (nếu có) chuyển `Đã hủy` và trả chỗ.
- Chỉ được xóa biên bản `Chờ duyệt`. Biên bản đã duyệt không sửa, không xóa.
- Người duyệt hoặc từ chối được lưu ở `NHATKY_HETHONG.MaNhanVien`, vì `BIENBAN_DOITRA` chỉ có một cột nhân viên.

**BR-APP-05: Điều kiện chốt ca**
- Không còn biên bản `Chờ duyệt` do NV của ca lập, không còn vé `Giữ tạm` của NV đó, và mọi giao dịch trong ca đã `Đã khớp`.
- Duyệt biên bản, thanh toán và chốt ca phải khóa cùng dòng `CATRUC` để không chen vào nhau.

**BR-APP-06: Hạn đổi/trả vé**
- Không lập được biên bản đổi/trả từ đúng giờ khởi hành của chuyến ghi trên vé cũ (`NgayKhoiHanh` + `GioXuatPhat`, giờ Việt Nam).
- Hạn tính theo lúc lập biên bản (`ThoiGianYeuCau`): biên bản lập trước giờ chạy vẫn được duyệt sau đó.

**BR-APP-07: Hạn bán vé**
- Từ đúng giờ khởi hành của chuyến (giờ Việt Nam), không giữ chỗ, lập vé, tạo mã QR hay thu tiền cho chuyến đó, kể cả khi chỗ đã được giữ trước giờ chạy.
- Áp dụng cho cả vé mới khi đổi vé: vé mới thuộc chuyến đã chạy thì không duyệt được, NV phải thay `MaVeMoi` bằng vé của chuyến khác hoặc Trực ban từ chối biên bản.

**BR-APP-08: Phôi vé hỏng**
- Trực ban ghi nhận phôi hỏng cho vé `Đã in`, kèm lý do. Trong một transaction: vé cũ chuyển `Phôi hỏng`, hệ thống lập vé mới `Đã in` cùng khách, chỗ, ưu đãi, giá, mã đặt chỗ, mã hóa đơn và cùng `GIAODICH_TT`. Vé mới có `MaVe` và mã QR riêng nên mã QR cũ không còn giá trị.
- Không thu thêm, không hoàn tiền, chỗ vẫn `Đã bán`. `SoLuongVeHong` của ca đã thu tiền tăng 1.
- Chỉ làm được khi ca đó chưa chốt và vé không có biên bản đổi/trả.
- Lưu ở `NHATKY_HETHONG`: vé cũ, vé mới, lý do và Trực ban thực hiện. Nhân viên bán vé in vé mới từ danh sách vé đã bán trong ca.

## 5. Yêu cầu phi chức năng (NFR)

- **Triển khai:** Chạy toàn bộ (`web` + `sqlserver`) bằng **1 lệnh** `docker compose up --build`.
- **Bảo mật (Public repo):** Không chứa secrets thật, dữ liệu cá nhân thật hay mật khẩu cứng trong source code; có `.env.example`, tài khoản demo chỉ dùng cho seed dev.
- **Độ tin cậy:** Transaction cho mọi luồng giữ chỗ, thanh toán, đổi/trả, chốt ca; kiểm thử tự động các công thức tiền và bài test 2 request đặt trùng 1 ghế.
- **Khả năng bảo trì:** Tuân thủ `ARCHITECTURE.md`, không để comment rác trong code, mọi PR phải pass CI trên GitHub.
