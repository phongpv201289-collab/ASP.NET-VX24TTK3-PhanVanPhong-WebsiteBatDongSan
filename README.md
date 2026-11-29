# ASP.NET-VX24TTK3-PhanVanPhong-WebsiteBatDongSan

\## 1. Tổng quan dự án



Findhouses là website đăng và tra cứu tin bán, cho thuê bất động sản, xây dựng bằng \*\*ASP.NET Core MVC\*\*. Khách truy cập có thể tìm tin theo nhiều tiêu chí và gửi lời nhắn cho người đăng. Thành viên quản lý tin, ảnh, danh sách yêu thích và liên hệ nhận được. Quản trị viên kiểm duyệt tin trước khi công khai.



\### Chức năng chính



| Nhóm người dùng | Chức năng |

| --- | --- |

| Khách chưa đăng nhập | Xem trang chủ, tìm kiếm, lọc và phân trang, xem chi tiết tin đã duyệt, gửi liên hệ, đăng ký, đăng nhập và khôi phục mật khẩu. |

| Thành viên | Cập nhật hồ sơ, đổi mật khẩu, thêm, sửa hoặc xóa tin của mình, quản lý ảnh, lưu tin yêu thích và đánh dấu liên hệ đã xử lý. |

| Quản trị viên | Xem trang tổng quan, duyệt hoặc từ chối tin, quản lý tin và loại bất động sản, tìm kiếm và khóa hoặc mở khóa tài khoản, xem và xóa liên hệ. |



Tin mới và tin đã chỉnh sửa được đưa vào hàng chờ duyệt. Tin đã duyệt xuất hiện trong kết quả tra cứu. Khi từ chối, quản trị viên ghi lý do để người đăng chỉnh sửa và gửi lại. Trang tổng quan hiển thị số tin, tài khoản và liên hệ, kèm danh sách tin chờ duyệt, tin mới đăng và liên hệ chưa xử lý. Các bên tự thỏa thuận, ký hợp đồng và thanh toán bên ngoài website.



\### Công nghệ sử dụng



| Thành phần | Công nghệ |

| --- | --- |

| Nền tảng | .NET 10, ASP.NET Core MVC, Razor Views |

| Truy cập dữ liệu | Entity Framework Core 10.0.8, SQL Server |

| Xác thực | Xác thực bằng cookie, phân quyền thành viên và quản trị viên, BCrypt.Net-Next 4.0.3 |

| Giao diện | Bootstrap 5, CSS, JavaScript, jQuery; tài nguyên giao diện Findhouses |



Cơ sở dữ liệu có sáu bảng nghiệp vụ: `NguoiDung`, `LoaiBatDongSan`, `BatDongSan`, `AnhBatDongSan`, `YeuThich` và `LienHe`.



\### Cấu trúc mã nguồn



```text

BatDongSan.sln                 Solution của dự án

BatDongSanWeb/

├── Controllers/               Xử lý yêu cầu và kiểm tra quyền truy cập

├── Models/                    Các thực thể nghiệp vụ

├── ViewModels/                Dữ liệu biểu mẫu và dữ liệu hiển thị

├── Views/                     Giao diện Razor cho người dùng và Admin

├── Services/                  Xử lý tin đăng, ảnh và mật khẩu

├── Data/                      DbContext và dữ liệu khởi tạo

├── Migrations/                Lịch sử thay đổi cấu trúc cơ sở dữ liệu

├── wwwroot/                   CSS, JavaScript, thư viện và hình ảnh

├── Properties/launchSettings.json

├── appsettings.json           Cấu hình chung và kết nối SQL Server

├── appsettings.Development.json

└── Program.cs                 Cấu hình ứng dụng và Dependency Injection

database/BatDongSan.sql        Bản xuất cấu trúc bảng và dữ liệu SQL Server

```



\## 2. Hướng dẫn cài đặt



\### 2.1. Chuẩn bị môi trường



\- \*\*.NET 10 SDK\*\* để tải các gói phụ thuộc, biên dịch và chạy dự án `net10.0`.

\- \*\*SQL Server\*\* đang hoạt động. Có thể dùng instance mặc định, SQL Server Express hoặc SQL Server LocalDB trên Windows.

\- \*\*PowerShell\*\* hoặc terminal và trình duyệt web.

