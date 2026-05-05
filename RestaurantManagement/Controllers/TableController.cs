using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Attributes;
using RestaurantManagement.Services;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("Admin", "NhanVien")]
    public class TableController : Controller
    {
        private readonly ITableService _tableService;

        public TableController(ITableService tableService)
        {
            _tableService = tableService;
        }

        public async Task<IActionResult> Index(string? status)
        {
            var tables = await _tableService.GetTablesForListAsync();
            var summary = await _tableService.GetTableStatusSummaryAsync();

            // Filter by status if specified
            if (!string.IsNullOrEmpty(status))
            {
                tables = tables.Where(t => t.TrangThai == status);
            }

            var viewModel = new TableGridViewModel
            {
                Tables = tables.ToList(),
                Summary = summary,
                StatusFilter = status
            };

            return View(viewModel);
        }

        [HttpGet]
        [AuthorizeRole("Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole("Admin")]
        public async Task<IActionResult> Create(CreateTableViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if table name already exists
            if (await _tableService.TableExistsAsync(model.TenBan))
            {
                ModelState.AddModelError("TenBan", "Tên bàn đã tồn tại");
                return View(model);
            }

            var result = await _tableService.CreateTableAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Tạo bàn thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Có lỗi xảy ra khi tạo bàn");
            return View(model);
        }

        [HttpGet]
        [AuthorizeRole("Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var table = await _tableService.GetTableByIdAsync(id);
            if (table == null)
            {
                return NotFound();
            }

            var model = new UpdateTableViewModel
            {
                TenBan = table.TenBan
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole("Admin")]
        public async Task<IActionResult> Edit(int id, UpdateTableViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if table name already exists (excluding current table)
            if (await _tableService.TableExistsAsync(model.TenBan, id))
            {
                ModelState.AddModelError("TenBan", "Tên bàn đã tồn tại");
                return View(model);
            }

            var result = await _tableService.UpdateTableAsync(id, model);
            if (result)
            {
                TempData["SuccessMessage"] = "Cập nhật bàn thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật bàn");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var tableDetails = await _tableService.GetTableDetailsAsync(id);
            if (tableDetails == null)
            {
                return NotFound();
            }

            return View(tableDetails);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole("Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _tableService.DeleteTableAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Xóa bàn thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể xóa bàn. Bàn có thể đang có đơn hàng hoặc đặt bàn.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var result = await _tableService.UpdateTableStatusAsync(id, status);
            if (result)
            {
                TempData["SuccessMessage"] = "Cập nhật trạng thái bàn thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi cập nhật trạng thái bàn";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpGet]
        public async Task<IActionResult> GetTableStatus(int id)
        {
            var table = await _tableService.GetTableByIdAsync(id);
            if (table == null)
            {
                return NotFound();
            }

            return Json(new
            {
                id = table.MaBan,
                name = table.TenBan,
                status = table.TrangThai,
                statusColor = GetStatusColor(table.TrangThai),
                statusIcon = GetStatusIcon(table.TrangThai)
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableTables()
        {
            var tables = await _tableService.GetAvailableTablesAsync();
            var result = tables.Select(t => new
            {
                id = t.MaBan,
                name = t.TenBan,
                status = t.TrangThai
            });

            return Json(result);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickStatusUpdate(int id, string status)
        {
            var result = await _tableService.UpdateTableStatusAsync(id, status);
            
            if (result)
            {
                var table = await _tableService.GetTableByIdAsync(id);
                return Json(new
                {
                    success = true,
                    message = "Cập nhật trạng thái thành công",
                    table = new
                    {
                        id = table?.MaBan,
                        name = table?.TenBan,
                        status = table?.TrangThai,
                        statusColor = GetStatusColor(table?.TrangThai ?? ""),
                        statusIcon = GetStatusIcon(table?.TrangThai ?? "")
                    }
                });
            }

            return Json(new
            {
                success = false,
                message = "Có lỗi xảy ra khi cập nhật trạng thái"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelTableReservations(int id)
        {
            var result = await _tableService.CancelTableReservationsAsync(id);
            
            if (result)
            {
                return Json(new
                {
                    success = true,
                    message = "Đã hủy tất cả đặt bàn thành công"
                });
            }

            return Json(new
            {
                success = false,
                message = "Có lỗi xảy ra khi hủy đặt bàn"
            });
        }

        [HttpGet]
        [AuthorizeRole("Admin")]
        public async Task<IActionResult> CheckTableName(string tenBan, int? id)
        {
            var exists = await _tableService.TableExistsAsync(tenBan, id);
            return Json(!exists);
        }

        private static string GetStatusColor(string status)
        {
            return status switch
            {
                "Trống" => "success",
                "Đang dùng" => "danger",
                "Đặt trước" => "warning",
                _ => "secondary"
            };
        }

        private static string GetStatusIcon(string status)
        {
            return status switch
            {
                "Trống" => "fas fa-check-circle",
                "Đang dùng" => "fas fa-utensils",
                "Đặt trước" => "fas fa-clock",
                _ => "fas fa-question-circle"
            };
        }
    }
}