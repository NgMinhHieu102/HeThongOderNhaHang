using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.ViewModels
{
    public class CreateTableViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên bàn")]
        [StringLength(50, ErrorMessage = "Tên bàn không được vượt quá 50 ký tự")]
        [Display(Name = "Tên bàn")]
        public string TenBan { get; set; } = string.Empty;
    }

    public class UpdateTableViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên bàn")]
        [StringLength(50, ErrorMessage = "Tên bàn không được vượt quá 50 ký tự")]
        [Display(Name = "Tên bàn")]
        public string TenBan { get; set; } = string.Empty;
    }

    public class TableListViewModel
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public string StatusIcon { get; set; } = string.Empty;
        public int CurrentOrders { get; set; }
        public int ActiveReservations { get; set; }
        public bool CanDelete { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public class TableDetailsViewModel
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public string StatusIcon { get; set; } = string.Empty;
        public int CurrentOrders { get; set; }
        public int ActiveReservations { get; set; }
        public int TotalOrdersHistory { get; set; }
        public bool CanChangeStatus { get; set; }
        public List<string> AvailableStatuses { get; set; } = new List<string>();
    }

    public class TableStatusSummaryViewModel
    {
        public int TotalTables { get; set; }
        public int EmptyTables { get; set; }
        public int OccupiedTables { get; set; }
        public int ReservedTables { get; set; }
        
        public double EmptyPercentage => TotalTables > 0 ? (double)EmptyTables / TotalTables * 100 : 0;
        public double OccupiedPercentage => TotalTables > 0 ? (double)OccupiedTables / TotalTables * 100 : 0;
        public double ReservedPercentage => TotalTables > 0 ? (double)ReservedTables / TotalTables * 100 : 0;
    }

    public class UpdateTableStatusViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn trạng thái")]
        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = string.Empty;
        
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public string CurrentStatus { get; set; } = string.Empty;
        public List<string> AvailableStatuses { get; set; } = new List<string>();
    }

    public class TableGridViewModel
    {
        public List<TableListViewModel> Tables { get; set; } = new List<TableListViewModel>();
        public TableStatusSummaryViewModel Summary { get; set; } = new TableStatusSummaryViewModel();
        public string? StatusFilter { get; set; }
    }
}