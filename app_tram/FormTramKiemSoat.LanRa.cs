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
/// Phần mở rộng (Partial Class) quản lý toàn bộ luồng xử lý nghiệp vụ LÀN RA (Check - Out).
/// </summary>
public partial class FormTramKiemSoat
{
    #region --- NGHIỆP VỤ & SỰ KIỆN LÀN RA (CHECK - OUT) ---

    private readonly BindingList<LichSuXeRaModel> _danhSachLichSuRa = new();
    private bool _dangTaiThemRa = false;
    private bool _hetDuLieuRa = false;
    private bool _daCauHinhCotRa = false;
    private bool _chonChuyenKhoan = false;
    private const int SO_LUONG_TRANG_RA = 20;

    private void KhoiTaoSuKienLanRa()
    {
        txtBienSoRaDoiSoat.TextChanged += txtBienSoRaDoiSoat_TextChanged;
        btnGiaLapSaiBienSo.Click += btnGiaLapSaiBienSo_Click;
        picAnhXeVao.DoubleClick += (s, e) => XemAnhXeVaoPhongTo();

        btnTienMat.Click += (s, e) => ChonPhuongThucThanhToan(chuyenKhoan: false);
        btnChuyenKhoan.Click += (s, e) =>
        {
            ChonPhuongThucThanhToan(chuyenKhoan: true);
            MoFormQrChuyenKhoan();
        };
        CapNhatGiaoDienPhuongThucThanhToan();

        dgvLichSuRa.DataSource = _danhSachLichSuRa;
        CauHinhCotDgvRa();

        dgvLichSuRa.Scroll += (s, e) =>
        {
            if (e.ScrollOrientation == ScrollOrientation.VerticalScroll)
            {
                KiemTraVaTaiThemRa();
            }
        };

        dgvLichSuRa.MouseWheel += (s, e) =>
        {
            KiemTraVaTaiThemRa();
        };
    }

    private void CauHinhCotDgvRa()
    {
        if (_daCauHinhCotRa || dgvLichSuRa.Columns.Count == 0) return;
        if (dgvLichSuRa.Columns["BienSo"] is { } colBienSo) colBienSo.HeaderText = "Biển số";
        if (dgvLichSuRa.Columns["LoaiXe"] is { } colLoaiXe) colLoaiXe.HeaderText = "Loại xe";
        if (dgvLichSuRa.Columns["ThoiGianVao"] is { } colThoiGianVao) colThoiGianVao.HeaderText = "Giờ vào";
        if (dgvLichSuRa.Columns["ThoiGianRa"] is { } colThoiGianRa) colThoiGianRa.HeaderText = "Giờ ra";
        if (dgvLichSuRa.Columns["SoTien"] is { } colSoTien) colSoTien.HeaderText = "Tiền thu";
        if (dgvLichSuRa.Columns["MaThe"] is { } colMaThe) colMaThe.HeaderText = "Mã thẻ";
        if (dgvLichSuRa.Columns["AnhVao"] is { } colAnhVao) colAnhVao.Visible = false;
        _daCauHinhCotRa = true;
    }

    private void txtBienSoRaDoiSoat_TextChanged(object? sender, EventArgs e)
    {
        DanhGiaTrangThaiKhop();
    }

    private void btnGiaLapSaiBienSo_Click(object? sender, EventArgs e)
    {
        txtBienSoRaDoiSoat.Text = "29-X9 999.99";
        DanhGiaTrangThaiKhop();
    }

