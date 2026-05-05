using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Data;
using RestaurantManagement.Models;
using RestaurantManagement.Middleware;
using System.ComponentModel.DataAnnotations;
using ValidationResult = System.ComponentModel.DataAnnotations.ValidationResult;

namespace RestaurantManagement.Tests
{
    /// <summary>
    /// Integration tests for data validation and integrity
    /// Tests Requirements 10.3, 10.4, 10.5, 10.6
    /// </summary>
    public class ValidationIntegrationTests
    {
        private RestaurantDbContext GetInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<RestaurantDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            return new RestaurantDbContext(options);
        }

        /// <summary>
        /// Test Requirement 10.3: Menu item prices must be non-negative
        /// </summary>
        public async Task<bool> TestMenuItemPriceValidation()
        {
            try
            {
                // Test negative price validation
                var menuItem = new MonAn
                {
                    TenMon = "Test Dish",
                    Gia = -100, // Negative price should fail
                    MaDanhMuc = 1
                };

                var validationResults = new List<ValidationResult>();
                var validationContext = new ValidationContext(menuItem);
                var isValid = Validator.TryValidateObject(menuItem, validationContext, validationResults, true);

                // Should fail validation
                if (isValid)
                {
                    Console.WriteLine("❌ FAILED: Negative price was accepted");
                    return false;
                }

                // Test valid price
                menuItem.Gia = 50000; // Valid price
                validationResults.Clear();
                isValid = Validator.TryValidateObject(menuItem, validationContext, validationResults, true);

                if (!isValid)
                {
                    Console.WriteLine("❌ FAILED: Valid price was rejected");
                    return false;
                }

                Console.WriteLine("✅ PASSED: Menu item price validation works correctly");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Test Requirement 10.4: Inventory quantities must be non-negative
        /// </summary>
        public async Task<bool> TestInventoryQuantityValidation()
        {
            try
            {
                // Test negative quantity validation
                var inventoryItem = new Kho
                {
                    TenNguyenLieu = "Test Ingredient",
                    SoLuong = -5, // Negative quantity should fail
                    DonViTinh = "kg",
                    GiaNhap = 10000,
                    NgayNhap = DateTime.Now,
                    NhaCungCap = "Test Supplier"
                };

                var validationResults = new List<ValidationResult>();
                var validationContext = new ValidationContext(inventoryItem);
                var isValid = Validator.TryValidateObject(inventoryItem, validationContext, validationResults, true);

                // Should fail validation
                if (isValid)
                {
                    Console.WriteLine("❌ FAILED: Negative quantity was accepted");
                    return false;
                }

                // Test valid quantity
                inventoryItem.SoLuong = 10; // Valid quantity
                validationResults.Clear();
                isValid = Validator.TryValidateObject(inventoryItem, validationContext, validationResults, true);

                if (!isValid)
                {
                    Console.WriteLine("❌ FAILED: Valid quantity was rejected");
                    return false;
                }

                Console.WriteLine("✅ PASSED: Inventory quantity validation works correctly");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Test Requirement 10.5: Prevent duplicate usernames
        /// </summary>
        public async Task<bool> TestUniqueUsernameValidation()
        {
            try
            {
                using var context = GetInMemoryContext();
                
                // Create first user
                var user1 = new TaiKhoan
                {
                    Username = "testuser",
                    Password = "password123",
                    Role = "NhanVien"
                };

                context.TaiKhoans.Add(user1);
                await context.SaveChangesAsync();

                // Try to create second user with same username
                var user2 = new TaiKhoan
                {
                    Username = "testuser", // Duplicate username
                    Password = "password456",
                    Role = "Admin"
                };

                context.TaiKhoans.Add(user2);

                try
                {
                    await context.SaveChangesAsync();
                    Console.WriteLine("❌ FAILED: Duplicate username was accepted");
                    return false;
                }
                catch (Exception)
                {
                    // Expected to fail due to unique constraint
                    Console.WriteLine("✅ PASSED: Duplicate username was correctly rejected");
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Test order item quantity validation (must be positive)
        /// </summary>
        public async Task<bool> TestOrderItemQuantityValidation()
        {
            try
            {
                // Test zero quantity validation
                var orderItem = new ChiTietHoaDon
                {
                    MaHoaDon = 1,
                    MaMon = 1,
                    SoLuong = 0, // Zero quantity should fail
                    DonGia = 50000
                };

                var validationResults = new List<ValidationResult>();
                var validationContext = new ValidationContext(orderItem);
                var isValid = Validator.TryValidateObject(orderItem, validationContext, validationResults, true);

                // Should fail validation
                if (isValid)
                {
                    Console.WriteLine("❌ FAILED: Zero quantity was accepted");
                    return false;
                }

                // Test valid quantity
                orderItem.SoLuong = 2; // Valid quantity
                validationResults.Clear();
                isValid = Validator.TryValidateObject(orderItem, validationContext, validationResults, true);

                if (!isValid)
                {
                    Console.WriteLine("❌ FAILED: Valid quantity was rejected");
                    return false;
                }

                Console.WriteLine("✅ PASSED: Order item quantity validation works correctly");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Test business rules validation using ValidationService
        /// </summary>
        public async Task<bool> TestBusinessRulesValidation()
        {
            try
            {
                var validationService = new ValidationService(null!);

                // Test reservation business rules
                var reservation = new DatBan
                {
                    MaKhachHang = 1,
                    MaBan = 1,
                    NgayDat = DateTime.Today,
                    ThoiGianDat = DateTime.Now.AddMinutes(15), // Too soon (less than 30 minutes)
                    SoNguoi = 4,
                    NgayTao = DateTime.Now
                };

                var result = await validationService.ValidateBusinessRulesAsync(reservation);

                if (result.IsValid)
                {
                    Console.WriteLine("❌ FAILED: Invalid reservation time was accepted");
                    return false;
                }

                // Test valid reservation
                reservation.ThoiGianDat = DateTime.Now.AddHours(2); // Valid time
                result = await validationService.ValidateBusinessRulesAsync(reservation);

                if (!result.IsValid)
                {
                    Console.WriteLine("❌ FAILED: Valid reservation was rejected");
                    return false;
                }

                Console.WriteLine("✅ PASSED: Business rules validation works correctly");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Test safe string validation
        /// </summary>
        public async Task<bool> TestSafeStringValidation()
        {
            try
            {
                // Test unsafe string
                var category = new DanhMuc
                {
                    TenDanhMuc = "Test<script>alert('xss')</script>" // Unsafe string
                };

                var validationResults = new List<ValidationResult>();
                var validationContext = new ValidationContext(category);
                var isValid = Validator.TryValidateObject(category, validationContext, validationResults, true);

                // Should fail validation
                if (isValid)
                {
                    Console.WriteLine("❌ FAILED: Unsafe string was accepted");
                    return false;
                }

                // Test safe string
                category.TenDanhMuc = "Món chính"; // Safe string
                validationResults.Clear();
                isValid = Validator.TryValidateObject(category, validationContext, validationResults, true);

                if (!isValid)
                {
                    Console.WriteLine("❌ FAILED: Safe string was rejected");
                    return false;
                }

                Console.WriteLine("✅ PASSED: Safe string validation works correctly");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERROR: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Run all validation tests
        /// </summary>
        public async Task<bool> RunAllTests()
        {
            Console.WriteLine("🧪 Running Data Integrity and Validation Tests...\n");

            var tests = new List<(string Name, Func<Task<bool>> Test)>
            {
                ("Menu Item Price Validation (Req 10.3)", TestMenuItemPriceValidation),
                ("Inventory Quantity Validation (Req 10.4)", TestInventoryQuantityValidation),
                ("Unique Username Validation (Req 10.5)", TestUniqueUsernameValidation),
                ("Order Item Quantity Validation", TestOrderItemQuantityValidation),
                ("Business Rules Validation", TestBusinessRulesValidation),
                ("Safe String Validation", TestSafeStringValidation)
            };

            int passed = 0;
            int total = tests.Count;

            foreach (var (name, test) in tests)
            {
                Console.WriteLine($"Running: {name}");
                if (await test())
                {
                    passed++;
                }
                Console.WriteLine();
            }

            Console.WriteLine($"📊 Test Results: {passed}/{total} tests passed");
            
            if (passed == total)
            {
                Console.WriteLine("🎉 All validation tests passed! Data integrity and validation is working correctly.");
                return true;
            }
            else
            {
                Console.WriteLine("❌ Some validation tests failed. Please review the implementation.");
                return false;
            }
        }
    }
}