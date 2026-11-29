namespace WebAdmin.DTOs;

public class DangNhapDto
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
}

public class DangKyDto
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string VaiTro { get; set; } = "NhanVien"; // "Admin", "NhanVien"
    public string? MaXacThucAdmin { get; set; }
}

public class KetQuaDangNhapDto
{
    public string Token { get; set; } = string.Empty;
    public Guid Id { get; set; }
    public string TenDangNhap { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string VaiTro { get; set; } = string.Empty;
}

public class YeuCauXeVaoDto
{
    public string MaTheNfc { get; set; } = string.Empty;
    public string BienSo { get; set; } = string.Empty;
    public int LoaiXeId { get; set; } = 1;
    public Guid? NhanVienVaoId { get; set; }
    public string? AnhVao { get; set; }
}

public class YeuCauXeRaDto
{
    public string MaTheNfc { get; set; } = string.Empty;
    public string? BienSoQuetRa { get; set; }
    public Guid? NhanVienRaId { get; set; }
    public string? AnhRa { get; set; }
}

public class KetQuaTinhTienDto
{
    public Guid PhienGuiXeId { get; set; }
    public string MaTheNfc { get; set; } = string.Empty;
    public string BienSo { get; set; } = string.Empty;
    public string? BienSoQuetRa { get; set; }
    public bool KhopBienSo { get; set; }
    public DateTime ThoiGianVao { get; set; }
    public DateTime ThoiGianRa { get; set; }
    public double TongSoGio { get; set; }
    public decimal SoTien { get; set; }
    public string TenLoaiXe { get; set; } = string.Empty;
    public bool LaVeThang { get; set; } = false;
    public string? ThongTinVeThang { get; set; }
    public string? AnhVao { get; set; }
}

public class DangKyVeThangDto
{
    public string TheNfcId { get; set; } = string.Empty;
    public string BienSoXe { get; set; } = string.Empty;
    public string HoTenChuXe { get; set; } = string.Empty;
    public string? SoDienThoai { get; set; }
    public int LoaiXeId { get; set; } = 1;
    public List<int>? DanhSachLoaiXeIds { get; set; } // Danh sách ID các loại xe được áp dụng (1 hoặc nhiều)
    public int SoThangDangKy { get; set; } = 1; // 1, 3, 6, 12 tháng
    public DateTime? NgayBatDau { get; set; } // Tùy chọn ngày bắt đầu (mặc định hôm nay)
    public decimal? GiaVe { get; set; }
    public string? GhiChu { get; set; }
}

public class GiaHanVeThangDto
{
    public int SoThangGiaHan { get; set; } = 1; // 1, 3, 6, 12 tháng
    public decimal? SoTienThu { get; set; }
    public string? GhiChu { get; set; }
}

public class CapNhatVeThangDto
{
    public string? TheNfcId { get; set; }
    public string BienSoXe { get; set; } = string.Empty;
    public string HoTenChuXe { get; set; } = string.Empty;
    public string? SoDienThoai { get; set; }
    public int LoaiXeId { get; set; } = 1;
    public List<int>? DanhSachLoaiXeIds { get; set; }
    public decimal? GiaVe { get; set; }
    public DateTime? NgayBatDau { get; set; }
    public DateTime? NgayHetHan { get; set; }
    public bool? TrangThai { get; set; }
    public string? GhiChu { get; set; }
}

public class ThongTinVeThangDto
{
    public int Id { get; set; }
    public string TheNfcId { get; set; } = string.Empty;
    public string BienSoXe { get; set; } = string.Empty;
    public string HoTenChuXe { get; set; } = string.Empty;
    public string? SoDienThoai { get; set; }
    public int LoaiXeId { get; set; }
    public string TenLoaiXe { get; set; } = string.Empty;
    public List<int> DanhSachLoaiXeIds { get; set; } = new();
    public string TenCacLoaiXe { get; set; } = string.Empty; // Chuỗi hiển thị tên các loại xe áp dụng
    public decimal GiaVe { get; set; }
    public DateTime NgayBatDau { get; set; }
    public DateTime NgayHetHan { get; set; }
    public bool ConHan { get; set; }
    public int SoNgayConLai { get; set; }
    public bool TrangThai { get; set; }
    public string? GhiChu { get; set; }
}

public class XuLyMatTheDto
{
    public Guid PhienGuiXeId { get; set; }
    public decimal PhiDenBu { get; set; } = 50000;
    public Guid? NhanVienRaId { get; set; }
    public string? GhiChu { get; set; }
}

public class XeGuiQuaHanDto
{
    public Guid Id { get; set; }
    public string BienSo { get; set; } = string.Empty;
    public string MaTheNfc { get; set; } = string.Empty;
    public string TenLoaiXe { get; set; } = string.Empty;
    public DateTime ThoiGianVao { get; set; }
    public double SoGioGui { get; set; }
    public double SoNgayGui { get; set; }
    public string MucDoCanhBao { get; set; } = "QuaDemHopLe"; // "QuaDemHopLe", "Qua3Ngay", "Qua7Ngay"
    public string? GhiChu { get; set; }
}
