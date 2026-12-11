using System;
using System.Text;

namespace Buoi05_SapXep
{
    struct SinhVienDiem
    {
        public string MaSV;
        public string HoTen;
        public double Diem1;
        public double Diem2;
        public double Diem3;

        public double DiemTB => Math.Round((Diem1 + Diem2 + Diem3) / 3.0, 2);

        public SinhVienDiem(string maSV, string hoTen, double d1, double d2, double d3)
        {
            MaSV = maSV;
            HoTen = hoTen;
            Diem1 = d1;
            Diem2 = d2;
            Diem3 = d3;
        }

        public override string ToString()
        {
            return $"{MaSV,-10} | {HoTen,-22} | M1: {Diem1,4:F1} | M2: {Diem2,4:F1} | M3: {Diem3,4:F1} | ĐTB: {DiemTB,5:F2}";
        }
    }

    // Cấu trúc sinh viên 
    struct SinhVien
    {
        public string MaSV;
        public string Ten;
        public string NgaySinh;
        public string QueQuan;
        public string Lop;
        public double DiemTB;

        public SinhVien(string maSV, string ten, string ngaySinh, string queQuan, string lop, double diemTB)
        {
            MaSV = maSV;
            Ten = ten;
            NgaySinh = ngaySinh;
            QueQuan = queQuan;
            Lop = lop;
            DiemTB = diemTB;
        }

        public override string ToString()
        {
            return $"{MaSV,-10} | {Ten,-18} | {NgaySinh,-10} | {QueQuan,-12} | {Lop,-10} | ĐTB: {DiemTB,5:F2}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

           
            Console.WriteLine("====================================================================================");
            Console.WriteLine("=== Bài 1: Sắp xếp điểm trung bình của sinh viên từ cao xuống thấp ===");
            Bai1();

            Console.WriteLine("\n=== Bài 2: Sắp xếp danh sách sinh viên theo họ tên (A -> Z) ===");
            Bai2();

            // BÀI TẬP TỰ THỰC HÀNH 
            Console.WriteLine("\n====================================================================================");
            Console.WriteLine("=== TH3: Sắp xếp dãy số nguyên tăng dần (Bubble Sort, Selection Sort, Insertion Sort) ===");
            TH3();

            Console.WriteLine("\n=== TH4: Quản lý sinh viên (Sắp xếp theo Tên, Mã SV, Điểm TB) ===");
            TH4();
        }

        // BÀI TẬP ÁP DỤNG
       

        static SinhVienDiem[] TaoDanhSachMau()
        {
            return new SinhVienDiem[]
            {
                new SinhVienDiem("10125001", "Nguyễn Văn An", 7.5, 8.0, 8.5),
                new SinhVienDiem("10125002", "Trần Thị Bình", 9.0, 8.5, 9.5),
                new SinhVienDiem("10125003", "Lê Hoàng Cường", 6.5, 7.0, 6.0),
                new SinhVienDiem("10125004", "Phạm Minh Dũng", 8.0, 7.5, 8.0),
                new SinhVienDiem("10125005", "Đỗ Thu Hà", 8.5, 9.0, 8.5)
            };
        }

        static void InDanhSachDiem(SinhVienDiem[] ds)
        {
            foreach (var sv in ds)
            {
                Console.WriteLine("  " + sv);
            }
        }

        // Bài 1: Sắp xếp điểm trung bình của sinh viên từ cao xuống thấp (Bubble Sort)
        static void Bai1()
        {
            SinhVienDiem[] ds = TaoDanhSachMau();

            Console.WriteLine("Danh sách sinh viên ban đầu:");
            InDanhSachDiem(ds);

            // Thuật toán Bubble Sort sắp xếp giảm dần theo DiemTB
            int n = ds.Length;
            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (ds[j].DiemTB < ds[j + 1].DiemTB)
                    {
                        SinhVienDiem temp = ds[j];
                        ds[j] = ds[j + 1];
                        ds[j + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }

            Console.WriteLine("\nDanh sách sau khi sắp xếp điểm trung bình từ cao xuống thấp:");
            InDanhSachDiem(ds);
        }

        // Bài 2: Sắp xếp danh sách sinh viên theo họ tên
        static void Bai2()
        {
            SinhVienDiem[] ds = TaoDanhSachMau();

            Console.WriteLine("Danh sách sinh viên ban đầu:");
            InDanhSachDiem(ds);

            // Thuật toán Selection Sort sắp xếp tăng dần theo HoTen
            int n = ds.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (string.Compare(ds[j].HoTen, ds[minIdx].HoTen, StringComparison.CurrentCulture) < 0)
                    {
                        minIdx = j;
                    }
                }
                if (minIdx != i)
                {
                    SinhVienDiem temp = ds[i];
                    ds[i] = ds[minIdx];
                    ds[minIdx] = temp;
                }
            }

            Console.WriteLine("\nDanh sách sau khi sắp xếp theo họ tên (A -> Z):");
            InDanhSachDiem(ds);
        }

        // BÀI TẬP TỰ THỰC HÀNH 


