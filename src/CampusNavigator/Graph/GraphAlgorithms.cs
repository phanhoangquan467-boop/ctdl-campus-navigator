using System;
using System.Collections.Generic;

namespace CampusNavigator
{
    // PHẦN CỦA: Trinh Nguyễn (Buổi 6 + Buổi 3)
    // Cách viết bám sát slide Buổi 6: g là danh sách kề List<int>[], đỉnh đánh số 0..n-1.
    // Gọi hàm: GraphAlgorithms.BFS(graph.Adj, s, par)  (graph.Adj chính là "g" trong slide)
    static class GraphAlgorithms
    {
        // ------------------------------------------------------------------
        // 1) BFS - slide "Cài đặt BFS" + "BFS: đường đi ít cạnh nhất"
        //    Trả về dist: dist[v] = số cạnh ít nhất từ s đến v (-1 nếu không tới được).
        //    Đồng thời điền par: par[v] = đỉnh đứng trước v trên đường đi (par[s] = -1).
        //    Người gọi đã khai báo par và điền -1 sẵn.
        // ------------------------------------------------------------------
        public static int[] BFS(List<int>[] g, int s, int[] par)
        {
            // TODO: làm theo slide "Cài đặt BFS" (dùng Queue<int> - Buổi 3),
            //       thêm một dòng par[v] = u; khi đưa v vào hàng đợi.
            throw new NotImplementedException("Trinh: viết BFS ở đây");
        }

        // ------------------------------------------------------------------
        // 2) Dựng đường đi s -> t từ mảng par - slide "BFS: đường đi ít cạnh nhất"
        //    Trả về danh sách các đỉnh từ s đến t. Nếu KHÔNG có đường đi thì trả về danh sách rỗng.
        //    Gợi ý: lần ngược từ t về s theo par, rồi path.Reverse().
        //    Chú ý: nếu t không tới được từ s thì lần ngược sẽ không kết thúc ở s.
        // ------------------------------------------------------------------
        public static List<int> DuongDi(int[] par, int s, int t)
        {
            // TODO
            throw new NotImplementedException("Trinh: viết DuongDi ở đây");
        }

        // ------------------------------------------------------------------
        // 3) DFS đệ quy - slide "Cài đặt DFS" (thêm par để dựng được đường đi)
        //    Khi thăm v từ u lần đầu: par[v] = u.
        //    Người gọi khai báo daTham (false hết) và par (điền -1).
        // ------------------------------------------------------------------
        public static void DFS(List<int>[] g, int u, bool[] daTham, int[] par)
        {
            // TODO: giống slide, bỏ dòng Console.Write, thêm par[v] = u;
            throw new NotImplementedException("Trinh: viết DFS đệ quy ở đây");
        }

        // ------------------------------------------------------------------
        // 4) DFS LẶP dùng Stack<int> (Buổi 3) - không bị tràn ngăn xếp khi đồ thị rất sâu
        //    (slide cảnh báo: đồ thị 100 000 đỉnh có thể làm DFS đệ quy tràn ngăn xếp)
        //    Gợi ý: push s; khi Pop được u mà chưa thăm thì đánh dấu thăm,
        //    rồi với mỗi v kề u chưa thăm: par[v] = u; Push(v).
        // ------------------------------------------------------------------
        public static void DFSLap(List<int>[] g, int s, bool[] daTham, int[] par)
        {
            // TODO
            throw new NotImplementedException("Trinh: viết DFS lặp bằng Stack ở đây");
        }

        // ------------------------------------------------------------------
        // 5) Đếm thành phần liên thông - slide "Đếm thành phần liên thông"
        //    Bản đồ mẫu có 2 thành phần: khu chính và cặp (Nhà thi đấu, Sân bóng).
        // ------------------------------------------------------------------
        public static int DemThanhPhan(List<int>[] g)
        {
            // TODO: giống slide (bỏ Console.Write/WriteLine); khai báo par cho DFS gọi vào.
            throw new NotImplementedException("Trinh: viết DemThanhPhan ở đây");
        }
    }
}
