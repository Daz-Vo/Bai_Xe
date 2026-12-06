using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using app_tram.Models;
using app_tram.Services;
using OpenCvSharp;

namespace app_tram;

public partial class FormCaiDat : Form
{
    private readonly CauHinhCamera _cauHinh;
    private readonly RtspCameraService _camHelper = new();
    private readonly app_tram.Hardware.UsbNfcReaderService _testNfcService = new();
    private bool _dangCapNhatGiaoDien = false;

    // Biến tạm lưu cấu hình của từng làn khi mở form
    private bool _dungRtspVao;
    private string _cameraVaoUrl = "";
    private int _cameraVaoIndex = 0;

    private bool _dungRtspRa;
    private string _cameraRaUrl = "";
    private int _cameraRaIndex = 1;

    private string _lanTruocDo = "Vao";

    public FormCaiDat() : this(null)
    {
    }

    public FormCaiDat(string? cheDoLanHienTai = null)
    {
        InitializeComponent();

        _cauHinh = CauHinhCamera.TaiCauHinh();

        // Nạp biến tạm từ cấu hình đã lưu
        _dungRtspVao = _cauHinh.DungRtspVao;
        _cameraVaoUrl = _cauHinh.CameraVaoUrl;
        _cameraVaoIndex = _cauHinh.CameraVaoIndex;

        _dungRtspRa = _cauHinh.DungRtspRa;
        _cameraRaUrl = _cauHinh.CameraRaUrl;
        _cameraRaIndex = _cauHinh.CameraRaIndex;

        // Xác định làn hiển thị ban đầu
        string lanHienTai = !string.IsNullOrEmpty(cheDoLanHienTai) ? cheDoLanHienTai : _cauHinh.CheDoLan;
        _lanTruocDo = lanHienTai;

        NapDanhSachThietBiWebcam();
        NapDanhSachCongUsbNfc();

        _dangCapNhatGiaoDien = true;
        if (lanHienTai == "Ra")
        {
            radLanRa.Checked = true;
            radLanVao.Checked = false;
        }
        else
        {
            radLanVao.Checked = true;
            radLanRa.Checked = false;
        }
        _dangCapNhatGiaoDien = false;

        // Nạp loại xe mặc định từ cấu hình
        switch (_cauHinh.LoaiXeMacDinhId)
        {
            case 2:
                radOToMacDinh.Checked = true;
                break;
            case 3:
                radXeDapMacDinh.Checked = true;
                break;
            default:
                radXeMayMacDinh.Checked = true;
                break;
        }

        NapDuLieuCameraTheoLan(lanHienTai);
        KhoiTaoNfcTimer();
        KhoiTaoGiaoDienPhimTat();
        KhoiTaoGiaoDienNganHang();

        _testNfcService.OnTheQuet += OnTestTheQuetTuUsb;
        cboCongUsb.SelectedIndexChanged += cboCongUsb_SelectedIndexChanged;

        // Kích hoạt lắng nghe cổng đang được chọn ban đầu
        cboCongUsb_SelectedIndexChanged(this, EventArgs.Empty);

        this.FormClosing += (s, e) =>
        {
            _nfcTimer?.Stop();
            _nfcTimer?.Dispose();
            _testNfcService.DungDoc();
            _testNfcService.Dispose();
            _camHelper.Dispose();
        };
    }

    private void NapDanhSachThietBiWebcam()
    {
        try
        {
            cboCamera.Items.Clear();
            var devices = _camHelper.GetDeviceNames();

            if (devices.Length > 0)
            {
                cboCamera.Items.AddRange(devices);
            }
            else
            {
                cboCamera.Items.Add("(Không tìm thấy Webcam vật lý)");
            }
            cboCamera.SelectedIndex = 0;
        }
        catch { }
    }

