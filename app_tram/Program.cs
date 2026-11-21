using System;
using System.Linq;
using System.Windows.Forms;

namespace app_tram;

internal static class Program
{
    /// <summary>
    ///  Điểm khởi chạy chính của ứng dụng Trạm Kiểm Soát.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        // Kiểm tra nếu có tham số dòng lệnh gán chế độ làn: ví dụ "app_tram.exe --ra" hoặc "app_tram.exe --vao"
        string? cheDoLanThamSo = null;
        if (args != null && args.Length > 0)
        {
            if (args.Any(a => a.Equals("--ra", StringComparison.OrdinalIgnoreCase) || 
                              a.Equals("--lan=ra", StringComparison.OrdinalIgnoreCase) || 
                              a.Equals("-ra", StringComparison.OrdinalIgnoreCase) ||
                              a.Equals("/ra", StringComparison.OrdinalIgnoreCase)))
            {
                cheDoLanThamSo = "Ra";
            }
            else if (args.Any(a => a.Equals("--vao", StringComparison.OrdinalIgnoreCase) || 
                                   a.Equals("--lan=vao", StringComparison.OrdinalIgnoreCase) || 
                                   a.Equals("-vao", StringComparison.OrdinalIgnoreCase) ||
                                   a.Equals("/vao", StringComparison.OrdinalIgnoreCase)))
            {
                cheDoLanThamSo = "Vao";
            }
        }

        while (true)
        {
            using var formDangNhap = new FormDangNhap();
            if (formDangNhap.ShowDialog() != DialogResult.OK || formDangNhap.NguoiDungDangNhap == null)
            {
                // Người dùng hủy bỏ hoặc đóng form đăng nhập -> Thoát ứng dụng
                break;
            }

            using var formTram = new FormTramKiemSoat(formDangNhap.NguoiDungDangNhap, cheDoLanThamSo);
            Application.Run(formTram);

            // Nếu nhân viên yêu cầu đăng xuất ca trực, vòng lặp quay lại FormDangNhap
            if (!formTram.YeuCauDangXuat)
            {
                break;
            }
        }
    }
}
