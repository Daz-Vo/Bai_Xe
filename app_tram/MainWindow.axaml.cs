using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using app_tram.Services;

namespace app_tram;

public partial class MainWindow : Window
{
    private readonly ApiService _apiService = new("http://localhost:5125");
    private readonly DispatcherTimer _dongHoTimer;
    private readonly DispatcherTimer _thongKeTimer;
    private readonly Random _random = new();

    private string _maTheVuaVao = "NFC-TAG-8888";
    private KetQuaTinhTienDto? _ketQuaTinhTienHienTai;

    public MainWindow()
    {
        InitializeComponent();

        // 1. Đồng hồ thời gian thực
        _dongHoTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _dongHoTimer.Tick += (s, e) =>
        {
            TxtDongHo.Text = DateTime.Now.ToString("HH:mm:ss - dd/MM/yyyy");
        };
        _dongHoTimer.Start();

        // 2. Timer cập nhật thống kê ca trực định kỳ
        _thongKeTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
        _thongKeTimer.Tick += async (s, e) => await CapNhatThongKe();
        _thongKeTimer.Start();

        // Cập nhật ngay lần đầu
        Dispatcher.UIThread.Post(async () => await CapNhatThongKe());
    }

    private async Task CapNhatThongKe()
    {
        try
        {
            var thongKe = await _apiService.LayThongKeCaTruc();
            if (thongKe != null)
            {
                TxtXeDangGui.Text = $"{thongKe.XeDangGui} xe";
                TxtXeVaoHomNay.Text = $"{thongKe.XeVaoHomNay} lượt";
                TxtXeRaHomNay.Text = $"{thongKe.XeRaHomNay} lượt";
                TxtDoanhThuHomNay.Text = $"{thongKe.DoanhThuHomNay:N0} đ";

                ElpServerStatus.Fill = new SolidColorBrush(Color.Parse("#10B981"));
                TxtServerStatus.Text = "Đã kết nối Server SQL (localhost:5125)";
            }
            else
            {
                ElpServerStatus.Fill = new SolidColorBrush(Color.Parse("#EF4444"));
                TxtServerStatus.Text = "Mất kết nối Server!";
            }
        }
        catch
        {
            ElpServerStatus.Fill = new SolidColorBrush(Color.Parse("#EF4444"));
            TxtServerStatus.Text = "Không thể kết nối API!";
        }
    }

    #region --- THAO TÁC LÀN VÀO (CHECK-IN) ---

    private void OnBtnChupAnhVaoClick(object? sender, RoutedEventArgs e)
    {
        // Giả lập xe mới đến, camera YOLO nhận diện biển số realtime
        string[] danhSachBienSo = { "59-F1 888.88", "51-K 123.45", "29-A 999.66", "60-B2 456.78", "43-C1 777.99", "68-D1 567.89" };
        var bienSoMoi = danhSachBienSo[_random.Next(danhSachBienSo.Length)];
        TxtCameraPlatePreview.Text = bienSoMoi;
        TxtBienSoVao.Text = bienSoMoi;
    }

    private void OnBtnQuetTheNgauNhienVaoClick(object? sender, RoutedEventArgs e)
    {
        var maThe = $"NFC-TAG-{_random.Next(1000, 9999)}";
        TxtMaTheNfcVao.Text = maThe;
    }

    private async void OnBtnChoXeVaoClick(object? sender, RoutedEventArgs e)
    {
        var bienSo = TxtBienSoVao.Text?.Trim().ToUpper();
        var maThe = TxtMaTheNfcVao.Text?.Trim();

        if (string.IsNullOrWhiteSpace(bienSo) || string.IsNullOrWhiteSpace(maThe))
        {
            HienThongBaoVao("Vui lòng đảm bảo camera đã quét biển số và thẻ NFC đã được áp vào đầu đọc!", false);
            return;
        }

        int loaiXeId = 1;
        if (RbOTo.IsChecked == true) loaiXeId = 2;
        else if (RbXeDap.IsChecked == true) loaiXeId = 3;

        try
        {
            BtnChoXeVao.IsEnabled = false;
            var ketQua = await _apiService.XuLyXeVao(new YeuCauXeVaoDto
            {
                MaTheNfc = maThe,
                BienSo = bienSo,
                LoaiXeId = loaiXeId
            });

            _maTheVuaVao = maThe;
            HienThongBaoVao($"✅ ĐÃ TẠO PHIẾU CHO XE [{bienSo}] • THẺ [{maThe}] • MỞ CỔNG!", true);

            // Mô phỏng mở Barie Vào
            MoBarieVao();

            // Sinh mã thẻ mới sẵn sàng cho xe kế tiếp
            TxtMaTheNfcVao.Text = $"NFC-TAG-{_random.Next(1000, 9999)}";

            await CapNhatThongKe();
        }
        catch (Exception ex)
        {
            HienThongBaoVao($"❌ Lỗi: {ex.Message}", false);
        }
        finally
        {
            BtnChoXeVao.IsEnabled = true;
        }
    }

