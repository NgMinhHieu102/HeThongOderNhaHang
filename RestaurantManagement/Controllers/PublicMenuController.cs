using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using RestaurantManagement.Services;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Controllers
{
    /// <summary>
    /// Public controller for displaying restaurant menu to unauthenticated users
    /// Requirements: 1.1, 1.2, 1.3, 1.4, 2.1, 2.2, 2.3
    /// </summary>
    [AllowAnonymous]
    public class PublicMenuController : Controller
    {
        private readonly IMenuService _menuService;

        public PublicMenuController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        /// <summary>
        /// Display full menu organized by categories
        /// Requirements: 1.1, 1.2, 1.3, 1.4, 2.1, 2.2, 2.3
        /// </summary>
        [HttpGet]
        [EnableRateLimiting("menu-limiter")]
        public async Task<IActionResult> Index()
        {
            // Get menu data from service
            var menuDisplay = await _menuService.GetMenuForDisplayAsync();

            // Map to PublicMenuDisplayViewModel
            var publicMenuDisplay = new PublicMenuDisplayViewModel
            {
                Categories = menuDisplay.Select(category => new PublicMenuCategoryViewModel
                {
                    MaDanhMuc = category.CategoryId,
                    TenDanhMuc = category.CategoryName,
                    MenuItems = category.MenuItems.Select(item => new PublicMenuItemViewModel
                    {
                        MaMon = item.Id,
                        TenMon = item.Name,
                        // Format price with thousand separators and " VNĐ" suffix
                        FormattedPrice = item.Price.ToString("N0") + " VNĐ"
                    }).ToList()
                }).ToList()
            };

            return View(publicMenuDisplay);
        }

        /// <summary>
        /// AJAX endpoint to get menu items filtered by category
        /// Requirements: 1.2, 2.3
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetMenuByCategory(int categoryId)
        {
            var menuItems = await _menuService.GetMenuItemsByCategoryAsync(categoryId);
            
            var viewModel = menuItems.Select(m => new
            {
                id = m.MaMon,
                name = m.TenMon,
                price = m.Gia,
                formattedPrice = m.Gia.ToString("N0") + " VNĐ"
            });

            return Json(viewModel);
        }
    }
}
