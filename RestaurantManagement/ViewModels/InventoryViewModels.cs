using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.ViewModels
{
    public class CreateInventoryViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên nguyên liệu")]
        [StringLength(100, ErrorMessage = "Tên nguyên liệu không được vượt quá 100 ký tự")]
        [Display(Name = "Tên nguyên liệu")]
        public string TenNguyenLieu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập đơn vị tính")]
        [StringLength(20, ErrorMessage = "Đơn vị tính không được vượt quá 20 ký tự")]
        [Display(Name = "Đơn vị tính")]
        public string DonViTinh { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập giá nhập")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá nhập phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giá nhập")]
        public decimal GiaNhap { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày nhập")]
        [Display(Name = "Ngày nhập")]
        [DataType(DataType.Date)]
        public DateTime NgayNhap { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Vui lòng nhập nhà cung cấp")]
        [StringLength(100, ErrorMessage = "Tên nhà cung cấp không được vượt quá 100 ký tự")]
        [Display(Name = "Nhà cung cấp")]
        public string NhaCungCap { get; set; } = string.Empty;

        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = "Còn hàng";
    }

    public class UpdateInventoryViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên nguyên liệu")]
        [StringLength(100, ErrorMessage = "Tên nguyên liệu không được vượt quá 100 ký tự")]
        [Display(Name = "Tên nguyên liệu")]
        public string TenNguyenLieu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập đơn vị tính")]
        [StringLength(20, ErrorMessage = "Đơn vị tính không được vượt quá 20 ký tự")]
        [Display(Name = "Đơn vị tính")]
        public string DonViTinh { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập giá nhập")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá nhập phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giá nhập")]
        public decimal GiaNhap { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày nhập")]
        [Display(Name = "Ngày nhập")]
        [DataType(DataType.Date)]
        public DateTime NgayNhap { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập nhà cung cấp")]
        [StringLength(100, ErrorMessage = "Tên nhà cung cấp không được vượt quá 100 ký tự")]
        [Display(Name = "Nhà cung cấp")]
        public string NhaCungCap { get; set; } = string.Empty;

        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = "Còn hàng";
    }

    public class InventoryListViewModel
    {
        public int MaKho { get; set; }
        public string TenNguyenLieu { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public string DonViTinh { get; set; } = string.Empty;
        public decimal GiaNhap { get; set; }
        public DateTime NgayNhap { get; set; }
        public string NhaCungCap { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public string StatusIcon { get; set; } = string.Empty;
        public decimal TongGiaTri => SoLuong * GiaNhap;
        public int DaysInStock => (DateTime.Now - NgayNhap).Days;
        public bool IsLowStock { get; set; }
        public bool IsExpiring { get; set; }
        public string StockLevel { get; set; } = string.Empty;
    }

    public class InventoryDetailsViewModel
    {
        public int MaKho { get; set; }
        public string TenNguyenLieu { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public string DonViTinh { get; set; } = string.Empty;
        public decimal GiaNhap { get; set; }
        public DateTime NgayNhap { get; set; }
        public string NhaCungCap { get; set; } = string.Empty;
        public string TrangThai { get; set; } = string.Empty;
        public string StatusColor { get; set; } = string.Empty;
        public string StatusIcon { get; set; } = string.Empty;
        public decimal TongGiaTri => SoLuong * GiaNhap;
        public int DaysInStock => (DateTime.Now - NgayNhap).Days;
        public bool IsLowStock { get; set; }
        public bool IsExpiring { get; set; }
        public string StockLevel { get; set; } = string.Empty;
        public List<string> AvailableStatuses { get; set; } = new List<string>();
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }

    public class InventoryStatsViewModel
    {
        public int TotalItems { get; set; }
        public int LowStockItems { get; set; }
        public int OutOfStockItems { get; set; }
        public int ExpiringItems { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public int TotalSuppliers { get; set; }
        public decimal AverageItemValue { get; set; }
        public int ItemsAddedThisMonth { get; set; }
        
        public double LowStockPercentage => TotalItems > 0 ? (double)LowStockItems / TotalItems * 100 : 0;
        public double OutOfStockPercentage => TotalItems > 0 ? (double)OutOfStockItems / TotalItems * 100 : 0;
    }

    public class StockUpdateViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập lý do")]
        [StringLength(200, ErrorMessage = "Lý do không được vượt quá 200 ký tự")]
        [Display(Name = "Lý do")]
        public string LyDo { get; set; } = string.Empty;

        [Display(Name = "Giá nhập mới")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá nhập phải lớn hơn hoặc bằng 0")]
        public decimal? GiaNhapMoi { get; set; }

        [Display(Name = "Nhà cung cấp")]
        [StringLength(100, ErrorMessage = "Tên nhà cung cấp không được vượt quá 100 ký tự")]
        public string? NhaCungCapMoi { get; set; }
    }

    public class InventorySearchViewModel
    {
        [Display(Name = "Tìm kiếm")]
        public string SearchTerm { get; set; } = string.Empty;

        [Display(Name = "Trạng thái")]
        public string? Status { get; set; }

        [Display(Name = "Nhà cung cấp")]
        public string? Supplier { get; set; }

        [Display(Name = "Từ ngày")]
        [DataType(DataType.Date)]
        public DateTime? FromDate { get; set; }

        [Display(Name = "Đến ngày")]
        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; }

        [Display(Name = "Chỉ hiển thị hàng sắp hết")]
        public bool ShowLowStockOnly { get; set; }

        public List<InventoryListViewModel> Results { get; set; } = new List<InventoryListViewModel>();
        public int TotalResults { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class InventoryHistoryViewModel
    {
        public int Id { get; set; }
        public DateTime NgayThayDoi { get; set; }
        public string HanhDong { get; set; } = string.Empty;
        public int SoLuongTruoc { get; set; }
        public int SoLuongSau { get; set; }
        public int SoLuongThayDoi { get; set; }
        public string LyDo { get; set; } = string.Empty;
        public string NguoiThucHien { get; set; } = string.Empty;
        public decimal? GiaNhap { get; set; }
        public string ActionColor { get; set; } = string.Empty;
        public string ActionIcon { get; set; } = string.Empty;
    }

    public class InventoryValueViewModel
    {
        public string TenNguyenLieu { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public string DonViTinh { get; set; } = string.Empty;
        public decimal GiaNhap { get; set; }
        public decimal TongGiaTri { get; set; }
        public string NhaCungCap { get; set; } = string.Empty;
        public double PercentageOfTotal { get; set; }
    }

    public class InventoryGridViewModel
    {
        public List<InventoryListViewModel> Items { get; set; } = new List<InventoryListViewModel>();
        public InventoryStatsViewModel Stats { get; set; } = new InventoryStatsViewModel();
        public string? StatusFilter { get; set; }
        public string? SupplierFilter { get; set; }
        public bool ShowLowStockOnly { get; set; }
        public string? SearchTerm { get; set; }
    }

    public class SupplierStatsViewModel
    {
        public string NhaCungCap { get; set; } = string.Empty;
        public int SoMatHang { get; set; }
        public decimal TongGiaTri { get; set; }
        public DateTime NgayNhapGanNhat { get; set; }
        public int SoMatHangSapHet { get; set; }
        public double PercentageOfTotal { get; set; }
    }

    public class LowStockAlertViewModel
    {
        public int MaKho { get; set; }
        public string TenNguyenLieu { get; set; } = string.Empty;
        public int SoLuongHienTai { get; set; }
        public int NguyenHanMuc { get; set; }
        public string DonViTinh { get; set; } = string.Empty;
        public string NhaCungCap { get; set; } = string.Empty;
        public DateTime NgayNhapCuoi { get; set; }
        public string MucDoUuTien { get; set; } = string.Empty;
        public string AlertColor { get; set; } = string.Empty;
    }
}