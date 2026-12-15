using System;

namespace CampusNavigator
{
    // SortedNames[i] là tên, SortedIds[i] là mã đỉnh tương ứng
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
            // Sắp xếp theo đúng kiểu so sánh mà PlaceSearch.Compare dùng 
            Array.Sort(SortedNames, SortedIds, StringComparer.OrdinalIgnoreCase);
        }
    }
}
