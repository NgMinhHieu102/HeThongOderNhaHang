using Microsoft.EntityFrameworkCore;
using RestaurantManagement.Models;

namespace RestaurantManagement.Data
{
    public class RestaurantDbContext : DbContext
    {
        public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<KhachHang> KhachHangs { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<MonAn> MonAns { get; set; }
        public DbSet<Ban> Bans { get; set; }
        public DbSet<DatBan> DatBans { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<ChiTietHoaDon> ChiTietHoaDons { get; set; }
        public DbSet<Kho> Khos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure TaiKhoan
            modelBuilder.Entity<TaiKhoan>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Username).IsUnique();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
                entity.Property(e => e.TrangThai).HasMaxLength(20).HasDefaultValue("Hoạt động");
            });

            // Configure NhanVien
            modelBuilder.Entity<NhanVien>(entity =>
            {
                entity.HasKey(e => e.MaNV);
                entity.Property(e => e.TenNV).IsRequired().HasMaxLength(100);
                entity.Property(e => e.VaiTro).HasMaxLength(50);
                
                entity.HasOne(e => e.TaiKhoan)
                    .WithOne(t => t.NhanVien)
                    .HasForeignKey<NhanVien>(e => e.TaiKhoanId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure KhachHang
            modelBuilder.Entity<KhachHang>(entity =>
            {
                entity.HasKey(e => e.MaKhachHang);
                entity.HasIndex(e => e.SoDienThoai).IsUnique();
                entity.Property(e => e.TenKhachHang).IsRequired().HasMaxLength(100);
                entity.Property(e => e.SoDienThoai).IsRequired().HasMaxLength(15);
                entity.Property(e => e.DiaChi).HasMaxLength(200);
                entity.Property(e => e.Email).HasMaxLength(100);
                entity.Property(e => e.NgayTao).IsRequired();
            });

            // Configure DanhMuc
            modelBuilder.Entity<DanhMuc>(entity =>
            {
                entity.HasKey(e => e.MaDanhMuc);
                entity.HasIndex(e => e.TenDanhMuc).IsUnique();
                entity.Property(e => e.TenDanhMuc).IsRequired().HasMaxLength(100);
            });

            // Configure MonAn
            modelBuilder.Entity<MonAn>(entity =>
            {
                entity.HasKey(e => e.MaMon);
                entity.Property(e => e.TenMon).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Gia).HasColumnType("decimal(18,2)");
                
                // Add check constraint for non-negative price (Requirement 10.3)
                entity.HasCheckConstraint("CK_MonAn_Gia_NonNegative", "[Gia] >= 0");
                entity.HasCheckConstraint("CK_MonAn_Gia_Reasonable", "[Gia] <= 999999999.99");
                
                entity.HasOne(e => e.DanhMuc)
                    .WithMany(d => d.MonAns)
                    .HasForeignKey(e => e.MaDanhMuc)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Ban
            modelBuilder.Entity<Ban>(entity =>
            {
                entity.HasKey(e => e.MaBan);
                entity.Property(e => e.TenBan).IsRequired().HasMaxLength(50);
                entity.Property(e => e.TrangThai).HasMaxLength(20).HasDefaultValue("Trống");
            });

            // Configure DatBan
            modelBuilder.Entity<DatBan>(entity =>
            {
                entity.HasKey(e => e.MaDatBan);
                entity.Property(e => e.NgayDat).IsRequired();
                entity.Property(e => e.ThoiGianDat).IsRequired();
                entity.Property(e => e.SoNguoi).IsRequired();
                entity.Property(e => e.TrangThai).HasMaxLength(20).HasDefaultValue("Chờ");
                entity.Property(e => e.GhiChu).HasMaxLength(500);
                entity.Property(e => e.NgayTao).IsRequired();
                
                // Add check constraints for reasonable party size
                entity.HasCheckConstraint("CK_DatBan_SoNguoi_Positive", "[SoNguoi] > 0");
                entity.HasCheckConstraint("CK_DatBan_SoNguoi_Reasonable", "[SoNguoi] <= 50");
                
                entity.HasOne(e => e.KhachHang)
                    .WithMany(k => k.DatBans)
                    .HasForeignKey(e => e.MaKhachHang)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Ban)
                    .WithMany(b => b.DatBans)
                    .HasForeignKey(e => e.MaBan)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure HoaDon
            modelBuilder.Entity<HoaDon>(entity =>
            {
                entity.HasKey(e => e.MaHoaDon);
                entity.Property(e => e.NgayLap).IsRequired();
                entity.Property(e => e.TrangThai).HasMaxLength(20).HasDefaultValue("Chưa thanh toán");
                
                entity.HasOne(e => e.Ban)
                    .WithMany(b => b.HoaDons)
                    .HasForeignKey(e => e.MaBan)
                    .OnDelete(DeleteBehavior.SetNull);
                
                entity.HasOne(e => e.KhachHang)
                    .WithMany(k => k.HoaDons)
                    .HasForeignKey(e => e.MaKhachHang)
                    .OnDelete(DeleteBehavior.SetNull);
                
                entity.HasOne(e => e.NhanVien)
                    .WithMany(n => n.HoaDons)
                    .HasForeignKey(e => e.MaNV)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Configure ChiTietHoaDon
            modelBuilder.Entity<ChiTietHoaDon>(entity =>
            {
                entity.HasKey(e => e.MaCTHD);
                entity.Property(e => e.SoLuong).IsRequired();
                entity.Property(e => e.DonGia).HasColumnType("decimal(18,2)");
                
                // Add check constraints for positive quantity and non-negative price (Requirements 10.3, 10.4)
                entity.HasCheckConstraint("CK_ChiTietHoaDon_SoLuong_Positive", "[SoLuong] > 0");
                entity.HasCheckConstraint("CK_ChiTietHoaDon_DonGia_NonNegative", "[DonGia] >= 0");
                entity.HasCheckConstraint("CK_ChiTietHoaDon_SoLuong_Reasonable", "[SoLuong] <= 999");
                entity.HasCheckConstraint("CK_ChiTietHoaDon_DonGia_Reasonable", "[DonGia] <= 999999999.99");
                
                entity.HasOne(e => e.HoaDon)
                    .WithMany(h => h.ChiTietHoaDons)
                    .HasForeignKey(e => e.MaHoaDon)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.MonAn)
                    .WithMany(m => m.ChiTietHoaDons)
                    .HasForeignKey(e => e.MaMon)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configure Kho
            modelBuilder.Entity<Kho>(entity =>
            {
                entity.HasKey(e => e.MaKho);
                entity.Property(e => e.TenNguyenLieu).IsRequired().HasMaxLength(100);
                entity.Property(e => e.SoLuong).IsRequired();
                entity.Property(e => e.DonViTinh).HasMaxLength(20);
                entity.Property(e => e.GiaNhap).HasColumnType("decimal(18,2)");
                entity.Property(e => e.NgayNhap).IsRequired();
                entity.Property(e => e.NhaCungCap).HasMaxLength(100);
                entity.Property(e => e.TrangThai).HasMaxLength(20).HasDefaultValue("Còn hàng");
                
                // Add check constraints for non-negative quantities and prices (Requirement 10.4)
                entity.HasCheckConstraint("CK_Kho_SoLuong_NonNegative", "[SoLuong] >= 0");
                entity.HasCheckConstraint("CK_Kho_GiaNhap_NonNegative", "[GiaNhap] >= 0");
                entity.HasCheckConstraint("CK_Kho_SoLuong_Reasonable", "[SoLuong] <= 999999");
                entity.HasCheckConstraint("CK_Kho_GiaNhap_Reasonable", "[GiaNhap] <= 999999999.99");
            });
        }
    }
}