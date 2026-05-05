using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Models
{
    public class NhanVien
    {
        public int MaNV { get; set; }
        
        [Required(ErrorMessage = "Tên nhân viên là bắt buộc")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên nhân viên phải từ 2 đến 100 ký tự")]
        [NameFormat(ErrorMessage = "Tên nhân viên chỉ được chứa chữ cái và khoảng trắng")]
        public string TenNV { get; set; } = string.Empty;
        
        [StringLength(50, ErrorMessage = "Vai trò không được vượt quá 50 ký tự")]
        [AllowedStatus("Quản lý", "Nhân viên", "Thực tập", ErrorMessage = "Vai trò nhân viên không hợp lệ")]
        public string VaiTro { get; set; } = string.Empty;
        
        [Range(1, int.MaxValue, ErrorMessage = "ID tài khoản phải là số dương")]
        public int? TaiKhoanId { get; set; }
        
        // Navigation properties
        public virtual TaiKhoan? TaiKhoan { get; set; }
        public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();
    }
}