\- \*\*SQL Server Management Studio (SSMS)\*\* để nhập `BatDongSan.sql` và kiểm tra dữ liệu.



Các thư viện giao diện được cung cấp sẵn trong `wwwroot/lib`.



Mở PowerShell tại thư mục chứa `BatDongSan.sln`. Với vị trí hiện tại:



```powershell

Set-Location 'D:\\SUPPORT\_FULL\\ASP.NET MVC\_BDS'

dotnet --list-sdks

```



Kết quả cần có SDK phiên bản `10.0.x`.



\### 2.2. Cấu hình kết nối cơ sở dữ liệu



File `BatDongSanWeb/appsettings.json` hiện kết nối tới SQL Server `9321PH3`, cơ sở dữ liệu `BatDongSan` bằng xác thực Windows.



```json

{

&#x20; "ConnectionStrings": {

&#x20;   "DefaultConnection": "Server=9321PH3;Database=BatDongSan;Trusted\_Connection=True;TrustServerCertificate=True;Connect Timeout=10"

&#x20; }

}

```



Khi chạy trên máy khác, tạo `BatDongSanWeb/appsettings.Local.json` để ghi cấu hình SQL Server của máy đó. File cấu hình riêng đã được khai báo trong `.gitignore`. Ví dụ với LocalDB:



```json

{

&#x20; "ConnectionStrings": {

&#x20;   "DefaultConnection": "Server=(localdb)\\\\MSSQLLocalDB;Database=BatDongSan;Trusted\_Connection=True;TrustServerCertificate=True;Connect Timeout=10"

&#x20; }

}

```



Chọn giá trị `Server` phù hợp với instance đã cài. Khi mở SSMS, kết nối vào cùng instance mà website sử dụng.



| Instance | Giá trị trong chuỗi JSON |

| --- | --- |

| SQL Server mặc định trên máy | `Server=.;` |

| SQL Server Express | `Server=.\\\\SQLEXPRESS;` |

| SQL Server LocalDB | `Server=(localdb)\\\\MSSQLLocalDB;` |



Nếu dùng SQL Server Authentication, thay `Trusted\_Connection=True;` bằng `User Id=<ten\_dang\_nhap>;Password=<mat\_khau>;` trong cấu hình riêng của máy.



Cũng có thể đặt kết nối bằng biến môi trường thay cho file cấu hình:



```powershell

$env:ConnectionStrings\_\_DefaultConnection = 'Server=.;Database=BatDongSan;Trusted\_Connection=True;TrustServerCertificate=True;Connect Timeout=10'

```



Biến trên áp dụng cho cửa sổ PowerShell hiện tại và có độ ưu tiên cao hơn `appsettings.Local.json`. Dùng cùng một instance SQL Server khi nhập dữ liệu trong SSMS và khi chạy website.



\### 2.3. Nhập cơ sở dữ liệu



1\. Mở SSMS và kết nối tới instance SQL Server đã chọn ở mục 2.2.

2\. Mở `database/BatDongSan.sql` và bấm \*\*Execute\*\* hoặc \*\*F5\*\* để chạy toàn bộ file.

3\. Nhấp chuột phải vào \*\*Databases\*\*, chọn \*\*Refresh\*\*, rồi mở \*\*BatDongSan → Tables\*\* để kiểm tra kết quả.



File `BatDongSan.sql` tạo cơ sở dữ liệu `BatDongSan` nếu cần, rồi khôi phục các bảng, dữ liệu và lịch sử migration. Script yêu cầu cơ sở dữ liệu đích trống. Nếu đã nhập thành công, tiếp tục chạy website với cơ sở dữ liệu hiện có.



\### 2.4. Khôi phục package và build



Chạy tại thư mục solution:



```powershell

dotnet restore BatDongSan.sln

dotnet build BatDongSan.sln --no-restore

```



Lần restore đầu cần kết nối đến nguồn NuGet để tải các package còn thiếu. Sau khi build thành công, tiếp tục chạy ứng dụng theo phần bên dưới.



\## 3. Hướng dẫn chạy dự án



\### 3.1. Khởi động ứng dụng



```powershell

dotnet run --project BatDongSanWeb --launch-profile http

```



