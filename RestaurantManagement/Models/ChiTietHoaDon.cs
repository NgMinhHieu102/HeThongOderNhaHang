using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Models
{
    public class ChiTietHoaDon
    {
        public int MaCTHD { get; set; }
        
        [Required(ErrorMessage = "Mã hóa đơn là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Mã hóa đơn phải là số dương")]
        public int MaHoaDon { get; set; }
        
        [Required(ErrorMessage = "Mã món ăn là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Mã món ăn phải là số dương")]
        public int MaMon { get; set; }
        
        [Required(ErrorMessage = "Số lượng là bắt buộc")]
        [PositiveInteger(ErrorMessage = "Số lượng phải là số nguyên dương lớn hơn 0")]
        [BusinessQuantityRange(1, 999, ErrorMessage = "Số lượng phải từ 1 đến 999")]
        public int SoLuong { get; set; }
        
        [Required(ErrorMessage = "Đơn giá là bắt buộc")]
        [Column(TypeName = "decimal(18,2)")]
        [NonNegativeDecimal(ErrorMessage = "Đơn giá phải lớn hơn hoặc bằng 0")]
        [BusinessPriceRange(0, 999999999.99, ErrorMessage = "Đơn giá phải từ 0 đến 999,999,999 VNĐ")]
        public decimal DonGia { get; set; }
        
        // Navigation properties
        public virtual HoaDon? HoaDon { get; set; }
        public virtual MonAn? MonAn { get; set; }
    }
}