using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi06_TimKiem
{
    // Cấu trúc Người dùng
    struct NguoiDung
    {
        public string Ten;

        public string SoDienThoai;

        public NguoiDung(string ten, string soDienThoai)
        {
            Ten = ten;
            SoDienThoai = soDienThoai;
        }

        public override string ToString()
        {
            return $"{Ten,-22} | SĐT: {SoDienThoai}";
        }
    }


    // Cấu trúc Sinh viên
    struct SinhVienBST
    {

        public string MaSV;
        public string Ten;
        public double DiemTB;


        public SinhVienBST(string maSV, string ten, double diemTB)
        {
            MaSV = maSV;
            Ten = ten;
            DiemTB = diemTB;
        }


        public override string ToString()
        {
            return $"{MaSV,-10} | {Ten,-20} | ĐTB: {DiemTB,5:F2}";
        }



    }

    // Node cây nhị phân tìm kiếm
    class NodeSV
    {

        public SinhVienBST Data;
        public NodeSV Left;
        public NodeSV Right;

        public NodeSV(SinhVienBST sv)
        {
            Data = sv;
            Left = null;
            Right = null;
        }
    }

    // Cây nhị phân tìm kiếm quản lý sinh viên theo khóa MaSV
    class BSTSinhVien
    {

        public NodeSV Root;

        // Chèn sinh viên mới vào cây theo MaSV
        public void Insert(SinhVienBST sv)
        {
            Root = InsertRec(Root, sv);
        }

        private NodeSV InsertRec(NodeSV root, SinhVienBST sv)
        {
            if (root == null) return new NodeSV(sv);

            int cmp = string.Compare(sv.MaSV, root.Data.MaSV, StringComparison.Ordinal);
            if (cmp < 0)
                root.Left = InsertRec(root.Left, sv);
            else if (cmp > 0)
                root.Right = InsertRec(root.Right, sv);
            else
                root.Data = sv;


            return root;
        }

        // Tìm kiếm sinh viên theo MaSV
        public NodeSV Search(string maSV)
        {
            NodeSV p = Root;
            while (p != null)
            {
                int cmp = string.Compare(maSV, p.Data.MaSV, StringComparison.Ordinal);
                if (cmp == 0)
                    return p;
                else if (cmp < 0)
                    p = p.Left;
                else
                    p = p.Right;
            }
            return null;

        }

        // Xóa sinh viên khỏi cây dựa trên MaSV
        public void Delete(string maSV)
        {
            Root = DeleteRec(Root, maSV);
        }

        private NodeSV DeleteRec(NodeSV root, string maSV)
        {
            if (root == null) return null;

            int cmp = string.Compare(maSV, root.Data.MaSV, StringComparison.Ordinal);
            if (cmp < 0)
                root.Left = DeleteRec(root.Left, maSV);
            else if (cmp > 0)
                root.Right = DeleteRec(root.Right, maSV);
            else
            {
                // Nút có 0 hoặc 1 con
                if (root.Left == null) return root.Right;
                if (root.Right == null) return root.Left;

                // Nút có 2 con: lấy phần tử nhỏ nhất bên cây con phải thay thế
                NodeSV minNode = FindMin(root.Right);
                root.Data = minNode.Data;
                root.Right = DeleteRec(root.Right, minNode.Data.MaSV);
            }
            return root;
        }

        private NodeSV FindMin(NodeSV node)
        {
            while (node.Left != null) node = node.Left;
            return node;
        }

        // Duyệt cây LNR để hiển thị danh sách sinh viên theo thứ tự MaSV tăng dần
        public void InOrder()
        {
            InOrderRec(Root);
        }

        private void InOrderRec(NodeSV root)
        {
            if (root != null)
            {
                InOrderRec(root.Left);
                Console.WriteLine("  " + root.Data);
                InOrderRec(root.Right);
            }
        }
    }

    // Cấu trúc Sinh viên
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

    // Node cây nhị phân tìm kiếm
    class NodeQuanLy
    {
        public SinhVien Data;
        public NodeQuanLy Left;
        public NodeQuanLy Right;

        public NodeQuanLy(SinhVien sv)
        {
            Data = sv;
            Left = null;
            Right = null;
        }
    }

    class BSTQuanLy
    {
        public NodeQuanLy Root;

        public void Insert(SinhVien sv)
        {
            Root = InsertRec(Root, sv);
        }

        private NodeQuanLy InsertRec(NodeQuanLy root, SinhVien sv)
        {
            if (root == null) return new NodeQuanLy(sv);

            int cmp = string.Compare(sv.MaSV, root.Data.MaSV, StringComparison.Ordinal);
            if (cmp < 0)
                root.Left = InsertRec(root.Left, sv);
            else if (cmp > 0)
                root.Right = InsertRec(root.Right, sv);

            return root;
        }

        public NodeQuanLy Search(string maSV)
        {
            NodeQuanLy p = Root;
            while (p != null)
            {
                int cmp = string.Compare(maSV, p.Data.MaSV, StringComparison.Ordinal);
                if (cmp == 0) return p;
                else if (cmp < 0) p = p.Left;
                else p = p.Right;
            }
            return null;
        }

        public void InOrder()
        {
            InOrderRec(Root);
        }

        private void InOrderRec(NodeQuanLy root)
        {
            if (root != null)
            {
                InOrderRec(root.Left);
                Console.WriteLine("  " + root.Data);
                InOrderRec(root.Right);
            }
        }
    }



    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;


    
            Console.WriteLine("====================================================================================");
            Console.WriteLine("=== Bài 1: Quản lý danh bạ (Tìm kiếm tuần tự, nhị phân, sắp xếp, thêm/xóa) ===");
            Bai1();

            Console.WriteLine();
            Console.WriteLine("=== Bài 2: Quản lý danh sách sinh viên bằng cây nhị phân tìm kiếm (BST) ===");
            Bai2();

        
            Console.WriteLine();
            Console.WriteLine("====================================================================================");
            Console.WriteLine("=== TH5: Tìm kiếm trong dãy số (Linear Search & Binary Search) ===");
            TH5();

            Console.WriteLine();
            Console.WriteLine("=== TH6: Quản lý sinh viên (Lọc ĐTB > 7 & tìm kiếm nhanh trên cây BST) ===");
            TH6();
        }

        
        //  BÀI TẬP ÁP DỤNG



        // Bài 1: Xây dựng chương trình quản lý danh bạ
        static void Bai1()
        {
            List<NguoiDung> danhBa = new List<NguoiDung>
            {
                new NguoiDung("Nguyễn Văn An", "0912345678"),
                new NguoiDung("Trần Thị Bình", "0987654321"),
                new NguoiDung("Lê Hoàng Cường", "0905112233"),
                new NguoiDung("Phạm Minh Dũng", "0934556677"),
                new NguoiDung("Đỗ Thu Hà", "0978998877")
            };

            Console.WriteLine("1. Danh sách danh bạ ban đầu:");
            InDanhBa(danhBa);

            // Thêm người dùng mới
            Console.WriteLine();
            Console.WriteLine("2. Chèn thêm người dùng mới: Vũ Quang Huy - 0966123456");
            danhBa.Add(new NguoiDung("Vũ Quang Huy", "0966123456"));
            InDanhBa(danhBa);

            // Tìm kiếm tuần tự theo số điện thoại hoặc tên
            string sdtCanTim = "0905112233";
            int idxTuyenTinh = TimKiemTuyenTinhDanhBa(danhBa, sdtCanTim);
            Console.WriteLine();
            Console.WriteLine($"3. Tìm kiếm tuần tự SĐT '{sdtCanTim}': " +
                (idxTuyenTinh != -1 ? $"Tìm thấy tại vị trí {idxTuyenTinh} -> {danhBa[idxTuyenTinh]}" : "Không tìm thấy"));

            // Sắp xếp danh sách theo tên người dùng trước khi tìm kiếm nhị phân
            SapXepDanhBaTheoTen(danhBa);
            Console.WriteLine();
            Console.WriteLine("4. Danh bạ sau khi sắp xếp theo tên (A -> Z):");
            InDanhBa(danhBa);

            // Tìm kiếm nhị phân theo tên người dùng
            string tenCanTim = "Phạm Minh Dũng";
            int idxNhiPhan = TimKiemNhiPhanDanhBa(danhBa, tenCanTim);
            Console.WriteLine();
            Console.WriteLine($"5. Tìm kiếm nhị phân tên '{tenCanTim}': " +
                (idxNhiPhan != -1 ? $"Tìm thấy tại vị trí {idxNhiPhan} -> {danhBa[idxNhiPhan]}" : "Không tìm thấy"));

            // Xóa người dùng khỏi danh bạ
            string tenCanXoa = "Lê Hoàng Cường";
            bool daXoa = XoaNguoiDung(danhBa, tenCanXoa);
            Console.WriteLine();
            Console.WriteLine($"6. Xóa người dùng '{tenCanXoa}': {(daXoa ? "Thành công" : "Không tìm thấy")}");
            InDanhBa(danhBa);
        }

        static void InDanhBa(List<NguoiDung> danhBa)
        {
            foreach (var nd in danhBa)
            {
                Console.WriteLine("  " + nd);
            }
        }

        static int TimKiemTuyenTinhDanhBa(List<NguoiDung> danhBa, string tuKhoa)
        {
            for (int i = 0; i < danhBa.Count; i++)
            {
                if (danhBa[i].SoDienThoai == tuKhoa ||
                    danhBa[i].Ten.Equals(tuKhoa, StringComparison.CurrentCultureIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        static void SapXepDanhBaTheoTen(List<NguoiDung> danhBa)
        {
            for (int i = 0; i < danhBa.Count - 1; i++)
            {
                for (int j = i + 1; j < danhBa.Count; j++)
                {
                    if (string.Compare(danhBa[i].Ten, danhBa[j].Ten, StringComparison.CurrentCulture) > 0)
                    {
                        NguoiDung temp = danhBa[i];
                        danhBa[i] = danhBa[j];
                        danhBa[j] = temp;
                    }
                }
            }
        }



        static int TimKiemNhiPhanDanhBa(List<NguoiDung> danhBa, string tenTarget)
        {
            int left = 0;
            int right = danhBa.Count - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int cmp = string.Compare(danhBa[mid].Ten, tenTarget, StringComparison.CurrentCulture);
                if (cmp == 0)
                    return mid;
                else if (cmp < 0)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }



        static bool XoaNguoiDung(List<NguoiDung> danhBa, string tenCanXoa)
        {
            for (int i = 0; i < danhBa.Count; i++)
            {
                if (danhBa[i].Ten.Equals(tenCanXoa, StringComparison.CurrentCultureIgnoreCase))
                {
                    danhBa.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        // Bài 2: Quản lý danh sách sinh viên sử dụng cây nhị phân tìm kiếm
        static void Bai2()
        {
            BSTSinhVien bst = new BSTSinhVien();


            // Chèn sinh viên vào cây theo MaSV
            bst.Insert(new SinhVienBST("10125194", "Nguyễn Tuấn Linh", 8.6));
            bst.Insert(new SinhVienBST("10125050", "Trần Minh Quân", 7.8));
            bst.Insert(new SinhVienBST("10125230", "Lê Thị Mai", 9.1));
            bst.Insert(new SinhVienBST("10125015", "Phạm Gia Bảo", 6.9));
            bst.Insert(new SinhVienBST("10125120", "Đỗ Hoàng Anh", 8.2));

            Console.WriteLine("1. Danh sách sinh viên duyệt trên cây BST (MaSV tăng dần):");
            bst.InOrder();


            // Tìm kiếm sinh viên dựa vào mã sinh viên
            string maTim = "10125120";
            NodeSV kq = bst.Search(maTim);
            Console.WriteLine();
            Console.WriteLine($"2. Tìm kiếm sinh viên có mã '{maTim}': " +
                (kq != null ? kq.Data.ToString() : "Không tìm thấy"));

            // Xóa sinh viên khỏi cây nhị phân dựa trên mã sinh viên
            string maXoa = "10125050";
            Console.WriteLine();
            Console.WriteLine($"3. Xóa sinh viên có mã '{maXoa}' khỏi cây BST...");
            bst.Delete(maXoa);

            Console.WriteLine("Danh sách sinh viên trên cây BST sau khi xóa (vẫn giữ tính chất BST):");
            bst.InOrder();
        }

        // BÀI TẬP TỰ THỰC HÀNH

        // TH5: Tìm kiếm trong dãy số

        static void TH5()
        {
            Console.Write("Nhập số phần tử của mảng (nhấn Enter để dùng mảng mẫu): ");
            string inputN = Console.ReadLine();
            int[] arr;
            int x;


            if (string.IsNullOrWhiteSpace(inputN))
            {
                arr = new int[] { 23, 5, 16, 8, 42, 15, 4, 9 };
                x = 16;
                Console.WriteLine("Sử dụng mảng mẫu: " + string.Join(" ", arr));
                Console.WriteLine($"Giá trị X cần tìm: {x}");
            }
            else
            {
                int n = int.Parse(inputN);
                arr = new int[n];
                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Nhập phần tử arr[{i}]: ");
                    arr[i] = int.Parse(Console.ReadLine());
                }
                Console.Write("Nhập giá trị X cần tìm: ");
                x = int.Parse(Console.ReadLine());
            }


            // 1. Linear Search
            int posLinear = LinearSearch(arr, x);
            Console.WriteLine();
            Console.WriteLine($"1. Linear Search (mảng gốc): " +
                (posLinear != -1 ? $"Tìm thấy {x} tại chỉ số {posLinear}" : $"Không tồn tại {x} trong dãy"));


            // 2. Binary Search
            int[] sortedArr = (int[])arr.Clone();
            Array.Sort(sortedArr);
            Console.WriteLine("   Mảng sau khi sắp xếp tăng dần: " + string.Join(" ", sortedArr));

            int posBinary = BinarySearch(sortedArr, x);
            Console.WriteLine($"2. Binary Search (mảng đã sắp xếp): " +
                (posBinary != -1 ? $"Tìm thấy {x} tại chỉ số {posBinary}" : $"Không tồn tại {x} trong dãy"));
        }

        static int LinearSearch(int[] arr, int target)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target)
                    return i;
            }
            return -1;
        }

        // Thuật toán Binary Search
        static int BinarySearch(int[] arr, int target)
        {
            int left = 0;
            int right = arr.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (arr[mid] == target)
                    return mid;
                else if (arr[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }
            return -1;
        }

        // TH6: Quản lý sinh viên
        static void TH6()
        {
            SinhVien[] ds = new SinhVien[]
            {
                new SinhVien("10125194", "Tuấn Linh", "22/02/2007", "Hưng Yên", "10125N.1", 8.6),
                new SinhVien("10125102", "Minh Thủy", "15/08/2007", "Hà Nội", "10125N.1", 8.9),
                new SinhVien("10125045", "Hoàng Nam", "10/05/2007", "Hải Dương", "10125N.1", 6.8),
                new SinhVien("10125210", "Bảo Châu", "03/11/2007", "Thái Bình", "10125N.1", 9.1),
                new SinhVien("10125088", "Gia Huy", "29/01/2007", "Nam Định", "10125N.1", 6.5)
            };

            Console.WriteLine("1. Danh sách sinh viên ban đầu:");
            foreach (var sv in ds)
            {
                Console.WriteLine("  " + sv);
            }

            // Chức năng 1: In danh sách sinh viên có ĐiểmTB > 7
            Console.WriteLine();
            Console.WriteLine("2. Danh sách sinh viên có Điểm TB > 7:");
            foreach (var sv in ds)
            {
                if (sv.DiemTB > 7.0)
                {
                    Console.WriteLine("  " + sv);
                }
            }

            // Chức năng 2: Xây dựng cây nhị phân tìm kiếm (BST) từ danh sách theo MaSV
            BSTQuanLy bst = new BSTQuanLy();
            foreach (var sv in ds)
            {
                bst.Insert(sv);
            }

            Console.WriteLine();
            Console.WriteLine("3. Duyệt cây BST sinh viên (sắp xếp theo MaSV tăng dần):");
            bst.InOrder();

            // Chức năng 3: Tìm kiếm nhanh sinh viên theo MaSV trong cây
            Console.WriteLine();
            Console.Write("Nhập Mã SV cần tìm trong cây BST (nhấn Enter để tìm mặc định '10125194'): ");
            string maCanTim = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(maCanTim))
            {
                maCanTim = "10125194";
            }

            NodeQuanLy found = bst.Search(maCanTim);
            Console.WriteLine($"Kết quả tìm kiếm Mã SV '{maCanTim}': " +
                (found != null ? found.Data.ToString() : "Không tìm thấy sinh viên này!"));
        }
    }
}