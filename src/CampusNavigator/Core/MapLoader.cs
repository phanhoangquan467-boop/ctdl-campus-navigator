using System;
using System.Collections.Generic;
using System.IO;

namespace CampusNavigator
{
    // Dữ liệu thô đọc từ file bản đồ (định dạng file: xem README)
    class MapData
    {
        public int N;                              // số địa điểm
        public string[] Names = new string[0];     // Names[i] = tên địa điểm có mã i
        public int[] EdgeU = new int[0];           // cạnh thứ k nối EdgeU[k] với EdgeV[k]
        public int[] EdgeV = new int[0];
        public int[] EdgeW = new int[0];           // khoảng cách (mét) của cạnh thứ k
    }

    // PHẦN CHUNG của cả nhóm (do nhóm trưởng viết sẵn): đọc file bản đồ
    static class MapLoader
    {
        public static MapData Load(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Không tìm thấy file bản đồ: " + path);

            // Bỏ dòng trống và dòng ghi chú (bắt đầu bằng #)
            var lines = new List<string>();
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.Trim();
                if (line.Length > 0 && !line.StartsWith("#")) lines.Add(line);
            }

            if (lines.Count == 0) throw new FormatException("File bản đồ rỗng.");
            char[] sep = { ' ', '\t' };

            string[] head = lines[0].Split(sep, StringSplitOptions.RemoveEmptyEntries);
            if (head.Length != 2) throw new FormatException("Dòng đầu phải có dạng: n m");
            int n = int.Parse(head[0]);
            int m = int.Parse(head[1]);
            if (lines.Count < 1 + n + m)
                throw new FormatException("File thiếu dòng: cần " + (1 + n + m) + " dòng dữ liệu, chỉ có " + lines.Count);

            var map = new MapData();
            map.N = n;
            map.Names = new string[n];
            map.EdgeU = new int[m];
            map.EdgeV = new int[m];
            map.EdgeW = new int[m];

            // n dòng địa điểm: "mã tên"
            for (int i = 0; i < n; i++)
            {
                string line = lines[1 + i];
                int space = line.IndexOf(' ');
                if (space < 0) throw new FormatException("Dòng địa điểm sai định dạng: " + line);
                int id = int.Parse(line.Substring(0, space));
                if (id < 0 || id >= n) throw new FormatException("Mã địa điểm ngoài khoảng 0.." + (n - 1) + ": " + line);
                map.Names[id] = line.Substring(space + 1).Trim();
            }
            for (int i = 0; i < n; i++)
                if (map.Names[i] == null) throw new FormatException("Thiếu địa điểm có mã " + i);

            // m dòng đường đi: "u v khoảng_cách"
            for (int k = 0; k < m; k++)
            {
                string[] p = lines[1 + n + k].Split(sep, StringSplitOptions.RemoveEmptyEntries);
                if (p.Length != 3) throw new FormatException("Dòng đường đi phải có dạng: u v w -> " + lines[1 + n + k]);
                map.EdgeU[k] = int.Parse(p[0]);
                map.EdgeV[k] = int.Parse(p[1]);
                map.EdgeW[k] = int.Parse(p[2]);
                if (map.EdgeU[k] < 0 || map.EdgeU[k] >= n || map.EdgeV[k] < 0 || map.EdgeV[k] >= n)
                    throw new FormatException("Cạnh có mã địa điểm ngoài khoảng: " + lines[1 + n + k]);
            }
            return map;
        }
    }
}
