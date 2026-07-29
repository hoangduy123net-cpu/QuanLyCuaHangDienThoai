using System.ComponentModel.DataAnnotations;

namespace QuanLyCuaHangDienThoai.Helpers
{
    public static class EnumExtensions
    {
        // Lấy tên hiển thị (Display Name) của 1 giá trị enum, ví dụ TrangThaiDonHang.ChoXuLy -> "Chờ xử lý"
        public static string GetDisplayName(this Enum value)
        {
            var field = value.GetType().GetField(value.ToString());
            if (field == null) return value.ToString();

            var attribute = field.GetCustomAttributes(typeof(DisplayAttribute), false)
                .Cast<DisplayAttribute>()
                .FirstOrDefault();

            return attribute?.Name ?? value.ToString();
        }
    }
}
