using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace server_api.Entities;

[Table("the_nfc")]
public class TheNfc
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(50)]
    [Column("ma_the_nfc")]
    public string MaTheNfc { get; set; } = string.Empty; // Mã UID vật lý đọc từ thẻ

    [MaxLength(50)]
    [Column("ma_in_tren_the")]
    public string? MaInTrenThe { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("loai_the")]
    public string LoaiThe { get; set; } = "VangLai"; // "VangLai", "VeThang"

    [Required]
    [MaxLength(20)]
    [Column("trang_thai")]
    public string TrangThai { get; set; } = "HoatDong"; // "HoatDong", "Khoa", "BaoMat"

    [Column("ngay_cap")]
    public DateTime NgayCap { get; set; } = DateTime.UtcNow;
}
