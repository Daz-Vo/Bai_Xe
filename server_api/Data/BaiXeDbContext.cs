using Microsoft.EntityFrameworkCore;
using server_api.Entities;

namespace server_api.Data;

public class BaiXeDbContext : DbContext
{
    public BaiXeDbContext(DbContextOptions<BaiXeDbContext> options) : base(options)
    {
    }

    public DbSet<NguoiDung> NguoiDung { get; set; } = null!;
    public DbSet<LoaiXe> LoaiXe { get; set; } = null!;
    public DbSet<BangGia> BangGia { get; set; } = null!;
    public DbSet<TheNfc> TheNfc { get; set; } = null!;
    public DbSet<PhienGuiXe> PhienGuiXe { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tạo Index Unique cho Tên đăng nhập và Mã Thẻ NFC
        modelBuilder.Entity<NguoiDung>()
            .HasIndex(u => u.TenDangNhap)
            .IsUnique();

        modelBuilder.Entity<TheNfc>()
            .HasIndex(t => t.MaTheNfc)
            .IsUnique();

        // Dữ liệu mẫu (Seed Data)
        var adminId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var nhanVienId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        // Mật khẩu mặc định: admin123
        var matKhauAdminHash = BCrypt.Net.BCrypt.HashPassword("admin123");
        var matKhauNhanVienHash = BCrypt.Net.BCrypt.HashPassword("123456");

        modelBuilder.Entity<NguoiDung>().HasData(
            new NguoiDung
            {
                Id = adminId,
                TenDangNhap = "admin",
                MatKhauHash = matKhauAdminHash,
                HoTen = "Quản Trị Viên",
                VaiTro = "Admin",
                TrangThai = true,
                NgayTao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new NguoiDung
            {
                Id = nhanVienId,
                TenDangNhap = "nhanvien1",
                MatKhauHash = matKhauNhanVienHash,
                HoTen = "Nhân Viên Trực Cổng 1",
                VaiTro = "NhanVien",
                TrangThai = true,
                NgayTao = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<LoaiXe>().HasData(
            new LoaiXe { Id = 1, TenLoaiXe = "Xe máy", MoTa = "Các loại xe máy, xe tay ga, xe số" },
            new LoaiXe { Id = 2, TenLoaiXe = "Xe ô tô 4-7 chỗ", MoTa = "Xe ô tô con dưới 9 chỗ" },
            new LoaiXe { Id = 3, TenLoaiXe = "Xe đạp / Xe điện", MoTa = "Xe đạp thường và xe đạp điện" }
        );

        modelBuilder.Entity<BangGia>().HasData(
            new BangGia
            {
                Id = 1,
                LoaiXeId = 1, // Xe máy
                LoaiBangGia = "TheoLuot",
                GiaCoBan = 5000,
                SoGioBlockDau = 4,
                GiaBlockTiepTheo = 2000,
                PhuPhiDem = 5000
            },
            new BangGia
            {
                Id = 2,
                LoaiXeId = 2, // Ô tô
                LoaiBangGia = "TheoGio",
                GiaCoBan = 25000,
                SoGioBlockDau = 2,
                GiaBlockTiepTheo = 10000,
                PhuPhiDem = 30000
            },
            new BangGia
            {
                Id = 3,
                LoaiXeId = 3, // Xe đạp
                LoaiBangGia = "TheoLuot",
                GiaCoBan = 2000,
                SoGioBlockDau = 4,
                GiaBlockTiepTheo = 1000,
                PhuPhiDem = 2000
            }
        );
    }
}
