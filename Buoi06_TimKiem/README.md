# Buổi 06 – Tìm kiếm

Họ tên: Nguyễn Tuấn Linh · MSV: 10125194

## Bài đã làm
Bài 1, 2 và Bài tập tự thực hành (TH5, TH6)

## Cách chạy
```
dotnet run --project Buoi06_TimKiem
```

## Kết quả chạy
```
====================================================================================
=== Bài 1: Quản lý danh bạ (Tìm kiếm tuần tự, nhị phân, sắp xếp, thêm/xóa) ===
1. Danh sách danh bạ ban đầu:
  Nguyễn Văn An          | SĐT: 0912345678
  Trần Thị Bình          | SĐT: 0987654321
  Lê Hoàng Cường         | SĐT: 0905112233
  Phạm Minh Dũng         | SĐT: 0934556677
  Đỗ Thu Hà              | SĐT: 0978998877

2. Chèn thêm người dùng mới: Vũ Quang Huy - 0966123456
  Nguyễn Văn An          | SĐT: 0912345678
  Trần Thị Bình          | SĐT: 0987654321
  Lê Hoàng Cường         | SĐT: 0905112233
  Phạm Minh Dũng         | SĐT: 0934556677
  Đỗ Thu Hà              | SĐT: 0978998877
  Vũ Quang Huy           | SĐT: 0966123456

3. Tìm kiếm tuần tự SĐT '0905112233': Tìm thấy tại vị trí 2 -> Lê Hoàng Cường         | SĐT: 0905112233

4. Danh bạ sau khi sắp xếp theo tên (A -> Z):
  Đỗ Thu Hà              | SĐT: 0978998877
  Lê Hoàng Cường         | SĐT: 0905112233
  Nguyễn Văn An          | SĐT: 0912345678
  Phạm Minh Dũng         | SĐT: 0934556677
  Trần Thị Bình          | SĐT: 0987654321
  Vũ Quang Huy           | SĐT: 0966123456

5. Tìm kiếm nhị phân tên 'Phạm Minh Dũng': Tìm thấy tại vị trí 3 -> Phạm Minh Dũng         | SĐT: 0934556677

6. Xóa người dùng 'Lê Hoàng Cường': Thành công
  Đỗ Thu Hà              | SĐT: 0978998877
  Nguyễn Văn An          | SĐT: 0912345678
  Phạm Minh Dũng         | SĐT: 0934556677
  Trần Thị Bình          | SĐT: 0987654321
  Vũ Quang Huy           | SĐT: 0966123456

=== Bài 2: Quản lý danh sách sinh viên bằng cây nhị phân tìm kiếm (BST) ===
1. Danh sách sinh viên duyệt trên cây BST (MaSV tăng dần):
  10125015   | Phạm Gia Bảo         | ĐTB:  6.90
  10125050   | Trần Minh Quân       | ĐTB:  7.80
  10125120   | Đỗ Hoàng Anh         | ĐTB:  8.20
  10125194   | Nguyễn Tuấn Linh     | ĐTB:  8.60
  10125230   | Lê Thị Mai           | ĐTB:  9.10

2. Tìm kiếm sinh viên có mã '10125120': 10125120   | Đỗ Hoàng Anh         | ĐTB:  8.20

3. Xóa sinh viên có mã '10125050' khỏi cây BST...
Danh sách sinh viên trên cây BST sau khi xóa (vẫn giữ tính chất BST):
  10125015   | Phạm Gia Bảo         | ĐTB:  6.90
  10125120   | Đỗ Hoàng Anh         | ĐTB:  8.20
  10125194   | Nguyễn Tuấn Linh     | ĐTB:  8.60
  10125230   | Lê Thị Mai           | ĐTB:  9.10

====================================================================================
=== TH5: Tìm kiếm trong dãy số (Linear Search & Binary Search) ===
Nhập số phần tử của mảng (nhấn Enter để dùng mảng mẫu): Sử dụng mảng mẫu: 23 5 16 8 42 15 4 9
Giá trị X cần tìm: 16

1. Linear Search (mảng gốc): Tìm thấy 16 tại chỉ số 2
   Mảng sau khi sắp xếp tăng dần: 4 5 8 9 15 16 23 42
2. Binary Search (mảng đã sắp xếp): Tìm thấy 16 tại chỉ số 5

=== TH6: Quản lý sinh viên (Lọc ĐTB > 7 & tìm kiếm nhanh trên cây BST) ===
1. Danh sách sinh viên ban đầu:
  10125194   | Tuấn Linh          | 22/02/2007 | Hưng Yên     | 10125N.1   | ĐTB:  8.60
  10125102   | Minh Thủy          | 15/08/2007 | Hà Nội       | 10125N.1   | ĐTB:  8.90
  10125045   | Hoàng Nam          | 10/05/2007 | Hải Dương    | 10125N.1   | ĐTB:  6.80
  10125210   | Bảo Châu           | 03/11/2007 | Thái Bình    | 10125N.1   | ĐTB:  9.10
  10125088   | Gia Huy            | 29/01/2007 | Nam Định     | 10125N.1   | ĐTB:  6.50

2. Danh sách sinh viên có Điểm TB > 7:
  10125194   | Tuấn Linh          | 22/02/2007 | Hưng Yên     | 10125N.1   | ĐTB:  8.60
  10125102   | Minh Thủy          | 15/08/2007 | Hà Nội       | 10125N.1   | ĐTB:  8.90
  10125210   | Bảo Châu           | 03/11/2007 | Thái Bình    | 10125N.1   | ĐTB:  9.10

3. Duyệt cây BST sinh viên (sắp xếp theo MaSV tăng dần):
  10125045   | Hoàng Nam          | 10/05/2007 | Hải Dương    | 10125N.1   | ĐTB:  6.80
  10125088   | Gia Huy            | 29/01/2007 | Nam Định     | 10125N.1   | ĐTB:  6.50
  10125102   | Minh Thủy          | 15/08/2007 | Hà Nội       | 10125N.1   | ĐTB:  8.90
  10125194   | Tuấn Linh          | 22/02/2007 | Hưng Yên     | 10125N.1   | ĐTB:  8.60
  10125210   | Bảo Châu           | 03/11/2007 | Thái Bình    | 10125N.1   | ĐTB:  9.10

Nhập Mã SV cần tìm trong cây BST (nhấn Enter để tìm mặc định '10125194'): Kết quả tìm kiếm Mã SV '10125194': 10125194   | Tuấn Linh          | 22/02/2007 | Hưng Yên     | 10125N.1   | ĐTB:  8.60
```
