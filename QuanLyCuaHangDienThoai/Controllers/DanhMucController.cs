using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangDienThoai.Data;
using QuanLyCuaHangDienThoai.Models;

namespace QuanLyCuaHangDienThoai.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DanhMucController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DanhMucController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.DanhMucs.ToListAsync());
        }

        public async Task<IActionResult> BangDuLieu()
        {
            return PartialView("_Table", await _context.DanhMucs.ToListAsync());
        }

        public IActionResult Create()
        {
            return PartialView("_Create", new DanhMuc());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TenDanhMuc,MoTa")] DanhMuc danhMuc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(danhMuc);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Thêm danh mục thành công!" });
            }
            return PartialView("_Create", danhMuc);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc == null) return NotFound();
            return PartialView("_Edit", danhMuc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DanhMucId,TenDanhMuc,MoTa")] DanhMuc danhMuc)
        {
            if (id != danhMuc.DanhMucId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(danhMuc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.DanhMucs.Any(e => e.DanhMucId == danhMuc.DanhMucId)) return NotFound();
                    throw;
                }
                return Json(new { success = true, message = "Cập nhật danh mục thành công!" });
            }
            return PartialView("_Edit", danhMuc);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var danhMuc = await _context.DanhMucs.FirstOrDefaultAsync(m => m.DanhMucId == id);
            if (danhMuc == null) return NotFound();
            return PartialView("_Delete", danhMuc);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var danhMuc = await _context.DanhMucs.FindAsync(id);
            if (danhMuc != null)
            {
                _context.DanhMucs.Remove(danhMuc);
                await _context.SaveChangesAsync();
            }
            return Json(new { success = true, message = "Đã xóa danh mục!" });
        }
    }
}
