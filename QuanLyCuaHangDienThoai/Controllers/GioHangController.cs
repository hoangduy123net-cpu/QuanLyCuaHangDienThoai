using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using QuanLyCuaHangDienThoai.Data;
using QuanLyCuaHangDienThoai.Models;

namespace QuanLyCuaHangDienThoai.Controllers
{
    public class GioHangController : Controller
    {
        private const string GioHangSessionKey = "GioHang";
        private readonly ApplicationDbContext _context;

        public GioHangController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Lấy giỏ hàng hiện tại từ Session
        private List<GioHangItem> LayGioHang()
        {
            var json = HttpContext.Session.GetString(GioHangSessionKey);
            if (string.IsNullOrEmpty(json))
            {
                return new List<GioHangItem>();
            }
            return JsonSerializer.Deserialize<List<GioHangItem>>(json) ?? new List<GioHangItem>();
        }

        // Lưu giỏ hàng vào Session
        private void LuuGioHang(List<GioHangItem> gioHang)
        {
            var json = JsonSerializer.Serialize(gioHang);
            HttpContext.Session.SetString(GioHangSessionKey, json);
        }

        // GET: GioHang
        public IActionResult Index()
        {
            var gioHang = LayGioHang();
            return View(gioHang);
        }

        // POST: GioHang/ThemVaoGio/5
        [HttpPost]
        public async Task<IActionResult> ThemVaoGio(int id, int soLuong = 1)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            var gioHang = LayGioHang();
            var item = gioHang.FirstOrDefault(x => x.SanPhamId == id);

            if (item != null)
            {
                item.SoLuong += soLuong;
            }
            else
            {
                gioHang.Add(new GioHangItem
                {
                    SanPhamId = sanPham.SanPhamId,
                    TenSanPham = sanPham.TenSanPham,
                    Gia = sanPham.Gia,
                    HinhAnh = sanPham.HinhAnh,
                    SoLuong = soLuong
                });
            }

            LuuGioHang(gioHang);
            TempData["ThongBao"] = $"Đã thêm \"{sanPham.TenSanPham}\" vào giỏ hàng!";
            return RedirectToAction("Index", "Home");
        }

        // POST: GioHang/CapNhat
        [HttpPost]
        public IActionResult CapNhat(int id, int soLuong)
        {
            var gioHang = LayGioHang();
            var item = gioHang.FirstOrDefault(x => x.SanPhamId == id);
            if (item != null)
            {
                if (soLuong <= 0)
                {
                    gioHang.Remove(item);
                }
                else
                {
                    item.SoLuong = soLuong;
                }
                LuuGioHang(gioHang);
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: GioHang/Xoa/5
        [HttpPost]
        public IActionResult Xoa(int id)
        {
            var gioHang = LayGioHang();
            var item = gioHang.FirstOrDefault(x => x.SanPhamId == id);
            if (item != null)
            {
                gioHang.Remove(item);
                LuuGioHang(gioHang);
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: GioHang/XoaHet
        [HttpPost]
        public IActionResult XoaHet()
        {
            HttpContext.Session.Remove(GioHangSessionKey);
            return RedirectToAction(nameof(Index));
        }
    }
}
