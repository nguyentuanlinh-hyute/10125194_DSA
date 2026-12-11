using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi04_Cay
{
    // Định nghĩa cấu trúc dl nút cây
    class Node
    {
        public int Data;
        public Node Left;
        public Node Right;

        public Node(int data)
        {
            Data = data;
            Left = null;
            Right = null;
        }
    }

    // Lớp cây nhị phân 
    class BinaryTree
    {
        public Node Root;

        public BinaryTree()
        {
            Root = null;
        }

        public void Insert(int data)
        {
            Root = InsertRec(Root, data);
        }

        private Node InsertRec(Node root, int data)
        {
            if (root == null)
            {
                root = new Node(data);
                return root;
            }
            if (data < root.Data)
                root.Left = InsertRec(root.Left, data);
            else if (data > root.Data)
                root.Right = InsertRec(root.Right, data);

            return root;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Khởi tạo cây mẫu
            BinaryTree tree = new BinaryTree();
            int[] values = { 15, 10, 20, 6, 16, 25, 18 };
            foreach (int v in values)
            {
                tree.Insert(v);
            }
            Node root = tree.Root;

            Console.WriteLine("Cây mẫu được khởi tạo với các giá trị (theo thứ tự chèn): 15, 10, 20, 6, 16, 25, 18");
            Console.WriteLine("==========================================================================");

 
            Console.WriteLine("\n=== Bài 1: Đếm số nút trên cây nhị phân ===");
            Bai1(root);

            Console.WriteLine("\n=== Bài 2: Tính tổng giá trị các nút trên cây nhị phân ===");
            Bai2(root);

            Console.WriteLine("\n=== Bài 3: Hiển thị giá trị các nút trên cây nhị phân ===");
            Bai3(root);

            Console.WriteLine("\n=== Bài 4: Hiển thị giá trị các nút có giá trị chẵn ===");
            Bai4(root);

            Console.WriteLine("\n=== Bài 5: Đếm số nút có giá trị chẵn ===");
            Bai5(root);

            Console.WriteLine("\n=== Bài 6: Đếm số con của một nút trên cây nhị phân ===");
            Bai6(root);

            Console.WriteLine("\n=== Bài 7: Hiển thị giá trị các nút trên cây con trái ===");
            Bai7(root);

            Console.WriteLine("\n=== Bài 8: Duyệt cây nhị phân theo các thứ tự ===");
            Bai8(root);

            // BÀI TẬP TỰ THỰC HÀNH
            Console.WriteLine("\n==========================================================================");
            Console.WriteLine("=== TH3: Hàm Count(T) đếm số nút trên cây nhị phân ===");
            TH3(root);

            Console.WriteLine("\n=== TH4: Hiển thị giá trị các nút theo NLR, LNR, LRN ===");
            TH4(root);

            Console.WriteLine("\n=== TH5: Hàm Sum(T) tính tổng giá trị các nút ===");
            TH5(root);

            Console.WriteLine("\n=== TH6: Hàm PrintEven(T) in ra các giá trị chẵn (duyệt NLR) ===");
            TH6(root);

            Console.WriteLine("\n=== TH7: Hàm CountEven(T) đếm số nút có giá trị chẵn ===");
            TH7(root);
        }

        // CÁC HÀM XỬ LÝ 
      

        // Bài 1: Đếm số nút trên cây nhị phân
        static void Bai1(Node root)
        {
            Console.WriteLine($"Tổng số nút trên cây: {Count(root)}");
        }

        // Bài 2: Tính tổng giá trị các nút trên cây nhị phân
        static void Bai2(Node root)
        {
            Console.WriteLine($"Tổng giá trị các nút trên cây: {Sum(root)}");
        }

        // Bài 3: Hiển thị giá trị các nút trên cây nhị phân
        static void Bai3(Node root)
        {
            Console.Write("Giá trị các nút trên cây (duyệt NLR): ");
            PreOrderTraversal(root);
            Console.WriteLine();
        }

        // Bài 4: Hiển thị giá trị các nút có giá trị chẵn trên cây nhị phân
        static void Bai4(Node root)
        {
            Console.Write("Các nút có giá trị chẵn: ");
            PrintEven(root);
            Console.WriteLine();
        }

        // Bài 5: Đếm số nút có giá trị chẵn trên cây nhị phân
        static void Bai5(Node root)
        {
            Console.WriteLine($"Số lượng nút có giá trị chẵn: {CountEven(root)}");
        }

        // Bài 6: Đếm số con của một nút trên cây nhị phân
        static void Bai6(Node root)
        {
            // Kiểm tra thử với nút gốc
            int[] testValues = { 15, 20, 16, 6 };
            foreach (int val in testValues)
            {
                Node target = FindNode(root, val);
                int childrenCount = CountChildren(target);
                Console.WriteLine($"Nút có giá trị {val} có {childrenCount} nút con trực tiếp.");
            }
        }

        static Node FindNode(Node root, int value)
        {
            if (root == null) return null;
            if (root.Data == value) return root;
            Node leftSearch = FindNode(root.Left, value);
            if (leftSearch != null) return leftSearch;
            return FindNode(root.Right, value);
        }

        static int CountChildren(Node node)
        {
            if (node == null) return 0;
            int count = 0;
            if (node.Left != null) count++;
            if (node.Right != null) count++;
            return count;
        }

        // Bài 7: Hiển thị giá trị các nút trên cây con trái của cây nhị phân
        static void Bai7(Node root)
        {
            if (root == null || root.Left == null)
            {
                Console.WriteLine("Cây rỗng hoặc không có cây con trái.");
                return;
            }
            Console.Write("Giá trị các nút trên cây con trái của gốc (duyệt NLR): ");
            PreOrderTraversal(root.Left);
            Console.WriteLine();
        }

        // Bài 8: Duyệt cây nhị phân theo các thứ tự (NLR, LNR, LRN - cả đệ quy & ngăn xếp)
        static void Bai8(Node root)
        {
            Console.Write("1. Duyệt thứ tự trước (NLR - Pre-order): ");
            PreOrderTraversal(root);
            Console.WriteLine();

            Console.Write("2. Duyệt thứ tự giữa (LNR - In-order):   ");
            InOrderTraversal(root);
            Console.WriteLine();

            Console.Write("3. Duyệt thứ tự sau (LRN - Post-order):  ");
            PostOrderTraversal(root);
            Console.WriteLine();

            Console.Write("4. Duyệt thứ tự sau dùng Stack (LRN):    ");
            PostOrderTraversalStack(root);
            Console.WriteLine();
        }

   

        // TH3: Viết hàm Count(T) trả về tổng số nút của cây
        static void TH3(Node T)
        {
            Console.WriteLine($"Count(T) = {Count(T)}");
        }

        public static int Count(Node T)
        {
            if (T == null) return 0;
            else
                return Count(T.Left) + Count(T.Right) + 1;
        }

        // TH4: Xây dựng chương trình hiển thị giá trị các nút theo NLR, LNR, LRN
        static void TH4(Node T)
        {
            Console.Write("NLR (Pre-order):  ");
            PreOrderTraversal(T);
            Console.WriteLine();

            Console.Write("LNR (In-order):   ");
            InOrderTraversal(T);
            Console.WriteLine();

            Console.Write("LRN (Post-order): ");
            PostOrderTraversal(T);
            Console.WriteLine();
        }

        // TH5: Viết hàm Sum(T) tính tổng info của toàn bộ nút
        static void TH5(Node T)
        {
            Console.WriteLine($"Sum(T) = {Sum(T)}");
        }

        public static long Sum(Node T)
        {
            if (T == null) return 0;
            return T.Data + Sum(T.Left) + Sum(T.Right);
        }

        // TH6: In tất cả nút có info chẵn theo duyệt NLR
        static void TH6(Node T)
        {
            Console.Write("PrintEven(T): ");
            PrintEven(T);
            Console.WriteLine();
        }

        public static void PrintEven(Node T)
        {
            if (T != null)
            {
                if (T.Data % 2 == 0) Console.Write(T.Data + " ");
                PrintEven(T.Left);
                PrintEven(T.Right);
            }
        }

        // TH7: Viết CountEven(T) đếm số nút có giá trị chẵn
        static void TH7(Node T)
        {
            Console.WriteLine($"CountEven(T) = {CountEven(T)}");
        }

        public static int CountEven(Node T)
        {
            if (T == null) return 0;
            if (T.Data % 2 == 0)
                return 1 + CountEven(T.Left) + CountEven(T.Right);
            else
                return CountEven(T.Left) + CountEven(T.Right);
        }

       

        // Duyệt theo thứ tự trước - Đệ quy
        public static void PreOrderTraversal(Node root)
        {
            if (root != null)
            {
                Console.Write(root.Data + " ");
                PreOrderTraversal(root.Left);
                PreOrderTraversal(root.Right);
            }
        }

        // Duyệt theo thứ tự giữa - Đệ quy
        public static void InOrderTraversal(Node root)
        {
            if (root != null)
            {
                InOrderTraversal(root.Left);
                Console.Write(root.Data + " ");
                InOrderTraversal(root.Right);
            }
        }

        // Duyệt theo thứ tự sau - Cách 1: Sử dụng đệ quy
        public static void PostOrderTraversal(Node root)
        {
            if (root != null)
            {
                PostOrderTraversal(root.Left);
                PostOrderTraversal(root.Right);
                Console.Write(root.Data + " ");
            }
        }

        // Duyệt theo thứ tự sau - Cách 2: Sử dụng ngăn xếp
        public static void PostOrderTraversalStack(Node root)
        {
            if (root == null)
                return;

            Stack<Node> stack1 = new Stack<Node>();
            Stack<Node> stack2 = new Stack<Node>();
            stack1.Push(root);

            while (stack1.Count > 0)
            {
                Node node = stack1.Pop();
                stack2.Push(node);

                if (node.Left != null)
                    stack1.Push(node.Left);

                if (node.Right != null)
                    stack1.Push(node.Right);
            }

            while (stack2.Count > 0)
            {
                Node node = stack2.Pop();
                Console.Write(node.Data + " ");
            }
        }
    }
}