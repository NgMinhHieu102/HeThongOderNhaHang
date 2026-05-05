using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Attributes;
using RestaurantManagement.Services;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("Admin", "NhanVien")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var customers = await _customerService.GetCustomersForListAsync();
            var stats = await _customerService.GetCustomerStatsAsync();

            // Filter by search term if provided
            if (!string.IsNullOrEmpty(search))
            {
                customers = customers.Where(c => 
                    c.TenKhachHang.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    c.SoDienThoai.Contains(search) ||
                    (c.Email != null && c.Email.Contains(search, StringComparison.OrdinalIgnoreCase))
                );
            }

            var viewModel = new CustomerSearchViewModel
            {
                SearchTerm = search ?? string.Empty,
                Results = customers.ToList(),
                TotalResults = customers.Count()
            };

            ViewBag.Stats = stats;
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCustomerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if phone number already exists
            if (await _customerService.CustomerExistsAsync(model.SoDienThoai))
            {
                ModelState.AddModelError("SoDienThoai", "Số điện thoại đã tồn tại");
                return View(model);
            }

            var result = await _customerService.CreateCustomerAsync(model);
            if (result)
            {
                TempData["SuccessMessage"] = "Tạo khách hàng thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Có lỗi xảy ra khi tạo khách hàng");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            var model = new UpdateCustomerViewModel
            {
                TenKhachHang = customer.TenKhachHang,
                SoDienThoai = customer.SoDienThoai,
                DiaChi = customer.DiaChi,
                Email = customer.Email
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateCustomerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if phone number already exists (excluding current customer)
            if (await _customerService.CustomerExistsAsync(model.SoDienThoai, id))
            {
                ModelState.AddModelError("SoDienThoai", "Số điện thoại đã tồn tại");
                return View(model);
            }

            var result = await _customerService.UpdateCustomerAsync(id, model);
            if (result)
            {
                TempData["SuccessMessage"] = "Cập nhật khách hàng thành công!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Có lỗi xảy ra khi cập nhật khách hàng");
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var customerDetails = await _customerService.GetCustomerDetailsAsync(id);
            if (customerDetails == null)
            {
                return NotFound();
            }

            return View(customerDetails);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [AuthorizeRole("Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _customerService.DeleteCustomerAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Xóa khách hàng thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể xóa khách hàng. Khách hàng có thể đang có lịch sử đặt bàn.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return Json(new List<object>());
            }

            var customers = await _customerService.SearchCustomersAsync(term);
            var result = customers.Take(10).Select(c => new
            {
                id = c.MaKhachHang,
                name = c.TenKhachHang,
                phone = c.SoDienThoai,
                email = c.Email,
                address = c.DiaChi
            });

            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> CheckPhone(string soDienThoai, int? id)
        {
            var exists = await _customerService.CustomerExistsAsync(soDienThoai, id);
            return Json(!exists);
        }

        [HttpGet]
        public async Task<IActionResult> GetByPhone(string phone)
        {
            var customer = await _customerService.GetCustomerByPhoneAsync(phone);
            if (customer == null)
            {
                return Json(new { found = false });
            }

            return Json(new
            {
                found = true,
                customer = new
                {
                    id = customer.MaKhachHang,
                    name = customer.TenKhachHang,
                    phone = customer.SoDienThoai,
                    email = customer.Email,
                    address = customer.DiaChi
                }
            });
        }
    }
}