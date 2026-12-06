using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using app_tram.AI;
using app_tram.Hardware;
using app_tram.Hardware.Camera;
using app_tram.Models;
using app_tram.Services;
using WebAdmin.DTOs;
using WebAdmin.Entities;

namespace app_tram;

public partial class FormTramKiemSoat : Form
{
    private readonly TramKiemSoatDbService _dbService = new();
    private readonly RtspCameraService _camService = new();
    private readonly UsbNfcReaderService _nfcService = new();
    private readonly Random _random = new();
    private readonly ToolTip _toolTip = new();

    private LiveTracker? _liveTracker;
    private LicensePlateScanner? _plateScanner;

    private Bitmap? _latestCleanFrame;
    private readonly object _frameLock = new();

    private bool _isCapNhatDangChay = false;

    private string _cheDoLan = "Vao";
    private string _maTheVuaVao = "NFC-TAG-8888";
    private KetQuaTinhTienDto? _ketQuaTinhTienHienTai;
    private CauHinhCamera _cauHinh = CauHinhCamera.TaiCauHinh();

    /// <summary>
    /// Nhân viên đang đăng nhập trực ca tại trạm.
    /// </summary>
    public NguoiDung? NhanVienHienTai { get; }

    /// <summary>
    /// Cờ báo cho Program biết nhân viên muốn đăng xuất để mở lại Form Đăng nhập.
    /// </summary>
    public bool YeuCauDangXuat { get; private set; } = false;

    public FormTramKiemSoat() : this(null, null)
    {
    }

    public FormTramKiemSoat(NguoiDung? nhanVien, string? cheDoLanOverride = null)
    {
        NhanVienHienTai = nhanVien;
        InitializeComponent();
        KhoiTaoSuKienLanVao();
        KhoiTaoSuKienLanRa();
        KhoiTaoNfcTimer();
        _nfcService.OnTheQuet += XuLyDuLieuTheQuetTuUsb;

        // Hiển thị thông tin nhân viên trực ca
        if (NhanVienHienTai != null)
        {
            lblThongTinNhanVien.Text = $"👤 {NhanVienHienTai.HoTen} ({NhanVienHienTai.TenDangNhap}) | {NhanVienHienTai.VaiTro}";
        }
        else
        {
            lblThongTinNhanVien.Text = "👤 Nhân viên: Quản trị viên trạm";
        }

        // Đọc cấu hình chế độ làn (ưu tiên tham số dòng lệnh nếu có)
        var cauHinh = CauHinhCamera.TaiCauHinh();
        if (!string.IsNullOrEmpty(cheDoLanOverride))
        {
            _cheDoLan = cheDoLanOverride;
        }
        else
        {
            _cheDoLan = string.IsNullOrEmpty(cauHinh.CheDoLan) ? "Vao" : cauHinh.CheDoLan;
        }

        // Áp dụng loại phương tiện mặc định được thiết lập trong cài đặt
        ApDungLoaiXeMacDinh(cauHinh.LoaiXeMacDinhId);
        CapNhatPhimTatGiaoDien();

        // Khởi động đồng hồ thời gian thực
        dongHoTimer.Start();

        // Khởi động timer cập nhật thống kê bãi xe định kỳ (mỗi 5 giây)
        thongKeTimer.Start();

        var tipCaiDat = new ToolTip();
        tipCaiDat.SetToolTip(btnCaiDatCamera, "Cài đặt hệ thống (Camera, Đầu đọc thẻ NFC, Chế độ làn)");

        // Khi hiển thị form
        this.Shown += async (s, e) =>
        {
            ChuyenCheDoLan(_cheDoLan, capNhatFileCauHinh: false);
            CanChinhViTriTieuDe();
            CapNhatBoCucPhai();
            KhoiTaoAiVaCamera();
            KhoiDongDauDocNfc();
            await Task.Run(async () => await _dbService.KiemTraKetNoi());
            await CapNhatThongKe();
        };

        // Cập nhật bố cục responsive khi thay đổi kích thước cửa sổ
        pnlTieuDe.Resize += (s, e) => CanChinhViTriTieuDe();
        pnlRightContainer.Resize += (s, e) => CapNhatBoCucPhai();
        pnlThaoTacVao.Resize += (s, e) => CapNhatBoCucThaoTacVao();
        pnlThaoTacRa.Resize += (s, e) => CapNhatBoCucThaoTacRa();
        pnlLoaiXe.Resize += (s, e) => CanChinhLoaiXe();
        pnlKhungDoiSoat.Resize += (s, e) => CanChinhKhungDoiSoat();
        pnlKhungBienSoVao.Resize += (s, e) => CanChinhKhungBienSoVao();
        btnXeKhongBienSoVao.Click += (s, e) => TaoPhieuXeKhongBienSoVao();
        pnlKhungTienPhi.Resize += (s, e) => CanChinhKhungTienPhi();
        this.Resize += (s, e) => { CanChinhViTriTieuDe(); CapNhatBoCucPhai(); };

        // Khi đóng form: giải phóng camera và tài nguyên bộ nhớ
        this.FormClosing += (s, e) =>
        {
            _nfcTimer?.Stop();
            _nfcTimer?.Dispose();
            _nfcService.DungDoc();
            _nfcService.Dispose();
            _camService.Stop();
            _camService.Dispose();

            lock (_frameLock)
            {
                _latestCleanFrame?.Dispose();
                _latestCleanFrame = null;
            }
        };
    }

