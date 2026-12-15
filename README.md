# Campus Navigator – Ứng dụng chỉ đường trong khuôn viên trường

Tiểu luận môn **Cấu trúc dữ liệu và Giải thuật** – Trường Đại học Kinh tế TP.HCM  
Giảng viên: TS. Nguyễn Thành Huy · Lớp học phần: 26C1INF50900706 – K51 · **Nhóm F** · Ngôn ngữ: C# (console)

## 1. Bài toán

Bản đồ khuôn viên trường gồm nhiều địa điểm như cổng, tòa nhà, thư viện, căng tin,... nối với nhau bằng các đường đi hai chiều.
Chương trình giúp người dùng:

- tìm đường đi **ít chặng nhất** giữa hai địa điểm, và thông báo rõ ràng khi **không có đường đi**;
- so sánh cách tìm đường của **BFS** và **DFS**;
- tra cứu địa điểm theo tên bằng **tìm tuần tự, tìm lính canh và tìm nhị phân**;
- quay lại các lần tìm đường trước đó là Stack lịch sử;
- đếm số thành phần liên thông của bản đồ.

- **Đầu vào:** file bản đồ `data/map.txt`; điểm xuất phát và điểm đến do người dùng nhập (tên hoặc mã số).
- **Đầu ra:** đường đi, số chặng, tổng khoảng cách (mét), hoặc thông báo không có đường đi / không tìm thấy.
- **Ràng buộc:** đường đi hai chiều; mã địa điểm là các số nguyên liên tiếp từ 0 đến n−1, tên địa điểm không trùng nhau không phân biệt hoa thường, nhưng phải gõ đúng dấu tiếng Việt, khoảng cách là số nguyên không âm; đồ thị không bắt buộc liên thông. Bản đồ mẫu có n = 16, m = 20 và 2 thành phần liên thông; chương trình được kiểm thử trên đồ thị 100 000 đỉnh.

## 2. Cấu trúc dữ liệu và thuật toán

| Buổi | Nội dung | Dùng ở đâu |
|---|---|---|
| Buổi 6 – Cây và đồ thị | Đồ thị danh sách kề `List<int>[]`; BFS, DFS (đệ quy và lặp), đếm thành phần liên thông | Tìm đường, so sánh BFS và DFS |
| Buổi 3 – Stack & Queue | `Queue<int>` cho BFS; `Stack<int>` cho DFS lặp; `Stack<string>` cho lịch sử "Quay lại" | BFS, DFS lặp, chức năng Quay lại |
| Buổi 4 – Tìm kiếm | Tìm tuần tự, tìm lính canh, tìm nhị phân trên danh sách tên (đã sắp xếp với tìm nhị phân) | Tra cứu địa điểm |

**Hai nhóm phương án được so sánh:** BFS với DFS (tìm đường) và tìm tuần tự với tìm lính canh với tìm nhị phân (tra cứu).

## 3. Cấu trúc thư mục

```
ctdl-campus-navigator/
├── README.md
├── CampusNavigator.sln
├── data/map.txt                      # dữ liệu bản đồ mẫu
├── docs/ai-log/                      # nhật ký trao đổi quan trọng với AI (xem mục 10)
└── src/CampusNavigator/
    ├── Program.cs                    # menu và demo (Quân)
    ├── Core/                         # MapLoader (đọc file), CampusGraph (danh sách kề) (Trinh)
    ├── Graph/GraphAlgorithms.cs      # BFS, DFS, đếm thành phần liên thông (Trinh)
    ├── Search/                       # tìm tuần tự, lính canh, nhị phân, PlaceDirectory (Phát)
    ├── History/BackHistory.cs        # Stack lịch sử Quay lại (Quân)
    └── Testing/                      # bộ kiểm thử và thực nghiệm (Phát)
```

## 4. Yêu cầu môi trường

- .NET SDK 8.0 trở lên (kiểm tra bằng lệnh `dotnet --version`). Nhóm đã đo thực nghiệm với .NET 10.0.401.
- Nếu máy dùng phiên bản .NET khác, sửa dòng `TargetFramework` trong `src/CampusNavigator/CampusNavigator.csproj`.
- File `data/map.txt` được tự động sao chép cạnh file chạy khi build.