    private async Task TinhTienXeRa(string maThe)
    {
        try
        {
            // Chụp ảnh từ camera ra và phân tích biển số bằng AI tiền xử lý chuyên sâu
            Bitmap? snapshotRa = null;
            lock (_frameLock)
            {
                if (_latestCleanFrame != null)
                {
                    snapshotRa = (Bitmap)_latestCleanFrame.Clone();
                }
            }

            if (snapshotRa != null && _plateScanner != null)
            {
                Rectangle? hintRa = (_liveTracker != null && _liveTracker.LastDetectedRect != Rectangle.Empty)
                    ? _liveTracker.LastDetectedRect
                    : null;

                await Task.Run(() =>
                {
                    try
                    {
                        var resRa = _plateScanner.ScanWithAdvancedPreprocessing(snapshotRa, hintRa);
                        if (resRa != null && !string.IsNullOrWhiteSpace(resRa.PlateText) && resRa.PlateText != "(Không nhận diện được)")
                        {
                            this.BeginInvoke(() =>
                            {
                                txtBienSoRaDoiSoat.Text = resRa.PlateText;
                            });
                        }
                    }
                    catch { }
                    finally
                    {
                        snapshotRa.Dispose();
                    }
                });
            }

            var ketQua = await _dbService.TinhTienXeRa(new YeuCauXeRaDto
            {
                MaTheNfc = maThe,
                BienSoQuetRa = txtBienSoRaDoiSoat.Text.Trim()
            });

            _ketQuaTinhTienHienTai = ketQua;
            ChonPhuongThucThanhToan(chuyenKhoan: false);

            if (ketQua != null)
            {
                // Hiển thị ảnh lúc xe vào lên ô đối soát
                HienThiAnhXeVaoDoiSoat(ketQua.AnhVao, ketQua.BienSo, ketQua.ThoiGianVao);

                lblBienSoDoiSoat.Text = ketQua.BienSo;
                lblGioVaoDoiSoat.Text = $"Vào: {ketQua.ThoiGianVao.ToLocalTime():HH:mm:ss dd/MM}";

                // Mặc định camera ra quét đúng xe vừa vào nếu ô biển số còn trống
                if (string.IsNullOrWhiteSpace(txtBienSoRaDoiSoat.Text))
                {
                    txtBienSoRaDoiSoat.Text = ketQua.BienSo;
                }
                lblGioRaDoiSoat.Text = $"Ra: {ketQua.ThoiGianRa.ToLocalTime():HH:mm:ss dd/MM}";

                if (ketQua.LaVeThang)
                {
                    lblChiTietThoiGian.Text = $"{ketQua.ThongTinVeThang} • Thời gian gửi: {ketQua.TongSoGio} giờ";
                    lblSoTienThu.Text = "0 đ (VÉ THÁNG)";
                    lblSoTienThu.ForeColor = Color.FromArgb(52, 211, 153);
                }
                else
                {
                    lblChiTietThoiGian.Text = $"Loại: {ketQua.TenLoaiXe} • Thời gian gửi: {ketQua.TongSoGio} giờ";
                    if (!string.IsNullOrEmpty(ketQua.ThongTinVeThang))
                    {
                        lblChiTietThoiGian.Text += $" • {ketQua.ThongTinVeThang}";
                    }
                    lblSoTienThu.Text = $"{ketQua.SoTien:N0} đ";
                    lblSoTienThu.ForeColor = Color.FromArgb(251, 191, 36);
                }

                // Thực hiện đối soát biển số: BÁO XANH hoặc BÁO ĐỎ
                DanhGiaTrangThaiKhop();
            }
            else
            {
                _ketQuaTinhTienHienTai = null;
                VoHieuHoaNutChoXeRa();
            }
        }
        catch (Exception ex)
        {
            _ketQuaTinhTienHienTai = null;
            VoHieuHoaNutChoXeRa();
            HienThongBaoRa($"❌ {ex.Message}", false);
        }
    }