    #region --- KHỞI TẠO AI VÀ CAMERA ĐƠN LÀN ---

    private void KhoiTaoAiVaCamera()
    {
        try
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string onnxPath = Path.Combine(baseDir, "best.onnx");
            string tessdataPath = Path.Combine(baseDir, "tessdata");

            if (File.Exists(onnxPath) && Directory.Exists(tessdataPath))
            {
                _liveTracker = new LiveTracker(onnxPath, throttleMs: 200);
                _plateScanner = new LicensePlateScanner(onnxPath, tessdataPath);
            }

            _camService.FrameReady += OnCameraFrameReady;

            // Khởi động camera theo chế độ làn hiện tại
            KhoiDongCamera();
        }
        catch (Exception ex)
        {
            lblLiveBadge.Text = $"⚠️ Lỗi khởi tạo AI: {ex.Message}";
        }
    }

    public void KhoiDongCamera()
    {
        var cauHinh = CauHinhCamera.TaiCauHinh();

        try
        {
            _camService.Stop();

            bool dungRtsp = (_cheDoLan == "Vao") ? cauHinh.DungRtspVao : cauHinh.DungRtspRa;
            string rtspUrl = (_cheDoLan == "Vao") ? cauHinh.CameraVaoUrl : cauHinh.CameraRaUrl;
            int camIndex = (_cheDoLan == "Vao") ? cauHinh.CameraVaoIndex : cauHinh.CameraRaIndex;
            string tenLan = (_cheDoLan == "Vao") ? "LÀN VÀO" : "LÀN RA";

            if (dungRtsp && !string.IsNullOrWhiteSpace(rtspUrl))
            {
                _camService.Start(rtspUrl, 0);
                lblLiveBadge.Text = $"🔴 LIVE • RTSP {tenLan} (YOLOv8)";
                lblLiveBadge.ForeColor = (_cheDoLan == "Vao") ? Color.FromArgb(52, 211, 153) : Color.FromArgb(251, 191, 36);
            }
            else
            {
                var thietBi = _camService.GetDeviceNames();
                if (camIndex >= thietBi.Length && thietBi.Length > 0) camIndex = 0;

                if (thietBi.Length > 0 && camIndex >= 0 && camIndex < thietBi.Length)
                {
                    _camService.Start("", camIndex);
                    lblLiveBadge.Text = $"🔴 LIVE • {thietBi[camIndex]} ({tenLan})";
                    lblLiveBadge.ForeColor = (_cheDoLan == "Vao") ? Color.FromArgb(52, 211, 153) : Color.FromArgb(251, 191, 36);
                }
                else
                {
                    TatCamera();
                    lblLiveBadge.Text = $"⏹ KHÔNG TÌM THẤY WEBCAM {tenLan}";
                }
            }
        }
        catch
        {
            TatCamera();
        }
    }

    private void TatCamera()
    {
        _camService.Stop();

        lock (_frameLock)
        {
            _latestCleanFrame?.Dispose();
            _latestCleanFrame = null;
        }

        lblLiveBadge.Text = "⏹ CHƯA KẾT NỐI CAMERA";
        lblLiveBadge.ForeColor = Color.FromArgb(148, 163, 184);

        var oldImg = picCamera.Image;
        picCamera.Image = TaoAnhCameraTat(picCamera.Width, picCamera.Height, $"CAMERA {(_cheDoLan == "Vao" ? "LÀN VÀO" : "LÀN RA")} CHƯA HOẠT ĐỘNG");
        oldImg?.Dispose();
    }

    private Bitmap TaoAnhCameraTat(int width, int height, string thongDiep)
    {
        int w = width > 50 ? width : 500;
        int h = height > 50 ? height : 375;
        var bmp = new Bitmap(w, h);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.FromArgb(15, 23, 42));

        using var brushIcon = new SolidBrush(Color.FromArgb(71, 85, 105));
        using var brushText = new SolidBrush(Color.FromArgb(148, 163, 184));
        using var fontIcon = new Font("Segoe UI", 32F, FontStyle.Regular);
        using var fontText = new Font("Segoe UI", 12F, FontStyle.Bold);

        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString("📷", fontIcon, brushIcon, new RectangleF(0, h / 2 - 45, w, 44), sf);
        g.DrawString(thongDiep, fontText, brushText, new RectangleF(0, h / 2 + 10, w, 32), sf);

        return bmp;
    }

    /// <summary>
    /// Áp dụng loại phương tiện mặc định được thiết lập trong Cài đặt lên giao diện Làn Vào
    /// </summary>
    public void ApDungLoaiXeMacDinh(int loaiXeId)
    {
        switch (loaiXeId)
        {
            case 2:
                radOTo.Checked = true;
                break;
            case 3:
                radXeDap.Checked = true;
                break;
            default:
                radXeMay.Checked = true;
                break;
        }
    }

    private void btnCaiDatCamera_Click(object? sender, EventArgs e)
    {
        // Tạm dừng camera và đầu đọc thẻ NFC để giải phóng thiết bị cho Form Cài Đặt
        _camService.Stop();
        _nfcService.DungDoc();

        using var formCaiDat = new FormCaiDat(_cheDoLan);
        if (formCaiDat.ShowDialog(this) == DialogResult.OK)
        {
            _cauHinh = CauHinhCamera.TaiCauHinh();
            if (_cauHinh.CheDoLan != _cheDoLan)
            {
                ChuyenCheDoLan(_cauHinh.CheDoLan, capNhatFileCauHinh: false);
            }
            ApDungLoaiXeMacDinh(_cauHinh.LoaiXeMacDinhId);
            CapNhatPhimTatGiaoDien();
        }

        // Khởi động lại theo cấu hình mới nhất
        KhoiDongDauDocNfc();
        KhoiDongCamera();
    }



    #endregion

    #region --- XỬ LÝ FRAME CAMERA & NHẬN DIỆN BIỂN SỐ AI ---

    private void OnCameraFrameReady(Bitmap rawFrame)
    {
        if (this.IsDisposed)
        {
            rawFrame.Dispose();
            return;
        }

        lock (_frameLock)
        {
            _latestCleanFrame?.Dispose();
            _latestCleanFrame = (Bitmap)rawFrame.Clone();
        }

        Bitmap displayFrame = (Bitmap)rawFrame.Clone();
        rawFrame.Dispose();

        if (_liveTracker != null)
        {
            _liveTracker.ProcessFrame(displayFrame);
            var rect = _liveTracker.LastDetectedRect;

            if (rect != Rectangle.Empty)
            {
                FrameDrawer.DrawBoundingBoxWithLabel(displayFrame, rect, "BIEN SO XE");
            }
        }

        this.BeginInvoke(() =>
        {
            var oldImg = picCamera.Image;
            picCamera.Image = displayFrame;
            oldImg?.Dispose();
        });
    }



    #endregion

    #region --- QUẢN LÝ ĐẦU ĐỌC THẺ NFC QUA CỔNG USB COM ---

    private void KhoiDongDauDocNfc()
    {
        _nfcService.DungDoc();
        var cauHinh = CauHinhCamera.TaiCauHinh();
        if (!string.IsNullOrWhiteSpace(cauHinh.CongUsbNfc))
        {
            _nfcService.BatDauDoc(cauHinh.CongUsbNfc);
        }
    }

    private async void XuLyDuLieuTheQuetTuUsb(string maThe)
    {
        _thoiDiemQuetTheXong = DateTime.Now;

        if (this.IsDisposed || string.IsNullOrWhiteSpace(maThe)) return;

        if (this.InvokeRequired)
        {
            this.BeginInvoke(new Action(() => XuLyDuLieuTheQuetTuUsb(maThe)));
            return;
        }

        if (_cheDoLan == "Vao")
        {
            // Kiểm tra nghiêm ngặt: Chỉ ghi mã thẻ khi ô biển số đã có dữ liệu!
            if (string.IsNullOrWhiteSpace(txtBienSoVao.Text))
            {
                txtMaTheNfcVao.Text = string.Empty;
                HienThongBaoVao($"⚠️ Chưa có biển số xe! Vui lòng ấn [Phím {_cauHinh.PhimChupAnhVao}] hoặc bấm [📸 Chụp] để nhận diện biển số trước khi áp thẻ.", false);
                HienThongBaoHeThong($"⚠️ CHƯA CÓ BIỂN SỐ XE! Vui lòng chụp/nhận diện biển số (Phím {_cauHinh.PhimChupAnhVao}) trước khi áp thẻ.", LoaiThongBao.CanhBao);
                try { System.Media.SystemSounds.Exclamation.Play(); } catch { }
                return;
            }

            // Đã có biển số xe -> Ghi mã thẻ vào ô và tiến hành lưu phiếu vào CSDL
            txtMaTheNfcVao.Text = maThe;
            HienThongBaoHeThong($"🔔 ĐÃ NHẬN THẺ NFC TỪ ĐẦU ĐỌC USB: [{maThe}]", LoaiThongBao.ThanhCong);
            try { System.Media.SystemSounds.Beep.Play(); } catch { }

            await LuuPhieuVaoCsdlAsync();
        }
        else
        {
            HienThongBaoHeThong($"🔔 ĐÃ NHẬN THẺ NFC TỪ ĐẦU ĐỌC USB: [{maThe}]", LoaiThongBao.ThanhCong);
            try { System.Media.SystemSounds.Beep.Play(); } catch { }

            txtMaTheNfcRa.Text = maThe;
            HienThongBaoHeThong($"🔔 ĐÃ QUẸT THẺ RA: [{maThe}] - Đang tìm kiếm thông tin phiếu...", LoaiThongBao.ThanhCong);
            await TinhTienXeRa(maThe);
        }
    }



    #endregion

    #region --- DẢI THÔNG BÁO HỆ THỐNG TRÊN CÙNG ---

    public enum LoaiThongBao
    {
        BinhThuong,
        ThanhCong,
        CanhBao,
        Loi
    }

    /// <summary>
    /// Hiển thị thông báo trên dải thanh thông báo chuyên dụng phía trên cùng của ứng dụng.
    /// </summary>
    public void HienThongBaoHeThong(string thongBao, LoaiThongBao loai = LoaiThongBao.BinhThuong)
    {
        if (this.IsDisposed) return;

        if (this.InvokeRequired)
        {
            this.BeginInvoke(new Action(() => HienThongBaoHeThong(thongBao, loai)));
            return;
        }

        lblThongBaoHeThong.Text = thongBao;

        switch (loai)
        {
            case LoaiThongBao.ThanhCong:
                lblThongBaoHeThong.BackColor = Color.FromArgb(6, 78, 59);
                lblThongBaoHeThong.ForeColor = Color.FromArgb(167, 243, 208);
                break;
            case LoaiThongBao.CanhBao:
                lblThongBaoHeThong.BackColor = Color.FromArgb(120, 53, 15);
                lblThongBaoHeThong.ForeColor = Color.FromArgb(254, 240, 138);
                break;
            case LoaiThongBao.Loi:
                lblThongBaoHeThong.BackColor = Color.FromArgb(127, 29, 29);
                lblThongBaoHeThong.ForeColor = Color.FromArgb(254, 202, 202);
                break;
            default:
                lblThongBaoHeThong.BackColor = Color.FromArgb(30, 41, 59);
                lblThongBaoHeThong.ForeColor = Color.FromArgb(203, 213, 225);
                break;
        }
    }



    #endregion

    #region --- CHUYỂN ĐỔI CHẾ ĐỘ LÀN (LÀN VÀO / LÀN RA) ---

    private void ChuyenCheDoLan(string cheDoMoi, bool capNhatFileCauHinh = false)
    {
        _cheDoLan = cheDoMoi;

        if (capNhatFileCauHinh)
        {
            var cauHinh = CauHinhCamera.TaiCauHinh();
            cauHinh.CheDoLan = _cheDoLan;
            cauHinh.LuuCauHinh();
        }

        if (_cheDoLan == "Vao")
        {
            lblBadgeCheDoLan.Text = "🟢 LÀN VÀO (CHECK-IN)";
            lblBadgeCheDoLan.BackColor = Color.FromArgb(6, 78, 59);
            lblBadgeCheDoLan.ForeColor = Color.FromArgb(52, 211, 153);

            CapNhatBoCucCameraSplit();

            pnlThaoTacVao.Visible = true;
            pnlThaoTacVao.BringToFront();
            pnlThaoTacRa.Visible = false;
            CapNhatBoCucThaoTacVao();

            HienThongBaoHeThong("🟢 LÀN VÀO (CHECK - IN): Sẵn sàng kiểm soát xe vào • Camera AI tự động quét biển số", LoaiThongBao.BinhThuong);

            _ = TaiLichSuVao(lamMoi: true);
        }
        else
        {
            lblBadgeCheDoLan.Text = "🟡 LÀN RA (CHECK-OUT)";
            lblBadgeCheDoLan.BackColor = Color.FromArgb(120, 53, 15);
            lblBadgeCheDoLan.ForeColor = Color.FromArgb(253, 230, 138);

            _ketQuaTinhTienHienTai = null;
            btnChoXeRa.Enabled = false;
            btnChoXeRa.BackColor = Color.FromArgb(51, 65, 85);
            btnChoXeRa.ForeColor = Color.FromArgb(148, 163, 184);
            btnChoXeRa.Cursor = Cursors.No;

            CapNhatBoCucCameraSplit();

            pnlThaoTacRa.Visible = true;
            pnlThaoTacRa.BringToFront();
            pnlThaoTacVao.Visible = false;
            CapNhatBoCucThaoTacRa();

            HienThongBaoHeThong("🟡 LÀN RA (CHECK - OUT): Sẵn sàng kiểm soát xe ra • Quẹt thẻ NFC để đối soát biển số", LoaiThongBao.BinhThuong);

            _ = TaiLichSuRa(lamMoi: true);
        }

        CanChinhViTriTieuDe();
        CapNhatPhimTatGiaoDien();
    }

    /// <summary>
    /// Cập nhật bố cục camera:
    /// - Làn Vào: 1 camera duy nhất chiếm trọn 100% khung hình phía trên.
    /// - Làn Ra: 2 camera XẾP TRÊN - DƯỚI (Nửa trên: Camera Ra trực tiếp, Nửa dưới: Ảnh xe lúc vào đối soát)
    /// </summary>
    private void CapNhatBoCucCameraSplit()
    {
        tblCameraSplit.SuspendLayout();
        try
        {
            tblCameraSplit.Controls.Clear();
            tblCameraSplit.RowStyles.Clear();
            tblCameraSplit.ColumnStyles.Clear();

            tblCameraSplit.ColumnCount = 1;
            tblCameraSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            if (_cheDoLan == "Vao")
            {
                // Ở Làn Vào: 1 camera live duy nhất chiếm 100% khung hình
                tblCameraSplit.RowCount = 1;
                tblCameraSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                pnlAnhVaoWrapper.Visible = false;
                pnlCamLiveWrapper.Visible = true;
                tblCameraSplit.Controls.Add(pnlCamLiveWrapper, 0, 0);

                pnlKhungBienSoVao.Visible = true;
                pnlKhungDoiSoat.Visible = false;

                lblLiveBadge.Text = "● LIVE • Camera Làn Vào";
                lblLiveBadge.ForeColor = Color.FromArgb(52, 211, 153);
                CanChinhKhungBienSoVao();
            }
            else
            {
                // Ở Làn Ra: Xếp TRÊN - DƯỚI (Hàng 0 trên: Camera Ra trực tiếp, Hàng 1 dưới: Ảnh xe lúc vào)
                tblCameraSplit.RowCount = 2;
                tblCameraSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
                tblCameraSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

                pnlCamLiveWrapper.Visible = true;
                pnlAnhVaoWrapper.Visible = true;

                // Hàng trên (0): Camera live làn ra
                tblCameraSplit.Controls.Add(pnlCamLiveWrapper, 0, 0);
                // Hàng dưới (1): Ảnh xe lúc vào đối soát
                tblCameraSplit.Controls.Add(pnlAnhVaoWrapper, 0, 1);

                pnlKhungBienSoVao.Visible = false;
                pnlKhungDoiSoat.Visible = true;

                lblLiveBadge.Text = "● LIVE • Camera Làn Ra";
                lblLiveBadge.ForeColor = Color.FromArgb(251, 191, 36);
                DatAnhVaoMacDinhCho();
                CanChinhKhungDoiSoat();
            }

            tblCameraSplit.BringToFront();
        }
        catch { }
        finally
        {
            tblCameraSplit.ResumeLayout();
        }
    }

    /// <summary>
    /// Tự động căn chỉnh vị trí Badge chế độ làn để không bao giờ đè lên tiêu đề hệ thống
    /// bất kể tỉ lệ phóng to DPI của Windows hay độ phân giải màn hình.
    /// </summary>
    private void CanChinhViTriTieuDe()
    {
        if (lblTieuDe == null || lblBadgeCheDoLan == null) return;
        lblBadgeCheDoLan.Left = Math.Max(410, lblTieuDe.Right + 16);
    }

    #region --- TỰ ĐỘNG TỐI ƯU BỐ CỤC KHI PHÓNG TO / THU NHỎ (RESPONSIVE) ---

    private void CanChinhLoaiXe()
    {
        if (pnlLoaiXe.ClientSize.Width <= 0) return;
        int step = Math.Max(120, (pnlLoaiXe.ClientSize.Width - 40) / 3);
        radXeMay.Location = new Point(20, 20);
        radOTo.Location = new Point(20 + step, 20);
        radXeDap.Location = new Point(20 + step * 2, 20);
    }

    private void CanChinhKhungDoiSoat()
    {
        if (pnlKhungDoiSoat.ClientSize.Width <= 0) return;
        int dsW = pnlKhungDoiSoat.ClientSize.Width;
        int colW = Math.Max(140, (dsW - 24 - 16) / 2);

        lblTieuDeBienSoGoc.Location = new Point(12, 8);
        lblBienSoDoiSoat.Location = new Point(12, 30);
        lblBienSoDoiSoat.Size = new Size(colW, 44);
        lblGioVaoDoiSoat.Location = new Point(12, 78);

        int col2X = 12 + colW + 16;
        lblTieuDeCameraRa.Location = new Point(col2X, 8);
        txtBienSoRaDoiSoat.Location = new Point(col2X, 30);
        txtBienSoRaDoiSoat.Size = new Size(colW, 43);
        lblGioRaDoiSoat.Location = new Point(col2X, 78);

        btnGiaLapSaiBienSo.Location = new Point(dsW - 12 - btnGiaLapSaiBienSo.Width, 6);

        lblTrangThaiKhop.Location = new Point(12, 102);
        lblTrangThaiKhop.Size = new Size(dsW - 24, 36);
    }

    private void CanChinhKhungBienSoVao()
    {
        if (pnlKhungBienSoVao.ClientSize.Width <= 0) return;
        int w = pnlKhungBienSoVao.ClientSize.Width;
        lblNhanBienSoVao.Location = new Point(12, 6);

        int btnWidth = 155;
        btnXeKhongBienSoVao.Size = new Size(btnWidth, 44);
        btnXeKhongBienSoVao.Location = new Point(w - 12 - btnWidth, 28);

        btnChupBienSoVao.Size = new Size(btnWidth, 44);
        btnChupBienSoVao.Location = new Point(btnXeKhongBienSoVao.Left - 10 - btnWidth, 28);

        txtBienSoVao.Location = new Point(12, 28);
        txtBienSoVao.Size = new Size(Math.Max(100, btnChupBienSoVao.Left - 10 - 12), 43);
    }

    private void CanChinhKhungTienPhi()
    {
        if (pnlKhungTienPhi.ClientSize.Width <= 0) return;
        int w = pnlKhungTienPhi.ClientSize.Width;
        lblNhanTienThu.Location = new Point(12, 15);
        lblSoTienThu.Location = new Point(w - lblSoTienThu.Width - 12, 10);
        lblChiTietThoiGian.Location = new Point(12, 42);
        lblChiTietThoiGian.Width = Math.Max(180, lblSoTienThu.Left - 20);
    }

    private void CapNhatBoCucThaoTacVao()
    {
        if (pnlThaoTacVao.ClientSize.Width <= 0) return;
        pnlThaoTacVao.SuspendLayout();
        try
        {
            int w = pnlThaoTacVao.ClientSize.Width - 28;
            pnlLoaiXe.Width = w;
            CanChinhLoaiXe();

            txtMaTheNfcVao.Width = w;
            lblThongBaoVao.Width = w;
            dgvLichSuVao.Width = w;

            int hGrid = pnlThaoTacVao.ClientSize.Height - dgvLichSuVao.Top - 14;
            if (hGrid > 60) dgvLichSuVao.Height = hGrid;

            CanChinhKhungBienSoVao();
        }
        catch { }
        finally { pnlThaoTacVao.ResumeLayout(); }
    }

    private void CapNhatBoCucThaoTacRa()
    {
        if (pnlThaoTacRa.ClientSize.Width <= 0) return;
        pnlThaoTacRa.SuspendLayout();
        try
        {
            int w = pnlThaoTacRa.ClientSize.Width - 28;
            txtMaTheNfcRa.Width = w;

            pnlKhungTienPhi.Width = w;
            CanChinhKhungTienPhi();

            pnlPhuongThucThanhToan.Width = w;
            int availW = Math.Max(200, w - 120);
            int optW = (availW - 10) / 2;
            btnTienMat.Location = new Point(108, 6);
            btnTienMat.Size = new Size(optW, 32);
            btnChuyenKhoan.Location = new Point(108 + optW + 10, 6);
            btnChuyenKhoan.Size = new Size(optW, 32);

            btnChoXeRa.Width = w;
            lblThongBaoRa.Width = w;
            dgvLichSuRa.Width = w;

            int hGridRa = pnlThaoTacRa.ClientSize.Height - dgvLichSuRa.Top - 14;
            if (hGridRa > 60) dgvLichSuRa.Height = hGridRa;

            CanChinhKhungDoiSoat();
        }
        catch { }
        finally { pnlThaoTacRa.ResumeLayout(); }
    }

    private void CapNhatBoCucPhai()
    {
        if (_cheDoLan == "Vao")
            CapNhatBoCucThaoTacVao();
        else
            CapNhatBoCucThaoTacRa();
    }

    #endregion

    private void btnDangXuat_Click(object? sender, EventArgs e)
    {
        string tenNv = NhanVienHienTai?.HoTen ?? NhanVienHienTai?.TenDangNhap ?? "hiện tại";
        var dr = MessageBox.Show(
            $"Bạn có chắc chắn muốn kết thúc ca trực và đăng xuất nhân viên [{tenNv}] không?",
            "Xác nhận đăng xuất",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (dr == DialogResult.Yes)
        {
            YeuCauDangXuat = true;
            this.Close();
        }
    }



    #endregion

    #region --- THỐNG KÊ & ĐỒNG HỒ ---

    private void dongHoTimer_Tick(object? sender, EventArgs e)
    {
        lblDongHo.Text = DateTime.Now.ToString("HH:mm:ss - dd/MM/yyyy");
    }

    private async void thongKeTimer_Tick(object? sender, EventArgs e)
    {
        await CapNhatThongKe();
    }

    private async Task CapNhatThongKe()
    {
        if (_isCapNhatDangChay) return;
        _isCapNhatDangChay = true;

        try
        {
            var (thanhCong, thongBao) = await _dbService.KiemTraKetNoi();
            if (this.IsDisposed) return;

            if (!thanhCong)
            {
                HienThongBaoHeThong($"❌ {thongBao}", LoaiThongBao.Loi);
            }
        }
        catch (Exception ex)
        {
            if (this.IsDisposed) return;
            HienThongBaoHeThong($"❌ Lỗi kết nối CSDL: {ex.Message}", LoaiThongBao.Loi);
        }
        finally
        {
            _isCapNhatDangChay = false;
        }
    }

    #endregion

    #region --- XỬ LÝ PHÍM TẮT & ĐẦU ĐỌC THẺ NFC USB (PROCESS CMD KEY) ---

    private readonly System.Text.StringBuilder _nfcBuffer = new();
    private DateTime _lastNfcKeyTime = DateTime.MinValue;
    private DateTime _thoiDiemQuetTheXong = DateTime.MinValue;
    private System.Windows.Forms.Timer? _nfcTimer;

    private void KhoiTaoNfcTimer()
    {
        _nfcTimer = new System.Windows.Forms.Timer { Interval = 150 };
        _nfcTimer.Tick += (s, e) =>
        {
            _nfcTimer.Stop();
            string maThe = string.Empty;
            lock (_nfcBuffer)
            {
                if (_nfcBuffer.Length >= 4)
                {
                    maThe = _nfcBuffer.ToString().Trim();
                }
                _nfcBuffer.Clear();
                _lastNfcKeyTime = DateTime.MinValue;
            }

            if (!string.IsNullOrEmpty(maThe))
            {
                _thoiDiemQuetTheXong = DateTime.Now;
                XuLyDuLieuTheQuetTuUsb(maThe);
            }
        };
    }

    /// <summary>
    /// Chuyển đổi toàn diện các phím số kể cả bàn phím số (NumPad) khi NumLock BẬT hoặc TẮT.
    /// </summary>
    private static char LayKyTuSoTuKeyCode(Keys keyCode)
    {
        // 1. Phím số hàng trên (D0 - D9): Virtual keys 0x30 - 0x39
        if (keyCode >= Keys.D0 && keyCode <= Keys.D9)
            return (char)('0' + (keyCode - Keys.D0));

        // 2. Phím số NumPad khi NumLock BẬT: Virtual keys 0x60 - 0x69
        if (keyCode >= Keys.NumPad0 && keyCode <= Keys.NumPad9)
            return (char)('0' + (keyCode - Keys.NumPad0));

        // 3. Phím số NumPad khi NumLock TẮT (Insert, End, Down, PageDown, Left, Clear, Right, Home, Up, PageUp)
        switch (keyCode)
        {
            case Keys.Insert: return '0';
            case Keys.End: return '1';
            case Keys.Down: return '2';
            case Keys.PageDown: return '3'; // Keys.Next
            case Keys.Left: return '4';
            case Keys.Clear: return '5';
            case Keys.Right: return '6';
            case Keys.Home: return '7';
            case Keys.Up: return '8';
            case Keys.PageUp: return '9'; // Keys.Prior
        }

        // 4. Ký tự chữ Hex (A - F): 0x41 - 0x46
        if (keyCode >= Keys.A && keyCode <= Keys.F)
            return (char)('A' + (keyCode - Keys.A));

        return '\0';
    }

    /// <summary>
    /// Bắt và xử lý phím tắt toàn cục trước khi các control con (như nút Cài Đặt, nút Chụp) nuốt mất phím.
    /// Tự động bắt dãy số từ đầu đọc thẻ USB (ví dụ: "3201163713") và điền vào ô mã thẻ mà không kích hoạt nút Chụp ảnh.
    /// </summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        Keys keyCode = keyData & Keys.KeyCode;
        DateTime now = DateTime.Now;

        // 1. Kiểm tra phím Enter / Return / Tab / LineFeed
        if (keyCode == Keys.Enter || keyCode == Keys.Return || keyCode == Keys.Tab || (int)keyCode == 10)
        {
            string maThe = string.Empty;
            bool vuaNhanKyTuNfc = false;

            lock (_nfcBuffer)
            {
                _nfcTimer?.Stop();
                double elapsed = (now - _lastNfcKeyTime).TotalMilliseconds;
                if (elapsed < 1200)
                {
                    vuaNhanKyTuNfc = true;
                }

                if (_nfcBuffer.Length >= 4 && elapsed < 1200)
                {
                    maThe = _nfcBuffer.ToString().Trim();
                }
                _nfcBuffer.Clear();
                _lastNfcKeyTime = DateTime.MinValue;
            }

            // A. Nếu đây là phím Enter kết thúc từ đầu đọc thẻ NFC và buffer có mã thẻ:
            if (!string.IsNullOrEmpty(maThe))
            {
                _thoiDiemQuetTheXong = now;
                XuLyDuLieuTheQuetTuUsb(maThe);
                return true; // NUỐT HOÀN TOÀN phím Enter này, tuyệt đối không kích hoạt nút Chụp ảnh!
            }

            // B. Nếu vừa mới có thao tác quẹt thẻ NFC USB trong vòng 1.5 giây (hoặc vừa nhận ký tự mã thẻ):
            // Đây chính xác là phím Enter đuôi do đầu đọc thẻ USB gửi tới chậm -> BẮT BUỘC PHẢI NUỐT, KHÔNG CHỤP ẢNH!
            if (vuaNhanKyTuNfc || (now - _thoiDiemQuetTheXong).TotalMilliseconds < 1500)
            {
                return true;
            }

            // C. Ở Làn Ra: phím Enter xác nhận cho xe ra (chỉ khi có phiếu hợp lệ và nút đang bật)
            if (_cheDoLan == "Ra")
            {
                if (btnChoXeRa.Enabled && _ketQuaTinhTienHienTai != null)
                {
                    btnChoXeRa_Click(this, EventArgs.Empty);
                }
                return true;
            }

            // Ở Làn Vào: Phím Enter KHÔNG BAO GIỜ chụp ảnh (tránh hoàn toàn việc đầu đọc thẻ USB gửi Enter tự chụp)!
            return true;
        }

        // 2. Phím tắt chụp ảnh nhận diện biển số xe: Phím được cấu hình (hoặc Space / F3 nếu phím là Space)
        if (keyCode == _cauHinh.KeyChupAnhVao || (keyCode == Keys.Space && _cauHinh.KeyChupAnhVao == Keys.Space) || keyCode == Keys.F3)
        {
            if (_cheDoLan == "Vao")
            {
                // Nếu không đang gõ text trong ô biển số hoặc nếu bấm phím F3 / phím tắt khác Space
                if (!txtBienSoVao.Focused || keyCode == Keys.F3 || keyCode != Keys.Space)
                {
                    _ = ChupAnhVaNhanDienBienSoVaoAsync();
                    return true;
                }
            }
        }

        // 2. Thu thập ký tự số từ đầu đọc thẻ USB
        char c = LayKyTuSoTuKeyCode(keyCode);
        if (c != '\0')
        {
            lock (_nfcBuffer)
            {
                double interval = (now - _lastNfcKeyTime).TotalMilliseconds;
                if (interval > 400)
                {
                    _nfcBuffer.Clear();
                }

                _nfcBuffer.Append(c);
                _lastNfcKeyTime = now;

                _nfcTimer?.Stop();
                _nfcTimer?.Start();
            }

            // Nuốt ký tự số của máy đọc thẻ để không văng lung tung vào các nút
            return true;
        }

        // 3. Xử lý các phím chức năng khác theo cấu hình phím tắt
        if (_cheDoLan == "Vao")
        {
            if (keyCode == _cauHinh.KeyXeKhongBienSo)
            {
                TaoPhieuXeKhongBienSoVao();
                return true;
            }
            if (keyCode == _cauHinh.KeyHuyPhieuVao)
            {
                HuyPhieuTamVao();
                return true;
            }
            if (keyCode == _cauHinh.KeyLuuPhieuVao)
            {
                _ = LuuPhieuVaoCsdlAsync();
                return true;
            }
        }
        else if (_cheDoLan == "Ra")
        {
            if (keyCode == _cauHinh.KeyChoXeRa)
            {
                if (btnChoXeRa.Enabled && _ketQuaTinhTienHienTai != null)
                {
                    btnChoXeRa_Click(this, EventArgs.Empty);
                }
                return true;
            }
            if (keyCode == _cauHinh.KeyXuLyMatThe)
            {
                _ = MoGiaoDienXuLyMatTheAsync();
                return true;
            }
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    /// <summary>
    /// Cập nhật hiển thị phím tắt trên giao diện (nút bấm, tooltip, thông báo)
    /// </summary>
    public void CapNhatPhimTatGiaoDien()
    {
        if (this.InvokeRequired)
        {
            this.BeginInvoke(new Action(CapNhatPhimTatGiaoDien));
            return;
        }

        btnChoXeRa.Text = $"💰 XÁC NHẬN THU TIỀN && CHO XE RA (Enter / {_cauHinh.PhimChoXeRa})";
        btnChupBienSoVao.Text = $"📸 Chụp ({_cauHinh.PhimChupAnhVao})";
        btnXeKhongBienSoVao.Text = $"🚲 Không biển ({_cauHinh.PhimXeKhongBienSo})";
        var tip = new ToolTip();
        tip.SetToolTip(btnChupBienSoVao, $"Chụp ảnh && Quét AI biển số xe ({_cauHinh.PhimChupAnhVao})");
        tip.SetToolTip(btnXeKhongBienSoVao, $"Tạo phiếu xe đạp / xe không biển số ({_cauHinh.PhimXeKhongBienSo})");
        tip.SetToolTip(btnChoXeRa, $"Xác nhận thu tiền && Cho xe ra ({_cauHinh.PhimChoXeRa} hoặc Enter)");

        if (_cheDoLan == "Vao" && string.IsNullOrWhiteSpace(txtBienSoVao.Text))
        {
            HienThongBaoVao($"Trạng thái: Sẵn sàng kiểm soát xe vào (Ấn Phím {_cauHinh.PhimChupAnhVao} để chụp ảnh)", LoaiThongBao.BinhThuong);
        }
    }

    #endregion
}
