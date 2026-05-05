using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.Attributes;

namespace RestaurantManagement.Controllers
{
    [AuthorizeRole("Admin")]
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            ViewBag.UserName = HttpContext.Session.GetString("EmployeeName") ?? "Quản lý";
            return View();
        }

        public IActionResult Categories()
        {
            return RedirectToAction("Index", "Category");
        }

        public IActionResult MenuItems()
        {
            return RedirectToAction("Index", "MenuItem");
        }

        public IActionResult Employees()
        {
            return View();
        }

        public IActionResult Inventory()
        {
            return View();
        }

        public IActionResult Revenue()
        {
            return View();
        }
    }
}