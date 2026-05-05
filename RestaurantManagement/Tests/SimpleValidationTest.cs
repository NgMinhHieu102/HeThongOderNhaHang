using System.ComponentModel.DataAnnotations;
using RestaurantManagement.Models;

namespace RestaurantManagement.Tests
{
    /// <summary>
    /// Simple validation tests that can be run without web server
    /// Tests Requirements 10.3, 10.4, 10.5, 10.6
    /// </summary>
    public static class SimpleValidationTest
    {
        public static void RunTests()
        {
            Console.WriteLine("🧪 Running Data Integrity and Validation Tests...\n");

            int passed = 0;
            int total = 0;

            // Test 1: Menu item price validation (Requirement 10.3)
            total++;
            Console.WriteLine("Test 1: Menu Item Price Validation (Req 10.3)");
            if (TestMenuItemPriceValidation())
            {
                Console.WriteLine("✅ PASSED: Menu item price validation works correctly");
                passed++;
            }
            else
            {
                Console.WriteLine("❌ FAILED: Menu item price validation failed");
            }
            Console.WriteLine();

            // Test 2: Inventory quantity validation (Requirement 10.4)
            total++;
            Console.WriteLine("Test 2: Inventory Quantity Validation (Req 10.4)");
            if (TestInventoryQuantityValidation())
            {
                Console.WriteLine("✅ PASSED: Inventory quantity validation works correctly");
                passed++;
            }
            else
            {
                Console.WriteLine("❌ FAILED: Inventory quantity validation failed");
            }
            Console.WriteLine();

            // Test 3: Order item quantity validation
            total++;
            Console.WriteLine("Test 3: Order Item Quantity Validation");
            if (TestOrderItemQuantityValidation())
            {
                Console.WriteLine("✅ PASSED: Order item quantity validation works correctly");
                passed++;
            }
            else
            {
                Console.WriteLine("❌ FAILED: Order item quantity validation failed");
            }
            Console.WriteLine();

            // Test 4: Safe string validation
            total++;
            Console.WriteLine("Test 4: Safe String Validation");
            if (TestSafeStringValidation())
            {
                Console.WriteLine("✅ PASSED: Safe string validation works correctly");
                passed++;
            }
            else
            {
                Console.WriteLine("❌ FAILED: Safe string validation failed");
            }
            Console.WriteLine();

            // Test 5: Business hours validation
            total++;
            Console.WriteLine("Test 5: Business Hours Validation");
            if (TestBusinessHoursValidation())
            {
                Console.WriteLine("✅ PASSED: Business hours validation works correctly");
                passed++;
            }
            else
            {
                Console.WriteLine("❌ FAILED: Business hours validation failed");
            }
            Console.WriteLine();

            // Test 6: Vietnamese phone validation
            total++;
            Console.WriteLine("Test 6: Vietnamese Phone Validation");
            if (TestVietnamesePhoneValidation())
            {
                Console.WriteLine("✅ PASSED: Vietnamese phone validation works correctly");
                passed++;
            }
            else
            {
                Console.WriteLine("❌ FAILED: Vietnamese phone validation failed");
            }
            Console.WriteLine();

            Console.WriteLine(new string('=', 50));
            Console.WriteLine($"📊 Test Results: {passed}/{total} tests passed");
            
            if (passed == total)
            {
                Console.WriteLine("🎉 All validation tests passed! Data integrity and validation is working correctly.");
                Console.WriteLine("🎯 Task 12: Data Integrity and Validation - COMPLETED");
            }
            else
            {
                Console.WriteLine("❌ Some validation tests failed. Please review the implementation.");
            }
        }

        private static bool TestMenuItemPriceValidation()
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
                    return false;
                }

                // Test valid price
                menuItem.Gia = 50000; // Valid price
                validationResults.Clear();
                isValid = Validator.TryValidateObject(menuItem, validationContext, validationResults, true);

                return isValid;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool TestInventoryQuantityValidation()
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
                    return false;
                }

                // Test valid quantity
                inventoryItem.SoLuong = 10; // Valid quantity
                validationResults.Clear();
                isValid = Validator.TryValidateObject(inventoryItem, validationContext, validationResults, true);

                return isValid;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool TestOrderItemQuantityValidation()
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
                    return false;
                }

                // Test valid quantity
                orderItem.SoLuong = 2; // Valid quantity
                validationResults.Clear();
                isValid = Validator.TryValidateObject(orderItem, validationContext, validationResults, true);

                return isValid;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool TestSafeStringValidation()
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
                    return false;
                }

                // Test safe string
                category.TenDanhMuc = "Món chính"; // Safe string
                validationResults.Clear();
                isValid = Validator.TryValidateObject(category, validationContext, validationResults, true);

                return isValid;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool TestBusinessHoursValidation()
        {
            try
            {
                // Test time outside business hours
                var reservation = new DatBan
                {
                    MaKhachHang = 1,
                    MaBan = 1,
                    NgayDat = DateTime.Today.AddDays(1),
                    ThoiGianDat = DateTime.Today.AddDays(1).AddHours(5), // 5 AM - outside business hours
                    SoNguoi = 4,
                    NgayTao = DateTime.Now
                };

                var validationResults = new List<ValidationResult>();
                var validationContext = new ValidationContext(reservation);
                var isValid = Validator.TryValidateObject(reservation, validationContext, validationResults, true);

                // Should fail validation
                if (isValid)
                {
                    return false;
                }

                // Test valid business hours
                reservation.ThoiGianDat = DateTime.Today.AddDays(1).AddHours(14); // 2 PM - within business hours
                validationResults.Clear();
                isValid = Validator.TryValidateObject(reservation, validationContext, validationResults, true);

                return isValid;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool TestVietnamesePhoneValidation()
        {
            try
            {
                // Test invalid phone number
                var customer = new KhachHang
                {
                    TenKhachHang = "Test Customer",
                    SoDienThoai = "123456789", // Invalid phone format
                    NgayTao = DateTime.Now
                };

                var validationResults = new List<ValidationResult>();
                var validationContext = new ValidationContext(customer);
                var isValid = Validator.TryValidateObject(customer, validationContext, validationResults, true);

                // Should fail validation
                if (isValid)
                {
                    return false;
                }

                // Test valid phone number
                customer.SoDienThoai = "0987654321"; // Valid Vietnamese phone
                validationResults.Clear();
                isValid = Validator.TryValidateObject(customer, validationContext, validationResults, true);

                return isValid;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}