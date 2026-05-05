using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.ViewModels
{
    public class CreateOrderViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn bàn")]
        [Display(Name = "Bàn")]
        public int MaBan { get; set; }

        [Display(Name = "Khách hàng")]
        public int? MaKhachHang { get; set; }

        [Display(Name = "Ghi chú")]
        [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự")]
        public string? GhiChu { get; set; }

        // Customer info for walk-in customers
        [Display(Name = "Tên khách hàng")]
        [StringLength(100, ErrorMessage = "Tên khách hàng không được vượt quá 100 ký tự")]
        public string? TenKhachHang { get; set; }

        [Display(Name = "Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(15, ErrorMessage = "Số điện thoại không được vượt quá 15 ký tự")]
        public string? SoDienThoai { get; set; }
    }

    public class UpdateOrderViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn bàn")]
        [Display(Name = "Bàn")]
        public int MaBan { get; set; }

        [Display(Name = "Khách hàng")]
        public int? MaKhachHang { get; set; }

        [Display(Name = "Ghi chú")]
        [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự")]
        public string? GhiChu { get; set; }
    }

    public class AddOrderItemViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn món ăn")]
        [Display(Name = "Món ăn")]
        public int MaMon { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(1, 99, ErrorMessage = "Số lượng phải từ 1 đến 99")]
        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; }

        [Display(Name = "Ghi chú món")]
        [StringLength(200, ErrorMessage = "Ghi chú không được vượt quá 200 ký tự")]
        public string? GhiChu { get; set; }
    }

    public class UpdateOrderItemViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(1, 99, ErrorMessage = "Số lượng phải từ 1 đến 99")]
        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; }

        [Display(Name = "Ghi chú món")]
        [StringLength(200, ErrorMessage = "Ghi chú không được vượt quá 200 ký tự")]
        public string? GhiChu { get; set; }
    }

    public class OrderListViewModel
    {
        public int MaHoaDon { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public string? TenKhachHang { get; set; }
        public string? TenNhanVien { get; set; }
        public DateTime NgayLap { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public string StatusIcon { get; set; } = string.Empty;
        public decimal TongTien { get; set; }
        public int SoMonAn { get; set; }
        public bool CanEdit { get; set; }
        public bool CanCancel { get; set; }
        public bool CanComplete { get; set; }
        public bool CanProcessPayment { get; set; }
        public TimeSpan Duration { get; set; }
    }

    public class OrderDetailsViewModel
    {
        public int MaHoaDon { get; set; }
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public int? MaKhachHang { get; set; }
        public string? TenKhachHang { get; set; }
        public string? SoDienThoai { get; set; }
        public int? MaNhanVien { get; set; }
        public string? TenNhanVien { get; set; }
        public DateTime NgayLap { get; set; }
        public string TrangThai { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public string StatusIcon { get; set; } = string.Empty;
        public string? GhiChu { get; set; }
        public decimal TongTien { get; set; }
        public int SoMonAn { get; set; }
        public TimeSpan Duration { get; set; }
        public bool CanEdit { get; set; }
        public bool CanCancel { get; set; }
        public bool CanComplete { get; set; }
        public bool CanProcessPayment { get; set; }
        public List<string> AvailableStatuses { get; set; } = new List<string>();
        public List<OrderItemViewModel> Items { get; set; } = new List<OrderItemViewModel>();
        
        // Reservation information for pre-orders
        public int? MaDatBan { get; set; }
        public DateTime? NgayDat { get; set; }
        public DateTime? ThoiGianDat { get; set; }
        public int? SoNguoi { get; set; }
        public bool IsPreOrder => MaDatBan.HasValue;
    }

    public class OrderItemViewModel
    {
        public int MaCTHD { get; set; }
        public int MaMon { get; set; }
        public string TenMon { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
        public string? GhiChu { get; set; }
        public bool CanEdit { get; set; }
        public bool CanRemove { get; set; }
    }

    public class OrderStatsViewModel
    {
        public int TotalOrders { get; set; }
        public int TodayOrders { get; set; }
        public int ActiveOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int CancelledOrders { get; set; }
        public decimal TodayRevenue { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageOrderValue { get; set; }
        
        public double TodayOrdersPercentage => TotalOrders > 0 ? (double)TodayOrders / TotalOrders * 100 : 0;
        public double CompletedPercentage => TotalOrders > 0 ? (double)CompletedOrders / TotalOrders * 100 : 0;
    }

    public class OrderSummaryViewModel
    {
        public int MaHoaDon { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public int TotalItems { get; set; }
        public List<OrderItemSummaryViewModel> Items { get; set; } = new List<OrderItemSummaryViewModel>();
    }

    public class OrderItemSummaryViewModel
    {
        public string TenMon { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }
    }

    public class PaymentSummaryViewModel
    {
        public int MaHoaDon { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public string? TenKhachHang { get; set; }
        public DateTime NgayLap { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal ServiceCharge { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemSummaryViewModel> Items { get; set; } = new List<OrderItemSummaryViewModel>();
        public string PaymentMethod { get; set; } = "Tiền mặt";
        public DateTime PaymentTime { get; set; } = DateTime.Now;
    }

    public class OrderSearchViewModel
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

        [Display(Name = "Bàn")]
        public int? TableId { get; set; }

        public List<OrderListViewModel> Results { get; set; } = new List<OrderListViewModel>();
        public int TotalResults { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class OrderGridViewModel
    {
        public List<OrderListViewModel> Orders { get; set; } = new List<OrderListViewModel>();
        public OrderStatsViewModel Stats { get; set; } = new OrderStatsViewModel();
        public string? StatusFilter { get; set; }
        public DateTime? DateFilter { get; set; }
        public int? TableFilter { get; set; }
    }

    public class QuickOrderViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn bàn")]
        [Display(Name = "Bàn")]
        public int MaBan { get; set; }

        public List<QuickOrderItemViewModel> Items { get; set; } = new List<QuickOrderItemViewModel>();
    }

    public class QuickOrderItemViewModel
    {
        public int MaMon { get; set; }
        public string TenMon { get; set; } = string.Empty;
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
    }
}