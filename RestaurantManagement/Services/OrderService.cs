using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public class OrderService : IOrderService
    {
        private readonly RestaurantDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<OrderService> _logger;

        public OrderService(RestaurantDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<OrderService> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        private int? GetCurrentEmployeeId()
        {
            var employeeIdStr = _httpContextAccessor.HttpContext?.Session.GetString("EmployeeId");
            return int.TryParse(employeeIdStr, out int employeeId) ? employeeId : null;
        }

        // Order/Invoice CRUD Operations
        public async Task<IEnumerable<HoaDon>> GetAllOrdersAsync()
        {
            return await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(ct => ct.MonAn)
                .OrderByDescending(h => h.NgayLap)
                .ToListAsync();
        }

        public async Task<HoaDon?> GetOrderByIdAsync(int id)
        {
            return await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(ct => ct.MonAn)
                .FirstOrDefaultAsync(h => h.MaHoaDon == id);
        }

        public async Task<bool> CreateOrderAsync(CreateOrderViewModel model)
        {
            try
            {
                // Check if table exists
                var table = await _context.Bans.FindAsync(model.MaBan);
                if (table == null)
                {
                    return false;
                }

                // Check if table already has an active order
                var existingActiveOrder = await _context.HoaDons
                    .AnyAsync(h => h.MaBan == model.MaBan && 
                                  (h.TrangThai == "Đang phục vụ" || h.TrangThai == "Chưa thanh toán"));
                
                if (existingActiveOrder)
                {
                    return false; // Table already has an active order
                }

                // Handle customer creation for walk-in customers
                int? customerId = model.MaKhachHang;
                if (customerId == null && !string.IsNullOrEmpty(model.TenKhachHang))
                {
                    // Check if customer exists by phone
                    if (!string.IsNullOrEmpty(model.SoDienThoai))
                    {
                        var existingCustomer = await _context.KhachHangs
                            .FirstOrDefaultAsync(k => k.SoDienThoai == model.SoDienThoai);
                        
                        if (existingCustomer != null)
                        {
                            customerId = existingCustomer.MaKhachHang;
                        }
                        else
                        {
                            // Create new customer
                            var newCustomer = new KhachHang
                            {
                                TenKhachHang = model.TenKhachHang,
                                SoDienThoai = model.SoDienThoai
                            };
                            _context.KhachHangs.Add(newCustomer);
                            await _context.SaveChangesAsync();
                            customerId = newCustomer.MaKhachHang;
                        }
                    }
                }

                // Create order
                var order = new HoaDon
                {
                    NgayLap = DateTime.Now,
                    TrangThai = "Đang phục vụ",
                    MaBan = model.MaBan,
                    MaKhachHang = customerId,
                    MaNV = GetCurrentEmployeeId()
                };

                _context.HoaDons.Add(order);

                // Update table status
                table.TrangThai = "Đang dùng";

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateOrderAsync(int id, UpdateOrderViewModel model)
        {
            try
            {
                var order = await _context.HoaDons.FindAsync(id);
                if (order == null || order.TrangThai == "Đã thanh toán" || order.TrangThai == "Đã hủy")
                {
                    return false;
                }

                // Check if new table is available (if changing table)
                if (order.MaBan != model.MaBan)
                {
                    var newTable = await _context.Bans.FindAsync(model.MaBan);
                    if (newTable == null || newTable.TrangThai != "Trống")
                    {
                        return false;
                    }

                    // Release old table
                    if (order.MaBan.HasValue)
                    {
                        var oldTable = await _context.Bans.FindAsync(order.MaBan.Value);
                        if (oldTable != null)
                        {
                            oldTable.TrangThai = "Trống";
                        }
                    }

                    // Occupy new table
                    newTable.TrangThai = "Đang dùng";
                    order.MaBan = model.MaBan;
                }

                order.MaKhachHang = model.MaKhachHang;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteOrderAsync(int id)
        {
            try
            {
                var order = await _context.HoaDons
                    .Include(h => h.ChiTietHoaDons)
                    .FirstOrDefaultAsync(h => h.MaHoaDon == id);

                if (order == null || order.TrangThai == "Đã thanh toán")
                {
                    return false;
                }

                // Release table
                if (order.MaBan.HasValue)
                {
                    var table = await _context.Bans.FindAsync(order.MaBan.Value);
                    if (table != null)
                    {
                        table.TrangThai = "Trống";
                    }
                }

                // Remove order details first
                _context.ChiTietHoaDons.RemoveRange(order.ChiTietHoaDons);
                _context.HoaDons.Remove(order);

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Order Items Management
        public async Task<bool> AddOrderItemAsync(int orderId, AddOrderItemViewModel model)
        {
            try
            {
                var order = await _context.HoaDons.FindAsync(orderId);
                if (order == null || order.TrangThai == "Đã thanh toán" || order.TrangThai == "Đã hủy")
                {
                    return false;
                }

                var menuItem = await _context.MonAns.FindAsync(model.MaMon);
                if (menuItem == null)
                {
                    return false;
                }

                // Check if item already exists in order
                var existingItem = await _context.ChiTietHoaDons
                    .FirstOrDefaultAsync(ct => ct.MaHoaDon == orderId && ct.MaMon == model.MaMon);

                if (existingItem != null)
                {
                    // Update quantity
                    existingItem.SoLuong += model.SoLuong;
                }
                else
                {
                    // Add new item
                    var orderItem = new ChiTietHoaDon
                    {
                        MaHoaDon = orderId,
                        MaMon = model.MaMon,
                        SoLuong = model.SoLuong,
                        DonGia = menuItem.Gia
                    };
                    _context.ChiTietHoaDons.Add(orderItem);
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateOrderItemAsync(int itemId, UpdateOrderItemViewModel model)
        {
            try
            {
                var orderItem = await _context.ChiTietHoaDons
                    .Include(ct => ct.HoaDon)
                    .FirstOrDefaultAsync(ct => ct.MaCTHD == itemId);

                if (orderItem == null || orderItem.HoaDon?.TrangThai == "Đã thanh toán" || orderItem.HoaDon?.TrangThai == "Đã hủy")
                {
                    return false;
                }

                orderItem.SoLuong = model.SoLuong;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> RemoveOrderItemAsync(int itemId)
        {
            try
            {
                var orderItem = await _context.ChiTietHoaDons
                    .Include(ct => ct.HoaDon)
                    .FirstOrDefaultAsync(ct => ct.MaCTHD == itemId);

                if (orderItem == null || orderItem.HoaDon?.TrangThai == "Đã thanh toán" || orderItem.HoaDon?.TrangThai == "Đã hủy")
                {
                    return false;
                }

                _context.ChiTietHoaDons.Remove(orderItem);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<ChiTietHoaDon>> GetOrderItemsAsync(int orderId)
        {
            return await _context.ChiTietHoaDons
                .Include(ct => ct.MonAn)
                .Where(ct => ct.MaHoaDon == orderId)
                .ToListAsync();
        }

        // Order Status Management
        public async Task<bool> UpdateOrderStatusAsync(int id, string status)
        {
            try
            {
                var order = await _context.HoaDons.FindAsync(id);
                if (order == null)
                {
                    _logger.LogWarning("Order {OrderId} not found", id);
                    return false;
                }

                var validStatuses = new[] { "Đang phục vụ", "Hoàn thành", "Đã thanh toán", "Đã hủy" };
                if (!validStatuses.Contains(status))
                {
                    _logger.LogWarning("Invalid status {Status} for order {OrderId}", status, id);
                    return false;
                }

                // When starting service, assign current employee if not already assigned
                if (status == "Đang phục vụ" && !order.MaNV.HasValue)
                {
                    var currentEmployeeId = GetCurrentEmployeeId();
                    if (currentEmployeeId.HasValue)
                    {
                        order.MaNV = currentEmployeeId.Value;
                        _logger.LogInformation("Assigned employee {EmployeeId} to order {OrderId}", currentEmployeeId.Value, id);
                    }
                }

                order.TrangThai = status;

                // Handle table status based on order status
                if (order.MaBan.HasValue)
                {
                    var table = await _context.Bans.FindAsync(order.MaBan.Value);
                    if (table != null)
                    {
                        if (status == "Đã thanh toán" || status == "Đã hủy")
                        {
                            table.TrangThai = "Trống";
                        }
                        else
                        {
                            table.TrangThai = "Đang dùng";
                        }
                    }
                    
                    // Update associated reservation status when order is completed
                    if ((status == "Đã thanh toán" || status == "Đã hủy") && order.MaKhachHang.HasValue)
                    {
                        var reservation = await _context.DatBans
                            .Where(d => d.MaBan == order.MaBan.Value && 
                                       d.MaKhachHang == order.MaKhachHang.Value &&
                                       (d.TrangThai == "Chờ" || d.TrangThai == "Đã đặt") &&
                                       d.NgayDat.Date == order.NgayLap.Date)
                            .FirstOrDefaultAsync();
                        
                        if (reservation != null)
                        {
                            reservation.TrangThai = status == "Đã thanh toán" ? "Hoàn thành" : "Đã hủy";
                        }
                    }
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("Order {OrderId} status updated to {Status}", id, status);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating order {OrderId} status to {Status}", id, status);
                return false;
            }
        }

        public async Task<bool> CompleteOrderAsync(int id)
        {
            return await UpdateOrderStatusAsync(id, "Hoàn thành");
        }

        public async Task<bool> CancelOrderAsync(int id)
        {
            return await UpdateOrderStatusAsync(id, "Đã hủy");
        }

        public async Task<bool> ProcessPaymentAsync(int id)
        {
            return await UpdateOrderStatusAsync(id, "Đã thanh toán");
        }

        // Order Calculations
        public async Task<decimal> CalculateOrderTotalAsync(int orderId)
        {
            var total = await _context.ChiTietHoaDons
                .Where(ct => ct.MaHoaDon == orderId)
                .SumAsync(ct => ct.SoLuong * ct.DonGia);

            return total;
        }

        public async Task<OrderSummaryViewModel?> GetOrderSummaryAsync(int orderId)
        {
            var order = await GetOrderByIdAsync(orderId);
            if (order == null)
            {
                return null;
            }

            var items = order.ChiTietHoaDons.Select(ct => new OrderItemSummaryViewModel
            {
                TenMon = ct.MonAn?.TenMon ?? "",
                SoLuong = ct.SoLuong,
                DonGia = ct.DonGia,
                ThanhTien = ct.SoLuong * ct.DonGia
            }).ToList();

            var subTotal = items.Sum(i => i.ThanhTien);

            return new OrderSummaryViewModel
            {
                MaHoaDon = orderId,
                SubTotal = subTotal,
                TaxAmount = 0, // No tax for now
                DiscountAmount = 0, // No discount for now
                TotalAmount = subTotal,
                TotalItems = items.Sum(i => i.SoLuong),
                Items = items
            };
        }

        public async Task<bool> RecalculateOrderTotalAsync(int orderId)
        {
            // This method is for future use if we need to recalculate totals
            // Currently, totals are calculated on-the-fly
            return await Task.FromResult(true);
        }

        // Order Search and Filtering
        public async Task<IEnumerable<HoaDon>> GetOrdersByStatusAsync(string status)
        {
            return await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHoaDons)
                .Where(h => h.TrangThai == status)
                .OrderByDescending(h => h.NgayLap)
                .ToListAsync();
        }

        public async Task<IEnumerable<HoaDon>> GetOrdersByDateAsync(DateTime date)
        {
            var startDate = date.Date;
            var endDate = startDate.AddDays(1);

            return await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHoaDons)
                .Where(h => h.NgayLap >= startDate && h.NgayLap < endDate)
                .OrderByDescending(h => h.NgayLap)
                .ToListAsync();
        }

        public async Task<IEnumerable<HoaDon>> GetOrdersByTableAsync(int tableId)
        {
            return await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHoaDons)
                .Where(h => h.MaBan == tableId)
                .OrderByDescending(h => h.NgayLap)
                .ToListAsync();
        }

        public async Task<IEnumerable<HoaDon>> GetOrdersByEmployeeAsync(int employeeId)
        {
            return await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHoaDons)
                .Where(h => h.MaNV == employeeId)
                .OrderByDescending(h => h.NgayLap)
                .ToListAsync();
        }

        public async Task<IEnumerable<HoaDon>> GetOrdersByCustomerAsync(int customerId)
        {
            return await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHoaDons)
                .Where(h => h.MaKhachHang == customerId)
                .OrderByDescending(h => h.NgayLap)
                .ToListAsync();
        }

        // Order Management Views
        public async Task<IEnumerable<OrderListViewModel>> GetOrdersForListAsync()
        {
            var orders = await GetAllOrdersAsync();
            return orders.Select(MapToOrderListViewModel);
        }

        public async Task<OrderDetailsViewModel?> GetOrderDetailsAsync(int id)
        {
            var order = await GetOrderByIdAsync(id);
            if (order == null)
            {
                return null;
            }

            return MapToOrderDetailsViewModel(order);
        }

        public async Task<OrderStatsViewModel> GetOrderStatsAsync()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var totalOrders = await _context.HoaDons.CountAsync();
            var todayOrders = await _context.HoaDons.CountAsync(h => h.NgayLap >= today && h.NgayLap < tomorrow);
            var activeOrders = await _context.HoaDons.CountAsync(h => h.TrangThai == "Đang phục vụ");
            var completedOrders = await _context.HoaDons.CountAsync(h => h.TrangThai == "Đã thanh toán");
            var cancelledOrders = await _context.HoaDons.CountAsync(h => h.TrangThai == "Đã hủy");

            var todayRevenue = await _context.HoaDons
                .Where(h => h.NgayLap >= today && h.NgayLap < tomorrow && h.TrangThai == "Đã thanh toán")
                .Include(h => h.ChiTietHoaDons)
                .SelectMany(h => h.ChiTietHoaDons)
                .SumAsync(ct => ct.SoLuong * ct.DonGia);

            var totalRevenue = await _context.HoaDons
                .Where(h => h.TrangThai == "Đã thanh toán")
                .Include(h => h.ChiTietHoaDons)
                .SelectMany(h => h.ChiTietHoaDons)
                .SumAsync(ct => ct.SoLuong * ct.DonGia);

            var averageOrderValue = completedOrders > 0 ? totalRevenue / completedOrders : 0;

            return new OrderStatsViewModel
            {
                TotalOrders = totalOrders,
                TodayOrders = todayOrders,
                ActiveOrders = activeOrders,
                CompletedOrders = completedOrders,
                CancelledOrders = cancelledOrders,
                TodayRevenue = todayRevenue,
                TotalRevenue = totalRevenue,
                AverageOrderValue = averageOrderValue
            };
        }

        public async Task<IEnumerable<OrderListViewModel>> GetTodayOrdersAsync()
        {
            var orders = await GetOrdersByDateAsync(DateTime.Today);
            return orders.Select(MapToOrderListViewModel);
        }

        public async Task<IEnumerable<OrderListViewModel>> GetActiveOrdersAsync()
        {
            var orders = await GetOrdersByStatusAsync("Đang phục vụ");
            return orders.Select(MapToOrderListViewModel);
        }

        // Table Integration
        public async Task<HoaDon?> GetActiveOrderForTableAsync(int tableId)
        {
            return await _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHoaDons)
                    .ThenInclude(ct => ct.MonAn)
                .FirstOrDefaultAsync(h => h.MaBan == tableId && 
                    (h.TrangThai == "Đang phục vụ" || h.TrangThai == "Hoàn thành"));
        }

        public async Task<bool> AssignOrderToTableAsync(int orderId, int tableId)
        {
            try
            {
                var order = await _context.HoaDons.FindAsync(orderId);
                var table = await _context.Bans.FindAsync(tableId);

                if (order == null || table == null || table.TrangThai != "Trống")
                {
                    return false;
                }

                // Release old table if exists
                if (order.MaBan.HasValue)
                {
                    var oldTable = await _context.Bans.FindAsync(order.MaBan.Value);
                    if (oldTable != null)
                    {
                        oldTable.TrangThai = "Trống";
                    }
                }

                // Assign new table
                order.MaBan = tableId;
                table.TrangThai = "Đang dùng";

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ReleaseTableFromOrderAsync(int orderId)
        {
            try
            {
                var order = await _context.HoaDons.FindAsync(orderId);
                if (order?.MaBan == null)
                {
                    return false;
                }

                var table = await _context.Bans.FindAsync(order.MaBan.Value);
                if (table != null)
                {
                    table.TrangThai = "Trống";
                }

                order.MaBan = null;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Employee Integration
        public async Task<bool> AssignOrderToEmployeeAsync(int orderId, int employeeId)
        {
            try
            {
                var order = await _context.HoaDons.FindAsync(orderId);
                var employee = await _context.NhanViens.FindAsync(employeeId);

                if (order == null || employee == null)
                {
                    return false;
                }

                order.MaNV = employeeId;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<HoaDon>> GetEmployeeOrdersAsync(int employeeId, DateTime? date = null)
        {
            var query = _context.HoaDons
                .Include(h => h.Ban)
                .Include(h => h.KhachHang)
                .Include(h => h.NhanVien)
                .Include(h => h.ChiTietHoaDons)
                .Where(h => h.MaNV == employeeId);

            if (date.HasValue)
            {
                var startDate = date.Value.Date;
                var endDate = startDate.AddDays(1);
                query = query.Where(h => h.NgayLap >= startDate && h.NgayLap < endDate);
            }

            return await query.OrderByDescending(h => h.NgayLap).ToListAsync();
        }

        // Payment Processing
        public async Task<bool> CanProcessPaymentAsync(int orderId)
        {
            var order = await _context.HoaDons
                .Include(h => h.ChiTietHoaDons)
                .FirstOrDefaultAsync(h => h.MaHoaDon == orderId);

            return order != null && 
                   order.TrangThai != "Đã thanh toán" && 
                   order.TrangThai != "Đã hủy" &&
                   order.ChiTietHoaDons.Any();
        }

        public async Task<PaymentSummaryViewModel?> GetPaymentSummaryAsync(int orderId)
        {
            var order = await GetOrderByIdAsync(orderId);
            if (order == null)
            {
                return null;
            }

            var items = order.ChiTietHoaDons.Select(ct => new OrderItemSummaryViewModel
            {
                TenMon = ct.MonAn?.TenMon ?? "",
                SoLuong = ct.SoLuong,
                DonGia = ct.DonGia,
                ThanhTien = ct.SoLuong * ct.DonGia
            }).ToList();

            var subTotal = items.Sum(i => i.ThanhTien);
            var taxAmount = subTotal * 0.1m; // 10% tax
            var serviceCharge = subTotal * 0.05m; // 5% service charge
            var totalAmount = subTotal + taxAmount + serviceCharge;

            return new PaymentSummaryViewModel
            {
                MaHoaDon = orderId,
                TenBan = order.Ban?.TenBan ?? "",
                TenKhachHang = order.KhachHang?.TenKhachHang,
                NgayLap = order.NgayLap,
                SubTotal = subTotal,
                TaxAmount = taxAmount,
                ServiceCharge = serviceCharge,
                DiscountAmount = 0,
                TotalAmount = totalAmount,
                Items = items
            };
        }

        public async Task<bool> ValidateOrderForPaymentAsync(int orderId)
        {
            return await CanProcessPaymentAsync(orderId);
        }

        // Helper methods
        private OrderListViewModel MapToOrderListViewModel(HoaDon order)
        {
            var duration = DateTime.Now - order.NgayLap;
            var total = order.ChiTietHoaDons.Sum(ct => ct.SoLuong * ct.DonGia);
            var itemCount = order.ChiTietHoaDons.Sum(ct => ct.SoLuong);

            var (statusColor, statusIcon) = GetStatusDisplay(order.TrangThai);

            return new OrderListViewModel
            {
                MaHoaDon = order.MaHoaDon,
                TenBan = order.Ban?.TenBan ?? "",
                TenKhachHang = order.KhachHang?.TenKhachHang,
                TenNhanVien = order.NhanVien?.TenNV,
                NgayLap = order.NgayLap,
                TrangThai = order.TrangThai,
                StatusColor = statusColor,
                StatusIcon = statusIcon,
                TongTien = total,
                SoMonAn = itemCount,
                Duration = duration,
                CanEdit = order.TrangThai == "Đang phục vụ" || order.TrangThai == "Chưa thanh toán",
                CanCancel = order.TrangThai == "Đang phục vụ" || order.TrangThai == "Hoàn thành" || order.TrangThai == "Chưa thanh toán",
                CanComplete = order.TrangThai == "Đang phục vụ",
                CanProcessPayment = order.TrangThai == "Hoàn thành"
            };
        }

        private OrderDetailsViewModel MapToOrderDetailsViewModel(HoaDon order)
        {
            var duration = DateTime.Now - order.NgayLap;
            var total = order.ChiTietHoaDons.Sum(ct => ct.SoLuong * ct.DonGia);
            var itemCount = order.ChiTietHoaDons.Sum(ct => ct.SoLuong);

            var (statusColor, statusIcon) = GetStatusDisplay(order.TrangThai);

            var items = order.ChiTietHoaDons.Select(ct => new OrderItemViewModel
            {
                MaCTHD = ct.MaCTHD,
                MaMon = ct.MaMon,
                TenMon = ct.MonAn?.TenMon ?? "",
                SoLuong = ct.SoLuong,
                DonGia = ct.DonGia,
                CanEdit = order.TrangThai == "Đang phục vụ",
                CanRemove = order.TrangThai == "Đang phục vụ"
            }).ToList();

            // Find associated reservation for pre-orders
            DatBan? reservation = null;
            if (order.MaBan.HasValue && order.MaKhachHang.HasValue)
            {
                reservation = _context.DatBans
                    .Where(d => d.MaBan == order.MaBan.Value && 
                               d.MaKhachHang == order.MaKhachHang.Value &&
                               (d.TrangThai == "Chờ" || d.TrangThai == "Đã đặt") &&
                               d.NgayDat.Date == order.NgayLap.Date)
                    .OrderByDescending(d => d.MaDatBan)
                    .FirstOrDefault();
            }

            return new OrderDetailsViewModel
            {
                MaHoaDon = order.MaHoaDon,
                MaBan = order.MaBan ?? 0,
                TenBan = order.Ban?.TenBan ?? "",
                MaKhachHang = order.MaKhachHang,
                TenKhachHang = order.KhachHang?.TenKhachHang,
                SoDienThoai = order.KhachHang?.SoDienThoai,
                MaNhanVien = order.MaNV,
                TenNhanVien = order.NhanVien?.TenNV,
                NgayLap = order.NgayLap,
                TrangThai = order.TrangThai,
                StatusColor = statusColor,
                StatusIcon = statusIcon,
                TongTien = total,
                SoMonAn = itemCount,
                Duration = duration,
                CanEdit = order.TrangThai == "Đang phục vụ" || order.TrangThai == "Chưa thanh toán",
                CanCancel = order.TrangThai == "Đang phục vụ" || order.TrangThai == "Hoàn thành" || order.TrangThai == "Chưa thanh toán",
                CanComplete = order.TrangThai == "Đang phục vụ",
                CanProcessPayment = order.TrangThai == "Hoàn thành",
                AvailableStatuses = GetAvailableStatuses(order.TrangThai),
                Items = items,
                // Reservation info
                MaDatBan = reservation?.MaDatBan,
                NgayDat = reservation?.NgayDat,
                ThoiGianDat = reservation?.ThoiGianDat,
                SoNguoi = reservation?.SoNguoi
            };
        }

        private (string color, string icon) GetStatusDisplay(string status)
        {
            return status switch
            {
                "Đang phục vụ" => ("warning", "clock"),
                "Hoàn thành" => ("success", "check-circle"),
                "Đã thanh toán" => ("primary", "credit-card"),
                "Đã hủy" => ("danger", "x-circle"),
                _ => ("secondary", "question-circle")
            };
        }

        private List<string> GetAvailableStatuses(string currentStatus)
        {
            return currentStatus switch
            {
                "Chưa thanh toán" => new List<string> { "Đang phục vụ", "Đã hủy" },
                "Đang phục vụ" => new List<string> { "Hoàn thành", "Đã hủy" },
                "Hoàn thành" => new List<string> { "Đã thanh toán", "Đang phục vụ" },
                _ => new List<string>()
            };
        }
    }
}