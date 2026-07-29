namespace QuanLyCuaHangDienThoai.Models
{
    public class SanPhamPagedViewModel
    {
        public List<SanPham> DanhSach { get; set; } = new();
        public int TrangHienTai { get; set; } = 1;
        public int TongSoTrang { get; set; } = 1;
    }
}
