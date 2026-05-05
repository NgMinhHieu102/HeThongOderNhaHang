using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public interface ICustomerService
    {
        // Customer CRUD Operations
        Task<IEnumerable<KhachHang>> GetAllCustomersAsync();
        Task<KhachHang?> GetCustomerByIdAsync(int id);
        Task<KhachHang?> GetCustomerByPhoneAsync(string phone);
        Task<bool> CreateCustomerAsync(CreateCustomerViewModel model);
        Task<bool> UpdateCustomerAsync(int id, UpdateCustomerViewModel model);
        Task<bool> DeleteCustomerAsync(int id);
        Task<bool> CustomerExistsAsync(string phone, int? excludeId = null);

        // Customer Search and Management
        Task<IEnumerable<KhachHang>> SearchCustomersAsync(string searchTerm);
        Task<IEnumerable<CustomerListViewModel>> GetCustomersForListAsync();
        Task<CustomerDetailsViewModel?> GetCustomerDetailsAsync(int id);
        Task<CustomerStatsViewModel> GetCustomerStatsAsync();

        // Customer Validation
        Task<bool> IsPhoneNumberUniqueAsync(string phone, int? excludeId = null);
        Task<bool> CanDeleteCustomerAsync(int id);
    }
}