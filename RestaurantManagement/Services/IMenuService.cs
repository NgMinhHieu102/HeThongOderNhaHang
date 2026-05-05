using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public interface IMenuService
    {
        // Category operations
        Task<IEnumerable<DanhMuc>> GetAllCategoriesAsync();
        Task<DanhMuc?> GetCategoryByIdAsync(int id);
        Task<bool> CreateCategoryAsync(CreateCategoryViewModel model);
        Task<bool> UpdateCategoryAsync(int id, UpdateCategoryViewModel model);
        Task<bool> DeleteCategoryAsync(int id);
        Task<bool> CategoryExistsAsync(string name, int? excludeId = null);

        // Menu item operations
        Task<IEnumerable<MonAn>> GetAllMenuItemsAsync();
        Task<IEnumerable<MonAn>> GetMenuItemsByCategoryAsync(int categoryId);
        Task<MonAn?> GetMenuItemByIdAsync(int id);
        Task<bool> CreateMenuItemAsync(CreateMenuItemViewModel model);
        Task<bool> UpdateMenuItemAsync(int id, UpdateMenuItemViewModel model);
        Task<bool> DeleteMenuItemAsync(int id);
        Task<bool> MenuItemExistsAsync(string name, int? excludeId = null);

        // Display operations
        Task<IEnumerable<MenuDisplayViewModel>> GetMenuForDisplayAsync();
        Task<MenuItemDetailsViewModel?> GetMenuItemDetailsAsync(int id);
    }
}