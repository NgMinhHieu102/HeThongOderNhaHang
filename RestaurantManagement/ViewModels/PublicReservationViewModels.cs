using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.ViewModels
{
    /// <summary>
    /// ViewModel for public reservation form submission
    /// Requirements: 3.1, 3.3, 4.1, 9.1, 9.2, 9.4
    /// </summary>
    public class PublicReservationViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
        [StringLength(100, ErrorMessage = "Tên không được vượt quá 100 ký tự")]
        [RegularExpression(@"^[a-zA-ZÀ-ỹ\s]+$", ErrorMessage = "Tên chỉ được chứa chữ cái và khoảng trắng")]
        [Display(Name = "Họ và tên")]
        public string TenKhachHang { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [VietnamesePhoneNumber]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn ngày đặt bàn")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày đặt bàn")]
        public DateTime NgayDat { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Vui lòng chọn giờ đặt bàn")]
        [DataType(DataType.Time)]
        [Display(Name = "Giờ đặt bàn")]
        public TimeSpan ThoiGianDat { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số người")]
        [Range(1, 20, ErrorMessage = "Số người phải từ 1 đến 20")]
        [Display(Name = "Số người")]
        public int SoNguoi { get; set; } = 1;

        [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự")]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        // Order items for pre-ordering
        public List<ReservationOrderItemViewModel> OrderItems { get; set; } = new List<ReservationOrderItemViewModel>();
    }

    /// <summary>
    /// ViewModel for order items in reservation
    /// </summary>
    public class ReservationOrderItemViewModel
    {
        public int MaMon { get; set; }
        public string TenMon { get; set; } = string.Empty;
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien => Gia * SoLuong;
    }

    /// <summary>
    /// ViewModel for displaying public menu with categories
    /// Requirements: 1.1, 1.2, 1.4
    /// </summary>
    public class PublicMenuDisplayViewModel
    {
        public List<PublicMenuCategoryViewModel> Categories { get; set; } = new List<PublicMenuCategoryViewModel>();
    }

    /// <summary>
    /// ViewModel for menu category with items
    /// Requirements: 1.1, 1.2, 1.4
    /// </summary>
    public class PublicMenuCategoryViewModel
    {
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public List<PublicMenuItemViewModel> MenuItems { get; set; } = new List<PublicMenuItemViewModel>();
    }

    /// <summary>
    /// ViewModel for individual menu item in public display
    /// Requirements: 1.1, 1.2, 1.4
    /// </summary>
    public class PublicMenuItemViewModel
    {
        public int MaMon { get; set; }
        public string TenMon { get; set; } = string.Empty;
        public string FormattedPrice { get; set; } = string.Empty;
    }

    /// <summary>
    /// ViewModel for reservation confirmation display
    /// Requirements: 8.2, 8.3, 8.4, 8.5
    /// </summary>
    public class ReservationConfirmationViewModel
    {
        public int MaDatBan { get; set; }
        public string TenKhachHang { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public DateTime NgayDat { get; set; }
        public TimeSpan ThoiGianDat { get; set; }
        public int SoNguoi { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public string? GhiChu { get; set; }
        public int? MaHoaDon { get; set; }
        public List<ReservationOrderItemViewModel> OrderItems { get; set; } = new List<ReservationOrderItemViewModel>();
        public decimal TongTien => OrderItems.Sum(item => item.ThanhTien);
        public bool HasOrder => OrderItems.Any();
    }
}
