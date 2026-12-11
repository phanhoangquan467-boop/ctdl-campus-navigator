using System;

namespace CampusNavigator
{
    // PHẦN CHUNG của cả nhóm: danh sách tên địa điểm ĐÃ SẮP XẾP để dùng tìm nhị phân.
    // Giống "Bài 3" Buổi 4: khóa (tên) đi kèm dữ liệu (mã đỉnh).
    // SortedNames[i] là tên, SortedIds[i] là mã đỉnh tương ứng.
    class PlaceDirectory
    {
        public string[] SortedNames;
        public int[] SortedIds;

        public PlaceDirectory(string[] names)
        {
            int n = names.Length;
            SortedNames = new string[n];
            SortedIds = new int[n];
            for (int i = 0; i < n; i++)
            {
                SortedNames[i] = names[i];
                SortedIds[i] = i;
            }
            // Sắp xếp theo ĐÚNG kiểu so sánh mà PlaceSearch.Compare dùng (không phân biệt hoa thường)
            Array.Sort(SortedNames, SortedIds, StringComparer.OrdinalIgnoreCase);
        }
    }
}
