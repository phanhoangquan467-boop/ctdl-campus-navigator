using System.Collections.Generic;

namespace CampusNavigator
{
    // PHẦN CHUNG của cả nhóm: bản đồ là đồ thị vô hướng, biểu diễn bằng DANH SÁCH KỀ (Buổi 6)
    // Adj chính là "g" trong slide: Adj[u] chứa các đỉnh kề với u.
    class CampusGraph
    {
        public int N;                    // số đỉnh (địa điểm)
        public string[] Names;           // Names[i] = tên địa điểm có mã i
        public List<int>[] Adj;          // danh sách kề: List<int>[] giống slide "Biểu diễn: danh sách kề"
        public List<int>[] Weight;       // Weight[u][k] = khoảng cách (m) của cạnh (u, Adj[u][k])

        public CampusGraph(int n)
        {
            N = n;
            Names = new string[n];
            Adj = new List<int>[n];
            Weight = new List<int>[n];
            for (int i = 0; i < n; i++)
            {
                Names[i] = "Đỉnh " + i;
                Adj[i] = new List<int>();
                Weight[i] = new List<int>();
            }
        }

        public CampusGraph(MapData map) : this(map.N)
        {
            for (int i = 0; i < map.N; i++) Names[i] = map.Names[i];
            for (int k = 0; k < map.EdgeU.Length; k++)
                ThemCanh(map.EdgeU[k], map.EdgeV[k], map.EdgeW[k]);
        }

        // Giống ThemCanh trong slide, thêm khoảng cách w. Đồ thị vô hướng: thêm cả hai chiều.
        public void ThemCanh(int u, int v, int w)
        {
            Adj[u].Add(v); Weight[u].Add(w);
            Adj[v].Add(u); Weight[v].Add(w);
        }

        // Khoảng cách của cạnh (u, v); trả về -1 nếu không có cạnh. Thời gian O(bậc của u).
        public int EdgeWeight(int u, int v)
        {
            for (int k = 0; k < Adj[u].Count; k++)
                if (Adj[u][k] == v) return Weight[u][k];
            return -1;
        }
    }
}
