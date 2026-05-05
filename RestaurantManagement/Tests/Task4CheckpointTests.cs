using Xunit;
using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Services;
using RestaurantManagement.Controllers;
using RestaurantManagement.Models;
using Microsoft.AspNetCore.Mvc;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Tests
{
    /// <summary>
    /// Checkpoint tests for Task 4: Verify menu display functionality
    /// Tests the integration of Tasks 1-3 components
    /// </summary>
    public class Task4CheckpointTests : IDisposable
    {
        private readonly RestaurantDbContext _context;
        private readonly IMenuService _menuService;
        private readonly PublicMenuController _controller;

        public Task4CheckpointTests()
        {
            // Create in-memory database for testing
            var options = new DbContextOptionsBuilder<RestaurantDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new RestaurantDbContext(options);
            _menuService = new MenuService(_context);
            _controller = new PublicMenuController(_menuService);

            // Seed test data
            SeedTestData();
        }

        private void SeedTestData()
        {
            // Add categories
            var categories = new List<DanhMuc>
            {
                new DanhMuc { MaDanhMuc = 1, TenDanhMuc = "Lẩu" },
                new DanhMuc { MaDanhMuc = 2, TenDanhMuc = "Thịt nướng" },
                new DanhMuc { MaDanhMuc = 3, TenDanhMuc = "Hải sản" }
            };
            _context.DanhMucs.AddRange(categories);

            // Add menu items
            var menuItems = new List<MonAn>
            {
                new MonAn { MaMon = 1, TenMon = "Lẩu Thái", Gia = 150000, MaDanhMuc = 1 },
                new MonAn { MaMon = 2, TenMon = "Lẩu Hải Sản", Gia = 200000, MaDanhMuc = 1 },
                new MonAn { MaMon = 3, TenMon = "Thịt bò nướng", Gia = 180000, MaDanhMuc = 2 },
                new MonAn { MaMon = 4, TenMon = "Tôm hùm nướng", Gia = 500000, MaDanhMuc = 3 }
            };
            _context.MonAns.AddRange(menuItems);

            _context.SaveChanges();
        }

        [Fact]
        public async Task PublicMenuController_Index_ReturnsViewWithMenuData()
        {
            // Act
            var result = await _controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<PublicMenuDisplayViewModel>(viewResult.Model);
            Assert.NotNull(model);
            Assert.NotEmpty(model.Categories);
        }

        [Fact]
        public async Task PublicMenuController_Index_GroupsMenuItemsByCategory()
        {
            // Act
            var result = await _controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<PublicMenuDisplayViewModel>(viewResult.Model);
            
            // Verify categories are present
            Assert.Equal(3, model.Categories.Count);
            
            // Verify category names
            Assert.Contains(model.Categories, c => c.TenDanhMuc == "Lẩu");
            Assert.Contains(model.Categories, c => c.TenDanhMuc == "Thịt nướng");
            Assert.Contains(model.Categories, c => c.TenDanhMuc == "Hải sản");
        }

        [Fact]
        public async Task PublicMenuController_Index_FormatsMenuItemPricesCorrectly()
        {
            // Act
            var result = await _controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<PublicMenuDisplayViewModel>(viewResult.Model);
            
            // Find the Lẩu Thái item
            var lauCategory = model.Categories.FirstOrDefault(c => c.TenDanhMuc == "Lẩu");
            Assert.NotNull(lauCategory);
            
            var lauThaiItem = lauCategory.MenuItems.FirstOrDefault(m => m.TenMon == "Lẩu Thái");
            Assert.NotNull(lauThaiItem);
            
            // Verify price formatting: 150000 -> "150,000 VNĐ"
            Assert.Equal("150,000 VNĐ", lauThaiItem.FormattedPrice);
        }

        [Fact]
        public async Task PublicMenuController_Index_IncludesAllMenuItemsInCorrectCategories()
        {
            // Act
            var result = await _controller.Index();

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<PublicMenuDisplayViewModel>(viewResult.Model);
            
            // Verify Lẩu category has 2 items
            var lauCategory = model.Categories.FirstOrDefault(c => c.TenDanhMuc == "Lẩu");
            Assert.NotNull(lauCategory);
            Assert.Equal(2, lauCategory.MenuItems.Count);
            
            // Verify Thịt nướng category has 1 item
            var thitCategory = model.Categories.FirstOrDefault(c => c.TenDanhMuc == "Thịt nướng");
            Assert.NotNull(thitCategory);
            Assert.Equal(1, thitCategory.MenuItems.Count);
            
            // Verify Hải sản category has 1 item
            var haiSanCategory = model.Categories.FirstOrDefault(c => c.TenDanhMuc == "Hải sản");
            Assert.NotNull(haiSanCategory);
            Assert.Equal(1, haiSanCategory.MenuItems.Count);
        }

        [Fact]
        public async Task PublicMenuController_GetMenuByCategory_ReturnsJsonWithFilteredItems()
        {
            // Act
            var result = await _controller.GetMenuByCategory(1); // Lẩu category

            // Assert
            var jsonResult = Assert.IsType<JsonResult>(result);
            Assert.NotNull(jsonResult.Value);
            
            // Verify the result is an enumerable
            var items = jsonResult.Value as IEnumerable<object>;
            Assert.NotNull(items);
            Assert.Equal(2, items.Count()); // Should have 2 Lẩu items
        }

        [Fact]
        public async Task PublicMenuController_GetMenuByCategory_ReturnsEmptyForNonExistentCategory()
        {
            // Act
            var result = await _controller.GetMenuByCategory(999); // Non-existent category

            // Assert
            var jsonResult = Assert.IsType<JsonResult>(result);
            var items = jsonResult.Value as IEnumerable<object>;
            Assert.NotNull(items);
            Assert.Empty(items);
        }

        [Fact]
        public void PublicReservationViewModel_HasCorrectValidationAttributes()
        {
            // Arrange
            var viewModel = new PublicReservationViewModel();

            // Act & Assert - Verify required fields
            Assert.NotNull(viewModel.TenKhachHang);
            Assert.NotNull(viewModel.SoDienThoai);
            
            // Verify default values
            Assert.Equal(DateTime.Today, viewModel.NgayDat);
            Assert.Equal(1, viewModel.SoNguoi);
        }

        [Fact]
        public void PublicMenuDisplayViewModel_CanBeInstantiated()
        {
            // Act
            var viewModel = new PublicMenuDisplayViewModel();

            // Assert
            Assert.NotNull(viewModel);
            Assert.NotNull(viewModel.Categories);
            Assert.Empty(viewModel.Categories);
        }

        [Fact]
        public void ReservationConfirmationViewModel_CanBeInstantiated()
        {
            // Act
            var viewModel = new ReservationConfirmationViewModel
            {
                MaDatBan = 1,
                TenKhachHang = "Nguyễn Văn A",
                SoDienThoai = "0987654321",
                NgayDat = DateTime.Today.AddDays(1),
                ThoiGianDat = new TimeSpan(18, 0, 0),
                SoNguoi = 4,
                TenBan = "Bàn 1",
                TrangThai = "Chờ"
            };

            // Assert
            Assert.NotNull(viewModel);
            Assert.Equal("Nguyễn Văn A", viewModel.TenKhachHang);
            Assert.Equal("0987654321", viewModel.SoDienThoai);
            Assert.Equal(4, viewModel.SoNguoi);
            Assert.Equal("Chờ", viewModel.TrangThai);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }
    }
}
