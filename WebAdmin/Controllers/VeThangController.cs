using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAdmin.Data;
using WebAdmin.DTOs;
using WebAdmin.Entities;

namespace WebAdmin.Controllers;

[ApiController]
[Route("api/ve-thang")]
public class VeThangController(BaiXeDbContext context) : ControllerBase
{
    private readonly BaiXeDbContext _context = context;

    /// <summary>
    /// Lấy danh sách vé tháng với bộ lọc tìm kiếm và trạng thái
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> LayDanhSach([FromQuery] string? tuKhoa, [FromQuery] string? locTrangThai, [FromQuery] int? loaiXeId)
    {
        var query = _context.VeThang
            .Include(v => v.LoaiXe)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var tk = tuKhoa.Trim().ToLower();
#pragma warning disable CA1862
            query = query.Where(v =>
                v.TheNfcId.ToLower().Contains(tk) ||
                v.BienSoXe.ToLower().Contains(tk) ||
                v.HoTenChuXe.ToLower().Contains(tk) ||
                (v.SoDienThoai != null && v.SoDienThoai.Contains(tk)));
#pragma warning restore CA1862
        }

        if (loaiXeId.HasValue && loaiXeId.Value > 0)
        {
            var idStr = loaiXeId.Value.ToString();
            query = query.Where(v => v.LoaiXeId == loaiXeId.Value || (v.DanhSachLoaiXeIds != null && v.DanhSachLoaiXeIds.Contains(idStr)));
        }

