using WebAdmin.Entities;

namespace WebAdmin.Services;

public interface ITinhTienService
{
    decimal TinhTienGuiXe(BangGia bangGia, DateTime thoiGianVao, DateTime thoiGianRa, string? loaiThe = "VangLai");
}

public class TinhTienService : ITinhTienService
{
    public decimal TinhTienGuiXe(BangGia bangGia, DateTime thoiGianVao, DateTime thoiGianRa, string? loaiThe = "VangLai")
    {
        // Nếu là vé tháng thì miễn phí lượt gửi
        if (!string.IsNullOrEmpty(loaiThe) && loaiThe.Equals("VeThang", StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }

        var khoangThoiGian = thoiGianRa - thoiGianVao;
        var tongSoGio = Math.Ceiling(khoangThoiGian.TotalHours);
        if (tongSoGio <= 0) tongSoGio = 1;

        decimal tongTien = 0;

        switch (bangGia.LoaiBangGia)
        {
            case "TheoLuot":
                tongTien = bangGia.GiaCoBan;
                // Nếu vượt quá block giờ đầu của lượt thì cộng thêm phí
                if (tongSoGio > bangGia.SoGioBlockDau)
                {
                    var gioVuot = (decimal)(tongSoGio - bangGia.SoGioBlockDau);
                    tongTien += gioVuot * bangGia.GiaBlockTiepTheo;
                }
                break;

            case "TheoGio":
                if (tongSoGio <= bangGia.SoGioBlockDau)
                {
                    tongTien = bangGia.GiaCoBan;
                }
                else
                {
                    var gioTiepTheo = (decimal)(tongSoGio - bangGia.SoGioBlockDau);
                    tongTien = bangGia.GiaCoBan + (gioTiepTheo * bangGia.GiaBlockTiepTheo);
                }
                break;

            default:
                tongTien = bangGia.GiaCoBan;
                break;
        }

        // Kiểm tra phụ thu qua đêm: Nếu gửi qua khung giờ đêm (22h đến 06h sáng hôm sau)
        bool coQuaDem = KiemTraCoQuaDem(thoiGianVao, thoiGianRa);
        if (coQuaDem)
        {
            tongTien += bangGia.PhuPhiDem;
        }

        return tongTien;
    }

    private bool KiemTraCoQuaDem(DateTime vao, DateTime ra)
    {
        // Nếu chênh lệch hơn 12 tiếng hoặc thời gian trải qua khoảng 23h - 5h
        if ((ra - vao).TotalHours >= 12) return true;
        
        var gioVao = vao.Hour;
        var gioRa = ra.Hour;
        if (gioVao >= 22 || gioRa <= 5 || (vao.Date != ra.Date && gioRa >= 0))
        {
            return true;
        }
        return false;
    }
}
