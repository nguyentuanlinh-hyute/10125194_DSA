# Buổi 05 – Sắp xếp

Họ tên: Nguyễn Tuấn Linh · MSV: 10125194

## Bài đã làm
Bài 1, 2 và Bài tập tự thực hành (TH3, TH4)

## Cách chạy
```
dotnet run --project Buoi05_SapXep
```

## Kết quả chạy
```
====================================================================================
=== Bài 1: Sắp xếp điểm trung bình của sinh viên từ cao xuống thấp ===
Danh sách sinh viên ban đầu:
  10125001   | Nguyễn Văn An          | M1:  7.5 | M2:  8.0 | M3:  8.5 | ĐTB:  8.00
  10125002   | Trần Thị Bình          | M1:  9.0 | M2:  8.5 | M3:  9.5 | ĐTB:  9.00
  10125003   | Lê Hoàng Cường         | M1:  6.5 | M2:  7.0 | M3:  6.0 | ĐTB:  6.50
  10125004   | Phạm Minh Dũng         | M1:  8.0 | M2:  7.5 | M3:  8.0 | ĐTB:  7.83
  10125005   | Đỗ Thu Hà              | M1:  8.5 | M2:  9.0 | M3:  8.5 | ĐTB:  8.67

Danh sách sau khi sắp xếp điểm trung bình từ cao xuống thấp:
  10125002   | Trần Thị Bình          | M1:  9.0 | M2:  8.5 | M3:  9.5 | ĐTB:  9.00
  10125005   | Đỗ Thu Hà              | M1:  8.5 | M2:  9.0 | M3:  8.5 | ĐTB:  8.67
  10125001   | Nguyễn Văn An          | M1:  7.5 | M2:  8.0 | M3:  8.5 | ĐTB:  8.00
  10125004   | Phạm Minh Dũng         | M1:  8.0 | M2:  7.5 | M3:  8.0 | ĐTB:  7.83
  10125003   | Lê Hoàng Cường         | M1:  6.5 | M2:  7.0 | M3:  6.0 | ĐTB:  6.50

=== Bài 2: Sắp xếp danh sách sinh viên theo họ tên (A -> Z) ===
Danh sách sinh viên ban đầu:
  10125001   | Nguyễn Văn An          | M1:  7.5 | M2:  8.0 | M3:  8.5 | ĐTB:  8.00
  10125002   | Trần Thị Bình          | M1:  9.0 | M2:  8.5 | M3:  9.5 | ĐTB:  9.00
  10125003   | Lê Hoàng Cường         | M1:  6.5 | M2:  7.0 | M3:  6.0 | ĐTB:  6.50
  10125004   | Phạm Minh Dũng         | M1:  8.0 | M2:  7.5 | M3:  8.0 | ĐTB:  7.83
  10125005   | Đỗ Thu Hà              | M1:  8.5 | M2:  9.0 | M3:  8.5 | ĐTB:  8.67

Danh sách sau khi sắp xếp theo họ tên (A -> Z):
  10125005   | Đỗ Thu Hà              | M1:  8.5 | M2:  9.0 | M3:  8.5 | ĐTB:  8.67
  10125003   | Lê Hoàng Cường         | M1:  6.5 | M2:  7.0 | M3:  6.0 | ĐTB:  6.50
  10125001   | Nguyễn Văn An          | M1:  7.5 | M2:  8.0 | M3:  8.5 | ĐTB:  8.00
  10125004   | Phạm Minh Dũng         | M1:  8.0 | M2:  7.5 | M3:  8.0 | ĐTB:  7.83
  10125002   | Trần Thị Bình          | M1:  9.0 | M2:  8.5 | M3:  9.5 | ĐTB:  9.00

====================================================================================
=== TH3: Sắp xếp dãy số nguyên tăng dần (Bubble Sort, Selection Sort, Insertion Sort) ===
Nhập số phần tử của mảng (nhấn Enter để dùng mảng mẫu): Sử dụng mảng mẫu: 64 34 25 12 22 11 90

Mảng trước khi sắp xếp: 64 34 25 12 22 11 90
Sau khi sắp xếp bằng Bubble Sort:    11 12 22 25 34 64 90
Sau khi sắp xếp bằng Selection Sort: 11 12 22 25 34 64 90
Sau khi sắp xếp bằng Insertion Sort: 11 12 22 25 34 64 90

=== TH4: Quản lý sinh viên (Sắp xếp theo Tên, Mã SV, Điểm TB) ===
Nhập số lượng sinh viên muốn thêm (nhấn Enter để dùng danh sách mẫu): 
1. Danh sách sinh viên ban đầu:
  10125194   | Tuấn Linh          | 22/02/2007 | Hưng Yên     | 10125N.1   | ĐTB:  8.60
  10125102   | Minh Thủy          | 15/08/2007 | Hà Nội       | 10125N.1   | ĐTB:  8.90
  10125045   | Hoàng Nam          | 10/05/2007 | Hải Dương    | 10125N.1   | ĐTB:  7.40
  10125210   | Bảo Châu           | 03/11/2007 | Thái Bình    | 10125N.1   | ĐTB:  9.10
  10125088   | Gia Huy            | 29/01/2007 | Nam Định     | 10125N.1   | ĐTB:  7.80

2. Danh sách sắp xếp theo Tên (Alphabet A -> Z):
  10125210   | Bảo Châu           | 03/11/2007 | Thái Bình    | 10125N.1   | ĐTB:  9.10
  10125088   | Gia Huy            | 29/01/2007 | Nam Định     | 10125N.1   | ĐTB:  7.80
  10125045   | Hoàng Nam          | 10/05/2007 | Hải Dương    | 10125N.1   | ĐTB:  7.40
  10125102   | Minh Thủy          | 15/08/2007 | Hà Nội       | 10125N.1   | ĐTB:  8.90
  10125194   | Tuấn Linh          | 22/02/2007 | Hưng Yên     | 10125N.1   | ĐTB:  8.60

3. Danh sách sắp xếp theo Mã SV (tăng dần):
  10125045   | Hoàng Nam          | 10/05/2007 | Hải Dương    | 10125N.1   | ĐTB:  7.40
  10125088   | Gia Huy            | 29/01/2007 | Nam Định     | 10125N.1   | ĐTB:  7.80
  10125102   | Minh Thủy          | 15/08/2007 | Hà Nội       | 10125N.1   | ĐTB:  8.90
  10125194   | Tuấn Linh          | 22/02/2007 | Hưng Yên     | 10125N.1   | ĐTB:  8.60
  10125210   | Bảo Châu           | 03/11/2007 | Thái Bình    | 10125N.1   | ĐTB:  9.10

4. Danh sách sắp xếp theo Điểm TB (giảm dần):
  10125210   | Bảo Châu           | 03/11/2007 | Thái Bình    | 10125N.1   | ĐTB:  9.10
  10125102   | Minh Thủy          | 15/08/2007 | Hà Nội       | 10125N.1   | ĐTB:  8.90
  10125194   | Tuấn Linh          | 22/02/2007 | Hưng Yên     | 10125N.1   | ĐTB:  8.60
  10125088   | Gia Huy            | 29/01/2007 | Nam Định     | 10125N.1   | ĐTB:  7.80
  10125045   | Hoàng Nam          | 10/05/2007 | Hải Dương    | 10125N.1   | ĐTB:  7.40
```
