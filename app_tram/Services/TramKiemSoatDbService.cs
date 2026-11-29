using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebAdmin.Data;
using WebAdmin.DTOs;
using WebAdmin.Entities;
using WebAdmin.Services;

namespace app_tram.Services;

public class KetQuaXeVaoDto
{
    public bool ThanhCong { get; set; }
    public string ThongBao { get; set; } = string.Empty;
    public Guid PhienGuiXeId { get; set; }
    public string BienSo { get; set; } = string.Empty;
    public DateTime ThoiGianVao { get; set; }
    public string? AnhVao { get; set; }
}

public class KetQuaXeRaDto
{
    public bool ThanhCong { get; set; }
    public string ThongBao { get; set; } = string.Empty;
    public decimal SoTien { get; set; }
    public DateTime ThoiGianRa { get; set; }
}

public class ThongKeCaTrucDto
{
    public int XeDangGui { get; set; }
    public int XeVaoHomNay { get; set; }
    public int XeRaHomNay { get; set; }
    public decimal DoanhThuHomNay { get; set; }
}

/// <summary>
/// Service truy vấn trực tiếp CSDL SQL Server cho Trạm Kiểm Soát (chạy độc lập không qua HTTP API)
/// </summary>
public class TramKiemSoatDbService
{
    private readonly string _chuoiKetNoi;
    private readonly ITinhTienService _tinhTienService = new TinhTienService();

    public TramKiemSoatDbService(string? chuoiKetNoi = null)
    {
        _chuoiKetNoi = !string.IsNullOrWhiteSpace(chuoiKetNoi) ? chuoiKetNoi : LayChuoiKetNoiMacDinh();
    }