    private void MoBarieVao()
    {
        TxtBarieVao.Text = "BARIE VÀO: ĐANG MỞ (CHO XE QUA)";
        TxtBarieVao.Foreground = new SolidColorBrush(Color.Parse("#10B981"));

        var timerDong = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        timerDong.Tick += (s, e) =>
        {
            TxtBarieVao.Text = "BARIE VÀO: ĐANG ĐÓNG";
            TxtBarieVao.Foreground = new SolidColorBrush(Color.Parse("#98C1D9"));
            timerDong.Stop();
        };
        timerDong.Start();
    }

    private void HienThongBaoVao(string thongBao, bool thanhCong)
    {
        BorderThongBaoVao.IsVisible = true;
        TxtThongBaoVao.Text = thongBao;
        BorderThongBaoVao.Background = new SolidColorBrush(Color.Parse(thanhCong ? "#064E3B" : "#7F1D1D"));
        TxtThongBaoVao.Foreground = new SolidColorBrush(Color.Parse(thanhCong ? "#34D399" : "#FCA5A5"));
    }

    #endregion

    #region --- THAO TÁC LÀN RA (CHECK-OUT) ---

    private async void OnBtnQuetThuTheRaClick(object? sender, RoutedEventArgs e)
    {
        TxtMaTheNfcRa.Text = _maTheVuaVao;
        await TinhTienXeRa(_maTheVuaVao);
    }

    private async void OnTxtMaTheNfcRaKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            var maThe = TxtMaTheNfcRa.Text?.Trim();
            if (!string.IsNullOrWhiteSpace(maThe))
            {
                await TinhTienXeRa(maThe);
            }
        }
    }

    private async void OnBtnGiaLapSaiBienSoClick(object? sender, RoutedEventArgs e)
    {
        // Giả lập camera quét thấy một xe khác (biển số lạ) đang đứng ở cổng ra
        TxtBienSoRaDoiSoat.Text = "29-X9 999.99";
        DanhGiaTrangThaiKhop();
    }

    private async Task TinhTienXeRa(string maThe)
    {
        try
        {
            var ketQua = await _apiService.TinhTienXeRa(new YeuCauXeRaDto
            {
                MaTheNfc = maThe,
                BienSoQuetRa = TxtBienSoRaDoiSoat.Text?.Trim()
            });

            _ketQuaTinhTienHienTai = ketQua;

            if (ketQua != null)
            {
                TxtBienSoDoiSoat.Text = ketQua.BienSo;
                TxtGioVaoDoiSoat.Text = $"Vào: {ketQua.ThoiGianVao.ToLocalTime():HH:mm:ss dd/MM}";

                // Mặc định camera ra quét đúng xe vừa vào
                if (string.IsNullOrWhiteSpace(TxtBienSoRaDoiSoat.Text))
                {
                    TxtBienSoRaDoiSoat.Text = ketQua.BienSo;
                }
                TxtGioRaDoiSoat.Text = $"Ra: {ketQua.ThoiGianRa.ToLocalTime():HH:mm:ss dd/MM}";

                TxtChiTietThoiGian.Text = $"Loại: {ketQua.TenLoaiXe} • Thời gian gửi: {ketQua.TongSoGio} giờ";
                TxtSoTienThu.Text = $"{ketQua.SoTien:N0} đ";

                // Thực hiện đối soát biển số: BÁO XANH hoặc BÁO ĐỎ
                DanhGiaTrangThaiKhop();
            }
        }
        catch (Exception ex)
        {
            HienThongBaoRa($"❌ {ex.Message}", false);
        }
    }

    private void DanhGiaTrangThaiKhop()
    {
        if (_ketQuaTinhTienHienTai == null) return;

        var bienSoGoc = _ketQuaTinhTienHienTai.BienSo.Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");
        var bienSoRa = (TxtBienSoRaDoiSoat.Text ?? "").Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");

        bool khop = !string.IsNullOrEmpty(bienSoRa) && (bienSoGoc == bienSoRa);

        if (khop)
        {
            // BÁO XANH: Trùng khớp tuyệt đối -> Cho phép mở Barie
            BorderTrangThaiKhop.Background = new SolidColorBrush(Color.Parse("#064E3B"));
            BorderTrangThaiKhop.BorderBrush = new SolidColorBrush(Color.Parse("#10B981"));
            TxtTrangThaiKhop.Text = "🟢 TRÙNG KHỚP TUYỆT ĐỐI • CHO PHÉP MỞ CỔNG CHO XE RA";
            TxtTrangThaiKhop.Foreground = new SolidColorBrush(Color.Parse("#34D399"));
            BtnChoXeRa.IsEnabled = true;
            BtnChoXeRa.Background = new SolidColorBrush(Color.Parse("#D97706"));
        }
        else
        {
            // BÁO ĐỎ: Biển số xe không trùng khớp -> Cảnh báo và vô hiệu hóa mở barie
            BorderTrangThaiKhop.Background = new SolidColorBrush(Color.Parse("#7F1D1D"));
            BorderTrangThaiKhop.BorderBrush = new SolidColorBrush(Color.Parse("#EF4444"));
            TxtTrangThaiKhop.Text = "🔴 CẢNH BÁO NGUY HIỂM: BIỂN SỐ CAMERA RA KHÁC PHIẾU!";
            TxtTrangThaiKhop.Foreground = new SolidColorBrush(Color.Parse("#FCA5A5"));
            BtnChoXeRa.IsEnabled = false; // Chặn không cho mở barie
            BtnChoXeRa.Background = new SolidColorBrush(Color.Parse("#475569"));
        }
    }

    private async void OnBtnChoXeRaClick(object? sender, RoutedEventArgs e)
    {
        var maThe = TxtMaTheNfcRa.Text?.Trim();
        if (string.IsNullOrWhiteSpace(maThe))
        {
            HienThongBaoRa("Vui lòng áp thẻ NFC xe ra!", false);
            return;
        }

        try
        {
            BtnChoXeRa.IsEnabled = false;

            var ketQua = await _apiService.XuLyXeRa(new YeuCauXeRaDto
            {
                MaTheNfc = maThe,
                BienSoQuetRa = TxtBienSoRaDoiSoat.Text?.Trim().ToUpper()
            });

            HienThongBaoRa($"✅ Đã thu: {ketQua?.SoTien:N0} đ • Xe ra thành công • Mở Barie!", true);

            // Mở barie ra
            MoBarieRa();

            // Reset form làn ra
            TxtMaTheNfcRa.Text = "";
            TxtBienSoDoiSoat.Text = "---";
            TxtBienSoRaDoiSoat.Text = "";
            TxtGioVaoDoiSoat.Text = "Vào: ---";
            TxtGioRaDoiSoat.Text = "Ra: ---";
            TxtSoTienThu.Text = "0 đ";
            _ketQuaTinhTienHienTai = null;

            TxtTrangThaiKhop.Text = "Đang chờ áp thẻ NFC để đối soát...";
            BorderTrangThaiKhop.Background = new SolidColorBrush(Color.Parse("#1E293B"));
            BorderTrangThaiKhop.BorderBrush = new SolidColorBrush(Color.Parse("#334155"));
            TxtTrangThaiKhop.Foreground = new SolidColorBrush(Color.Parse("#94A3B8"));

            await CapNhatThongKe();
        }
        catch (Exception ex)
        {
            HienThongBaoRa($"❌ Lỗi: {ex.Message}", false);
        }
        finally
        {
            BtnChoXeRa.IsEnabled = true;
        }
    }

    private void MoBarieRa()
    {
        TxtBarieRa.Text = "BARIE RA: ĐANG MỞ (XE QUA)";
        TxtBarieRa.Foreground = new SolidColorBrush(Color.Parse("#10B981"));

        var timerDong = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
        timerDong.Tick += (s, e) =>
        {
            TxtBarieRa.Text = "BARIE RA: ĐANG ĐÓNG";
            TxtBarieRa.Foreground = new SolidColorBrush(Color.Parse("#FDE68A"));
            timerDong.Stop();
        };
        timerDong.Start();
    }

    private void HienThongBaoRa(string thongBao, bool thanhCong)
    {
        BorderThongBaoRa.IsVisible = true;
        TxtThongBaoRa.Text = thongBao;
        BorderThongBaoRa.Background = new SolidColorBrush(Color.Parse(thanhCong ? "#064E3B" : "#7F1D1D"));
        TxtThongBaoRa.Foreground = new SolidColorBrush(Color.Parse(thanhCong ? "#34D399" : "#FCA5A5"));
    }

    #endregion
}