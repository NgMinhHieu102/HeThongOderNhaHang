using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public class TableService : ITableService
    {
        private readonly RestaurantDbContext _context;

        public TableService(RestaurantDbContext context)
        {
            _context = context;
        }

        #region Table Operations

        public async Task<IEnumerable<Ban>> GetAllTablesAsync()
        {
            return await _context.Bans
                .Include(b => b.HoaDons)
                .Include(b => b.DatBans)
                .OrderBy(b => b.TenBan)
                .ToListAsync();
        }

        public async Task<Ban?> GetTableByIdAsync(int id)
        {
            return await _context.Bans
                .Include(b => b.HoaDons)
                .Include(b => b.DatBans)
                .FirstOrDefaultAsync(b => b.MaBan == id);
        }

        public async Task<bool> CreateTableAsync(CreateTableViewModel model)
        {
            try
            {
                // Check if table name already exists
                if (await TableExistsAsync(model.TenBan))
                {
                    return false;
                }

                var table = new Ban
                {
                    TenBan = model.TenBan.Trim(),
                    TrangThai = "Trống"
                };

                _context.Bans.Add(table);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateTableAsync(int id, UpdateTableViewModel model)
        {
            try
            {
                var table = await _context.Bans.FindAsync(id);
                if (table == null)
                {
                    return false;
                }

                // Check if new name already exists (excluding current table)
                if (await TableExistsAsync(model.TenBan, id))
                {
                    return false;
                }

                table.TenBan = model.TenBan.Trim();
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteTableAsync(int id)
        {
            try
            {
                var table = await _context.Bans
                    .Include(b => b.HoaDons)
                    .Include(b => b.DatBans)
                    .FirstOrDefaultAsync(b => b.MaBan == id);

                if (table == null)
                {
                    return false;
                }

                // Check if table has orders or reservations
                if (table.HoaDons.Any() || table.DatBans.Any())
                {
                    return false; // Cannot delete table with history
                }

                _context.Bans.Remove(table);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> TableExistsAsync(string name, int? excludeId = null)
        {
            var query = _context.Bans.Where(b => b.TenBan.ToLower() == name.ToLower().Trim());
            
            if (excludeId.HasValue)
            {
                query = query.Where(b => b.MaBan != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        #endregion

        #region Table Status Management

        public async Task<bool> UpdateTableStatusAsync(int id, string status)
        {
            try
            {
                var table = await _context.Bans.FindAsync(id);
                if (table == null)
                {
                    return false;
                }

                // Validate status
                var validStatuses = new[] { "Trống", "Đang dùng", "Đặt trước" };
                if (!validStatuses.Contains(status))
                {
                    return false;
                }

                table.TrangThai = status;
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<Ban>> GetTablesByStatusAsync(string status)
        {
            return await _context.Bans
                .Where(b => b.TrangThai == status)
                .OrderBy(b => b.TenBan)
                .ToListAsync();
        }

        public async Task<TableStatusSummaryViewModel> GetTableStatusSummaryAsync()
        {
            var tables = await _context.Bans
                .Include(b => b.HoaDons.Where(h => h.TrangThai == "Chưa thanh toán"))
                .Include(b => b.DatBans.Where(d => d.TrangThai == "Chờ" || d.TrangThai == "Đã đặt"))
                .ToListAsync();
            
            var emptyCount = 0;
            var occupiedCount = 0;
            var reservedCount = 0;
            
            foreach (var table in tables)
            {
                var status = DetermineTableStatus(table);
                switch (status)
                {
                    case "Trống":
                        emptyCount++;
                        break;
                    case "Đang dùng":
                        occupiedCount++;
                        break;
                    case "Đặt trước":
                        reservedCount++;
                        break;
                }
            }
            
            return new TableStatusSummaryViewModel
            {
                TotalTables = tables.Count,
                EmptyTables = emptyCount,
                OccupiedTables = occupiedCount,
                ReservedTables = reservedCount
            };
        }

        #endregion

        #region Table Availability

        public async Task<IEnumerable<Ban>> GetAvailableTablesAsync()
        {
            return await _context.Bans
                .Where(b => b.TrangThai == "Trống")
                .OrderBy(b => b.TenBan)
                .ToListAsync();
        }

        public async Task<bool> IsTableAvailableAsync(int id)
        {
            var table = await _context.Bans.FindAsync(id);
            return table != null && table.TrangThai == "Trống";
        }

        public async Task<bool> ReserveTableAsync(int id)
        {
            return await UpdateTableStatusAsync(id, "Đặt trước");
        }

        public async Task<bool> OccupyTableAsync(int id)
        {
            return await UpdateTableStatusAsync(id, "Đang dùng");
        }

        public async Task<bool> FreeTableAsync(int id)
        {
            return await UpdateTableStatusAsync(id, "Trống");
        }

        #endregion

        #region Table Details and Lists

        public async Task<TableDetailsViewModel?> GetTableDetailsAsync(int id)
        {
            var table = await _context.Bans
                .Include(b => b.HoaDons.Where(h => h.TrangThai == "Chưa thanh toán"))
                .Include(b => b.DatBans.Where(d => d.TrangThai != "Đã hủy"))
                .FirstOrDefaultAsync(b => b.MaBan == id);

            if (table == null)
            {
                return null;
            }

            return new TableDetailsViewModel
            {
                MaBan = table.MaBan,
                TenBan = table.TenBan,
                TrangThai = table.TrangThai,
                StatusColor = GetStatusColor(table.TrangThai),
                StatusIcon = GetStatusIcon(table.TrangThai),
                CurrentOrders = table.HoaDons.Count,
                ActiveReservations = table.DatBans.Count(d => d.TrangThai == "Đã đặt"),
                TotalOrdersHistory = await _context.HoaDons.CountAsync(h => h.MaBan == id),
                CanChangeStatus = CanChangeStatus(table.TrangThai),
                AvailableStatuses = GetAvailableStatuses(table.TrangThai)
            };
        }

        public async Task<IEnumerable<TableListViewModel>> GetTablesForListAsync()
        {
            var tables = await _context.Bans
                .Include(b => b.HoaDons.Where(h => h.TrangThai == "Chưa thanh toán" || h.TrangThai == "Đang phục vụ"))
                .Include(b => b.DatBans.Where(d => d.TrangThai == "Chờ" || d.TrangThai == "Đã đặt"))
                .OrderBy(b => b.TenBan)
                .ToListAsync();

            return tables.Select(t => new TableListViewModel
            {
                MaBan = t.MaBan,
                TenBan = t.TenBan,
                TrangThai = DetermineTableStatus(t),
                StatusColor = GetStatusColor(DetermineTableStatus(t)),
                StatusIcon = GetStatusIcon(DetermineTableStatus(t)),
                CurrentOrders = t.HoaDons.Count,
                ActiveReservations = t.DatBans.Count,
                CanDelete = !t.HoaDons.Any() && !t.DatBans.Any(),
                LastUpdated = DateTime.Now // In real app, you'd track this
            }).ToList();
        }

        private static string DetermineTableStatus(Ban table)
        {
            // Check if table has active orders being served (customer is currently at the table)
            if (table.HoaDons.Any(h => h.TrangThai == "Đang phục vụ"))
            {
                return "Đang dùng";
            }
            
            // Check if table has reservations (including pre-orders with "Chưa thanh toán" status)
            // Pre-orders are orders placed in advance, customer hasn't arrived yet
            if (table.DatBans.Any(d => d.TrangThai == "Chờ" || d.TrangThai == "Đã đặt"))
            {
                return "Đặt trước";
            }
            
            // Check if table has unpaid orders without reservation (walk-in customers)
            if (table.HoaDons.Any(h => h.TrangThai == "Chưa thanh toán"))
            {
                return "Đang dùng";
            }
            
            return "Trống";
        }

        #endregion

        #region Helper Methods

        private static string GetStatusColor(string status)
        {
            return status switch
            {
                "Trống" => "success",
                "Đang dùng" => "danger",
                "Đặt trước" => "warning",
                _ => "secondary"
            };
        }

        private static string GetStatusIcon(string status)
        {
            return status switch
            {
                "Trống" => "fas fa-check-circle",
                "Đang dùng" => "fas fa-utensils",
                "Đặt trước" => "fas fa-clock",
                _ => "fas fa-question-circle"
            };
        }

        private static bool CanChangeStatus(string currentStatus)
        {
            // Business logic for status transitions
            return true; // For now, allow all transitions
        }

        private static List<string> GetAvailableStatuses(string currentStatus)
        {
            return currentStatus switch
            {
                "Trống" => new List<string> { "Đang dùng", "Đặt trước" },
                "Đang dùng" => new List<string> { "Trống" },
                "Đặt trước" => new List<string> { "Trống", "Đang dùng" },
                _ => new List<string> { "Trống", "Đang dùng", "Đặt trước" }
            };
        }

        #endregion

        #region Cancel Reservations

        public async Task<bool> CancelTableReservationsAsync(int tableId)
        {
            try
            {
                var reservations = await _context.DatBans
                    .Where(d => d.MaBan == tableId && (d.TrangThai == "Chờ" || d.TrangThai == "Đã đặt"))
                    .ToListAsync();

                if (!reservations.Any())
                {
                    return false;
                }

                foreach (var reservation in reservations)
                {
                    reservation.TrangThai = "Đã hủy";
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion
    }
}