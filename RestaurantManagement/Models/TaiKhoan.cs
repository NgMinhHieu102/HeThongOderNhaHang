using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Models
{
    public class TaiKhoan
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Tên đăng nhập là bắt buộc")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Tên đăng nhập phải từ 3 đến 50 ký tự")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "Tên đăng nhập chỉ được chứa chữ cái, số và dấu gạch dưới")]
        [SafeString(ErrorMessage = "Tên đăng nhập không được chứa ký tự đặc biệt không an toàn")]
        public string Username { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [StringLength(255, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 đến 255 ký tự")]
        public string Password { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Vai trò là bắt buộc")]
        [AllowedRole(ErrorMessage = "Vai trò không hợp lệ")]
        public string Role { get; set; } = string.Empty;
        
        [AllowedStatus("Hoạt động", "Tạm khóa", "Đã xóa", ErrorMessage = "Trạng thái tài khoản không hợp lệ")]
        public string TrangThai { get; set; } = "Hoạt động";
        
        // Navigation property
        public virtual NhanVien? NhanVien { get; set; }
    }
}