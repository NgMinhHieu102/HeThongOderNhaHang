using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Models
{
    public class KhachHang
    {
        public int MaKhachHang { get; set; }
        
        [Required(ErrorMessage = "Tên khách hàng là bắt buộc")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên khách hàng phải từ 2 đến 100 ký tự")]
        [NameFormat(ErrorMessage = "Tên khách hàng chỉ được chứa chữ cái và khoảng trắng")]
        public string TenKhachHang { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [VietnamesePhone(ErrorMessage = "Số điện thoại không đúng định dạng Việt Nam")]
        public string SoDienThoai { get; set; } = string.Empty;
        
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự")]
        [SafeString(ErrorMessage = "Địa chỉ không được chứa ký tự đặc biệt không an toàn")]
        public string? DiaChi { get; set; }
        
        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string? Email { get; set; }
        
        [Required(ErrorMessage = "Ngày tạo là bắt buộc")]
        [NotFutureDate(ErrorMessage = "Ngày tạo không được là ngày trong tương lai")]
        public DateTime NgayTao { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual ICollection<DatBan> DatBans { get; set; } = new List<DatBan>();
        public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }
}