# Buổi 03 – Stack và Queue

Họ tên: Nguyễn Tuấn Linh · MSV: 10125194

## Bài đã làm
Bài 1, 2, 3, 4, 5, 6

## Cách chạy
```
dotnet run --project Buoi03_Stack_Queue
```

## Kết quả chạy
```
Bài 1: Kiểm tra tính đúng đắn của biểu thức toán học
Biểu thức: {[a + b] * (c - d)} / [e + (f * g)]    => HỢP LỆ
Biểu thức: ((a + b) * [c - d)                     => KHÔNG HỢP LỆ
Biểu thức: {a + [b * (c + d)]}}                   => KHÔNG HỢP LỆ
Biểu thức: [(2 + 3) * {4 - 1}]                    => HỢP LỆ

Bài 2: Mô phỏng lịch sử trình duyệt web
Trang khởi đầu: https://utehy.edu.vn
[Truy cập mới] -> https://github.com
[Truy cập mới] -> https://learn.microsoft.com/dotnet
[Truy cập mới] -> https://stackoverflow.com
[Nhấn Back]    -> Quay về: https://learn.microsoft.com/dotnet
[Nhấn Back]    -> Quay về: https://github.com
[Nhấn Forward] -> Tiến tới: https://learn.microsoft.com/dotnet
[Truy cập mới] -> https://leetcode.com
[Forward] -> Không thể chuyển tiếp (Lịch sử Forward trống).

Bài 3: Mô phỏng quá trình thực thi chương trình (Function Call Stack)
>>> Gọi hàm: Main(args) [Ret: OS_Exit]
    Call Stack hiện tại: Main(args) [Ret: OS_Exit]
>>> Gọi hàm: TinhTongMang(arr, n=5) [Ret: Main:line_12]
    Call Stack hiện tại: Main(args) [Ret: OS_Exit] -> TinhTongMang(arr, n=5) [Ret: Main:line_12]
>>> Gọi hàm: KiemTraSoNguyenTo(x=7) [Ret: TinhTongMang:line_28]
    Call Stack hiện tại: Main(args) [Ret: OS_Exit] -> TinhTongMang(arr, n=5) [Ret: Main:line_12] -> KiemTraSoNguyenTo(x=7) [Ret: TinhTongMang:line_28]
<<< Trả về từ hàm: KiemTraSoNguyenTo() -> Quay lại TinhTongMang:line_28
    Call Stack hiện tại: Main(args) [Ret: OS_Exit] -> TinhTongMang(arr, n=5) [Ret: Main:line_12]
<<< Trả về từ hàm: TinhTongMang() -> Quay lại Main:line_12
    Call Stack hiện tại: Main(args) [Ret: OS_Exit]
<<< Trả về từ hàm: Main() -> Quay lại OS_Exit
    Call Stack hiện tại: (Rỗng)

 Bài 4: Mô phỏng hệ thống in ấn
+ Thêm lệnh in: #101: BaoCao_CTDL.pdf (15 trang)
+ Thêm lệnh in: #102: DeCuong_OnTap.docx (8 trang)
+ Thêm lệnh in: #103: BieuMau_DangKy.pdf (2 trang)
   [Trạng thái hàng đợi]: #101: BaoCao_CTDL.pdf (15 trang) | #102: DeCuong_OnTap.docx (8 trang) | #103: BieuMau_DangKy.pdf (2 trang)
- Đang in xong: #101: BaoCao_CTDL.pdf (15 trang)
- Đang in xong: #102: DeCuong_OnTap.docx (8 trang)
+ Thêm lệnh in: #104: Slide_BaiGiang.pptx (24 trang)
   [Trạng thái hàng đợi]: #103: BieuMau_DangKy.pdf (2 trang) | #104: Slide_BaiGiang.pptx (24 trang)
- Đang in xong: #103: BieuMau_DangKy.pdf (2 trang)
- Đang in xong: #104: Slide_BaiGiang.pptx (24 trang)
- Máy in rảnh: Không có tài liệu nào trong hàng đợi.

Bài 5: Mô phỏng đường truyền dữ liệu
Đã đưa 5 gói tin vào hàng đợi truyền tải:
   [Trạng thái hàng đợi]: Gói #1 ["SYN_HANDSHAKE", trễ 12ms] | Gói #2 ["AUTH_TOKEN_XYZ", trễ 18ms] | Gói #3 ["DATA_CHUNK_01", trễ 45ms] | Gói #4 ["DATA_CHUNK_02", trễ 20ms] | Gói #5 ["FIN_CLOSE", trễ 10ms]

Bắt đầu xử lý gói tin tại bên nhận theo thứ tự FIFO:
[THÀNH CÔNG] Gói #1 ["SYN_HANDSHAKE", trễ 12ms] -> Đã giải mã và xác nhận (ACK).
[THÀNH CÔNG] Gói #2 ["AUTH_TOKEN_XYZ", trễ 18ms] -> Đã giải mã và xác nhận (ACK).
[LỖI TRUYỀN] Gói #3 ["DATA_CHUNK_01", trễ 45ms] -> Gói tin bị hỏng checksum, yêu cầu gửi lại (NACK)!
[THÀNH CÔNG] Gói #4 ["DATA_CHUNK_02", trễ 20ms] -> Đã giải mã và xác nhận (ACK).
[THÀNH CÔNG] Gói #5 ["FIN_CLOSE", trễ 10ms] -> Đã giải mã và xác nhận (ACK).

Bài 6: Mô phỏng quản lý hàng đợi tại Trung tâm Dịch vụ Khách hàng / Ngân hàng
[+] Khách hàng đến: [Số 001 - Nguyễn Văn An | Đến: 08:05 | DV: Mở thẻ tín dụng]
   [Trạng thái hàng đợi]: [Số 001 - Nguyễn Văn An | Đến: 08:05 | DV: Mở thẻ tín dụng]
[+] Khách hàng đến: [Số 002 - Trần Thị Bình | Đến: 08:07 | DV: Nộp tiền mặt]
   [Trạng thái hàng đợi]: [Số 001 - Nguyễn Văn An | Đến: 08:05 | DV: Mở thẻ tín dụng] | [Số 002 - Trần Thị Bình | Đến: 08:07 | DV: Nộp tiền mặt]
[+] Khách hàng đến: [Số 003 - Lê Hoàng Cường | Đến: 08:10 | DV: Vay vốn tiêu dùng]
   [Trạng thái hàng đợi]: [Số 001 - Nguyễn Văn An | Đến: 08:05 | DV: Mở thẻ tín dụng] | [Số 002 - Trần Thị Bình | Đến: 08:07 | DV: Nộp tiền mặt] | [Số 003 - Lê Hoàng Cường | Đến: 08:10 | DV: Vay vốn tiêu dùng]
[->] Quầy 01 mời phục vụ: [Số 001 - Nguyễn Văn An | Đến: 08:05 | DV: Mở thẻ tín dụng]
   [Trạng thái hàng đợi]: [Số 002 - Trần Thị Bình | Đến: 08:07 | DV: Nộp tiền mặt] | [Số 003 - Lê Hoàng Cường | Đến: 08:10 | DV: Vay vốn tiêu dùng]
[+] Khách hàng đến: [Số 004 - Phạm Minh Dung | Đến: 08:12 | DV: Cấp lại mật khẩu Internet Banking]
   [Trạng thái hàng đợi]: [Số 002 - Trần Thị Bình | Đến: 08:07 | DV: Nộp tiền mặt] | [Số 003 - Lê Hoàng Cường | Đến: 08:10 | DV: Vay vốn tiêu dùng] | [Số 004 - Phạm Minh Dung | Đến: 08:12 | DV: Cấp lại mật khẩu Internet Banking]
[->] Quầy 02 mời phục vụ: [Số 002 - Trần Thị Bình | Đến: 08:07 | DV: Nộp tiền mặt]
   [Trạng thái hàng đợi]: [Số 003 - Lê Hoàng Cường | Đến: 08:10 | DV: Vay vốn tiêu dùng] | [Số 004 - Phạm Minh Dung | Đến: 08:12 | DV: Cấp lại mật khẩu Internet Banking]
[->] Quầy 01 mời phục vụ: [Số 003 - Lê Hoàng Cường | Đến: 08:10 | DV: Vay vốn tiêu dùng]
   [Trạng thái hàng đợi]: [Số 004 - Phạm Minh Dung | Đến: 08:12 | DV: Cấp lại mật khẩu Internet Banking]
[->] Quầy 02 mời phục vụ: [Số 004 - Phạm Minh Dung | Đến: 08:12 | DV: Cấp lại mật khẩu Internet Banking]
   [Trạng thái hàng đợi]: Đang trống.
[Quầy 01] Hiện không có khách hàng nào đang chờ.
```
