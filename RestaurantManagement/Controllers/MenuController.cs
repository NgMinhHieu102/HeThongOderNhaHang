using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Attributes;
using RestaurantManagement.Data;
using RestaurantManagement.Services;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("Admin", "NhanVien")]
    public class MenuController : Controller
    {
        private readonly IMenuService _menuService;
        private readonly RestaurantDbContext _context;

        public MenuController(IMenuService menuService, RestaurantDbContext context)
        {
            _menuService = menuService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var menuDisplay = await _menuService.GetMenuForDisplayAsync();
            return View(menuDisplay);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var menuItem = await _menuService.GetMenuItemByIdAsync(id);
            if (menuItem == null)
            {
                return NotFound();
            }

            // Load related data
            await _context.Entry(menuItem)
                .Collection(m => m.ChiTietHoaDons)
                .LoadAsync();

            return View(menuItem);
        }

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