    private void NapDuLieuCameraTheoLan(string lan)
    {
        _dangCapNhatGiaoDien = true;

        if (lan == "Vao")
        {
            grpCamera.Text = "  📷 CẤU HÌNH CAMERA CHO LÀN VÀO (CHECK - IN)  ";
            grpCamera.ForeColor = Color.FromArgb(52, 211, 153);

            txtRtsp.Text = _cameraVaoUrl;
            if (_dungRtspVao)
            {
                radRtsp.Checked = true;
                radUsb.Checked = false;
            }
            else
            {
                radUsb.Checked = true;
                radRtsp.Checked = false;
            }

            if (cboCamera.Items.Count > 0)
            {
                cboCamera.SelectedIndex = (_cameraVaoIndex >= 0 && _cameraVaoIndex < cboCamera.Items.Count)
                    ? _cameraVaoIndex : 0;
            }
        }
        else
        {
            grpCamera.Text = "  📷 CẤU HÌNH CAMERA CHO LÀN RA (CHECK - OUT)  ";
            grpCamera.ForeColor = Color.FromArgb(248, 113, 113);

            txtRtsp.Text = _cameraRaUrl;
            if (_dungRtspRa)
            {
                radRtsp.Checked = true;
                radUsb.Checked = false;
            }
            else
            {
                radUsb.Checked = true;
                radRtsp.Checked = false;
            }

            if (cboCamera.Items.Count > 0)
            {
                cboCamera.SelectedIndex = (_cameraRaIndex >= 0 && _cameraRaIndex < cboCamera.Items.Count)
                    ? _cameraRaIndex : (cboCamera.Items.Count > 1 ? 1 : 0);
            }
        }

        lblStatus.Text = "Trạng thái: Chưa kiểm tra";
        lblStatus.ForeColor = Color.FromArgb(148, 163, 184);

        _dangCapNhatGiaoDien = false;
        CapNhatTrangThaiControls();
    }

    private void LuuDuLieuTamVaoLan(string lan)
    {
        if (lan == "Vao")
        {
            _dungRtspVao = radRtsp.Checked;
            _cameraVaoUrl = txtRtsp.Text.Trim();
            _cameraVaoIndex = cboCamera.SelectedIndex >= 0 ? cboCamera.SelectedIndex : 0;
        }
        else
        {
            _dungRtspRa = radRtsp.Checked;
            _cameraRaUrl = txtRtsp.Text.Trim();
            _cameraRaIndex = cboCamera.SelectedIndex >= 0 ? cboCamera.SelectedIndex : 0;
        }
    }

    private void radCheDoLan_CheckedChanged(object? sender, EventArgs e)
    {
        if (_dangCapNhatGiaoDien) return;

        string lanMoi = radLanRa.Checked ? "Ra" : "Vao";
        if (lanMoi != _lanTruocDo)
        {
            // Lưu dữ liệu camera vừa nhập của làn cũ
            LuuDuLieuTamVaoLan(_lanTruocDo);

            // Chuyển sang hiển thị cấu hình camera của làn mới
            _lanTruocDo = lanMoi;
            NapDuLieuCameraTheoLan(lanMoi);
        }
    }

    private void CapNhatTrangThaiControls()
    {
        cboCamera.Enabled = radUsb.Checked;
        txtRtsp.Enabled = radRtsp.Checked;
    }

    private void radUsb_CheckedChanged(object? sender, EventArgs e) => CapNhatTrangThaiControls();
    private void radRtsp_CheckedChanged(object? sender, EventArgs e) => CapNhatTrangThaiControls();

