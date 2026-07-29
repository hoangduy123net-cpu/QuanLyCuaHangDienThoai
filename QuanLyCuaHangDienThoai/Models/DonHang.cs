using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangDienThoai.Models
{
    public enum TrangThaiDonHang
    {
        [Display(Name = "Chờ xử lý")]
        ChoXuLy = 0,
        [Display(Name = "Đang giao")]
        DangGiao = 1,
        [Display(Name = "Hoàn thành")]
        HoanThanh = 2,
        [Display(Name = "Đã hủy")]
        DaHuy = 3
    }

    // Đơn hàng của khách
    public class DonHang
    {
        public int DonHangId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        [Display(Name = "Họ và tên")]
        public string HoTenNguoiNhan { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(20)]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        [StringLength(300)]
        [Display(Name = "Địa chỉ giao hàng")]
        public string DiaChiGiao { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        [Display(Name = "Ngày đặt hàng")]
        public DateTime NgayDat { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,0)")]
        [Display(Name = "Tổng tiền")]
        public decimal TongTien { get; set; }

        [Display(Name = "Trạng thái")]
        public TrangThaiDonHang TrangThai { get; set; } = TrangThaiDonHang.ChoXuLy;

        public ICollection<ChiTietDonHang>? ChiTietDonHangs { get; set; }
    }
}
