using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantManagement.Attributes;
using RestaurantManagement.Services;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("Admin")]
    public class InventoryController : Controller
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        // GET: Inventory
        public async Task<IActionResult> Index(string? status = null, string? supplier = null, bool showLowStockOnly = false, string? searchTerm = null)
        {
            var items = await _inventoryService.GetInventoryForListAsync();
            var stats = await _inventoryService.GetInventoryStatsAsync();

            // Apply filters
            if (!string.IsNullOrEmpty(status))
            {
                items = items.Where(i => i.TrangThai == status);
            }

            if (!string.IsNullOrEmpty(supplier))
            {
                items = items.Where(i => i.NhaCungCap.Contains(supplier));
            }

            if (showLowStockOnly)
            {
                items = items.Where(i => i.IsLowStock);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                items = items.Where(i => i.TenNguyenLieu.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                                        i.NhaCungCap.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }

            var viewModel = new InventoryGridViewModel
            {
                Items = items.ToList(),
                Stats = stats,
                StatusFilter = status,
                SupplierFilter = supplier,
                ShowLowStockOnly = showLowStockOnly,
                SearchTerm = searchTerm
            };

            // Populate filter dropdowns
            ViewBag.StatusList = new SelectList(new[]
            {
                new { Value = "", Text = "Tất cả trạng thái" },
                new { Value = "Còn hàng", Text = "Còn hàng" },
                new { Value = "Hết hàng", Text = "Hết hàng" },
                new { Value = "Sắp hết", Text = "Sắp hết" },
                new { Value = "Ngừng kinh doanh", Text = "Ngừng kinh doanh" }
            }, "Value", "Text", status);

            var suppliers = await _inventoryService.GetAllSuppliersAsync();
            ViewBag.SupplierList = new SelectList(
                new[] { new { Value = "", Text = "Tất cả nhà cung cấp" } }
                .Concat(suppliers.Select(s => new { Value = s, Text = s })),
                "Value", "Text", supplier);

            return View(viewModel);
        }

        // GET: Inventory/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var item = await _inventoryService.GetInventoryDetailsAsync(id);
            if (item == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy nguyên liệu.";
                return RedirectToAction(nameof(Index));
            }

            return View(item);
        }

        // GET: Inventory/Create
        public IActionResult Create()
        {
            var model = new CreateInventoryViewModel
            {
                NgayNhap = DateTime.Today
            };
            return View(model);
        }

        // POST: Inventory/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateInventoryViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Get validation errors (requirement 6.2, 6.4, 6.5)
                var validationErrors = await _inventoryService.GetInventoryValidationErrorsAsync(model);
                
                if (validationErrors.Count > 0)
                {
                    foreach (var error in validationErrors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }
                else
                {
                    var success = await _inventoryService.CreateInventoryItemAsync(model);
                    if (success)
                    {
                        TempData["SuccessMessage"] = "Thêm nguyên liệu thành công!";
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Không thể thêm nguyên liệu. Vui lòng thử lại.");
                    }
                }
            }

            return View(model);
        }

        // GET: Inventory/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _inventoryService.GetInventoryItemByIdAsync(id);
            if (item == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy nguyên liệu.";
                return RedirectToAction(nameof(Index));
            }

            var model = new UpdateInventoryViewModel
            {
                TenNguyenLieu = item.TenNguyenLieu,
                SoLuong = item.SoLuong,
                DonViTinh = item.DonViTinh,
                GiaNhap = item.GiaNhap,
                NgayNhap = item.NgayNhap,
                NhaCungCap = item.NhaCungCap,
                TrangThai = item.TrangThai
            };

            return View(model);
        }

        // POST: Inventory/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateInventoryViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Get validation errors (requirement 6.2, 6.4, 6.5)
                var validationErrors = await _inventoryService.GetInventoryUpdateValidationErrorsAsync(id, model);
                
                if (validationErrors.Count > 0)
                {
                    foreach (var error in validationErrors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }
                else
                {
                    var success = await _inventoryService.UpdateInventoryItemAsync(id, model);
                    if (success)
                    {
                        TempData["SuccessMessage"] = "Cập nhật nguyên liệu thành công!";
                        return RedirectToAction(nameof(Details), new { id });
                    }
                    else
                    {
                        ModelState.AddModelError("", "Không thể cập nhật nguyên liệu. Vui lòng thử lại.");
                    }
                }
            }

            return View(model);
        }

        // POST: Inventory/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _inventoryService.DeleteInventoryItemAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Xóa nguyên liệu thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể xóa nguyên liệu.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Inventory/AddStock/5
        public async Task<IActionResult> AddStock(int id)
        {
            var item = await _inventoryService.GetInventoryItemByIdAsync(id);
            if (item == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy nguyên liệu.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ItemInfo = $"{item.TenNguyenLieu} - Hiện tại: {item.SoLuong} {item.DonViTinh}";
            ViewBag.ItemId = id;

            var model = new StockUpdateViewModel
            {
                GiaNhapMoi = item.GiaNhap,
                NhaCungCapMoi = item.NhaCungCap
            };

            return View(model);
        }

        // POST: Inventory/AddStock/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddStock(int id, StockUpdateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _inventoryService.AddStockAsync(
                    id, 
                    model.SoLuong, 
                    model.GiaNhapMoi ?? 0, 
                    model.NhaCungCapMoi ?? ""
                );

                if (success)
                {
                    TempData["SuccessMessage"] = "Nhập kho thành công!";
                    return RedirectToAction(nameof(Details), new { id });
                }
                else
                {
                    ModelState.AddModelError("", "Không thể nhập kho. Vui lòng thử lại.");
                }
            }

            var item = await _inventoryService.GetInventoryItemByIdAsync(id);
            ViewBag.ItemInfo = $"{item?.TenNguyenLieu} - Hiện tại: {item?.SoLuong} {item?.DonViTinh}";
            ViewBag.ItemId = id;

            return View(model);
        }

        // GET: Inventory/ReduceStock/5
        public async Task<IActionResult> ReduceStock(int id)
        {
            var item = await _inventoryService.GetInventoryItemByIdAsync(id);
            if (item == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy nguyên liệu.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ItemInfo = $"{item.TenNguyenLieu} - Hiện tại: {item.SoLuong} {item.DonViTinh}";
            ViewBag.ItemId = id;
            ViewBag.MaxQuantity = item.SoLuong;

            return View(new StockUpdateViewModel());
        }

        // POST: Inventory/ReduceStock/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReduceStock(int id, StockUpdateViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _inventoryService.ReduceStockAsync(id, model.SoLuong, model.LyDo);
                if (success)
                {
                    TempData["SuccessMessage"] = "Xuất kho thành công!";
                    return RedirectToAction(nameof(Details), new { id });
                }
                else
                {
                    ModelState.AddModelError("", "Không thể xuất kho. Số lượng không đủ hoặc có lỗi xảy ra.");
                }
            }

            var item = await _inventoryService.GetInventoryItemByIdAsync(id);
            ViewBag.ItemInfo = $"{item?.TenNguyenLieu} - Hiện tại: {item?.SoLuong} {item?.DonViTinh}";
            ViewBag.ItemId = id;
            ViewBag.MaxQuantity = item?.SoLuong ?? 0;

            return View(model);
        }

        // POST: Inventory/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var success = await _inventoryService.UpdateInventoryStatusAsync(id, status);
            if (success)
            {
                TempData["SuccessMessage"] = "Cập nhật trạng thái thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể cập nhật trạng thái.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Inventory/LowStock
        public async Task<IActionResult> LowStock()
        {
            var lowStockItems = await _inventoryService.GetLowStockItemsAsync();
            var viewModel = lowStockItems.Select(item => new LowStockAlertViewModel
            {
                MaKho = item.MaKho,
                TenNguyenLieu = item.TenNguyenLieu,
                SoLuongHienTai = item.SoLuong,
                NguyenHanMuc = 10,
                DonViTinh = item.DonViTinh,
                NhaCungCap = item.NhaCungCap,
                NgayNhapCuoi = item.NgayNhap,
                MucDoUuTien = item.SoLuong == 0 ? "Cao" : item.SoLuong <= 5 ? "Trung bình" : "Thấp",
                AlertColor = item.SoLuong == 0 ? "danger" : item.SoLuong <= 5 ? "warning" : "info"
            }).ToList();

            return View(viewModel);
        }

        // GET: Inventory/Reports
        public async Task<IActionResult> Reports()
        {
            var stats = await _inventoryService.GetInventoryStatsAsync();
            var valueReport = await _inventoryService.GetInventoryValueReportAsync();
            var suppliers = await _inventoryService.GetAllSuppliersAsync();

            ViewBag.Stats = stats;
            ViewBag.ValueReport = valueReport;
            ViewBag.Suppliers = suppliers;

            return View();
        }

        // GET: Inventory/SupplierReport
        public async Task<IActionResult> SupplierReport(string supplier)
        {
            if (string.IsNullOrEmpty(supplier))
            {
                return RedirectToAction(nameof(Reports));
            }

            var items = await _inventoryService.GetInventoryBySupplierWithStatsAsync(supplier);
            var supplierValue = await _inventoryService.CalculateInventoryValueBySupplierAsync(supplier);

            ViewBag.Supplier = supplier;
            ViewBag.SupplierValue = supplierValue;
            ViewBag.ItemCount = items.Count();

            return View(items);
        }

        // API endpoints for AJAX calls
        [HttpGet]
        public async Task<IActionResult> CheckItemName(string tenNguyenLieu, int? id = null)
        {
            if (string.IsNullOrEmpty(tenNguyenLieu))
            {
                return Json(true);
            }

            var isValid = id.HasValue 
                ? await _inventoryService.ValidateInventoryUpdateAsync(id.Value, new UpdateInventoryViewModel { TenNguyenLieu = tenNguyenLieu })
                : await _inventoryService.ValidateInventoryItemAsync(new CreateInventoryViewModel { TenNguyenLieu = tenNguyenLieu });

            return Json(isValid);
        }

        [HttpGet]
        public async Task<IActionResult> GetInventoryStats()
        {
            var stats = await _inventoryService.GetInventoryStatsAsync();
            return Json(stats);
        }
    }
}