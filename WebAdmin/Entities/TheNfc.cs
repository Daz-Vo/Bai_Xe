using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAdmin.Entities;

[Table("the_nfc")]
public class TheNfc
{
    [Key]
    [MaxLength(50)]
    [Column("id")]
    public string Id { get; set; } = string.Empty; // Mã thẻ NFC (UID vật lý đọc từ thẻ, vd: 3201163713)

    [MaxLength(50)]
    [Column("ma_in_tren_the")]
    public string? MaInTrenThe { get; set; }

    [Column("ngay_cap")]
    public DateTime NgayCap { get; set; } = DateTime.UtcNow;

    // Thuộc tính tiện ích tương thích ngược
    [NotMapped]
    public string MaTheNfc => Id;
}