        // TH3: Sắp xếp dãy số nguyên tăng dần
        static void TH3()
        {
            Console.Write("Nhập số phần tử của mảng (nhấn Enter để dùng mảng mẫu): ");
            string inputN = Console.ReadLine();
            int[] arr;

            if (string.IsNullOrWhiteSpace(inputN))
            {
                arr = new int[] { 64, 34, 25, 12, 22, 11, 90 };
                Console.WriteLine("Sử dụng mảng mẫu: " + string.Join(" ", arr));
            }
            else
            {
                int n = int.Parse(inputN);
                if (n <= 0)
                {
                    Console.WriteLine("Số phần tử phải lớn hơn 0!");
                    return;
                }
                arr = new int[n];
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Nhập phần tử arr[{i}]: ");
                    arr[i] = int.Parse(Console.ReadLine());
                }
            }

            Console.WriteLine("\nMảng trước khi sắp xếp: " + string.Join(" ", arr));

            // 1. Bubble Sort
            int[] arrBubble = (int[])arr.Clone();
            BubbleSort(arrBubble);
            Console.WriteLine("Sau khi sắp xếp bằng Bubble Sort:    " + string.Join(" ", arrBubble));

            // 2. Selection Sort
            int[] arrSelection = (int[])arr.Clone();
            SelectionSort(arrSelection);
            Console.WriteLine("Sau khi sắp xếp bằng Selection Sort: " + string.Join(" ", arrSelection));

            // 3. Insertion Sort
            int[] arrInsertion = (int[])arr.Clone();
            InsertionSort(arrInsertion);
            Console.WriteLine("Sau khi sắp xếp bằng Insertion Sort: " + string.Join(" ", arrInsertion));
        }

        static void BubbleSort(int[] arr)
        {
            int n = arr.Length;
            bool swapped;
            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }

        static void SelectionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIdx])
                        minIdx = j;
                }
                int temp = arr[minIdx];
                arr[minIdx] = arr[i];
                arr[i] = temp;
            }
        }

        static void InsertionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
        }

        // TH4: Quản lý sinh viên
        static void TH4()
        {
            Console.Write("Nhập số lượng sinh viên muốn thêm (nhấn Enter để dùng danh sách mẫu): ");
            string inputN = Console.ReadLine();
            SinhVien[] ds;

            if (string.IsNullOrWhiteSpace(inputN))
            {
                ds = new SinhVien[]
                {
                    new SinhVien("10125194", "Tuấn Linh", "22/02/2007", "Hưng Yên", "10125N.1", 8.6),
                    new SinhVien("10125102", "Minh Thủy", "15/08/2007", "Hà Nội", "10125N.1", 8.9),
                    new SinhVien("10125045", "Hoàng Nam", "10/05/2007", "Hải Dương", "10125N.1", 7.4),
                    new SinhVien("10125210", "Bảo Châu", "03/11/2007", "Thái Bình", "10125N.1", 9.1),
                    new SinhVien("10125088", "Gia Huy", "29/01/2007", "Nam Định", "10125N.1", 7.8)
                };
            }
            else
            {
                int n = int.Parse(inputN);
                ds = new SinhVien[n];
                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"\nNhập thông tin sinh viên thứ {i + 1}:");
                    Console.Write("  Mã SV: "); string ma = Console.ReadLine();
                    Console.Write("  Tên: "); string ten = Console.ReadLine();
                    Console.Write("  Ngày sinh: "); string ns = Console.ReadLine();
                    Console.Write("  Quê quán: "); string qq = Console.ReadLine();
                    Console.Write("  Lớp: "); string lop = Console.ReadLine();
                    Console.Write("  Điểm TB: "); double dtb = double.Parse(Console.ReadLine());
                    ds[i] = new SinhVien(ma, ten, ns, qq, lop, dtb);
                }
            }

            Console.WriteLine("\n1. Danh sách sinh viên ban đầu:");
            InDanhSach(ds);

            // Sắp xếp theo Ten (alphabet)
            SapXepTheoTen(ds);
            Console.WriteLine("\n2. Danh sách sắp xếp theo Tên (Alphabet A -> Z):");
            InDanhSach(ds);

            // Sắp xếp theo MaSV (tăng dần)
            SapXepTheoMaSV(ds);
            Console.WriteLine("\n3. Danh sách sắp xếp theo Mã SV (tăng dần):");
            InDanhSach(ds);

            // Sắp xếp theo DiemTB (giảm dần)
            SapXepTheoDiemTB(ds);
            Console.WriteLine("\n4. Danh sách sắp xếp theo Điểm TB (giảm dần):");
            InDanhSach(ds);
        }

        static void SwapSV(ref SinhVien a, ref SinhVien b)
        {
            SinhVien temp = a;
            a = b;
            b = temp;
        }

        static void SapXepTheoTen(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].Ten.CompareTo(ds[j].Ten) > 0)
                    {
                        SwapSV(ref ds[i], ref ds[j]);
                    }
                }
            }
        }

        static void SapXepTheoMaSV(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].MaSV.CompareTo(ds[j].MaSV) > 0)
                    {
                        SwapSV(ref ds[i], ref ds[j]);
                    }
                }
            }
        }

        static void SapXepTheoDiemTB(SinhVien[] ds)
        {
            for (int i = 0; i < ds.Length - 1; i++)
            {
                for (int j = i + 1; j < ds.Length; j++)
                {
                    if (ds[i].DiemTB < ds[j].DiemTB)
                    {
                        SwapSV(ref ds[i], ref ds[j]);
                    }
                }
            }
        }

        static void InDanhSach(SinhVien[] ds)
        {
            foreach (var sv in ds)
            {
                Console.WriteLine("  " + sv);
            }
        }
    }
}