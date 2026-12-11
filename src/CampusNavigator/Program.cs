using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CampusNavigator
{
    // PHẦN CỦA: Hoàng Quân - menu và demo
    // Ứng dụng chỉ đường trong khuôn viên trường:
    //   Cây và đồ thị (Buổi 6): BFS, DFS tìm đường    Stack & Queue (Buổi 3): Queue cho BFS, Stack cho DFS lặp và nút Quay lại
    //   Tìm kiếm (Buổi 4): tra cứu địa điểm bằng tìm tuần tự và tìm nhị phân
    class Program
    {
        static CampusGraph g = new CampusGraph(0);                      // bản đồ (danh sách kề)
        static PlaceDirectory dir = new PlaceDirectory(new string[0]);  // tên đã sắp xếp cho tìm nhị phân
        static BackHistory history = new BackHistory();                 // Stack lịch sử tìm kiếm

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;   // để hiển thị tiếng Việt có dấu
            Console.InputEncoding = Encoding.UTF8;

            string path = Path.Combine(AppContext.BaseDirectory, "data", "map.txt");
            try
            {
                MapData map = MapLoader.Load(path);
                g = new CampusGraph(map);
                dir = new PlaceDirectory(g.Names);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi đọc file bản đồ: " + ex.Message);
                return;
            }

            // Chạy nhanh bằng tham số:  dotnet run -- demo | test | exp
            if (args.Length > 0)
            {
                string cmd = args[0];
                if (cmd == "demo") cmd = "7";
                else if (cmd == "test") cmd = "8";
                else if (cmd == "exp") cmd = "9";
                Dispatch(cmd);
                return;
            }

            while (true)
            {
                PrintMenu();
                Console.Write("Chọn chức năng: ");
                string? choice = Console.ReadLine();
                if (choice == null || choice.Trim() == "0") break;
                Console.WriteLine();
                Dispatch(choice.Trim());
                Console.WriteLine();
            }
            Console.WriteLine("Tạm biệt!");
        }

        static void PrintMenu()
        {
            Console.WriteLine("==================================================");
            Console.WriteLine("  CAMPUS NAVIGATOR - Chỉ đường trong khuôn viên trường");
            Console.WriteLine("==================================================");
            Console.WriteLine(" 1. Tìm đường ít chặng nhất (BFS)");
            Console.WriteLine(" 2. So sánh BFS và DFS");
            Console.WriteLine(" 3. Tra cứu địa điểm (tìm tuần tự và tìm nhị phân)");
            Console.WriteLine(" 4. Quay lại (lấy lần tìm gần nhất ra khỏi lịch sử)");
            Console.WriteLine(" 5. Đếm số thành phần liên thông");
            Console.WriteLine(" 6. Danh sách địa điểm");
            Console.WriteLine(" 7. Demo nhanh (dữ liệu chuẩn + trường hợp biên)");
            Console.WriteLine(" 8. Chạy bộ kiểm thử");
            Console.WriteLine(" 9. Chạy thực nghiệm đo thời gian");
            Console.WriteLine(" 0. Thoát");
            string? last = history.PeekLast();
            if (last == null) Console.WriteLine(" Lịch sử: (trống)");
            else Console.WriteLine(" Lịch sử: " + history.Count + " mục, gần nhất: " + last);
            Console.WriteLine("--------------------------------------------------");
        }

        static void Dispatch(string cmd)
        {
            try
            {
                switch (cmd)
                {
                    case "1": FindShortestPath(); break;
                    case "2": CompareBfsDfs(); break;
                    case "3": LookupPlace(); break;
                    case "4": GoBack(); break;
                    case "5": Console.WriteLine("Số thành phần liên thông: " + GraphAlgorithms.DemThanhPhan(g.Adj)); break;
                    case "6": ListPlaces(); break;
                    case "7": QuickDemo(); break;
                    case "8": TestRunner.RunAll(g); break;
                    case "9": Experiments.RunAll(g); break;
                    default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
                }
            }
            catch (NotImplementedException ex)
            {
                // Các hàm của Trinh và Phát có thể chưa viết xong
                Console.WriteLine("(!) Chức năng chưa được cài đặt: " + ex.Message);
            }
        }

        // ----------------------------------------------------------------
        // Nhập địa điểm: gõ tên (tìm bằng tìm nhị phân) hoặc gõ mã số
        // ----------------------------------------------------------------
        static int ReadPlace(string prompt)
        {
            Console.Write(prompt);
            string? text = Console.ReadLine();
            if (text == null) return -1;
            return FindPlace(text.Trim());
        }

        static int FindPlace(string text)
        {
            if (int.TryParse(text, out int id) && id >= 0 && id < g.N) return id;

            int pos = PlaceSearch.BinarySearch(dir.SortedNames, text);   // Buổi 4
            if (pos == -1)
            {
                Console.WriteLine("Không tìm thấy địa điểm \"" + text + "\". Chọn 6 để xem danh sách.");
                return -1;
            }
            return dir.SortedIds[pos];
        }

        // Mã đỉnh theo tên chính xác (dùng cho demo)
        static int IdOf(string name)
        {
            return Array.IndexOf(g.Names, name);
        }

        // ----------------------------------------------------------------
        // Các chức năng
        // ----------------------------------------------------------------
        static void FindShortestPath()
        {
            int s = ReadPlace("Điểm xuất phát: ");
            if (s < 0) return;
            int t = ReadPlace("Điểm đến: ");
            if (t < 0) return;
            ShowBfsRoute(s, t);
        }

        static void CompareBfsDfs()
        {
            int s = ReadPlace("Điểm xuất phát: ");
            if (s < 0) return;
            int t = ReadPlace("Điểm đến: ");
            if (t < 0) return;
            CompareRoutes(s, t);
        }

        // BFS (dùng Queue): đường ít chặng nhất. Tìm thấy thì đưa vào lịch sử (Push).
        static void ShowBfsRoute(int s, int t)
        {
            var par = new int[g.N];
            Array.Fill(par, -1);
            GraphAlgorithms.BFS(g.Adj, s, par);
            List<int> path = GraphAlgorithms.DuongDi(par, s, t);

            Console.WriteLine("[BFS - ít chặng nhất] " + g.Names[s] + " -> " + g.Names[t]);
            if (path.Count == 0)
            {
                Console.WriteLine("  Không có đường đi giữa hai địa điểm.");
                return;
            }
            PrintPath(path);
            history.Push(g.Names[s] + " -> " + g.Names[t] + " (BFS, " + (path.Count - 1) + " chặng)");
        }

        // So sánh BFS với hai bản DFS (đệ quy và dùng Stack)
        static void CompareRoutes(int s, int t)
        {
            ShowBfsRoute(s, t);

            var par = new int[g.N];
            Array.Fill(par, -1);
            GraphAlgorithms.DFS(g.Adj, s, new bool[g.N], par);
            ShowDfsRoute("DFS đệ quy", par, s, t);

            par = new int[g.N];
            Array.Fill(par, -1);
            GraphAlgorithms.DFSLap(g.Adj, s, new bool[g.N], par);
            ShowDfsRoute("DFS dùng Stack", par, s, t);
            Console.WriteLine("  (BFS luôn cho đường ít chặng nhất; DFS chỉ cho MỘT đường đi, có thể dài hơn)");
        }

        static void ShowDfsRoute(string title, int[] par, int s, int t)
        {
            List<int> path = GraphAlgorithms.DuongDi(par, s, t);
            Console.WriteLine("[" + title + "]");
            if (path.Count == 0) Console.WriteLine("  Không có đường đi giữa hai địa điểm.");
            else PrintPath(path);
        }

        static void PrintPath(List<int> path)
        {
            var sb = new StringBuilder();
            int total = 0;
            for (int i = 0; i < path.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(" -> ");
                    total += g.EdgeWeight(path[i - 1], path[i]);
                }
                sb.Append(g.Names[path[i]]);
            }
            Console.WriteLine("  Đường đi: " + sb);
            Console.WriteLine("  Số chặng: " + (path.Count - 1) + ", tổng khoảng cách: " + total + " m");
        }

        static void LookupPlace()
        {
            Console.Write("Tên địa điểm cần tra cứu: ");
            string? text = Console.ReadLine();
            if (text == null) return;
            LookupPlaceByName(text.Trim());
        }

        // Tìm cùng một tên bằng hai thuật toán để so sánh
        static void LookupPlaceByName(string text)
        {
            int a = PlaceSearch.SequentialSearch(g.Names, text);           // tuần tự trên danh sách gốc
            int b = PlaceSearch.BinarySearch(dir.SortedNames, text);       // nhị phân trên danh sách đã sắp xếp
            Console.WriteLine("Tra cứu \"" + text + "\":");
            Console.WriteLine("  Tìm tuần tự:  " + (a == -1 ? "không thấy" : "mã " + a + " - " + g.Names[a]));
            Console.WriteLine("  Tìm nhị phân: " + (b == -1 ? "không thấy" : "mã " + dir.SortedIds[b] + " - " + dir.SortedNames[b]));
        }

        // Nút "Quay lại": Pop lần tìm gần nhất ra khỏi lịch sử
        static void GoBack()
        {
            string? last = history.Back();
            if (last == null) Console.WriteLine("Lịch sử trống, chưa có gì để quay lại.");
            else Console.WriteLine("Quay lại lần tìm gần nhất: " + last + " (còn " + history.Count + " mục)");
        }

        static void ListPlaces()
        {
            Console.WriteLine("Danh sách " + g.N + " địa điểm:");
            for (int i = 0; i < g.N; i++)
                Console.WriteLine("  " + i + "  " + g.Names[i] + "  (nối với " + g.Adj[i].Count + " địa điểm)");
        }

        // Demo 3 phút theo yêu cầu của thầy: dữ liệu chuẩn + một trường hợp biên
        static void QuickDemo()
        {
            int cong = IdOf("Cổng chính"), ktx = IdOf("Ký túc xá"), nhaThiDau = IdOf("Nhà thi đấu");
            if (cong < 0 || ktx < 0 || nhaThiDau < 0)
            {
                Console.WriteLine("File dữ liệu không có đủ địa điểm dùng cho demo.");
                return;
            }
            Console.WriteLine("=== DEMO 1: dữ liệu chuẩn ===");
            CompareRoutes(cong, ktx);
            Console.WriteLine();
            Console.WriteLine("=== DEMO 2: trường hợp biên (không có đường đi) ===");
            ShowBfsRoute(cong, nhaThiDau);
            Console.WriteLine();
            Console.WriteLine("=== DEMO 3: tra cứu địa điểm (gõ chữ thường) ===");
            LookupPlaceByName("thư viện");
        }
    }
}
