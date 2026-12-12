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
            Run("1. Stack rỗng: Back() trả về null", () => new BackHistory().Back() == null);
            Run("2. Stack 1 phần tử: Push rồi Back() trả đúng, sau đó rỗng", () =>
            {
                var h = new BackHistory();
                h.Push("A");
                return h.Back() == "A" && h.Count == 0;
            });
            Run("3. Stack nhiều phần tử: lấy ra theo thứ tự LIFO (C, B, A)", () =>
            {
                var h = new BackHistory();
                h.Push("A"); h.Push("B"); h.Push("C");
                return h.Back() == "C" && h.Back() == "B" && h.Back() == "A" && h.Back() == null;
            });
            Run("4. Peek không xóa phần tử: Count không đổi", () =>
            {
                var h = new BackHistory();
                h.Push("A"); h.Push("B");
                return h.PeekLast() == "B" && h.Count == 2;
            });

            // ---------- Phần 2: Tìm kiếm (Phát viết thêm) ----------
            Console.WriteLine("Tìm kiếm (Buổi 4):");
            // 1. Tìm tuần tự: tìm thấy "Thư viện"
            Run("1. Tìm tuần tự: tìm thấy \"Thư viện\"", () =>
            {
                int pos = PlaceSearch.SequentialSearch(g.Names, "Thư viện");
                return pos >= 0 && g.Names[pos] == "Thư viện";
            });

            //2. Tìm nhị phân: gõ "THƯ VIỆN" (khác hoa thường) vẫn tìm thấy
            Run("2. Tìm nhị phân: gõ \"THƯ VIỆN\" (khác hoa thường) vẫn tìm thấy", () =>
            {
                int pos = PlaceSearch.BinarySearch(dir.SortedNames, "THƯ VIỆN");
                return pos >= 0 && g.Names[dir.SortedIds[pos]] == "Thư viện";
            });

            //3. Tìm kiếm tuần tự: tên không tồn tại -> -1
            Run("3. Tìm tuần tự: Tên không tồn tại ", () =>
            {
                int pos = PlaceSearch.SequentialSearch(g.Names, "Không tồn tại");
                return pos == -1;
            });

            //4. Tìm kiếm nhị phân: tên không tồn tại -> -1
            Run("4. Tìm nhị phân: Tên không tồn tại ", () =>
            {
                int pos = PlaceSearch.BinarySearch(dir.SortedNames, "Không tồn tại");
                return pos == -1;
            });

            //5. Tìm kiếm nhị phân: với MỌI tên trong g.Names, kết quả khớp với Array.BinarySearch / tìm tuần tự (đối chiếu)
            Run("5. Tìm nhị phân: Kết quả khớp với Array.BinarySearch / tìm tuần tự", () =>
            {
                for (int i = 0; i < g.N; i++)
                {
                    string name = g.Names[i];
                    int pos1 = PlaceSearch.BinarySearch(dir.SortedNames, name);
                    int pos2 = Array.BinarySearch(dir.SortedNames, name, StringComparer.OrdinalIgnoreCase);
                    if (pos1 != pos2) return false; // kiểm tra với Array.BinarySearch
                    if (PlaceSearch.SequentialSearch(g.Names, name) != Array.IndexOf(g.Names, name)) return false; // kiểm tra với tìm tuần tự
                }
                return true;
            });

            //6. Trường hợp biên: mảng rỗng, mảng 1 phần tử, tên đầu tiên và tên cuối cùng của danh sách đã sắp xếp
            Run("6. Tìm nhị phân: Mảng rỗng", () =>
            {
                string[] a = new string[0];
                int pos = PlaceSearch.BinarySearch(a, "Bất kỳ");
                return pos == -1;
            });

            //7. Trường hợp biên: mảng 1 phần tử, tìm đúng phần tử
            Run("7. Tìm nhị phân: Mảng 1 phần tử, tìm đúng phần tử", () =>
            {
                string[] a = new string[] { "Nhà hát" };
                int pos = PlaceSearch.BinarySearch(a, "Nhà hát");
                return pos == 0;
            });

            //8. Trường hợp biên: mảng 1 phần tử, tìm phần tử không tồn tại
            Run("8. Tìm nhị phân: Mảng 1 phần tử, tìm phần tử không tồn tại", () =>
            {
                string[] a = new string[] { "a" };
                int pos = PlaceSearch.BinarySearch(a, "b");
                return pos == -1;
            });

            //9. Trường hợp biên: tìm tên đầu tiên của danh sách đã sắp xếp
            Run("9. Tìm nhị phân: Tìm tên đầu tiên của danh sách đã sắp xếp", () =>
            {
                string firstName = dir.SortedNames[0];
                int pos = PlaceSearch.BinarySearch(dir.SortedNames, firstName);
                return pos >= 0 && PlaceSearch.Compare(dir.SortedNames[pos], firstName) == 0;
            });

            //10. Trường hợp biên: tìm tên cuối cùng của danh sách đã sắp xếp
            Run("10. Tìm nhị phân: Tìm tên cuối cùng của danh sách đã sắp xếp", () =>
            {
                string lastName = dir.SortedNames[dir.SortedNames.Length - 1];
                int pos = PlaceSearch.BinarySearch(dir.SortedNames, lastName);
                return pos >= 0 && PlaceSearch.Compare(dir.SortedNames[pos], lastName) == 0;
            });

            //11. (Tìm kiếm lính canh) SentinelSearch cho kết quả giống SequentialSearch
            Run("11. Tìm kiếm lính canh: Kết quả giống tìm kiếm tuần tự", () =>
            {
                int n = g.Names.Length;
                string[] a = new string[n + 1]; // +1 cho phần tử lính canh
                Array.Copy(g.Names, a, n);// copy n phần tử đầu
                for (int i = 0; i < n; i++)
                {
                    string key = g.Names[i];
                    int pos1 = PlaceSearch.SequentialSearch(g.Names, key);
                    int pos2 = PlaceSearch.SentinelSearch(a, n, key);
                    if (pos1 != pos2) return false;
                }
                return true;
            });


            // ---------- Phần 3: Đồ thị (Phát kiểm thử code của Trinh) - 2 test MẪU ----------
            // 1. BFS: Cổng chính -> Ký túc xá (đúng 4 chặng)
            Console.WriteLine("Đồ thị (Buổi 6):");
            Run("1. BFS: Cổng chính -> Ký túc xá cần đúng 4 chặng", () =>
            {
                int s = Id(g, "Cổng chính"), t = Id(g, "Ký túc xá");
                var par = new int[g.N];
                Array.Fill(par, -1);
                int[] dist = GraphAlgorithms.BFS(g.Adj, s, par);
                return dist[t] == 4;
            });

            //2. BFS: Cổng chính -> Nhà thi đấu không có đường (dist = -1, đường đi rỗng)
            Run("2. BFS: Cổng chính -> Nhà thi đấu không có đường (dist = -1, đường đi rỗng)", () =>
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

            //3. BFS: điểm đầu trùng điểm cuối -> đường đi chỉ có 1 đỉnh, 0 chặng
            Run("3. BFS: điểm đầu trùng điểm cuối -> đường đi chỉ có 1 đỉnh, 0 chặng", () =>
            {
                int s = Id(g, "Cổng chính"), t = s;
                var par = new int[g.N];
                Array.Fill(par, -1);
                int[] dist = GraphAlgorithms.BFS(g.Adj, s, par);//
                var duongDi = GraphAlgorithms.DuongDi(par, s, t);
                return dist[t] == 0 && duongDi.Count == 1 && duongDi[0] == s;
            });

            //4. DFS đệ quy và DFS lặp (Stack) cùng tới được CÙNG tập đỉnh từ một đỉnh xuất phát
            Run("4. DFS: DFS đệ quy và DFS lặp tới cùng tập đỉnh từ 1 đỉnh xuất phát", () =>
            {
                int s = Id(g, "Cổng chính");
                var par = new int[g.N];
                Array.Fill(par, -1);
                var deQuy = new bool[g.N];
                var lap = new bool[g.N];
                GraphAlgorithms.DFS(g.Adj, s, deQuy, par);
                Array.Fill(par, -1);
                GraphAlgorithms.DFSLap(g.Adj, s, lap, par);
                for (int v = 0; v < g.N; v++)
                    if (deQuy[v] != lap[v]) return false;
                return deQuy[s] && !deQuy[Id(g, "Nhà thi đấu")];
            });

            //5. DemThanhPhan trên bản đồ mẫu = 2;
            Run("5. DemThanhPhan: bản đồ mẫu = 2", () =>
            {
                return GraphAlgorithms.DemThanhPhan(g.Adj) == 2;
            });

            //6. DEMTHANHPHAN: đồ thị chỉ có 1 đỉnh = 1
            Run("6. DemThanhPhan: đồ thị chỉ có 1 đỉnh = 1", () =>
            {
                var g1 = new CampusGraph(1);
                int soThanhPhan1 = GraphAlgorithms.DemThanhPhan(g1.Adj);
                return soThanhPhan1 == 1;
            });

            //7. DỮ LIỆU LỚN: đồ thị đường thẳng 100 000 đỉnh (new CampusGraph(100000), nối i với i+1 bằng ThemCanh):
            Run("7. Dữ liệu lớn: đường thẳng 100 000 đỉnh (BFS, DFS lặp)", () =>
            {
                int n = 100_000;
                var lon = new CampusGraph(n);
                for (int i = 0; i + 1 < n; i++) lon.ThemCanh(i, i + 1, 1);
                var par = new int[n];
                Array.Fill(par, -1);
                int[] dist = GraphAlgorithms.BFS(lon.Adj, 0, par);
                if (dist[n - 1] != n - 1 || GraphAlgorithms.DuongDi(par, 0, n - 1).Count != n) return false;
                Array.Fill(par, -1);
                var daTham = new bool[n];
                GraphAlgorithms.DFSLap(lon.Adj, 0, daTham, par);
                return Array.IndexOf(daTham, false) == -1 && GraphAlgorithms.DuongDi(par, 0, n - 1).Count == n;
            });
            Console.WriteLine();
            Console.WriteLine("Kết quả: " + dat + " đạt, " + sai + " sai, " + chuaCai + " chưa cài đặt");
            Console.WriteLine("(Yêu cầu của thầy: tối thiểu 10 test case, có trường hợp thường, trường hợp biên và dữ liệu lớn)");
        }
    }
}
