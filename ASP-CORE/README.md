# MvcMovie – Cửa hàng phim trực tuyến

Bài thực hành Phát triển ứng dụng Thương mại điện tử tại UEH. Sinh viên Hà Quỳnh Như, MSSV 31241026992, lớp học phần EE0002.

## Mục tiêu và chức năng

Ứng dụng mô phỏng cửa hàng phim trực tuyến. Người dùng có thể xem danh sách phim, thêm phim vào giỏ và nhập thông tin giao hàng khi đặt đơn. Ứng dụng có chức năng quản lý phim và thể loại, tải ảnh phim, đăng ký và đăng nhập, lưu hóa đơn cùng chi tiết hóa đơn. Email xác nhận cần cấu hình Gmail SMTP.

## Công nghệ

ASP.NET Core MVC và Razor Views trên .NET 10, Entity Framework Core, SQL Server, ASP.NET Core Identity, Bootstrap và Session. Website triển khai trên Somee.

## Cấu trúc

- `SourceCode/` chứa dự án MVC, các model, controller, view, migration và tài nguyên tĩnh.
- `Report/` dành cho báo cáo Word và thư mục `images/` chứa ảnh minh chứng.

## Cài đặt và chạy

Cài .NET 10 SDK và chuẩn bị một cơ sở dữ liệu SQL Server. Từ thư mục `ASP-CORE`, chạy:

```powershell
cd .\SourceCode
dotnet restore
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=YOUR_DATABASE;User ID=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True"
dotnet tool install --global dotnet-ef --version '10.0.*'
dotnet ef database update -- --environment Development
dotnet run --launch-profile https
```

Nếu đã cài `dotnet-ef` phiên bản 10, bỏ qua lệnh cài công cụ. Mở địa chỉ được in sau dòng `Now listening on` và vào `/Movies`. Dùng một cơ sở dữ liệu kiểm thử do người chạy quản lý trước khi áp dụng migration.

Để thử email đặt hàng, đặt thêm hai khóa User Secrets bằng địa chỉ Gmail và App Password của tài khoản gửi. Ở môi trường hosting, cấu hình các giá trị này riêng. Các giá trị trong `appsettings.example.json` chỉ là mẫu.

```powershell
dotnet user-secrets set "Email:Address" "YOUR_GMAIL_ADDRESS"
dotnet user-secrets set "Email:AppPassword" "YOUR_GMAIL_APP_PASSWORD"
```

[Website đã triển khai trên Somee](http://uehptudw31241026992.somee.com/Movies)
