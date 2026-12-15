Giải mê cung bằng BFS và DFS (C#)

1. Giới thiệu

Chương trình mô hình hóa mê cung dưới dạng ma trận ký tự và tìm đường từ điểm bắt đầu S đến điểm đích G bằng hai thuật toán:

- BFS (Breadth-First Search): sử dụng Queue theo nguyên tắc FIFO, duyệt lần lượt theo từng lớp khoảng cách. Với mê cung không trọng số, BFS tìm được đường đi có số bước ít nhất.
- DFS (Depth-First Search): sử dụng Stack theo nguyên tắc LIFO, đi sâu vào một nhánh trước khi quay lui. DFS tìm một đường đi hợp lệ nhưng không bảo đảm đường đi ngắn nhất.

Chương trình không sử dụng thư viện bên ngoài.

2. Cấu trúc tệp

- Maze.cs: lưu trữ mê cung, kiểm tra dữ liệu đầu vào, kiểm tra ô có thể đi và hiển thị mê cung.
- Solvers.cs: cài đặt BFS, DFS, lưu kết quả tìm kiếm và truy vết đường đi.
- Program.cs: chứa 14 bộ dữ liệu mê cung, các kiểm thử dữ liệu đầu vào, kiểm tra đường đi và đo thời gian trung bình.

3. Quy ước biểu diễn
- Ký hiệu và Ý nghĩa
+ #: Tường, không thể đi qua 
+ .: Ô trống, có thể đi qua 
+ S: Điểm bắt đầu 
+ G: Điểm đích 
+ *: Ký hiệu hiển thị đường đi khi gọi Maze.Print(path)

Mỗi mê cung phải có đúng một S, đúng một G, các dòng có cùng số cột và chỉ chứa các ký tự được quy định.

Mỗi bước di chuyển chỉ được thực hiện theo bốn hướng: lên, xuống, trái, phải. Không xét di chuyển chéo.

4. Cách chạy chương trình

- Cách 1: Visual Studio

1. Tạo dự án Console App bằng C#.
2. Thêm ba tệp Program.cs, Maze.cs, Solvers.cs vào dự án (thay thế các tệp mặc định nếu trùng tên).
3. Đặt dự án Console App làm dự án khởi động.
4. Chọn Build > Build Solution để biên dịch.
5. Chọn Debug > Start Without Debugging hoặc nhấn Ctrl + F5 để chạy.

Cách 2: .NET CLI

Đặt ba tệp .cs trong cùng một thư mục dự án Console App, mở Terminal tại thư mục dự án và chạy:

bash
dotnet build
dotnet run

Cần cài đặt .NET SDK tương thích với Target Framework của dự án.

5. Cách đọc kết quả

Với mỗi mê cung, chương trình hiển thị:

- Trạng thái: thuật toán có tìm thấy đường đi hay không.
- Số bước di chuyển: số cạnh trên đường đi; nếu đường đi gồm k ô thì số bước bằng k - 1.
- Đường đi: danh sách tọa độ từ S đến G.
- Số ô đã phát hiện (VisitedCount): số ô được đánh dấu đã thăm; tính cả điểm bắt đầu.
- Số ô đã xử lý (ExpandedCount): số ô được lấy ra để xét; tính cả ô đích nếu tìm thấy.
- Kích thước Queue/Stack lớn nhất: số phần tử lớn nhất được ghi nhận trong cấu trúc đang dùng. Với DFS, Stack lưu các khung duyệt để mô phỏng quá trình đi sâu và quay lui.
- Thời gian trung bình: thời gian thực thi trung bình của một lần gọi thuật toán, tính bằng mili giây. Chương trình thực hiện một lượt làm nóng và sau đó đo 1.000 lần; thời gian in kết quả không được tính.

VisitedCount và ExpandedCount là hai chỉ số khác nhau. Không nên gọi cả hai bằng cùng một tên “số ô đã thăm” khi phân tích kết quả.

Chỉ số Queue/Stack lớn nhất là chỉ số về số phần tử, không phải số byte bộ nhớ thực tế. Chương trình hiện không đo lượng RAM mà tiến trình sử dụng.

 6. Cách chương trình kiểm tra kết quả

Mỗi test mê cung được kiểm tra theo các điều kiện:

1. BFS và DFS có cho kết quả tìm thấy/không tìm thấy đúng với kết quả mong đợi hay không.
2. Nếu tìm thấy, đường đi phải bắt đầu tại S, kết thúc tại G.
3. Mọi ô trên đường đi phải nằm trong mê cung và không phải tường.
4. Hai ô liên tiếp phải kề cạnh theo một trong bốn hướng cho phép.
5. BFS không được trả về đường đi dài hơn DFS khi cả hai đều tìm thấy đích trong cùng mê cung không trọng số.

Ngoài 14 test mê cung, chương trình có 12 kiểm thử riêng cho dữ liệu null, mê cung rỗng, dòng không đồng đều, ký tự không hợp lệ, thiếu hoặc trùng S/G.

- Số bước BFS kỳ vọng được khai báo trong bộ kiểm thử

| Test | Kết quả mong đợi | Số bước BFS |
|---|---:|---:|
| TC01 | Có đường đi | 4 |
| TC02 | Có đường đi | 7 |
| TC03 | Không có đường đi | -1 |
| TC04 | Có đường đi | 10 |
| TC05 | Có đường đi | 6 |
| TC06 | Có đường đi | 1 |
| TC07 | Có đường đi | 1 |
| TC08 | Có đường đi | 12 |
| TC09 | Có đường đi | 9 |
| TC10 | Có đường đi | 9 |
| TC11 | Có đường đi | 14 |
| TC12 | Không có đường đi | -1 |
| TC13 | Có đường đi | 13 |
| TC14 | Có đường đi | 24 |

Đây là giá trị kỳ vọng dùng để kiểm tra tự động, không phải số liệu thời gian hay bộ nhớ thực nghiệm. Cần chạy chương trình C# để xác nhận kết quả trên môi trường của nhóm.

 7. Lưu ý khi báo cáo thực nghiệm

- Chạy chương trình trên cùng một máy và cùng cấu hình cho cả BFS và DFS.
- Không so sánh thời gian của một lần chạy đơn lẻ trên mê cung nhỏ vì sai số đo có thể đáng kể.
- Ghi rõ số lần lặp và cách tính thời gian trung bình.
- Không suy ra bộ nhớ thực tế từ kích thước Queue/Stack lớn nhất.
- Kết quả đo thời gian phụ thuộc CPU, hệ điều hành, phiên bản .NET, trạng thái máy và môi trường chạy. Cần lấy số liệu từ lần chạy thực tế của nhóm.
- Thứ tự xét láng giềng cố định là: lên, xuống, trái, phải. Thay đổi thứ tự này có thể làm DFS tìm ra đường đi khác.

 8. Trạng thái xác minh bản mã

Các thuật toán và 14 bộ dữ liệu đã được rà soát bằng mô phỏng độc lập để đối chiếu tính tìm thấy, tính hợp lệ của đường đi và số bước BFS kỳ vọng. Tuy nhiên, môi trường tạo bộ mã hiện tại không có .NET SDK hoặc trình biên dịch C# (dotnet, csc, mcs), vì vậy bản mã chưa được biên dịch và chạy trực tiếp tại đây. Trước khi nộp, cần mở dự án trong Visual Studio hoặc môi trường có .NET SDK, chạy Build và chạy toàn bộ chương trình để xác nhận kết quả C# thực tế.
