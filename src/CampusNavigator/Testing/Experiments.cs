using System;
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

                // Chạy thử để tránh ảnh hưởng của JIT
                PlaceSearch.SequentialSearch(names, keys[0]);
                PlaceSearch.BinarySearch(names, keys[0]);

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

                Console.WriteLine($"n = {n} | tuần tự: {thoiGianTuanTu} ms | nhị phân: {thoiGianNhiPhan} ms");
            }
        }

        // So sánh BFS và DFS trên đồ thị lớn
        static void ThucNghiemDoThi()
        {
            // TODO (Phát, sau khi Trinh viết xong BFS và DFS):
            //  - Tạo đồ thị ngẫu nhiên n = 100 000 đỉnh, khoảng 300 000 cạnh (Random(12345)), dùng ThemCanh.
            //  - Đo thời gian BFS và DFSLap (không dùng DFS đệ quy vì có thể tràn ngăn xếp).
            //  - So sánh độ dài đường đi s -> t mà BFS và DFS tìm được (BFS luôn ít cạnh nhất).
            throw new NotImplementedException("Phát: viết thực nghiệm đồ thị ở đây");
        }
    }
}
