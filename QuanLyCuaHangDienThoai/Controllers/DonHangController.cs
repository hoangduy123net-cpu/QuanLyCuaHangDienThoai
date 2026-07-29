using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangDienThoai.Data;
using QuanLyCuaHangDienThoai.Models;

namespace QuanLyCuaHangDienThoai.Controllers
{
    // Mặc định yêu cầu quyền Admin (vì đây là trang quản lý đơn hàng), trừ các action đặt hàng của khách
    [Authorize(Roles = "Admin")]
    public class DonHangController : Controller
    {
        private const string GioHangSessionKey = "GioHang";
        private readonly ApplicationDbContext _context;

        public DonHangController(ApplicationDbContext context)
        {
            _context = context;
        }

        private List<GioHangItem> LayGioHang()
        {
            var json = HttpContext.Session.GetString(GioHangSessionKey);
            if (string.IsNullOrEmpty(json)) return new List<GioHangItem>();
            return JsonSerializer.Deserialize<List<GioHangItem>>(json) ?? new List<GioHangItem>();
        }

        // GET: DonHang/DatHang -> hiển thị form nhập thông tin giao hàng (khách nào cũng đặt được, không cần đăng nhập)
        [AllowAnonymous]
        public IActionResult DatHang()
        {
            var gioHang = LayGioHang();
            if (!gioHang.Any())
            {
                TempData["ThongBao"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index", "GioHang");
            }

            ViewBag.GioHang = gioHang;
            ViewBag.TongTien = gioHang.Sum(x => x.ThanhTien);
            return View(new DonHang());
        }

        // POST: DonHang/DatHang -> xử lý tạo đơn hàng
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatHang(DonHang donHang)
        {
            var gioHang = LayGioHang();
            if (!gioHang.Any())
            {
                TempData["ThongBao"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index", "GioHang");
            }

            // Loại bỏ các field không cần validate ở bước này
            ModelState.Remove(nameof(DonHang.NgayDat));
            ModelState.Remove(nameof(DonHang.TongTien));
            ModelState.Remove(nameof(DonHang.TrangThai));

            if (!ModelState.IsValid)
            {
                ViewBag.GioHang = gioHang;
                ViewBag.TongTien = gioHang.Sum(x => x.ThanhTien);
                return View(donHang);
            }

            // Kiểm tra tồn kho trước khi đặt
            foreach (var item in gioHang)
            {
                var sp = await _context.SanPhams.FindAsync(item.SanPhamId);
                if (sp == null || sp.SoLuongTon < item.SoLuong)
                {
                    ModelState.AddModelError(string.Empty,
                        $"Sản phẩm \"{item.TenSanPham}\" không đủ số lượng tồn kho.");
                    ViewBag.GioHang = gioHang;
                    ViewBag.TongTien = gioHang.Sum(x => x.ThanhTien);
                    return View(donHang);
                }
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                donHang.NgayDat = DateTime.Now;
                donHang.TrangThai = TrangThaiDonHang.ChoXuLy;
                donHang.TongTien = gioHang.Sum(x => x.ThanhTien);
                donHang.ChiTietDonHangs = new List<ChiTietDonHang>();

                foreach (var item in gioHang)
                {
                    donHang.ChiTietDonHangs.Add(new ChiTietDonHang
                    {
                        SanPhamId = item.SanPhamId,
                        TenSanPham = item.TenSanPham,
                        DonGia = item.Gia,
                        SoLuong = item.SoLuong
                    });

                    // Trừ tồn kho
                    var sp = await _context.SanPhams.FindAsync(item.SanPhamId);
                    if (sp != null)
                    {
                        sp.SoLuongTon -= item.SoLuong;
                        _context.Update(sp);
                    }
                }

                _context.DonHangs.Add(donHang);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // Xóa giỏ hàng sau khi đặt thành công
                HttpContext.Session.Remove(GioHangSessionKey);

                return RedirectToAction(nameof(DatHangThanhCong), new { id = donHang.DonHangId });
            }
            catch
            {
                await transaction.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Có lỗi xảy ra khi đặt hàng, vui lòng thử lại.");
                ViewBag.GioHang = gioHang;
                ViewBag.TongTien = gioHang.Sum(x => x.ThanhTien);
                return View(donHang);
            }
        }

        // GET: DonHang/DatHangThanhCong/5
        [AllowAnonymous]
        public async Task<IActionResult> DatHangThanhCong(int id)
        {
            var donHang = await _context.DonHangs
                .Include(dh => dh.ChiTietDonHangs)
                .FirstOrDefaultAsync(dh => dh.DonHangId == id);

            if (donHang == null) return NotFound();

            return View(donHang);
        }

        // GET: DonHang -> danh sách đơn hàng (dùng cho trang quản trị)
        public async Task<IActionResult> Index()
        {
            return View(await LayDanhSach());
        }

        // GET: DonHang/BangDuLieu -> PartialView bảng danh sách (dùng để AJAX refresh sau khi cập nhật trạng thái)
        public async Task<IActionResult> BangDuLieu()
        {
            return PartialView("_Table", await LayDanhSach());
        }

        private async Task<List<DonHang>> LayDanhSach()
        {
            return await _context.DonHangs.OrderByDescending(dh => dh.NgayDat).ToListAsync();
        }

        // GET: DonHang/Details/5 -> PartialView chi tiết (hiển thị trong Modal)
        public async Task<IActionResult> Details(int id)
        {
            var donHang = await _context.DonHangs
                .Include(dh => dh.ChiTietDonHangs)
                .FirstOrDefaultAsync(dh => dh.DonHangId == id);

            if (donHang == null) return NotFound();

            return PartialView("_Details", donHang);
        }

        // POST: DonHang/CapNhatTrangThai (AJAX, trả về JSON)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CapNhatTrangThai(int id, TrangThaiDonHang trangThai)
        {
            var donHang = await _context.DonHangs.FindAsync(id);
            if (donHang == null) return NotFound();

            donHang.TrangThai = trangThai;
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Đã cập nhật trạng thái đơn hàng!" });
        }
    }
}
