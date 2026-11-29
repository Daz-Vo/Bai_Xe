using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAdmin.Entities;

[Table("phien_gui_xe")]
public class PhienGuiXe
{
    [Key]
    [Column("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(50)]
    [Column("the_nfc_id")]
    public string TheNfcId { get; set; } = string.Empty;

    [NotMapped]
    public string MaTheNfc => TheNfcId;

    [Column("loai_xe_id")]
    public int LoaiXeId { get; set; }

    [ForeignKey(nameof(LoaiXeId))]
    public LoaiXe? LoaiXe { get; set; }

    // Biển số xe duy nhất
    [Required]
    [MaxLength(20)]
    [Column("bien_so")]
    public string BienSo { get; set; } = string.Empty;

    // Thời gian và nhân viên vào
    [Column("thoi_gian_vao")]
    public DateTime ThoiGianVao { get; set; } = DateTime.UtcNow;

    [Column("nhan_vien_vao_id")]
    public Guid? NhanVienVaoId { get; set; }

    [ForeignKey(nameof(NhanVienVaoId))]
    public NguoiDung? NhanVienVao { get; set; }

    // Thời gian và nhân viên ra
    [Column("thoi_gian_ra")]
    public DateTime? ThoiGianRa { get; set; }

    [Column("nhan_vien_ra_id")]
    public Guid? NhanVienRaId { get; set; }

    [ForeignKey(nameof(NhanVienRaId))]
    public NguoiDung? NhanVienRa { get; set; }

    // Tài chính & Trạng thái
    [Column("so_tien", TypeName = "decimal(18,2)")]
    public decimal SoTien { get; set; } = 0;

    [Required]
    [MaxLength(20)]
    [Column("trang_thai")]
    public string TrangThai { get; set; } = "DangGui"; // "DangGui", "DaRa", "CanhBao"

    [Column("ghi_chu")]
    public string? GhiChu { get; set; }

    // Đường dẫn file ảnh chụp lúc vào và lúc ra
    [MaxLength(500)]
    [Column("anh_vao")]
    public string? AnhVao { get; set; }

    [MaxLength(500)]
    [Column("anh_ra")]
    public string? AnhRa { get; set; }
}
