using System;
using System.ComponentModel;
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

    private readonly BindingList<LichSuXeVaoModel> _danhSachLichSuVao = new();
    private bool _dangTaiThemVao = false;
    private bool _hetDuLieuVao = false;
    private bool _daCauHinhCotVao = false;
    private const int SO_LUONG_TRANG_VAO = 20;

    private void KhoiTaoSuKienLanVao()
    {
        txtBienSoVao.Leave += async (s, e) => await KiemTraNhanhTrungLapVaoAsync();
        txtMaTheNfcVao.Leave += async (s, e) => await KiemTraNhanhTrungLapVaoAsync();

        txtBienSoVao.TextChanged += (s, e) =>
        {
            _coPhieuTamVao = !string.IsNullOrWhiteSpace(txtBienSoVao.Text);
        };

        dgvLichSuVao.DataSource = _danhSachLichSuVao;
        CauHinhCotDgvVao();

        dgvLichSuVao.Scroll += (s, e) =>
        {
            if (e.ScrollOrientation == ScrollOrientation.VerticalScroll)
            {
                KiemTraVaTaiThemVao();
            }
        };

        dgvLichSuVao.MouseWheel += (s, e) =>
        {
            KiemTraVaTaiThemVao();
        };
    }

    private void CauHinhCotDgvVao()
    {
        if (_daCauHinhCotVao || dgvLichSuVao.Columns.Count == 0) return;
        if (dgvLichSuVao.Columns["BienSo"] is { } colBienSo) colBienSo.HeaderText = "Biển số";
        if (dgvLichSuVao.Columns["LoaiXe"] is { } colLoaiXe) colLoaiXe.HeaderText = "Loại xe";
        if (dgvLichSuVao.Columns["ThoiGianVao"] is { } colThoiGianVao) colThoiGianVao.HeaderText = "Giờ vào";
        if (dgvLichSuVao.Columns["MaThe"] is { } colMaThe) colMaThe.HeaderText = "Mã thẻ";
        if (dgvLichSuVao.Columns["AnhVao"] is { } colAnhVao) colAnhVao.Visible = false;
        _daCauHinhCotVao = true;
    }

    private async void btnChupBienSoVao_Click(object? sender, EventArgs e)
    {
        await ChupAnhVaNhanDienBienSoVaoAsync();
    }

    private async void FormTramKiemSoat_KeyDown(object? sender, KeyEventArgs e)
    {
        if (_cheDoLan == "Vao")
        {
            if (e.KeyCode == _cauHinh.KeyChupAnhVao || (e.KeyCode == Keys.Space && _cauHinh.KeyChupAnhVao == Keys.Space) || e.KeyCode == Keys.F3)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                await ChupAnhVaNhanDienBienSoVaoAsync();
            }
            else if (e.KeyCode == _cauHinh.KeyXeKhongBienSo)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                TaoPhieuXeKhongBienSoVao();
            }
            else if (e.KeyCode == _cauHinh.KeyHuyPhieuVao)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                HuyPhieuTamVao();
            }
            else if (e.KeyCode == _cauHinh.KeyLuuPhieuVao)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _ = LuuPhieuVaoCsdlAsync();
            }
        }
        else if (_cheDoLan == "Ra")
        {
            if (e.KeyCode == _cauHinh.KeyChoXeRa)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (btnChoXeRa.Enabled && _ketQuaTinhTienHienTai != null)
                {
                    btnChoXeRa_Click(this, EventArgs.Empty);
                }
            }
            else if (e.KeyCode == _cauHinh.KeyXuLyMatThe)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                _ = MoGiaoDienXuLyMatTheAsync();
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
        else if (e.KeyCode == Keys.Escape || e.KeyCode == _cauHinh.KeyHuyPhieuVao)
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

        HienThongBaoVao($"⏳ ĐÃ CÓ BIỂN SỐ: [{txtBienSoVao.Text}] • Vui lòng áp thẻ NFC vào đầu đọc (Ấn {_cauHinh.PhimHuyPhieuVao} để hủy)", true);
        HienThongBaoHeThong($"📋 ĐÃ NHẬN DIỆN BIỂN SỐ: [{txtBienSoVao.Text}]! Hãy áp thẻ NFC để hoàn tất check-in (Ấn {_cauHinh.PhimHuyPhieuVao} để hủy).", LoaiThongBao.CanhBao);
    }

    /// <summary>
    /// Hủy bỏ phiếu tạm khi lỡ tay ấn Enter hoặc xe quay đầu (Phím ESC hoặc phím cấu hình).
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

        HienThongBaoVao($"Trạng thái: Sẵn sàng kiểm soát xe vào (Ấn Phím {_cauHinh.PhimChupAnhVao} để chụp ảnh)", LoaiThongBao.BinhThuong);
        HienThongBaoHeThong($"ℹ️ Đã xóa/hủy phiếu tạm (phím {_cauHinh.PhimHuyPhieuVao}). Sẵn sàng cho lượt xe tiếp theo.", LoaiThongBao.BinhThuong);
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
                HienThongBaoVao($"⚠️ Không tìm thấy biển số! Ấn [{_cauHinh.PhimChupAnhVao}] để chụp lại, hoặc ấn [{_cauHinh.PhimXeKhongBienSo}] nếu là Xe Không Biển Số.", false);
                HienThongBaoHeThong($"⚠️ Không tìm thấy biển số! Ấn [{_cauHinh.PhimChupAnhVao}] chụp lại hoặc ấn [{_cauHinh.PhimXeKhongBienSo}] nếu là xe không biển số/biển mờ.", LoaiThongBao.CanhBao);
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

    /// <summary>
    /// Tạo phiếu tạm cho trường hợp phương tiện không có biển số, biển mờ hoặc xe đạp điện (Phím F4 hoặc cấu hình)
    /// </summary>
    public void TaoPhieuXeKhongBienSoVao()
    {
        string maBienSoTam = $"KBS-{DateTime.Now:HHmmss}";
        KichHoatPhieuTam(maBienSoTam);
        HienThongBaoVao($"ℹ️ ĐÃ TẠO PHIẾU XE KHÔNG BIỂN SỐ: [{maBienSoTam}] • Vui lòng áp thẻ NFC để cấp vé vào!", true);
        HienThongBaoHeThong($"ℹ️ Xe không biển số / biển mờ [{maBienSoTam}]. Vui lòng áp thẻ NFC để hoàn tất check-in.", LoaiThongBao.CanhBao);
        try { System.Media.SystemSounds.Asterisk.Play(); } catch { }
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
                HienThongBaoVao($"⚠️ Chưa có biển số xe! Vui lòng ấn [Phím {_cauHinh.PhimChupAnhVao}] để nhận diện biển số trước.", false);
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
            HienThongBaoVao($"⚠️ Chưa có biển số xe! Vui lòng ấn [Phím {_cauHinh.PhimChupAnhVao}] hoặc [📸 Chụp] để nhận diện biển số trước khi áp thẻ.", false);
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

            // 2. Lấy ảnh chụp xe lúc vào để lưu vào ổ cứng (dùng ảnh RAM nếu có, hoặc chụp trực tiếp frame cam hiện tại)
            string? duongDanAnhVao = null;
            Bitmap? anhDeLuu = null;
            lock (_frameLock)
            {
                if (_anhChupTamVao != null)
                {
                    anhDeLuu = (Bitmap)_anhChupTamVao.Clone();
                }
                else if (_latestCleanFrame != null)
                {
                    // Trường hợp ấn F4 (xe đạp / xe không biển số) hoặc nhập tay không qua bước chụp AI
                    anhDeLuu = (Bitmap)_latestCleanFrame.Clone();
                }
            }

            if (anhDeLuu != null)
            {
                try
                {
                    duongDanAnhVao = app_tram.Services.HinhAnhXeHelper.LuuAnhXeVao(anhDeLuu, bienSo, maThe, DateTime.Now);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Lỗi lưu ảnh xe vào]: {ex.Message}");
                }
                finally
                {
                    anhDeLuu.Dispose();
                }
            }

            // 3. Tiến hành tạo phiếu gửi xe vào CSDL
            var ketQua = await _dbService.XuLyXeVao(new YeuCauXeVaoDto
            {
                MaTheNfc = maThe,
                BienSo = bienSo,
                LoaiXeId = loaiXeId,
                NhanVienVaoId = NhanVienHienTai?.Id,
                AnhVao = duongDanAnhVao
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

            string tenLoaiXe = radOTo.Checked ? "Xe ô tô 4-7 chỗ" : (radXeDap.Checked ? "Xe đạp / Xe điện" : "Xe máy");
            ThemVaoDauLichSuVao(new LichSuXeVaoModel
            {
                BienSo = bienSo,
                LoaiXe = tenLoaiXe,
                ThoiGianVao = DateTime.Now.ToString("HH:mm:ss dd/MM"),
                MaThe = string.IsNullOrEmpty(maThe) ? "---" : maThe,
                AnhVao = duongDanAnhVao
            });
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

    private void HienThongBaoVao(string thongBao, LoaiThongBao loai = LoaiThongBao.BinhThuong)
    {
        lblThongBaoVao.Visible = true;
        lblThongBaoVao.Text = thongBao;

        switch (loai)
        {
            case LoaiThongBao.ThanhCong:
                lblThongBaoVao.BackColor = Color.FromArgb(6, 78, 59);
                lblThongBaoVao.ForeColor = Color.FromArgb(52, 211, 153);
                break;
            case LoaiThongBao.CanhBao:
                lblThongBaoVao.BackColor = Color.FromArgb(120, 53, 15);
                lblThongBaoVao.ForeColor = Color.FromArgb(254, 240, 138);
                break;
            case LoaiThongBao.Loi:
                lblThongBaoVao.BackColor = Color.FromArgb(127, 29, 29);
                lblThongBaoVao.ForeColor = Color.FromArgb(254, 202, 202);
                break;
            default: // BinhThuong (như trạng thái sẵn sàng làm việc)
                lblThongBaoVao.BackColor = Color.FromArgb(30, 41, 59);
                lblThongBaoVao.ForeColor = Color.FromArgb(148, 163, 184);
                break;
        }

        // Hiển thị đồng thời lên dải thông báo hệ thống trên cùng
        HienThongBaoHeThong(thongBao, loai);
    }

    private void HienThongBaoVao(string thongBao, bool thanhCong)
    {
        if (thanhCong)
        {
            HienThongBaoVao(thongBao, LoaiThongBao.ThanhCong);
        }
        else if (thongBao.StartsWith("Trạng thái") || thongBao.StartsWith("ℹ️"))
        {
            HienThongBaoVao(thongBao, LoaiThongBao.BinhThuong);
        }
        else if (thongBao.StartsWith("⚠️") || thongBao.StartsWith("Vui lòng") || thongBao.StartsWith("⏳"))
        {
            HienThongBaoVao(thongBao, LoaiThongBao.CanhBao);
        }
        else
        {
            HienThongBaoVao(thongBao, LoaiThongBao.Loi);
        }
    }

    private async Task TaiLichSuVao(bool lamMoi = false)
    {
        if (_dangTaiThemVao) return;

        if (lamMoi)
        {
            _hetDuLieuVao = false;
            this.Invoke(() => _danhSachLichSuVao.Clear());
        }

        if (_hetDuLieuVao) return;

        _dangTaiThemVao = true;
        try
        {
            int boQua = _danhSachLichSuVao.Count;
            var danhSach = await _dbService.LayDanhSachXeVaoGanDay(boQua, SO_LUONG_TRANG_VAO);
            if (this.IsDisposed) return;

            if (danhSach.Count < SO_LUONG_TRANG_VAO)
            {
                _hetDuLieuVao = true;
            }

            var items = danhSach.Select(p => new LichSuXeVaoModel
            {
                BienSo = p.BienSo,
                LoaiXe = p.LoaiXe?.TenLoaiXe ?? "Xe máy",
                ThoiGianVao = p.ThoiGianVao.ToLocalTime().ToString("HH:mm:ss dd/MM"),
                MaThe = string.IsNullOrEmpty(p.TheNfcId) ? "---" : p.TheNfcId,
                AnhVao = p.AnhVao
            }).ToList();

            this.Invoke(() =>
            {
                foreach (var item in items)
                {
                    _danhSachLichSuVao.Add(item);
                }
                CauHinhCotDgvVao();
            });
        }
        catch { }
        finally
        {
            _dangTaiThemVao = false;
        }
    }

    private void KiemTraVaTaiThemVao()
    {
        if (_dangTaiThemVao || _hetDuLieuVao || dgvLichSuVao.Rows.Count == 0) return;

        try
        {
            int visibleRows = dgvLichSuVao.DisplayedRowCount(false);
            int firstVisibleRow = dgvLichSuVao.FirstDisplayedScrollingRowIndex;
            if (firstVisibleRow < 0) return;

            // Khi người dùng cuộn đến gần cuối (còn cách dòng cuối cùng <= 3 hàng)
            if (firstVisibleRow + visibleRows >= dgvLichSuVao.Rows.Count - 3)
            {
                _ = TaiLichSuVao(lamMoi: false);
            }
        }
        catch { }
    }

    private void ThemVaoDauLichSuVao(LichSuXeVaoModel item)
    {
        this.Invoke(() =>
        {
            _danhSachLichSuVao.Insert(0, item);
            CauHinhCotDgvVao();
            if (dgvLichSuVao.Rows.Count > 0 && dgvLichSuVao.FirstDisplayedScrollingRowIndex <= 1)
            {
                dgvLichSuVao.FirstDisplayedScrollingRowIndex = 0;
            }
        });
    }

    #endregion
}