## 5. Cách chạy

```bash
git clone https://github.com/phanhoangquan467-boop/ctdl-campus-navigator.git
cd ctdl-campus-navigator
dotnet run --project src/CampusNavigator            # mở menu
dotnet run --project src/CampusNavigator -- demo    # demo nhanh: dữ liệu chuẩn + trường hợp biên
dotnet run --project src/CampusNavigator -- test    # chạy bộ kiểm thử (22 test)
dotnet run --project src/CampusNavigator -- exp     # chạy thực nghiệm đo thời gian
```

Hoặc mở `CampusNavigator.sln` bằng Visual Studio và nhấn F5.

**Menu chương trình:** 1 Tìm đường (BFS) · 2 So sánh BFS và DFS · 3 Tra cứu địa điểm · 4 Quay lại · 5 Đếm thành phần liên thông · 6 Danh sách địa điểm · 7 Demo nhanh · 8 Chạy kiểm thử · 9 Chạy thực nghiệm · 0 Thoát.

**Ví dụ:** tìm đường từ `Cổng chính` đến `Ký túc xá` (menu 1) trên bản đồ mẫu cho kết quả 4 chặng, 390 m:

```
  Đường đi: Cổng chính -> Bãi gửi xe -> Căng tin -> Phòng y tế -> Ký túc xá
  Số chặng: 4, tổng khoảng cách: 390 m
```

## 6. Định dạng file dữ liệu (`data/map.txt`)

```
n m
0 Tên địa điểm 0
...                      (n dòng: mã và tên)
u v w
...                      (m dòng: đường đi hai chiều nối u và v, dài w mét)
```

Dòng trống và dòng bắt đầu bằng `#` được bỏ qua.

## 7. Kiểm thử và thực nghiệm

Bộ kiểm thử nằm trong `Testing/TestRunner.cs` (chạy bằng `-- test` hoặc menu 8). Gồm **22 test case, tất cả đạt**:

| Nhóm | Số test | Nội dung |
|---|---|---|
| Stack lịch sử (`BackHistory`) | 4 | Stack rỗng, 1 phần tử, thứ tự LIFO, Peek không xóa |
| Tìm kiếm (`PlaceSearch`, `PlaceDirectory`) | 11 | Tìm thấy, khác hoa thường, tên không tồn tại, mảng rỗng, mảng 1 phần tử, phần tử đầu/cuối, đối chiếu với `Array.BinarySearch`, lính canh khớp tìm tuần tự |
| Đồ thị (`GraphAlgorithms`, `CampusGraph`) | 7 | BFS đúng số chặng, không có đường đi, điểm đầu trùng điểm cuối, DFS đệ quy và lặp cùng tập đỉnh, đếm thành phần liên thông (2 và 1), **dữ liệu lớn: đường thẳng 100 000 đỉnh** |

Bảng chi tiết từng test nằm trong báo cáo, mục 7.2.

**Thực nghiệm đo thời gian** (`Testing/Experiments.cs`; máy đo: CPU 13400F, RAM 32 GB, .NET 10.0.401; số ngẫu nhiên cố định để chạy lại ra cùng dữ liệu):

*Tìm kiếm tên – tổng thời gian 500 lần tìm (ms):*

| Kích thước | Tìm tuần tự | Tìm lính canh | Tìm nhị phân |
|---|---|---|---|
| 100 000 | 208,86 | 154,73 | 0,287 |
| 200 000 | 330,47 | 287,83 | 0,267 |
| 400 000 | 695,96 | 641,01 | 0,460 |
| 800 000 | 1 233,65 | 1 088,43 | 0,542 |
| 1 600 000 | 2 486,66 | 2 288,40 | 0,631 |

*Đồ thị ngẫu nhiên 100 000 đỉnh, 300 000 cạnh (đỉnh 0 → 99 999, trung bình 20 lượt):*

| Thuật toán | Thời gian trung bình (ms) | Độ dài đường đi |
|---|---|---|
| BFS | 18,27 | 6 chặng |
| DFS lặp | 21,08 | 41 076 chặng |

