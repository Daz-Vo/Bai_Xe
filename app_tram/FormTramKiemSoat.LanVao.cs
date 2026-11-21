using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using app_tram.AI;
using app_tram.Models;
using WebAdmin.DTOs;

namespace app_tram;

/// <summary>
/// Phần mở rộng (Partial Class) quản lý toàn bộ luồng xử lý nghiệp vụ LÀN VÀO (Check - In).
/// </summary>
public partial class FormTramKiemSoat
{
    #region --- NGHIỆP VỤ & SỰ KIỆN LÀN VÀO (CHECK - IN) ---

    private Bitmap? _anhChupTamVao;
    private bool _coPhieuTamVao = false;

    private void KhoiTaoSuKienLanVao()
    {
        txtBienSoVao.Leave += async (s, e) => await KiemTraNhanhTrungLapVaoAsync();
        txtMaTheNfcVao.Leave += async (s, e) => await KiemTraNhanhTrungLapVaoAsync();

        txtBienSoVao.TextChanged += (s, e) =>
        {
            _coPhieuTamVao = !string.IsNullOrWhiteSpace(txtBienSoVao.Text);
        };
    }

    private async void btnChupBienSoVao_Click(object? sender, EventArgs e)
    {
        await ChupAnhVaNhanDienBienSoVaoAsync();
    }

