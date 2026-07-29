using Microsoft.AspNetCore.Identity;
using QuanLyCuaHangDienThoai.Models;

namespace QuanLyCuaHangDienThoai.Data
{
    public static class DbInitializer
    {
        public const string VaiTroAdmin = "Admin";
        public const string VaiTroKhachHang = "KhachHang";

        public static void Initialize(ApplicationDbContext context)
        {
            // Tạo database nếu chưa có (áp dụng migration nếu có, ngược lại tạo mới theo model)
            context.Database.EnsureCreated();

            if (context.DanhMucs.Any())
            {
                return; // Dữ liệu đã có, không seed lại
            }

            var iphone = new DanhMuc { TenDanhMuc = "iPhone", MoTa = "Điện thoại Apple" };
            var samsung = new DanhMuc { TenDanhMuc = "Samsung", MoTa = "Điện thoại Samsung Galaxy" };
            var xiaomi = new DanhMuc { TenDanhMuc = "Xiaomi", MoTa = "Điện thoại Xiaomi Redmi/Poco" };
            var oppo = new DanhMuc { TenDanhMuc = "Oppo", MoTa = "Điện thoại Oppo" };

            context.DanhMucs.AddRange(iphone, samsung, xiaomi, oppo);
            context.SaveChanges();

            context.SanPhams.AddRange(
                new SanPham
                {
                    TenSanPham = "iPhone 15 Pro Max",
                    HangSanXuat = "Apple",
                    Gia = 29990000,
                    SoLuongTon = 15,
                    MoTa = "Chip A17 Pro, màn hình 6.7 inch, camera 48MP",
                    HinhAnh = "iphone15promax.jpg",
                    DanhMucId = iphone.DanhMucId
                },
                new SanPham
                {
                    TenSanPham = "iPhone 14",
                    HangSanXuat = "Apple",
                    Gia = 17990000,
                    SoLuongTon = 20,
                    MoTa = "Chip A15 Bionic, màn hình 6.1 inch",
                    HinhAnh = "iphone14.jpg",
                    DanhMucId = iphone.DanhMucId
                },
                new SanPham
                {
                    TenSanPham = "Samsung Galaxy S24 Ultra",
                    HangSanXuat = "Samsung",
                    Gia = 27990000,
                    SoLuongTon = 12,
                    MoTa = "Snapdragon 8 Gen 3, bút S Pen, camera 200MP",
                    HinhAnh = "s24ultra.jpg",
                    DanhMucId = samsung.DanhMucId
                },
                new SanPham
                {
                    TenSanPham = "Samsung Galaxy A55",
                    HangSanXuat = "Samsung",
                    Gia = 9990000,
                    SoLuongTon = 30,
                    MoTa = "Màn hình Super AMOLED 6.6 inch, pin 5000mAh",
                    HinhAnh = "a55.jpg",
                    DanhMucId = samsung.DanhMucId
                },
                new SanPham
                {
                    TenSanPham = "Xiaomi Redmi Note 13 Pro",
                    HangSanXuat = "Xiaomi",
                    Gia = 6490000,
                    SoLuongTon = 25,
                    MoTa = "Camera 200MP, sạc nhanh 67W",
                    HinhAnh = "redminote13.jpg",
                    DanhMucId = xiaomi.DanhMucId
                },
                new SanPham
                {
                    TenSanPham = "Oppo Reno 11",
                    HangSanXuat = "Oppo",
                    Gia = 8990000,
                    SoLuongTon = 18,
                    MoTa = "Thiết kế mỏng nhẹ, camera chân dung AI",
                    HinhAnh = "reno11.jpg",
                    DanhMucId = oppo.DanhMucId
                }
            );

            context.SaveChanges();
        }

        // Tạo 2 role (Admin, KhachHang) và 1 tài khoản Admin mặc định nếu chưa có
        public static async Task SeedRolesAndAdminAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            foreach (var role in new[] { VaiTroAdmin, VaiTroKhachHang })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            const string adminEmail = "admin@cuahang.com";
            const string adminPassword = "Admin@123";

            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, VaiTroAdmin);
                }
            }
        }
    }
}
