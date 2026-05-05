using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public interface IInventoryService
    {
        // Inventory CRUD Operations
        Task<IEnumerable<Kho>> GetAllInventoryItemsAsync();
        Task<Kho?> GetInventoryItemByIdAsync(int id);
        Task<bool> CreateInventoryItemAsync(CreateInventoryViewModel model);
        Task<bool> UpdateInventoryItemAsync(int id, UpdateInventoryViewModel model);
        Task<bool> DeleteInventoryItemAsync(int id);

        // Inventory Management
        Task<bool> UpdateStockQuantityAsync(int id, int quantity, string reason);
        Task<bool> AddStockAsync(int id, int quantity, decimal price, string supplier);
        Task<bool> ReduceStockAsync(int id, int quantity, string reason);
        Task<bool> UpdateInventoryStatusAsync(int id, string status);

        // Inventory Search and Filtering
        Task<IEnumerable<Kho>> GetInventoryByStatusAsync(string status);
        Task<IEnumerable<Kho>> GetLowStockItemsAsync(int threshold = 10);
        Task<IEnumerable<Kho>> GetInventoryBySupplierAsync(string supplier);
        Task<IEnumerable<Kho>> SearchInventoryAsync(string searchTerm);

        // Inventory Reports and Analytics
        Task<InventoryStatsViewModel> GetInventoryStatsAsync();
        Task<IEnumerable<InventoryListViewModel>> GetInventoryForListAsync();
        Task<InventoryDetailsViewModel?> GetInventoryDetailsAsync(int id);
        Task<IEnumerable<InventoryListViewModel>> GetExpiringItemsAsync(int days = 7);

        // Supplier Management
        Task<IEnumerable<string>> GetAllSuppliersAsync();
        Task<IEnumerable<Kho>> GetInventoryBySupplierWithStatsAsync(string supplier);

        // Stock Validation
        Task<bool> IsStockAvailableAsync(int id, int requiredQuantity);
        Task<bool> ValidateInventoryItemAsync(CreateInventoryViewModel model);
        Task<bool> ValidateInventoryUpdateAsync(int id, UpdateInventoryViewModel model);
        Task<List<string>> GetInventoryValidationErrorsAsync(CreateInventoryViewModel model);
        Task<List<string>> GetInventoryUpdateValidationErrorsAsync(int id, UpdateInventoryViewModel model);
        Task<bool> ValidateSupplierInformationAsync(string supplier);
        Task<bool> ValidateStockOperationAsync(int id, int quantity, string operation);

        // Inventory History and Tracking
        Task<IEnumerable<InventoryHistoryViewModel>> GetInventoryHistoryAsync(int id);
        Task<bool> LogInventoryChangeAsync(int inventoryId, string action, int quantity, string reason, decimal? price = null);

        // Unit Conversion and Calculations
        Task<decimal> CalculateInventoryValueAsync();
        Task<decimal> CalculateInventoryValueBySupplierAsync(string supplier);
        Task<IEnumerable<InventoryValueViewModel>> GetInventoryValueReportAsync();
    }
}