    private void DanhGiaTrangThaiKhop()
    {
        if (_ketQuaTinhTienHienTai == null)
        {
            VoHieuHoaNutChoXeRa();
            return;
        }

        var bienSoGoc = _ketQuaTinhTienHienTai.BienSo.Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");
        var bienSoRa = (txtBienSoRaDoiSoat.Text ?? "").Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");

        bool khop = !string.IsNullOrEmpty(bienSoRa) && (bienSoGoc == bienSoRa);

        if (khop)
        {
            if (_ketQuaTinhTienHienTai.LaVeThang)
            {
                // BÁO XANH: Trùng khớp tuyệt đối & Vé tháng còn hạn
                lblTrangThaiKhop.BackColor = Color.FromArgb(6, 78, 59);
                lblTrangThaiKhop.ForeColor = Color.FromArgb(52, 211, 153);
                lblTrangThaiKhop.Text = "🟢 TRÙNG KHỚP TUYỆT ĐỐI • VÉ THÁNG HỢP LỆ (0 ĐỒNG)";

                btnChoXeRa.Enabled = true;
                btnChoXeRa.BackColor = Color.FromArgb(5, 150, 105);
                btnChoXeRa.ForeColor = Color.White;
                btnChoXeRa.Cursor = Cursors.Hand;
                btnChoXeRa.Text = "🎟️ XÁC NHẬN CHO XE RA (MIỄN PHÍ VÉ THÁNG - Enter / F9)";

                HienThongBaoHeThong($"🟢 BIỂN SỐ TRÙNG KHỚP [{bienSoGoc}] • VÉ THÁNG HỢP LỆ (0 đ) • SẴN SÀNG CHO XE RA", LoaiThongBao.ThanhCong);
            }
            else if (!string.IsNullOrEmpty(_ketQuaTinhTienHienTai.ThongTinVeThang) && _ketQuaTinhTienHienTai.ThongTinVeThang.Contains("⚠️"))
            {
                // BÁO VÀNG / CAM: Thẻ vé tháng nhưng không đúng xe HOẶC vé tháng hết hạn -> Vẫn thu tiền vé vãng lai & Cảnh báo rõ ràng
                lblTrangThaiKhop.BackColor = Color.FromArgb(120, 53, 15);
                lblTrangThaiKhop.ForeColor = Color.FromArgb(254, 240, 138);
                lblTrangThaiKhop.Text = $"{_ketQuaTinhTienHienTai.ThongTinVeThang} • TIỀN PHÍ: {_ketQuaTinhTienHienTai.SoTien:N0} đ";

                btnChoXeRa.Enabled = true;
                btnChoXeRa.BackColor = Color.FromArgb(217, 119, 6);
                btnChoXeRa.ForeColor = Color.White;
                btnChoXeRa.Cursor = Cursors.Hand;
                btnChoXeRa.Text = $"💰 XÁC NHẬN THU {_ketQuaTinhTienHienTai.SoTien:N0} đ & CHO XE RA (Enter / F9)";

                HienThongBaoHeThong($"{_ketQuaTinhTienHienTai.ThongTinVeThang} • TIỀN PHÍ CẦN THU: {_ketQuaTinhTienHienTai.SoTien:N0} đ", LoaiThongBao.CanhBao);
            }
            else
            {
                // BÁO XANH: Vé vãng lai hợp lệ
                lblTrangThaiKhop.BackColor = Color.FromArgb(6, 78, 59);
                lblTrangThaiKhop.ForeColor = Color.FromArgb(52, 211, 153);
                lblTrangThaiKhop.Text = "🟢 TRÙNG KHỚP TUYỆT ĐỐI • HỢP LỆ CHO XE RA";

                btnChoXeRa.Enabled = true;
                btnChoXeRa.BackColor = Color.FromArgb(5, 150, 105);
                btnChoXeRa.ForeColor = Color.White;
                btnChoXeRa.Cursor = Cursors.Hand;
                btnChoXeRa.Text = $"💰 XÁC NHẬN THU {_ketQuaTinhTienHienTai.SoTien:N0} đ & CHO XE RA (Enter / F9)";

                HienThongBaoHeThong($"🟢 BIỂN SỐ TRÙNG KHỚP [{bienSoGoc}] • TIỀN PHÍ: {_ketQuaTinhTienHienTai.SoTien:N0} đ • SẴN SÀNG CHO XE RA", LoaiThongBao.ThanhCong);
            }
        }
        else
        {
            // BÁO ĐỎ: Biển số xe không trùng khớp -> Cảnh báo nguy hiểm
            lblTrangThaiKhop.BackColor = Color.FromArgb(127, 29, 29);
            lblTrangThaiKhop.ForeColor = Color.FromArgb(252, 165, 165);
            lblTrangThaiKhop.Text = "🔴 CẢNH BÁO NGUY HIỂM: BIỂN SỐ CAMERA RA KHÁC PHIẾU!";
            VoHieuHoaNutChoXeRa();

            HienThongBaoHeThong($"🔴 CẢNH BÁO NGUY HIỂM: BIỂN SỐ CAMERA [{bienSoRa}] KHÁC PHIẾU GỬI [{bienSoGoc}]! VUI LÒNG KIỂM TRA LẠI!", LoaiThongBao.Loi);
        }
    }

