# GreenShop

Website bán cây cảnh trực tuyến xây dựng bằng **ASP.NET MVC 5** và **Microsoft SQL Server**.

## Tech Stack

- **Backend:** C#, ASP.NET MVC 5 (.NET Framework 4.7.2), LINQ to SQL
- **Frontend:** Razor View, HTML5, CSS3, Bootstrap 5, jQuery
- **Database:** Microsoft SQL Server

## Tính năng chính

**Khách hàng**
- Xem danh sách, chi tiết sản phẩm (giá, mô tả, tồn kho)
- Tìm kiếm, lọc theo danh mục, sắp xếp theo giá / mới nhất và phân trang
- Đăng ký, đăng nhập (Session), xem lịch sử và chi tiết đơn hàng
- Giỏ hàng (thêm, cập nhật số lượng, xóa) và đặt hàng tự động kiểm tra & trừ tồn kho

**Quản trị viên (`/Admin/Login`)**
- Quản lý sản phẩm: thêm mới (upload ảnh), chỉnh sửa, ẩn/khôi phục (soft delete `IsDeleted`), xóa vĩnh viễn
- Quản lý đơn hàng: tìm kiếm, lọc theo trạng thái, xem chi tiết và duyệt đơn
- Quản lý & tìm kiếm khách hàng
- Thống kê doanh thu, đơn hàng, khách hàng, sản phẩm và biểu đồ 6 tháng gần nhất

## Cấu trúc thư mục

```text
├── Controllers/    # GreenShop, NguoiDung, GioHang, Admin, KhachHang, QuanLyDonHang
├── Models/         # Entity models & GreenShopDataContext (LINQ to SQL)
├── Views/          # Razor Views (.cshtml)
├── Content/        # CSS & Bootstrap 5
├── Scripts/        # jQuery & Bootstrap JS
├── hinh/           # Ảnh sản phẩm
├── GreenShop.sql   # Script tạo database & dữ liệu mẫu (SQL Server)
└── GreenShop.sln
```

## Cài đặt & Chạy local

1. Clone repo:
   ```bash
   git clone https://github.com/phat27085/GreenShop.git
   ```
2. Mở **SQL Server Management Studio (SSMS)** và chạy file `GreenShop.sql` để tạo database `GreenShop` kèm dữ liệu mẫu.
3. Cập nhật `Data Source` trong chuỗi kết nối SQL Server (`GreenShopDataContext` / `Web.config`) cho khớp với máy của bạn.
4. Mở `GreenShop.sln` bằng **Visual Studio**, restore NuGet packages và nhấn **F5** để chạy.

**Tài khoản Admin mặc định (demo):** `admin` / `123456`

## Tác giả

Nguyễn Trần Tấn Phát — [@phat27085](https://github.com/phat27085)