    private async void btnTest_Click(object? sender, EventArgs e)
    {
        btnTest.Enabled = false;
        lblStatus.Text = "Đang kết nối camera...";
        lblStatus.ForeColor = Color.FromArgb(251, 191, 36);

        bool dungRtsp = radRtsp.Checked;
        string rtspUrl = txtRtsp.Text.Trim();
        int camIndex = cboCamera.SelectedIndex >= 0 ? cboCamera.SelectedIndex : 0;

        bool thanhCong = false;
        await Task.Run(() =>
        {
            try
            {
                using var cap = dungRtsp
                    ? new VideoCapture(rtspUrl)
                    : new VideoCapture(camIndex);
                thanhCong = cap.IsOpened();
            }
            catch { }
        });

        btnTest.Enabled = true;
        if (thanhCong)
        {
            lblStatus.Text = "✅ Kết nối Camera thành công!";
            lblStatus.ForeColor = Color.FromArgb(16, 185, 129);
        }
        else
        {
            lblStatus.Text = "❌ Không thể mở luồng Video của Camera này!";
            lblStatus.ForeColor = Color.FromArgb(239, 68, 68);
        }
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        // Ghi nhận cấu hình camera đang hiển thị vào làn hiện tại
        string lanDangChon = radLanRa.Checked ? "Ra" : "Vao";
        LuuDuLieuTamVaoLan(lanDangChon);

        // Lưu toàn bộ cấu hình vào model
        _cauHinh.CheDoLan = lanDangChon;

        _cauHinh.TatCamVao = false;
        _cauHinh.DungRtspVao = _dungRtspVao;
        _cauHinh.CameraVaoUrl = _cameraVaoUrl;
        _cauHinh.CameraVaoIndex = _cameraVaoIndex;

        _cauHinh.TatCamRa = false;
        _cauHinh.DungRtspRa = _dungRtspRa;
        _cauHinh.CameraRaUrl = _cameraRaUrl;
        _cauHinh.CameraRaIndex = _cameraRaIndex;

        // Lưu loại phương tiện mặc định cho trạm
        if (radOToMacDinh.Checked)
            _cauHinh.LoaiXeMacDinhId = 2;
        else if (radXeDapMacDinh.Checked)
            _cauHinh.LoaiXeMacDinhId = 3;
        else
            _cauHinh.LoaiXeMacDinhId = 1;

        // Lưu cấu hình đầu đọc thẻ NFC
        if (cboCongUsb.SelectedIndex > 0)
        {
            string rawItem = cboCongUsb.SelectedItem?.ToString() ?? "";
            _cauHinh.CongUsbNfc = rawItem.Replace("Cổng COM: ", "").Trim();
        }
        else
        {
            _cauHinh.CongUsbNfc = "";
        }

        // Lưu cấu hình phím tắt thao tác
        _cauHinh.PhimChupAnhVao = cboPhimChupAnhVao.SelectedItem?.ToString() ?? "Space";
        _cauHinh.PhimXeKhongBienSo = cboPhimXeKhongBienSo.SelectedItem?.ToString() ?? "F4";
        _cauHinh.PhimHuyPhieuVao = cboPhimHuyPhieuVao.SelectedItem?.ToString() ?? "Escape";
        _cauHinh.PhimLuuPhieuVao = cboPhimLuuPhieuVao.SelectedItem?.ToString() ?? "F2";
        _cauHinh.PhimChoXeRa = cboPhimChoXeRa.SelectedItem?.ToString() ?? "F9";
        _cauHinh.PhimXuLyMatThe = cboPhimXuLyMatThe.SelectedItem?.ToString() ?? "F8";

        // Lưu cấu hình tài khoản ngân hàng (VietQR)
        if (cboNganHang.SelectedItem is NganHangInfo nh)
        {
            _cauHinh.NganHangMa = nh.Ma;
            _cauHinh.NganHangBin = nh.Bin;
            _cauHinh.NganHangTen = nh.TenHienThi;
        }
        _cauHinh.SoTaiKhoan = txtSoTaiKhoan.Text.Trim().Replace(" ", "");
        _cauHinh.TenChuTaiKhoan = txtTenChuTaiKhoan.Text.Trim().ToUpperInvariant();

        _testNfcService.DungDoc();
        _cauHinh.LuuCauHinh();

        this.DialogResult = DialogResult.OK;
        this.Close();
    }

    private static readonly string[] _danhSachPhimHoTro =
    [
        "Space", "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "F11", "F12",
        "Escape", "Enter", "Insert", "Delete", "Home", "End", "PageUp", "PageDown"
    ];

