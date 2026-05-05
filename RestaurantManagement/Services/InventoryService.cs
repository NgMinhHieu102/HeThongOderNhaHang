using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly RestaurantDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public InventoryService(RestaurantDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetCurrentUserName()
        {
            return _httpContextAccessor.HttpContext?.Session.GetString("UserName") ?? "System";
        }

        // Inventory CRUD Operations
        public async Task<IEnumerable<Kho>> GetAllInventoryItemsAsync()
        {
            return await _context.Khos
                .OrderBy(k => k.TenNguyenLieu)
                .ToListAsync();
        }

        public async Task<Kho?> GetInventoryItemByIdAsync(int id)
        {
            return await _context.Khos.FindAsync(id);
        }

        public async Task<bool> CreateInventoryItemAsync(CreateInventoryViewModel model)
        {
            try
            {
                // Validate the model first (requirement 6.2, 6.4, 6.5)
                var validationErrors = await GetInventoryValidationErrorsAsync(model);
                if (validationErrors.Count > 0)
                {
                    return false;
                }

                var inventoryItem = new Kho
                {
                    TenNguyenLieu = model.TenNguyenLieu.Trim(),
                    SoLuong = model.SoLuong,
                    DonViTinh = model.DonViTinh.Trim(),
                    GiaNhap = model.GiaNhap,
                    NgayNhap = model.NgayNhap,
                    NhaCungCap = model.NhaCungCap.Trim(),
                    TrangThai = model.SoLuong > 0 ? "Còn hàng" : "Hết hàng"
                };

                _context.Khos.Add(inventoryItem);
                await _context.SaveChangesAsync();

                // Log the creation
                await LogInventoryChangeAsync(inventoryItem.MaKho, "Tạo mới", model.SoLuong, "Thêm nguyên liệu mới vào kho", model.GiaNhap);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateInventoryItemAsync(int id, UpdateInventoryViewModel model)
        {
            try
            {
                var inventoryItem = await _context.Khos.FindAsync(id);
                if (inventoryItem == null)
                {
                    return false;
                }

                // Validate the model first (requirement 6.2, 6.4, 6.5)
                var validationErrors = await GetInventoryUpdateValidationErrorsAsync(id, model);
                if (validationErrors.Count > 0)
                {
                    return false;
                }

                var oldQuantity = inventoryItem.SoLuong;

                inventoryItem.TenNguyenLieu = model.TenNguyenLieu.Trim();
                inventoryItem.SoLuong = model.SoLuong;
                inventoryItem.DonViTinh = model.DonViTinh.Trim();
                inventoryItem.GiaNhap = model.GiaNhap;
                inventoryItem.NgayNhap = model.NgayNhap;
                inventoryItem.NhaCungCap = model.NhaCungCap.Trim();
                inventoryItem.TrangThai = model.SoLuong > 0 ? "Còn hàng" : "Hết hàng";

                await _context.SaveChangesAsync();

                // Log the update if quantity changed
                if (oldQuantity != model.SoLuong)
                {
                    var quantityChange = model.SoLuong - oldQuantity;
                    var action = quantityChange > 0 ? "Nhập thêm" : "Xuất kho";
                    await LogInventoryChangeAsync(id, action, Math.Abs(quantityChange), "Cập nhật thông tin kho", model.GiaNhap);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteInventoryItemAsync(int id)
        {
            try
            {
                var inventoryItem = await _context.Khos.FindAsync(id);
                if (inventoryItem == null)
                {
                    return false;
                }

                _context.Khos.Remove(inventoryItem);
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        // Inventory Management
        public async Task<bool> UpdateStockQuantityAsync(int id, int quantity, string reason)
        {
            try
            {
                var inventoryItem = await _context.Khos.FindAsync(id);
                if (inventoryItem == null)
                {
                    return false;
                }

                var oldQuantity = inventoryItem.SoLuong;
                inventoryItem.SoLuong = quantity;
                inventoryItem.TrangThai = quantity > 0 ? "Còn hàng" : "Hết hàng";

                await _context.SaveChangesAsync();

                // Log the change
                var quantityChange = quantity - oldQuantity;
                var action = quantityChange > 0 ? "Nhập thêm" : "Xuất kho";
                await LogInventoryChangeAsync(id, action, Math.Abs(quantityChange), reason);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> AddStockAsync(int id, int quantity, decimal price, string supplier)
        {
            try
            {
                // Validate stock operation (requirement 6.2, 6.4)
                if (!await ValidateStockOperationAsync(id, quantity, "add"))
                {
                    return false;
                }

                // Validate supplier information (requirement 6.5)
                if (!await ValidateSupplierInformationAsync(supplier))
                {
                    return false;
                }

                // Validate price is non-negative (requirement 6.2)
                if (price < 0)
                {
                    return false;
                }

                var inventoryItem = await _context.Khos.FindAsync(id);
                if (inventoryItem == null)
                {
                    return false;
                }

                inventoryItem.SoLuong += quantity;
                inventoryItem.GiaNhap = price; // Update to latest price
                inventoryItem.NhaCungCap = supplier.Trim(); // Update supplier
                inventoryItem.NgayNhap = DateTime.Now; // Update import date
                inventoryItem.TrangThai = "Còn hàng";

                await _context.SaveChangesAsync();

                // Log the addition
                await LogInventoryChangeAsync(id, "Nhập thêm", quantity, $"Nhập thêm từ {supplier}", price);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ReduceStockAsync(int id, int quantity, string reason)
        {
            try
            {
                // Validate stock operation (requirement 6.2, 6.4)
                if (!await ValidateStockOperationAsync(id, quantity, "reduce"))
                {
                    return false;
                }

                var inventoryItem = await _context.Khos.FindAsync(id);
                if (inventoryItem == null || inventoryItem.SoLuong < quantity)
                {
                    return false;
                }

                inventoryItem.SoLuong -= quantity;
                inventoryItem.TrangThai = inventoryItem.SoLuong > 0 ? "Còn hàng" : "Hết hàng";

                await _context.SaveChangesAsync();

                // Log the reduction
                await LogInventoryChangeAsync(id, "Xuất kho", quantity, reason);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateInventoryStatusAsync(int id, string status)
        {
            try
            {
                var inventoryItem = await _context.Khos.FindAsync(id);
                if (inventoryItem == null)
                {
                    return false;
                }

                inventoryItem.TrangThai = status;
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        // Inventory Search and Filtering
        public async Task<IEnumerable<Kho>> GetInventoryByStatusAsync(string status)
        {
            return await _context.Khos
                .Where(k => k.TrangThai == status)
                .OrderBy(k => k.TenNguyenLieu)
                .ToListAsync();
        }

        public async Task<IEnumerable<Kho>> GetLowStockItemsAsync(int threshold = 10)
        {
            return await _context.Khos
                .Where(k => k.SoLuong <= threshold && k.TrangThai != "Ngừng kinh doanh")
                .OrderBy(k => k.SoLuong)
                .ToListAsync();
        }

        public async Task<IEnumerable<Kho>> GetInventoryBySupplierAsync(string supplier)
        {
            return await _context.Khos
                .Where(k => k.NhaCungCap.Contains(supplier))
                .OrderBy(k => k.TenNguyenLieu)
                .ToListAsync();
        }

        public async Task<IEnumerable<Kho>> SearchInventoryAsync(string searchTerm)
        {
            return await _context.Khos
                .Where(k => k.TenNguyenLieu.Contains(searchTerm) || 
                           k.NhaCungCap.Contains(searchTerm) ||
                           k.DonViTinh.Contains(searchTerm))
                .OrderBy(k => k.TenNguyenLieu)
                .ToListAsync();
        }

        // Inventory Reports and Analytics
        public async Task<InventoryStatsViewModel> GetInventoryStatsAsync()
        {
            var totalItems = await _context.Khos.CountAsync();
            var lowStockItems = await _context.Khos.CountAsync(k => k.SoLuong <= 10 && k.TrangThai != "Ngừng kinh doanh");
            var outOfStockItems = await _context.Khos.CountAsync(k => k.SoLuong == 0);
            
            // Calculate expiring items on client side since DateTime.Now - NgayNhap can't be translated to SQL
            var allItems = await _context.Khos.Select(k => k.NgayNhap).ToListAsync();
            var expiringItems = allItems.Count(ngayNhap => (DateTime.Now - ngayNhap).Days > 30);
            
            var totalValue = await _context.Khos.SumAsync(k => k.SoLuong * k.GiaNhap);
            var totalSuppliers = await _context.Khos.Select(k => k.NhaCungCap).Distinct().CountAsync();
            var averageValue = totalItems > 0 ? totalValue / totalItems : 0;
            
            var thisMonth = DateTime.Now.AddDays(-30);
            var itemsAddedThisMonth = await _context.Khos.CountAsync(k => k.NgayNhap >= thisMonth);

            return new InventoryStatsViewModel
            {
                TotalItems = totalItems,
                LowStockItems = lowStockItems,
                OutOfStockItems = outOfStockItems,
                ExpiringItems = expiringItems,
                TotalInventoryValue = totalValue,
                TotalSuppliers = totalSuppliers,
                AverageItemValue = averageValue,
                ItemsAddedThisMonth = itemsAddedThisMonth
            };
        }

        public async Task<IEnumerable<InventoryListViewModel>> GetInventoryForListAsync()
        {
            var items = await GetAllInventoryItemsAsync();
            return items.Select(MapToInventoryListViewModel);
        }

        public async Task<InventoryDetailsViewModel?> GetInventoryDetailsAsync(int id)
        {
            var item = await GetInventoryItemByIdAsync(id);
            if (item == null)
            {
                return null;
            }

            return MapToInventoryDetailsViewModel(item);
        }

        public async Task<IEnumerable<InventoryListViewModel>> GetExpiringItemsAsync(int days = 7)
        {
            var cutoffDate = DateTime.Now.AddDays(-days);
            var items = await _context.Khos
                .Where(k => k.NgayNhap <= cutoffDate && k.SoLuong > 0)
                .ToListAsync();

            return items.Select(MapToInventoryListViewModel);
        }

        // Supplier Management
        public async Task<IEnumerable<string>> GetAllSuppliersAsync()
        {
            return await _context.Khos
                .Select(k => k.NhaCungCap)
                .Distinct()
                .Where(s => !string.IsNullOrEmpty(s))
                .OrderBy(s => s)
                .ToListAsync();
        }

        public async Task<IEnumerable<Kho>> GetInventoryBySupplierWithStatsAsync(string supplier)
        {
            return await _context.Khos
                .Where(k => k.NhaCungCap == supplier)
                .OrderBy(k => k.TenNguyenLieu)
                .ToListAsync();
        }

        // Stock Validation
        public async Task<bool> IsStockAvailableAsync(int id, int requiredQuantity)
        {
            var item = await _context.Khos.FindAsync(id);
            return item != null && item.SoLuong >= requiredQuantity && item.TrangThai == "Còn hàng";
        }

        public async Task<bool> ValidateInventoryItemAsync(CreateInventoryViewModel model)
        {
            var errors = await GetInventoryValidationErrorsAsync(model);
            return errors.Count == 0;
        }

        public async Task<bool> ValidateInventoryUpdateAsync(int id, UpdateInventoryViewModel model)
        {
            var errors = await GetInventoryUpdateValidationErrorsAsync(id, model);
            return errors.Count == 0;
        }

        public async Task<List<string>> GetInventoryValidationErrorsAsync(CreateInventoryViewModel model)
        {
            var validationErrors = new List<string>();

            // Check for duplicate names
            var existingItem = await _context.Khos
                .FirstOrDefaultAsync(k => k.TenNguyenLieu.ToLower().Trim() == model.TenNguyenLieu.ToLower().Trim());

            if (existingItem != null)
            {
                validationErrors.Add("Tên nguyên liệu đã tồn tại trong hệ thống");
            }

            // Validate quantity is non-negative (requirement 6.2)
            if (model.SoLuong < 0)
            {
                validationErrors.Add("Số lượng phải lớn hơn hoặc bằng 0");
            }

            // Validate price is non-negative (requirement 6.2)
            if (model.GiaNhap < 0)
            {
                validationErrors.Add("Giá nhập phải lớn hơn hoặc bằng 0");
            }

            // Validate supplier information is provided (requirement 6.5)
            if (string.IsNullOrWhiteSpace(model.NhaCungCap))
            {
                validationErrors.Add("Thông tin nhà cung cấp là bắt buộc");
            }

            // Validate ingredient name is not empty
            if (string.IsNullOrWhiteSpace(model.TenNguyenLieu))
            {
                validationErrors.Add("Tên nguyên liệu là bắt buộc");
            }

            // Validate unit of measurement is provided
            if (string.IsNullOrWhiteSpace(model.DonViTinh))
            {
                validationErrors.Add("Đơn vị tính là bắt buộc");
            }

            // Validate import date is not in the future
            if (model.NgayNhap > DateTime.Today)
            {
                validationErrors.Add("Ngày nhập không thể là ngày trong tương lai");
            }

            return validationErrors;
        }

        public async Task<List<string>> GetInventoryUpdateValidationErrorsAsync(int id, UpdateInventoryViewModel model)
        {
            var validationErrors = new List<string>();

            // Check for duplicate names (excluding current item)
            var existingItem = await _context.Khos
                .FirstOrDefaultAsync(k => k.MaKho != id && k.TenNguyenLieu.ToLower().Trim() == model.TenNguyenLieu.ToLower().Trim());

            if (existingItem != null)
            {
                validationErrors.Add("Tên nguyên liệu đã tồn tại trong hệ thống");
            }

            // Validate quantity is non-negative (requirement 6.2)
            if (model.SoLuong < 0)
            {
                validationErrors.Add("Số lượng phải lớn hơn hoặc bằng 0");
            }

            // Validate price is non-negative (requirement 6.2)
            if (model.GiaNhap < 0)
            {
                validationErrors.Add("Giá nhập phải lớn hơn hoặc bằng 0");
            }

            // Validate supplier information is provided (requirement 6.5)
            if (string.IsNullOrWhiteSpace(model.NhaCungCap))
            {
                validationErrors.Add("Thông tin nhà cung cấp là bắt buộc");
            }

            // Validate ingredient name is not empty
            if (string.IsNullOrWhiteSpace(model.TenNguyenLieu))
            {
                validationErrors.Add("Tên nguyên liệu là bắt buộc");
            }

            // Validate unit of measurement is provided
            if (string.IsNullOrWhiteSpace(model.DonViTinh))
            {
                validationErrors.Add("Đơn vị tính là bắt buộc");
            }

            // Validate import date is not in the future
            if (model.NgayNhap > DateTime.Today)
            {
                validationErrors.Add("Ngày nhập không thể là ngày trong tương lai");
            }

            return validationErrors;
        }

        public async Task<bool> ValidateSupplierInformationAsync(string supplier)
        {
            // Validate supplier information (requirement 6.5)
            if (string.IsNullOrWhiteSpace(supplier))
            {
                return false;
            }

            // Supplier name should be reasonable length
            if (supplier.Length > 100)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> ValidateStockOperationAsync(int id, int quantity, string operation)
        {
            var item = await _context.Khos.FindAsync(id);
            if (item == null)
            {
                return false;
            }

            // Validate quantity is positive
            if (quantity <= 0)
            {
                return false;
            }

            // For reduce operations, ensure sufficient stock
            if (operation.ToLower() == "reduce" || operation.ToLower() == "xuất")
            {
                if (item.SoLuong < quantity)
                {
                    return false;
                }
            }

            return true;
        }

        // Inventory History and Tracking (Simplified - would need separate table in real app)
        public async Task<IEnumerable<InventoryHistoryViewModel>> GetInventoryHistoryAsync(int id)
        {
            // This is a simplified version - in a real app, you'd have a separate InventoryHistory table
            return new List<InventoryHistoryViewModel>();
        }

        public async Task<bool> LogInventoryChangeAsync(int inventoryId, string action, int quantity, string reason, decimal? price = null)
        {
            // This is a placeholder - in a real app, you'd log to a separate InventoryHistory table
            // For now, we'll just return true to indicate the operation was "logged"
            return await Task.FromResult(true);
        }

        // Unit Conversion and Calculations
        public async Task<decimal> CalculateInventoryValueAsync()
        {
            return await _context.Khos.SumAsync(k => k.SoLuong * k.GiaNhap);
        }

        public async Task<decimal> CalculateInventoryValueBySupplierAsync(string supplier)
        {
            return await _context.Khos
                .Where(k => k.NhaCungCap == supplier)
                .SumAsync(k => k.SoLuong * k.GiaNhap);
        }

        public async Task<IEnumerable<InventoryValueViewModel>> GetInventoryValueReportAsync()
        {
            var items = await _context.Khos.ToListAsync();
            var totalValue = items.Sum(k => k.SoLuong * k.GiaNhap);

            return items.Select(k => new InventoryValueViewModel
            {
                TenNguyenLieu = k.TenNguyenLieu,
                SoLuong = k.SoLuong,
                DonViTinh = k.DonViTinh,
                GiaNhap = k.GiaNhap,
                TongGiaTri = k.SoLuong * k.GiaNhap,
                NhaCungCap = k.NhaCungCap,
                PercentageOfTotal = totalValue > 0 ? (double)(k.SoLuong * k.GiaNhap) / (double)totalValue * 100 : 0
            }).OrderByDescending(v => v.TongGiaTri);
        }

        // Helper methods
        private InventoryListViewModel MapToInventoryListViewModel(Kho item)
        {
            var (statusColor, statusIcon) = GetStatusDisplay(item.TrangThai);
            var isLowStock = item.SoLuong <= 10 && item.TrangThai != "Ngừng kinh doanh";
            var isExpiring = (DateTime.Now - item.NgayNhap).Days > 30;

            return new InventoryListViewModel
            {
                MaKho = item.MaKho,
                TenNguyenLieu = item.TenNguyenLieu,
                SoLuong = item.SoLuong,
                DonViTinh = item.DonViTinh,
                GiaNhap = item.GiaNhap,
                NgayNhap = item.NgayNhap,
                NhaCungCap = item.NhaCungCap,
                TrangThai = item.TrangThai,
                StatusColor = statusColor,
                StatusIcon = statusIcon,
                IsLowStock = isLowStock,
                IsExpiring = isExpiring,
                StockLevel = GetStockLevel(item.SoLuong)
            };
        }

        private InventoryDetailsViewModel MapToInventoryDetailsViewModel(Kho item)
        {
            var (statusColor, statusIcon) = GetStatusDisplay(item.TrangThai);
            var isLowStock = item.SoLuong <= 10 && item.TrangThai != "Ngừng kinh doanh";
            var isExpiring = (DateTime.Now - item.NgayNhap).Days > 30;

            return new InventoryDetailsViewModel
            {
                MaKho = item.MaKho,
                TenNguyenLieu = item.TenNguyenLieu,
                SoLuong = item.SoLuong,
                DonViTinh = item.DonViTinh,
                GiaNhap = item.GiaNhap,
                NgayNhap = item.NgayNhap,
                NhaCungCap = item.NhaCungCap,
                TrangThai = item.TrangThai,
                StatusColor = statusColor,
                StatusIcon = statusIcon,
                IsLowStock = isLowStock,
                IsExpiring = isExpiring,
                StockLevel = GetStockLevel(item.SoLuong),
                AvailableStatuses = GetAvailableStatuses(),
                CanEdit = true,
                CanDelete = item.SoLuong == 0
            };
        }

        private (string color, string icon) GetStatusDisplay(string status)
        {
            return status switch
            {
                "Còn hàng" => ("success", "check-circle"),
                "Hết hàng" => ("danger", "x-circle"),
                "Sắp hết" => ("warning", "exclamation-triangle"),
                "Ngừng kinh doanh" => ("secondary", "ban"),
                _ => ("secondary", "question-circle")
            };
        }

        private string GetStockLevel(int quantity)
        {
            return quantity switch
            {
                0 => "Hết hàng",
                <= 5 => "Rất ít",
                <= 10 => "Sắp hết",
                <= 50 => "Bình thường",
                _ => "Nhiều"
            };
        }

        private List<string> GetAvailableStatuses()
        {
            return new List<string>
            {
                "Còn hàng",
                "Hết hàng", 
                "Sắp hết",
                "Ngừng kinh doanh"
            };
        }
    }
}