    private async void FormTramKiemSoat_KeyDown(object? sender, KeyEventArgs e)
    {
        if (_cheDoLan == "Vao")
        {
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.F3)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                await ChupAnhVaNhanDienBienSoVaoAsync();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                HuyPhieuTamVao();
            }
            else if (e.KeyCode == Keys.F2)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _ = LuuPhieuVaoCsdlAsync();
            }
        }
    }

    private void txtBienSoVao_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;

            // Nếu người dùng nhập biển số xe bằng tay và ấn Enter -> Tạo phiếu tạm ngay
            if (!string.IsNullOrWhiteSpace(txtBienSoVao.Text))
            {
                KichHoatPhieuTam(txtBienSoVao.Text);
            }
        }
        else if (e.KeyCode == Keys.Escape)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            HuyPhieuTamVao();
        }
    }

    /// <summary>
    /// Kích hoạt trạng thái Phiếu Tạm khi nhận diện hoặc nhập biển số xe.
    /// Khi có phiếu tạm thì quẹt thẻ qua USB mới lưu phiếu vào CSDL.
    /// </summary>
    public void KichHoatPhieuTam(string bienSo)
    {
        if (string.IsNullOrWhiteSpace(bienSo)) return;

        if (this.InvokeRequired)
        {
            this.BeginInvoke(new Action(() => KichHoatPhieuTam(bienSo)));
            return;
        }

        txtBienSoVao.Text = bienSo.Trim().ToUpper();
        txtBienSoVao.Modified = false;
        _coPhieuTamVao = true;
        txtMaTheNfcVao.Text = string.Empty; // Đảm bảo ô thẻ trống, sẵn sàng đợi áp thẻ

        HienThongBaoVao($"⏳ ĐÃ CÓ BIỂN SỐ: [{txtBienSoVao.Text}] • Vui lòng áp thẻ NFC vào đầu đọc (Ấn ESC để hủy)", true);
        HienThongBaoHeThong($"📋 ĐÃ NHẬN DIỆN BIỂN SỐ: [{txtBienSoVao.Text}]! Hãy áp thẻ NFC để hoàn tất check-in (Ấn ESC để hủy).", LoaiThongBao.CanhBao);
    }

    /// <summary>
    /// Hủy bỏ phiếu tạm khi lỡ tay ấn Enter hoặc xe quay đầu (Phím ESC).
    /// </summary>
    public void HuyPhieuTamVao()
    {
        _coPhieuTamVao = false;
        txtBienSoVao.Text = string.Empty;
        txtMaTheNfcVao.Text = string.Empty;

        lock (_frameLock)
        {
            _anhChupTamVao?.Dispose();
            _anhChupTamVao = null;
        }

        HienThongBaoVao("Trạng thái: Sẵn sàng kiểm soát xe vào (Ấn Phím Space để chụp ảnh)", false);
        HienThongBaoHeThong("ℹ️ Đã xóa/hủy phiếu tạm (phím ESC). Sẵn sàng cho lượt xe tiếp theo.", LoaiThongBao.BinhThuong);
        try { System.Media.SystemSounds.Asterisk.Play(); } catch { }
    }

    /// <summary>
    /// Chụp ảnh khung hình hiện tại vào bộ nhớ tạm thời, gọi AI phân tích lấy biển số xe và tạo Phiếu Tạm.
    /// Nếu thấy chưa đúng, nhấn lại Enter hoặc nút Chụp để chụp ảnh mới và nhận diện lại.
    /// </summary>
    public async Task ChupAnhVaNhanDienBienSoVaoAsync()
    {
        if (_camService == null || _plateScanner == null)
        {
            HienThongBaoHeThong("⚠️ Camera hoặc mô hình AI chưa sẵn sàng!", LoaiThongBao.CanhBao);
            return;
        }

        Bitmap? snapshot = null;
        lock (_frameLock)
        {
            if (_latestCleanFrame != null)
            {
                snapshot = (Bitmap)_latestCleanFrame.Clone();
            }
        }

        if (snapshot == null)
        {
            HienThongBaoHeThong("⚠️ Chưa nhận được khung hình từ camera để chụp!", LoaiThongBao.CanhBao);
            return;
        }

        try
        {
            btnChupBienSoVao.Enabled = false;
            HienThongBaoHeThong("📸 Đang phân tích khung hình camera và nhận diện biển số xe...", LoaiThongBao.BinhThuong);

            // Lưu vào bộ nhớ tạm thời
            lock (_frameLock)
            {
                _anhChupTamVao?.Dispose();
                _anhChupTamVao = (Bitmap)snapshot.Clone();
            }

            // Gọi AI phân tích ảnh đã chụp với quy trình tiền xử lý ảnh chuyên sâu
            Rectangle? hint = (_liveTracker != null && _liveTracker.LastDetectedRect != Rectangle.Empty)
                ? _liveTracker.LastDetectedRect
                : null;

            ScanResult? result = null;
            await Task.Run(() =>
            {
                try
                {
                    result = _plateScanner.ScanWithAdvancedPreprocessing(snapshot, hint);
                }
                catch { }
            });

            string text = result?.PlateText ?? "";

            if (!string.IsNullOrWhiteSpace(text) && text != "(Không nhận diện được)")
            {
                string bienSoDaDoc = text.Trim().ToUpper();
                KichHoatPhieuTam(bienSoDaDoc);
                try { System.Media.SystemSounds.Asterisk.Play(); } catch { }
            }
            else
            {
                _coPhieuTamVao = false;
                txtBienSoVao.Text = string.Empty;
                txtMaTheNfcVao.Text = string.Empty;
                HienThongBaoVao("⚠️ Không tìm thấy biển số trong khung hình camera! Vui lòng ấn [Phím Space] để chụp lại.", false);
                HienThongBaoHeThong("⚠️ Không tìm thấy biển số trong khung hình camera! Vui lòng căn chỉnh góc xe và ấn [Phím Space] (hoặc nút Chụp) để thử lại!", LoaiThongBao.CanhBao);
                try { System.Media.SystemSounds.Exclamation.Play(); } catch { }
            }
        }
        catch (Exception ex)
        {
            HienThongBaoHeThong($"❌ Lỗi phân tích ảnh: {ex.Message}", LoaiThongBao.Loi);
        }
        finally
        {
            snapshot.Dispose();
            btnChupBienSoVao.Enabled = true;
        }
    }

    private async void txtMaTheNfcVao_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;

            if (string.IsNullOrWhiteSpace(txtBienSoVao.Text))
            {
                txtMaTheNfcVao.Text = string.Empty;
                HienThongBaoVao("⚠️ Chưa có biển số xe! Vui lòng ấn [Phím Space] để nhận diện biển số trước.", false);
                try { System.Media.SystemSounds.Exclamation.Play(); } catch { }
                return;
            }

            await LuuPhieuVaoCsdlAsync();
        }
    }

    /// <summary>
    /// Lưu phiếu gửi xe vào CSDL khi đã có phiếu tạm và nhận diện được thẻ NFC.
    /// </summary>
    public async Task LuuPhieuVaoCsdlAsync()
    {
        var bienSo = txtBienSoVao.Text.Trim().ToUpper();
        var maThe = txtMaTheNfcVao.Text.Trim();

        if (string.IsNullOrWhiteSpace(bienSo))
        {
            txtMaTheNfcVao.Text = string.Empty;
            HienThongBaoVao("⚠️ Chưa có biển số xe! Vui lòng ấn [Phím Space] hoặc [📸 Chụp] để nhận diện biển số trước khi áp thẻ.", false);
            return;
        }

        if (string.IsNullOrWhiteSpace(maThe))
        {
            HienThongBaoVao("Vui lòng áp thẻ NFC vào đầu đọc!", false);
            return;
        }

        int loaiXeId = 1;
        if (radOTo.Checked) loaiXeId = 2;
        else if (radXeDap.Checked) loaiXeId = 3;

        try
        {
            // 1. KIỂM TRA TRƯỚC KHI TẠO PHIẾU:
            // Biển số xe hoặc ID Thẻ NFC đã có trong các phiếu đang xử lý ("DangGui") hay chưa
            var kiemTra = await _dbService.KiemTraPhienDangXuLyAsync(bienSo, maThe);
            if (!kiemTra.HopLe)
            {
                HienThongBaoVao($"❌ {kiemTra.ThongBaoLoi}", false);
                try { System.Media.SystemSounds.Exclamation.Play(); } catch { }
                return;
            }

            // 2. Tiến hành tạo phiếu gửi xe vào CSDL
            var ketQua = await _dbService.XuLyXeVao(new YeuCauXeVaoDto
            {
                MaTheNfc = maThe,
                BienSo = bienSo,
                LoaiXeId = loaiXeId,
                NhanVienVaoId = NhanVienHienTai?.Id
            });

            _maTheVuaVao = maThe;
            string thongBao = (ketQua != null && !string.IsNullOrWhiteSpace(ketQua.ThongBao) && (ketQua.ThongBao.Contains("VÉ THÁNG") || ketQua.ThongBao.Contains("🎟️")))
                ? $"✅ {ketQua.ThongBao} • BIỂN SỐ: [{bienSo}]"
                : $"✅ ĐÃ LƯU PHIẾU CHO XE [{bienSo}] • THẺ [{maThe}] THÀNH CÔNG!";

            HienThongBaoVao(thongBao, true);

            // Khi lưu phiếu vào CSDL thì 2 ô biển số xe và ID thẻ tự động được dọn dẹp lại về trống
            _coPhieuTamVao = false;
            txtMaTheNfcVao.Text = string.Empty;
            txtBienSoVao.Text = string.Empty;
            lock (_frameLock)
            {
                _anhChupTamVao?.Dispose();
                _anhChupTamVao = null;
            }

            await TaiLichSuVao();
            await CapNhatThongKe();
        }
        catch (Exception ex)
        {
            HienThongBaoVao($"❌ {ex.Message}", false);
            try { System.Media.SystemSounds.Hand.Play(); } catch { }
        }
    }

    private async Task KiemTraNhanhTrungLapVaoAsync()
    {
        var bienSo = txtBienSoVao.Text.Trim();
        var maThe = txtMaTheNfcVao.Text.Trim();

        if (string.IsNullOrWhiteSpace(bienSo) && string.IsNullOrWhiteSpace(maThe)) return;

        var kiemTra = await _dbService.KiemTraPhienDangXuLyAsync(bienSo, maThe);
        if (!kiemTra.HopLe)
        {
            HienThongBaoVao($"⚠️ {kiemTra.ThongBaoLoi}", false);
        }
    }

    private void HienThongBaoVao(string thongBao, bool thanhCong)
    {
        lblThongBaoVao.Visible = true;
        lblThongBaoVao.Text = thongBao;
        lblThongBaoVao.BackColor = Color.FromArgb(thanhCong ? 6 : 127, thanhCong ? 78 : 29, thanhCong ? 59 : 29);
        lblThongBaoVao.ForeColor = Color.FromArgb(thanhCong ? 52 : 252, thanhCong ? 211 : 165, thanhCong ? 153 : 165);

        // Hiển thị đồng thời lên dải thông báo hệ thống trên cùng
        HienThongBaoHeThong(thongBao, thanhCong ? LoaiThongBao.ThanhCong : LoaiThongBao.Loi);
    }

    private async Task TaiLichSuVao()
    {
        try
        {
            var danhSach = await _dbService.LayDanhSachXeVaoGanDay(15);
            if (this.IsDisposed) return;

            var duLieu = danhSach.Select(p => new
            {
                BienSo = p.BienSo,
                LoaiXe = p.LoaiXe?.TenLoaiXe ?? "Xe máy",
                ThoiGianVao = p.ThoiGianVao.ToLocalTime().ToString("HH:mm:ss dd/MM"),
                MaThe = string.IsNullOrEmpty(p.TheNfcId) ? "---" : p.TheNfcId
            }).ToList();

            this.Invoke(() =>
            {
                dgvLichSuVao.DataSource = duLieu;
                if (dgvLichSuVao.Columns["BienSo"] is var colBienSo && colBienSo != null)
                    colBienSo.HeaderText = "Biển số";
                if (dgvLichSuVao.Columns["LoaiXe"] is var colLoaiXe && colLoaiXe != null)
                    colLoaiXe.HeaderText = "Loại xe";
                if (dgvLichSuVao.Columns["ThoiGianVao"] is var colThoiGianVao && colThoiGianVao != null)
                    colThoiGianVao.HeaderText = "Giờ vào";
                if (dgvLichSuVao.Columns["MaThe"] is var colMaThe && colMaThe != null)
                    colMaThe.HeaderText = "Mã thẻ";
            });
        }
        catch { }
    }

    #endregion
}
