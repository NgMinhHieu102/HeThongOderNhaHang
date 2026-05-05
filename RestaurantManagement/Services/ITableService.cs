using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public interface ITableService
    {
        // Table operations
        Task<IEnumerable<Ban>> GetAllTablesAsync();
        Task<Ban?> GetTableByIdAsync(int id);
        Task<bool> CreateTableAsync(CreateTableViewModel model);
        Task<bool> UpdateTableAsync(int id, UpdateTableViewModel model);
        Task<bool> DeleteTableAsync(int id);
        Task<bool> TableExistsAsync(string name, int? excludeId = null);

        // Table status management
        Task<bool> UpdateTableStatusAsync(int id, string status);
        Task<IEnumerable<Ban>> GetTablesByStatusAsync(string status);
        Task<TableStatusSummaryViewModel> GetTableStatusSummaryAsync();

        // Table availability
        Task<IEnumerable<Ban>> GetAvailableTablesAsync();
        Task<bool> IsTableAvailableAsync(int id);
        Task<bool> ReserveTableAsync(int id);
        Task<bool> OccupyTableAsync(int id);
        Task<bool> FreeTableAsync(int id);

        // Table details with related data
        Task<TableDetailsViewModel?> GetTableDetailsAsync(int id);
        Task<IEnumerable<TableListViewModel>> GetTablesForListAsync();
        Task<bool> CancelTableReservationsAsync(int tableId);
    }
}