    private void KhoiTaoGiaoDienPhimTat()
    {
        ComboBox[] combos = [
            cboPhimChupAnhVao,
            cboPhimXeKhongBienSo,
            cboPhimHuyPhieuVao,
            cboPhimLuuPhieuVao,
            cboPhimChoXeRa,
            cboPhimXuLyMatThe
        ];

        foreach (var cbo in combos)
        {
            cbo.Items.Clear();
            cbo.Items.AddRange(_danhSachPhimHoTro);
            GanSuKienBatPhimCombo(cbo);
        }

        ChonItemComboBox(cboPhimChupAnhVao, _cauHinh.PhimChupAnhVao, "Space");
        ChonItemComboBox(cboPhimXeKhongBienSo, _cauHinh.PhimXeKhongBienSo, "F4");
        ChonItemComboBox(cboPhimHuyPhieuVao, _cauHinh.PhimHuyPhieuVao, "Escape");
        ChonItemComboBox(cboPhimLuuPhieuVao, _cauHinh.PhimLuuPhieuVao, "F2");
        ChonItemComboBox(cboPhimChoXeRa, _cauHinh.PhimChoXeRa, "F9");
        ChonItemComboBox(cboPhimXuLyMatThe, _cauHinh.PhimXuLyMatThe, "F8");
    }

    private static void ChonItemComboBox(ComboBox cbo, string? giaTri, string macDinh)
    {
        string tim = string.IsNullOrWhiteSpace(giaTri) ? macDinh : giaTri;
        int idx = -1;
        for (int i = 0; i < cbo.Items.Count; i++)
        {
            if (string.Equals(cbo.Items[i]?.ToString(), tim, StringComparison.OrdinalIgnoreCase))
            {
                idx = i;
                break;
            }
        }
        cbo.SelectedIndex = idx >= 0 ? idx : 0;
    }

    private static void GanSuKienBatPhimCombo(ComboBox cbo)
    {
        cbo.KeyDown += (s, e) =>
        {
            Keys k = e.KeyCode;
            string keyName = k.ToString();
            for (int i = 0; i < cbo.Items.Count; i++)
            {
                if (string.Equals(cbo.Items[i]?.ToString(), keyName, StringComparison.OrdinalIgnoreCase))
                {
                    cbo.SelectedIndex = i;
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }
            }
        };
    }

    private void ChonTabCaiDat(Panel tabHienThi, Button btnActive)
    {
        Panel[] allPanels = [pnlTabThietBi, pnlTabPhimTat, pnlTabNganHang];
        Button[] allButtons = [btnTabThietBi, btnTabPhimTat, btnTabNganHang];

        foreach (var pnl in allPanels) pnl.Visible = (pnl == tabHienThi);
        foreach (var btn in allButtons)
        {
            bool active = (btn == btnActive);
            btn.BackColor = active ? Color.FromArgb(5, 150, 105) : Color.FromArgb(30, 41, 59);
            btn.ForeColor = active ? Color.White : Color.FromArgb(148, 163, 184);
        }
    }

    private void btnTabThietBi_Click(object? sender, EventArgs e) => ChonTabCaiDat(pnlTabThietBi, btnTabThietBi);

    private void btnTabPhimTat_Click(object? sender, EventArgs e) => ChonTabCaiDat(pnlTabPhimTat, btnTabPhimTat);

    private void btnTabNganHang_Click(object? sender, EventArgs e) => ChonTabCaiDat(pnlTabNganHang, btnTabNganHang);

