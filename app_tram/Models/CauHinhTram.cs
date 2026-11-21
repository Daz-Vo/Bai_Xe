using System;
using System.IO;
using System.Text.Json;

namespace app_tram.Models;

/// <summary>
/// Quản lý và lưu trữ toàn bộ thông tin cấu hình cài đặt (Setting) của Trạm Kiểm Soát:
/// - Chế độ làn hoạt động ("Vao" hoặc "Ra")
/// - Cấu hình nguồn Camera cho Làn Vào (Webcam USB hoặc Camera IP RTSP)
/// - Cấu hình nguồn Camera cho Làn Ra (Webcam USB hoặc Camera IP RTSP)
/// </summary>
public class CauHinhTram
{
    /// <summary>
    /// Chế độ làn hoạt động của trạm: "Vao" (Làn Vào / Check-In) hoặc "Ra" (Làn Ra / Check-Out)
    /// </summary>
    public string CheDoLan { get; set; } = "Vao";

    /// <summary>
    /// Loại phương tiện mặc định cho trạm (1: Xe máy, 2: Ô tô, 3: Xe đạp / Xe điện)
    /// </summary>
    public int LoaiXeMacDinhId { get; set; } = 1;

    /// <summary>
    /// Tên cổng USB COM kết nối module đọc thẻ RFID/NFC (ví dụ: "COM3", "COM4", hoặc "")
    /// </summary>
    public string CongUsbNfc { get; set; } = "";

    // ─── CẤU HÌNH CAMERA LÀN VÀO ───
    public int CameraVaoIndex { get; set; } = 0;
    public string CameraVaoUrl { get; set; } = "";
    public bool DungRtspVao { get; set; } = false;
    public bool TatCamVao { get; set; } = false;

    // ─── CẤU HÌNH CAMERA LÀN RA ───
    public int CameraRaIndex { get; set; } = 1;
    public string CameraRaUrl { get; set; } = "";
    public bool DungRtspRa { get; set; } = false;
    public bool TatCamRa { get; set; } = false;

    private static string DuongDanFileSetting => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cauhinh_tram.json");
    private static string DuongDanFileSettingCu => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cauhinh_camera.json");

    /// <summary>
    /// Tải cấu hình cài đặt từ file JSON
    /// </summary>
    public static CauHinhTram TaiCauHinh()
    {
        try
        {
            string duongDan = File.Exists(DuongDanFileSetting) ? DuongDanFileSetting : DuongDanFileSettingCu;
            if (File.Exists(duongDan))
            {
                var json = File.ReadAllText(duongDan);
                return JsonSerializer.Deserialize<CauHinhTram>(json) ?? new CauHinhTram();
            }
        }
        catch { }
        return new CauHinhTram();
    }

    /// <summary>
    /// Lưu cấu hình cài đặt hiện tại ra file JSON
    /// </summary>
    public void LuuCauHinh()
    {
        try
        {
            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(DuongDanFileSetting, json);
            File.WriteAllText(DuongDanFileSettingCu, json); // Ghi đè file cũ để tương thích ngược
        }
        catch { }
    }
}
