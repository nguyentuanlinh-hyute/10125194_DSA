using System;
using System.Text;

namespace Buoi03_Stack_Queue
{
    public class CustomStack<T>
    {
        private T[] stackArray;
        private int top;
        private int maxSize;

        public CustomStack(int size = 100)
        {
            maxSize = size;
            stackArray = new T[maxSize];
            top = -1;
        }

        public bool IsEmpty() => top == -1;
        public bool IsFull() => top == maxSize - 1;
        public int Count => top + 1;

        public void Push(T item)
        {
            if (IsFull())
            {
                Console.WriteLine("Stack đầy, không thể thêm!");
                return;
            }
            stackArray[++top] = item;
        }

        public T Pop()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Stack rỗng!");
            return stackArray[top--];
        }

        public T Peek()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Stack rỗng!");
            return stackArray[top];
        }

        public void Clear()
        {
            top = -1;
        }

        public void PrintFromBottomToTop()
        {
            if (IsEmpty())
            {
                Console.Write("(Rỗng)");
                return;
            }
            for (int i = 0; i <= top; i++)
            {
                Console.Write(stackArray[i] + (i < top ? " -> " : ""));
            }
        }
    }

    public class CustomQueue<T>
    {
        private T[] Q;
        private int front;
        private int rear;
        private int max;
        private int count;

        public CustomQueue(int N = 100)
        {
            max = N;
            Q = new T[max];
            front = 0;
            rear = -1;
            count = 0;
        }

        public bool IsEmpty() => count == 0;
        public bool IsFull() => count == max;
        public int Count => count;

        public void Enqueue(T item)
        {
            if (IsFull())
            {
                Console.WriteLine("Hàng đợi đầy, không thể thêm!");
                return;
            }
            rear = (rear + 1) % max;
            Q[rear] = item;
            count++;
        }

        public T Dequeue()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Hàng đợi rỗng!");
            T item = Q[front];
            front = (front + 1) % max;
            count--;
            return item;
        }

        public T Front()
        {
            if (IsEmpty())
                throw new InvalidOperationException("Hàng đợi rỗng!");
            return Q[front];
        }

        public void PrintQueue()
        {
            if (IsEmpty())
            {
                Console.WriteLine("   [Trạng thái hàng đợi]: Đang trống.");
                return;
            }
            Console.Write("   [Trạng thái hàng đợi]: ");
            for (int i = 0; i < count; i++)
            {
                int index = (front + i) % max;
                Console.Write(Q[index] + (i < count - 1 ? " | " : ""));
            }
            Console.WriteLine();
        }
    }

    // LỚP ĐỐI TƯỢNG PHỤC VỤ MÔ PHỎNG
    // Bài 3: Khung ngăn xếp (Stack Frame)
    public class StackFrameInfo
    {
        public string FunctionName { get; set; }
        public string Parameters { get; set; }
        public string ReturnAddress { get; set; }

        public StackFrameInfo(string name, string param, string retAddr)
        {
            FunctionName = name;
            Parameters = param;
            ReturnAddress = retAddr;
        }

        public override string ToString() => $"{FunctionName}({Parameters}) [Ret: {ReturnAddress}]";
    }

    // Bài 4: Yêu cầu in ấn
    public class PrintJob
    {
        public int JobId { get; set; }
        public string DocumentName { get; set; }
        public int Pages { get; set; }

        public PrintJob(int id, string name, int pages)
        {
            JobId = id;
            DocumentName = name;
            Pages = pages;
        }

        public override string ToString() => $"#{JobId}: {DocumentName} ({Pages} trang)";
    }

    // Bài 5: Gói tin mạng
    public class DataPacket
    {
        public int PacketId { get; set; }
        public string Payload { get; set; }
        public int LatencyMs { get; set; }
        public bool IsCorrupted { get; set; }

        public DataPacket(int id, string payload, int latencyMs, bool isCorrupted = false)
        {
            PacketId = id;
            Payload = payload;
            LatencyMs = latencyMs;
            IsCorrupted = isCorrupted;
        }

        public override string ToString() => $"Gói #{PacketId} [\"{Payload}\", trễ {LatencyMs}ms]";
    }

    // Bài 6: Khách hàng tại ngân hàng / Trung tâm CSKH
    public class Customer
    {
        public int TicketNumber { get; set; }
        public string FullName { get; set; }
        public string ArrivalTime { get; set; }
        public string ServiceType { get; set; }

        public Customer(int ticket, string name, string time, string service)
        {
            TicketNumber = ticket;
            FullName = name;
            ArrivalTime = time;
            ServiceType = service;
        }

        public override string ToString() => $"[Số {TicketNumber:D3} - {FullName} | Đến: {ArrivalTime} | DV: {ServiceType}]";
    }

    // MAIN
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Bài 1: Kiểm tra tính đúng đắn của biểu thức toán học");
            Bai1();

            Console.WriteLine("\nBài 2: Mô phỏng lịch sử trình duyệt web");
            Bai2();

            Console.WriteLine("\nBài 3: Mô phỏng quá trình thực thi chương trình (Function Call Stack)");
            Bai3();

            Console.WriteLine("\n Bài 4: Mô phỏng hệ thống in ấn");
            Bai4();

            Console.WriteLine("\nBài 5: Mô phỏng đường truyền dữ liệu");
            Bai5();

            Console.WriteLine("\nBài 6: Mô phỏng quản lý hàng đợi tại Trung tâm Dịch vụ Khách hàng / Ngân hàng");
            Bai6();
        }

        // BÀI 1
        static void Bai1()
        {
            string[] testExpressions =
            {
                "{[a + b] * (c - d)} / [e + (f * g)]",
                "((a + b) * [c - d)",
                "{a + [b * (c + d)]}}",
                "[(2 + 3) * {4 - 1}]"
            };

            foreach (string expr in testExpressions)
            {
                bool isValid = CheckBalancedBrackets(expr);
                Console.WriteLine($"Biểu thức: {expr,-38} => {(isValid ? "HỢP LỆ" : "KHÔNG HỢP LỆ")}");
            }
        }

        static bool CheckBalancedBrackets(string expression)
        {
            CustomStack<char> stack = new CustomStack<char>(expression.Length + 1);

            foreach (char ch in expression)
            {
                if (ch == '(' || ch == '[' || ch == '{')
                {
                    stack.Push(ch);
                }
                else if (ch == ')' || ch == ']' || ch == '}')
                {
                    if (stack.IsEmpty()) return false;

                    char topChar = stack.Pop();
                    if ((ch == ')' && topChar != '(') ||
                        (ch == ']' && topChar != '[') ||
                        (ch == '}' && topChar != '{'))
                    {
                        return false;
                    }
                }
            }

            return stack.IsEmpty();
        }

        // BÀI 2
        static void Bai2()
        {
            CustomStack<string> backStack = new CustomStack<string>();

            CustomStack<string> forwardStack = new CustomStack<string>();
            string currentPage = "https://utehy.edu.vn";

            void Visit(string url)
            {
                backStack.Push(currentPage);
                currentPage = url;
                forwardStack.Clear();
                Console.WriteLine($"[Truy cập mới] -> {currentPage}");
            }

            void Back()
            {
                if (backStack.IsEmpty())
                {
                    Console.WriteLine("[Back] -> Không thể quay lại (Lịch sử Back trống).");
                    return;
                }
                forwardStack.Push(currentPage);
                currentPage = backStack.Pop();
                Console.WriteLine($"[Nhấn Back]    -> Quay về: {currentPage}");
            }

            void Forward()
            {
                if (forwardStack.IsEmpty())
                {
                    Console.WriteLine("[Forward] -> Không thể chuyển tiếp (Lịch sử Forward trống).");
                    return;
                }
                backStack.Push(currentPage);
                currentPage = forwardStack.Pop();
                Console.WriteLine($"[Nhấn Forward] -> Tiến tới: {currentPage}");
            }

            Console.WriteLine($"Trang khởi đầu: {currentPage}");
            Visit("https://github.com");
            Visit("https://learn.microsoft.com/dotnet");
            Visit("https://stackoverflow.com");

            Back();
            Back();
            Forward();

            Visit("https://leetcode.com"); 
            Forward();
        }






        // BÀI 3
        static void Bai3()
        {
            CustomStack<StackFrameInfo> callStack = new CustomStack<StackFrameInfo>();

            void CallFunction(string name, string param, string retAddr)
            {
                StackFrameInfo frame = new StackFrameInfo(name, param, retAddr);
                callStack.Push(frame);
                Console.WriteLine($">>> Gọi hàm: {frame}");
                Console.Write("    Call Stack hiện tại: ");
                callStack.PrintFromBottomToTop();
                Console.WriteLine();
            }

            void ReturnFunction()
            {
                if (callStack.IsEmpty())
                {
                    Console.WriteLine("Call Stack rỗng, chương trình đã kết thúc.");
                    return;
                }
                StackFrameInfo finished = callStack.Pop();
                Console.WriteLine($"<<< Trả về từ hàm: {finished.FunctionName}() -> Quay lại {finished.ReturnAddress}");
                Console.Write("    Call Stack hiện tại: ");
                callStack.PrintFromBottomToTop();
                Console.WriteLine();
            }

            CallFunction("Main", "args", "OS_Exit");

            CallFunction("TinhTongMang", "arr, n=5", "Main:line_12");

            CallFunction("KiemTraSoNguyenTo", "x=7", "TinhTongMang:line_28");
            ReturnFunction();
            ReturnFunction();
            ReturnFunction();
        }



        // BÀI 4: FIFO QUEUE
        static void Bai4()
        {
            CustomQueue<PrintJob> printQueue = new CustomQueue<PrintJob>();

            void AddPrintJob(PrintJob job)
            {
                printQueue.Enqueue(job);
                Console.WriteLine($"+ Thêm lệnh in: {job}");
            }

            void ProcessPrintJob()
            {
                if (printQueue.IsEmpty())
                {
                    Console.WriteLine("- Máy in rảnh: Không có tài liệu nào trong hàng đợi.");
                    return;
                }
                PrintJob current = printQueue.Dequeue();
                Console.WriteLine($"- Đang in xong: {current}");
            }

            AddPrintJob(new PrintJob(101, "BaoCao_CTDL.pdf", 15));

            AddPrintJob(new PrintJob(102, "DeCuong_OnTap.docx", 8));

            AddPrintJob(new PrintJob(103, "BieuMau_DangKy.pdf", 2));
            printQueue.PrintQueue();

            ProcessPrintJob();
            ProcessPrintJob();
            AddPrintJob(new PrintJob(104, "Slide_BaiGiang.pptx", 24));
            printQueue.PrintQueue();

            while (!printQueue.IsEmpty())
            {
                ProcessPrintJob();
            }
            ProcessPrintJob();
        }




        // BÀI 5: MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU MẠNG
        static void Bai5()
        {
            CustomQueue<DataPacket> networkBuffer = new CustomQueue<DataPacket>();

            networkBuffer.Enqueue(new DataPacket(1, "SYN_HANDSHAKE", 12));
            networkBuffer.Enqueue(new DataPacket(2, "AUTH_TOKEN_XYZ", 18));
            networkBuffer.Enqueue(new DataPacket(3, "DATA_CHUNK_01", 45, isCorrupted: true));
            networkBuffer.Enqueue(new DataPacket(4, "DATA_CHUNK_02", 20));
            networkBuffer.Enqueue(new DataPacket(5, "FIN_CLOSE", 10));

            Console.WriteLine($"Đã đưa {networkBuffer.Count} gói tin vào hàng đợi truyền tải:");

            networkBuffer.PrintQueue();

            Console.WriteLine("\nBắt đầu xử lý gói tin tại bên nhận theo thứ tự FIFO:");
            while (!networkBuffer.IsEmpty())
            {

                DataPacket pkt = networkBuffer.Dequeue();
                if (pkt.IsCorrupted)
                {
                    Console.WriteLine($"[LỖI TRUYỀN] {pkt} -> Gói tin bị hỏng checksum, yêu cầu gửi lại (NACK)!");
                }
                else
                {
                    Console.WriteLine($"[THÀNH CÔNG] {pkt} -> Đã giải mã và xác nhận (ACK).");
                }
            }
        }






        // BÀI 6: MÔ PHỎNG HÀNG ĐỢI TẠI NGÂN HÀNG / TRUNG TÂM DỊCH VỤ KHÁCH HÀNG
        static void Bai6()
        {
            CustomQueue<Customer> serviceQueue = new CustomQueue<Customer>();

            void CustomerArrive(Customer c)
            {
                serviceQueue.Enqueue(c);
                Console.WriteLine($"[+] Khách hàng đến: {c}");

                serviceQueue.PrintQueue();
            }

            void ServeNextCustomer(string counterName)
            {
                if (serviceQueue.IsEmpty())
                {
                    Console.WriteLine($"[{counterName}] Hiện không có khách hàng nào đang chờ.");
                    return;
                }
                Customer next = serviceQueue.Dequeue();
                Console.WriteLine($"[->] {counterName} mời phục vụ: {next}");

                serviceQueue.PrintQueue();
            }

            CustomerArrive(new Customer(1, "Nguyễn Văn An", "08:05", "Mở thẻ tín dụng"));
            CustomerArrive(new Customer(2, "Trần Thị Bình", "08:07", "Nộp tiền mặt"));
            CustomerArrive(new Customer(3, "Lê Hoàng Cường", "08:10", "Vay vốn tiêu dùng"));



            ServeNextCustomer("Quầy 01");

            CustomerArrive(new Customer(4, "Phạm Minh Dung", "08:12", "Cấp lại mật khẩu Internet Banking"));
            ServeNextCustomer("Quầy 02");
            ServeNextCustomer("Quầy 01");
            ServeNextCustomer("Quầy 02");
            ServeNextCustomer("Quầy 01");
        }
    }
}