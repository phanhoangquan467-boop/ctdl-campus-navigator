# Campus Navigator – Ứng dụng chỉ đường trong khuôn viên trường

Tiểu luận môn **Cấu trúc dữ liệu và Giải thuật** – Trường Đại học Kinh tế TP.HCM 
Giảng viên: TS. Nguyễn Thành Huy · Ngôn ngữ: C#

## 1. Bài toán
Bản đồ khuôn viên trường gồm nhiều địa điểm như cổng, tòa nhà, thư viện, căng tin nối với nhau bằng các đường đi.
Chương trình giúp người dùng:
- tìm đường đi **ít chặng nhất** giữa hai địa điểm, và thông báo khi **không có đường đi**;
- so sánh cách tìm đường của BFS và DFS;
- tra cứu địa điểm theo tên;
- quay lại các lần tìm kiếm trước.

- **Đầu vào:** file bản đồ `data/map.txt` ; điểm xuất phát và điểm đến do người dùng nhập (tên hoặc mã số).
- **Đầu ra:** đường đi, số chặng, tổng khoảng cách (mét).
- **Ràng buộc:** các đường đi hai chiều; mã địa điểm từ 0 đến n−1; khoảng cách là số nguyên không âm.

## 2. Cấu trúc dữ liệu và thuật toán 
| Buổi | Nội dung | Dùng ở đâu |
|---|---|---|
| Buổi 6 – Cây và đồ thị | Đồ thị biểu diễn bằng danh sách kề `List<int>[]`; BFS, DFS (đệ quy và lặp), đếm thành phần liên thông | Tìm đường, so sánh BFS và DFS |
| Buổi 3 – Stack & Queue | `Queue<int>` cho BFS; `Stack<int>` cho DFS lặp; `Stack<string>` cho lịch sử "Quay lại" | BFS, DFS lặp, nút Quay lại |
| Buổi 4 – Tìm kiếm | Tìm tuần tự và tìm nhị phân trên danh sách tên đã sắp xếp | Tra cứu địa điểm |

## 3. Cấu trúc thư mục
```
ctdl-campus-navigator/
├── README.md
├── CampusNavigator.sln
├── data/map.txt                      # dữ liệu bản đồ mẫu
└── src/CampusNavigator/
    ├── Program.cs                    # menu và demo (Quân)
    ├── Core/                         # đọc file, đồ thị danh sách kề (dùng chung)
    ├── Graph/GraphAlgorithms.cs      # BFS, DFS, đếm thành phần liên thông (Trinh)
    ├── Search/                       # tìm tuần tự, tìm nhị phân (Phát)
    ├── History/BackHistory.cs        # Stack lịch sử Quay lại (Quân)
    └── Testing/                      # bộ kiểm thử và thực nghiệm (Phát)
```

## 4. Yêu cầu môi trường
- .NET SDK 8.0 trở lên (kiểm tra bằng lệnh `dotnet --version`).
- Nếu máy dùng phiên bản .NET khác, sửa dòng `TargetFramework` trong `src/CampusNavigator/CampusNavigator.csproj`.

## 5. Cách chạy
```bash
git clone https://github.com/phanhoangquan467-boop/ctdl-campus-navigator.git
cd ctdl-campus-navigator
dotnet run --project src/CampusNavigator            # mở menu
dotnet run --project src/CampusNavigator -- demo    # demo nhanh: dữ liệu chuẩn + trường hợp biên
dotnet run --project src/CampusNavigator -- test    # chạy bộ kiểm thử
dotnet run --project src/CampusNavigator -- exp     # chạy thực nghiệm đo thời gian
```
Hoặc mở `CampusNavigator.sln` bằng Visual Studio và nhấn F5.

## 6. Định dạng file dữ liệu (`data/map.txt`)
```
n m
0 Tên địa điểm 0
...                      (n dòng: mã và tên)
u v w
...                      (m dòng: đường đi hai chiều nối u và v, dài w mét)
```
Dòng trống và dòng bắt đầu bằng `#` được bỏ qua.

## 7. Kiểm thử
Bộ kiểm thử nằm trong `Testing/TestRunner.cs`, chạy bằng `dotnet run --project src/CampusNavigator -- test`.
Gồm các trường hợp thông thường, trường hợp biên (điểm đầu trùng điểm cuối, không có đường đi, tên không tồn tại, Stack rỗng) và dữ liệu lớn.
*(Nhóm cập nhật số lượng test và kết quả thực nghiệm khi hoàn thành.)*

## 8. Độ phức tạp (tóm tắt)
| Thao tác | Thời gian | Bộ nhớ |
|---|---|---|
| BFS, DFS (n đỉnh, m cạnh) | O(n + m) | O(n) |
| Tìm tuần tự | O(n) | O(1) |
| Tìm nhị phân (danh sách đã sắp xếp) | O(log n) | O(1) |
| Sắp xếp danh sách tên một lần | O(n log n) | O(n) |
| Push, Pop, Peek trên Stack | O(1) trung bình | O(số phần tử) |

## 9. Thành viên và phân công
| Thành viên | MSSV | Phần việc |
|---|---|---|
| Phan Hoàng Quân | 31251021642 | Điều phối, `Program.cs`, Stack lịch sử, README, slide, báo cáo mục 1, 2, 9 |
| Nguyễn Kim Trinh | 33254020126 | BFS, DFS, đếm thành phần liên thông; báo cáo mục 3–6 phần đồ thị |
| Nguyễn Tấn Phát |35253020259 | Tìm tuần tự, tìm nhị phân, kiểm thử, thực nghiệm; báo cáo mục 3–6 phần tìm kiếm, mục 7, 8 |

Lịch sử đóng góp của từng người xem ở tab **Commits** của repo.

## 10. Khai báo sử dụng AI
Nhóm đã sử dụng Claude AI để tham khảo code và tạo ý tưởng thực tiễn. Nội dung được hỗ trợ gồm khung dàn ý README và khung CODE cũng như SCRIPT để thuyết trình. Nhóm đã kiểm chứng bằng chạy tay các thuật toán và đưa ra kết luận chính xác và chịu trách nhiệm về tính đúng đắn của toàn bộ báo cáo, mã nguồn và kết quả kiểm thử.

## 11. Tài liệu tham khảo
- TS. Nguyễn Thành Huy, slide bài giảng môn Cấu trúc dữ liệu và Giải thuật, UEH: Buổi 3 (Stack & Queue), Buổi 4 (Giải thuật tìm kiếm), Buổi 6 (Cây và đồ thị).
