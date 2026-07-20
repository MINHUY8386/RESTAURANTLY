# Hướng dẫn Deploy Restaurantly lên Somee.com (miễn phí)

Somee.com hỗ trợ ASP.NET Core (tới .NET 9) và cấp kèm 1 database **MS SQL Express miễn phí**
(giới hạn 30MB data / 30MB log — đủ dùng cho đồ án môn học).

Project đã được cấu hình sẵn để **tự động chuyển đổi CSDL**:
- Chạy ở máy bạn (`dotnet run`) → vẫn dùng **SQLite** như cũ, không cần sửa gì.
- Khi publish lên Somee (môi trường "Production") → tự chuyển sang dùng **SQL Server** theo
  cấu hình trong `appsettings.Production.json`.

---

## Bước 1 — Đăng ký tài khoản & tạo hosting trên Somee

1. Vào https://somee.com → **Sign Up** (không cần thẻ tín dụng).
2. Sau khi đăng nhập, vào trang quản trị **Doka** → chọn gói **Free ASP.NET Hosting**.
3. Đặt tên website (subdomain dạng `tenweb.somee.com`).

## Bước 2 — Tạo database MS SQL

1. Trong Doka control panel → mục **MSSQL Databases** → **Create Database**.
2. Sau khi tạo xong, Somee sẽ cho bạn:
   - **Server name** (dạng `tenweb.mssql.somee.com`)
   - **Database name**
   - **Username** / **Password**
3. Ghi lại đầy đủ 4 thông tin này — cần dùng ở Bước 3.

## Bước 3 — Điền connection string vào project

Mở file **`appsettings.Production.json`**, sửa dòng `SqlServerConnection`:

```json
"SqlServerConnection": "Server=tenweb.mssql.somee.com;Database=TenDatabase;User Id=TenDangNhap;Password=MatKhau;TrustServerCertificate=True;MultipleActiveResultSets=true;"
```

Thay đúng 4 giá trị Server/Database/User Id/Password bằng thông tin Somee cấp ở Bước 2.

## Bước 4 — Publish project

Trong Visual Studio:
1. Chuột phải vào project → **Publish**.
2. Chọn target **Folder**.
3. Cấu hình: Configuration = **Release**, Target Framework = **net8.0**, Deployment Mode =
   **Framework-Dependent** (nhẹ hơn) hoặc **Self-Contained** (không cần cài .NET Runtime trên
   server — Somee thường đã có sẵn .NET Core runtime nên chọn Framework-Dependent là đủ).
4. Bấm **Publish** → project sẽ build ra thư mục (mặc định `bin\Release\net8.0\publish\`).

Hoặc bằng dòng lệnh:
```powershell
dotnet publish -c Release -o ./publish
```

Sau khi publish, **kiểm tra trong thư mục `publish/` phải có file `web.config`** — đây là
file bắt buộc để IIS trên Somee biết cách chạy ứng dụng .NET Core. File này được tự động
sinh ra, nếu không thấy thì báo lại cho tôi.

## Bước 5 — Upload lên Somee bằng FTP

1. Trong Doka control panel → lấy thông tin **FTP** (địa chỉ, username, password).
2. Dùng **FileZilla** (hoặc bất kỳ FTP client nào):
   - Host: `ftp://tenweb.somee.com`
   - Username/Password: theo Somee cấp
3. Upload **toàn bộ nội dung bên trong thư mục `publish/`** (không phải thư mục `publish` mẹ)
   lên thư mục gốc trên server (thường có tên trùng với domain, ví dụ `www.tenweb.somee.com`).

## Bước 6 — Kiểm tra

Mở trình duyệt vào `http://tenweb.somee.com`.

Lần chạy đầu tiên, `SeedData.Initialize()` sẽ tự tạo bảng và nạp dữ liệu mẫu vào database
Somee — giống hệt như khi chạy ở máy bạn với SQLite trước đây.

---

## Các lỗi thường gặp

| Lỗi | Nguyên nhân / cách sửa |
|---|---|
| Lỗi 500 khi vào trang | Thường do thiếu `web.config`, hoặc connection string sai. Vào Doka bật "Detailed error" để xem lỗi cụ thể. |
| Không kết nối được database | Kiểm tra lại đúng Server/Database/User/Password trong `appsettings.Production.json`, đảm bảo có `TrustServerCertificate=True`. |
| Tải ảnh lên (menu/nhân viên) báo lỗi | Hosting share có thể chặn quyền ghi file vào `wwwroot/img/uploads`. Nếu gặp lỗi này, dùng cách nhập **URL ảnh** thay vì tải file trực tiếp khi ở trên Somee. |
| Trang bị dừng sau vài ngày không ai truy cập | Somee tự xoá site free nếu 30 ngày không có ai truy cập, và xoá DB nếu không có truy vấn nào — chỉ cần thỉnh thoảng vào lại là được. |
| Muốn đổi tên miền riêng | Vào Doka → Domain → trỏ domain riêng của bạn về Somee (cần mua domain ở nơi khác trước). |

Nếu gặp lỗi cụ thể trong lúc deploy, chụp màn hình lỗi (hoặc copy nguyên văn) gửi cho tôi để tôi hướng dẫn tiếp.
