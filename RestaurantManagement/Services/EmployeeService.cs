using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace RestaurantManagement.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly RestaurantDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EmployeeService(RestaurantDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        private string GetCurrentUserName()
        {
            return _httpContextAccessor.HttpContext?.Session.GetString("UserName") ?? "System";
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        // Employee CRUD Operations
        public async Task<IEnumerable<NhanVien>> GetAllEmployeesAsync()
        {
            return await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .OrderBy(nv => nv.TenNV)
                .ToListAsync();
        }

        public async Task<NhanVien?> GetEmployeeByIdAsync(int id)
        {
            return await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .Include(nv => nv.HoaDons)
                .FirstOrDefaultAsync(nv => nv.MaNV == id);
        }

        public async Task<bool> CreateEmployeeAsync(CreateEmployeeViewModel model)
        {
            try
            {
                var employee = new NhanVien
                {
                    TenNV = model.TenNV,
                    VaiTro = model.VaiTro
                };

                _context.NhanViens.Add(employee);
                await _context.SaveChangesAsync();

                // Create account if requested
                if (model.CreateAccount && !string.IsNullOrEmpty(model.Username) && !string.IsNullOrEmpty(model.Password))
                {
                    var accountModel = new CreateEmployeeAccountViewModel
                    {
                        Username = model.Username,
                        Password = model.Password,
                        Role = model.VaiTro
                    };

                    await CreateEmployeeAccountAsync(employee.MaNV, accountModel);
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateEmployeeAsync(int id, UpdateEmployeeViewModel model)
        {
            try
            {
                var employee = await _context.NhanViens.FindAsync(id);
                if (employee == null)
                {
                    return false;
                }

                employee.TenNV = model.TenNV;
                employee.VaiTro = model.VaiTro;

                // Update account role if employee has an account
                if (employee.TaiKhoanId.HasValue)
                {
                    var account = await _context.TaiKhoans.FindAsync(employee.TaiKhoanId.Value);
                    if (account != null)
                    {
                        account.Role = model.VaiTro;
                    }
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            try
            {
                var employee = await _context.NhanViens
                    .Include(nv => nv.TaiKhoan)
                    .Include(nv => nv.HoaDons)
                    .FirstOrDefaultAsync(nv => nv.MaNV == id);

                if (employee == null)
                {
                    return false;
                }

                // Check if employee has orders
                if (employee.HoaDons.Any())
                {
                    return false; // Cannot delete employee with orders
                }

                // Delete associated account first
                if (employee.TaiKhoan != null)
                {
                    _context.TaiKhoans.Remove(employee.TaiKhoan);
                }

                _context.NhanViens.Remove(employee);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Employee Account Management
        public async Task<bool> CreateEmployeeAccountAsync(int employeeId, CreateEmployeeAccountViewModel model)
        {
            try
            {
                var employee = await _context.NhanViens.FindAsync(employeeId);
                if (employee == null || employee.TaiKhoanId.HasValue)
                {
                    return false; // Employee not found or already has account
                }

                // Check username availability
                var existingAccount = await _context.TaiKhoans
                    .FirstOrDefaultAsync(tk => tk.Username == model.Username);
                if (existingAccount != null)
                {
                    return false; // Username already exists
                }

                var account = new TaiKhoan
                {
                    Username = model.Username,
                    Password = HashPassword(model.Password),
                    Role = model.Role,
                    TrangThai = "Hoạt động"
                };

                _context.TaiKhoans.Add(account);
                await _context.SaveChangesAsync();

                // Link account to employee
                employee.TaiKhoanId = account.Id;
                await _context.SaveChangesAsync();

                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateEmployeeAccountAsync(int employeeId, UpdateEmployeeAccountViewModel model)
        {
            try
            {
                var employee = await _context.NhanViens
                    .Include(nv => nv.TaiKhoan)
                    .FirstOrDefaultAsync(nv => nv.MaNV == employeeId);

                if (employee?.TaiKhoan == null)
                {
                    return false;
                }

                // Check username availability (excluding current account)
                var existingAccount = await _context.TaiKhoans
                    .FirstOrDefaultAsync(tk => tk.Username == model.Username && tk.Id != employee.TaiKhoan.Id);
                if (existingAccount != null)
                {
                    return false;
                }

                employee.TaiKhoan.Username = model.Username;
                employee.TaiKhoan.Role = model.Role;
                employee.TaiKhoan.TrangThai = model.TrangThai;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeactivateEmployeeAccountAsync(int employeeId)
        {
            try
            {
                var employee = await _context.NhanViens
                    .Include(nv => nv.TaiKhoan)
                    .FirstOrDefaultAsync(nv => nv.MaNV == employeeId);

                if (employee?.TaiKhoan == null)
                {
                    return false;
                }

                employee.TaiKhoan.TrangThai = "Vô hiệu hóa";
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ActivateEmployeeAccountAsync(int employeeId)
        {
            try
            {
                var employee = await _context.NhanViens
                    .Include(nv => nv.TaiKhoan)
                    .FirstOrDefaultAsync(nv => nv.MaNV == employeeId);

                if (employee?.TaiKhoan == null)
                {
                    return false;
                }

                employee.TaiKhoan.TrangThai = "Hoạt động";
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ResetEmployeePasswordAsync(int employeeId, string newPassword)
        {
            try
            {
                var employee = await _context.NhanViens
                    .Include(nv => nv.TaiKhoan)
                    .FirstOrDefaultAsync(nv => nv.MaNV == employeeId);

                if (employee?.TaiKhoan == null)
                {
                    return false;
                }

                employee.TaiKhoan.Password = HashPassword(newPassword);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Employee Search and Filtering
        public async Task<IEnumerable<NhanVien>> GetEmployeesByRoleAsync(string role)
        {
            return await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .Where(nv => nv.VaiTro == role)
                .OrderBy(nv => nv.TenNV)
                .ToListAsync();
        }

        public async Task<IEnumerable<NhanVien>> GetActiveEmployeesAsync()
        {
            return await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .Where(nv => nv.TaiKhoan == null || nv.TaiKhoan.TrangThai == "Hoạt động")
                .OrderBy(nv => nv.TenNV)
                .ToListAsync();
        }

        public async Task<IEnumerable<NhanVien>> GetInactiveEmployeesAsync()
        {
            return await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .Where(nv => nv.TaiKhoan != null && nv.TaiKhoan.TrangThai != "Hoạt động")
                .OrderBy(nv => nv.TenNV)
                .ToListAsync();
        }

        public async Task<IEnumerable<NhanVien>> SearchEmployeesAsync(string searchTerm)
        {
            return await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .Where(nv => nv.TenNV.Contains(searchTerm) ||
                           nv.VaiTro.Contains(searchTerm) ||
                           (nv.TaiKhoan != null && nv.TaiKhoan.Username.Contains(searchTerm)))
                .OrderBy(nv => nv.TenNV)
                .ToListAsync();
        }

        // Employee Management Views
        public async Task<IEnumerable<EmployeeListViewModel>> GetEmployeesForListAsync()
        {
            var employees = await GetAllEmployeesAsync();
            var result = new List<EmployeeListViewModel>();

            foreach (var employee in employees)
            {
                var orderStats = await GetEmployeeOrderStatsAsync(employee.MaNV);
                result.Add(MapToEmployeeListViewModel(employee, orderStats.totalOrders, orderStats.totalRevenue));
            }

            return result;
        }

        public async Task<EmployeeDetailsViewModel?> GetEmployeeDetailsAsync(int id)
        {
            var employee = await GetEmployeeByIdAsync(id);
            if (employee == null)
            {
                return null;
            }

            var orderStats = await GetEmployeeOrderStatsAsync(id);
            var monthlyStats = await GetEmployeeMonthlyStatsAsync(id);

            return MapToEmployeeDetailsViewModel(employee, orderStats, monthlyStats);
        }

        public async Task<EmployeeStatsViewModel> GetEmployeeStatsAsync()
        {
            var totalEmployees = await _context.NhanViens.CountAsync();
            var activeEmployees = await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .CountAsync(nv => nv.TaiKhoan == null || nv.TaiKhoan.TrangThai == "Hoạt động");
            var inactiveEmployees = totalEmployees - activeEmployees;
            var employeesWithAccounts = await _context.NhanViens.CountAsync(nv => nv.TaiKhoanId.HasValue);
            var employeesWithoutAccounts = totalEmployees - employeesWithAccounts;
            var adminCount = await _context.NhanViens.CountAsync(nv => nv.VaiTro == "Admin");
            var staffCount = await _context.NhanViens.CountAsync(nv => nv.VaiTro == "NhanVien");

            // For this simplified version, we'll use creation date as hire date
            var thisMonth = DateTime.Now.AddDays(-30);
            var newEmployeesThisMonth = await _context.NhanViens.CountAsync(nv => nv.MaNV > 0); // Simplified

            var averageWorkDays = 30.0; // Simplified calculation

            return new EmployeeStatsViewModel
            {
                TotalEmployees = totalEmployees,
                ActiveEmployees = activeEmployees,
                InactiveEmployees = inactiveEmployees,
                EmployeesWithAccounts = employeesWithAccounts,
                EmployeesWithoutAccounts = employeesWithoutAccounts,
                AdminCount = adminCount,
                StaffCount = staffCount,
                NewEmployeesThisMonth = 0, // Simplified
                AverageWorkDays = averageWorkDays
            };
        }

        // Employee Account Validation
        public async Task<bool> IsUsernameAvailableAsync(string username, int? excludeEmployeeId = null)
        {
            var query = _context.TaiKhoans.Where(tk => tk.Username == username);
            
            if (excludeEmployeeId.HasValue)
            {
                var employee = await _context.NhanViens.FindAsync(excludeEmployeeId.Value);
                if (employee?.TaiKhoanId.HasValue == true)
                {
                    query = query.Where(tk => tk.Id != employee.TaiKhoanId.Value);
                }
            }

            return !await query.AnyAsync();
        }

        public async Task<bool> ValidateEmployeeDataAsync(CreateEmployeeViewModel model)
        {
            // Check if creating account and username is provided
            if (model.CreateAccount && !string.IsNullOrEmpty(model.Username))
            {
                return await IsUsernameAvailableAsync(model.Username);
            }

            return true;
        }

        public async Task<bool> ValidateEmployeeUpdateAsync(int id, UpdateEmployeeViewModel model)
        {
            // Basic validation - can be extended
            return await Task.FromResult(true);
        }

        // Employee Role Management
        public async Task<bool> UpdateEmployeeRoleAsync(int id, string role)
        {
            try
            {
                var employee = await _context.NhanViens
                    .Include(nv => nv.TaiKhoan)
                    .FirstOrDefaultAsync(nv => nv.MaNV == id);

                if (employee == null)
                {
                    return false;
                }

                employee.VaiTro = role;

                // Update account role if exists
                if (employee.TaiKhoan != null)
                {
                    employee.TaiKhoan.Role = role;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IEnumerable<string>> GetAvailableRolesAsync()
        {
            return await Task.FromResult(new[] { "Admin", "NhanVien" });
        }

        public async Task<bool> CanAssignRoleAsync(string role)
        {
            var availableRoles = await GetAvailableRolesAsync();
            return availableRoles.Contains(role);
        }

        // Employee Performance and Activity
        public async Task<IEnumerable<EmployeePerformanceViewModel>> GetEmployeePerformanceAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            var employees = await GetAllEmployeesAsync();
            var result = new List<EmployeePerformanceViewModel>();

            foreach (var employee in employees)
            {
                var stats = await GetEmployeeOrderStatsAsync(employee.MaNV, fromDate, toDate);
                var performance = new EmployeePerformanceViewModel
                {
                    MaNV = employee.MaNV,
                    TenNV = employee.TenNV,
                    VaiTro = employee.VaiTro,
                    TotalOrders = stats.totalOrders,
                    TotalRevenue = stats.totalRevenue,
                    OrdersThisPeriod = stats.totalOrders,
                    RevenueThisPeriod = stats.totalRevenue,
                    AverageOrderValue = stats.totalOrders > 0 ? (double)stats.totalRevenue / stats.totalOrders : 0,
                    WorkDays = 30, // Simplified
                    PerformanceRating = GetPerformanceRating(stats.totalOrders, stats.totalRevenue),
                    RatingColor = GetPerformanceColor(stats.totalOrders, stats.totalRevenue)
                };

                result.Add(performance);
            }

            return result.OrderByDescending(p => p.TotalRevenue);
        }

        public async Task<EmployeeActivityViewModel?> GetEmployeeActivityAsync(int employeeId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var employee = await GetEmployeeByIdAsync(employeeId);
            if (employee == null)
            {
                return null;
            }

            var stats = await GetEmployeeOrderStatsAsync(employeeId, fromDate, toDate);

            return new EmployeeActivityViewModel
            {
                MaNV = employeeId,
                TenNV = employee.TenNV,
                FromDate = fromDate ?? DateTime.Now.AddDays(-30),
                ToDate = toDate ?? DateTime.Now,
                TotalOrders = stats.totalOrders,
                TotalRevenue = stats.totalRevenue,
                CompletedOrders = stats.completedOrders,
                CancelledOrders = stats.cancelledOrders,
                AverageOrderValue = stats.totalOrders > 0 ? (double)stats.totalRevenue / stats.totalOrders : 0,
                BestDay = 1,
                BestDayRevenue = stats.totalRevenue,
                DailyActivities = new List<DailyActivityViewModel>() // Simplified
            };
        }

        // Employee Account Status Management
        public async Task<bool> IsEmployeeActiveAsync(int employeeId)
        {
            var employee = await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .FirstOrDefaultAsync(nv => nv.MaNV == employeeId);

            return employee?.TaiKhoan?.TrangThai == "Hoạt động" || employee?.TaiKhoan == null;
        }

        public async Task<bool> HasEmployeeAccountAsync(int employeeId)
        {
            var employee = await _context.NhanViens.FindAsync(employeeId);
            return employee?.TaiKhoanId.HasValue == true;
        }

        public async Task<TaiKhoan?> GetEmployeeAccountAsync(int employeeId)
        {
            var employee = await _context.NhanViens
                .Include(nv => nv.TaiKhoan)
                .FirstOrDefaultAsync(nv => nv.MaNV == employeeId);

            return employee?.TaiKhoan;
        }

        // Employee Work Schedule (Basic implementation)
        public async Task<IEnumerable<EmployeeWorkScheduleViewModel>> GetEmployeeSchedulesAsync(DateTime? date = null)
        {
            var employees = await GetAllEmployeesAsync();
            var targetDate = date ?? DateTime.Today;

            return employees.Select(emp => new EmployeeWorkScheduleViewModel
            {
                MaNV = emp.MaNV,
                TenNV = emp.TenNV,
                VaiTro = emp.VaiTro,
                Date = targetDate,
                StartTime = new TimeSpan(8, 0, 0), // Default 8 AM
                EndTime = new TimeSpan(17, 0, 0), // Default 5 PM
                Status = "Làm việc",
                IsWorking = true
            });
        }

        public async Task<bool> UpdateEmployeeScheduleAsync(int employeeId, EmployeeScheduleUpdateViewModel model)
        {
            // This is a simplified implementation
            // In a real application, you would have a separate Schedule table
            return await Task.FromResult(true);
        }

        // Employee Reports
        public async Task<IEnumerable<EmployeeReportViewModel>> GetEmployeeReportAsync(DateTime fromDate, DateTime toDate)
        {
            var employees = await GetAllEmployeesAsync();
            var result = new List<EmployeeReportViewModel>();

            foreach (var employee in employees)
            {
                var stats = await GetEmployeeOrderStatsAsync(employee.MaNV, fromDate, toDate);
                result.Add(new EmployeeReportViewModel
                {
                    MaNV = employee.MaNV,
                    TenNV = employee.TenNV,
                    VaiTro = employee.VaiTro,
                    NgayVaoLam = DateTime.Now.AddDays(-30), // Simplified
                    TotalOrders = stats.totalOrders,
                    TotalRevenue = stats.totalRevenue,
                    WorkDays = (toDate - fromDate).Days,
                    ProductivityScore = CalculateProductivityScore(stats.totalOrders, stats.totalRevenue),
                    PerformanceGrade = GetPerformanceGrade(stats.totalOrders, stats.totalRevenue)
                });
            }

            return result.OrderByDescending(r => r.ProductivityScore);
        }

        public async Task<EmployeeSummaryReportViewModel> GetEmployeeSummaryReportAsync()
        {
            var stats = await GetEmployeeStatsAsync();
            var employees = await GetEmployeeReportAsync(DateTime.Now.AddDays(-30), DateTime.Now);

            return new EmployeeSummaryReportViewModel
            {
                TotalEmployees = stats.TotalEmployees,
                ActiveEmployees = stats.ActiveEmployees,
                TotalPayroll = 0, // Would need salary information
                AverageProductivity = employees.Any() ? employees.Average(e => e.ProductivityScore) : 0,
                TopPerformerCount = employees.Count(e => e.PerformanceGrade == "A"),
                TotalRevenueGenerated = employees.Sum(e => e.TotalRevenue),
                TopPerformers = employees.Take(5).ToList(),
                NewEmployees = employees.Where(e => e.NgayVaoLam >= DateTime.Now.AddDays(-30)).ToList()
            };
        }

        // Helper methods
        private async Task<(int totalOrders, decimal totalRevenue, int completedOrders, int cancelledOrders)> GetEmployeeOrderStatsAsync(int employeeId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.HoaDons
                .Include(h => h.ChiTietHoaDons)
                .Where(h => h.MaNV == employeeId);

            if (fromDate.HasValue)
                query = query.Where(h => h.NgayLap >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(h => h.NgayLap <= toDate.Value);

            var orders = await query.ToListAsync();

            var totalOrders = orders.Count;
            var totalRevenue = orders.Where(h => h.TrangThai == "Đã thanh toán")
                .SelectMany(h => h.ChiTietHoaDons)
                .Sum(ct => ct.SoLuong * ct.DonGia);
            var completedOrders = orders.Count(h => h.TrangThai == "Đã thanh toán");
            var cancelledOrders = orders.Count(h => h.TrangThai == "Đã hủy");

            return (totalOrders, totalRevenue, completedOrders, cancelledOrders);
        }

        private async Task<(int ordersThisMonth, decimal revenueThisMonth)> GetEmployeeMonthlyStatsAsync(int employeeId)
        {
            var thisMonth = DateTime.Now.AddDays(-30);
            var stats = await GetEmployeeOrderStatsAsync(employeeId, thisMonth, DateTime.Now);
            return (stats.totalOrders, stats.totalRevenue);
        }

        private EmployeeListViewModel MapToEmployeeListViewModel(NhanVien employee, int totalOrders, decimal totalRevenue)
        {
            var (statusColor, statusIcon) = GetAccountStatusDisplay(employee.TaiKhoan?.TrangThai);
            
            return new EmployeeListViewModel
            {
                MaNV = employee.MaNV,
                TenNV = employee.TenNV,
                VaiTro = employee.VaiTro,
                Username = employee.TaiKhoan?.Username,
                HasAccount = employee.TaiKhoanId.HasValue,
                AccountStatus = employee.TaiKhoan?.TrangThai ?? "Không có tài khoản",
                StatusColor = statusColor,
                StatusIcon = statusIcon,
                IsActive = employee.TaiKhoan?.TrangThai == "Hoạt động" || employee.TaiKhoan == null,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                NgayVaoLam = DateTime.Now.AddDays(-30) // Simplified
            };
        }

        private EmployeeDetailsViewModel MapToEmployeeDetailsViewModel(NhanVien employee, (int totalOrders, decimal totalRevenue, int completedOrders, int cancelledOrders) orderStats, (int ordersThisMonth, decimal revenueThisMonth) monthlyStats)
        {
            var (statusColor, statusIcon) = GetAccountStatusDisplay(employee.TaiKhoan?.TrangThai);
            
            return new EmployeeDetailsViewModel
            {
                MaNV = employee.MaNV,
                TenNV = employee.TenNV,
                VaiTro = employee.VaiTro,
                Username = employee.TaiKhoan?.Username,
                HasAccount = employee.TaiKhoanId.HasValue,
                AccountStatus = employee.TaiKhoan?.TrangThai ?? "Không có tài khoản",
                StatusColor = statusColor,
                StatusIcon = statusIcon,
                IsActive = employee.TaiKhoan?.TrangThai == "Hoạt động" || employee.TaiKhoan == null,
                TotalOrders = orderStats.totalOrders,
                TotalRevenue = orderStats.totalRevenue,
                OrdersThisMonth = monthlyStats.ordersThisMonth,
                RevenueThisMonth = monthlyStats.revenueThisMonth,
                NgayVaoLam = DateTime.Now.AddDays(-30), // Simplified
                CanEdit = true,
                CanDelete = orderStats.totalOrders == 0,
                CanManageAccount = true,
                AvailableRoles = new List<string> { "Admin", "NhanVien" }
            };
        }

        private (string color, string icon) GetAccountStatusDisplay(string? status)
        {
            return status switch
            {
                "Hoạt động" => ("success", "check-circle"),
                "Vô hiệu hóa" => ("danger", "x-circle"),
                null => ("secondary", "user-slash"),
                _ => ("secondary", "question-circle")
            };
        }

        private string GetPerformanceRating(int orders, decimal revenue)
        {
            if (revenue >= 10000000) return "Xuất sắc";
            if (revenue >= 5000000) return "Tốt";
            if (revenue >= 1000000) return "Trung bình";
            return "Cần cải thiện";
        }

        private string GetPerformanceColor(int orders, decimal revenue)
        {
            if (revenue >= 10000000) return "success";
            if (revenue >= 5000000) return "primary";
            if (revenue >= 1000000) return "warning";
            return "danger";
        }

        private double CalculateProductivityScore(int orders, decimal revenue)
        {
            // Simple productivity calculation
            return (double)revenue / 1000000 + orders * 0.1;
        }

        private string GetPerformanceGrade(int orders, decimal revenue)
        {
            var score = CalculateProductivityScore(orders, revenue);
            if (score >= 10) return "A";
            if (score >= 5) return "B";
            if (score >= 2) return "C";
            return "D";
        }
    }
}