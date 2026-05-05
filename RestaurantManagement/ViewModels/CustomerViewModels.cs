using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.ViewModels
{
    public class CreateCustomerViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên khách hàng")]
        [StringLength(100, ErrorMessage = "Tên khách hàng không được vượt quá 100 ký tự")]
        [Display(Name = "Tên khách hàng")]
        public string TenKhachHang { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự")]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự")]
        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự")]
        [Display(Name = "Email")]
        public string? Email { get; set; }
    }

    public class UpdateCustomerViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên khách hàng")]
        [StringLength(100, ErrorMessage = "Tên khách hàng không được vượt quá 100 ký tự")]
        [Display(Name = "Tên khách hàng")]
        public string TenKhachHang { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự")]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự")]
        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự")]
        [Display(Name = "Email")]
        public string? Email { get; set; }
    }

    public class CustomerListViewModel
    {
        public int MaKhachHang { get; set; }
        public string TenKhachHang { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string? DiaChi { get; set; }
        public string? Email { get; set; }
        public int TotalReservations { get; set; }
        public int ActiveReservations { get; set; }
        public DateTime? LastReservation { get; set; }
        public bool CanDelete { get; set; }
    }

    public class CustomerDetailsViewModel
    {
        public int MaKhachHang { get; set; }
        public string TenKhachHang { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string? DiaChi { get; set; }
        public string? Email { get; set; }
        public int TotalReservations { get; set; }
        public int ActiveReservations { get; set; }
        public int CompletedReservations { get; set; }
        public int CancelledReservations { get; set; }
        public DateTime? LastReservation { get; set; }
        public DateTime NgayTao { get; set; }
        public List<ReservationSummaryViewModel> RecentReservations { get; set; } = new List<ReservationSummaryViewModel>();
    }

    public class CustomerStatsViewModel
    {
        public int TotalCustomers { get; set; }
        public int NewCustomersThisMonth { get; set; }
        public int ActiveCustomers { get; set; }
        public int CustomersWithReservations { get; set; }
        
        public double NewCustomersPercentage => TotalCustomers > 0 ? (double)NewCustomersThisMonth / TotalCustomers * 100 : 0;
        public double ActiveCustomersPercentage => TotalCustomers > 0 ? (double)ActiveCustomers / TotalCustomers * 100 : 0;
    }

    public class CustomerSearchViewModel
    {
        [Display(Name = "Tìm kiếm")]
        public string SearchTerm { get; set; } = string.Empty;
        public List<CustomerListViewModel> Results { get; set; } = new List<CustomerListViewModel>();
        public int TotalResults { get; set; }
    }

    public class ReservationSummaryViewModel
    {
        public int MaDatBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public DateTime NgayDat { get; set; }
        public DateTime ThoiGianDat { get; set; }
        public int SoNguoi { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public string? GhiChu { get; set; }
    }
}