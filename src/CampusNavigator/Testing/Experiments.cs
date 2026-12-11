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

        // Bảng so sánh giống slide Buổi 4: n = 100 000, 200 000, 400 000, 800 000, 1 600 000
        static void ThucNghiemTimKiem()
        {
            // TODO (Phát):
            //  1. Với mỗi n: tạo mảng tên đã sắp xếp, ví dụ names[i] = "P" + i.ToString("D8")
            //     (thêm số 0 phía trước thì sắp xếp theo chữ cái cũng đúng thứ tự số).
            //  2. Chọn khoảng 200..1000 khóa ngẫu nhiên (cố định Random(12345) để lần nào cũng giống nhau).
            //  3. Đo bằng Stopwatch: tổng thời gian tìm tuần tự và tìm nhị phân cho cùng các khóa.
            //       var sw = Stopwatch.StartNew(); ... sw.Stop(); sw.Elapsed.TotalMilliseconds
            //  4. In bảng: n | tuần tự (ms) | nhị phân (ms). Chép bảng vào báo cáo và nhận xét.
            throw new NotImplementedException("Phát: viết thực nghiệm tìm kiếm ở đây");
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
