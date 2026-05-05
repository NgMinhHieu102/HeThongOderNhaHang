using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Models;
using System.Security.Cryptography;
using System.Text;

namespace RestaurantManagement.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(RestaurantDbContext context)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Check if data already exists
            if (await context.TaiKhoans.AnyAsync())
            {
                return; // Database has been seeded
            }

            // Seed Categories (DanhMuc)
            var categories = new List<DanhMuc>
            {
                new DanhMuc { TenDanhMuc = "Lẩu" },
                new DanhMuc { TenDanhMuc = "Thịt nướng" },
                new DanhMuc { TenDanhMuc = "Hải sản" },
                new DanhMuc { TenDanhMuc = "Rau củ" },
                new DanhMuc { TenDanhMuc = "Đồ uống" },
                new DanhMuc { TenDanhMuc = "Tráng miệng" }
            };
            await context.DanhMucs.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            // Seed Tables (Ban)
            var tables = new List<Ban>();
            for (int i = 1; i <= 20; i++)
            {
                tables.Add(new Ban 
                { 
                    TenBan = $"Bàn {i:D2}",
                    TrangThai = "Trống"
                });
            }
            await context.Bans.AddRangeAsync(tables);
            await context.SaveChangesAsync();

            // Seed Admin Account
            var adminAccount = new TaiKhoan
            {
                Username = "admin",
                Password = HashPassword("admin123"),
                Role = "Admin",
                TrangThai = "Hoạt động"
            };
            await context.TaiKhoans.AddAsync(adminAccount);
            await context.SaveChangesAsync();

            // Seed Admin Employee
            var adminEmployee = new NhanVien
            {
                TenNV = "Quản lý hệ thống",
                VaiTro = "Quản lý",
                TaiKhoanId = adminAccount.Id
            };
            await context.NhanViens.AddAsync(adminEmployee);

            // Seed Sample Employee Account
            var employeeAccount = new TaiKhoan
            {
                Username = "nhanvien01",
                Password = HashPassword("nv123"),
                Role = "NhanVien",
                TrangThai = "Hoạt động"
            };
            await context.TaiKhoans.AddAsync(employeeAccount);
            await context.SaveChangesAsync();

            var employee = new NhanVien
            {
                TenNV = "Nguyễn Văn A",
                VaiTro = "Nhân viên",
                TaiKhoanId = employeeAccount.Id
            };
            await context.NhanViens.AddAsync(employee);

            // Seed Menu Items (MonAn)
            var menuItems = new List<MonAn>
            {
                // Lẩu
                new MonAn { TenMon = "Lẩu Thái", Gia = 250000, MaDanhMuc = 1 },
                new MonAn { TenMon = "Lẩu chua cay", Gia = 220000, MaDanhMuc = 1 },
                new MonAn { TenMon = "Lẩu nấm", Gia = 200000, MaDanhMuc = 1 },
                
                // Thịt nướng
                new MonAn { TenMon = "Thịt bò nướng", Gia = 180000, MaDanhMuc = 2 },
                new MonAn { TenMon = "Thịt heo nướng", Gia = 150000, MaDanhMuc = 2 },
                new MonAn { TenMon = "Gà nướng", Gia = 160000, MaDanhMuc = 2 },
                
                // Hải sản
                new MonAn { TenMon = "Tôm nướng", Gia = 200000, MaDanhMuc = 3 },
                new MonAn { TenMon = "Cua rang me", Gia = 300000, MaDanhMuc = 3 },
                new MonAn { TenMon = "Cá nướng", Gia = 250000, MaDanhMuc = 3 },
                
                // Rau củ
                new MonAn { TenMon = "Rau muống", Gia = 30000, MaDanhMuc = 4 },
                new MonAn { TenMon = "Bắp cải", Gia = 25000, MaDanhMuc = 4 },
                new MonAn { TenMon = "Nấm kim châm", Gia = 40000, MaDanhMuc = 4 },
                
                // Đồ uống
                new MonAn { TenMon = "Bia Saigon", Gia = 25000, MaDanhMuc = 5 },
                new MonAn { TenMon = "Nước ngọt", Gia = 15000, MaDanhMuc = 5 },
                new MonAn { TenMon = "Trà đá", Gia = 10000, MaDanhMuc = 5 },
                
                // Tráng miệng
                new MonAn { TenMon = "Chè đậu xanh", Gia = 20000, MaDanhMuc = 6 },
                new MonAn { TenMon = "Kem", Gia = 25000, MaDanhMuc = 6 }
            };
            await context.MonAns.AddRangeAsync(menuItems);

            // Seed Sample Customers
            var customers = new List<KhachHang>
            {
                new KhachHang { TenKhachHang = "Nguyễn Thị B", SoDienThoai = "0123456789", NgayTao = DateTime.Now },
                new KhachHang { TenKhachHang = "Trần Văn C", SoDienThoai = "0987654321", NgayTao = DateTime.Now },
                new KhachHang { TenKhachHang = "Lê Thị D", SoDienThoai = "0555123456", NgayTao = DateTime.Now }
            };
            await context.KhachHangs.AddRangeAsync(customers);

            // Seed Sample Inventory
            var inventory = new List<Kho>
            {
                new Kho 
                { 
                    TenNguyenLieu = "Thịt bò", 
                    SoLuong = 50, 
                    DonViTinh = "kg", 
                    GiaNhap = 300000, 
                    NgayNhap = DateTime.Now.AddDays(-5),
                    NhaCungCap = "Công ty TNHH Thực phẩm ABC",
                    TrangThai = "Còn hàng"
                },
                new Kho 
                { 
                    TenNguyenLieu = "Rau muống", 
                    SoLuong = 20, 
                    DonViTinh = "kg", 
                    GiaNhap = 15000, 
                    NgayNhap = DateTime.Now.AddDays(-2),
                    NhaCungCap = "Nông trại XYZ",
                    TrangThai = "Còn hàng"
                },
                new Kho 
                { 
                    TenNguyenLieu = "Tôm tươi", 
                    SoLuong = 10, 
                    DonViTinh = "kg", 
                    GiaNhap = 250000, 
                    NgayNhap = DateTime.Now.AddDays(-1),
                    NhaCungCap = "Chợ hải sản Bến Thành",
                    TrangThai = "Còn hàng"
                }
            };
            await context.Khos.AddRangeAsync(inventory);

            await context.SaveChangesAsync();
        }

        private static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}