# Hướng dẫn đóng góp

Muốn báo lỗi, đề xuất chức năng hay hỏi điều gì, hãy [tạo một issue](https://github.com/MoanKi-studycode/nha-trang-rail-ticket/issues/new/choose). Muốn sửa code thì xem thêm [quy trình nhánh và Pull Request](README.md#quy-trình-đóng-góp).

## Chọn mẫu

| Bạn muốn | Chọn mẫu | Nhãn tự gắn |
|---|---|---|
| Báo hệ thống chạy sai | **Báo lỗi** | `fix` |
| Thêm hoặc cải thiện chức năng | **Đề xuất chức năng** | `feat` |
| Viết test, sửa CI, Docker, dọn code | **Công việc kỹ thuật** | `chore` |
| Sửa tài liệu sai, thiếu, khó hiểu | **Tài liệu** | `docs` |
| Hỏi về yêu cầu chưa rõ | **Câu hỏi** | `question` |
| Báo lỗ hổng bảo mật | [Báo riêng cho nhóm](https://github.com/MoanKi-studycode/nha-trang-rail-ticket/security/advisories/new), không mở issue | |

## Trước khi tạo

1. Tìm trong [danh sách issue](https://github.com/MoanKi-studycode/nha-trang-rail-ticket/issues?q=is%3Aissue), kể cả issue đã đóng, để tránh trùng. Có rồi thì bình luận thêm vào issue đó.
2. Với lỗi: cập nhật bản mới nhất rồi thử lại.
3. Với chức năng: xem [PRD.md](PRD.md). PDM đã khóa, nên đề xuất cần thêm bảng hoặc cột sẽ không được nhận.
4. Che mật khẩu, số giấy tờ và số điện thoại thật. Repo này ai cũng xem được.

## Viết issue dễ xử lý

- Mỗi issue một việc. Hai lỗi khác nhau thì tạo hai issue.
- Tiêu đề nói rõ chuyện gì, ở đâu, không cần thêm `fix:` hay `feat:`.
- Tiêu chí hoàn thành phải kiểm tra được.

| Tiêu đề chưa rõ | Tiêu đề nên viết |
|---|---|
| Lỗi đặt vé | Giữ hai chỗ ở toa nằm nhưng chỉ một chỗ đếm ngược |
| Thêm chức năng giữ chỗ | Cho phép bỏ giữ chỗ trước khi hết 10 phút |

## Ví dụ điền sẵn

Hai ví dụ dưới đây chỉ để minh họa cách viết.

### Báo lỗi

> **Tiêu đề:** Giữ hai chỗ ở toa nằm nhưng chỉ một chỗ đếm ngược
>
> **Các bước gây lỗi**
> 1. Đăng nhập `banve`, vào **Đặt vé**.
> 2. Chọn tàu SE1, toa 3.
> 3. Chọn chỗ 7 và 8, bấm **Giữ 2 chỗ trong 10 phút**.
>
> **Kết quả mong đợi:** Cả hai chỗ đổi sang màu vàng và đếm ngược.
>
> **Kết quả thực tế:** Chỗ 7 đếm ngược, chỗ 8 chỉ đổi màu. Tải lại trang thì đúng.
>
> **Vai trò đang đăng nhập:** Nhân viên bán vé
>
> **Phiên bản:** v1.1.0
>
> **Log hoặc ảnh màn hình:** (kèm ảnh sơ đồ toa)

### Đề xuất chức năng

> **Tiêu đề:** Cho phép bỏ giữ chỗ trước khi hết 10 phút
>
> **Vấn đề cần giải quyết:** Khách đổi ý ngay tại quầy, nhưng chỗ đã giữ phải chờ hết 10 phút mới trống lại nên quầy khác chưa bán được.
>
> **Phạm vi đề xuất:** Trên trang **Đặt vé**, thêm nút bỏ giữ chỗ cho chỗ mà chính quầy này đang giữ và chưa thu tiền. Không áp dụng cho vé đã in.
>
> **Vai trò sử dụng:** Nhân viên bán vé
>
> **Tiêu chí hoàn thành**
> - Bấm nút thì chỗ trống lại ngay ở mọi quầy.
> - Không bỏ được chỗ do quầy khác giữ.
>
> **Yêu cầu liên quan trong PRD:** FR-03
>
> **Phụ thuộc:** Không

## Sau khi tạo

- **Thành viên nhóm:** thêm issue vào [Project Board](https://github.com/users/MoanKi-studycode/projects/1), nhận việc bằng cách tự gán mình vào issue, rồi làm theo [quy trình đóng góp](README.md#quy-trình-đóng-góp).
- **Người ngoài nhóm:** theo dõi issue để trả lời khi nhóm hỏi thêm.
- Pull Request ghi `Closes #<số issue>` để issue tự đóng khi merge.
