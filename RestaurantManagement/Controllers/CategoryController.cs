using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Attributes;
using RestaurantManagement.Services;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("Admin")]
    public class CategoryController : Controller
    {
        private readonly IMenuService _menuService;

        public CategoryController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _menuService.GetAllCategoriesAsync();
            var viewModel = categories.Select(c => new CategoryListViewModel
            {
                MaDanhMuc = c.MaDanhMuc,
                TenDanhMuc = c.TenDanhMuc,
                MenuItemCount = c.MonAns.Count,
                CanDelete = !c.MonAns.Any()
            }).ToList();

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if category name already exists
            if (await _menuService.CategoryExistsAsync(model.TenDanhMuc))
            {
                ModelState.AddModelError("TenDanhMuc", "Tên danh mục đã tồn tại");
                return View(model);
            }

            var result = await _menuService.CreateCategoryAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Tạo danh mục thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Có lỗi xảy ra khi tạo danh mục");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _menuService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            var model = new UpdateCategoryViewModel
            {
                TenDanhMuc = category.TenDanhMuc
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if category name already exists (excluding current category)
            if (await _menuService.CategoryExistsAsync(model.TenDanhMuc, id))
            {
                ModelState.AddModelError("TenDanhMuc", "Tên danh mục đã tồn tại");
                return View(model);
            }

            var result = await _menuService.UpdateCategoryAsync(id, model);
            if (result)
            {
                TempData["SuccessMessage"] = "Cập nhật danh mục thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật danh mục");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var category = await _menuService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _menuService.DeleteCategoryAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Xóa danh mục thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể xóa danh mục. Danh mục có thể đang chứa món ăn.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> CheckCategoryName(string tenDanhMuc, int? id)
        {
            var exists = await _menuService.CategoryExistsAsync(tenDanhMuc, id);
            return Json(!exists);
        }
    }
}