using System.ComponentModel.DataAnnotations;

namespace QuanLyCuaHangDienThoai.Models
{
    // Danh mục sản phẩm, ví dụ: iPhone, Samsung, Xiaomi, Oppo...
    public class DanhMuc
    {
        public int DanhMucId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [StringLength(100)]
        [Display(Name = "Tên danh mục")]
        public string TenDanhMuc { get; set; } = string.Empty;

        [StringLength(250)]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        // Quan hệ 1-nhiều: 1 danh mục có nhiều sản phẩm
        public ICollection<SanPham>? SanPhams { get; set; }
    }
}
