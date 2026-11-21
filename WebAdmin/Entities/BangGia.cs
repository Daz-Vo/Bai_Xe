using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAdmin.Entities;

[Table("bang_gia")]
public class BangGia
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("loai_xe_id")]
    public int LoaiXeId { get; set; }

    [ForeignKey(nameof(LoaiXeId))]
    public LoaiXe? LoaiXe { get; set; }

    [Required]
    [MaxLength(30)]
    [Column("loai_bang_gia")]
    public string LoaiBangGia { get; set; } = "TheoLuot"; // "TheoLuot", "TheoGio", "VeThang"

    [Column("gia_co_ban", TypeName = "decimal(18,2)")]
    public decimal GiaCoBan { get; set; }

    [Column("so_gio_block_dau")]
    public int SoGioBlockDau { get; set; } = 2; // Ví dụ 2 tiếng đầu

    [Column("gia_block_tiep_theo", TypeName = "decimal(18,2)")]
    public decimal GiaBlockTiepTheo { get; set; } = 0; // Mỗi giờ tiếp theo

    [Column("phu_phi_dem", TypeName = "decimal(18,2)")]
    public decimal PhuPhiDem { get; set; } = 0; // Phụ thu gửi qua đêm (22h - 6h)

    [Column("gia_ve_thang", TypeName = "decimal(18,2)")]
    public decimal GiaVeThang { get; set; } = 100000; // Giá vé tháng trọn gói cho loại xe này
}
