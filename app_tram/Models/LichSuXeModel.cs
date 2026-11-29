namespace app_tram.Models;

/// <summary>
/// Model hiển thị trên DataGridView cho lượt xe ra (Check-Out)
/// </summary>
public class LichSuXeRaModel
{
    public string BienSo { get; set; } = string.Empty;
    public string LoaiXe { get; set; } = string.Empty;
    public string ThoiGianVao { get; set; } = string.Empty;
    public string ThoiGianRa { get; set; } = string.Empty;
    public string SoTien { get; set; } = string.Empty;
    public string MaThe { get; set; } = string.Empty;
    public string? AnhVao { get; set; }
}

/// <summary>
/// Model hiển thị trên DataGridView cho lượt xe vào (Check-In)
/// </summary>
public class LichSuXeVaoModel
{
    public string BienSo { get; set; } = string.Empty;
    public string LoaiXe { get; set; } = string.Empty;
    public string ThoiGianVao { get; set; } = string.Empty;
    public string MaThe { get; set; } = string.Empty;
    public string? AnhVao { get; set; }
}
