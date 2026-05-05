using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Models
{
    public class MonAn
    {
        public int MaMon { get; set; }
        
        [Required(ErrorMessage = "Tên món ăn là bắt buộc")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên món ăn phải từ 2 đến 100 ký tự")]
        [SafeString(ErrorMessage = "Tên món ăn không được chứa ký tự đặc biệt không an toàn")]
        public string TenMon { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Giá món ăn là bắt buộc")]
        [Column(TypeName = "decimal(18,2)")]
        [NonNegativeDecimal(ErrorMessage = "Giá món ăn phải lớn hơn hoặc bằng 0")]
        [BusinessPriceRange(1000, 999999999.99, ErrorMessage = "Giá món ăn phải từ 1,000 đến 999,999,999 VNĐ")]
        public decimal Gia { get; set; }
        
        [Required(ErrorMessage = "Danh mục là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Danh mục phải được chọn")]
        public int MaDanhMuc { get; set; }
        
        // Navigation properties
        public virtual DanhMuc? DanhMuc { get; set; }
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }
}