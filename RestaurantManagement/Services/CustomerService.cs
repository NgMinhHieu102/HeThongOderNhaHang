using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly RestaurantDbContext _context;

        public CustomerService(RestaurantDbContext context)
        {
            _context = context;
        }

        #region Customer CRUD Operations

        public async Task<IEnumerable<KhachHang>> GetAllCustomersAsync()
        {
            return await _context.KhachHangs
                .Include(k => k.DatBans)
                .OrderBy(k => k.TenKhachHang)
                .ToListAsync();
        }

        public async Task<KhachHang?> GetCustomerByIdAsync(int id)
        {
            return await _context.KhachHangs
                .Include(k => k.DatBans)
                    .ThenInclude(d => d.Ban)
                .FirstOrDefaultAsync(k => k.MaKhachHang == id);
        }

        public async Task<KhachHang?> GetCustomerByPhoneAsync(string phone)
        {
            return await _context.KhachHangs
                .Include(k => k.DatBans)
                .FirstOrDefaultAsync(k => k.SoDienThoai == phone.Trim());
        }

        public async Task<bool> CreateCustomerAsync(CreateCustomerViewModel model)
        {
            try
            {
                // Check if phone number already exists
                if (await CustomerExistsAsync(model.SoDienThoai))
                {
                    return false;
                }

                var customer = new KhachHang
                {
                    TenKhachHang = model.TenKhachHang.Trim(),
                    SoDienThoai = model.SoDienThoai.Trim(),
                    DiaChi = model.DiaChi?.Trim(),
                    Email = model.Email?.Trim(),
                    NgayTao = DateTime.Now
                };

                _context.KhachHangs.Add(customer);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateCustomerAsync(int id, UpdateCustomerViewModel model)
        {
            try
            {
                var customer = await _context.KhachHangs.FindAsync(id);
                if (customer == null)
                {
                    return false;
                }

                // Check if new phone number already exists (excluding current customer)
                if (await CustomerExistsAsync(model.SoDienThoai, id))
                {
                    return false;
                }

                customer.TenKhachHang = model.TenKhachHang.Trim();
                customer.SoDienThoai = model.SoDienThoai.Trim();
                customer.DiaChi = model.DiaChi?.Trim();
                customer.Email = model.Email?.Trim();

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteCustomerAsync(int id)
        {
            try
            {
                var customer = await _context.KhachHangs
                    .Include(k => k.DatBans)
                    .FirstOrDefaultAsync(k => k.MaKhachHang == id);

                if (customer == null)
                {
                    return false;
                }

                // Check if customer has reservations
                if (customer.DatBans.Any())
                {
                    return false; // Cannot delete customer with reservation history
                }

                _context.KhachHangs.Remove(customer);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CustomerExistsAsync(string phone, int? excludeId = null)
        {
            var query = _context.KhachHangs.Where(k => k.SoDienThoai == phone.Trim());
            
            if (excludeId.HasValue)
            {
                query = query.Where(k => k.MaKhachHang != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        #endregion

        #region Customer Search and Management

        public async Task<IEnumerable<KhachHang>> SearchCustomersAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllCustomersAsync();
            }

            var term = searchTerm.Trim().ToLower();
            return await _context.KhachHangs
                .Include(k => k.DatBans)
                .Where(k => k.TenKhachHang.ToLower().Contains(term) ||
                           k.SoDienThoai.Contains(term) ||
                           (k.Email != null && k.Email.ToLower().Contains(term)))
                .OrderBy(k => k.TenKhachHang)
                .ToListAsync();
        }

        public async Task<IEnumerable<CustomerListViewModel>> GetCustomersForListAsync()
        {
            var customers = await _context.KhachHangs
                .Include(k => k.DatBans)
                .OrderBy(k => k.TenKhachHang)
                .ToListAsync();

            return customers.Select(k => new CustomerListViewModel
            {
                MaKhachHang = k.MaKhachHang,
                TenKhachHang = k.TenKhachHang,
                SoDienThoai = k.SoDienThoai,
                DiaChi = k.DiaChi,
                Email = k.Email,
                TotalReservations = k.DatBans.Count,
                ActiveReservations = k.DatBans.Count(d => d.TrangThai == "Đã đặt"),
                LastReservation = k.DatBans.OrderByDescending(d => d.NgayDat).FirstOrDefault()?.NgayDat,
                CanDelete = !k.DatBans.Any()
            }).ToList();
        }

        public async Task<CustomerDetailsViewModel?> GetCustomerDetailsAsync(int id)
        {
            var customer = await _context.KhachHangs
                .Include(k => k.DatBans)
                    .ThenInclude(d => d.Ban)
                .FirstOrDefaultAsync(k => k.MaKhachHang == id);

            if (customer == null)
            {
                return null;
            }

            var recentReservations = customer.DatBans
                .OrderByDescending(d => d.NgayDat)
                .Take(10)
                .Select(d => new ReservationSummaryViewModel
                {
                    MaDatBan = d.MaDatBan,
                    TenBan = d.Ban?.TenBan ?? "N/A",
                    NgayDat = d.NgayDat,
                    ThoiGianDat = d.ThoiGianDat,
                    SoNguoi = d.SoNguoi,
                    TrangThai = d.TrangThai,
                    StatusColor = GetReservationStatusColor(d.TrangThai),
                    GhiChu = d.GhiChu
                }).ToList();

            return new CustomerDetailsViewModel
            {
                MaKhachHang = customer.MaKhachHang,
                TenKhachHang = customer.TenKhachHang,
                SoDienThoai = customer.SoDienThoai,
                DiaChi = customer.DiaChi,
                Email = customer.Email,
                TotalReservations = customer.DatBans.Count,
                ActiveReservations = customer.DatBans.Count(d => d.TrangThai == "Đã đặt"),
                CompletedReservations = customer.DatBans.Count(d => d.TrangThai == "Hoàn thành"),
                CancelledReservations = customer.DatBans.Count(d => d.TrangThai == "Đã hủy"),
                LastReservation = customer.DatBans.OrderByDescending(d => d.NgayDat).FirstOrDefault()?.NgayDat,
                NgayTao = customer.NgayTao,
                RecentReservations = recentReservations
            };
        }

        public async Task<CustomerStatsViewModel> GetCustomerStatsAsync()
        {
            var totalCustomers = await _context.KhachHangs.CountAsync();
            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var newCustomersThisMonth = await _context.KhachHangs
                .CountAsync(k => k.NgayTao >= startOfMonth);
            
            var customersWithReservations = await _context.KhachHangs
                .CountAsync(k => k.DatBans.Any());
            
            var activeCustomers = await _context.KhachHangs
                .CountAsync(k => k.DatBans.Any(d => d.TrangThai == "Đã đặt"));

            return new CustomerStatsViewModel
            {
                TotalCustomers = totalCustomers,
                NewCustomersThisMonth = newCustomersThisMonth,
                ActiveCustomers = activeCustomers,
                CustomersWithReservations = customersWithReservations
            };
        }

        #endregion

        #region Customer Validation

        public async Task<bool> IsPhoneNumberUniqueAsync(string phone, int? excludeId = null)
        {
            return !await CustomerExistsAsync(phone, excludeId);
        }

        public async Task<bool> CanDeleteCustomerAsync(int id)
        {
            var customer = await _context.KhachHangs
                .Include(k => k.DatBans)
                .FirstOrDefaultAsync(k => k.MaKhachHang == id);

            return customer != null && !customer.DatBans.Any();
        }

        #endregion

        #region Helper Methods

        private static string GetReservationStatusColor(string status)
        {
            return status switch
            {
                "Chờ" => "warning",
                "Đã đặt" => "success",
                "Hoàn thành" => "info",
                "Đã hủy" => "danger",
                _ => "secondary"
            };
        }

        #endregion
    }
}