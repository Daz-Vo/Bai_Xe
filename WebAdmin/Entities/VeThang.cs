using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAdmin.Entities;

[Table("ve_thang")]
public class VeThang
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("the_nfc_id")]
    public string TheNfcId { get; set; } = string.Empty; // Mã thẻ NFC gắn với vé tháng

    [Required]
    [MaxLength(20)]
    [Column("bien_so_xe")]
    public string BienSoXe { get; set; } = string.Empty; // Biển số xe đăng ký vé tháng

    [Required]
    [MaxLength(100)]
    [Column("ho_ten_chu_xe")]
    public string HoTenChuXe { get; set; } = string.Empty; // Họ tên người đăng ký / cư dân

    [MaxLength(20)]
    [Column("so_dien_thoai")]
    public string? SoDienThoai { get; set; }

    [Column("loai_xe_id")]
    public int LoaiXeId { get; set; } = 1; // 1: Xe máy, 2: Ô tô, 3: Xe đạp

    [ForeignKey(nameof(LoaiXeId))]
    public LoaiXe? LoaiXe { get; set; }

    [MaxLength(100)]
    [Column("danh_sach_loai_xe_ids")]
    public string DanhSachLoaiXeIds { get; set; } = "1"; // Danh sách ID loại xe được áp dụng (vd: "1", "1,2")

    [NotMapped]
    public List<int> CacLoaiXeChoPhep
    {
        get
        {
            if (string.IsNullOrWhiteSpace(DanhSachLoaiXeIds))
            {
                return new List<int> { LoaiXeId };
            }

            var list = DanhSachLoaiXeIds.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => int.TryParse(s, out var id) ? id : 0)
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (!list.Contains(LoaiXeId) && LoaiXeId > 0)
            {
                list.Add(LoaiXeId);
            }

            return list;
        }
    }

    public bool ApDungChoLoaiXe(int loaiXeId)
    {
        return CacLoaiXeChoPhep.Contains(loaiXeId);
    }

    [Column("gia_ve", TypeName = "decimal(18,2)")]
    public decimal GiaVe { get; set; } = 100000; // Số tiền cước tháng

    [Column("ngay_bat_dau")]
    public DateTime NgayBatDau { get; set; } = DateTime.UtcNow;

    [Column("ngay_het_han")]
    public DateTime NgayHetHan { get; set; }

    [Column("trang_thai")]
    public bool TrangThai { get; set; } = true; // true: Đang hoạt động, false: Tạm khóa

    [MaxLength(255)]
    [Column("ghi_chu")]
    public string? GhiChu { get; set; }
}