Nhận xét: BFS và DFS cùng O(n + m) nên thời gian gần nhau, nhưng chỉ BFS đảm bảo đường ít chặng nhất. Ở n = 1 600 000, tìm nhị phân nhanh hơn tìm tuần tự khoảng 3900 lần; tìm lính canh nhanh hơn tìm tuần tự khoảng 8–26%.

## 8. Độ phức tạp (tóm tắt)

| Thao tác | Thời gian | Bộ nhớ phụ |
|---|---|---|
| BFS (n đỉnh, m cạnh) | O(n + m) | O(n) |
| DFS đệ quy | O(n + m) | O(n) (độ sâu đệ quy; dễ tràn stack khi đồ thị rất sâu) |
| DFS lặp (Stack) | O(n + m) | O(n + m) (một đỉnh có thể được đẩy vào Stack nhiều lần, tối đa 2m + 1) |
| Đếm thành phần liên thông | O(n + m) | O(n) cộng thêm bộ nhớ của DFS/BFS dùng bên trong |
| Tìm tuần tự | O(n) | O(1) |
| Tìm lính canh | O(n) | O(1) (mảng cần thêm 1 ô) |
| Tìm nhị phân (danh sách đã sắp xếp) | O(log n) | O(1) |
| Sắp xếp danh sách tên một lần | O(n log n) | O(n) |
| Push, Pop, Peek trên Stack | O(1) (Push khấu hao) | O(k), k là số mục lưu |

## 9. Thành viên và phân công

| Thành viên | MSSV | Phần việc |
|---|---|---|
| Phan Hoàng Quân | 31251021642 | Điều phối, `Program.cs`, Stack lịch sử `BackHistory.cs`, README, slide, video dự phòng; báo cáo mục 1, 2, 3.3, 4.4, 5.3, 6.3, 9 |
| Nguyễn Kim Trinh | 33254020126 | `MapLoader.cs`, `CampusGraph.cs`, `GraphAlgorithms.cs` (BFS, DFS, đếm thành phần liên thông); báo cáo mục 3–6 phần đồ thị, mục 8.1 |
| Nguyễn Tấn Phát | 35253020259 | `PlaceSearch.cs`, `PlaceDirectory.cs` (tìm tuần tự, lính canh, nhị phân), `TestRunner.cs`, `Experiments.cs`; báo cáo mục 3.2, 4.3, 5.2, 6.2, 7, 8.2, 8.3 |

Lịch sử đóng góp của từng người xem ở tab **Commits** của repo.

## 10. Khai báo sử dụng AI

Nhóm đã sử dụng **Claude** và **Gemini** để hỗ trợ học tập, dựng khung dự án (khung mã nguồn, dàn ý README), rà soát mã nguồn, soạn thảo báo cáo và kịch bản thuyết trình. Nhóm đã kiểm chứng bằng cách tự biên dịch và chạy bộ 22 test case, chạy demo và thực nghiệm trên máy của nhóm, chạy tay các thuật toán, đối chiếu với slide bài giảng của thầy và đọc chéo mã nguồn giữa các thành viên. Nhóm chịu trách nhiệm về tính đúng đắn của toàn bộ báo cáo, mã nguồn và kết quả kiểm thử.

Các trao đổi quan trọng với AI được lưu trong thư mục [`docs/ai-log/`](docs/ai-log/) để giảng viên kiểm tra khi cần.

## 11. Tài liệu tham khảo

1. TS. Nguyễn Thành Huy (2026), Slide bài giảng Buổi 3: Ngăn xếp và Hàng đợi (Stack & Queue), môn Cấu trúc dữ liệu và Giải thuật, UEH.
2. TS. Nguyễn Thành Huy (2026), Slide bài giảng Buổi 4: Giải thuật tìm kiếm, môn Cấu trúc dữ liệu và Giải thuật, UEH.
3. TS. Nguyễn Thành Huy (2026), Slide bài giảng Buổi 6: Cây và đồ thị, môn Cấu trúc dữ liệu và Giải thuật, UEH.
4. Microsoft, Tài liệu .NET API (`Stack<T>`, `Queue<T>`, `List<T>`, `Array.Sort`), https://learn.microsoft.com/dotnet/api/
