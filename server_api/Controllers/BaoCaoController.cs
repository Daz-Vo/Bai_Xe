using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using server_api.Data;

namespace server_api.Controllers;

[ApiController]
[Route("api/bao-cao")]
public class BaoCaoController : ControllerBase
{
    private readonly BaiXeDbContext _context;

    public BaoCaoController(BaiXeDbContext context)
    {
        _context = context;
    }

    [HttpGet("tong-quan")]
    public async Task<IActionResult> LayThongKeTongQuan()
    {
        var homNay = DateTime.UtcNow.Date;

        var xeDangGui = await _context.PhienGuiXe.CountAsync(p => p.TrangThai == "DangGui");
        var xeVaoHomNay = await _context.PhienGuiXe.CountAsync(p => p.ThoiGianVao >= homNay);
        var xeRaHomNay = await _context.PhienGuiXe.CountAsync(p => p.ThoiGianRa >= homNay && p.TrangThai == "DaRa");
        var doanhThuHomNay = await _context.PhienGuiXe
            .Where(p => p.ThoiGianRa >= homNay && p.TrangThai == "DaRa")
            .SumAsync(p => p.SoTien);

        var tongThe = await _context.TheNfc.CountAsync();
        var theHoatDong = await _context.TheNfc.CountAsync(t => t.TrangThai == "HoatDong");

        return Ok(new
        {
            xeDangGui,
            xeVaoHomNay,
            xeRaHomNay,
            doanhThuHomNay,
            tongThe,
            theHoatDong
        });
    }

    [HttpGet("doanh-thu-7-ngay")]
    public async Task<IActionResult> LayDoanhThu7Ngay()
    {
        var bayNgayTruoc = DateTime.UtcNow.Date.AddDays(-6);

        var danhSach = await _context.PhienGuiXe
            .Where(p => p.ThoiGianRa >= bayNgayTruoc && p.TrangThai == "DaRa")
            .Select(p => new { Ngay = p.ThoiGianRa!.Value.Date, p.SoTien })
            .ToListAsync();

        var ketQua = danhSach
            .GroupBy(x => x.Ngay)
            .Select(g => new
            {
                ngay = g.Key.ToString("dd/MM"),
                doanhThu = g.Sum(x => x.SoTien),
                soLuotXe = g.Count()
            })
            .OrderBy(x => x.ngay)
            .ToList();

        return Ok(ketQua);
    }

    [HttpGet("lich-su")]
    public async Task<IActionResult> LayLichSuRaVao(
        [FromQuery] string? tuKhoa,
        [FromQuery] string? trangThai,
        [FromQuery] DateTime? tuNgay,
        [FromQuery] DateTime? denNgay,
        [FromQuery] int trang = 1,
        [FromQuery] int soLuong = 20)
    {
        var query = _context.PhienGuiXe
            .Include(p => p.TheNfc)
            .Include(p => p.LoaiXe)
            .Include(p => p.NhanVienVao)
            .Include(p => p.NhanVienRa)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            query = query.Where(p => p.BienSo.Contains(tuKhoa) || 
                                     p.TheNfc!.MaTheNfc.Contains(tuKhoa));
        }

        if (!string.IsNullOrWhiteSpace(trangThai))
        {
            query = query.Where(p => p.TrangThai == trangThai);
        }

        if (tuNgay.HasValue)
        {
            query = query.Where(p => p.ThoiGianVao >= tuNgay.Value.ToUniversalTime());
        }

        if (denNgay.HasValue)
        {
            query = query.Where(p => p.ThoiGianVao <= denNgay.Value.ToUniversalTime());
        }

        var tongSo = await query.CountAsync();
        var danhSach = await query
            .OrderByDescending(p => p.ThoiGianVao)
            .Skip((trang - 1) * soLuong)
            .Take(soLuong)
            .Select(p => new
            {
                p.Id,
                MaTheNfc = p.TheNfc != null ? p.TheNfc.MaTheNfc : "",
                TenLoaiXe = p.LoaiXe != null ? p.LoaiXe.TenLoaiXe : "",
                p.BienSo,
                p.ThoiGianVao,
                NhanVienVao = p.NhanVienVao != null ? p.NhanVienVao.HoTen : "",
                p.ThoiGianRa,
                NhanVienRa = p.NhanVienRa != null ? p.NhanVienRa.HoTen : "",
                p.SoTien,
                p.TrangThai
            })
            .ToListAsync();

        return Ok(new
        {
            tongSo,
            trang,
            soLuong,
            duLieu = danhSach
        });
    }
}
