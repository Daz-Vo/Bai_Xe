using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAdmin.Data;

namespace WebAdmin.Controllers;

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
        try
        {
            var now = DateTime.UtcNow;
            var homNay = now.Date;
            var dauThang = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var dauNam = new DateTime(now.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var xeDangGui = await _context.PhienGuiXe.CountAsync(p => p.TrangThai == "DangGui");
            var xeVaoHomNay = await _context.PhienGuiXe.CountAsync(p => p.ThoiGianVao >= homNay);
            var xeRaHomNay = await _context.PhienGuiXe.CountAsync(p => p.ThoiGianRa >= homNay && p.TrangThai == "DaRa");
            
            var doanhThuHomNay = await _context.PhienGuiXe
                .Where(p => p.ThoiGianRa >= homNay && p.TrangThai == "DaRa")
                .SumAsync(p => (decimal?)p.SoTien) ?? 0;

            var doanhThuThangNay = await _context.PhienGuiXe
                .Where(p => p.ThoiGianRa >= dauThang && p.TrangThai == "DaRa")
                .SumAsync(p => (decimal?)p.SoTien) ?? 0;

            var doanhThuNamNay = await _context.PhienGuiXe
                .Where(p => p.ThoiGianRa >= dauNam && p.TrangThai == "DaRa")
                .SumAsync(p => (decimal?)p.SoTien) ?? 0;

            var tongThe = await _context.TheNfc.CountAsync();
            var theHoatDong = tongThe;

            return Ok(new
            {
                xeDangGui,
                xeVaoHomNay,
                xeRaHomNay,
                doanhThuHomNay,
                doanhThuThangNay,
                doanhThuNamNay,
                tongThe,
                theHoatDong
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { thongBao = $"Lỗi kết nối CSDL SQL Server: {ex.Message}" });
        }
    }

    /// <summary>
    /// Thống kê doanh thu theo từng giờ trong một ngày cụ thể (00:00 - 23:00)
    /// </summary>
    [HttpGet("doanh-thu-ngay")]
    public async Task<IActionResult> LayDoanhThuTheoNgay([FromQuery] string? ngay)
    {
        DateTime targetDate;
        if (!string.IsNullOrWhiteSpace(ngay) && DateTime.TryParse(ngay, out var parsed))
        {
            targetDate = parsed.Date;
        }
        else
        {
            targetDate = DateTime.UtcNow.Date;
        }

        var startOfDay = new DateTime(targetDate.Year, targetDate.Month, targetDate.Day, 0, 0, 0, DateTimeKind.Utc);
        var endOfDay = startOfDay.AddDays(1);

        var danhSach = await _context.PhienGuiXe
            .Where(p => p.ThoiGianRa >= startOfDay && p.ThoiGianRa < endOfDay && p.TrangThai == "DaRa")
            .Select(p => new { Gio = p.ThoiGianRa!.Value.Hour, p.SoTien })
            .ToListAsync();

        var nhom = danhSach
            .GroupBy(x => x.Gio)
            .ToDictionary(g => g.Key, g => new
            {
                DoanhThu = g.Sum(x => x.SoTien),
                SoLuotXe = g.Count()
            });

        // 24 khung giờ từ 00:00 đến 23:00
        var duLieu = Enumerable.Range(0, 24).Select(gio => new
        {
            nhan = $"{gio:D2}:00",
            gio = gio,
            doanhThu = nhom.ContainsKey(gio) ? nhom[gio].DoanhThu : 0m,
            soLuotXe = nhom.ContainsKey(gio) ? nhom[gio].SoLuotXe : 0
        }).ToList();

        return Ok(new
        {
            ngay = targetDate.ToString("yyyy-MM-dd"),
            ngayHienThi = targetDate.ToString("dd/MM/yyyy"),
            tongDoanhThu = duLieu.Sum(x => x.doanhThu),
            tongLuotXe = duLieu.Sum(x => x.soLuotXe),
            duLieu
        });
    }

    /// <summary>
    /// Thống kê doanh thu theo tuần (7 ngày gần nhất)
    /// </summary>
    [HttpGet("doanh-thu-7-ngay")]
    [HttpGet("doanh-thu-tuan")]
    public async Task<IActionResult> LayDoanhThu7Ngay([FromQuery] string? tuNgay)
    {
        DateTime ngayKetThuc;
        if (!string.IsNullOrWhiteSpace(tuNgay) && DateTime.TryParse(tuNgay, out var parsed))
        {
            ngayKetThuc = parsed.Date;
        }
        else
        {
            ngayKetThuc = DateTime.UtcNow.Date;
        }

        var ngayBatDau = ngayKetThuc.AddDays(-6);
        var ngayKetThucPlus = ngayKetThuc.AddDays(1);

        var danhSach = await _context.PhienGuiXe
            .Where(p => p.ThoiGianRa >= ngayBatDau && p.ThoiGianRa < ngayKetThucPlus && p.TrangThai == "DaRa")
            .Select(p => new { Ngay = p.ThoiGianRa!.Value.Date, p.SoTien })
            .ToListAsync();

        var nhom = danhSach
            .GroupBy(x => x.Ngay)
            .ToDictionary(g => g.Key, g => new
            {
                DoanhThu = g.Sum(x => x.SoTien),
                SoLuotXe = g.Count()
            });

        string[] tenThu = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };

        var duLieu = Enumerable.Range(0, 7).Select(i =>
        {
            var date = ngayBatDau.AddDays(i);
            var thu = tenThu[(int)date.DayOfWeek];
            return new
            {
                nhan = $"{thu} ({date:dd/MM})",
                ngay = date.ToString("dd/MM"),
                ngayDayDu = date.ToString("dd/MM/yyyy"),
                doanhThu = nhom.ContainsKey(date) ? nhom[date].DoanhThu : 0m,
                soLuotXe = nhom.ContainsKey(date) ? nhom[date].SoLuotXe : 0
            };
        }).ToList();

        return Ok(duLieu);
    }

    /// <summary>
    /// Thống kê doanh thu theo tháng:
    /// - Nếu truyền thang (1-12) & nam: trả về từng ngày trong tháng đó (Ngày 1 -> 28/30/31).
    /// - Nếu chỉ truyền nam: trả về 12 tháng của năm đó (T1 -> T12).
    /// </summary>
    [HttpGet("doanh-thu-thang")]
    public async Task<IActionResult> LayDoanhThuTheoThang([FromQuery] int? thang, [FromQuery] int? nam)
    {
        var namChon = nam ?? DateTime.UtcNow.Year;

        if (thang.HasValue && thang.Value >= 1 && thang.Value <= 12)
        {
            var thangChon = thang.Value;
            var soNgay = DateTime.DaysInMonth(namChon, thangChon);
            var dauThang = new DateTime(namChon, thangChon, 1, 0, 0, 0, DateTimeKind.Utc);
            var cuoiThang = dauThang.AddMonths(1);

            var danhSach = await _context.PhienGuiXe
                .Where(p => p.ThoiGianRa >= dauThang && p.ThoiGianRa < cuoiThang && p.TrangThai == "DaRa")
                .Select(p => new { Ngay = p.ThoiGianRa!.Value.Day, p.SoTien })
                .ToListAsync();

            var nhom = danhSach
                .GroupBy(x => x.Ngay)
                .ToDictionary(g => g.Key, g => new
                {
                    DoanhThu = g.Sum(x => x.SoTien),
                    SoLuotXe = g.Count()
                });

            var duLieuNgay = Enumerable.Range(1, soNgay).Select(ngay => new
            {
                nhan = $"N{ngay:D2}",
                tenDayDu = $"Ngày {ngay:D2}/{thangChon:D2}/{namChon}",
                ngay = ngay,
                thang = thangChon,
                nam = namChon,
                doanhThu = nhom.ContainsKey(ngay) ? nhom[ngay].DoanhThu : 0m,
                soLuotXe = nhom.ContainsKey(ngay) ? nhom[ngay].SoLuotXe : 0
            }).ToList();

            return Ok(new
            {
                kieu = "ngay_trong_thang",
                thang = thangChon,
                nam = namChon,
                tongDoanhThu = duLieuNgay.Sum(x => x.doanhThu),
                tongLuotXe = duLieuNgay.Sum(x => x.soLuotXe),
                duLieu = duLieuNgay
            });
        }
        else
        {
            var dauNam = new DateTime(namChon, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var cuoiNam = dauNam.AddYears(1);

            var danhSach = await _context.PhienGuiXe
                .Where(p => p.ThoiGianRa >= dauNam && p.ThoiGianRa < cuoiNam && p.TrangThai == "DaRa")
                .Select(p => new { Thang = p.ThoiGianRa!.Value.Month, p.SoTien })
                .ToListAsync();

            var nhom = danhSach
                .GroupBy(x => x.Thang)
                .ToDictionary(g => g.Key, g => new
                {
                    DoanhThu = g.Sum(x => x.SoTien),
                    SoLuotXe = g.Count()
                });

            var duLieuThang = Enumerable.Range(1, 12).Select(t => new
            {
                nhan = $"T{t}",
                tenDayDu = $"Tháng {t}/{namChon}",
                thang = t,
                nam = namChon,
                doanhThu = nhom.ContainsKey(t) ? nhom[t].DoanhThu : 0m,
                soLuotXe = nhom.ContainsKey(t) ? nhom[t].SoLuotXe : 0
            }).ToList();

            return Ok(new
            {
                kieu = "thang_trong_nam",
                nam = namChon,
                tongDoanhThu = duLieuThang.Sum(x => x.doanhThu),
                tongLuotXe = duLieuThang.Sum(x => x.soLuotXe),
                duLieu = duLieuThang
            });
        }
    }

    [HttpGet("doanh-thu-nam")]
    public async Task<IActionResult> LayDoanhThuTheoNam([FromQuery] int soNam = 5)
    {
        var namHienTai = DateTime.UtcNow.Year;
        var namBatDau = namHienTai - soNam + 1;
        var ngayBatDau = new DateTime(namBatDau, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        var danhSach = await _context.PhienGuiXe
            .Where(p => p.ThoiGianRa >= ngayBatDau && p.TrangThai == "DaRa")
            .Select(p => new { Nam = p.ThoiGianRa!.Value.Year, p.SoTien })
            .ToListAsync();

        var nhom = danhSach
            .GroupBy(x => x.Nam)
            .ToDictionary(g => g.Key, g => new
            {
                DoanhThu = g.Sum(x => x.SoTien),
                SoLuotXe = g.Count()
            });

        var duLieu = Enumerable.Range(namBatDau, soNam).Select(nam => new
        {
            nhan = $"Năm {nam}",
            tenDayDu = $"Năm {nam}",
            nam = nam,
            doanhThu = nhom.ContainsKey(nam) ? nhom[nam].DoanhThu : 0m,
            soLuotXe = nhom.ContainsKey(nam) ? nhom[nam].SoLuotXe : 0
        }).ToList();

        return Ok(new
        {
            tongDoanhThu = duLieu.Sum(x => x.doanhThu),
            tongLuotXe = duLieu.Sum(x => x.soLuotXe),
            duLieu
        });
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
            .Include(p => p.LoaiXe)
            .Include(p => p.NhanVienVao)
            .Include(p => p.NhanVienRa)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            query = query.Where(p => p.BienSo.Contains(tuKhoa) || 
                                     p.TheNfcId.Contains(tuKhoa));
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
                MaTheNfc = p.TheNfcId,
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