    private async void btnChoXeRa_Click(object? sender, EventArgs e)
    {
        if (_ketQuaTinhTienHienTai == null)
        {
            VoHieuHoaNutChoXeRa();
            HienThongBaoRa("⚠️ Không có phiếu xe hợp lệ để cho ra!", false);
            return;
        }

        var maThe = txtMaTheNfcRa.Text.Trim();
        if (string.IsNullOrWhiteSpace(maThe))
        {
            VoHieuHoaNutChoXeRa();
            HienThongBaoRa("Vui lòng áp thẻ NFC xe ra!", false);
            return;
        }

        try
        {
            VoHieuHoaNutChoXeRa();

            var ketQua = await _dbService.XuLyXeRa(new YeuCauXeRaDto
            {
                MaTheNfc = maThe,
                BienSoQuetRa = txtBienSoRaDoiSoat.Text.Trim().ToUpper(),
                NhanVienRaId = NhanVienHienTai?.Id
            });

            string phiThongBao = (_ketQuaTinhTienHienTai?.LaVeThang == true)
                ? "0 đ (VÉ THÁNG)"
                : $"{ketQua?.SoTien:N0} đ";
            HienThongBaoRa($"✅ Đã hoàn tất: {phiThongBao} • Cho xe ra thành công!", true);

            // Reset form làn ra
            txtMaTheNfcRa.Text = "";
            lblBienSoDoiSoat.Text = "---";
            txtBienSoRaDoiSoat.Text = "";
            lblGioVaoDoiSoat.Text = "Vào: ---";
            lblGioRaDoiSoat.Text = "Ra: ---";
            lblSoTienThu.Text = "0 đ";
            lblSoTienThu.ForeColor = Color.FromArgb(251, 191, 36);
            lblChiTietThoiGian.Text = "Thời gian gửi: ---";

            var ketQuaTinhTien = _ketQuaTinhTienHienTai;
            _ketQuaTinhTienHienTai = null;
            ChonPhuongThucThanhToan(chuyenKhoan: false);
            VoHieuHoaNutChoXeRa();

            lblTrangThaiKhop.Text = "Đang chờ áp thẻ NFC để đối soát...";
            lblTrangThaiKhop.BackColor = Color.FromArgb(30, 41, 59);
            lblTrangThaiKhop.ForeColor = Color.FromArgb(148, 163, 184);

            DatAnhVaoMacDinhCho();

            if (ketQuaTinhTien != null)
            {
                ThemVaoDauLichSuRa(new LichSuXeRaModel
                {
                    BienSo = ketQuaTinhTien.BienSo,
                    LoaiXe = ketQuaTinhTien.TenLoaiXe ?? "Xe máy",
                    ThoiGianVao = ketQuaTinhTien.ThoiGianVao.ToLocalTime().ToString("HH:mm:ss dd/MM"),
                    ThoiGianRa = DateTime.Now.ToString("HH:mm:ss dd/MM"),
                    SoTien = ketQuaTinhTien.LaVeThang ? "0 đ (VÉ THÁNG)" : $"{ketQua?.SoTien:N0} đ",
                    MaThe = maThe,
                    AnhVao = ketQuaTinhTien.AnhVao
                });
            }
            else
            {
                await TaiLichSuRa(lamMoi: true);
            }
            await CapNhatThongKe();
        }
        catch (Exception ex)
        {
            HienThongBaoRa($"❌ Lỗi: {ex.Message}", false);
        }
        finally
        {
            if (_ketQuaTinhTienHienTai == null)
            {
                VoHieuHoaNutChoXeRa();
            }
            else
            {
                btnChoXeRa.Enabled = true;
            }
        }
    }

    private void ChonPhuongThucThanhToan(bool chuyenKhoan)
    {
        _chonChuyenKhoan = chuyenKhoan;
        CapNhatGiaoDienPhuongThucThanhToan();
    }

