using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAdmin.Data;
using WebAdmin.DTOs;
using WebAdmin.Entities;
using WebAdmin.Services;

namespace WebAdmin.Controllers;

[ApiController]
[Route("api/bao-cao")]
public class BaoCaoController(BaiXeDbContext context) : ControllerBase
{
    private readonly BaiXeDbContext _context = context;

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
        var duLieu = Enumerable.Range(0, 24).Select(gio =>
        {
            var thongKe = nhom.GetValueOrDefault(gio);
            return new
            {
                nhan = $"{gio:D2}:00",
                gio,
                doanhThu = thongKe?.DoanhThu ?? 0m,
                soLuotXe = thongKe?.SoLuotXe ?? 0
            };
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

        string[] tenThu = ["CN", "T2", "T3", "T4", "T5", "T6", "T7"];

        var duLieu = Enumerable.Range(0, 7).Select(i =>
        {
            var date = ngayBatDau.AddDays(i);
            var thu = tenThu[(int)date.DayOfWeek];
            var thongKe = nhom.GetValueOrDefault(date);
            return new
            {
                nhan = $"{thu} ({date:dd/MM})",
                ngay = date.ToString("dd/MM"),
                ngayDayDu = date.ToString("dd/MM/yyyy"),
                doanhThu = thongKe?.DoanhThu ?? 0m,
                soLuotXe = thongKe?.SoLuotXe ?? 0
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

            var duLieuNgay = Enumerable.Range(1, soNgay).Select(ngay =>
            {
                var thongKe = nhom.GetValueOrDefault(ngay);
                return new
                {
                    nhan = $"N{ngay:D2}",
                    tenDayDu = $"Ngày {ngay:D2}/{thangChon:D2}/{namChon}",
                    ngay,
                    thang = thangChon,
                    nam = namChon,
                    doanhThu = thongKe?.DoanhThu ?? 0m,
                    soLuotXe = thongKe?.SoLuotXe ?? 0
                };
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

            var duLieuThang = Enumerable.Range(1, 12).Select(t =>
            {
                var thongKe = nhom.GetValueOrDefault(t);
                return new
                {
                    nhan = $"T{t}",
                    tenDayDu = $"Tháng {t}/{namChon}",
                    thang = t,
                    nam = namChon,
                    doanhThu = thongKe?.DoanhThu ?? 0m,
                    soLuotXe = thongKe?.SoLuotXe ?? 0
                };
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

        var duLieu = Enumerable.Range(namBatDau, soNam).Select(nam =>
        {
            var thongKe = nhom.GetValueOrDefault(nam);
            return new
            {
                nhan = $"Năm {nam}",
                tenDayDu = $"Năm {nam}",
                nam,
                doanhThu = thongKe?.DoanhThu ?? 0m,
                soLuotXe = thongKe?.SoLuotXe ?? 0
            };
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

    /// <summary>
    /// Xuất báo cáo Lịch sử xe Vào/Ra ra file Excel (.xlsx) chuẩn
    /// </summary>
    [HttpGet("xuat-excel/lich-su")]
    public async Task<IActionResult> XuatExcelLichSu(
        [FromQuery] string? tuKhoa,
        [FromQuery] string? trangThai,
        [FromQuery] DateTime? tuNgay,
        [FromQuery] DateTime? denNgay)
    {
        var query = _context.PhienGuiXe
            .Include(p => p.LoaiXe)
            .Include(p => p.NhanVienVao)
            .Include(p => p.NhanVienRa)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            query = query.Where(p => p.BienSo.Contains(tuKhoa) || p.TheNfcId.Contains(tuKhoa));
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

        var danhSach = await query
            .OrderByDescending(p => p.ThoiGianVao)
            .Take(5000)
            .ToListAsync();

        var bang = new BaoCaoXlsxHelper.BangDuLieu
        {
            TieuDe = "BÁO CÁO LỊCH SỬ XE VÀO / RA BÃI",
            MoTa = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm} | Tổng số bản ghi: {danhSach.Count}",
            TenSheet = "LichSuXe",
            CotTieuDe =
            [
                "STT", "Biển Số", "Loại Xe", "Mã Thẻ NFC",
                "Thời Gian Vào", "NV Tiếp Nhận Vào", "Thời Gian Ra", "NV Xác Nhận Ra",
                "Tiền Thu (VNĐ)", "Trạng Thái", "Ghi Chú"
            ]
        };

        for (int i = 0; i < danhSach.Count; i++)
        {
            var p = danhSach[i];
            var tt = p.TrangThai switch
            {
                "DangGui" => "Đang gửi",
                "DaRa" => "Đã ra",
                "CanhBao" => "Cảnh báo",
                _ => p.TrangThai
            };

            bang.HangDuLieu.Add([
                i + 1,
                p.BienSo,
                p.LoaiXe?.TenLoaiXe ?? "Không xác định",
                p.TheNfcId,
                p.ThoiGianVao,
                p.NhanVienVao?.HoTen ?? "",
                p.ThoiGianRa,
                p.NhanVienRa?.HoTen ?? "",
                p.SoTien,
                tt,
                p.GhiChu ?? ""
            ]);
        }

        var tongTienLichSu = danhSach.Sum(x => x.SoTien);
        bang.HangTongCong =
        [
            "",
            "TỔNG CỘNG",
            $"{danhSach.Count} lượt xe",
            "",
            "",
            "",
            "",
            "",
            tongTienLichSu,
            "",
            ""
        ];

        var fileBytes = BaoCaoXlsxHelper.TaoTepExcel(bang);
        var fileName = $"BaoCao_LichSuXe_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    /// <summary>
    /// Xuất báo cáo Doanh thu ra file Excel (.xlsx) theo ngày/tuần/tháng/năm
    /// </summary>
    [HttpGet("xuat-excel/doanh-thu")]
    public async Task<IActionResult> XuatExcelDoanhThu(
        [FromQuery] string kieu = "thang",
        [FromQuery] int? nam = null)
    {
        var namChon = nam ?? DateTime.UtcNow.Year;
        var bang = new BaoCaoXlsxHelper.BangDuLieu
        {
            TieuDe = $"BÁO CÁO THỐNG KÊ DOANH THU BÃI XE (NĂM {namChon})",
            MoTa = $"Thời gian xuất: {DateTime.Now:dd/MM/yyyy HH:mm} - Hệ thống Quản lý Bãi xe Thông minh",
            TenSheet = "DoanhThu",
            CotTieuDe = ["STT", "Thời Gian / Mốc", "Số Lượt Xe Vào/Ra", "Doanh Thu (VNĐ)"]
        };

        if (kieu == "ngay")
        {
            var today = DateTime.UtcNow.Date;
            var start = today;
            var end = today.AddDays(1);
            var data = await _context.PhienGuiXe
                .Where(p => p.ThoiGianRa >= start && p.ThoiGianRa < end && p.TrangThai == "DaRa")
                .GroupBy(p => p.ThoiGianRa!.Value.Hour)
                .Select(g => new { Gio = g.Key, SoLuot = g.Count(), DoanhThu = g.Sum(x => x.SoTien) })
                .ToDictionaryAsync(x => x.Gio);

            bang.TieuDe = $"BÁO CÁO DOANH THU THEO GIỜ NGÀY {today:dd/MM/yyyy}";
            bang.CotTieuDe[1] = "Khung Giờ";

            for (int h = 0; h < 24; h++)
            {
                var luot = data.TryGetValue(h, out var item) ? item.SoLuot : 0;
                var tien = data.TryGetValue(h, out item) ? item.DoanhThu : 0m;
                bang.HangDuLieu.Add([h + 1, $"{h:D2}:00 - {h:D2}:59", luot, tien]);
            }

            var tongLuotNgay = data.Values.Sum(x => x.SoLuot);
            var tongTienNgay = data.Values.Sum(x => x.DoanhThu);
            bang.HangTongCong = ["", "TỔNG CỘNG", tongLuotNgay, tongTienNgay];
        }
        else if (kieu == "tuan")
        {
            var end = DateTime.UtcNow.Date.AddDays(1);
            var start = end.AddDays(-7);
            var data = await _context.PhienGuiXe
                .Where(p => p.ThoiGianRa >= start && p.ThoiGianRa < end && p.TrangThai == "DaRa")
                .GroupBy(p => p.ThoiGianRa!.Value.Date)
                .Select(g => new { Ngay = g.Key, SoLuot = g.Count(), DoanhThu = g.Sum(x => x.SoTien) })
                .ToDictionaryAsync(x => x.Ngay);

            bang.TieuDe = "BÁO CÁO DOANH THU 7 NGÀY GẦN NHẤT";
            bang.CotTieuDe[1] = "Ngày";

            for (int i = 0; i < 7; i++)
            {
                var d = start.AddDays(i);
                var luot = data.TryGetValue(d, out var item) ? item.SoLuot : 0;
                var tien = data.TryGetValue(d, out item) ? item.DoanhThu : 0m;
                bang.HangDuLieu.Add([i + 1, $"{d:dd/MM/yyyy}", luot, tien]);
            }

            var tongLuotTuan = data.Values.Sum(x => x.SoLuot);
            var tongTienTuan = data.Values.Sum(x => x.DoanhThu);
            bang.HangTongCong = ["", "TỔNG CỘNG", tongLuotTuan, tongTienTuan];
        }
        else
        {
            var start = new DateTime(namChon, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var end = start.AddYears(1);
            var data = await _context.PhienGuiXe
                .Where(p => p.ThoiGianRa >= start && p.ThoiGianRa < end && p.TrangThai == "DaRa")
                .GroupBy(p => p.ThoiGianRa!.Value.Month)
                .Select(g => new { Thang = g.Key, SoLuot = g.Count(), DoanhThu = g.Sum(x => x.SoTien) })
                .ToDictionaryAsync(x => x.Thang);

            bang.CotTieuDe[1] = "Tháng";
            for (int m = 1; m <= 12; m++)
            {
                var luot = data.TryGetValue(m, out var item) ? item.SoLuot : 0;
                var tien = data.TryGetValue(m, out item) ? item.DoanhThu : 0m;
                bang.HangDuLieu.Add([m, $"Tháng {m:D2}/{namChon}", luot, tien]);
            }

            var tongLuotThang = data.Values.Sum(x => x.SoLuot);
            var tongTienThang = data.Values.Sum(x => x.DoanhThu);
            bang.HangTongCong = ["", "TỔNG CỘNG", tongLuotThang, tongTienThang];
        }

        var fileBytes = BaoCaoXlsxHelper.TaoTepExcel(bang);
        var fileName = $"BaoCao_DoanhThu_{kieu}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    /// <summary>
    /// Xuất báo cáo Danh sách Vé Tháng ra file Excel (.xlsx)
    /// </summary>
    [HttpGet("xuat-excel/ve-thang")]
    public async Task<IActionResult> XuatExcelVeThang(
        [FromQuery] string? tuKhoa,
        [FromQuery] string? trangThai)
    {
        var query = _context.VeThang
            .Include(v => v.LoaiXe)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            query = query.Where(v => v.TheNfcId.Contains(tuKhoa) || 
                                     v.HoTenChuXe.Contains(tuKhoa) || 
                                     v.BienSoXe.Contains(tuKhoa));
        }

        if (trangThai == "HoatDong")
        {
            query = query.Where(v => v.TrangThai && v.NgayHetHan >= DateTime.UtcNow);
        }
        else if (trangThai == "HetHan")
        {
            query = query.Where(v => v.TrangThai && v.NgayHetHan < DateTime.UtcNow);
        }
        else if (trangThai == "Khoa")
        {
            query = query.Where(v => !v.TrangThai);
        }

        var danhSach = await query
            .OrderByDescending(v => v.NgayBatDau)
            .Take(5000)
            .ToListAsync();

        var loaiXeList = await _context.LoaiXe.ToDictionaryAsync(x => x.Id, x => x.TenLoaiXe);

        var bang = new BaoCaoXlsxHelper.BangDuLieu
        {
            TieuDe = "BÁO CÁO DANH SÁCH VÉ THÁNG PHƯƠNG TIỆN",
            MoTa = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm} | Tổng số vé: {danhSach.Count}",
            TenSheet = "VeThang",
            CotTieuDe =
            [
                "STT", "Mã Thẻ NFC", "Họ Tên Chủ Xe", "Số Điện Thoại",
                "Biển Số Đăng Ký", "Các Loại Xe Áp Dụng", "Ngày Bắt Đầu", "Ngày Hết Hạn",
                "Còn Hạn (Ngày)", "Trạng Thái", "Ghi Chú"
            ]
        };

        var now = DateTime.UtcNow;
        for (int i = 0; i < danhSach.Count; i++)
        {
            var v = danhSach[i];
            var tenCacLoaiXe = string.Join(", ", v.CacLoaiXeChoPhep.Select(id => loaiXeList.TryGetValue(id, out var name) ? name : $"Loại #{id}"));
            if (string.IsNullOrWhiteSpace(tenCacLoaiXe)) tenCacLoaiXe = v.LoaiXe?.TenLoaiXe ?? "";

            var conHan = v.TrangThai && v.NgayHetHan >= now;
            var soNgay = (int)Math.Ceiling((v.NgayHetHan - now).TotalDays);
            var tt = !v.TrangThai ? "Đang tạm khóa" : (conHan ? "Đang hoạt động" : "Đã hết hạn");

            bang.HangDuLieu.Add([
                i + 1,
                v.TheNfcId,
                v.HoTenChuXe,
                v.SoDienThoai ?? "",
                v.BienSoXe,
                tenCacLoaiXe,
                v.NgayBatDau,
                v.NgayHetHan,
                v.TrangThai && soNgay > 0 ? soNgay : 0,
                tt,
                v.GhiChu ?? ""
            ]);
        }

        bang.HangTongCong =
        [
            "",
            "TỔNG CỘNG",
            $"{danhSach.Count} vé tháng",
            "",
            "",
            "",
            "",
            "",
            "",
            "",
            ""
        ];

        var fileBytes = BaoCaoXlsxHelper.TaoTepExcel(bang);
        var fileName = $"BaoCao_VeThang_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    /// <summary>
    /// Danh sách các phương tiện gửi qua đêm / quá hạn trong bãi (quá 24h, 3 ngày, 7 ngày)
    /// </summary>
    [HttpGet("xe-gui-qua-han")]
    public async Task<IActionResult> LayDanhSachXeGuiQuaHan()
    {
        var now = DateTime.UtcNow;
        var danhSach = await _context.PhienGuiXe
            .Include(p => p.LoaiXe)
            .Where(p => p.TrangThai == "DangGui")
            .OrderBy(p => p.ThoiGianVao)
            .ToListAsync();

        var ketQua = danhSach
            .Select(p =>
            {
                var soGio = Math.Round((now - p.ThoiGianVao).TotalHours, 1);
                var soNgay = Math.Round((now - p.ThoiGianVao).TotalDays, 1);
                string mucDo;
                if (soGio >= 168) mucDo = "Qua7Ngay";       // Quá 7 ngày: Nguy cơ bỏ bãi
                else if (soGio >= 72) mucDo = "Qua3Ngay";   // Quá 3 ngày: Cảnh báo lưu bãi lâu
                else if (soGio >= 24) mucDo = "QuaDemHopLe"; // 24h - 72h: Gửi qua đêm hợp lệ (tính phí qua đêm thông thường)
                else mucDo = "BinhThuong";

                return new XeGuiQuaHanDto
                {
                    Id = p.Id,
                    BienSo = p.BienSo,
                    MaTheNfc = p.TheNfcId,
                    TenLoaiXe = p.LoaiXe?.TenLoaiXe ?? "Không xác định",
                    ThoiGianVao = p.ThoiGianVao,
                    SoGioGui = soGio,
                    SoNgayGui = soNgay,
                    MucDoCanhBao = mucDo,
                    GhiChu = p.GhiChu
                };
            })
            .Where(x => x.MucDoCanhBao != "BinhThuong")
            .ToList();

        return Ok(new
        {
            tongSoXe = ketQua.Count,
            tongSoXeQuaHan = ketQua.Count(x => x.MucDoCanhBao != "QuaDemHopLe"), // Xe thực sự vượt mức quy định (>= 3 ngày)
            quaDemHopLe = ketQua.Count(x => x.MucDoCanhBao == "QuaDemHopLe"),
            qua24h = ketQua.Count(x => x.MucDoCanhBao == "QuaDemHopLe"),
            qua3Ngay = ketQua.Count(x => x.MucDoCanhBao == "Qua3Ngay"),
            qua7Ngay = ketQua.Count(x => x.MucDoCanhBao == "Qua7Ngay"),
            danhSach = ketQua
        });
    }

    /// <summary>
    /// Xử lý sự cố mất thẻ vé lượt: tính tiền gửi + tiền đền bù thẻ, khóa thẻ cũ và cho xe ra
    /// </summary>
    [HttpPost("xu-ly-mat-the")]
    public async Task<IActionResult> XuLyMatThe([FromBody] XuLyMatTheDto dto)
    {
        var phien = await _context.PhienGuiXe
            .Include(p => p.LoaiXe)
            .FirstOrDefaultAsync(p => p.Id == dto.PhienGuiXeId);

        if (phien == null || phien.TrangThai != "DangGui")
        {
            return BadRequest(new { thongBao = "Không tìm thấy phiên gửi xe đang hoạt động!" });
        }

        var bangGia = await _context.BangGia.FirstOrDefaultAsync(b => b.LoaiXeId == phien.LoaiXeId);
        var tinhTienService = new TinhTienService();
        var thoiGianRa = DateTime.UtcNow;
        var phiGui = tinhTienService.TinhTienGuiXe(bangGia ?? new BangGia { GiaCoBan = 5000 }, phien.ThoiGianVao, thoiGianRa, "VangLai");
        var phiDenBu = dto.PhiDenBu > 0 ? dto.PhiDenBu : 50000m;
        var tongTien = phiGui + phiDenBu;

        phien.ThoiGianRa = thoiGianRa;
        phien.NhanVienRaId = dto.NhanVienRaId;
        phien.SoTien = tongTien;
        phien.TrangThai = "DaRa";
        phien.GhiChu = $"[MẤT THẺ NFC {phien.TheNfcId}] Thu phí gửi: {phiGui:N0}đ + Đền bù thẻ: {phiDenBu:N0}đ. {dto.GhiChu}".Trim();

        // Tạm khóa vé tháng liên quan (nếu thẻ này có đăng ký vé tháng) để tránh gian lận
        var veThang = await _context.VeThang.FirstOrDefaultAsync(v => v.TheNfcId == phien.TheNfcId);
        if (veThang != null)
        {
            veThang.TrangThai = false;
            veThang.GhiChu = $"[TẠM KHÓA DO BÁO MẤT THẺ NGÀY {DateTime.Now:dd/MM/yyyy}] {veThang.GhiChu}".Trim();
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            thanhCong = true,
            thongBao = $"Đã xử lý sự cố mất thẻ thành công cho xe [{phien.BienSo}]. Tổng thu: {tongTien:N0} VNĐ (Tiền gửi: {phiGui:N0}đ, Đền bù thẻ: {phiDenBu:N0}đ).",
            phiGui,
            phiDenBu,
            tongTien,
            bienSo = phien.BienSo,
            maTheNfc = phien.TheNfcId,
            thoiGianVao = phien.ThoiGianVao,
            thoiGianRa = phien.ThoiGianRa
        });
    }
}
