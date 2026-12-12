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
            var dist = new int[g.Length];
            Array.Fill(dist, -1); // dist[v] = -1 nghĩa là chưa thăm

            var q = new Queue<int>(); // Hàng đợi FIFO (Buổi 3)
            dist[s] = 0;
            q.Enqueue(s);

            while (q.Count > 0)
            {
                int u = q.Dequeue();
                foreach (int v in g[u])
                {
                    if (dist[v] != -1) continue;
                    dist[v] = dist[u] + 1;
                    par[v] = u; // Lưu đỉnh cha để truy vết đường đi
                    q.Enqueue(v);
                }
            }
            return dist;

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
            var path = new List<int>();
            // Nếu đích t không phải là s và không có cha (chưa được thăm từ s)
            if (s != t && par[t] == -1)
                return path;

            // Lần ngược từ t về s theo mảng par
            for (int v = t; v != -1; v = par[v])
            {
                path.Add(v);
            }

            // Kiểm tra xem điểm bắt đầu lần ngược có đúng là s không
            if (path.Count == 0 || path[path.Count - 1] != s)
                return new List<int>();

            path.Reverse(); // Đảo ngược để được thứ tự s -> ... -> t
            return path;

            throw new NotImplementedException("Trinh: viết DuongDi ở đây");
        }

        // ------------------------------------------------------------------
        // 3) DFS đệ quy - slide "Cài đặt DFS" (thêm par để dựng được đường đi)
        //    Khi thăm v từ u lần đầu: par[v] = u.
        //    Người gọi khai báo daTham (false hết) và par (điền -1).
        // ------------------------------------------------------------------
            public static void DFS(List<int>[] g, int u, bool[] daTham, int[] par)
        {
            daTham[u] = true;
            foreach (int v in g[u])
            {
                if (!daTham[v])
                {
                    par[v] = u;
                    DFS(g, v, daTham, par);
                }
            }

            throw new NotImplementedException("Trinh: viết DFS đệ quy ở đây");
        }

        // ------------------------------------------------------------------
        // 4) DFS LẶP dùng Stack<int> (Buổi 3) - không bị tràn ngăn xếp khi đồ thị rất sâu
        //    (slide cảnh báo: đồ thị 100 000 đỉnh có thể làm DFS đệ quy tràn ngăn xếp)
        //    Gợi ý: push s; khi Pop được u mà chưa thăm thì đánh dấu thăm,
        //    rồi với mỗi v kề u chưa thăm: par[v] = u; Push(v).
        // ------------------------------------------------------------------
        public static void DFSLap(List<int>[] g, int s, bool[] daTham, int[] par)
            public static void DFSLap(List<int>[] g, int s, bool[] daTham, int[] par)
        {
            var st = new Stack<int>(); // Ngăn xếp LIFO (Buổi 3)
            st.Push(s);

            while (st.Count > 0)
            {
                int u = st.Pop();
                if (daTham[u]) continue;

                daTham[u] = true;

                // Duyệt ngược danh sách kề để thứ tự thăm giống hệt DFS đệ quy
                for (int i = g[u].Count - 1; i >= 0; i--)
                {
                    int v = g[u][i];
                    if (!daTham[v])
                    {
                        if (par[v] == -1 && v != s) par[v] = u;
                        st.Push(v);
                    }
                }
            }

            throw new NotImplementedException("Trinh: viết DFS lặp bằng Stack ở đây");
        }

        // ------------------------------------------------------------------
        // 5) Đếm thành phần liên thông - slide "Đếm thành phần liên thông"
        //    Bản đồ mẫu có 2 thành phần: khu chính và cặp (Nhà thi đấu, Sân bóng).
        // ------------------------------------------------------------------
        public static int DemThanhPhan(List<int>[] g)
        {
            int n = g.Length;
            var daTham = new bool[n];
            var par = new int[n];
            Array.Fill(par, -1);

            int dem = 0;
            for (int u = 0; u < n; u++)
            {
                if (!daTham[u])
                {
                    dem++;
                    // Có thể gọi DFS hoặc DFSLap đều được
                    DFSLap(g, u, daTham, par);
                }
            }
            return dem;
            throw new NotImplementedException("Trinh: viết DemThanhPhan ở đây");
        }
    }
}
