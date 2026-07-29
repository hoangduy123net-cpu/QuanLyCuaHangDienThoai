using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangDienThoai.Data;
using QuanLyCuaHangDienThoai.Models;

namespace QuanLyCuaHangDienThoai.Controllers
{
    // Controller quản trị: thêm/sửa/xóa/xem sản phẩm - toàn bộ thao tác qua Modal (AJAX), chỉ Admin được truy cập
    [Authorize(Roles = "Admin")]
    public class SanPhamController : Controller
    {
        private const int SoLuongMoiTrang = 8;
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SanPhamController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: SanPham (trang chính, chứa khung modal)
        public async Task<IActionResult> Index(int trang = 1)
        {
            return View(await LayViewModelTrang(trang));
        }

        // GET: SanPham/BangDuLieu -> trả về PartialView bảng danh sách (dùng để AJAX refresh sau khi thêm/sửa/xóa)
        public async Task<IActionResult> BangDuLieu(int trang = 1)
        {
            return PartialView("_Table", await LayViewModelTrang(trang));
        }

        private async Task<SanPhamPagedViewModel> LayViewModelTrang(int trang)
        {
            if (trang < 1) trang = 1;
            var query = _context.SanPhams.Include(sp => sp.DanhMuc).OrderByDescending(sp => sp.SanPhamId);

            var tongSo = await query.CountAsync();
            var tongTrang = (int)Math.Ceiling(tongSo / (double)SoLuongMoiTrang);
            var danhSach = await query.Skip((trang - 1) * SoLuongMoiTrang).Take(SoLuongMoiTrang).ToListAsync();

            return new SanPhamPagedViewModel
            {
                DanhSach = danhSach,
                TrangHienTai = trang,
                TongSoTrang = Math.Max(tongTrang, 1)
            };
        }

        // GET: SanPham/Create -> trả về PartialView chứa form (hiển thị trong Modal)
        public IActionResult Create()
        {
            ViewData["DanhMucId"] = new SelectList(_context.DanhMucs, "DanhMucId", "TenDanhMuc");
            return PartialView("_Create", new SanPham());
        }

        // POST: SanPham/Create -> nhận cả file ảnh upload trực tiếp
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("TenSanPham,HangSanXuat,Gia,SoLuongTon,MoTa,DanhMucId")] SanPham sanPham,
            IFormFile? HinhAnhFile)
        {
            if (ModelState.IsValid)
            {
                if (HinhAnhFile != null && HinhAnhFile.Length > 0)
                {
                    sanPham.HinhAnh = await LuuFileAnh(HinhAnhFile);
                }

                _context.Add(sanPham);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Thêm sản phẩm thành công!" });
            }

            ViewData["DanhMucId"] = new SelectList(_context.DanhMucs, "DanhMucId", "TenDanhMuc", sanPham.DanhMucId);
            return PartialView("_Create", sanPham);
        }

        // GET: SanPham/Edit/5 -> trả về PartialView chứa form Sửa
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham == null) return NotFound();

            ViewData["DanhMucId"] = new SelectList(_context.DanhMucs, "DanhMucId", "TenDanhMuc", sanPham.DanhMucId);
            return PartialView("_Edit", sanPham);
        }

        // POST: SanPham/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("SanPhamId,TenSanPham,HangSanXuat,Gia,SoLuongTon,MoTa,HinhAnh,DanhMucId")] SanPham sanPham,
            IFormFile? HinhAnhFile)
        {
            if (id != sanPham.SanPhamId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    if (HinhAnhFile != null && HinhAnhFile.Length > 0)
                    {
                        sanPham.HinhAnh = await LuuFileAnh(HinhAnhFile);
                    }

                    _context.Update(sanPham);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SanPhamExists(sanPham.SanPhamId)) return NotFound();
                    throw;
                }
                return Json(new { success = true, message = "Cập nhật sản phẩm thành công!" });
            }

            ViewData["DanhMucId"] = new SelectList(_context.DanhMucs, "DanhMucId", "TenDanhMuc", sanPham.DanhMucId);
            return PartialView("_Edit", sanPham);
        }

        // GET: SanPham/Details/5 -> PartialView chi tiết (hiển thị trong Modal)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.Include(sp => sp.DanhMuc)
                .FirstOrDefaultAsync(m => m.SanPhamId == id);
            if (sanPham == null) return NotFound();

            return PartialView("_Details", sanPham);
        }

        // GET: SanPham/Delete/5 -> PartialView xác nhận xóa (hiển thị trong Modal)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var sanPham = await _context.SanPhams.Include(sp => sp.DanhMuc)
                .FirstOrDefaultAsync(m => m.SanPhamId == id);
            if (sanPham == null) return NotFound();

            return PartialView("_Delete", sanPham);
        }

        // POST: SanPham/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sanPham = await _context.SanPhams.FindAsync(id);
            if (sanPham != null)
            {
                _context.SanPhams.Remove(sanPham);
                await _context.SaveChangesAsync();
            }
            return Json(new { success = true, message = "Đã xóa sản phẩm!" });
        }

        private async Task<string> LuuFileAnh(IFormFile file)
        {
            var thuMucAnh = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(thuMucAnh)) Directory.CreateDirectory(thuMucAnh);

            var tenFile = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var duongDan = Path.Combine(thuMucAnh, tenFile);

            using (var stream = new FileStream(duongDan, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return tenFile;
        }

        private bool SanPhamExists(int id)
        {
            return _context.SanPhams.Any(e => e.SanPhamId == id);
        }
    }
}
