using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace app_tram.Models;

/// <summary>
/// Quản lý và lưu trữ toàn bộ thông tin cấu hình cài đặt (Setting) của Trạm Kiểm Soát:
/// - Chế độ làn hoạt động ("Vao" hoặc "Ra")
/// - Cấu hình nguồn Camera cho Làn Vào (Webcam USB hoặc Camera IP RTSP)
/// - Cấu hình nguồn Camera cho Làn Ra (Webcam USB hoặc Camera IP RTSP)
/// - Cấu hình phím tắt thao tác nhanh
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

    // ─── CẤU HÌNH TÀI KHOẢN NGÂN HÀNG (VIETQR LÀN RA) ───
    public string NganHangMa { get; set; } = "MB";
    public string NganHangBin { get; set; } = "970422";
    public string NganHangTen { get; set; } = "MB Bank (Ngân hàng Quân Đội)";
    public string SoTaiKhoan { get; set; } = "";
    public string TenChuTaiKhoan { get; set; } = "";

    // ─── CẤU HÌNH PHÍM TẮT THAO TÁC ───
    public string PhimChupAnhVao { get; set; } = "Space";       // Phím chụp & quét AI biển số (Làn Vào)
    public string PhimXeKhongBienSo { get; set; } = "F4";        // Phím tạo phiếu xe không biển số / xe đạp (Làn Vào)
    public string PhimHuyPhieuVao { get; set; } = "Escape";     // Phím hủy bỏ phiếu tạm / xe lùi quay đầu (Làn Vào)
    public string PhimLuuPhieuVao { get; set; } = "F2";         // Phím xác nhận lưu phiếu vào CSDL (Làn Vào)
    public string PhimChoXeRa { get; set; } = "F9";             // Phím xác nhận thu tiền & cho xe ra (Làn Ra)
    public string PhimXuLyMatThe { get; set; } = "F8";          // Phím mở giao diện xử lý sự cố mất thẻ (Làn Ra)

    [JsonIgnore]
    public Keys KeyChupAnhVao => ParseKey(PhimChupAnhVao, Keys.Space);

    [JsonIgnore]
    public Keys KeyXeKhongBienSo => ParseKey(PhimXeKhongBienSo, Keys.F4);

    [JsonIgnore]
    public Keys KeyHuyPhieuVao => ParseKey(PhimHuyPhieuVao, Keys.Escape);

    [JsonIgnore]
    public Keys KeyLuuPhieuVao => ParseKey(PhimLuuPhieuVao, Keys.F2);

    [JsonIgnore]
    public Keys KeyChoXeRa => ParseKey(PhimChoXeRa, Keys.F9);

    [JsonIgnore]
    public Keys KeyXuLyMatThe => ParseKey(PhimXuLyMatThe, Keys.F8);

    public static Keys ParseKey(string? keyName, Keys defaultKey)
    {
        if (string.IsNullOrWhiteSpace(keyName)) return defaultKey;
        if (Enum.TryParse<Keys>(keyName.Trim(), true, out var key))
        {
            return key;
        }
        return defaultKey;
    }

    public void KhoiPhucPhimTatMacDinh()
    {
        PhimChupAnhVao = "Space";
        PhimXeKhongBienSo = "F4";
        PhimHuyPhieuVao = "Escape";
        PhimLuuPhieuVao = "F2";
        PhimChoXeRa = "F9";
        PhimXuLyMatThe = "F8";
    }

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
