using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Text.RegularExpressions;

namespace app_tram.Services;

/// <summary>
/// Tiện ích quản lý lưu trữ, đặt tên chuẩn và hiển thị ảnh chụp phương tiện lúc Vào / Ra bãi xe.
/// </summary>
public static class HinhAnhXeHelper
{
    private static string? _thuMucGocCache;

    /// <summary>
    /// Xác định thư mục gốc lưu trữ ảnh (ưu tiên thư mục WebAdmin/wwwroot/captures để WebAdmin có thể hiển thị trực tiếp)
    /// </summary>
    public static string LayThuMucGocLuuAnh()
    {
        if (!string.IsNullOrEmpty(_thuMucGocCache) && Directory.Exists(_thuMucGocCache))
        {
            return _thuMucGocCache;
        }

        try
        {
            // Tìm ngược lên từ thư mục chạy bin/Debug/... để tìm WebAdmin/wwwroot
            var dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (dir != null)
            {
                var webAdminWwwroot = Path.Combine(dir.FullName, "WebAdmin", "wwwroot");
                if (Directory.Exists(webAdminWwwroot))
                {
                    var capturesPath = Path.Combine(webAdminWwwroot, "captures");
                    if (!Directory.Exists(capturesPath))
                    {
                        Directory.CreateDirectory(capturesPath);
                    }
                    _thuMucGocCache = capturesPath;
                    return capturesPath;
                }
                dir = dir.Parent;
            }
        }
        catch { }

        // Fallback: Thư mục "captures" ngay tại thư mục thực thi app
        var fallbackPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "captures");
        if (!Directory.Exists(fallbackPath))
        {
            Directory.CreateDirectory(fallbackPath);
        }
        _thuMucGocCache = fallbackPath;
        return fallbackPath;
    }

    /// <summary>
    /// Làm sạch chuỗi biển số hoặc mã thẻ để hợp lệ làm tên file trên Windows
    /// </summary>
    public static string LamSachTenFile(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "KHONGXACDINH";
        // Thay thế các ký tự cấm: \ / : * ? " < > | và khoảng trắng
        string clean = Regex.Replace(text.Trim().ToUpper(), @"[\\/:*?""<>|\s]", "-");
        // Giảm bớt các dấu gạch nối liên tiếp
        clean = Regex.Replace(clean, @"-+", "-").Trim('-');
        return string.IsNullOrEmpty(clean) ? "KHONGXACDINH" : clean;
    }

    /// <summary>
    /// Lưu ảnh chụp lúc xe vào ổ cứng với quy ước đặt tên chuẩn:
    /// Thư mục: captures/vao/{yyyy-MM-dd}/
    /// Tên file: VAO_{BienSo}_{yyyyMMdd_HHmmss}_{MaThe}.jpg
    /// </summary>
    /// <returns>Đường dẫn tương đối để lưu vào CSDL (ví dụ: captures/vao/2026-11-29/VAO_...jpg)</returns>
    public static string LuuAnhXeVao(Bitmap bitmap, string bienSo, string maThe, DateTime thoiGianVao)
    {
        var thuMucGoc = LayThuMucGocLuuAnh();
        string ngayThuMuc = thoiGianVao.ToString("yyyy-MM-dd");
        string thuMucVao = Path.Combine(thuMucGoc, "vao", ngayThuMuc);

        if (!Directory.Exists(thuMucVao))
        {
            Directory.CreateDirectory(thuMucVao);
        }

        string bienSoClean = LamSachTenFile(bienSo);
        string maTheClean = LamSachTenFile(maThe);
        string thoiGianStr = thoiGianVao.ToString("yyyyMMdd_HHmmss");

        string tenFile = $"VAO_{bienSoClean}_{thoiGianStr}_{maTheClean}.jpg";
        string duongDanDayDu = Path.Combine(thuMucVao, tenFile);

        // Lưu ảnh nén JPEG chất lượng cao (85%)
        LuuAnhJpegChatLuongCao(bitmap, duongDanDayDu, 85L);

        // Trả về đường dẫn tương đối chuẩn dùng cho cả CSDL và Web:
        return $"captures/vao/{ngayThuMuc}/{tenFile}";
    }

    /// <summary>
    /// Xóa tệp ảnh trên ổ cứng sau khi lượt gửi xe đã hoàn thành (DaRa) để giải phóng dung lượng đĩa.
    /// Tự động dọn dẹp thư mục ngày nếu không còn file ảnh nào.
    /// </summary>
    public static bool XoaAnhXe(string? duongDanAnh)
    {
        if (string.IsNullOrWhiteSpace(duongDanAnh)) return false;

        try
        {
            var duongDanDayDu = LayDuongDanTuyetDoi(duongDanAnh);
            if (!string.IsNullOrEmpty(duongDanDayDu) && File.Exists(duongDanDayDu))
            {
                File.Delete(duongDanDayDu);

                // Dọn dẹp thư mục ngày nếu sau khi xóa không còn tệp nào
                try
                {
                    var parentDir = Path.GetDirectoryName(duongDanDayDu);
                    if (!string.IsNullOrEmpty(parentDir) && Directory.Exists(parentDir))
                    {
                        if (Directory.GetFiles(parentDir).Length == 0 && Directory.GetDirectories(parentDir).Length == 0)
                        {
                            Directory.Delete(parentDir);
                        }
                    }
                }
                catch { }

                return true;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Lỗi xóa ảnh xe]: {ex.Message}");
        }

        return false;
    }

    /// <summary>
    /// Lưu ảnh nén JPEG với mức chất lượng xác định (tiết kiệm dung lượng đĩa, đảm bảo rõ nét biển số)
    /// </summary>
    private static void LuuAnhJpegChatLuongCao(Bitmap bitmap, string duongDan, long chatLuong)
    {
        using var clone = (Bitmap)bitmap.Clone();
        var jgpEncoder = LayEncoder(ImageFormat.Jpeg);
        if (jgpEncoder == null)
        {
            clone.Save(duongDan, ImageFormat.Jpeg);
            return;
        }

        using var myEncoderParameters = new EncoderParameters(1);
        using var myEncoderParameter = new EncoderParameter(Encoder.Quality, chatLuong);
        myEncoderParameters.Param[0] = myEncoderParameter;
        clone.Save(duongDan, jgpEncoder, myEncoderParameters);
    }

    private static ImageCodecInfo? LayEncoder(ImageFormat format)
    {
        var codecs = ImageCodecInfo.GetImageDecoders();
        foreach (var codec in codecs)
        {
            if (codec.FormatID == format.Guid)
            {
                return codec;
            }
        }
        return null;
    }

    /// <summary>
    /// Lấy đường dẫn file tuyệt đối từ đường dẫn tương đối trong CSDL
    /// </summary>
    public static string? LayDuongDanTuyetDoi(string? duongDanTuongDoi)
    {
        if (string.IsNullOrWhiteSpace(duongDanTuongDoi)) return null;

        // Nếu đã là đường dẫn tuyệt đối và file tồn tại
        if (File.Exists(duongDanTuongDoi)) return duongDanTuongDoi;

        string chuanHoa = duongDanTuongDoi.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar).TrimStart(Path.DirectorySeparatorChar);

        // Thử ghép với thư mục gốc lưu ảnh
        var thuMucGoc = LayThuMucGocLuuAnh();
        string path1 = Path.Combine(thuMucGoc, chuanHoa);
        if (File.Exists(path1)) return path1;

        // Nếu chuỗi bắt đầu bằng "captures", thử bỏ "captures" đi rồi ghép
        if (chuanHoa.StartsWith("captures" + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            string sauCaptures = chuanHoa.Substring(("captures" + Path.DirectorySeparatorChar).Length);
            string path2 = Path.Combine(thuMucGoc, sauCaptures);
            if (File.Exists(path2)) return path2;
        }

        // Thử ghép với thư mục wwwroot cha nếu có
        var dirCha = Directory.GetParent(thuMucGoc);
        if (dirCha != null)
        {
            string path3 = Path.Combine(dirCha.FullName, chuanHoa);
            if (File.Exists(path3)) return path3;
        }

        // Thử ghép với BaseDirectory
        string path4 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, chuanHoa);
        if (File.Exists(path4)) return path4;

        return null;
    }

    /// <summary>
    /// Tải Bitmap từ file mà KHÔNG khóa file (tránh lỗi file locked của Windows Forms)
    /// </summary>
    public static Bitmap? TaiAnhKhongKhoaFile(string duongDanTuyetDoi)
    {
        if (string.IsNullOrWhiteSpace(duongDanTuyetDoi) || !File.Exists(duongDanTuyetDoi)) return null;
        try
        {
            var bytes = File.ReadAllBytes(duongDanTuyetDoi);
            using var ms = new MemoryStream(bytes);
            return new Bitmap(ms);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Tạo ảnh Placeholder hiển thị trên PictureBox khi chưa áp thẻ hoặc không có dữ liệu ảnh
    /// </summary>
    public static Bitmap TaoAnhPlaceholder(int rong, int cao, string thongBao, Color? mauNen = null, Color? mauChu = null)
    {
        int w = Math.Max(200, rong);
        int h = Math.Max(120, cao);

        var bmp = new Bitmap(w, h);
        using var g = Graphics.FromImage(bmp);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var bg = mauNen ?? Color.FromArgb(15, 23, 42); // slate-900
        var fg = mauChu ?? Color.FromArgb(148, 163, 184); // slate-400

        using var brushBg = new SolidBrush(bg);
        g.FillRectangle(brushBg, 0, 0, w, h);

        // Vẽ đường viền đứt nét tinh tế
        using var penBorder = new Pen(Color.FromArgb(51, 65, 85), 2f);
        penBorder.DashStyle = DashStyle.Dash;
        g.DrawRectangle(penBorder, 10, 10, w - 20, h - 20);

        // Vẽ biểu tượng máy ảnh hoặc xe
        using var fontIcon = new Font("Segoe UI", Math.Max(18, h / 8), FontStyle.Bold);
        using var brushIcon = new SolidBrush(Color.FromArgb(100, 116, 139));
        var strFormat = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        // Vẽ thông báo
        using var fontText = new Font("Segoe UI", Math.Max(9.5f, Math.Min(12f, h / 20)), FontStyle.Bold);
        using var brushText = new SolidBrush(fg);

        var rectText = new RectangleF(15, 15, w - 30, h - 30);
        g.DrawString($"📷\n\n{thongBao}", fontText, brushText, rectText, strFormat);

        return bmp;
    }
}
