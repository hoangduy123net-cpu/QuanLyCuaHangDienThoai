using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangDienThoai.Models
{
    // Chi tiết từng dòng sản phẩm trong 1 đơn hàng (lưu lại giá tại thời điểm đặt hàng)
    public class ChiTietDonHang
    {
        public int ChiTietDonHangId { get; set; }

        public int DonHangId { get; set; }
        public DonHang? DonHang { get; set; }

        public int SanPhamId { get; set; }
        public SanPham? SanPham { get; set; }

        [StringLength(150)]
        public string TenSanPham { get; set; } = string.Empty; // lưu lại tên tại thời điểm mua, phòng khi sản phẩm bị đổi tên/xóa sau này

        [Column(TypeName = "decimal(18,0)")]
        public decimal DonGia { get; set; } // giá tại thời điểm mua

        public int SoLuong { get; set; }

        [NotMapped]
        public decimal ThanhTien => DonGia * SoLuong;
    }
}
