using System;
using System.Collections.Generic;

namespace CampusNavigator
{
    
    // Gọi hàm: GraphAlgorithms.BFS(graph.Adj, s, par)  
    static class GraphAlgorithms
    {
        // ------------------------------------------------------------------
        //    Trả về dist[v] = số cạnh ít nhất từ s đến v và là -1 nếu không tới được.
        //    Đồng thời par[v] = đỉnh đứng trước v trên đường đi và par[s] = -1.
        //    Người gọi đã khai báo par và điền -1 sẵn.
        // ------------------------------------------------------------------
        public static int[] BFS(List<int>[] g, int s, int[] par)
        {
            var dist = new int[g.Length];
            Array.Fill(dist, -1); // dist[v] = -1 chưa thăm

            var q = new Queue<int>(); 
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

           
        }

        // ------------------------------------------------------------------
        //    Trả về danh sách các đỉnh từ s đến t. Nếu KHÔNG có đường đi thì trả về danh sách rỗng.
        // ------------------------------------------------------------------
        public static List<int> DuongDi(int[] par, int s, int t)
        {
            var path = new List<int>();
            // Nếu đích t không phải là s và không có cha 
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

            path.Reverse(); // Đảo ngược 
            return path;

           
        }

        // ------------------------------------------------------------------
        //    Khi thăm v từ u lần đầu par[v] = u
        //    Người gọi khai báo daTham 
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

           
        }

        // ------------------------------------------------------------------

        //    push s, khi Pop được u mà chưa thăm thì đánh dấu thăm
        //    rồi với mỗi v kề u chưa thăm thì par[v] = u; Push(v)
        // ------------------------------------------------------------------
        public static void DFSLap(List<int>[] g, int s, bool[] daTham, int[] par)
        {
            var st = new Stack<int>(); 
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
                        par[v] = u;
                        st.Push(v);
                    }
                }
            }

           
        }

        // ------------------------------------------------------------------
        //    Bản đồ mẫu có 2 thành phần là khu chính và cặp 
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
                    // gọi DFS hoặc DFSLap 
                    DFSLap(g, u, daTham, par);
                }
            }
            return dem;
           
        }
    }
}
