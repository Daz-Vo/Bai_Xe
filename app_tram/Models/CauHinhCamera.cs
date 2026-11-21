using System;

namespace app_tram.Models;

/// <summary>
/// Lớp đại diện tương thích ngược cho CauHinhTram (Cấu hình cài đặt trạm kiểm soát).
/// </summary>
public class CauHinhCamera : CauHinhTram
{
    public new static CauHinhCamera TaiCauHinh()
    {
        var tram = CauHinhTram.TaiCauHinh();
        return new CauHinhCamera
        {
            CheDoLan = tram.CheDoLan,
            CameraVaoIndex = tram.CameraVaoIndex,
            CameraVaoUrl = tram.CameraVaoUrl,
            DungRtspVao = tram.DungRtspVao,
            TatCamVao = tram.TatCamVao,
            CameraRaIndex = tram.CameraRaIndex,
            CameraRaUrl = tram.CameraRaUrl,
            DungRtspRa = tram.DungRtspRa,
            TatCamRa = tram.TatCamRa
        };
    }
}
