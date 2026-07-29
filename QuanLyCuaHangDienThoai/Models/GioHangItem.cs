namespace QuanLyCuaHangDienThoai.Models
{
    // Đại diện cho 1 dòng sản phẩm trong giỏ hàng (lưu tạm trong Session, không lưu DB)
    public class GioHangItem
    {
        public int SanPhamId { get; set; }
        public string TenSanPham { get; set; } = string.Empty;
        public decimal Gia { get; set; }
        public string? HinhAnh { get; set; }
        public int SoLuong { get; set; }

        public decimal ThanhTien => Gia * SoLuong;
    }
}
