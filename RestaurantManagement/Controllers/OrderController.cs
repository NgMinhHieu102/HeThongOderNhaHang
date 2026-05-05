using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantManagement.Attributes;
using RestaurantManagement.Services;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("Admin", "NhanVien")]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ITableService _tableService;
        private readonly IMenuService _menuService;
        private readonly ICustomerService _customerService;

        public OrderController(
            IOrderService orderService,
            ITableService tableService,
            IMenuService menuService,
            ICustomerService customerService)
        {
            _orderService = orderService;
            _tableService = tableService;
            _menuService = menuService;
            _customerService = customerService;
        }

        // GET: Order
        public async Task<IActionResult> Index(string? status = null, DateTime? date = null, int? tableId = null)
        {
            var orders = await _orderService.GetOrdersForListAsync();
            var stats = await _orderService.GetOrderStatsAsync();

            // Apply filters
            if (!string.IsNullOrEmpty(status))
            {
                orders = orders.Where(o => o.TrangThai == status);
            }

            if (date.HasValue)
            {
                var filterDate = date.Value.Date;
                orders = orders.Where(o => o.NgayLap.Date == filterDate);
            }

            if (tableId.HasValue)
            {
                orders = orders.Where(o => o.TenBan.Contains($"Bàn {tableId}"));
            }

            var viewModel = new OrderGridViewModel
            {
                Orders = orders.ToList(),
                Stats = stats,
                StatusFilter = status,
                DateFilter = date,
                TableFilter = tableId
            };

            // Populate filter dropdowns
            ViewBag.StatusList = new SelectList(new[]
            {
                new { Value = "", Text = "Tất cả trạng thái" },
                new { Value = "Đang phục vụ", Text = "Đang phục vụ" },
                new { Value = "Hoàn thành", Text = "Hoàn thành" },
                new { Value = "Đã thanh toán", Text = "Đã thanh toán" },
                new { Value = "Đã hủy", Text = "Đã hủy" }
            }, "Value", "Text", status);

            var tables = await _tableService.GetAllTablesAsync();
            ViewBag.TableList = new SelectList(
                new[] { new { MaBan = (int?)null, TenBan = "Tất cả bàn" } }
                .Concat(tables.Select(t => new { MaBan = (int?)t.MaBan, TenBan = t.TenBan })),
                "MaBan", "TenBan", tableId);

            return View(viewModel);
        }

        // GET: Order/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetOrderDetailsAsync(id);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction(nameof(Index));
            }

            return View(order);
        }

        // GET: Order/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new CreateOrderViewModel());
        }

        // POST: Order/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateOrderViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _orderService.CreateOrderAsync(model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Tạo đơn hàng thành công!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError("", "Không thể tạo đơn hàng. Bàn có thể đã được sử dụng.");
                }
            }

            await PopulateDropdownsAsync();
            return View(model);
        }

        // GET: Order/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction(nameof(Index));
            }

            if (order.TrangThai == "Đã thanh toán" || order.TrangThai == "Đã hủy")
            {
                TempData["ErrorMessage"] = "Không thể chỉnh sửa đơn hàng đã hoàn tất hoặc đã hủy.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var model = new UpdateOrderViewModel
            {
                MaBan = order.MaBan ?? 0,
                MaKhachHang = order.MaKhachHang
            };

            await PopulateDropdownsAsync();
            return View(model);
        }

        // POST: Order/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateOrderViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _orderService.UpdateOrderAsync(id, model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Cập nhật đơn hàng thành công!";
                    return RedirectToAction(nameof(Details), new { id });
                }
                else
                {
                    ModelState.AddModelError("", "Không thể cập nhật đơn hàng. Bàn có thể đã được sử dụng.");
                }
            }

            await PopulateDropdownsAsync();
            return View(model);
        }

        // POST: Order/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _orderService.DeleteOrderAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Xóa đơn hàng thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể xóa đơn hàng.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Order/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var success = await _orderService.UpdateOrderStatusAsync(id, status);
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

        // GET: Order/AddItem/5
        public async Task<IActionResult> AddItem(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction(nameof(Index));
            }

            if (order.TrangThai != "Đang phục vụ")
            {
                TempData["ErrorMessage"] = "Chỉ có thể thêm món cho đơn hàng đang phục vụ.";
                return RedirectToAction(nameof(Details), new { id });
            }

            ViewBag.OrderId = id;
            ViewBag.OrderInfo = $"Đơn hàng #{order.MaHoaDon} - {order.Ban?.TenBan}";
            
            var menuItems = await _menuService.GetAllMenuItemsAsync();
            ViewBag.MenuItems = new SelectList(menuItems, "MaMon", "TenMon");

            return View(new AddOrderItemViewModel());
        }

        // POST: Order/AddItem/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(int id, AddOrderItemViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _orderService.AddOrderItemAsync(id, model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Thêm món thành công!";
                    return RedirectToAction(nameof(Details), new { id });
                }
                else
                {
                    ModelState.AddModelError("", "Không thể thêm món vào đơn hàng.");
                }
            }

            ViewBag.OrderId = id;
            var order = await _orderService.GetOrderByIdAsync(id);
            ViewBag.OrderInfo = $"Đơn hàng #{order?.MaHoaDon} - {order?.Ban?.TenBan}";
            
            var menuItems = await _menuService.GetAllMenuItemsAsync();
            ViewBag.MenuItems = new SelectList(menuItems, "MaMon", "TenMon");

            return View(model);
        }

        // GET: Order/EditItem/5
        public async Task<IActionResult> EditItem(int id)
        {
            var orderItems = await _orderService.GetOrderItemsAsync(0); // We need to get the item by ID
            var orderItem = orderItems.FirstOrDefault(oi => oi.MaCTHD == id);
            
            if (orderItem == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy món ăn.";
                return RedirectToAction(nameof(Index));
            }

            var order = await _orderService.GetOrderByIdAsync(orderItem.MaHoaDon);
            if (order?.TrangThai != "Đang phục vụ")
            {
                TempData["ErrorMessage"] = "Chỉ có thể chỉnh sửa món cho đơn hàng đang phục vụ.";
                return RedirectToAction(nameof(Details), new { id = orderItem.MaHoaDon });
            }

            ViewBag.OrderId = orderItem.MaHoaDon;
            ViewBag.ItemInfo = $"{orderItem.MonAn?.TenMon} - {orderItem.DonGia:C}";

            var model = new UpdateOrderItemViewModel
            {
                SoLuong = orderItem.SoLuong
            };

            return View(model);
        }

        // POST: Order/EditItem/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditItem(int id, UpdateOrderItemViewModel model)
        {
            if (ModelState.IsValid)
            {
                var success = await _orderService.UpdateOrderItemAsync(id, model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Cập nhật món thành công!";
                    
                    // Get order ID to redirect back
                    var orderItems = await _orderService.GetOrderItemsAsync(0);
                    var orderItem = orderItems.FirstOrDefault(oi => oi.MaCTHD == id);
                    return RedirectToAction(nameof(Details), new { id = orderItem?.MaHoaDon });
                }
                else
                {
                    ModelState.AddModelError("", "Không thể cập nhật món.");
                }
            }

            var orderItems2 = await _orderService.GetOrderItemsAsync(0);
            var orderItem2 = orderItems2.FirstOrDefault(oi => oi.MaCTHD == id);
            ViewBag.OrderId = orderItem2?.MaHoaDon;
            ViewBag.ItemInfo = $"{orderItem2?.MonAn?.TenMon} - {orderItem2?.DonGia:C}";

            return View(model);
        }

        // POST: Order/RemoveItem/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int id, int orderId)
        {
            var success = await _orderService.RemoveOrderItemAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Xóa món thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể xóa món.";
            }

            return RedirectToAction(nameof(Details), new { id = orderId });
        }

        // GET: Order/Payment/5
        public async Task<IActionResult> Payment(int id)
        {
            var canProcess = await _orderService.CanProcessPaymentAsync(id);
            if (!canProcess)
            {
                TempData["ErrorMessage"] = "Không thể thanh toán cho đơn hàng này.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var paymentSummary = await _orderService.GetPaymentSummaryAsync(id);
            if (paymentSummary == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin thanh toán.";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(paymentSummary);
        }

        // POST: Order/ProcessPayment/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(int id)
        {
            var success = await _orderService.ProcessPaymentAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Thanh toán thành công!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể xử lý thanh toán.";
                return RedirectToAction(nameof(Payment), new { id });
            }
        }

        // GET: Order/Quick
        public async Task<IActionResult> Quick()
        {
            var tables = await _tableService.GetAvailableTablesAsync();
            ViewBag.Tables = new SelectList(tables, "MaBan", "TenBan");

            var menuItems = await _menuService.GetAllMenuItemsAsync();
            ViewBag.MenuItems = menuItems.GroupBy(m => m.DanhMuc?.TenDanhMuc ?? "Khác")
                .ToDictionary(g => g.Key, g => g.ToList());

            return View(new QuickOrderViewModel());
        }

        // POST: Order/Quick
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Quick(QuickOrderViewModel model)
        {
            if (ModelState.IsValid && model.Items.Any(i => i.SoLuong > 0))
            {
                // Create order first
                var createOrderModel = new CreateOrderViewModel
                {
                    MaBan = model.MaBan
                };

                var orderCreated = await _orderService.CreateOrderAsync(createOrderModel);
                if (orderCreated)
                {
                    // Get the created order (latest order for this table)
                    var order = await _orderService.GetActiveOrderForTableAsync(model.MaBan);
                    if (order != null)
                    {
                        // Add items to the order
                        foreach (var item in model.Items.Where(i => i.SoLuong > 0))
                        {
                            var addItemModel = new AddOrderItemViewModel
                            {
                                MaMon = item.MaMon,
                                SoLuong = item.SoLuong
                            };
                            await _orderService.AddOrderItemAsync(order.MaHoaDon, addItemModel);
                        }

                        TempData["SuccessMessage"] = "Tạo đơn hàng nhanh thành công!";
                        return RedirectToAction(nameof(Details), new { id = order.MaHoaDon });
                    }
                }

                ModelState.AddModelError("", "Không thể tạo đơn hàng nhanh.");
            }

            var tables = await _tableService.GetAvailableTablesAsync();
            ViewBag.Tables = new SelectList(tables, "MaBan", "TenBan");

            var menuItems = await _menuService.GetAllMenuItemsAsync();
            ViewBag.MenuItems = menuItems.GroupBy(m => m.DanhMuc?.TenDanhMuc ?? "Khác")
                .ToDictionary(g => g.Key, g => g.ToList());

            return View(model);
        }

        // API endpoints for AJAX calls
        [HttpGet]
        public async Task<IActionResult> GetMenuItemPrice(int id)
        {
            var menuItem = await _menuService.GetMenuItemByIdAsync(id);
            if (menuItem == null)
            {
                return NotFound();
            }

            return Json(new { price = menuItem.Gia, name = menuItem.TenMon });
        }

        [HttpGet]
        public async Task<IActionResult> GetOrderSummary(int id)
        {
            var summary = await _orderService.GetOrderSummaryAsync(id);
            if (summary == null)
            {
                return NotFound();
            }

            return Json(summary);
        }

        // Helper methods
        private async Task PopulateDropdownsAsync()
        {
            var tables = await _tableService.GetAvailableTablesAsync();
            ViewBag.Tables = new SelectList(tables, "MaBan", "TenBan");

            var customers = await _customerService.GetAllCustomersAsync();
            ViewBag.Customers = new SelectList(
                new[] { new { MaKhachHang = (int?)null, TenKhachHang = "Khách vãng lai" } }
                .Concat(customers.Select(c => new { MaKhachHang = (int?)c.MaKhachHang, TenKhachHang = c.TenKhachHang })),
                "MaKhachHang", "TenKhachHang");
        }
    }
}