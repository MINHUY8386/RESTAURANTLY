# Restaurantly - ASP.NET Core MVC

Bản chuyển đổi từ ứng dụng React sang **ASP.NET Core MVC** (.NET 8), theo đúng cấu trúc
`Controllers / Models / Views (EF Core)` như trong loạt bài "ASP NET CORE MVC" của Ngô Văn Linh,
đồng thời bổ sung thêm nhiều tính năng so với bài mẫu gốc.

## Cấu trúc dự án

```
RestaurantlyMvc/
├── Controllers/            # HomeController, AccountController, PaymentController
├── Areas/Admin/             # Toàn bộ trang quản trị (giống Admin panel trong video)
│   ├── Controllers/         # Dashboard, MenuItems, Staff, Reservations, Users, ContactMessages, Settings
│   └── Views/
├── Data/                    # AppDbContext (EF Core), SeedData, PasswordHasher
├── Models/                  # MenuItem, StaffItem, Reservation, UserAccount, ContactMessage, SystemSettings...
├── Views/                   # Trang public: Home, Account (Login/Register), Payment
├── Helpers/Icon.cs          # Icon SVG dùng chung cho Razor views
└── wwwroot/                 # css/site.css, js/site.js, img/uploads
```

## Những gì đã có trong bài mẫu (video) và đã áp dụng

- `DbContext` (EF Core) + `Controllers` theo mô hình MVC chuẩn (giống `ProductController`, `FoodContext` trong video).
- Models ánh xạ trực tiếp sang bảng CSDL bằng EF Core (Code First, `Database.EnsureCreated()`).
- CRUD đầy đủ (Create/Read/Update/Delete) cho các thực thể quản trị.

## Tính năng bổ sung thêm so với video mẫu

- **Area "Admin"** tách biệt hoàn toàn khỏi site công khai, có `[Authorize(Policy = "AdminOrStaff")]`.
- **Đăng nhập/Đăng ký khách hàng** bằng Cookie Authentication + mật khẩu băm (SHA-256 salt), không lưu plaintext.
- **Luồng đặt bàn → đặt món trước (pre-order) → thanh toán cọc QR/thẻ (giả lập VietQR)** hoàn chỉnh bằng Session.
- **Quản lý người dùng**: tìm kiếm, lọc theo vai trò/trạng thái, khóa/mở tài khoản, gắn thống kê chi tiêu.
- **Quản lý liên hệ**: bộ đếm chưa đọc/đã đọc/đã trả lời, trả lời trực tiếp trong trang quản trị (AJAX).
- **Cài đặt hệ thống** (tên nhà hàng, giờ mở cửa, mạng xã hội, mức cọc/khách) chỉnh sửa được, áp dụng động toàn site.
- **Upload ảnh** (menu & nhân viên) từ máy tính, lưu vào `wwwroot/img/uploads`, thay vì chỉ nhập URL.
- **Thực đơn & phân trang** tải bằng AJAX (không reload trang) khi lọc theo danh mục.
- Toàn bộ giao diện giữ nguyên phong cách/màu sắc bản gốc (theme vàng - đen, font Playfair Display/Poppins).

## Chạy dự án

Yêu cầu: **.NET 8 SDK**.

```bash
cd RestaurantlyMvc
dotnet restore
dotnet run
```

Ứng dụng sẽ tự tạo file SQLite `restaurantly.db` và seed dữ liệu mẫu (món ăn, nhân viên, cài đặt, tài khoản admin) khi chạy lần đầu.

Mở trình duyệt tại địa chỉ được in ra console (thường là `https://localhost:5001` hoặc `http://localhost:5000`).

### Tài khoản quản trị mặc định

- Email: `admin@restaurantly.vn`
- Mật khẩu: `admin123`

## Ghi chú

- Cơ sở dữ liệu dùng **SQLite** để chạy được ngay không cần cài đặt SQL Server. Muốn đổi sang SQL Server, chỉnh
  `ConnectionStrings:DefaultConnection` trong `appsettings.json` và đổi `UseSqlite` thành `UseSqlServer` trong `Program.cs`
  (nhớ đổi `PackageReference` sang `Microsoft.EntityFrameworkCore.SqlServer`).
- Dự án dùng `Database.EnsureCreated()` thay vì Migrations để đơn giản hoá; nếu muốn dùng Migrations chuẩn,
  chạy `dotnet ef migrations add Init` rồi `dotnet ef database update`.
