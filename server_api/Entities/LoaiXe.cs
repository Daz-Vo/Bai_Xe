using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace server_api.Entities;

[Table("loai_xe")]
public class LoaiXe
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("ten_loai_xe")]
    public string TenLoaiXe { get; set; } = string.Empty; // Xe máy, Ô tô 4-7 chỗ, Xe đạp điện...

    [MaxLength(200)]
    [Column("mo_ta")]
    public string? MoTa { get; set; }
}
