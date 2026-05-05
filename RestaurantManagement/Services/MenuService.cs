using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public class MenuService : IMenuService
    {
        private readonly RestaurantDbContext _context;

        public MenuService(RestaurantDbContext context)
        {
            _context = context;
        }

        #region Category Operations

        public async Task<IEnumerable<DanhMuc>> GetAllCategoriesAsync()
        {
            return await _context.DanhMucs
                .Include(d => d.MonAns)
                .OrderBy(d => d.TenDanhMuc)
                .ToListAsync();
        }

        public async Task<DanhMuc?> GetCategoryByIdAsync(int id)
        {
            return await _context.DanhMucs
                .Include(d => d.MonAns)
                .FirstOrDefaultAsync(d => d.MaDanhMuc == id);
        }

        public async Task<bool> CreateCategoryAsync(CreateCategoryViewModel model)
        {
            try
            {
                // Check if category name already exists
                if (await CategoryExistsAsync(model.TenDanhMuc))
                {
                    return false;
                }

                var category = new DanhMuc
                {
                    TenDanhMuc = model.TenDanhMuc.Trim()
                };

                _context.DanhMucs.Add(category);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateCategoryAsync(int id, UpdateCategoryViewModel model)
        {
            try
            {
                var category = await _context.DanhMucs.FindAsync(id);
                if (category == null)
                {
                    return false;
                }

                // Check if new name already exists (excluding current category)
                if (await CategoryExistsAsync(model.TenDanhMuc, id))
                {
                    return false;
                }

                category.TenDanhMuc = model.TenDanhMuc.Trim();
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            try
            {
                var category = await _context.DanhMucs
                    .Include(d => d.MonAns)
                    .FirstOrDefaultAsync(d => d.MaDanhMuc == id);

                if (category == null)
                {
                    return false;
                }

                // Check if category has menu items
                if (category.MonAns.Any())
                {
                    return false; // Cannot delete category with menu items
                }

                _context.DanhMucs.Remove(category);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CategoryExistsAsync(string name, int? excludeId = null)
        {
            var query = _context.DanhMucs.Where(d => d.TenDanhMuc.ToLower() == name.ToLower().Trim());
            
            if (excludeId.HasValue)
            {
                query = query.Where(d => d.MaDanhMuc != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        #endregion

        #region Menu Item Operations

        public async Task<IEnumerable<MonAn>> GetAllMenuItemsAsync()
        {
            return await _context.MonAns
                .Include(m => m.DanhMuc)
                .OrderBy(m => m.DanhMuc!.TenDanhMuc)
                .ThenBy(m => m.TenMon)
                .ToListAsync();
        }

        public async Task<IEnumerable<MonAn>> GetMenuItemsByCategoryAsync(int categoryId)
        {
            return await _context.MonAns
                .Include(m => m.DanhMuc)
                .Where(m => m.MaDanhMuc == categoryId)
                .OrderBy(m => m.TenMon)
                .ToListAsync();
        }

        public async Task<MonAn?> GetMenuItemByIdAsync(int id)
        {
            return await _context.MonAns
                .Include(m => m.DanhMuc)
                .FirstOrDefaultAsync(m => m.MaMon == id);
        }

        public async Task<bool> CreateMenuItemAsync(CreateMenuItemViewModel model)
        {
            try
            {
                // Validate price
                if (model.Gia < 0)
                {
                    return false;
                }

                // Check if menu item name already exists
                if (await MenuItemExistsAsync(model.TenMon))
                {
                    return false;
                }

                // Check if category exists
                var categoryExists = await _context.DanhMucs.AnyAsync(d => d.MaDanhMuc == model.MaDanhMuc);
                if (!categoryExists)
                {
                    return false;
                }

                var menuItem = new MonAn
                {
                    TenMon = model.TenMon.Trim(),
                    Gia = model.Gia,
                    MaDanhMuc = model.MaDanhMuc
                };

                _context.MonAns.Add(menuItem);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateMenuItemAsync(int id, UpdateMenuItemViewModel model)
        {
            try
            {
                var menuItem = await _context.MonAns.FindAsync(id);
                if (menuItem == null)
                {
                    return false;
                }

                // Validate price
                if (model.Gia < 0)
                {
                    return false;
                }

                // Check if new name already exists (excluding current item)
                if (await MenuItemExistsAsync(model.TenMon, id))
                {
                    return false;
                }

                // Check if category exists
                var categoryExists = await _context.DanhMucs.AnyAsync(d => d.MaDanhMuc == model.MaDanhMuc);
                if (!categoryExists)
                {
                    return false;
                }

                menuItem.TenMon = model.TenMon.Trim();
                menuItem.Gia = model.Gia;
                menuItem.MaDanhMuc = model.MaDanhMuc;

                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteMenuItemAsync(int id)
        {
            try
            {
                var menuItem = await _context.MonAns
                    .Include(m => m.ChiTietHoaDons)
                    .FirstOrDefaultAsync(m => m.MaMon == id);

                if (menuItem == null)
                {
                    return false;
                }

                // Check if menu item is used in any orders
                if (menuItem.ChiTietHoaDons.Any())
                {
                    return false; // Cannot delete menu item that has been ordered
                }

                _context.MonAns.Remove(menuItem);
                await _context.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> MenuItemExistsAsync(string name, int? excludeId = null)
        {
            var query = _context.MonAns.Where(m => m.TenMon.ToLower() == name.ToLower().Trim());
            
            if (excludeId.HasValue)
            {
                query = query.Where(m => m.MaMon != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        #endregion

        #region Display Operations

        public async Task<IEnumerable<MenuDisplayViewModel>> GetMenuForDisplayAsync()
        {
            var categories = await _context.DanhMucs
                .Include(d => d.MonAns)
                .OrderBy(d => d.TenDanhMuc)
                .ToListAsync();

            return categories.Select(c => new MenuDisplayViewModel
            {
                CategoryId = c.MaDanhMuc,
                CategoryName = c.TenDanhMuc,
                MenuItems = c.MonAns.Select(m => new MenuItemDisplayViewModel
                {
                    Id = m.MaMon,
                    Name = m.TenMon,
                    Price = m.Gia,
                    FormattedPrice = m.Gia.ToString("N0") + " VNĐ"
                }).OrderBy(m => m.Name).ToList()
            }).Where(c => c.MenuItems.Any()).ToList();
        }

        public async Task<MenuItemDetailsViewModel?> GetMenuItemDetailsAsync(int id)
        {
            var menuItem = await _context.MonAns
                .Include(m => m.DanhMuc)
                .FirstOrDefaultAsync(m => m.MaMon == id);

            if (menuItem == null)
            {
                return null;
            }

            return new MenuItemDetailsViewModel
            {
                Id = menuItem.MaMon,
                Name = menuItem.TenMon,
                Price = menuItem.Gia,
                FormattedPrice = menuItem.Gia.ToString("N0") + " VNĐ",
                CategoryId = menuItem.MaDanhMuc,
                CategoryName = menuItem.DanhMuc?.TenDanhMuc ?? ""
            };
        }

        #endregion
    }
}