using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAdmin.Data;
using WebAdmin.DTOs;
using WebAdmin.Entities;
using WebAdmin.Services;

namespace WebAdmin.Controllers;

[ApiController]
[Route("api/tram")]
public class TramController : ControllerBase
{
    private readonly BaiXeDbContext _context;
    private readonly ITinhTienService _tinhTienService;

    public TramController(BaiXeDbContext context, ITinhTienService tinhTienService)
    {
        _context = context;
        _tinhTienService = tinhTienService;
    }

    /// <summary>
    /// Tiếp nhận xe vào cổng: quẹt thẻ NFC và ghi nhận biển số
    /// </summary>
    [HttpPost("xe-vao")]
    public async Task<IActionResult> XuLyXeVao([FromBody] YeuCauXeVaoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.MaTheNfc) || string.IsNullOrWhiteSpace(dto.BienSo))
        {
            return BadRequest(new { thongBao = "Mã thẻ NFC và Biển số xe không được để trống!" });
        }

        var bienSoChuan = dto.BienSo.Trim().ToUpper();
        var bienSoSoSanh = bienSoChuan.Replace(".", "").Replace("-", "").Replace(" ", "");

        // Lấy danh sách các phiếu đang gửi trong bãi (trạng thái "DangGui")
        var danhSachDangGui = await _context.PhienGuiXe
            .Where(p => p.TrangThai == "DangGui")
            .ToListAsync();

        // 1. Kiểm tra biển số xe có đang gửi trong bãi không
        var phienBienSoDangGui = danhSachDangGui.FirstOrDefault(p =>
            p.BienSo.Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "") == bienSoSoSanh);

        if (phienBienSoDangGui != null)
        {
            var gioVao = phienBienSoDangGui.ThoiGianVao.ToLocalTime().ToString("HH:mm dd/MM/yyyy");
            var theCu = string.IsNullOrEmpty(phienBienSoDangGui.TheNfcId) ? "---" : phienBienSoDangGui.TheNfcId;
            return BadRequest(new { thongBao = $"Xe biển số '{bienSoChuan}' hiện đang gửi trong bãi (vào lúc {gioVao}, thẻ: {theCu}) chưa check-out!" });
        }

        var maTheTrim = dto.MaTheNfc.Trim();

        // 2. Kiểm tra xem thẻ này có đang giữ xe khác chưa ra không
        var phienTheDangGui = danhSachDangGui.FirstOrDefault(p => p.TheNfcId == maTheTrim);
        if (phienTheDangGui != null)
        {
            var gioVao = phienTheDangGui.ThoiGianVao.ToLocalTime().ToString("HH:mm dd/MM/yyyy");
            return BadRequest(new { thongBao = $"Thẻ NFC '{maTheTrim}' đang được sử dụng cho xe '{phienTheDangGui.BienSo}' (vào lúc {gioVao}) chưa ra khỏi bãi!" });
        }

        // Tạo phiên gửi xe mới
        var phienMoi = new PhienGuiXe
        {
            TheNfcId = maTheTrim,
            LoaiXeId = dto.LoaiXeId,
            BienSo = bienSoChuan,
            ThoiGianVao = DateTime.UtcNow,
            NhanVienVaoId = dto.NhanVienVaoId,
            TrangThai = "DangGui",
            AnhVao = dto.AnhVao
        };

        _context.PhienGuiXe.Add(phienMoi);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            thanhCong = true,
            thongBao = "Cho xe vào thành công!",
            phienGuiXeId = phienMoi.Id,
            bienSo = phienMoi.BienSo,
            thoiGianVao = phienMoi.ThoiGianVao,
            anhVao = phienMoi.AnhVao
        });
    }

    /// <summary>
    /// Quẹt thẻ tại cổng ra để tính tiền trước khi xác nhận cho xe ra
    /// </summary>
    [HttpPost("tinh-tien")]
    public async Task<IActionResult> TinhTienXeRa([FromBody] YeuCauXeRaDto dto)
    {
        var maTheTrim = dto.MaTheNfc.Trim();

        var phienGuiXe = await _context.PhienGuiXe
            .Include(p => p.LoaiXe)
            .FirstOrDefaultAsync(p => p.TheNfcId == maTheTrim && p.TrangThai == "DangGui");

        if (phienGuiXe == null)
        {
            return BadRequest(new { thongBao = "Thẻ này hiện không có xe nào đang gửi trong bãi!" });
        }

        var bangGia = await _context.BangGia
            .FirstOrDefaultAsync(b => b.LoaiXeId == phienGuiXe.LoaiXeId);

        if (bangGia == null)
        {
            bangGia = new BangGia { LoaiBangGia = "TheoLuot", GiaCoBan = 5000, SoGioBlockDau = 4, GiaBlockTiepTheo = 2000 };
        }

        var thoiGianHienTai = DateTime.UtcNow;

        // Kiểm tra vé tháng (ưu tiên mã thẻ, dự phòng theo biển số xe)
        var veThang = await _context.VeThang
            .Include(v => v.LoaiXe)
            .FirstOrDefaultAsync(v => v.TheNfcId == maTheTrim && v.TrangThai);

        if (veThang == null && !string.IsNullOrWhiteSpace(phienGuiXe.BienSo))
        {
            var danhSachVeThang = await _context.VeThang
                .Include(v => v.LoaiXe)
                .Where(v => v.TrangThai)
                .ToListAsync();

            veThang = danhSachVeThang.FirstOrDefault(v => v.KhopBienSo(phienGuiXe.BienSo));
            if (veThang != null && veThang.TheNfcId != maTheTrim)
            {
                veThang.TheNfcId = maTheTrim;
                await _context.SaveChangesAsync();
            }
        }

        bool laVeThangConHan = false;
        decimal soTien = 0;
        string? thongTinVeThang = null;

        if (veThang != null)
        {
            var loaiXeList = await _context.LoaiXe.ToDictionaryAsync(x => x.Id, x => x.TenLoaiXe);
            var tenCacLoaiXe = string.Join(", ", veThang.CacLoaiXeChoPhep.Select(id => loaiXeList.TryGetValue(id, out var name) ? name : $"Loại #{id}"));
            if (string.IsNullOrWhiteSpace(tenCacLoaiXe)) tenCacLoaiXe = veThang.LoaiXe?.TenLoaiXe ?? "Không xác định";

            bool bienSoHopLe = veThang.KhopBienSo(phienGuiXe.BienSo);
            bool loaiXeHopLe = veThang.ApDungChoLoaiXe(phienGuiXe.LoaiXeId);
            bool conHan = veThang.NgayHetHan >= thoiGianHienTai;

            if (!bienSoHopLe)
            {
                // Thẻ vé tháng nhưng xe không phải
                soTien = _tinhTienService.TinhTienGuiXe(bangGia, phienGuiXe.ThoiGianVao, thoiGianHienTai, "VangLai");
                thongTinVeThang = $"⚠️ THẺ VÉ THÁNG NHƯNG KHÔNG ĐÚNG XE! (Đăng ký: {veThang.BienSoXe}, xe thực tế: {phienGuiXe.BienSo}) - Thu phí vé vãng lai";
            }
            else if (!conHan)
            {
                // Vé tháng hết hạn
                soTien = _tinhTienService.TinhTienGuiXe(bangGia, phienGuiXe.ThoiGianVao, thoiGianHienTai, "VangLai");
                thongTinVeThang = $"⚠️ VÉ THÁNG ({tenCacLoaiXe}) ĐÃ HẾT HẠN từ {veThang.NgayHetHan.ToLocalTime():dd/MM/yyyy} - Thu phí vé vãng lai";
            }
            else if (!loaiXeHopLe)
            {
                soTien = _tinhTienService.TinhTienGuiXe(bangGia, phienGuiXe.ThoiGianVao, thoiGianHienTai, "VangLai");
                thongTinVeThang = $"⚠️ Thẻ vé tháng ({tenCacLoaiXe}) không áp dụng cho [{phienGuiXe.LoaiXe?.TenLoaiXe}] - Thu phí vé vãng lai";
            }
            else
            {
                laVeThangConHan = true;
                soTien = 0m;
                thongTinVeThang = $"🎟️ Vé Tháng ({tenCacLoaiXe}): {veThang.HoTenChuXe} (Hạn: {veThang.NgayHetHan.ToLocalTime():dd/MM/yyyy})";
            }
        }
        else
        {
            soTien = _tinhTienService.TinhTienGuiXe(bangGia, phienGuiXe.ThoiGianVao, thoiGianHienTai, "VangLai");
        }

        var tongSoGio = Math.Round((thoiGianHienTai - phienGuiXe.ThoiGianVao).TotalHours, 1);

        bool khopBienSo = true;
        if (!string.IsNullOrWhiteSpace(dto.BienSoQuetRa))
        {
            var bienSoRaChuan = dto.BienSoQuetRa.Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");
            var bienSoGocChuan = phienGuiXe.BienSo.Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");
            khopBienSo = bienSoRaChuan == bienSoGocChuan;
        }

        return Ok(new KetQuaTinhTienDto
        {
            PhienGuiXeId = phienGuiXe.Id,
            MaTheNfc = maTheTrim,
            BienSo = phienGuiXe.BienSo,
            BienSoQuetRa = dto.BienSoQuetRa,
            KhopBienSo = khopBienSo,
            ThoiGianVao = phienGuiXe.ThoiGianVao,
            ThoiGianRa = thoiGianHienTai,
            TongSoGio = tongSoGio,
            SoTien = soTien,
            TenLoaiXe = phienGuiXe.LoaiXe?.TenLoaiXe ?? "Không xác định",
            LaVeThang = laVeThangConHan,
            ThongTinVeThang = thongTinVeThang,
            AnhVao = phienGuiXe.AnhVao
        });
    }

    /// <summary>
    /// Xác nhận thanh toán và cho xe ra cổng
    /// </summary>
    [HttpPost("xe-ra")]
    public async Task<IActionResult> XuLyXeRa([FromBody] YeuCauXeRaDto dto)
    {
        var maTheTrim = dto.MaTheNfc.Trim();

        var phienGuiXe = await _context.PhienGuiXe
            .FirstOrDefaultAsync(p => p.TheNfcId == maTheTrim && p.TrangThai == "DangGui");

        if (phienGuiXe == null)
        {
            return BadRequest(new { thongBao = "Không có phiên gửi xe đang hoạt động cho thẻ này!" });
        }

        if (!string.IsNullOrWhiteSpace(dto.BienSoQuetRa))
        {
            var bienSoRaChuan = dto.BienSoQuetRa.Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");
            var bienSoGocChuan = phienGuiXe.BienSo.Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");
            if (bienSoRaChuan != bienSoGocChuan)
            {
                return BadRequest(new { thongBao = $"Biển số xe ra ({dto.BienSoQuetRa}) không khớp với biển số lúc vào ({phienGuiXe.BienSo})!" });
            }
        }

        var thoiGianRa = DateTime.UtcNow;
        decimal soTien = 0;

        // Kiểm tra vé tháng (ưu tiên mã thẻ, dự phòng theo biển số)
        var veThang = await _context.VeThang
            .FirstOrDefaultAsync(v => v.TheNfcId == maTheTrim && v.TrangThai);

        if (veThang == null && !string.IsNullOrWhiteSpace(phienGuiXe.BienSo))
        {
            var danhSachVeThang = await _context.VeThang
                .Where(v => v.TrangThai)
                .ToListAsync();

            veThang = danhSachVeThang.FirstOrDefault(v => v.KhopBienSo(phienGuiXe.BienSo));
            if (veThang != null && veThang.TheNfcId != maTheTrim)
            {
                veThang.TheNfcId = maTheTrim;
                await _context.SaveChangesAsync();
            }
        }

        bool laVeThangHopLe = veThang != null 
            && veThang.KhopBienSo(phienGuiXe.BienSo) 
            && veThang.ApDungChoLoaiXe(phienGuiXe.LoaiXeId) 
            && veThang.NgayHetHan >= thoiGianRa;

        if (laVeThangHopLe)
        {
            soTien = 0m; // Vé tháng miễn phí
        }
        else
        {
            var bangGia = await _context.BangGia.FirstOrDefaultAsync(b => b.LoaiXeId == phienGuiXe.LoaiXeId);
            soTien = _tinhTienService.TinhTienGuiXe(bangGia ?? new BangGia { GiaCoBan = 5000 }, phienGuiXe.ThoiGianVao, thoiGianRa, "VangLai");
        }

        phienGuiXe.ThoiGianRa = thoiGianRa;
        phienGuiXe.NhanVienRaId = dto.NhanVienRaId;
        phienGuiXe.SoTien = soTien;
        phienGuiXe.TrangThai = "DaRa";

        // Sau khi hoàn thành lượt gửi, xóa luôn ảnh trên ổ cứng để tránh nặng hệ thống
        if (!string.IsNullOrWhiteSpace(phienGuiXe.AnhVao))
        {
            XoaFileAnh(phienGuiXe.AnhVao);
            phienGuiXe.AnhVao = null;
        }
        if (!string.IsNullOrWhiteSpace(phienGuiXe.AnhRa))
        {
            XoaFileAnh(phienGuiXe.AnhRa);
            phienGuiXe.AnhRa = null;
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            thanhCong = true,
            thongBao = "Xe đã ra bãi thành công!",
            soTien = phienGuiXe.SoTien,
            thoiGianRa = phienGuiXe.ThoiGianRa
        });
    }

    private static void XoaFileAnh(string? duongDanTuongDoi)
    {
        if (string.IsNullOrWhiteSpace(duongDanTuongDoi)) return;
        try
        {
            string webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string fullPath = Path.Combine(webRoot, duongDanTuongDoi.Replace('/', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
                var parentDir = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(parentDir) && Directory.Exists(parentDir))
                {
                    if (Directory.GetFiles(parentDir).Length == 0 && Directory.GetDirectories(parentDir).Length == 0)
                    {
                        Directory.Delete(parentDir);
                    }
                }
            }
        }
        catch { }
    }
}
