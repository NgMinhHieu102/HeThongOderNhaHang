using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Models
{
    public class HoaDon
    {
        public int MaHoaDon { get; set; }
        
        [Required(ErrorMessage = "Ngày lập hóa đơn là bắt buộc")]
        [NotFutureDate(ErrorMessage = "Ngày lập hóa đơn không được là ngày trong tương lai")]
        public DateTime NgayLap { get; set; }
        
        [AllowedStatus("Chưa thanh toán", "Đã thanh toán", "Đã hủy", ErrorMessage = "Trạng thái hóa đơn không hợp lệ")]
        public string TrangThai { get; set; } = "Chưa thanh toán";
        
        [Range(1, int.MaxValue, ErrorMessage = "Mã bàn phải là số dương")]
        public int? MaBan { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Mã khách hàng phải là số dương")]
        public int? MaKhachHang { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Mã nhân viên phải là số dương")]
        public int? MaNV { get; set; }
        
        // Navigation properties
        public virtual Ban? Ban { get; set; }
        public virtual KhachHang? KhachHang { get; set; }
        public virtual NhanVien? NhanVien { get; set; }
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }
}