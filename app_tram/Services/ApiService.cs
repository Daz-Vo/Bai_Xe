using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace app_tram.Services;

public class YeuCauXeVaoDto
{
    public string MaTheNfc { get; set; } = string.Empty;
    public string BienSo { get; set; } = string.Empty;
    public int LoaiXeId { get; set; } = 1;
    public Guid? NhanVienVaoId { get; set; }
}

public class KetQuaXeVaoDto
{
    public bool ThanhCong { get; set; }
    public string ThongBao { get; set; } = string.Empty;
    public Guid PhienGuiXeId { get; set; }
    public string BienSo { get; set; } = string.Empty;
    public DateTime ThoiGianVao { get; set; }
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

public class ApiService
{
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiService(string baseUrl = "http://localhost:5125")
    {
        _client = new HttpClient
        {
            BaseAddress = new Uri(baseUrl),
            Timeout = TimeSpan.FromSeconds(5)
        };
    }

    public async Task<KetQuaXeVaoDto?> XuLyXeVao(YeuCauXeVaoDto dto)
    {
        var response = await _client.PostAsJsonAsync("/api/tram/xe-vao", dto);
        if (!response.IsSuccessStatusCode)
        {
            var loi = await response.Content.ReadAsStringAsync();
            throw new Exception(TrangThaiLoi(loi));
        }
        return await response.Content.ReadFromJsonAsync<KetQuaXeVaoDto>(JsonOptions);
    }

    public async Task<KetQuaTinhTienDto?> TinhTienXeRa(YeuCauXeRaDto dto)
    {
        var response = await _client.PostAsJsonAsync("/api/tram/tinh-tien", dto);
        if (!response.IsSuccessStatusCode)
        {
            var loi = await response.Content.ReadAsStringAsync();
            throw new Exception(TrangThaiLoi(loi));
        }
        return await response.Content.ReadFromJsonAsync<KetQuaTinhTienDto>(JsonOptions);
    }

    public async Task<KetQuaXeRaDto?> XuLyXeRa(YeuCauXeRaDto dto)
    {
        var response = await _client.PostAsJsonAsync("/api/tram/xe-ra", dto);
        if (!response.IsSuccessStatusCode)
        {
            var loi = await response.Content.ReadAsStringAsync();
            throw new Exception(TrangThaiLoi(loi));
        }
        return await response.Content.ReadFromJsonAsync<KetQuaXeRaDto>(JsonOptions);
    }

    public async Task<ThongKeCaTrucDto?> LayThongKeCaTruc()
    {
        try
        {
            return await _client.GetFromJsonAsync<ThongKeCaTrucDto>("/api/bao-cao/tong-quan", JsonOptions);
        }
        catch
        {
            return null;
        }
    }

    private string TrangThaiLoi(string jsonLoi)
    {
        try
        {
            using var doc = JsonDocument.Parse(jsonLoi);
            if (doc.RootElement.TryGetProperty("thongBao", out var prop))
            {
                return prop.GetString() ?? "Lỗi xử lý nghiệp vụ!";
            }
        }
        catch { }
        return jsonLoi;
    }
}
