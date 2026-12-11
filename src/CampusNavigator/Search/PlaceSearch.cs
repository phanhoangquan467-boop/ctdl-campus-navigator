using System;

namespace CampusNavigator
{
    // PHẦN CỦA: Tấn Phát (Buổi 4: Giải thuật tìm kiếm)
    // Slide viết cho mảng int; ở đây mảng là tên địa điểm (string), nên mọi phép so sánh
    // đi qua hàm Compare bên dưới (thay cho ==, <, > của số nguyên).
    static class PlaceSearch
    {
        // Hàm so sánh dùng chung (không phân biệt hoa thường).
        // Trả về 0 nếu bằng nhau, số âm nếu x đứng trước y, số dương nếu x đứng sau y.
        // PlaceDirectory cũng sắp xếp theo đúng kiểu so sánh này.
        public static int Compare(string x, string y)
        {
            return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
        }

        // Slide "Cài đặt tìm tuần tự": trả về chỉ số đầu tiên của key trong a, hoặc -1.
        // Dùng cho mảng BẤT KỲ (không cần sắp xếp).
        public static int SequentialSearch(string[] a, string key)
        {
            // TODO: làm theo slide "Cài đặt tìm tuần tự", thay a[i] == key bằng Compare(a[i], key) == 0
            throw new NotImplementedException("Phát: viết SequentialSearch ở đây");
        }

        // Slide "Cài đặt tìm nhị phân": a PHẢI đã sắp xếp tăng dần theo Compare.
        // Trả về chỉ số của key trong a, hoặc -1.
        public static int BinarySearch(string[] a, string key)
        {
            // TODO: làm theo slide, dùng left, right, mid = left + (right - left) / 2
            //       và c = Compare(key, a[mid]) để quyết định đi trái hay phải.
            throw new NotImplementedException("Phát: viết BinarySearch ở đây");
        }

        // (Tùy chọn) Slide "Cài đặt với lính canh": a có n + 1 ô, ô cuối dùng làm lính canh.
        // Nếu làm thì thêm vào bảng so sánh thời gian để có 3 phương án.
        public static int SentinelSearch(string[] a, int n, string key)
        {
            // TODO (tùy chọn)
            throw new NotImplementedException("Phát: (tùy chọn) viết SentinelSearch ở đây");
        }
    }
}