Profile `http` thiết lập môi trường \*\*Development\*\*. Sau khi ứng dụng khởi động, mở địa chỉ xuất hiện sau dòng `Now listening on:` trong terminal. Giữ terminal mở khi sử dụng website và nhấn `Ctrl+C` để dừng ứng dụng.



Ứng dụng sử dụng cơ sở dữ liệu đã nhập ở mục 2.3. Trong Development, EF Core kiểm tra lịch sử migration khi khởi động. Khi tài khoản `admin@batdongsan.vn` đã có trong dữ liệu nhập, ứng dụng bỏ qua bước tạo dữ liệu mẫu.



\### 3.2. Truy cập và đăng nhập



Tại trang chủ, chọn \*\*Đăng nhập\*\*. Sau khi xác thực tài khoản quản trị, ứng dụng chuyển đến trang \*\*Tổng quan\*\*.



Thông tin tài khoản quản trị mẫu:



| Thông tin | Giá trị |

| --- | --- |

| Email | `admin@batdongsan.vn` |

| Mật khẩu | `Admin@123` |



Sau khi đăng nhập, vào \*\*Hồ sơ cá nhân\*\* để cập nhật số điện thoại và đổi mật khẩu. Ứng dụng gán một số điện thoại mẫu khi tạo tài khoản quản trị. Chức năng khôi phục mật khẩu đối chiếu email và số điện thoại đã đăng ký.



Để sử dụng với vai trò thành viên, chọn \*\*Đăng ký\*\* trên website. Luồng kiểm tra chính gồm đăng tin, kiểm duyệt, tra cứu, gửi liên hệ và đánh dấu liên hệ đã xử lý.



\### 3.3. Chạy bằng IDE



1\. Mở `BatDongSan.sln` bằng IDE hỗ trợ .NET 10.

2\. Chọn `BatDongSanWeb` làm project khởi động.

3\. Kiểm tra kết nối SQL Server theo mục 2.2.

4\. Chọn profile \*\*http\*\* và chạy dự án.



\### 3.4. Lỗi thường gặp và lưu ý vận hành



| Hiện tượng | Cách xử lý |

| --- | --- |

| SDK không hỗ trợ `net10.0` | Cài .NET 10 SDK, mở lại terminal và kiểm tra bằng `dotnet --list-sdks`. |

| Không kết nối được SQL Server hoặc kết nối hết thời gian chờ | Kiểm tra SQL Server/LocalDB đã chạy, tên instance, thông tin đăng nhập và biến `ConnectionStrings\_\_DefaultConnection` trong terminal. |

| Không có quyền tạo cơ sở dữ liệu hoặc bảng | Dùng tài khoản SQL Server có quyền phù hợp để chạy `BatDongSan.sql` trong SSMS. |

| Script báo cơ sở dữ liệu đích đã có bảng | Nếu dữ liệu đã được nhập, dùng cơ sở dữ liệu hiện có để chạy website. Để nhập một bản riêng, chọn một instance có cơ sở dữ liệu đích trống. |

| Cổng của ứng dụng đang được sử dụng | Dừng tiến trình đang dùng cổng hoặc cập nhật `applicationUrl` của profile `http` trong `BatDongSanWeb/Properties/launchSettings.json`. Chạy lại dự án và mở địa chỉ mới hiển thị trong terminal. |

| Không đăng nhập được bằng tài khoản quản trị mẫu | Kiểm tra website đang kết nối đúng cơ sở dữ liệu đã nhập. Nếu tài khoản đã đổi mật khẩu, sử dụng mật khẩu hiện tại. |

| Restore thất bại hoặc xuất hiện cảnh báo `NU1900` | Kiểm tra kết nối mạng, proxy và nguồn NuGet. `NU1900` cho biết chưa lấy được dữ liệu kiểm tra lỗ hổng; xem riêng kết quả build để xác định có lỗi biên dịch hay không. |



Ảnh do người dùng tải lên nằm tại `BatDongSanWeb/wwwroot/uploads/batdongsan/`. Khi sao lưu hoặc chuyển môi trường, cần giữ cả database và thư mục ảnh này.



Ngoài Development, `Database:Initialize` và `Database:Seed` mặc định tắt. Nếu chạy ở môi trường khác, cần chuẩn bị database và tài khoản trước, đồng thời cấu hình HTTPS và thông tin kết nối phù hợp. Đổi mật khẩu Admin mẫu trước khi công khai website.



