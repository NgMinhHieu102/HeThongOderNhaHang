using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Models
{
    public class DatBan
    {
        public int MaDatBan { get; set; }
        
        [Required(ErrorMessage = "Mã khách hàng là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Mã khách hàng phải là số dương")]
        public int MaKhachHang { get; set; }
        
        [Required(ErrorMessage = "Mã bàn là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Mã bàn phải là số dương")]
        public int MaBan { get; set; }
        
        [Required(ErrorMessage = "Ngày đặt là bắt buộc")]
        [FutureDate(ErrorMessage = "Ngày đặt phải từ hôm nay trở đi")]
        public DateTime NgayDat { get; set; }
        
        [Required(ErrorMessage = "Thời gian đặt là bắt buộc")]
        [BusinessHours(ErrorMessage = "Thời gian đặt phải trong giờ hoạt động (10:00 - 22:00)")]
        public DateTime ThoiGianDat { get; set; }
        
        [Required(ErrorMessage = "Số người là bắt buộc")]
        [PositiveInteger(ErrorMessage = "Số người phải là số nguyên dương")]
        [TableCapacity(1, 20, ErrorMessage = "Số người phải từ 1 đến 20")]
        public int SoNguoi { get; set; }
        
        [AllowedStatus("Chờ", "Đã đặt", "Đã hủy", "Hoàn thành", ErrorMessage = "Trạng thái đặt bàn không hợp lệ")]
        public string TrangThai { get; set; } = "Chờ";
        
        [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự")]
        [SafeString(ErrorMessage = "Ghi chú không được chứa ký tự đặc biệt không an toàn")]
        public string? GhiChu { get; set; }
        
        [Required(ErrorMessage = "Ngày tạo là bắt buộc")]
        [NotFutureDate(ErrorMessage = "Ngày tạo không được là ngày trong tương lai")]
        public DateTime NgayTao { get; set; } = DateTime.Now;
        
        // Navigation properties
        public virtual KhachHang? KhachHang { get; set; }
        public virtual Ban? Ban { get; set; }
    }
}