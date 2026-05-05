using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantManagement.Attributes;
using RestaurantManagement.Services;
using RestaurantManagement.ViewModels;
using RestaurantManagement.Controllers;
using RestaurantManagement.Middleware;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("Admin")]
    public class MenuItemController : BaseController
    {
        private readonly IMenuService _menuService;

        public MenuItemController(IMenuService menuService, IValidationService validationService) 
            : base(validationService)
        {
            _menuService = menuService;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            try
            {
                IEnumerable<RestaurantManagement.Models.MonAn> menuItems;
                
                if (categoryId.HasValue)
                {
                    menuItems = await _menuService.GetMenuItemsByCategoryAsync(categoryId.Value);
                    ViewBag.CategoryFilter = categoryId.Value;
                }
                else
                {
                    menuItems = await _menuService.GetAllMenuItemsAsync();
                }

                var viewModel = menuItems.Select(m => new MenuItemListViewModel
                {
                    MaMon = m.MaMon,
                    TenMon = m.TenMon,
                    Gia = m.Gia,
                    FormattedPrice = m.Gia.ToString("N0") + " VNĐ",
                    MaDanhMuc = m.MaDanhMuc,
                    CategoryName = m.DanhMuc?.TenDanhMuc ?? "",
                    CanDelete = !m.ChiTietHoaDons.Any()
                }).ToList();

                // Get categories for filter dropdown
                var categories = await _menuService.GetAllCategoriesAsync();
                ViewBag.Categories = categories.Select(c => new SelectListItem
                {
                    Value = c.MaDanhMuc.ToString(),
                    Text = c.TenDanhMuc,
                    Selected = c.MaDanhMuc == categoryId
                }).ToList();

                return View(viewModel);
            }
            catch (Exception ex)
            {
                return HandleException(ex, "Không thể tải danh sách món ăn");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                var model = new CreateMenuItemViewModel();
                await PopulateCategoriesAsync(model);
                return View(model);
            }
            catch (Exception ex)
            {
                return HandleException(ex, "Không thể tải trang tạo món ăn");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMenuItemViewModel model)
        {
            try
            {
                // Validate required fields
                ValidateRequiredFields(new Dictionary<string, object?>
                {
                    { nameof(model.TenMon), model.TenMon },
                    { nameof(model.Gia), model.Gia },
                    { nameof(model.MaDanhMuc), model.MaDanhMuc }
                });

                if (!ModelState.IsValid)
                {
                    await PopulateCategoriesAsync(model);
                    return View(model);
                }

                // Check if menu item name already exists
                if (await _menuService.MenuItemExistsAsync(model.TenMon))
                {
                    ModelState.AddModelError("TenMon", "Tên món ăn đã tồn tại");
                    await PopulateCategoriesAsync(model);
                    return View(model);
                }

                var result = await _menuService.CreateMenuItemAsync(model);
                if (result)
                {
                    SetSuccessMessage("Tạo món ăn thành công!");
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Có lỗi xảy ra khi tạo món ăn");
                await PopulateCategoriesAsync(model);
                return View(model);
            }
            catch (Exception ex)
            {
                await PopulateCategoriesAsync(model);
                return HandleException(ex, "Không thể tạo món ăn");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var menuItem = await _menuService.GetMenuItemByIdAsync(id);
                if (menuItem == null)
                {
                    SetErrorMessage("Không tìm thấy món ăn");
                    return RedirectToAction(nameof(Index));
                }

                var model = new UpdateMenuItemViewModel
                {
                    TenMon = menuItem.TenMon,
                    Gia = menuItem.Gia,
                    MaDanhMuc = menuItem.MaDanhMuc
                };

                await PopulateCategoriesAsync(model);
                return View(model);
            }
            catch (Exception ex)
            {
                return HandleException(ex, "Không thể tải trang chỉnh sửa món ăn");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateMenuItemViewModel model)
        {
            try
            {
                // Validate required fields
                ValidateRequiredFields(new Dictionary<string, object?>
                {
                    { nameof(model.TenMon), model.TenMon },
                    { nameof(model.Gia), model.Gia },
                    { nameof(model.MaDanhMuc), model.MaDanhMuc }
                });

                if (!ModelState.IsValid)
                {
                    await PopulateCategoriesAsync(model);
                    return View(model);
                }

                // Check if menu item name already exists (excluding current item)
                if (await _menuService.MenuItemExistsAsync(model.TenMon, id))
                {
                    ModelState.AddModelError("TenMon", "Tên món ăn đã tồn tại");
                    await PopulateCategoriesAsync(model);
                    return View(model);
                }

                var result = await _menuService.UpdateMenuItemAsync(id, model);
                if (result)
                {
                    SetSuccessMessage("Cập nhật món ăn thành công!");
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật món ăn");
                await PopulateCategoriesAsync(model);
                return View(model);
            }
            catch (Exception ex)
            {
                await PopulateCategoriesAsync(model);
                return HandleException(ex, "Không thể cập nhật món ăn");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var menuItem = await _menuService.GetMenuItemByIdAsync(id);
                if (menuItem == null)
                {
                    SetErrorMessage("Không tìm thấy món ăn");
                    return RedirectToAction(nameof(Index));
                }

                return View(menuItem);
            }
            catch (Exception ex)
            {
                return HandleException(ex, "Không thể tải chi tiết món ăn");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _menuService.DeleteMenuItemAsync(id);
                if (result)
                {
                    SetSuccessMessage("Xóa món ăn thành công!");
                }
                else
                {
                    SetErrorMessage("Không thể xóa món ăn. Món ăn có thể đã được đặt trong các đơn hàng.");
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return HandleException(ex, "Không thể xóa món ăn");
            }
        }

        [HttpGet]
        public async Task<IActionResult> CheckMenuItemName(string tenMon, int? id)
        {
            try
            {
                var exists = await _menuService.MenuItemExistsAsync(tenMon, id);
                return Json(!exists);
            }
            catch (Exception ex)
            {
                return ErrorJson("Không thể kiểm tra tên món ăn");
            }
        }

        private async Task PopulateCategoriesAsync(CreateMenuItemViewModel model)
        {
            var categories = await _menuService.GetAllCategoriesAsync();
            model.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.MaDanhMuc.ToString(),
                Text = c.TenDanhMuc
            }).ToList();
        }

        private async Task PopulateCategoriesAsync(UpdateMenuItemViewModel model)
        {
            var categories = await _menuService.GetAllCategoriesAsync();
            model.Categories = categories.Select(c => new SelectListItem
            {
                Value = c.MaDanhMuc.ToString(),
                Text = c.TenDanhMuc
            }).ToList();
        }
    }
}