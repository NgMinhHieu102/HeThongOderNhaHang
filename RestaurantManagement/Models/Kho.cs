using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Models
{
    public class Kho
    {
        public int MaKho { get; set; }
        
        [Required(ErrorMessage = "Tên nguyên liệu là bắt buộc")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên nguyên liệu phải từ 2 đến 100 ký tự")]
        [SafeString(ErrorMessage = "Tên nguyên liệu không được chứa ký tự đặc biệt không an toàn")]
        public string TenNguyenLieu { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Số lượng là bắt buộc")]
        [BusinessQuantityRange(0, 99999, ErrorMessage = "Số lượng phải từ 0 đến 99,999")]
        public int SoLuong { get; set; }
        
        [Required(ErrorMessage = "Đơn vị tính là bắt buộc")]
        [StringLength(20, MinimumLength = 1, ErrorMessage = "Đơn vị tính phải từ 1 đến 20 ký tự")]
        [RegularExpression(@"^[a-zA-ZÀ-ỹ\s]+$", ErrorMessage = "Đơn vị tính chỉ được chứa chữ cái và khoảng trắng")]
        public string DonViTinh { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Giá nhập là bắt buộc")]
        [Column(TypeName = "decimal(18,2)")]
        [NonNegativeDecimal(ErrorMessage = "Giá nhập phải lớn hơn hoặc bằng 0")]
        [BusinessPriceRange(0, 999999999.99, ErrorMessage = "Giá nhập phải từ 0 đến 999,999,999 VNĐ")]
        public decimal GiaNhap { get; set; }
        
        [Required(ErrorMessage = "Ngày nhập là bắt buộc")]
        [NotFutureDate(ErrorMessage = "Ngày nhập không được là ngày trong tương lai")]
        public DateTime NgayNhap { get; set; }
        
        [Required(ErrorMessage = "Nhà cung cấp là bắt buộc")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên nhà cung cấp phải từ 2 đến 100 ký tự")]
        [SafeString(ErrorMessage = "Tên nhà cung cấp không được chứa ký tự đặc biệt không an toàn")]
        public string NhaCungCap { get; set; } = string.Empty;
        
        [AllowedStatus("Còn hàng", "Hết hàng", "Sắp hết", "Ngừng kinh doanh", ErrorMessage = "Trạng thái kho không hợp lệ")]
        public string TrangThai { get; set; } = "Còn hàng";
    }
}