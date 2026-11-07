using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server_api.Data;
using server_api.DTOs;
using server_api.Entities;
using server_api.Services;

namespace server_api.Controllers;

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

        // Tìm thẻ NFC
        var theNfc = await _context.TheNfc.FirstOrDefaultAsync(t => t.MaTheNfc == dto.MaTheNfc);
        if (theNfc == null)
        {
            theNfc = new TheNfc
            {
                MaTheNfc = dto.MaTheNfc,
                MaInTrenThe = dto.MaTheNfc,
                LoaiThe = "VangLai",
                TrangThai = "HoatDong"
            };
            _context.TheNfc.Add(theNfc);
            await _context.SaveChangesAsync();
        }

        if (theNfc.TrangThai != "HoatDong")
        {
            return BadRequest(new { thongBao = $"Thẻ này đang ở trạng thái '{theNfc.TrangThai}', không thể sử dụng!" });
        }

        // Kiểm tra xem thẻ này có đang giữ xe khác chưa ra không
        var phienDangGui = await _context.PhienGuiXe
            .FirstOrDefaultAsync(p => p.TheNfcId == theNfc.Id && p.TrangThai == "DangGui");

        if (phienDangGui != null)
        {
            return BadRequest(new { thongBao = $"Thẻ này đang được sử dụng cho xe '{phienDangGui.BienSo}' chưa ra khỏi bãi!" });
        }

        // Tạo phiên gửi xe mới
        var phienMoi = new PhienGuiXe
        {
            TheNfcId = theNfc.Id,
            LoaiXeId = dto.LoaiXeId,
            BienSo = dto.BienSo.Trim().ToUpper(),
            ThoiGianVao = DateTime.UtcNow,
            NhanVienVaoId = dto.NhanVienVaoId,
            TrangThai = "DangGui"
        };

        _context.PhienGuiXe.Add(phienMoi);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            thanhCong = true,
            thongBao = "Cho xe vào thành công!",
            phienGuiXeId = phienMoi.Id,
            bienSo = phienMoi.BienSo,
            thoiGianVao = phienMoi.ThoiGianVao
        });
    }

    /// <summary>
    /// Quẹt thẻ tại cổng ra để tính tiền trước khi xác nhận cho xe ra
    /// </summary>
    [HttpPost("tinh-tien")]
    public async Task<IActionResult> TinhTienXeRa([FromBody] YeuCauXeRaDto dto)
    {
        var theNfc = await _context.TheNfc.FirstOrDefaultAsync(t => t.MaTheNfc == dto.MaTheNfc);
        if (theNfc == null)
        {
            return NotFound(new { thongBao = "Không tìm thấy thẻ NFC này trong hệ thống!" });
        }

        var phienGuiXe = await _context.PhienGuiXe
            .Include(p => p.LoaiXe)
            .FirstOrDefaultAsync(p => p.TheNfcId == theNfc.Id && p.TrangThai == "DangGui");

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
        var soTien = _tinhTienService.TinhTienGuiXe(bangGia, phienGuiXe.ThoiGianVao, thoiGianHienTai, theNfc.LoaiThe);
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
            MaTheNfc = theNfc.MaTheNfc,
            BienSo = phienGuiXe.BienSo,
            BienSoQuetRa = dto.BienSoQuetRa,
            KhopBienSo = khopBienSo,
            ThoiGianVao = phienGuiXe.ThoiGianVao,
            ThoiGianRa = thoiGianHienTai,
            TongSoGio = tongSoGio,
            SoTien = soTien,
            TenLoaiXe = phienGuiXe.LoaiXe?.TenLoaiXe ?? "Không xác định"
        });
    }

    /// <summary>
    /// Xác nhận thanh toán và cho xe ra cổng
    /// </summary>
    [HttpPost("xe-ra")]
    public async Task<IActionResult> XuLyXeRa([FromBody] YeuCauXeRaDto dto)
    {
        var theNfc = await _context.TheNfc.FirstOrDefaultAsync(t => t.MaTheNfc == dto.MaTheNfc);
        if (theNfc == null) return NotFound(new { thongBao = "Thẻ không hợp lệ!" });

        var phienGuiXe = await _context.PhienGuiXe
            .FirstOrDefaultAsync(p => p.TheNfcId == theNfc.Id && p.TrangThai == "DangGui");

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

        var bangGia = await _context.BangGia.FirstOrDefaultAsync(b => b.LoaiXeId == phienGuiXe.LoaiXeId);
        var thoiGianRa = DateTime.UtcNow;
        var soTien = _tinhTienService.TinhTienGuiXe(bangGia ?? new BangGia { GiaCoBan = 5000 }, phienGuiXe.ThoiGianVao, thoiGianRa, theNfc.LoaiThe);

        phienGuiXe.ThoiGianRa = thoiGianRa;
        phienGuiXe.NhanVienRaId = dto.NhanVienRaId;
        phienGuiXe.SoTien = soTien;
        phienGuiXe.TrangThai = "DaRa";

        await _context.SaveChangesAsync();

        return Ok(new
        {
            thanhCong = true,
            thongBao = "Xe đã ra bãi thành công!",
            soTien = phienGuiXe.SoTien,
            thoiGianRa = phienGuiXe.ThoiGianRa
        });
    }
}
