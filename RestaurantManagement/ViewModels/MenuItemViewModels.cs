using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace RestaurantManagement.ViewModels
{
    public class CreateMenuItemViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên món ăn")]
        [StringLength(100, ErrorMessage = "Tên món ăn không được vượt quá 100 ký tự")]
        [Display(Name = "Tên món ăn")]
        public string TenMon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giá (VNĐ)")]
        public decimal Gia { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int MaDanhMuc { get; set; }

        public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    }

    public class UpdateMenuItemViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập tên món ăn")]
        [StringLength(100, ErrorMessage = "Tên món ăn không được vượt quá 100 ký tự")]
        [Display(Name = "Tên món ăn")]
        public string TenMon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Giá (VNĐ)")]
        public decimal Gia { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục")]
        [Display(Name = "Danh mục")]
        public int MaDanhMuc { get; set; }

        public List<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    }

    public class MenuItemListViewModel
    {
        public int MaMon { get; set; }
        public string TenMon { get; set; } = string.Empty;
        public decimal Gia { get; set; }
        public string FormattedPrice { get; set; } = string.Empty;
        public int MaDanhMuc { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool CanDelete { get; set; }
    }

    public class MenuDisplayViewModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public List<MenuItemDisplayViewModel> MenuItems { get; set; } = new List<MenuItemDisplayViewModel>();
    }

    public class MenuItemDisplayViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string FormattedPrice { get; set; } = string.Empty;
    }

    public class MenuItemDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string FormattedPrice { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}