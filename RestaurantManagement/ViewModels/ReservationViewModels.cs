using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.ViewModels
{
    public class CreateReservationViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn bàn")]
        [Display(Name = "Bàn")]
        public int MaBan { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên khách hàng")]
        [StringLength(100, ErrorMessage = "Tên khách hàng không được vượt quá 100 ký tự")]
        [Display(Name = "Tên khách hàng")]
        public string TenKhachHang { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự")]
        [Display(Name = "Số điện thoại")]
        public string SoDienThoai { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn ngày đặt")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày đặt")]
        public DateTime NgayDat { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Vui lòng chọn thời gian")]
        [DataType(DataType.Time)]
        [Display(Name = "Thời gian")]
        public TimeSpan ThoiGianDat { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số người")]
        [Range(1, 20, ErrorMessage = "Số người phải từ 1 đến 20")]
        [Display(Name = "Số người")]
        public int SoNguoi { get; set; } = 1;

        [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự")]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        // Additional customer info (optional)
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự")]
        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự")]
        [Display(Name = "Email")]
        public string? Email { get; set; }
    }

    public class UpdateReservationViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn bàn")]
        [Display(Name = "Bàn")]
        public int MaBan { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày đặt")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày đặt")]
        public DateTime NgayDat { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thời gian")]
        [DataType(DataType.Time)]
        [Display(Name = "Thời gian")]
        public TimeSpan ThoiGianDat { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số người")]
        [Range(1, 20, ErrorMessage = "Số người phải từ 1 đến 20")]
        [Display(Name = "Số người")]
        public int SoNguoi { get; set; }

        [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự")]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }
    }

    public class ReservationListViewModel
    {
        public int MaDatBan { get; set; }
        public string TenKhachHang { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string TenBan { get; set; } = string.Empty;
        public DateTime NgayDat { get; set; }
        public DateTime ThoiGianDat { get; set; }
        public int SoNguoi { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public string StatusIcon { get; set; } = string.Empty;
        public string? GhiChu { get; set; }
        public bool CanEdit { get; set; }
        public bool CanCancel { get; set; }
        public bool IsUpcoming { get; set; }
        public bool IsToday { get; set; }
    }

    public class ReservationDetailsViewModel
    {
        public int MaDatBan { get; set; }
        public int MaKhachHang { get; set; }
        public string TenKhachHang { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string? DiaChi { get; set; }
        public string? Email { get; set; }
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public DateTime NgayDat { get; set; }
        public DateTime ThoiGianDat { get; set; }
        public int SoNguoi { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public string StatusIcon { get; set; } = string.Empty;
        public string? GhiChu { get; set; }
        public DateTime NgayTao { get; set; }
        public bool CanEdit { get; set; }
        public bool CanCancel { get; set; }
        public bool CanConfirm { get; set; }
        public bool CanComplete { get; set; }
        public List<string> AvailableStatuses { get; set; } = new List<string>();
        public List<CustomerReservationHistoryViewModel> CustomerHistory { get; set; } = new List<CustomerReservationHistoryViewModel>();
    }

    public class ReservationStatsViewModel
    {
        public int TotalReservations { get; set; }
        public int TodayReservations { get; set; }
        public int UpcomingReservations { get; set; }
        public int PendingReservations { get; set; }
        public int ConfirmedReservations { get; set; }
        public int CompletedReservations { get; set; }
        public int CancelledReservations { get; set; }
        
        public double TodayPercentage => TotalReservations > 0 ? (double)TodayReservations / TotalReservations * 100 : 0;
        public double ConfirmedPercentage => TotalReservations > 0 ? (double)ConfirmedReservations / TotalReservations * 100 : 0;
    }

    public class ReservationCalendarViewModel
    {
        public int MaDatBan { get; set; }
        public string TenKhachHang { get; set; } = string.Empty;
        public string TenBan { get; set; } = string.Empty;
        public DateTime ThoiGianDat { get; set; }
        public int SoNguoi { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
    }

    public class CustomerReservationHistoryViewModel
    {
        public int MaDatBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public DateTime NgayDat { get; set; }
        public DateTime ThoiGianDat { get; set; }
        public int SoNguoi { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
    }

    public class ReservationSearchViewModel
    {
        [Display(Name = "Tìm kiếm")]
        public string SearchTerm { get; set; } = string.Empty;

        [Display(Name = "Trạng thái")]
        public string? Status { get; set; }

        [Display(Name = "Từ ngày")]
        [DataType(DataType.Date)]
        public DateTime? FromDate { get; set; }

        [Display(Name = "Đến ngày")]
        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; }

        public List<ReservationListViewModel> Results { get; set; } = new List<ReservationListViewModel>();
        public int TotalResults { get; set; }
    }

    public class TableAvailabilityViewModel
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public string? ConflictReason { get; set; }
        public List<TimeSlot> AvailableTimeSlots { get; set; } = new List<TimeSlot>();
    }

    public class TimeSlot
    {
        public TimeSpan Time { get; set; }
        public bool IsAvailable { get; set; }
        public string DisplayTime => Time.ToString(@"hh\:mm");
    }

    public class ReservationGridViewModel
    {
        public List<ReservationListViewModel> Reservations { get; set; } = new List<ReservationListViewModel>();
        public ReservationStatsViewModel Stats { get; set; } = new ReservationStatsViewModel();
        public string? StatusFilter { get; set; }
        public DateTime? DateFilter { get; set; }
    }
}