using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace CampusNavigator
{
    // PHẦN CỦA: Tấn Phát - thực nghiệm đo thời gian (kết quả đưa vào báo cáo mục 7, 8)
    // Chạy bằng menu số 9 hoặc:  dotnet run -- exp
    static class Experiments
    {
        public static void RunAll(CampusGraph g)
        {
            Console.WriteLine("=== THỰC NGHIỆM ĐO THỜI GIAN ===");
            ThucNghiemTimKiem();
            ThucNghiemDoThi();
        }

        // Thực nghiệm đo thời gian tìm kiếm tuần tự và nhị phân trên mảng tên địa điểm lớn.
        static void ThucNghiemTimKiem()
        {
            // Các kích thước mảng cần thử nghiệm
            int[] sizes = new int[] { 100_000, 200_000, 400_000, 800_000, 1_600_000 };

            // Số lượng khóa ngẫu nhiên cần tìm kiếm
            int numKeys = 500;

            //Cố định Random để lần nào cũng giống nhau
            Random rand = new Random(12345);

            // Thực hiện thử nghiệm cho từng kích thước mảng
            foreach (int n in sizes)
            {
                //1. Tạo mảng tên đã sắp xếp
                string[] names = new string[n];
                for (int i = 0; i < n; i++)
                {
                    names[i] = "P" + i.ToString("D8");
                }

                //2. Chọn các khóa ngẫu nhiên
                string[] keys = new string[numKeys];
                for (int i = 0; i < numKeys; i++)
                {
                    int randomIndex = rand.Next(n);
                    keys[i] = names[randomIndex];
                }

                // Mảng riêng cho tìm kiếm lính canh: có thêm 1 ô cuối để đặt lính canh
                // (làm trước khi bấm giờ để thời gian sao chép không bị tính vào kết quả)
                string[] m = new string[n + 1];
                Array.Copy(names, m, n);

                // Chạy thử để tránh ảnh hưởng của JIT
                PlaceSearch.SequentialSearch(names, keys[0]);
                PlaceSearch.BinarySearch(names, keys[0]);
                PlaceSearch.SentinelSearch(m, n, keys[0]);

                //3. Đo thời gian tìm kiếm tuần tự
                Stopwatch sw = Stopwatch.StartNew();
                for (int i = 0; i < numKeys; i++)
                {
                    PlaceSearch.SequentialSearch(names, keys[i]);
                }
                sw.Stop();
                double thoiGianTuanTu = sw.Elapsed.TotalMilliseconds;

                //4. Đo thời gian tìm kiếm nhị phân
                sw.Restart();
                for (int i = 0; i < numKeys; i++)
                {
                    PlaceSearch.BinarySearch(names, keys[i]);
                }
                sw.Stop();
                double thoiGianNhiPhan = sw.Elapsed.TotalMilliseconds;

                //5. Đo thời gian tìm kiếm tuần tự có lính canh
                sw.Restart();
                for (int i = 0; i < numKeys; i++)
                {
                    PlaceSearch.SentinelSearch(m, n, keys[i]);
                }
                sw.Stop();
                double thoiGianLinhCanh = sw.Elapsed.TotalMilliseconds;

                Console.WriteLine($"n = {n} | tuần tự: {thoiGianTuanTu} ms | nhị phân: {thoiGianNhiPhan} ms | lính canh: {thoiGianLinhCanh} ms");
            }
        }

        // So sánh BFS và DFS trên đồ thị lớn
        static void ThucNghiemDoThi()
        {

            const int n = 100_000; // số đỉnh
            const int m = 300_000; // số cạnh
            const int soLuot = 20; // số lượt lặp để đo thời gian trung bình

            var rnd = new Random(12345);
            var g = new CampusGraph(n);
            for (int k = 0; k < m; k++)
            {
                int u = rnd.Next(n);
                int v = rnd.Next(n);
                g.ThemCanh(u, v, 1);
            }

            int s = 0; // đỉnh xuất phát
            int t = n - 1; // đỉnh đích
            var partBFS = new int[n];
            var partDFS = new int[n];

            // Định nghĩa các hành động cho BFS và DFS
            Action bfs = () =>
            {
                Array.Fill(partBFS, -1);
                GraphAlgorithms.BFS(g.Adj, s, partBFS);
            };
            Action dfs = () =>
            {
                Array.Fill(partDFS, -1);
                GraphAlgorithms.DFSLap(g.Adj, s, new bool[n], partDFS);
            };

            // Chạy thử để tránh ảnh hưởng của JIT
            bfs();
            dfs();

            Stopwatch sw = Stopwatch.StartNew();
            // Đo thời gian trung bình của BFS
            for (int l = 0; l < soLuot; l++)
            {
                bfs();
            }
            sw.Stop();
            double thoiGianBFS = sw.Elapsed.TotalMilliseconds / soLuot;
            sw.Restart();
            // Đo thời gian trung bình của DFS
            for (int l = 0; l < soLuot; l++)
            {
                dfs();
            }
            sw.Stop();
            double thoiGianDFS = sw.Elapsed.TotalMilliseconds / soLuot;

            // So sánh độ dài đường đi từ s đến t mà BFS và DFS tìm được
            List<int> doDaiBFS = GraphAlgorithms.DuongDi(partBFS, s, t);
            List<int> doDaiDFS = GraphAlgorithms.DuongDi(partDFS, s, t);
            if (doDaiBFS.Count > 0 && doDaiDFS.Count > 0)
            {
                Console.WriteLine(
                    $"Độ dài đường đi từ {s} đến {t}: " +
                    $"BFS: {doDaiBFS.Count - 1} chặng | " +
                    $"DFS: {doDaiDFS.Count - 1} chặng"
                );
            }
            else
            {
                Console.WriteLine($"Không tìm thấy đường đi từ {s} đến {t} bằng BFS hoặc DFS.");
            }

            Console.WriteLine($"Thời gian trung bình: BFS: {thoiGianBFS:F2} ms | DFS: {thoiGianDFS:F2} ms");
        }
    }
}
