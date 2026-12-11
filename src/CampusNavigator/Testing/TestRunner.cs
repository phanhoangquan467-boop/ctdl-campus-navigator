using System;
using System.Collections.Generic;

namespace CampusNavigator
{
    // Bộ kiểm thử tự viết (không cần thư viện ngoài): mỗi test trả về true nếu ĐÚNG.
    // Chạy bằng menu số 8 hoặc:  dotnet run -- test
    // Test gọi hàm chưa cài đặt sẽ hiện [CHƯA CÀI ĐẶT] thay vì báo sai.
    static class TestRunner
    {
        static int dat = 0, sai = 0, chuaCai = 0;

        static void Run(string name, Func<bool> test)
        {
            try
            {
                if (test()) { dat++; Console.WriteLine("  [ĐẠT]            " + name); }
                else { sai++; Console.WriteLine("  [SAI]            " + name); }
            }
            catch (NotImplementedException)
            {
                chuaCai++;
                Console.WriteLine("  [CHƯA CÀI ĐẶT]   " + name);
            }
            catch (Exception ex)
            {
                sai++;
                Console.WriteLine("  [LỖI]            " + name + " -> " + ex.Message);
            }
        }

        // Mã đỉnh theo tên (so sánh đúng từng ký tự)
        static int Id(CampusGraph g, string name)
        {
            return Array.IndexOf(g.Names, name);
        }

        public static void RunAll(CampusGraph g)
        {
            dat = 0; sai = 0; chuaCai = 0;
            var dir = new PlaceDirectory(g.Names);
            Console.WriteLine("=== BỘ KIỂM THỬ ===");

            // ---------- Phần 1: Stack "Quay lại" (Quân) - ĐÃ VIẾT XONG ----------
            Console.WriteLine("Stack lịch sử (Buổi 3):");
            Run("Stack rỗng: Back() trả về null", () => new BackHistory().Back() == null);
            Run("Stack 1 phần tử: Push rồi Back() trả đúng, sau đó rỗng", () =>
            {
                var h = new BackHistory();
                h.Push("A");
                return h.Back() == "A" && h.Count == 0;
            });
            Run("Stack nhiều phần tử: lấy ra theo thứ tự LIFO (C, B, A)", () =>
            {
                var h = new BackHistory();
                h.Push("A"); h.Push("B"); h.Push("C");
                return h.Back() == "C" && h.Back() == "B" && h.Back() == "A" && h.Back() == null;
            });
            Run("Peek không xóa phần tử: Count không đổi", () =>
            {
                var h = new BackHistory();
                h.Push("A"); h.Push("B");
                return h.PeekLast() == "B" && h.Count == 2;
            });

            // ---------- Phần 2: Tìm kiếm (Phát viết thêm) - 2 test MẪU ----------
            Console.WriteLine("Tìm kiếm (Buổi 4):");
            Run("Tìm tuần tự: tìm thấy \"Thư viện\"", () =>
            {
                int pos = PlaceSearch.SequentialSearch(g.Names, "Thư viện");
                return pos >= 0 && g.Names[pos] == "Thư viện";
            });
            Run("Tìm nhị phân: gõ \"THƯ VIỆN\" (khác hoa thường) vẫn tìm thấy", () =>
            {
                int pos = PlaceSearch.BinarySearch(dir.SortedNames, "THƯ VIỆN");
                return pos >= 0 && g.Names[dir.SortedIds[pos]] == "Thư viện";
            });
            // TODO (Phát) - thêm các test sau, mỗi test viết bằng Run(...) giống 2 test mẫu ở trên:
            //   - Tìm tuần tự: tên không tồn tại -> -1
            //   - Tìm nhị phân: tên không tồn tại -> -1
            //   - Tìm nhị phân: với MỌI tên trong g.Names, kết quả khớp với Array.BinarySearch / tìm tuần tự (đối chiếu)
            //   - Trường hợp biên: mảng rỗng, mảng 1 phần tử, tên đầu tiên và tên cuối cùng của danh sách đã sắp xếp
            //   - (nếu làm lính canh) SentinelSearch cho kết quả giống SequentialSearch

            // ---------- Phần 3: Đồ thị (Phát kiểm thử code của Trinh) - 2 test MẪU ----------
            Console.WriteLine("Đồ thị (Buổi 6):");
            Run("BFS: Cổng chính -> Ký túc xá cần đúng 4 chặng", () =>
            {
                int s = Id(g, "Cổng chính"), t = Id(g, "Ký túc xá");
                var par = new int[g.N];
                Array.Fill(par, -1);
                int[] dist = GraphAlgorithms.BFS(g.Adj, s, par);
                return dist[t] == 4;
            });
            Run("BFS: Cổng chính -> Nhà thi đấu không có đường (dist = -1, đường đi rỗng)", () =>
            {
                int s = Id(g, "Cổng chính"), t = Id(g, "Nhà thi đấu");
                var par = new int[g.N];
                Array.Fill(par, -1);
                int[] dist = GraphAlgorithms.BFS(g.Adj, s, par);
                return dist[t] == -1 && GraphAlgorithms.DuongDi(par, s, t).Count == 0;
            });
            // TODO (Phát) - thêm các test sau:
            //   - BFS: điểm đầu trùng điểm cuối -> đường đi chỉ có 1 đỉnh, 0 chặng
            //   - DFS đệ quy và DFS lặp (Stack) cùng tới được CÙNG tập đỉnh từ một đỉnh xuất phát
            //   - DemThanhPhan trên bản đồ mẫu = 2; đồ thị chỉ có 1 đỉnh = 1
            //   - DỮ LIỆU LỚN: đồ thị đường thẳng 100 000 đỉnh (new CampusGraph(100000), nối i với i+1 bằng ThemCanh):
            //       BFS và DFSLap phải chạy được. KHÔNG gọi DFS đệ quy trên đồ thị này: tràn ngăn xếp sẽ làm
            //       cả chương trình dừng đột ngột (slide Buổi 6 có cảnh báo). Chỉ nêu điều này trong báo cáo.

            Console.WriteLine();
            Console.WriteLine("Kết quả: " + dat + " đạt, " + sai + " sai, " + chuaCai + " chưa cài đặt");
            Console.WriteLine("(Yêu cầu của thầy: tối thiểu 10 test case, có trường hợp thường, trường hợp biên và dữ liệu lớn)");
        }
    }
}
