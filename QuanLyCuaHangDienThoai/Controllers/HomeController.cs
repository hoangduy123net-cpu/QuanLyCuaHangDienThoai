using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangDienThoai.Data;

namespace QuanLyCuaHangDienThoai.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        private const int SoLuongMoiTrang = 8;

        // Trang chủ: hiển thị danh sách sản phẩm, có thể lọc theo danh mục, tìm kiếm theo tên, và phân trang
        public async Task<IActionResult> Index(int? danhMucId, string? tuKhoa, int trang = 1)
        {
            if (trang < 1) trang = 1;

            var query = _context.SanPhams.Include(sp => sp.DanhMuc).AsQueryable();

            if (danhMucId.HasValue)
            {
                query = query.Where(sp => sp.DanhMucId == danhMucId.Value);
            }

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                query = query.Where(sp => sp.TenSanPham.Contains(tuKhoa));
            }

            query = query.OrderByDescending(sp => sp.SanPhamId);

            var tongSo = await query.CountAsync();
            var tongTrang = Math.Max((int)Math.Ceiling(tongSo / (double)SoLuongMoiTrang), 1);

            ViewBag.DanhMucs = await _context.DanhMucs.ToListAsync();
            ViewBag.DanhMucId = danhMucId;
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.TrangHienTai = trang;
            ViewBag.TongSoTrang = tongTrang;

            var sanPhams = await query.Skip((trang - 1) * SoLuongMoiTrang).Take(SoLuongMoiTrang).ToListAsync();
            return View(sanPhams);
        }

        // Trang chi tiết sản phẩm cho khách xem
        public async Task<IActionResult> ChiTiet(int id)
        {
            var sanPham = await _context.SanPhams.Include(sp => sp.DanhMuc)
                .FirstOrDefaultAsync(sp => sp.SanPhamId == id);

            if (sanPham == null) return NotFound();

            return View(sanPham);
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
