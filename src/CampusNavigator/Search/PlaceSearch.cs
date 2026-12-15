using System;

namespace CampusNavigator
{
    static class PlaceSearch
    {
        // Hàm so sánh dùng chung 
        // Trả về 0 nếu bằng nhau, số âm nếu x đứng trước y, số dương nếu x đứng sau y.
        public static int Compare(string x, string y)
        {
            return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
        }

        /*
          Hàm tìm kiếm tuần tự theo tên với tham số
            a là mảng chứa các tên địa điểm
            key là tên địa điểm cần tìm kiếm
        */
        public static int SequentialSearch(string[] a, string key)
        {
            for (int i = 0; i < a.Length; i++)
            {
                if (Compare(a[i], key) == 0)
                {
                    return i;
                }
            }
            return -1;
        }

        /*
         Hàm tìm kiếm nhị phân theo tên với tham số
             a là mảng chứa các tên địa điểm đã được sắp xếp.
             key là tên địa điểm cần tìm kiếm.

        */
        public static int BinarySearch(string[] a, string key)
        {
            int left = 0;
            int right = a.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2; // Chia mảng thành hai nửa
                if (Compare(a[mid], key) == 0) // Nếu tìm thấy key, trả về chỉ số của nó
                {
                    return mid;
                }
                if (Compare(key, a[mid]) < 0) // Nếu key nhỏ hơn giá trị ở giữa, tìm kiếm ở nửa trái
                { right = mid - 1; }
                else // Nếu key lớn hơn giá trị ở giữa, tìm kiếm ở nửa phải
                { left = mid + 1; }
            }
            return -1;
        }

        /*
        - Hàm tìm kiếm tuần tự có lính canh theo tên với tham số
             a là mảng chứa các tên địa điểm
             n là số lượng phần tử thực tế trong mảng và không tính phần tử lính canh)
             key là tên địa điểm cần tìm kiếm
        */
        public static int SentinelSearch(string[] a, int n, string key)
        {
            a[n] = key; // Đặt lính canh ở cuối mảng
            int i = 0;
            while (Compare(a[i], key) != 0) // Tìm kiếm tuần tự
            {
                i++;
            }
            return (i < n) ? i : -1; // Nếu tìm thấy trong n phần tử đầu, trả về chỉ số, ngược lại trả về -1
        }
    }
}
