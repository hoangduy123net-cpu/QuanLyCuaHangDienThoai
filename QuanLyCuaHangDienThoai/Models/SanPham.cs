using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangDienThoai.Models
{
    // Sản phẩm điện thoại
    public class SanPham
    {
        public int SanPhamId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [StringLength(150)]
        [Display(Name = "Tên sản phẩm")]
        public string TenSanPham { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Hãng sản xuất")]
        [StringLength(100)]
        public string HangSanXuat { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,0)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giá bán (VNĐ)")]
        public decimal Gia { get; set; }

        [Range(0, int.MaxValue)]
        [Display(Name = "Số lượng tồn kho")]
        public int SoLuongTon { get; set; }

        [StringLength(2000)]
        [Display(Name = "Mô tả / Cấu hình")]
        public string? MoTa { get; set; }

        [Display(Name = "Hình ảnh")]
        [StringLength(300)]
        public string? HinhAnh { get; set; } // Đường dẫn/tên file ảnh trong wwwroot/images

        [Display(Name = "Danh mục")]
        public int DanhMucId { get; set; }
        public DanhMuc? DanhMuc { get; set; }
    }
}