        var now = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(locTrangThai))
        {
            switch (locTrangThai.ToLower())
            {
                case "con-han":
                    query = query.Where(v => v.TrangThai && v.NgayHetHan >= now);
                    break;
                case "sap-het-han":
                    var sapHet = now.AddDays(5);
                    query = query.Where(v => v.TrangThai && v.NgayHetHan >= now && v.NgayHetHan <= sapHet);
                    break;
                case "het-han":
                    query = query.Where(v => v.NgayHetHan < now);
                    break;
                case "bi-khoa":
                    query = query.Where(v => !v.TrangThai);
                    break;
            }
        }

        var loaiXeDict = await _context.LoaiXe.ToDictionaryAsync(x => x.Id, x => x.TenLoaiXe);

        var danhSach = await query
            .OrderByDescending(v => v.Id)
            .ToListAsync();

        var ketQua = danhSach.Select(v =>
        {
            var conHan = v.TrangThai && v.NgayHetHan >= now;
            var soNgay = (int)Math.Ceiling((v.NgayHetHan - now).TotalDays);
            var cacLoaiXe = v.CacLoaiXeChoPhep;
            var tenCacLoaiXe = string.Join(", ", cacLoaiXe.Select(id => loaiXeDict.TryGetValue(id, out var ten) ? ten : $"Loại #{id}"));
            if (string.IsNullOrWhiteSpace(tenCacLoaiXe)) tenCacLoaiXe = v.LoaiXe?.TenLoaiXe ?? "Không xác định";

            return new ThongTinVeThangDto
            {
                Id = v.Id,
                TheNfcId = v.TheNfcId,
                BienSoXe = v.BienSoXe,
                HoTenChuXe = v.HoTenChuXe,
                SoDienThoai = v.SoDienThoai,
                LoaiXeId = v.LoaiXeId,
                TenLoaiXe = v.LoaiXe?.TenLoaiXe ?? "Không xác định",
                DanhSachLoaiXeIds = cacLoaiXe,
                TenCacLoaiXe = tenCacLoaiXe,
                GiaVe = v.GiaVe,
                NgayBatDau = v.NgayBatDau,
                NgayHetHan = v.NgayHetHan,
                ConHan = conHan,
                SoNgayConLai = soNgay > 0 ? soNgay : 0,
                TrangThai = v.TrangThai,
                GhiChu = v.GhiChu
            };
        });

        return Ok(ketQua);
    }

    /// <summary>
    /// Kiểm tra thẻ NFC xem có phải là vé tháng hay không
    /// </summary>
    [HttpGet("kiem-tra-the/{maThe}")]
    public async Task<IActionResult> KiemTraThe(string maThe)
    {
        if (string.IsNullOrWhiteSpace(maThe)) return BadRequest(new { thongBao = "Mã thẻ không được để trống!" });

        var maTheTrim = maThe.Trim();
        var veThang = await _context.VeThang
            .Include(v => v.LoaiXe)
            .FirstOrDefaultAsync(v => v.TheNfcId == maTheTrim);

        if (veThang == null)
        {
            return Ok(new { hopLe = false, thongBao = "Thẻ này là Vé Vãng Lai (chưa đăng ký vé tháng)." });
        }

        var now = DateTime.UtcNow;
        var conHan = veThang.TrangThai && veThang.NgayHetHan >= now;
        var soNgay = (int)Math.Ceiling((veThang.NgayHetHan - now).TotalDays);

        var loaiXeDict = await _context.LoaiXe.ToDictionaryAsync(x => x.Id, x => x.TenLoaiXe);
        var cacLoaiXe = veThang.CacLoaiXeChoPhep;
        var tenCacLoaiXe = string.Join(", ", cacLoaiXe.Select(id => loaiXeDict.TryGetValue(id, out var ten) ? ten : $"Loại #{id}"));
        if (string.IsNullOrWhiteSpace(tenCacLoaiXe)) tenCacLoaiXe = veThang.LoaiXe?.TenLoaiXe ?? "Xe máy";

        return Ok(new
        {
            hopLe = conHan,
            laVeThang = true,
            id = veThang.Id,
            theNfcId = veThang.TheNfcId,
            bienSoXe = veThang.BienSoXe,
            hoTenChuXe = veThang.HoTenChuXe,
            soDienThoai = veThang.SoDienThoai,
            loaiXeId = veThang.LoaiXeId,
            tenLoaiXe = veThang.LoaiXe?.TenLoaiXe ?? "Xe máy",
            danhSachLoaiXeIds = cacLoaiXe,
            tenCacLoaiXe,
            ngayHetHan = veThang.NgayHetHan,
            soNgayConLai = soNgay > 0 ? soNgay : 0,
            trangThai = veThang.TrangThai,
            thongBao = conHan
                ? $"Vé tháng hợp lệ ({tenCacLoaiXe}): {veThang.HoTenChuXe} ({veThang.BienSoXe}), còn {soNgay} ngày."
                : (veThang.TrangThai ? $"Vé tháng ({tenCacLoaiXe}) ĐÃ HẾT HẠN từ ngày {veThang.NgayHetHan.ToLocalTime():dd/MM/yyyy}!" : $"Vé tháng ({tenCacLoaiXe}) đang bị khóa!")
        });
    }

    /// <summary>
    /// Đăng ký vé tháng mới cho chủ xe
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> DangKy([FromBody] DangKyVeThangDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.TheNfcId))
            return BadRequest(new { thongBao = "Mã thẻ NFC không được để trống!" });

        if (string.IsNullOrWhiteSpace(dto.BienSoXe))
            return BadRequest(new { thongBao = "Biển số xe không được để trống!" });

        if (string.IsNullOrWhiteSpace(dto.HoTenChuXe))
            return BadRequest(new { thongBao = "Họ tên chủ xe không được để trống!" });

        var theId = dto.TheNfcId.Trim();
        var bienSo = dto.BienSoXe.Trim().ToUpper();

        // Tự động làm sạch nếu người dùng quét thẻ rồi gõ dính tiền tố biển số vào ô mã thẻ (ví dụ thẻ 2861053188 + 99)
        if (theId.Length > 10 && bienSo.Length >= 2)
        {
            var tienToBienSo = bienSo[..2];
            if (theId.EndsWith(tienToBienSo, StringComparison.OrdinalIgnoreCase))
            {
                theId = theId[..^tienToBienSo.Length];
            }
        }

        // Kiểm tra xem thẻ này đã được gán cho vé tháng đang hoạt động nào chưa
        var daTonTaiThe = await _context.VeThang
            .AnyAsync(v => v.TheNfcId == theId && v.TrangThai && v.NgayHetHan >= DateTime.UtcNow);

        if (daTonTaiThe)
        {
            return BadRequest(new { thongBao = $"Thẻ NFC [{theId}] hiện đang là vé tháng còn hạn của xe khác!" });
        }

        // Tự động thêm thẻ vào the_nfc nếu chưa có trong kho thẻ
        var coTrongKho = await _context.TheNfc.AnyAsync(t => t.Id == theId);
        if (!coTrongKho)
        {
            _context.TheNfc.Add(new TheNfc
            {
                Id = theId,
                MaInTrenThe = theId,
                NgayCap = DateTime.UtcNow
            });
        }

        var soThang = dto.SoThangDangKy > 0 ? dto.SoThangDangKy : 1;
        var ngayBatDau = dto.NgayBatDau.HasValue
            ? DateTime.SpecifyKind(dto.NgayBatDau.Value.Date, DateTimeKind.Utc)
            : DateTime.UtcNow;
        var ngayHetHan = ngayBatDau.AddMonths(soThang);

        List<int> cacLoaiXe = (dto.DanhSachLoaiXeIds != null && dto.DanhSachLoaiXeIds.Count > 0)
            ? [.. dto.DanhSachLoaiXeIds.Where(id => id > 0).Distinct()]
            : [dto.LoaiXeId > 0 ? dto.LoaiXeId : 1];
        if (cacLoaiXe.Count == 0) cacLoaiXe.Add(1);

        var primaryLoaiXeId = cacLoaiXe.First();
        var danhSachIdsStr = string.Join(",", cacLoaiXe);

        // Lấy bảng giá để tính tổng cước vé tháng cho các loại xe đã chọn
        var bangGia = await _context.BangGia.ToListAsync();
        decimal tongGiaThang1Thang = 0;
        foreach (var lxId in cacLoaiXe)
        {
            var bg = bangGia.FirstOrDefault(b => b.LoaiXeId == lxId);
            if (bg != null && bg.GiaVeThang > 0)
                tongGiaThang1Thang += bg.GiaVeThang;
            else
                tongGiaThang1Thang += (lxId == 2 ? 1200000m : (lxId == 3 ? 50000m : 100000m));
        }

        // Giá mặc định nếu không truyền
        decimal giaVe = dto.GiaVe.HasValue && dto.GiaVe.Value > 0
            ? dto.GiaVe.Value
            : (tongGiaThang1Thang * soThang);

        var veMoi = new VeThang
        {
            TheNfcId = theId,
            BienSoXe = bienSo,
            HoTenChuXe = dto.HoTenChuXe.Trim(),
            SoDienThoai = dto.SoDienThoai?.Trim(),
            LoaiXeId = primaryLoaiXeId,
            DanhSachLoaiXeIds = danhSachIdsStr,
            GiaVe = giaVe,
            NgayBatDau = ngayBatDau,
            NgayHetHan = ngayHetHan,
            TrangThai = true,
            GhiChu = dto.GhiChu?.Trim()
        };

        _context.VeThang.Add(veMoi);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            thanhCong = true,
            thongBao = $"Đăng ký vé tháng thành công cho [{veMoi.HoTenChuXe}] - Xe [{veMoi.BienSoXe}]!",
            id = veMoi.Id
        });
    }

    /// <summary>
    /// Gia hạn thời gian cho vé tháng (+1, +3, +6 tháng)
    /// </summary>
    [HttpPost("{id}/gia-han")]
    public async Task<IActionResult> GiaHan(int id, [FromBody] GiaHanVeThangDto dto)
    {
        var veThang = await _context.VeThang.FindAsync(id);
        if (veThang == null) return NotFound(new { thongBao = "Không tìm thấy vé tháng!" });

        var soThang = dto.SoThangGiaHan > 0 ? dto.SoThangGiaHan : 1;
        var now = DateTime.UtcNow;

        // Nếu vé vẫn còn hạn: gia hạn nối tiếp từ ngày hết hạn cũ.
        // Nếu vé đã quá hạn: tính từ ngày hôm nay.
        if (veThang.NgayHetHan > now)
        {
            veThang.NgayHetHan = veThang.NgayHetHan.AddMonths(soThang);
        }
        else
        {
            veThang.NgayBatDau = now;
            veThang.NgayHetHan = now.AddMonths(soThang);
        }

        veThang.TrangThai = true; // Tự động mở khóa nếu đang bị khóa

        if (dto.SoTienThu.HasValue && dto.SoTienThu.Value > 0)
        {
            veThang.GiaVe = dto.SoTienThu.Value;
        }

        if (!string.IsNullOrWhiteSpace(dto.GhiChu))
        {
            veThang.GhiChu = dto.GhiChu.Trim();
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            thanhCong = true,
            thongBao = $"Đã gia hạn thêm {soThang} tháng! Hạn mới đến: {veThang.NgayHetHan.ToLocalTime():dd/MM/yyyy}",
            ngayHetHan = veThang.NgayHetHan
        });
    }

    /// <summary>
    /// Cập nhật thông tin vé tháng (Mã thẻ, Biển số, Họ tên, SĐT, Loại xe, Thời hạn, Giá vé, Trạng thái, Ghi chú)
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> CapNhat(int id, [FromBody] CapNhatVeThangDto dto)
    {
        var veThang = await _context.VeThang.FindAsync(id);
        if (veThang == null) return NotFound(new { thongBao = "Không tìm thấy vé tháng!" });

        // Cập nhật mã thẻ NFC nếu có thay đổi
        if (!string.IsNullOrWhiteSpace(dto.TheNfcId))
        {
            var theIdMoi = dto.TheNfcId.Trim();
            if (theIdMoi != veThang.TheNfcId)
            {
                var trungThe = await _context.VeThang.AnyAsync(v => v.TheNfcId == theIdMoi && v.Id != id && v.TrangThai && v.NgayHetHan >= DateTime.UtcNow);
                if (trungThe)
                {
                    return BadRequest(new { thongBao = $"Thẻ NFC [{theIdMoi}] đang được gán cho một vé tháng còn hạn khác!" });
                }

                var coTrongKho = await _context.TheNfc.AnyAsync(t => t.Id == theIdMoi);
                if (!coTrongKho)
                {
                    _context.TheNfc.Add(new TheNfc { Id = theIdMoi, MaInTrenThe = theIdMoi, NgayCap = DateTime.UtcNow });
                }

                veThang.TheNfcId = theIdMoi;
            }
        }

        if (!string.IsNullOrWhiteSpace(dto.BienSoXe))
            veThang.BienSoXe = dto.BienSoXe.Trim().ToUpper();

        if (!string.IsNullOrWhiteSpace(dto.HoTenChuXe))
            veThang.HoTenChuXe = dto.HoTenChuXe.Trim();

        veThang.SoDienThoai = dto.SoDienThoai?.Trim();
        
        if (dto.DanhSachLoaiXeIds != null && dto.DanhSachLoaiXeIds.Count > 0)
        {
            List<int> cacLoaiXe = [.. dto.DanhSachLoaiXeIds.Where(x => x > 0).Distinct()];
            if (cacLoaiXe.Count > 0)
            {
                veThang.DanhSachLoaiXeIds = string.Join(",", cacLoaiXe);
                veThang.LoaiXeId = cacLoaiXe[0];
            }
        }
        else if (dto.LoaiXeId > 0)
        {
            veThang.LoaiXeId = dto.LoaiXeId;
            veThang.DanhSachLoaiXeIds = dto.LoaiXeId.ToString();
        }

        if (dto.GiaVe.HasValue && dto.GiaVe.Value >= 0)
        {
            veThang.GiaVe = dto.GiaVe.Value;
        }

        if (dto.NgayBatDau.HasValue)
        {
            veThang.NgayBatDau = DateTime.SpecifyKind(dto.NgayBatDau.Value.Date, DateTimeKind.Utc);
        }

        if (dto.NgayHetHan.HasValue)
        {
            veThang.NgayHetHan = DateTime.SpecifyKind(dto.NgayHetHan.Value.Date, DateTimeKind.Utc);
        }

        if (dto.TrangThai.HasValue)
        {
            veThang.TrangThai = dto.TrangThai.Value;
        }

        veThang.GhiChu = dto.GhiChu?.Trim();

        await _context.SaveChangesAsync();
        return Ok(new { thanhCong = true, thongBao = "Cập nhật thông tin vé tháng thành công!" });
    }

    /// <summary>
    /// Khóa hoặc Mở khóa vé tháng
    /// </summary>
    [HttpPost("{id}/khoa")]
    public async Task<IActionResult> KhoaHoacMoKhoa(int id)
    {
        var veThang = await _context.VeThang.FindAsync(id);
        if (veThang == null) return NotFound(new { thongBao = "Không tìm thấy vé tháng!" });

        veThang.TrangThai = !veThang.TrangThai;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            thanhCong = true,
            trangThai = veThang.TrangThai,
            thongBao = veThang.TrangThai ? "Đã mở khóa vé tháng!" : "Đã tạm khóa vé tháng!"
        });
    }

    /// <summary>
    /// Xóa vé tháng
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Xoa(int id)
    {
        var veThang = await _context.VeThang.FindAsync(id);
        if (veThang == null) return NotFound(new { thongBao = "Không tìm thấy vé tháng!" });

        _context.VeThang.Remove(veThang);
        await _context.SaveChangesAsync();

        return Ok(new { thanhCong = true, thongBao = "Đã xóa vé tháng thành công!" });
    }
}
