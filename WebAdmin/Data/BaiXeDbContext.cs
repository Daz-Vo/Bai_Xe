using Microsoft.EntityFrameworkCore;
using WebAdmin.Entities;

namespace WebAdmin.Data;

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
    public DbSet<VeThang> VeThang { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tạo Index Unique cho Tên đăng nhập
        modelBuilder.Entity<NguoiDung>()
            .HasIndex(u => u.TenDangNhap)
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
                PhuPhiDem = 5000,
                GiaVeThang = 100000
            },
            new BangGia
            {
                Id = 2,
                LoaiXeId = 2, // Ô tô
                LoaiBangGia = "TheoGio",
                GiaCoBan = 25000,
                SoGioBlockDau = 2,
                GiaBlockTiepTheo = 10000,
                PhuPhiDem = 30000,
                GiaVeThang = 1200000
            },
            new BangGia
            {
                Id = 3,
                LoaiXeId = 3, // Xe đạp
                LoaiBangGia = "TheoLuot",
                GiaCoBan = 2000,
                SoGioBlockDau = 4,
                GiaBlockTiepTheo = 1000,
                PhuPhiDem = 2000,
                GiaVeThang = 50000
            }
        );
    }

    /// <summary>
    /// Tự động áp dụng EF Core Migrations khi ứng dụng khởi động.
    /// Nếu CSDL đã có sẵn dữ liệu trước đó, tự động đồng bộ bảng __EFMigrationsHistory
    /// và gỡ bỏ các ràng buộc cũ để các lần sau chỉ cần chạy Migration.
    /// </summary>
    public static void ApDungMigrationTuDong(BaiXeDbContext context)
    {
        try
        {
            var sqlInitHistory = @"
                IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
                BEGIN
                    CREATE TABLE [__EFMigrationsHistory] (
                        [MigrationId] nvarchar(150) NOT NULL,
                        [ProductVersion] nvarchar(32) NOT NULL,
                        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
                    );
                END;

                -- Nếu CSDL đã có bảng loai_xe hoặc the_nfc thì đánh dấu InitialCreate là đã áp dụng
                IF OBJECT_ID(N'[dbo].[loai_xe]') IS NOT NULL
                BEGIN
                    IF NOT EXISTS (SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = '20261117043035_InitialCreate')
                    BEGIN
                        INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
                        VALUES ('20261117043035_InitialCreate', '10.0.14');
                    END;
                END;

                -- Xóa bỏ khóa ngoại giữa phien_gui_xe và the_nfc nếu còn tồn tại
                IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_phien_gui_xe_the_nfc_the_nfc_id')
                BEGIN
                    ALTER TABLE dbo.phien_gui_xe DROP CONSTRAINT FK_phien_gui_xe_the_nfc_the_nfc_id;
                END;

                -- Tự động khởi tạo bảng ve_thang nếu chưa có
                IF OBJECT_ID(N'[dbo].[ve_thang]') IS NULL
                BEGIN
                    CREATE TABLE [dbo].[ve_thang] (
                        [id] int IDENTITY(1,1) NOT NULL,
                        [the_nfc_id] nvarchar(50) NOT NULL,
                        [bien_so_xe] nvarchar(20) NOT NULL,
                        [ho_ten_chu_xe] nvarchar(100) NOT NULL,
                        [so_dien_thoai] nvarchar(20) NULL,
                        [loai_xe_id] int NOT NULL DEFAULT 1,
                        [danh_sach_loai_xe_ids] nvarchar(100) NOT NULL DEFAULT '1',
                        [gia_ve] decimal(18,2) NOT NULL DEFAULT 100000,
                        [ngay_bat_dau] datetime2 NOT NULL DEFAULT GETUTCDATE(),
                        [ngay_het_han] datetime2 NOT NULL,
                        [trang_thai] bit NOT NULL DEFAULT 1,
                        [ghi_chu] nvarchar(255) NULL,
                        CONSTRAINT [PK_ve_thang] PRIMARY KEY CLUSTERED ([id] ASC)
                    );
                END;

                -- Thêm cột gia_ve_thang vào bang_gia nếu chưa có
                IF COL_LENGTH('dbo.bang_gia', 'gia_ve_thang') IS NULL
                BEGIN
                    ALTER TABLE dbo.bang_gia ADD [gia_ve_thang] decimal(18,2) NOT NULL DEFAULT 100000;
                    EXEC(N'UPDATE dbo.bang_gia SET [gia_ve_thang] = 100000 WHERE loai_xe_id = 1;
                          UPDATE dbo.bang_gia SET [gia_ve_thang] = 1200000 WHERE loai_xe_id = 2;
                          UPDATE dbo.bang_gia SET [gia_ve_thang] = 50000 WHERE loai_xe_id = 3;');
                END;

                -- Thêm cột danh_sach_loai_xe_ids vào ve_thang nếu bảng đã tạo từ trước
                IF OBJECT_ID(N'[dbo].[ve_thang]') IS NOT NULL
                BEGIN
                    IF COL_LENGTH('dbo.ve_thang', 'danh_sach_loai_xe_ids') IS NULL
                    BEGIN
                        ALTER TABLE dbo.ve_thang ADD [danh_sach_loai_xe_ids] nvarchar(100) NOT NULL DEFAULT '1';
                        EXEC(N'UPDATE dbo.ve_thang SET [danh_sach_loai_xe_ids] = CAST(loai_xe_id AS nvarchar(10));');
                    END;
                END;

                -- Thêm cột anh_vao và anh_ra vào phien_gui_xe nếu chưa có
                IF OBJECT_ID(N'[dbo].[phien_gui_xe]') IS NOT NULL
                BEGIN
                    IF COL_LENGTH('dbo.phien_gui_xe', 'anh_vao') IS NULL
                    BEGIN
                        ALTER TABLE dbo.phien_gui_xe ADD [anh_vao] nvarchar(500) NULL;
                    END;
                    IF COL_LENGTH('dbo.phien_gui_xe', 'anh_ra') IS NULL
                    BEGIN
                        ALTER TABLE dbo.phien_gui_xe ADD [anh_ra] nvarchar(500) NULL;
                    END;
                END;
            ";
            context.Database.ExecuteSqlRaw(sqlInitHistory);

            // Tự động áp dụng các Migration mới
            context.Database.Migrate();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[EF Core Migration Info]: {ex.Message}");
        }
    }

    /// <summary>
    /// Tương thích ngược: Đồng bộ cấu trúc thẻ NFC và chạy Migration
    /// </summary>
    public static void DongBoCauTrucTheNfc(BaiXeDbContext context)
    {
        ApDungMigrationTuDong(context);
    }
}
