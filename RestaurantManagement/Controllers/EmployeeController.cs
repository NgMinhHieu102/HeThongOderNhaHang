using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("NhanVien", "Admin")]
    public class EmployeeController : Controller
    {
        public IActionResult Dashboard()
        {
            ViewBag.UserName = HttpContext.Session.GetString("EmployeeName") ?? "Nhân viên";
            return View();
        }

        public IActionResult Tables()
        {
            return RedirectToAction("Index", "Table");
        }

        public IActionResult Orders()
        {
            return View();
        }

        public IActionResult Menu()
        {
            return RedirectToAction("Index", "Menu");
        }

        public IActionResult Customers()
        {
            return View();
        }
    }
}