    private static string LayChuoiKetNoiMacDinh()
    {
        try
        {
            // 1. Ưu tiên đọc file appsettings.Development.json (chứa chuỗi kết nối cục bộ khi phát triển)
            string pathDev = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.Development.json");
            if (File.Exists(pathDev))
            {
                using var docDev = JsonDocument.Parse(File.ReadAllText(pathDev));
                if (docDev.RootElement.TryGetProperty("ConnectionStrings", out var csDev) &&
                    csDev.TryGetProperty("DefaultConnection", out var dcDev))
                {
                    var strDev = dcDev.GetString();
                    if (!string.IsNullOrWhiteSpace(strDev)) return strDev;
                }
            }

            // 2. Nếu không có hoặc để trống, đọc tiếp file appsettings.json chuẩn
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");
            if (File.Exists(path))
            {
                using var doc = JsonDocument.Parse(File.ReadAllText(path));
                if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) &&
                    cs.TryGetProperty("DefaultConnection", out var dc))
                {
                    var str = dc.GetString();
                    if (!string.IsNullOrWhiteSpace(str)) return str;
                }
            }
        }
        catch { }

        return string.Empty;
    }

    private BaiXeDbContext TaoDbContext()
    {
        if (string.IsNullOrWhiteSpace(_chuoiKetNoi))
        {
            throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối 'DefaultConnection' trong file app_tram/appsettings.json!");
        }

        var optionsBuilder = new DbContextOptionsBuilder<BaiXeDbContext>();
        optionsBuilder.UseSqlServer(_chuoiKetNoi, sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(3),
                errorNumbersToAdd: null);
        });
        return new BaiXeDbContext(optionsBuilder.Options);
    }

    /// <summary>
    /// Kiểm tra kết nối CSDL và tự động khởi tạo bảng/dữ liệu mẫu nếu chưa có
    /// </summary>
    public async Task<(bool ThanhCong, string ThongBao)> KiemTraKetNoi()
    {
        try
        {
            using var context = TaoDbContext();
            BaiXeDbContext.DongBoCauTrucTheNfc(context);
            return (true, "● Đã kết nối CSDL SQL Server (hethong_baixe)");
        }
        catch (Exception ex)
        {
            return (false, $"● Lỗi kết nối SQL Server: {ex.Message}");
        }
    }

    /// <summary>
    /// Đăng nhập nhân viên trực ca dựa trên CSDL SQL Server (kiểm tra hash BCrypt)
    /// </summary>
    public async Task<(bool ThanhCong, string ThongBao, NguoiDung? NguoiDung)> DangNhapAsync(string tenDangNhap, string matKhau)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
            {
                return (false, "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", null);
            }

            using var context = TaoDbContext();
            var nguoiDung = await context.NguoiDung
                .FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap.Trim());

            if (nguoiDung == null)
            {
                return (false, "Tên đăng nhập hoặc mật khẩu không chính xác!", null);
            }

            if (!BCrypt.Net.BCrypt.Verify(matKhau, nguoiDung.MatKhauHash))
            {
                return (false, "Tên đăng nhập hoặc mật khẩu không chính xác!", null);
            }

            if (!nguoiDung.TrangThai)
            {
                return (false, "Tài khoản này hiện đang bị khóa!", null);
            }

            return (true, "Đăng nhập thành công!", nguoiDung);
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi kết nối CSDL khi đăng nhập: {ex.Message}", null);
        }
    }

    /// <summary>
    /// Lấy danh sách lượt xe vào trong ngày hôm nay theo phân trang (skip / take)
    /// </summary>
    public async Task<List<PhienGuiXe>> LayDanhSachXeVaoGanDay(int boQua = 0, int soLuong = 20)
    {
        try
        {
            using var context = TaoDbContext();
            var dauNgayUtc = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Local).ToUniversalTime();

            return await context.PhienGuiXe
                .Include(p => p.LoaiXe)
                .Where(p => p.ThoiGianVao >= dauNgayUtc)
                .OrderByDescending(p => p.ThoiGianVao)
                .Skip(boQua)
                .Take(soLuong)
                .ToListAsync();
        }
        catch
        {
            return [];
        }
    }

    /// <summary>
    /// Lấy danh sách lượt xe ra trong ngày hôm nay theo phân trang (skip / take)
    /// </summary>
    public async Task<List<PhienGuiXe>> LayDanhSachXeRaGanDay(int boQua = 0, int soLuong = 20)
    {
        try
        {
            using var context = TaoDbContext();
            var dauNgayUtc = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Local).ToUniversalTime();

            return await context.PhienGuiXe
                .Include(p => p.LoaiXe)
                .Where(p => p.TrangThai == "DaRa" && p.ThoiGianRa != null && p.ThoiGianRa >= dauNgayUtc)
                .OrderByDescending(p => p.ThoiGianRa)
                .Skip(boQua)
                .Take(soLuong)
                .ToListAsync();
        }
        catch
        {
            return [];
        }
    }

    /// <summary>
    /// Chuẩn hóa biển số xe để so sánh (chữ hoa, loại bỏ dấu chấm, dấu gạch ngang và khoảng trắng)
    /// </summary>
    public static string ChuanHoaBienSo(string? bienSo)
    {
        if (string.IsNullOrWhiteSpace(bienSo)) return string.Empty;
        return bienSo.Trim().ToUpper()
            .Replace(".", "")
            .Replace("-", "")
            .Replace(" ", "");
    }

    /// <summary>
    /// Kiểm tra xem Biển số xe hoặc ID/Mã Thẻ NFC đã có trong các phiếu đang xử lý (trạng thái "DangGui") hay chưa.
    /// Trả về: (HopLe, ThongBaoLoi, LoaiLoi: "BienSo" | "TheNfc" | null, PhienTrung)
    /// </summary>
    public async Task<(bool HopLe, string? ThongBaoLoi, string? LoaiLoi, PhienGuiXe? PhienTrung)> KiemTraPhienDangXuLyAsync(string bienSo, string maTheNfc)
    {
        try
        {
            using var context = TaoDbContext();

            var bienSoChuan = bienSo.Trim().ToUpper();
            var bienSoSoSanh = ChuanHoaBienSo(bienSoChuan);

            // Lấy danh sách toàn bộ các phiếu đang gửi trong bãi (trạng thái "DangGui")
            var danhSachDangGui = await context.PhienGuiXe
                .Include(p => p.LoaiXe)
                .Where(p => p.TrangThai == "DangGui")
                .ToListAsync();

            // 1. Kiểm tra biển số xe có đang trong các phiếu đang xử lý không
            if (!string.IsNullOrEmpty(bienSoSoSanh))
            {
                var phienBienSo = danhSachDangGui.FirstOrDefault(p =>
                    ChuanHoaBienSo(p.BienSo) == bienSoSoSanh);

                if (phienBienSo != null)
                {
                    var gioVao = phienBienSo.ThoiGianVao.ToLocalTime().ToString("HH:mm dd/MM/yyyy");
                    var maTheCu = string.IsNullOrEmpty(phienBienSo.TheNfcId) ? "---" : phienBienSo.TheNfcId;
                    return (false,
                        $"Biển số [{bienSoChuan}] hiện ĐANG GỬI TRONG BÃI (vào lúc {gioVao}, thẻ {maTheCu}) chưa ra!",
                        "BienSo",
                        phienBienSo);
                }
            }

            // 2. Kiểm tra thẻ NFC (dựa theo mã thẻ / ID thẻ) có đang trong các phiếu đang xử lý không
            if (!string.IsNullOrWhiteSpace(maTheNfc))
            {
                var maTheTrim = maTheNfc.Trim();
                var phienThe = danhSachDangGui.FirstOrDefault(p => p.TheNfcId == maTheTrim);
                if (phienThe != null)
                {
                    var gioVao = phienThe.ThoiGianVao.ToLocalTime().ToString("HH:mm dd/MM/yyyy");
                    return (false,
                        $"Thẻ NFC [{maTheTrim}] ĐANG ĐƯỢC DÙNG cho xe [{phienThe.BienSo}] (vào lúc {gioVao}) chưa ra bãi!",
                        "TheNfc",
                        phienThe);
                }
            }

            return (true, null, null, null);
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi kiểm tra CSDL: {ex.Message}", "LoiKetNoi", null);
        }
    }

    /// <summary>
    /// Xử lý xe vào: kiểm tra tính hợp lệ của biển số và thẻ NFC trong các phiếu đang xử lý, tạo phiên gửi mới
    /// </summary>
    public async Task<KetQuaXeVaoDto> XuLyXeVao(YeuCauXeVaoDto dto)
    {
        using var context = TaoDbContext();

        if (string.IsNullOrWhiteSpace(dto.MaTheNfc) || string.IsNullOrWhiteSpace(dto.BienSo))
        {
            throw new Exception("Mã thẻ NFC và Biển số xe không được để trống!");
        }

        var bienSoChuan = dto.BienSo.Trim().ToUpper();
        var bienSoSoSanh = ChuanHoaBienSo(bienSoChuan);

        // Lấy danh sách các phiếu đang gửi để kiểm tra trùng lặp
        var danhSachDangGui = await context.PhienGuiXe
            .Where(p => p.TrangThai == "DangGui")
            .ToListAsync();

        // 1. Kiểm tra biển số xe có đang có phiếu đang xử lý chưa ra không
        var phienBienSo = danhSachDangGui.FirstOrDefault(p => ChuanHoaBienSo(p.BienSo) == bienSoSoSanh);
        if (phienBienSo != null)
        {
            var gioVao = phienBienSo.ThoiGianVao.ToLocalTime().ToString("HH:mm dd/MM/yyyy");
            var maTheCu = string.IsNullOrEmpty(phienBienSo.TheNfcId) ? "---" : phienBienSo.TheNfcId;
            throw new Exception($"Biển số [{bienSoChuan}] hiện ĐANG GỬI TRONG BÃI (vào {gioVao}, thẻ {maTheCu}) chưa ra!");
        }

        var maTheTrim = dto.MaTheNfc.Trim();

        // 2. Kiểm tra xem thẻ này có đang giữ xe khác chưa ra không
        var phienThe = danhSachDangGui.FirstOrDefault(p => p.TheNfcId == maTheTrim);
        if (phienThe != null)
        {
            var gioVao = phienThe.ThoiGianVao.ToLocalTime().ToString("HH:mm dd/MM/yyyy");
            throw new Exception($"Thẻ NFC [{maTheTrim}] ĐANG ĐƯỢC DÙNG cho xe [{phienThe.BienSo}] (vào {gioVao}) chưa ra!");
        }

        // Kiểm tra xem thẻ này có đăng ký vé tháng hay không (ưu tiên theo mã thẻ, dự phòng theo biển số xe)
        var veThangVao = await context.VeThang
            .Include(v => v.LoaiXe)
            .FirstOrDefaultAsync(v => v.TheNfcId == maTheTrim && v.TrangThai);

        if (veThangVao == null)
        {
            var danhSachVeThang = await context.VeThang
                .Include(v => v.LoaiXe)
                .Where(v => v.TrangThai)
                .ToListAsync();

            veThangVao = danhSachVeThang.FirstOrDefault(v => v.KhopBienSo(bienSoChuan));
            if (veThangVao != null && veThangVao.TheNfcId != maTheTrim)
            {
                // Tự động đồng bộ mã thẻ chuẩn vừa quẹt vào vé tháng
                veThangVao.TheNfcId = maTheTrim;
                await context.SaveChangesAsync();
            }
        }

        string thongBaoVao = "Cho xe vào thành công!";
        if (veThangVao != null)
        {
            var loaiXeList = await context.LoaiXe.ToDictionaryAsync(x => x.Id, x => x.TenLoaiXe);
            var tenCacLoaiXe = string.Join(", ", veThangVao.CacLoaiXeChoPhep.Select(id => loaiXeList.TryGetValue(id, out var name) ? name : $"Loại #{id}"));
            if (string.IsNullOrWhiteSpace(tenCacLoaiXe)) tenCacLoaiXe = veThangVao.LoaiXe?.TenLoaiXe ?? "Không xác định";

            bool bienSoHopLe = veThangVao.KhopBienSo(bienSoChuan);
            bool loaiXeHopLe = veThangVao.ApDungChoLoaiXe(dto.LoaiXeId);
            bool conHan = veThangVao.NgayHetHan >= DateTime.UtcNow;

            if (!bienSoHopLe)
            {
                thongBaoVao = $"⚠️ Thẻ vé tháng ({tenCacLoaiXe}) nhưng KHÔNG ĐÚNG BIỂN SỐ XE! (Đăng ký: {veThangVao.BienSoXe}, xe vào: {bienSoChuan}). Ghi nhận vé vãng lai.";
            }
            else if (!loaiXeHopLe)
            {
                var tenXeHienTai = loaiXeList.TryGetValue(dto.LoaiXeId, out var nameXe) ? nameXe : "phương tiện này";
                thongBaoVao = $"⚠️ Thẻ vé tháng ({tenCacLoaiXe}) KHÔNG ÁP DỤNG cho [{tenXeHienTai}]! Tính vé vãng lai.";
            }
            else if (conHan)
            {
                var soNgay = (int)Math.Ceiling((veThangVao.NgayHetHan - DateTime.UtcNow).TotalDays);
                thongBaoVao = $"🎟️ VÉ THÁNG ({tenCacLoaiXe}): {veThangVao.HoTenChuXe} • Hạn còn {soNgay} ngày (đến {veThangVao.NgayHetHan.ToLocalTime():dd/MM/yyyy})";
            }
            else
            {
                thongBaoVao = $"⚠️ Vé tháng ({tenCacLoaiXe}) ĐÃ HẾT HẠN ({veThangVao.NgayHetHan.ToLocalTime():dd/MM/yyyy})! Tính vé vãng lai.";
            }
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

        context.PhienGuiXe.Add(phienMoi);
        await context.SaveChangesAsync();

        return new KetQuaXeVaoDto
        {
            ThanhCong = true,
            ThongBao = thongBaoVao,
            PhienGuiXeId = phienMoi.Id,
            BienSo = phienMoi.BienSo,
            ThoiGianVao = phienMoi.ThoiGianVao,
            AnhVao = phienMoi.AnhVao
        };
    }

    /// <summary>
    /// Quẹt thẻ tại làn ra để đối soát biển số và tính tiền phí gửi xe
    /// </summary>
    public async Task<KetQuaTinhTienDto> TinhTienXeRa(YeuCauXeRaDto dto)
    {
        using var context = TaoDbContext();

        var maTheTrim = dto.MaTheNfc.Trim();

        var phienGuiXe = await context.PhienGuiXe
            .Include(p => p.LoaiXe)
            .FirstOrDefaultAsync(p => p.TheNfcId == maTheTrim && p.TrangThai == "DangGui");

        if (phienGuiXe == null)
        {
            throw new Exception("Thẻ này hiện không có xe nào đang gửi trong bãi!");
        }

        var bangGia = await context.BangGia
            .FirstOrDefaultAsync(b => b.LoaiXeId == phienGuiXe.LoaiXeId);

        if (bangGia == null)
        {
            bangGia = new BangGia { LoaiBangGia = "TheoLuot", GiaCoBan = 5000, SoGioBlockDau = 4, GiaBlockTiepTheo = 2000 };
        }

        var thoiGianHienTai = DateTime.UtcNow;

        // Kiểm tra xem thẻ có phải là Vé Tháng còn hạn hay không (ưu tiên theo mã thẻ, dự phòng theo biển số)
        var veThang = await context.VeThang
            .Include(v => v.LoaiXe)
            .FirstOrDefaultAsync(v => v.TheNfcId == maTheTrim && v.TrangThai);

        if (veThang == null && !string.IsNullOrWhiteSpace(phienGuiXe.BienSo))
        {
            var danhSachVeThang = await context.VeThang
                .Include(v => v.LoaiXe)
                .Where(v => v.TrangThai)
                .ToListAsync();

            veThang = danhSachVeThang.FirstOrDefault(v => v.KhopBienSo(phienGuiXe.BienSo));
            if (veThang != null && veThang.TheNfcId != maTheTrim)
            {
                veThang.TheNfcId = maTheTrim;
                await context.SaveChangesAsync();
            }
        }

        bool laVeThangConHan = false;
        decimal soTien = 0;
        string? thongTinVeThang = null;

        if (veThang != null)
        {
            var loaiXeList = await context.LoaiXe.ToDictionaryAsync(x => x.Id, x => x.TenLoaiXe);
            var tenCacLoaiXe = string.Join(", ", veThang.CacLoaiXeChoPhep.Select(id => loaiXeList.TryGetValue(id, out var name) ? name : $"Loại #{id}"));
            if (string.IsNullOrWhiteSpace(tenCacLoaiXe)) tenCacLoaiXe = veThang.LoaiXe?.TenLoaiXe ?? "Không xác định";

            bool bienSoHopLe = veThang.KhopBienSo(phienGuiXe.BienSo);
            bool loaiXeHopLe = veThang.ApDungChoLoaiXe(phienGuiXe.LoaiXeId);
            bool conHan = veThang.NgayHetHan >= thoiGianHienTai;

            if (!bienSoHopLe)
            {
                // Thẻ vé tháng nhưng xe thực tế không khớp với đăng ký: Vẫn tính tiền vé vãng lai & Cảnh báo
                soTien = _tinhTienService.TinhTienGuiXe(bangGia, phienGuiXe.ThoiGianVao, thoiGianHienTai, "VangLai");
                thongTinVeThang = $"⚠️ THẺ VÉ THÁNG NHƯNG KHÔNG ĐÚNG XE! (Đăng ký: {veThang.BienSoXe}, xe thực tế: {phienGuiXe.BienSo}) - Thu phí vé vãng lai";
            }
            else if (!conHan)
            {
                // Vé tháng đã hết hạn: Vẫn tính tiền vé vãng lai & Cảnh báo hết hạn
                soTien = _tinhTienService.TinhTienGuiXe(bangGia, phienGuiXe.ThoiGianVao, thoiGianHienTai, "VangLai");
                thongTinVeThang = $"⚠️ VÉ THÁNG ({tenCacLoaiXe}) ĐÃ HẾT HẠN từ {veThang.NgayHetHan.ToLocalTime():dd/MM/yyyy} - Thu phí vé vãng lai";
            }
            else if (!loaiXeHopLe)
            {
                // Loại xe không được áp dụng
                soTien = _tinhTienService.TinhTienGuiXe(bangGia, phienGuiXe.ThoiGianVao, thoiGianHienTai, "VangLai");
                thongTinVeThang = $"⚠️ Thẻ vé tháng ({tenCacLoaiXe}) không áp dụng cho [{phienGuiXe.LoaiXe?.TenLoaiXe}] - Thu phí vé vãng lai";
            }
            else
            {
                // Hợp lệ tuyệt đối: Miễn phí vé tháng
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

        return new KetQuaTinhTienDto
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
        };
    }

    /// <summary>
    /// Xác nhận thanh toán và cho xe ra khỏi bãi
    /// </summary>
    public async Task<KetQuaXeRaDto> XuLyXeRa(YeuCauXeRaDto dto)
    {
        using var context = TaoDbContext();

        var maTheTrim = dto.MaTheNfc.Trim();

        var phienGuiXe = await context.PhienGuiXe
            .FirstOrDefaultAsync(p => p.TheNfcId == maTheTrim && p.TrangThai == "DangGui");

        if (phienGuiXe == null)
        {
            throw new Exception("Không có phiên gửi xe đang hoạt động cho thẻ này!");
        }

        if (!string.IsNullOrWhiteSpace(dto.BienSoQuetRa))
        {
            var bienSoRaChuan = dto.BienSoQuetRa.Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");
            var bienSoGocChuan = phienGuiXe.BienSo.Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");
            if (bienSoRaChuan != bienSoGocChuan)
            {
                throw new Exception($"Biển số xe ra ({dto.BienSoQuetRa}) không khớp với biển số lúc vào ({phienGuiXe.BienSo})!");
            }
        }

        var thoiGianRa = DateTime.UtcNow;
        decimal soTien = 0;

        // 1. Kiểm tra xem thẻ này có phải là Vé Tháng còn hạn hay không (ưu tiên theo mã thẻ, dự phòng theo biển số)
        var veThang = await context.VeThang
            .FirstOrDefaultAsync(v => v.TheNfcId == maTheTrim && v.TrangThai);

        if (veThang == null && !string.IsNullOrWhiteSpace(phienGuiXe.BienSo))
        {
            var danhSachVeThang = await context.VeThang
                .Where(v => v.TrangThai)
                .ToListAsync();

            veThang = danhSachVeThang.FirstOrDefault(v => v.KhopBienSo(phienGuiXe.BienSo));
            if (veThang != null && veThang.TheNfcId != maTheTrim)
            {
                veThang.TheNfcId = maTheTrim;
                await context.SaveChangesAsync();
            }
        }

        bool laVeThangHopLe = veThang != null 
            && veThang.KhopBienSo(phienGuiXe.BienSo) 
            && veThang.ApDungChoLoaiXe(phienGuiXe.LoaiXeId) 
            && veThang.NgayHetHan >= thoiGianRa;

        if (laVeThangHopLe)
        {
            soTien = 0m; // Vé tháng miễn phí lượt gửi
        }
        else
        {
            var bangGia = await context.BangGia.FirstOrDefaultAsync(b => b.LoaiXeId == phienGuiXe.LoaiXeId);
            soTien = _tinhTienService.TinhTienGuiXe(bangGia ?? new BangGia { GiaCoBan = 5000 }, phienGuiXe.ThoiGianVao, thoiGianRa, "VangLai");
        }

        phienGuiXe.ThoiGianRa = thoiGianRa;
        phienGuiXe.NhanVienRaId = dto.NhanVienRaId;
        phienGuiXe.SoTien = soTien;
        phienGuiXe.TrangThai = "DaRa";

        // Sau khi hoàn thành lượt gửi, xóa luôn ảnh trên ổ cứng để tránh nặng hệ thống
        if (!string.IsNullOrWhiteSpace(phienGuiXe.AnhVao))
        {
            HinhAnhXeHelper.XoaAnhXe(phienGuiXe.AnhVao);
            phienGuiXe.AnhVao = null;
        }
        if (!string.IsNullOrWhiteSpace(phienGuiXe.AnhRa))
        {
            HinhAnhXeHelper.XoaAnhXe(phienGuiXe.AnhRa);
            phienGuiXe.AnhRa = null;
        }

        await context.SaveChangesAsync();

        return new KetQuaXeRaDto
        {
            ThanhCong = true,
            ThongBao = "Xe đã ra bãi thành công!",
            SoTien = phienGuiXe.SoTien,
            ThoiGianRa = phienGuiXe.ThoiGianRa.Value
        };
    }

    /// <summary>
    /// Xử lý sự cố mất thẻ vé lượt: tính phí gửi + phí đền bù mất thẻ, khóa thẻ cũ và cho xe ra
    /// </summary>
    public async Task<KetQuaXeRaDto> XuLyMatTheAsync(Guid phienId, decimal phiDenBu, string? ghiChu, Guid? nhanVienId)
    {
        using var context = TaoDbContext();
        var phien = await context.PhienGuiXe
            .Include(p => p.LoaiXe)
            .FirstOrDefaultAsync(p => p.Id == phienId && p.TrangThai == "DangGui");

        if (phien == null)
        {
            throw new Exception("Không tìm thấy phiên gửi xe đang hoạt động trong bãi!");
        }

        var bangGia = await context.BangGia.FirstOrDefaultAsync(b => b.LoaiXeId == phien.LoaiXeId);
        var thoiGianRa = DateTime.UtcNow;
        var phiGui = _tinhTienService.TinhTienGuiXe(bangGia ?? new BangGia { GiaCoBan = 5000 }, phien.ThoiGianVao, thoiGianRa, "VangLai");
        var tongTien = phiGui + (phiDenBu > 0 ? phiDenBu : 50000m);

        phien.ThoiGianRa = thoiGianRa;
        phien.NhanVienRaId = nhanVienId;
        phien.SoTien = tongTien;
        phien.TrangThai = "DaRa";
        phien.GhiChu = $"[MẤT THẺ {phien.TheNfcId}] Phí gửi: {phiGui:N0}đ + Đền bù thẻ: {phiDenBu:N0}đ. {ghiChu}".Trim();

        // Xóa ảnh lúc vào khi xử lý xong lượt gửi
        if (!string.IsNullOrWhiteSpace(phien.AnhVao))
        {
            HinhAnhXeHelper.XoaAnhXe(phien.AnhVao);
            phien.AnhVao = null;
        }

        // Tạm khóa thẻ nếu có vé tháng
        var veThang = await context.VeThang.FirstOrDefaultAsync(v => v.TheNfcId == phien.TheNfcId);
        if (veThang != null)
        {
            veThang.TrangThai = false;
            veThang.GhiChu = $"[TẠM KHÓA DO BÁO MẤT THẺ NGÀY {DateTime.Now:dd/MM/yyyy}] {veThang.GhiChu}".Trim();
        }

        await context.SaveChangesAsync();

        return new KetQuaXeRaDto
        {
            ThanhCong = true,
            ThongBao = $"Đã xử lý mất thẻ cho xe [{phien.BienSo}]. Tổng thu: {tongTien:N0} VNĐ",
            SoTien = tongTien,
            ThoiGianRa = thoiGianRa
        };
    }

    /// <summary>
    /// Lấy danh sách các xe đang gửi trong bãi để tìm kiếm xử lý mất thẻ hoặc kiểm tra quá hạn
    /// </summary>
    public async Task<List<PhienGuiXe>> LayDanhSachXeDangGuiAsync(string? tuKhoa = null)
    {
        using var context = TaoDbContext();
        var query = context.PhienGuiXe
            .Include(p => p.LoaiXe)
            .Where(p => p.TrangThai == "DangGui")
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var tk = tuKhoa.Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");
            query = query.Where(p => p.BienSo.Replace(".", "").Replace("-", "").Replace(" ", "").Contains(tk) || p.TheNfcId.Contains(tuKhoa.Trim()));
        }

        return await query.OrderByDescending(p => p.ThoiGianVao).Take(50).ToListAsync();
    }

    /// <summary>
    /// Thống kê lượt xe và doanh thu ca trực hôm nay
    /// </summary>
    public async Task<ThongKeCaTrucDto> LayThongKeCaTruc()
    {
        using var context = TaoDbContext();
        var dauNgayUtc = DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Local).ToUniversalTime();

        var xeDangGui = await context.PhienGuiXe.CountAsync(p => p.TrangThai == "DangGui");
        var xeVaoHomNay = await context.PhienGuiXe.CountAsync(p => p.ThoiGianVao >= dauNgayUtc);
        var xeRaHomNay = await context.PhienGuiXe.CountAsync(p => p.ThoiGianRa >= dauNgayUtc && p.TrangThai == "DaRa");
        var doanhThuHomNay = await context.PhienGuiXe
            .Where(p => p.ThoiGianRa >= dauNgayUtc && p.TrangThai == "DaRa")
            .SumAsync(p => (decimal?)p.SoTien) ?? 0;

        return new ThongKeCaTrucDto
        {
            XeDangGui = xeDangGui,
            XeVaoHomNay = xeVaoHomNay,
            XeRaHomNay = xeRaHomNay,
            DoanhThuHomNay = doanhThuHomNay
        };
    }
}
