using System.Collections.Generic;

namespace CampusNavigator
{
    // Lịch sử tìm kiếm cho nút Quay lại => LIFO.
    class BackHistory
    {
        private Stack<string> items = new Stack<string>();

        public int Count
        {
            get { return items.Count; }
        }

        // Push đưa một lần tìm kiếm lên đỉnh Stack
        public void Push(string record)
        {
            items.Push(record);
        }

        // Pop an toàn và kiểm tra Count trước khi Pop
        public string? Back()
        {
            if (items.Count == 0) return null;
            return items.Pop();
        }

        // Peek để xem lần tìm gần nhất nhưng KHÔNG xóa
        public string? PeekLast()
        {
            if (items.Count == 0) return null;
            return items.Peek();
        }

        // dùng TryPop và trả về false nếu rỗng
        public bool TryBack(out string? record)
        {
            return items.TryPop(out record);
        }
    }
}
