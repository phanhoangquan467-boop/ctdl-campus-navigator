using System;

namespace CampusNavigator
{
    static class PlaceSearch
    {
        // Hàm so sánh dùng chung (không phân biệt hoa thường).
        // Trả về 0 nếu bằng nhau, số âm nếu x đứng trước y, số dương nếu x đứng sau y.
        // PlaceDirectory cũng sắp xếp theo đúng kiểu so sánh này.
        public static int Compare(string x, string y)
        {
            return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
        }

        /*
        - Hàm tìm kiếm tuần tự (Sequential Search) theo tên (Không cần sắp xếp).
        - Tham số:
            + a: Mảng chứa các tên địa điểm.
            + key: Tên địa điểm cần tìm kiếm.
        */
        public static int SequentialSearch(string[] a, string key)
        {
            for (int i = 0; i < a.Length; i++)
            {
                if (Compare(a[i], key) == 0) // Nếu tìm thấy a, trả về chỉ số của nó
                {
                    return i;
                }
            }
            return -1;
        }

        /*
        - Hàm tìm kiếm nhị phân (Binary Search) theo tên.
        - Tham số:
            + a: Mảng chứa các tên địa điểm đã được sắp xếp.
            + key: Tên địa điểm cần tìm kiếm.

        */
        public static int BinarySearch(string[] a, string key)
        {
            int left = 0;
            int right = a.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2; // Chia mảngt thành hai nửa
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
        - Hàm tìm kiếm tuần tự có lính canh (Sentinel Search) theo tên.
        - Tham số:
            + a: Mảng chứa các tên địa điểm.
            + n: Số lượng phần tử thực tế trong mảng (không tính phần tử lính canh).
            + key: Tên địa điểm cần tìm kiếm.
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