    private void KhoiTaoGiaoDienNganHang()
    {
        cboNganHang.Items.Clear();
        cboNganHang.DisplayMember = nameof(NganHangInfo.TenHienThi);
        foreach (var nh in VietQrHelper.DanhSachNganHang)
        {
            cboNganHang.Items.Add(nh);
        }

        int selectedIdx = 0;
        for (int i = 0; i < cboNganHang.Items.Count; i++)
        {
            if (cboNganHang.Items[i] is NganHangInfo item &&
                (string.Equals(item.Bin, _cauHinh.NganHangBin, StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(item.Ma, _cauHinh.NganHangMa, StringComparison.OrdinalIgnoreCase)))
            {
                selectedIdx = i;
                break;
            }
        }
        if (cboNganHang.Items.Count > 0) cboNganHang.SelectedIndex = selectedIdx;

        txtSoTaiKhoan.Text = _cauHinh.SoTaiKhoan ?? "";
        txtTenChuTaiKhoan.Text = _cauHinh.TenChuTaiKhoan ?? "";
    }

    private void btnXemThuQr_Click(object? sender, EventArgs e)
    {
        string stk = txtSoTaiKhoan.Text.Trim().Replace(" ", "");
        if (string.IsNullOrEmpty(stk))
        {
            MessageBox.Show("Vui lòng nhập Số tài khoản trước khi xem thử mã QR!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSoTaiKhoan.Focus();
            return;
        }

        var nh = cboNganHang.SelectedItem as NganHangInfo ?? VietQrHelper.DanhSachNganHang[0];
        using var frm = new FormThanhToanQr(
            nh.TenHienThi,
            nh.Bin,
            stk,
            txtTenChuTaiKhoan.Text.Trim(),
            10000,
            "GUI XE TEST VIETQR",
            choPhepXacNhanChoXeRa: false);
        frm.ShowDialog(this);
    }

    private void btnMacDinhPhimTat_Click(object? sender, EventArgs e)
    {
        ChonItemComboBox(cboPhimChupAnhVao, "Space", "Space");
        ChonItemComboBox(cboPhimXeKhongBienSo, "F4", "F4");
        ChonItemComboBox(cboPhimHuyPhieuVao, "Escape", "Escape");
        ChonItemComboBox(cboPhimLuuPhieuVao, "F2", "F2");
        ChonItemComboBox(cboPhimChoXeRa, "F9", "F9");
        ChonItemComboBox(cboPhimXuLyMatThe, "F8", "F8");
    }

    private void NapDanhSachCongUsbNfc()
    {
        try
        {
            cboCongUsb.Items.Clear();
            cboCongUsb.Items.Add("🟢 Đầu đọc thẻ USB (Cắm trực tiếp laptop - Mặc định)");

            var ports = app_tram.Hardware.UsbNfcReaderService.LayDanhSachCongCom();
            foreach (var p in ports)
            {
                cboCongUsb.Items.Add($"Cổng COM: {p}");
            }

            int selectedIndex = 0;
            if (!string.IsNullOrWhiteSpace(_cauHinh.CongUsbNfc))
            {
                for (int i = 1; i < cboCongUsb.Items.Count; i++)
                {
                    string itemStr = cboCongUsb.Items[i]?.ToString() ?? "";
                    if (itemStr.Contains(_cauHinh.CongUsbNfc, StringComparison.OrdinalIgnoreCase))
                    {
                        selectedIndex = i;
                        break;
                    }
                }
            }

            cboCongUsb.SelectedIndex = selectedIndex;
        }
        catch { }
    }

    private void btnLamMoiCongUsb_Click(object? sender, EventArgs e)
    {
        NapDanhSachCongUsbNfc();
        cboCongUsb_SelectedIndexChanged(this, EventArgs.Empty);
    }

    private void cboCongUsb_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _testNfcService.DungDoc();
        txtTestNfc.Text = string.Empty;

        if (cboCongUsb.SelectedIndex > 0)
        {
            string rawItem = cboCongUsb.SelectedItem?.ToString() ?? "";
            string tenCong = rawItem.Replace("Cổng COM: ", "").Trim();
            bool ok = _testNfcService.BatDauDoc(tenCong);
            if (ok)
            {
                txtTestNfc.PlaceholderText = $"🟢 Cổng [{tenCong}] đã mở! Hãy quẹt thẻ thử để kiểm tra mã...";
                txtTestNfc.ForeColor = Color.FromArgb(52, 211, 153);
            }
            else
            {
                txtTestNfc.PlaceholderText = $"⚠️ Không thể mở cổng [{tenCong}] (Có thể cổng đang bận hoặc bị ngắt)!";
                txtTestNfc.ForeColor = Color.FromArgb(248, 113, 113);
            }
        }
        else
        {
            txtTestNfc.PlaceholderText = "🟢 Đầu đọc thẻ USB đã sẵn sàng! Hãy quẹt thẻ thử để kiểm tra mã...";
            txtTestNfc.ForeColor = Color.FromArgb(52, 211, 153);
        }
    }

    private void OnTestTheQuetTuUsb(string maThe)
    {
        if (this.IsDisposed || !this.IsHandleCreated) return;

        if (this.InvokeRequired)
        {
            this.BeginInvoke(new Action(() => OnTestTheQuetTuUsb(maThe)));
            return;
        }

        txtTestNfc.Text = $"✅ UID: {maThe} (Quẹt thành công lúc {DateTime.Now:HH:mm:ss})";
        txtTestNfc.ForeColor = Color.FromArgb(52, 211, 153);
        try { System.Media.SystemSounds.Beep.Play(); } catch { }
    }

    #region --- BẮT MÃ THẺ NFC USB TRONG CÀI ĐẶT ---

    private readonly System.Text.StringBuilder _nfcBuffer = new();
    private DateTime _lastNfcKeyTime = DateTime.MinValue;
    private System.Windows.Forms.Timer? _nfcTimer;

    private void KhoiTaoNfcTimer()
    {
        _nfcTimer = new System.Windows.Forms.Timer { Interval = 120 };
        _nfcTimer.Tick += (s, e) =>
        {
            _nfcTimer.Stop();
            string maThe = string.Empty;
            lock (_nfcBuffer)
            {
                if (_nfcBuffer.Length >= 6)
                {
                    maThe = _nfcBuffer.ToString().Trim();
                }
                _nfcBuffer.Clear();
                _lastNfcKeyTime = DateTime.MinValue;
            }

            if (!string.IsNullOrEmpty(maThe))
            {
                OnTestTheQuetTuUsb(maThe);
            }
        };
    }

    private static char LayKyTuSoTuKeyCode(Keys keyCode)
    {
        if (keyCode >= Keys.D0 && keyCode <= Keys.D9)
            return (char)('0' + (keyCode - Keys.D0));

        if (keyCode >= Keys.NumPad0 && keyCode <= Keys.NumPad9)
            return (char)('0' + (keyCode - Keys.NumPad0));

        switch (keyCode)
        {
            case Keys.Insert: return '0';
            case Keys.End: return '1';
            case Keys.Down: return '2';
            case Keys.PageDown: return '3';
            case Keys.Left: return '4';
            case Keys.Clear: return '5';
            case Keys.Right: return '6';
            case Keys.Home: return '7';
            case Keys.Up: return '8';
            case Keys.PageUp: return '9';
        }

        if (keyCode >= Keys.A && keyCode <= Keys.F)
            return (char)('A' + (keyCode - Keys.A));

        return '\0';
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        Keys keyCode = keyData & Keys.KeyCode;
        DateTime now = DateTime.Now;

        // Cho phép nhập liệu bình thường trong các ô cấu hình văn bản/số (RTSP, Tài khoản ngân hàng)
        if (txtRtsp.Focused || txtSoTaiKhoan.Focused || txtTenChuTaiKhoan.Focused || cboNganHang.Focused)
        {
            if (keyCode == Keys.Enter || keyCode == Keys.Return)
            {
                return true; // Chặn Enter tự đóng form
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        if (keyCode == Keys.Enter || keyCode == Keys.Return || keyCode == Keys.Tab || (int)keyCode == 10)
        {
            string maThe = string.Empty;
            lock (_nfcBuffer)
            {
                _nfcTimer?.Stop();
                double elapsed = (now - _lastNfcKeyTime).TotalMilliseconds;
                if (_nfcBuffer.Length >= 6 && elapsed < 800)
                {
                    maThe = _nfcBuffer.ToString().Trim();
                }
                _nfcBuffer.Clear();
                _lastNfcKeyTime = DateTime.MinValue;
            }

            if (!string.IsNullOrEmpty(maThe))
            {
                OnTestTheQuetTuUsb(maThe);
            }

            // Nuốt phím Enter khi đang mở form cài đặt để không bao giờ bị tự đóng form
            return true;
        }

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

            // Nếu người dùng đang gõ vào ô RTSP camera thì cho phép ký tự đi vào ô
            if (txtRtsp.Focused)
            {
                return base.ProcessCmdKey(ref msg, keyData);
            }

            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    #endregion
}
