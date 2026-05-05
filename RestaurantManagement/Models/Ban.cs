using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Models
{
    public class Ban
    {
        public int MaBan { get; set; }
        
        [Required(ErrorMessage = "Tên bàn là bắt buộc")]
        [StringLength(50, MinimumLength = 1, ErrorMessage = "Tên bàn phải từ 1 đến 50 ký tự")]
        [RegularExpression(@"^[a-zA-Z0-9\s\-_]+$", ErrorMessage = "Tên bàn chỉ được chứa chữ cái, số, khoảng trắng, dấu gạch ngang và gạch dưới")]
        [SafeString(ErrorMessage = "Tên bàn không được chứa ký tự đặc biệt không an toàn")]
        public string TenBan { get; set; } = string.Empty;
        
        [AllowedStatus("Trống", "Đang dùng", "Đặt trước", "Bảo trì", ErrorMessage = "Trạng thái bàn không hợp lệ")]
        public string TrangThai { get; set; } = "Trống";
        
        // Navigation properties
        public virtual ICollection<DatBan> DatBans { get; set; } = new List<DatBan>();
        public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }
}