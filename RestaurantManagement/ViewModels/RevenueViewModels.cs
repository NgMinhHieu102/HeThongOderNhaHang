using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.ViewModels
{
    public class DailyRevenueViewModel
    {
        public DateTime Date { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int TotalCustomers { get; set; }
        public decimal CashRevenue { get; set; }
        public decimal CardRevenue { get; set; }
        public decimal OnlineRevenue { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal RefundAmount { get; set; }
        public decimal NetRevenue => TotalRevenue - RefundAmount;
        public string FormattedDate => Date.ToString("dd/MM/yyyy");
        public string DayOfWeek => Date.ToString("dddd", new System.Globalization.CultureInfo("vi-VN"));
    }

    public class MonthlyRevenueViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int WorkingDays { get; set; }
        public decimal AverageDailyRevenue { get; set; }
        public decimal GrowthPercentage { get; set; }
        public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy", new System.Globalization.CultureInfo("vi-VN"));
        public List<DailyRevenueViewModel> DailyBreakdown { get; set; } = new List<DailyRevenueViewModel>();
    }

    public class RevenueSummaryViewModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal NetRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public int TotalCustomers { get; set; }
        public decimal HighestDayRevenue { get; set; }
        public DateTime HighestRevenueDate { get; set; }
        public decimal LowestDayRevenue { get; set; }
        public DateTime LowestRevenueDate { get; set; }
        public decimal GrowthRate { get; set; }
        public int PeriodDays => (ToDate - FromDate).Days + 1;
        public decimal AverageDailyRevenue => PeriodDays > 0 ? TotalRevenue / PeriodDays : 0;
    }

    public class RevenueAnalyticsViewModel
    {
        public RevenueSummaryViewModel Summary { get; set; } = new RevenueSummaryViewModel();
        public List<DailyRevenueViewModel> DailyTrends { get; set; } = new List<DailyRevenueViewModel>();
        public List<CategoryRevenueViewModel> CategoryBreakdown { get; set; } = new List<CategoryRevenueViewModel>();
        public List<EmployeeRevenueViewModel> EmployeePerformance { get; set; } = new List<EmployeeRevenueViewModel>();
        public List<PaymentMethodRevenueViewModel> PaymentMethods { get; set; } = new List<PaymentMethodRevenueViewModel>();
        public List<HourlyRevenueViewModel> HourlyTrends { get; set; } = new List<HourlyRevenueViewModel>();
    }

    public class TopSellingItemViewModel
    {
        public int MaMonAn { get; set; }
        public string TenMonAn { get; set; } = string.Empty;
        public string TenDanhMuc { get; set; } = string.Empty;
        public decimal Gia { get; set; }
        public int QuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal Percentage { get; set; }
        public int Rank { get; set; }
    }

    public class CategoryRevenueViewModel
    {
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public decimal TotalRevenue { get; set; }
        public int TotalQuantity { get; set; }
        public decimal Percentage { get; set; }
        public decimal AverageItemPrice { get; set; }
        public int ItemCount { get; set; }
        public string Color { get; set; } = string.Empty;
    }

    public class EmployeeRevenueViewModel
    {
        public int MaNV { get; set; }
        public string TenNV { get; set; } = string.Empty;
        public string VaiTro { get; set; } = string.Empty;
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public decimal Percentage { get; set; }
        public int Rank { get; set; }
        public decimal Commission { get; set; }
    }

    public class RevenueTrendViewModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<DailyRevenueViewModel> DailyData { get; set; } = new List<DailyRevenueViewModel>();
        public decimal TrendSlope { get; set; }
        public string TrendDirection { get; set; } = string.Empty;
        public decimal CorrelationCoefficient { get; set; }
        public decimal PredictedNextDayRevenue { get; set; }
    }

    public class RevenueComparisonViewModel
    {
        public RevenueSummaryViewModel CurrentPeriod { get; set; } = new RevenueSummaryViewModel();
        public RevenueSummaryViewModel PreviousPeriod { get; set; } = new RevenueSummaryViewModel();
        public decimal RevenueGrowth { get; set; }
        public decimal OrderGrowth { get; set; }
        public decimal CustomerGrowth { get; set; }
        public decimal AOVGrowth { get; set; }
        public string PerformanceStatus { get; set; } = string.Empty;
        public string PerformanceColor { get; set; } = string.Empty;
    }

    public class PaymentMethodRevenueViewModel
    {
        public string PaymentMethod { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int TransactionCount { get; set; }
        public decimal Percentage { get; set; }
        public decimal AverageTransactionValue { get; set; }
        public string Color { get; set; } = string.Empty;
    }

    public class HourlyRevenueViewModel
    {
        public int Hour { get; set; }
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
        public decimal AverageOrderValue { get; set; }
        public string TimeSlot { get; set; } = string.Empty;
        public string Period { get; set; } = string.Empty;
    }

    public class WeeklyRevenueViewModel
    {
        public int Year { get; set; }
        public int WeekNumber { get; set; }
        public DateTime WeekStartDate { get; set; }
        public DateTime WeekEndDate { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AverageOrderValue { get; set; }
        public string WeekLabel => $"Tuần {WeekNumber}/{Year}";
    }

    public class RevenueForecastViewModel
    {
        public DateTime FromDate { get; set; }
        public int ForecastDays { get; set; }
        public List<DailyRevenueForecastViewModel> Forecasts { get; set; } = new List<DailyRevenueForecastViewModel>();
        public decimal TotalForecastedRevenue { get; set; }
        public decimal ConfidenceLevel { get; set; }
        public string ForecastMethod { get; set; } = string.Empty;
    }

    public class DailyRevenueForecastViewModel
    {
        public DateTime Date { get; set; }
        public decimal ForecastedRevenue { get; set; }
        public decimal LowerBound { get; set; }
        public decimal UpperBound { get; set; }
        public decimal Confidence { get; set; }
    }

    public class RevenueReportViewModel
    {
        public string ReportTitle { get; set; } = string.Empty;
        public string ReportType { get; set; } = string.Empty;
        public DateTime GeneratedDate { get; set; }
        public string GeneratedBy { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public RevenueSummaryViewModel Summary { get; set; } = new RevenueSummaryViewModel();
        public List<DailyRevenueViewModel> DailyData { get; set; } = new List<DailyRevenueViewModel>();
        public List<TopSellingItemViewModel> TopItems { get; set; } = new List<TopSellingItemViewModel>();
        public List<CategoryRevenueViewModel> Categories { get; set; } = new List<CategoryRevenueViewModel>();
        public List<EmployeeRevenueViewModel> Employees { get; set; } = new List<EmployeeRevenueViewModel>();
    }

    public class RevenueDashboardViewModel
    {
        public DailyRevenueViewModel Today { get; set; } = new DailyRevenueViewModel();
        public DailyRevenueViewModel Yesterday { get; set; } = new DailyRevenueViewModel();
        public MonthlyRevenueViewModel ThisMonth { get; set; } = new MonthlyRevenueViewModel();
        public MonthlyRevenueViewModel LastMonth { get; set; } = new MonthlyRevenueViewModel();
        public List<DailyRevenueViewModel> Last7Days { get; set; } = new List<DailyRevenueViewModel>();
        public List<DailyRevenueViewModel> Last30Days { get; set; } = new List<DailyRevenueViewModel>();
        public List<TopSellingItemViewModel> TopItems { get; set; } = new List<TopSellingItemViewModel>();
        public List<CategoryRevenueViewModel> TopCategories { get; set; } = new List<CategoryRevenueViewModel>();
        public decimal TodayGrowth { get; set; }
        public decimal MonthGrowth { get; set; }
    }

    public class RevenueKPIViewModel
    {
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public decimal Target { get; set; }
        public decimal Achievement { get; set; }
        public string Unit { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public string Trend { get; set; } = string.Empty;
    }

    public class RevenueAuditViewModel
    {
        public DateTime Date { get; set; }
        public string Action { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string User { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
    }

    // Filter and Search ViewModels
    public class RevenueFilterViewModel
    {
        [Display(Name = "Từ ngày")]
        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; } = DateTime.Today.AddDays(-30);

        [Display(Name = "Đến ngày")]
        [DataType(DataType.Date)]
        public DateTime ToDate { get; set; } = DateTime.Today;

        [Display(Name = "Loại báo cáo")]
        public string ReportType { get; set; } = "daily";

        [Display(Name = "Nhân viên")]
        public int? EmployeeId { get; set; }

        [Display(Name = "Danh mục")]
        public int? CategoryId { get; set; }

        [Display(Name = "Phương thức thanh toán")]
        public string? PaymentMethod { get; set; }

        [Display(Name = "Chỉ đơn đã thanh toán")]
        public bool PaidOrdersOnly { get; set; } = true;

        [Display(Name = "Bao gồm đơn hủy")]
        public bool IncludeCancelled { get; set; } = false;
    }

    public class RevenueExportViewModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string Format { get; set; } = "excel";
        public string ReportType { get; set; } = "summary";
        public bool IncludeCharts { get; set; } = true;
        public bool IncludeDetails { get; set; } = true;
        public string FileName { get; set; } = string.Empty;
    }
}