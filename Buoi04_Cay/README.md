# Buổi 04 – Cây

Họ tên: Nguyễn Tuấn Linh · MSV: 10125194

## Bài đã làm
Bài 1, 2, 3, 4, 5, 6, 7, 8 và Bài tập tự thực hành (TH3, TH4, TH5, TH6, TH7)

## Cách chạy
```
dotnet run --project Buoi04_Cay
```

## Kết quả chạy
```
Cây mẫu được khởi tạo với các giá trị (theo thứ tự chèn): 15, 10, 20, 6, 16, 25, 18
==========================================================================

=== Bài 1: Đếm số nút trên cây nhị phân ===
Tổng số nút trên cây: 7

=== Bài 2: Tính tổng giá trị các nút trên cây nhị phân ===
Tổng giá trị các nút trên cây: 110

=== Bài 3: Hiển thị giá trị các nút trên cây nhị phân ===
Giá trị các nút trên cây (duyệt NLR): 15 10 6 20 16 18 25 

=== Bài 4: Hiển thị giá trị các nút có giá trị chẵn ===
Các nút có giá trị chẵn: 10 6 20 16 18 

=== Bài 5: Đếm số nút có giá trị chẵn ===
Số lượng nút có giá trị chẵn: 5

=== Bài 6: Đếm số con của một nút trên cây nhị phân ===
Nút có giá trị 15 có 2 nút con trực tiếp.
Nút có giá trị 20 có 2 nút con trực tiếp.
Nút có giá trị 16 có 1 nút con trực tiếp.
Nút có giá trị 6 có 0 nút con trực tiếp.

=== Bài 7: Hiển thị giá trị các nút trên cây con trái ===
Giá trị các nút trên cây con trái của gốc (duyệt NLR): 10 6 

=== Bài 8: Duyệt cây nhị phân theo các thứ tự ===
1. Duyệt thứ tự trước (NLR - Pre-order): 15 10 6 20 16 18 25 
2. Duyệt thứ tự giữa (LNR - In-order):   6 10 15 16 18 20 25 
3. Duyệt thứ tự sau (LRN - Post-order):  6 10 18 16 25 20 15 
4. Duyệt thứ tự sau dùng Stack (LRN):    6 10 18 16 25 20 15 

==========================================================================
=== TH3: Hàm Count(T) đếm số nút trên cây nhị phân ===
Count(T) = 7

=== TH4: Hiển thị giá trị các nút theo NLR, LNR, LRN ===
NLR (Pre-order):  15 10 6 20 16 18 25 
LNR (In-order):   6 10 15 16 18 20 25 
LRN (Post-order): 6 10 18 16 25 20 15 

=== TH5: Hàm Sum(T) tính tổng giá trị các nút ===
Sum(T) = 110

=== TH6: Hàm PrintEven(T) in ra các giá trị chẵn (duyệt NLR) ===
PrintEven(T): 10 6 20 16 18 

=== TH7: Hàm CountEven(T) đếm số nút có giá trị chẵn ===
CountEven(T) = 5
```
