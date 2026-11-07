namespace server_api.DTOs;

public class DangNhapDto
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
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
}

public class YeuCauXeRaDto
{
    public string MaTheNfc { get; set; } = string.Empty;
    public string? BienSoQuetRa { get; set; }
    public Guid? NhanVienRaId { get; set; }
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
}
