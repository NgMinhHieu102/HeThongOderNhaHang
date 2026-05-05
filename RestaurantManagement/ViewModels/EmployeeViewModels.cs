using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.ViewModels
{
    public class CreateEmployeeViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên nhân viên")]
        [StringLength(100, ErrorMessage = "Tên nhân viên không được vượt quá 100 ký tự")]
        [Display(Name = "Tên nhân viên")]
        public string TenNV { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        [Display(Name = "Vai trò")]
        public string VaiTro { get; set; } = string.Empty;

        [Display(Name = "Tạo tài khoản ngay")]
        public bool CreateAccount { get; set; } = true;

        [Display(Name = "Tên đăng nhập")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập không được vượt quá 50 ký tự")]
        public string? Username { get; set; }

        [Display(Name = "Mật khẩu")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Display(Name = "Xác nhận mật khẩu")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string? ConfirmPassword { get; set; }

        // Additional employee information
        [Display(Name = "Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự")]
        public string? SoDienThoai { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự")]
        public string? Email { get; set; }

        [Display(Name = "Địa chỉ")]
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự")]
        public string? DiaChi { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }

        [Display(Name = "Ngày vào làm")]
        [DataType(DataType.Date)]
        public DateTime NgayVaoLam { get; set; } = DateTime.Today;
    }

    public class UpdateEmployeeViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên nhân viên")]
        [StringLength(100, ErrorMessage = "Tên nhân viên không được vượt quá 100 ký tự")]
        [Display(Name = "Tên nhân viên")]
        public string TenNV { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        [Display(Name = "Vai trò")]
        public string VaiTro { get; set; } = string.Empty;

        [Display(Name = "Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự")]
        public string? SoDienThoai { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự")]
        public string? Email { get; set; }

        [Display(Name = "Địa chỉ")]
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự")]
        public string? DiaChi { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }

        [Display(Name = "Ngày vào làm")]
        [DataType(DataType.Date)]
        public DateTime NgayVaoLam { get; set; }
    }

    public class CreateEmployeeAccountViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập không được vượt quá 50 ký tự")]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        [Display(Name = "Xác nhận mật khẩu")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        [Display(Name = "Vai trò")]
        public string Role { get; set; } = string.Empty;
    }

    public class UpdateEmployeeAccountViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập không được vượt quá 50 ký tự")]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn vai trò")]
        [Display(Name = "Vai trò")]
        public string Role { get; set; } = string.Empty;

        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = "Hoạt động";
    }

    public class EmployeeListViewModel
    {
        public int MaNV { get; set; }
        public string TenNV { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public string? Username { get; set; }
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public bool HasAccount { get; set; }
        public string AccountStatus { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public string StatusIcon { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int WorkDays => (DateTime.Now - NgayVaoLam).Days;
    }

    public class EmployeeDetailsViewModel
    {
        public int MaNV { get; set; }
        public string TenNV { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string? Email { get; set; }
        public string? DiaChi { get; set; }
        public DateTime? NgaySinh { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public bool HasAccount { get; set; }
        public string? Username { get; set; }
        public string AccountStatus { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public string StatusIcon { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int WorkDays => (DateTime.Now - NgayVaoLam).Days;
        public int Age => NgaySinh.HasValue ? DateTime.Now.Year - NgaySinh.Value.Year : 0;
        
        // Performance metrics
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int OrdersThisMonth { get; set; }
        public decimal RevenueThisMonth { get; set; }
        public double AverageOrderValue => TotalOrders > 0 ? (double)TotalRevenue / TotalOrders : 0;
        
        // Permissions
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
        public bool CanManageAccount { get; set; }
        public List<string> AvailableRoles { get; set; } = new List<string>();
    }

    public class EmployeeStatsViewModel
    {
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int InactiveEmployees { get; set; }
        public int EmployeesWithAccounts { get; set; }
        public int EmployeesWithoutAccounts { get; set; }
        public int AdminCount { get; set; }
        public int StaffCount { get; set; }
        public int NewEmployeesThisMonth { get; set; }
        public double AverageWorkDays { get; set; }
        
        public double ActivePercentage => TotalEmployees > 0 ? (double)ActiveEmployees / TotalEmployees * 100 : 0;
        public double AccountPercentage => TotalEmployees > 0 ? (double)EmployeesWithAccounts / TotalEmployees * 100 : 0;
    }

    public class EmployeePerformanceViewModel
    {
        public int MaNV { get; set; }
        public string TenNV { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int OrdersThisPeriod { get; set; }
        public decimal RevenueThisPeriod { get; set; }
        public double AverageOrderValue { get; set; }
        public int WorkDays { get; set; }
        public double OrdersPerDay => WorkDays > 0 ? (double)TotalOrders / WorkDays : 0;
        public string PerformanceRating { get; set; } = string.Empty;
        public string RatingColor { get; set; } = string.Empty;
    }

    public class EmployeeActivityViewModel
    {
        public int MaNV { get; set; }
        public string TenNV { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public double AverageOrderValue { get; set; }
        public int BestDay { get; set; }
        public decimal BestDayRevenue { get; set; }
        public List<DailyActivityViewModel> DailyActivities { get; set; } = new List<DailyActivityViewModel>();
    }

    public class DailyActivityViewModel
    {
        public DateTime Date { get; set; }
        public int Orders { get; set; }
        public decimal Revenue { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
    }

    public class EmployeeWorkScheduleViewModel
    {
        public int MaNV { get; set; }
        public string TenNV { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public TimeSpan? StartTime { get; set; }
        public TimeSpan? EndTime { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public bool IsWorking { get; set; }
    }

    public class EmployeeScheduleUpdateViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn ngày")]
        [Display(Name = "Ngày")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Display(Name = "Giờ bắt đầu")]
        [DataType(DataType.Time)]
        public TimeSpan? StartTime { get; set; }

        [Display(Name = "Giờ kết thúc")]
        [DataType(DataType.Time)]
        public TimeSpan? EndTime { get; set; }

        [Display(Name = "Trạng thái")]
        public string Status { get; set; } = "Làm việc";

        [Display(Name = "Ghi chú")]
        [StringLength(200, ErrorMessage = "Ghi chú không được vượt quá 200 ký tự")]
        public string? Notes { get; set; }
    }

    public class EmployeeReportViewModel
    {
        public int MaNV { get; set; }
        public string TenNV { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public DateTime NgayVaoLam { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int WorkDays { get; set; }
        public double ProductivityScore { get; set; }
        public string PerformanceGrade { get; set; } = string.Empty;
    }

    public class EmployeeSummaryReportViewModel
    {
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public decimal TotalPayroll { get; set; }
        public double AverageProductivity { get; set; }
        public int TopPerformerCount { get; set; }
        public decimal TotalRevenueGenerated { get; set; }
        public List<EmployeeReportViewModel> TopPerformers { get; set; } = new List<EmployeeReportViewModel>();
        public List<EmployeeReportViewModel> NewEmployees { get; set; } = new List<EmployeeReportViewModel>();
    }

    public class EmployeeSearchViewModel
    {
        [Display(Name = "Tìm kiếm")]
        public string SearchTerm { get; set; } = string.Empty;

        [Display(Name = "Vai trò")]
        public string? Role { get; set; }

        [Display(Name = "Trạng thái tài khoản")]
        public string? AccountStatus { get; set; }

        [Display(Name = "Từ ngày vào làm")]
        [DataType(DataType.Date)]
        public DateTime? FromDate { get; set; }

        [Display(Name = "Đến ngày vào làm")]
        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; }

        [Display(Name = "Chỉ hiển thị nhân viên có tài khoản")]
        public bool HasAccountOnly { get; set; }

        public List<EmployeeListViewModel> Results { get; set; } = new List<EmployeeListViewModel>();
        public int TotalResults { get; set; }
    }

    public class EmployeeGridViewModel
    {
        public List<EmployeeListViewModel> Employees { get; set; } = new List<EmployeeListViewModel>();
        public EmployeeStatsViewModel Stats { get; set; } = new EmployeeStatsViewModel();
        public string? RoleFilter { get; set; }
        public string? StatusFilter { get; set; }
        public bool HasAccountFilter { get; set; }
        public string? SearchTerm { get; set; }
    }

    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập mật khẩu mới")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng xác nhận mật khẩu")]
        [DataType(DataType.Password)]
        [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        [Display(Name = "Xác nhận mật khẩu")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}