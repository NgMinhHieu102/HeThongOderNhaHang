using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Models
{
    public class DanhMuc
    {
        public int MaDanhMuc { get; set; }
        
        [Required(ErrorMessage = "Tên danh mục là bắt buộc")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên danh mục phải từ 2 đến 100 ký tự")]
        [RegularExpression(@"^[a-zA-ZÀ-ỹ0-9\s\-_]+$", ErrorMessage = "Tên danh mục chỉ được chứa chữ cái, số, khoảng trắng, dấu gạch ngang và gạch dưới")]
        [SafeString(ErrorMessage = "Tên danh mục không được chứa ký tự đặc biệt không an toàn")]
        public string TenDanhMuc { get; set; } = string.Empty;
        
        // Navigation properties
        public virtual ICollection<MonAn> MonAns { get; set; } = new List<MonAn>();
    }
}