# Hướng dẫn chạy dự án "CellPhoneVN" trên Visual Studio

## 1. Yêu cầu
- Visual Studio 2022 (bản Community miễn phí là đủ)
- Workload "ASP.NET and web development"
- .NET 8 SDK
- SQL Server LocalDB

## 2. Mở dự án
1. Giải nén file zip.
2. Mở file `QuanLyCuaHangDienThoai.sln` bằng Visual Studio.
3. Visual Studio tự restore NuGet (nếu không tự động, chuột phải Solution → Restore NuGet Packages).

## 3. Chạy dự án
Nhấn **F5**. Hệ thống sẽ tự tạo database, seed dữ liệu mẫu, và tạo sẵn 2 role (Admin, KhachHang)
cùng 1 tài khoản Admin mặc định:
- **Email:** admin@cuahang.com
- **Mật khẩu:** Admin@123

## ⚠️ QUAN TRỌNG: Nếu bạn đã có database cũ (chạy project từ trước)
Bản cập nhật này bổ sung hệ thống đăng nhập (Identity), thêm nhiều bảng mới trong database.
Nếu database `CuaHangDienThoaiDb` đã tồn tại từ bản cũ, bạn **bắt buộc phải xóa** để hệ thống
tạo lại đầy đủ:
1. View → SQL Server Object Explorer
2. `(localdb)\mssqllocaldb` → Databases → `CuaHangDienThoaiDb` → chuột phải → Delete
3. Chạy lại F5

## 4. Những gì đã thêm/nâng cấp trong bản này

### a) Đăng nhập / Đăng ký, phân quyền Admin - Khách hàng
- Khách vãng lai: xem sản phẩm, đặt hàng (COD) không cần đăng nhập.
- Đăng ký tài khoản mới → tự động vào vai trò "KhachHang".
- Chỉ tài khoản vai trò "Admin" mới thấy và truy cập được menu Sản phẩm / Danh mục / Đơn hàng.
- Đăng nhập tại nút "Đăng nhập" góc phải thanh menu.

### b) Giao diện Modal (không chuyển trang) cho quản trị
- Trang **Quản lý Sản phẩm** và **Quản lý Danh mục**: các thao tác Thêm / Sửa / Xem chi tiết / Xóa
  đều mở trong cửa sổ Modal ngay trên trang, dữ liệu được tải bằng AJAX — không load lại trang.
- Sau khi lưu thành công, bảng dữ liệu tự cập nhật lại mà không cần F5.

### c) Phân trang (Pagination)
- Trang chủ: 8 sản phẩm/trang.
- Trang Quản lý Sản phẩm: 8 sản phẩm/trang.

### d) Upload ảnh trực tiếp
- Khi Thêm/Sửa sản phẩm, bạn chọn file ảnh từ máy tính (nút "Choose File") thay vì gõ tên file
  thủ công. Ảnh được lưu tự động vào `wwwroot/images` với tên file ngẫu nhiên (tránh trùng tên).

### e) Giao diện mới
- Đổi từ theme Bootstrap mặc định sang giao diện hiện đại: font Poppins/Inter, thanh menu gradient
  tím-xanh, card bo góc, hiệu ứng hover, nút bấm gradient thương hiệu.

## 5. Cấu trúc chức năng
- **Trang chủ**: xem sản phẩm, tìm kiếm, lọc danh mục, phân trang, thêm giỏ hàng.
- **Giỏ hàng → Đặt hàng (COD)**: nhập thông tin giao hàng, tạo đơn, trừ tồn kho tự động.
- **Quản lý Đơn hàng** *(Admin)*: xem danh sách, chi tiết, cập nhật trạng thái đơn.
- **Quản lý Sản phẩm** *(Admin)*: CRUD dạng Modal + upload ảnh + phân trang.
- **Quản lý Danh mục** *(Admin)*: CRUD dạng Modal.
- **Đăng nhập / Đăng ký**: Identity, 2 vai trò Admin / KhachHang.

## 6. Gợi ý phát triển thêm
- Trang "Đơn hàng của tôi" cho khách đã đăng nhập xem lại lịch sử mua.
- Chuyển Quản lý Đơn hàng cũng sang dạng Modal.
- Thêm giới hạn định dạng/kích thước file khi upload ảnh.
- Tích hợp thanh toán online (VNPay, Momo).
