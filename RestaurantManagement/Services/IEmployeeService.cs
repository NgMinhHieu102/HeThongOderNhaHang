using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public interface IEmployeeService
    {
        // Employee CRUD Operations
        Task<IEnumerable<NhanVien>> GetAllEmployeesAsync();
        Task<NhanVien?> GetEmployeeByIdAsync(int id);
        Task<bool> CreateEmployeeAsync(CreateEmployeeViewModel model);
        Task<bool> UpdateEmployeeAsync(int id, UpdateEmployeeViewModel model);
        Task<bool> DeleteEmployeeAsync(int id);

        // Employee Account Management
        Task<bool> CreateEmployeeAccountAsync(int employeeId, CreateEmployeeAccountViewModel model);
        Task<bool> UpdateEmployeeAccountAsync(int employeeId, UpdateEmployeeAccountViewModel model);
        Task<bool> DeactivateEmployeeAccountAsync(int employeeId);
        Task<bool> ActivateEmployeeAccountAsync(int employeeId);
        Task<bool> ResetEmployeePasswordAsync(int employeeId, string newPassword);

        // Employee Search and Filtering
        Task<IEnumerable<NhanVien>> GetEmployeesByRoleAsync(string role);
        Task<IEnumerable<NhanVien>> GetActiveEmployeesAsync();
        Task<IEnumerable<NhanVien>> GetInactiveEmployeesAsync();
        Task<IEnumerable<NhanVien>> SearchEmployeesAsync(string searchTerm);

        // Employee Management Views
        Task<IEnumerable<EmployeeListViewModel>> GetEmployeesForListAsync();
        Task<EmployeeDetailsViewModel?> GetEmployeeDetailsAsync(int id);
        Task<EmployeeStatsViewModel> GetEmployeeStatsAsync();

        // Employee Account Validation
        Task<bool> IsUsernameAvailableAsync(string username, int? excludeEmployeeId = null);
        Task<bool> ValidateEmployeeDataAsync(CreateEmployeeViewModel model);
        Task<bool> ValidateEmployeeUpdateAsync(int id, UpdateEmployeeViewModel model);

        // Employee Role Management
        Task<bool> UpdateEmployeeRoleAsync(int id, string role);
        Task<IEnumerable<string>> GetAvailableRolesAsync();
        Task<bool> CanAssignRoleAsync(string role);

        // Employee Performance and Activity
        Task<IEnumerable<EmployeePerformanceViewModel>> GetEmployeePerformanceAsync(DateTime? fromDate = null, DateTime? toDate = null);
        Task<EmployeeActivityViewModel?> GetEmployeeActivityAsync(int employeeId, DateTime? fromDate = null, DateTime? toDate = null);

        // Employee Account Status Management
        Task<bool> IsEmployeeActiveAsync(int employeeId);
        Task<bool> HasEmployeeAccountAsync(int employeeId);
        Task<TaiKhoan?> GetEmployeeAccountAsync(int employeeId);

        // Employee Work Schedule (Basic)
        Task<IEnumerable<EmployeeWorkScheduleViewModel>> GetEmployeeSchedulesAsync(DateTime? date = null);
        Task<bool> UpdateEmployeeScheduleAsync(int employeeId, EmployeeScheduleUpdateViewModel model);

        // Employee Reports
        Task<IEnumerable<EmployeeReportViewModel>> GetEmployeeReportAsync(DateTime fromDate, DateTime toDate);
        Task<EmployeeSummaryReportViewModel> GetEmployeeSummaryReportAsync();
    }
}