using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace server_api.Entities;

[Table("nguoi_dung")]
public class NguoiDung
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(50)]
    [Column("ten_dang_nhap")]
    public string TenDangNhap { get; set; } = string.Empty;

    [Required]
    [Column("mat_khau_hash")]
    public string MatKhauHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("ho_ten")]
    public string HoTen { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [Column("vai_tro")]
    public string VaiTro { get; set; } = "NhanVien"; // "Admin", "NhanVien"

    [Column("trang_thai")]
    public bool TrangThai { get; set; } = true;

    [Column("ngay_tao")]
    public DateTime NgayTao { get; set; } = DateTime.UtcNow;
}
