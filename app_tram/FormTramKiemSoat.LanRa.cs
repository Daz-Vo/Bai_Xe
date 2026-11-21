using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using app_tram.AI;
using WebAdmin.DTOs;

namespace app_tram;

/// <summary>
/// Phần mở rộng (Partial Class) quản lý toàn bộ luồng xử lý nghiệp vụ LÀN RA (Check - Out).
/// </summary>
public partial class FormTramKiemSoat
{
    #region --- NGHIỆP VỤ & SỰ KIỆN LÀN RA (CHECK - OUT) ---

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

            if (ketQua != null)
            {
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
        var bienSoRa = (txtBienSoRaDoiSoat.Text ?? "").Trim().ToUpper().Replace(".", "").Replace("-", "").Replace(" ", "");

        bool khop = !string.IsNullOrEmpty(bienSoRa) && (bienSoGoc == bienSoRa);

        if (khop)
        {
            // BÁO XANH: Trùng khớp tuyệt đối -> Hợp lệ cho xe ra
            lblTrangThaiKhop.BackColor = Color.FromArgb(6, 78, 59);
            lblTrangThaiKhop.ForeColor = Color.FromArgb(52, 211, 153);
            lblTrangThaiKhop.Text = _ketQuaTinhTienHienTai.LaVeThang
                ? "🟢 TRÙNG KHỚP TUYỆT ĐỐI • VÉ THÁNG (0 ĐỒNG)"
                : "🟢 TRÙNG KHỚP TUYỆT ĐỐI • HỢP LỆ CHO XE RA";
            btnChoXeRa.Enabled = true;
            btnChoXeRa.BackColor = Color.FromArgb(217, 119, 6);

            string phiHienThi = _ketQuaTinhTienHienTai.LaVeThang ? "0 đ (VÉ THÁNG)" : $"{_ketQuaTinhTienHienTai.SoTien:N0} đ";
            HienThongBaoHeThong($"🟢 BIỂN SỐ TRÙNG KHỚP [{bienSoGoc}] • TIỀN PHÍ: {phiHienThi} • SẴN SÀNG CHO XE RA", LoaiThongBao.ThanhCong);
        }
        else
        {
            // BÁO ĐỎ: Biển số xe không trùng khớp -> Cảnh báo nguy hiểm
            lblTrangThaiKhop.BackColor = Color.FromArgb(127, 29, 29);
            lblTrangThaiKhop.ForeColor = Color.FromArgb(252, 165, 165);
            lblTrangThaiKhop.Text = "🔴 CẢNH BÁO NGUY HIỂM: BIỂN SỐ CAMERA RA KHÁC PHIẾU!";
            btnChoXeRa.Enabled = false;
            btnChoXeRa.BackColor = Color.FromArgb(71, 85, 105);

            HienThongBaoHeThong($"🔴 CẢNH BÁO NGUY HIỂM: BIỂN SỐ CAMERA [{bienSoRa}] KHÁC PHIẾU GỬI [{bienSoGoc}]! VUI LÒNG KIỂM TRA LẠI!", LoaiThongBao.Loi);
        }
    }

    private async void btnChoXeRa_Click(object? sender, EventArgs e)
    {
        var maThe = txtMaTheNfcRa.Text.Trim();
        if (string.IsNullOrWhiteSpace(maThe))
        {
            HienThongBaoRa("Vui lòng áp thẻ NFC xe ra!", false);
            return;
        }

        try
        {
            btnChoXeRa.Enabled = false;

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
            _ketQuaTinhTienHienTai = null;

            lblTrangThaiKhop.Text = "Đang chờ áp thẻ NFC để đối soát...";
            lblTrangThaiKhop.BackColor = Color.FromArgb(30, 41, 59);
            lblTrangThaiKhop.ForeColor = Color.FromArgb(148, 163, 184);

            await TaiLichSuRa();
            await CapNhatThongKe();
        }
        catch (Exception ex)
        {
            HienThongBaoRa($"❌ Lỗi: {ex.Message}", false);
        }
        finally
        {
            btnChoXeRa.Enabled = true;
        }
    }

    private void HienThongBaoRa(string thongBao, bool thanhCong)
    {
        lblThongBaoRa.Visible = true;
        lblThongBaoRa.Text = thongBao;
        lblThongBaoRa.BackColor = Color.FromArgb(thanhCong ? 6 : 127, thanhCong ? 78 : 29, thanhCong ? 59 : 29);
        lblThongBaoRa.ForeColor = Color.FromArgb(thanhCong ? 52 : 252, thanhCong ? 211 : 165, thanhCong ? 153 : 165);

        // Hiển thị đồng thời lên dải thông báo hệ thống trên cùng
        HienThongBaoHeThong(thongBao, thanhCong ? LoaiThongBao.ThanhCong : LoaiThongBao.Loi);
    }

    private async Task TaiLichSuRa()
    {
        try
        {
            var danhSach = await _dbService.LayDanhSachXeRaGanDay(15);
            if (this.IsDisposed) return;

            var duLieu = danhSach.Select(p => new
            {
                BienSo = p.BienSo,
                LoaiXe = p.LoaiXe?.TenLoaiXe ?? "Xe máy",
                ThoiGianVao = p.ThoiGianVao.ToLocalTime().ToString("HH:mm:ss"),
                ThoiGianRa = p.ThoiGianRa?.ToLocalTime().ToString("HH:mm:ss dd/MM") ?? "---",
                SoTien = p.SoTien.ToString("N0") + " đ",
                MaThe = string.IsNullOrEmpty(p.TheNfcId) ? "---" : p.TheNfcId
            }).ToList();

            this.Invoke(() =>
            {
                dgvLichSuRa.DataSource = duLieu;
                if (dgvLichSuRa.Columns["BienSo"] is var colBienSo && colBienSo != null)
                    colBienSo.HeaderText = "Biển số";
                if (dgvLichSuRa.Columns["LoaiXe"] is var colLoaiXe && colLoaiXe != null)
                    colLoaiXe.HeaderText = "Loại xe";
                if (dgvLichSuRa.Columns["ThoiGianVao"] is var colThoiGianVao && colThoiGianVao != null)
                    colThoiGianVao.HeaderText = "Giờ vào";
                if (dgvLichSuRa.Columns["ThoiGianRa"] is var colThoiGianRa && colThoiGianRa != null)
                    colThoiGianRa.HeaderText = "Giờ ra";
                if (dgvLichSuRa.Columns["SoTien"] is var colSoTien && colSoTien != null)
                    colSoTien.HeaderText = "Tiền thu";
                if (dgvLichSuRa.Columns["MaThe"] is var colMaThe && colMaThe != null)
                    colMaThe.HeaderText = "Mã thẻ";
            });
        }
        catch { }
    }

    #endregion
}