    /// <summary>
    /// Cập nhật màu sắc dịu mắt, độ tương phản cao giữa Tiền mặt và Chuyển khoản (QR)
    /// </summary>
    private void CapNhatGiaoDienPhuongThucThanhToan()
    {
        if (!_chonChuyenKhoan)
        {
            btnTienMat.Text = "✓ 💵 Tiền mặt";
            btnTienMat.BackColor = Color.FromArgb(6, 95, 70);
            btnTienMat.ForeColor = Color.FromArgb(236, 253, 245);
            btnTienMat.FlatAppearance.BorderColor = Color.FromArgb(16, 185, 129);
            btnTienMat.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
            btnTienMat.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 78, 59);

            btnChuyenKhoan.Text = "🏦 Chuyển khoản (QR)";
            btnChuyenKhoan.BackColor = Color.FromArgb(30, 41, 59);
            btnChuyenKhoan.ForeColor = Color.FromArgb(148, 163, 184);
            btnChuyenKhoan.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            btnChuyenKhoan.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnChuyenKhoan.FlatAppearance.MouseDownBackColor = Color.FromArgb(12, 74, 110);
        }
        else
        {
            btnChuyenKhoan.Text = "✓ 🏦 Chuyển khoản (QR)";
            btnChuyenKhoan.BackColor = Color.FromArgb(12, 74, 110);
            btnChuyenKhoan.ForeColor = Color.FromArgb(240, 249, 255);
            btnChuyenKhoan.FlatAppearance.BorderColor = Color.FromArgb(56, 189, 248);
            btnChuyenKhoan.FlatAppearance.MouseOverBackColor = Color.FromArgb(7, 89, 133);
            btnChuyenKhoan.FlatAppearance.MouseDownBackColor = Color.FromArgb(8, 47, 73);

            btnTienMat.Text = "💵 Tiền mặt";
            btnTienMat.BackColor = Color.FromArgb(30, 41, 59);
            btnTienMat.ForeColor = Color.FromArgb(148, 163, 184);
            btnTienMat.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            btnTienMat.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnTienMat.FlatAppearance.MouseDownBackColor = Color.FromArgb(6, 95, 70);
        }
    }

    private void MoFormQrChuyenKhoan()
    {
        _cauHinh = CauHinhCamera.TaiCauHinh();
        if (string.IsNullOrWhiteSpace(_cauHinh.SoTaiKhoan) || string.IsNullOrWhiteSpace(_cauHinh.NganHangBin))
        {
            MessageBox.Show(
                "Chưa cấu hình tài khoản ngân hàng nhận chuyển khoản!\nVui lòng vào [⚙️ Cài đặt → 🏦 Tài khoản ngân hàng] để thiết lập Số tài khoản.",
                "Chưa có tài khoản ngân hàng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            ChonPhuongThucThanhToan(chuyenKhoan: false);
            return;
        }

        decimal soTien = (_ketQuaTinhTienHienTai != null && !_ketQuaTinhTienHienTai.LaVeThang)
            ? _ketQuaTinhTienHienTai.SoTien
            : 0;
        string? bienSo = _ketQuaTinhTienHienTai?.BienSo;
        string noiDung = string.IsNullOrWhiteSpace(bienSo)
            ? "THANH TOAN GUI XE"
            : $"GUI XE {bienSo}";
        bool choPhepXacNhan = _ketQuaTinhTienHienTai != null && btnChoXeRa.Enabled;

        using var frmQr = new FormThanhToanQr(
            _cauHinh.NganHangTen,
            _cauHinh.NganHangBin,
            _cauHinh.SoTaiKhoan,
            _cauHinh.TenChuTaiKhoan,
            soTien,
            noiDung,
            bienSo,
            choPhepXacNhan);

        if (frmQr.ShowDialog(this) == DialogResult.Yes && btnChoXeRa.Enabled && _ketQuaTinhTienHienTai != null)
        {
            btnChoXeRa_Click(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Vô hiệu hóa nút Xác nhận thu tiền & Cho xe ra khi chưa có phiếu gửi hoặc khi có lỗi
    /// </summary>
    private void VoHieuHoaNutChoXeRa()
    {
        btnChoXeRa.Enabled = false;
        btnChoXeRa.BackColor = Color.FromArgb(51, 65, 85);
        btnChoXeRa.ForeColor = Color.FromArgb(148, 163, 184);
        btnChoXeRa.Cursor = Cursors.No;
        btnChoXeRa.Text = "🔒 XÁC NHẬN CHO XE RA (Enter / F9)";
    }

    private void HienThongBaoRa(string thongBao, LoaiThongBao loai = LoaiThongBao.BinhThuong)
    {
        lblThongBaoRa.Visible = true;
        lblThongBaoRa.Text = thongBao;

        switch (loai)
        {
            case LoaiThongBao.ThanhCong:
                lblThongBaoRa.BackColor = Color.FromArgb(6, 78, 59);
                lblThongBaoRa.ForeColor = Color.FromArgb(52, 211, 153);
                break;
            case LoaiThongBao.CanhBao:
                lblThongBaoRa.BackColor = Color.FromArgb(120, 53, 15);
                lblThongBaoRa.ForeColor = Color.FromArgb(254, 240, 138);
                break;
            case LoaiThongBao.Loi:
                lblThongBaoRa.BackColor = Color.FromArgb(127, 29, 29);
                lblThongBaoRa.ForeColor = Color.FromArgb(254, 202, 202);
                break;
            default: // BinhThuong
                lblThongBaoRa.BackColor = Color.FromArgb(30, 41, 59);
                lblThongBaoRa.ForeColor = Color.FromArgb(148, 163, 184);
                break;
        }

        // Hiển thị đồng thời lên dải thông báo hệ thống trên cùng
        HienThongBaoHeThong(thongBao, loai);
    }

    private void HienThongBaoRa(string thongBao, bool thanhCong)
    {
        if (thanhCong)
        {
            HienThongBaoRa(thongBao, LoaiThongBao.ThanhCong);
        }
        else if (thongBao.StartsWith("Trạng thái") || thongBao.StartsWith("ℹ️"))
        {
            HienThongBaoRa(thongBao, LoaiThongBao.BinhThuong);
        }
        else if (thongBao.StartsWith("⚠️") || thongBao.StartsWith("Vui lòng") || thongBao.StartsWith("⏳"))
        {
            HienThongBaoRa(thongBao, LoaiThongBao.CanhBao);
        }
        else
        {
            HienThongBaoRa(thongBao, LoaiThongBao.Loi);
        }
    }

    private async Task TaiLichSuRa(bool lamMoi = false)
    {
        if (_dangTaiThemRa) return;

        if (lamMoi)
        {
            _hetDuLieuRa = false;
            this.Invoke(() => _danhSachLichSuRa.Clear());
        }

        if (_hetDuLieuRa) return;

        _dangTaiThemRa = true;
        try
        {
            int boQua = _danhSachLichSuRa.Count;
            var danhSach = await _dbService.LayDanhSachXeRaGanDay(boQua, SO_LUONG_TRANG_RA);
            if (this.IsDisposed) return;

            if (danhSach.Count < SO_LUONG_TRANG_RA)
            {
                _hetDuLieuRa = true;
            }

            var items = danhSach.Select(p => new LichSuXeRaModel
            {
                BienSo = p.BienSo,
                LoaiXe = p.LoaiXe?.TenLoaiXe ?? "Xe máy",
                ThoiGianVao = p.ThoiGianVao.ToLocalTime().ToString("HH:mm:ss"),
                ThoiGianRa = p.ThoiGianRa?.ToLocalTime().ToString("HH:mm:ss dd/MM") ?? "---",
                SoTien = p.SoTien.ToString("N0") + " đ",
                MaThe = string.IsNullOrEmpty(p.TheNfcId) ? "---" : p.TheNfcId,
                AnhVao = p.AnhVao
            }).ToList();

            this.Invoke(() =>
            {
                foreach (var item in items)
                {
                    _danhSachLichSuRa.Add(item);
                }
                CauHinhCotDgvRa();
            });
        }
        catch { }
        finally
        {
            _dangTaiThemRa = false;
        }
    }

    private void KiemTraVaTaiThemRa()
    {
        if (_dangTaiThemRa || _hetDuLieuRa || dgvLichSuRa.Rows.Count == 0) return;

        try
        {
            int visibleRows = dgvLichSuRa.DisplayedRowCount(false);
            int firstVisibleRow = dgvLichSuRa.FirstDisplayedScrollingRowIndex;
            if (firstVisibleRow < 0) return;

            // Khi người dùng cuộn đến gần cuối (còn cách dòng cuối cùng <= 3 hàng)
            if (firstVisibleRow + visibleRows >= dgvLichSuRa.Rows.Count - 3)
            {
                _ = TaiLichSuRa(lamMoi: false);
            }
        }
        catch { }
    }

    private void ThemVaoDauLichSuRa(LichSuXeRaModel item)
    {
        this.Invoke(() =>
        {
            _danhSachLichSuRa.Insert(0, item);
            CauHinhCotDgvRa();
            if (dgvLichSuRa.Rows.Count > 0 && dgvLichSuRa.FirstDisplayedScrollingRowIndex <= 1)
            {
                dgvLichSuRa.FirstDisplayedScrollingRowIndex = 0;
            }
        });
    }

    /// <summary>
    /// Xử lý sự cố khách hàng báo mất thẻ tại Làn Ra (Phím F8)
    /// </summary>
    public async Task MoGiaoDienXuLyMatTheAsync()
    {
        try
        {
            using var formPrompt = new Form
            {
                Text = "Xử Lý Sự Cố Mất Thẻ NFC (Phím F8)",
                Width = 520,
                Height = 350,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White
            };

            var lblHeader = new Label
            {
                Text = "⚠️ QUY TRÌNH XỬ LÝ KHÁCH BÁO MẤT THẺ VÉ LƯỢT",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(251, 191, 36),
                Dock = DockStyle.Top,
                Height = 35,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblBienSo = new Label { Text = "Nhập Biển Số Xe Cần Tìm:", Top = 45, Left = 25, Width = 200, ForeColor = Color.FromArgb(148, 163, 184) };
            var txtBienSo = new TextBox { Top = 70, Left = 25, Width = 450, Font = new Font("Segoe UI", 12, FontStyle.Bold), CharacterCasing = CharacterCasing.Upper, BackColor = Color.FromArgb(30, 41, 59), ForeColor = Color.White };

            var lblPhi = new Label { Text = "Phí Đền Bù Mất Thẻ (VNĐ):", Top = 115, Left = 25, Width = 200, ForeColor = Color.FromArgb(148, 163, 184) };
            var txtPhi = new TextBox { Text = "50000", Top = 140, Left = 25, Width = 450, Font = new Font("Segoe UI", 12, FontStyle.Bold), BackColor = Color.FromArgb(30, 41, 59), ForeColor = Color.FromArgb(52, 211, 153) };

            var lblGhiChu = new Label { Text = "Ghi Chú Xác Minh (CCCD / Giấy tờ xe):", Top = 180, Left = 25, Width = 300, ForeColor = Color.FromArgb(148, 163, 184) };
            var txtGhiChu = new TextBox { Top = 205, Left = 25, Width = 450, BackColor = Color.FromArgb(30, 41, 59), ForeColor = Color.White };

            var btnXacNhan = new Button
            {
                Text = "🔍 Tìm Kiếm & Xác Nhận Cho Xe Ra",
                Top = 250,
                Left = 110,
                Width = 240,
                Height = 38,
                BackColor = Color.FromArgb(217, 119, 6),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var btnHuy = new Button
            {
                Text = "Hủy Bỏ",
                Top = 250,
                Left = 360,
                Width = 115,
                Height = 38,
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnHuy.Click += (s, e) => formPrompt.DialogResult = DialogResult.Cancel;
            btnXacNhan.Click += async (s, e) =>
            {
                var bs = txtBienSo.Text.Trim();
                if (string.IsNullOrWhiteSpace(bs))
                {
                    MessageBox.Show("Vui lòng nhập biển số xe để tìm kiếm!", "Thông Báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var danhSach = await _dbService.LayDanhSachXeDangGuiAsync(bs);
                if (danhSach.Count == 0)
                {
                    MessageBox.Show($"Không tìm thấy xe nào có biển số [{bs}] đang gửi trong bãi!", "Không Tìm Thấy", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var phien = danhSach[0];
                decimal.TryParse(txtPhi.Text, out var phiDenBu);
                if (phiDenBu <= 0) phiDenBu = 50000;

                var gioVaoStr = phien.ThoiGianVao.ToLocalTime().ToString("HH:mm dd/MM/yyyy");
                var xacNhan = MessageBox.Show(
                    $"Đã tìm thấy xe đang gửi:\n" +
                    $"- Biển số: {phien.BienSo}\n" +
                    $"- Loại xe: {phien.LoaiXe?.TenLoaiXe ?? "Không xác định"}\n" +
                    $"- Thời gian vào: {gioVaoStr}\n" +
                    $"- Mã thẻ bị mất: {phien.TheNfcId}\n" +
                    $"- Phí đền bù thẻ: {phiDenBu:N0} đ\n\n" +
                    $"Xác nhận thu tiền đền bù, khóa thẻ cũ và mở Barie cho xe ra?",
                    "Xác Nhận Xử Lý Mất Thẻ",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (xacNhan == DialogResult.Yes)
                {
                    var kq = await _dbService.XuLyMatTheAsync(phien.Id, phiDenBu, txtGhiChu.Text.Trim(), NhanVienHienTai?.Id);
                    HienThongBaoRa($"✅ {kq.ThongBao}", true);
                    HienThongBaoHeThong($"✅ Đã xử lý sự cố mất thẻ cho xe [{phien.BienSo}]. Thu tổng cộng: {kq.SoTien:N0}đ", LoaiThongBao.ThanhCong);
                    await TaiLichSuRa(lamMoi: true);
                    await CapNhatThongKe();
                    formPrompt.DialogResult = DialogResult.OK;
                }
            };

            formPrompt.Controls.Add(lblHeader);
            formPrompt.Controls.Add(lblBienSo);
            formPrompt.Controls.Add(txtBienSo);
            formPrompt.Controls.Add(lblPhi);
            formPrompt.Controls.Add(txtPhi);
            formPrompt.Controls.Add(lblGhiChu);
            formPrompt.Controls.Add(txtGhiChu);
            formPrompt.Controls.Add(btnXacNhan);
            formPrompt.Controls.Add(btnHuy);

            formPrompt.ShowDialog(this);
        }
        catch (Exception ex)
        {
            HienThongBaoRa($"❌ Lỗi xử lý mất thẻ: {ex.Message}", false);
        }
    }

    /// <summary>
    /// Đặt ảnh xe lúc vào về trạng thái chờ áp thẻ NFC mặc định
    /// </summary>
    public void DatAnhVaoMacDinhCho()
    {
        if (this.InvokeRequired)
        {
            this.BeginInvoke(new Action(DatAnhVaoMacDinhCho));
            return;
        }

        lblBadgeAnhVao.Text = "📸 ẢNH CHỤP LÚC XE VÀO (ĐỐI SOÁT)";
        lblBadgeAnhVao.ForeColor = Color.FromArgb(96, 165, 250);
        picAnhXeVao.Image?.Dispose();
        picAnhXeVao.Image = app_tram.Services.HinhAnhXeHelper.TaoAnhPlaceholder(
            picAnhXeVao.Width > 0 ? picAnhXeVao.Width : 400,
            picAnhXeVao.Height > 0 ? picAnhXeVao.Height : 200,
            "CHƯA ÁP THẺ NFC\n(Vui lòng áp thẻ NFC để đối soát ảnh xe lúc vào)");
    }

    /// <summary>
    /// Hiển thị ảnh chụp lúc xe vào lên PictureBox làn ra để bảo vệ đối soát trực quan
    /// </summary>
    public void HienThiAnhXeVaoDoiSoat(string? duongDanAnhVao, string bienSo, DateTime thoiGianVao)
    {
        if (this.InvokeRequired)
        {
            this.BeginInvoke(new Action(() => HienThiAnhXeVaoDoiSoat(duongDanAnhVao, bienSo, thoiGianVao)));
            return;
        }

        var duongDanDayDu = app_tram.Services.HinhAnhXeHelper.LayDuongDanTuyetDoi(duongDanAnhVao);
        if (!string.IsNullOrEmpty(duongDanDayDu) && System.IO.File.Exists(duongDanDayDu))
        {
            var img = app_tram.Services.HinhAnhXeHelper.TaiAnhKhongKhoaFile(duongDanDayDu);
            if (img != null)
            {
                picAnhXeVao.Image?.Dispose();
                picAnhXeVao.Image = img;
                lblBadgeAnhVao.Text = $"📸 ẢNH LÚC VÀO • {thoiGianVao.ToLocalTime():HH:mm dd/MM} • [{bienSo}] (Nhấp đúp để phóng to)";
                lblBadgeAnhVao.ForeColor = Color.FromArgb(52, 211, 153);
                return;
            }
        }

        // Nếu chưa có file ảnh lưu hoặc phiên gửi cũ
        picAnhXeVao.Image?.Dispose();
        string thongBao = string.IsNullOrEmpty(duongDanAnhVao)
            ? $"LƯỢT GỬI CHƯA CÓ DỮ LIỆU ẢNH LÚC VÀO\n[{bienSo}]"
            : $"KHÔNG TÌM THẤY FILE ẢNH\n[{bienSo}]";

        picAnhXeVao.Image = app_tram.Services.HinhAnhXeHelper.TaoAnhPlaceholder(
            picAnhXeVao.Width > 0 ? picAnhXeVao.Width : 400,
            picAnhXeVao.Height > 0 ? picAnhXeVao.Height : 200,
            thongBao);
        lblBadgeAnhVao.Text = $"📸 ẢNH CHỤP LÚC XE VÀO: [Chưa có file ảnh]";
        lblBadgeAnhVao.ForeColor = Color.FromArgb(248, 113, 113);
    }

    /// <summary>
    /// Phóng to ảnh chụp lúc vào ra cửa sổ popup riêng để kiểm tra kỹ chi tiết xe / biển số
    /// </summary>
    private void XemAnhXeVaoPhongTo()
    {
        if (picAnhXeVao.Image == null) return;
        try
        {
            using var formZoom = new Form
            {
                Text = "🔍 Xem Chi Tiết - Ảnh Chụp Phương Tiện Lúc Vào (Check-In)",
                Size = new Size(960, 680),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(15, 23, 42),
                MinimizeBox = false,
                ShowIcon = false
            };
            var picBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                Image = (Image)picAnhXeVao.Image.Clone(),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Black
            };
            var btnDong = new Button
            {
                Text = "Đóng (ESC)",
                Dock = DockStyle.Bottom,
                Height = 40,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            btnDong.Click += (s, e) => formZoom.Close();
            formZoom.KeyPreview = true;
            formZoom.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) formZoom.Close(); };
            formZoom.Controls.Add(picBox);
            formZoom.Controls.Add(btnDong);
            formZoom.ShowDialog(this);
        }
        catch { }
    }

    #endregion
}
