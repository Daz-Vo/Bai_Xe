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
            TatCamRa = tram.TatCamRa,
            NganHangMa = tram.NganHangMa,
            NganHangBin = tram.NganHangBin,
            NganHangTen = tram.NganHangTen,
            SoTaiKhoan = tram.SoTaiKhoan,
            TenChuTaiKhoan = tram.TenChuTaiKhoan,
            LoaiXeMacDinhId = tram.LoaiXeMacDinhId,
            CongUsbNfc = tram.CongUsbNfc,
            PhimChupAnhVao = tram.PhimChupAnhVao,
            PhimXeKhongBienSo = tram.PhimXeKhongBienSo,
            PhimHuyPhieuVao = tram.PhimHuyPhieuVao,
            PhimLuuPhieuVao = tram.PhimLuuPhieuVao,
            PhimChoXeRa = tram.PhimChoXeRa,
            PhimXuLyMatThe = tram.PhimXuLyMatThe
        };
    }
}
