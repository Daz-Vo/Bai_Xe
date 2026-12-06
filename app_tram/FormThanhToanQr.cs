using System;
using System.Drawing;
using System.Windows.Forms;
using app_tram.Services;

namespace app_tram;

/// <summary>
/// Cửa sổ hiển thị mã QR chuyển khoản ngân hàng (chuẩn VietQR) tại Làn Ra hoặc Xem thử trong Cài đặt.
/// </summary>
public sealed class FormThanhToanQr : Form
{
    private readonly PictureBox _picQr;
    private Bitmap? _qrBitmap;

    public FormThanhToanQr(
        string nganHangTen,
        string nganHangBin,
        string soTaiKhoan,
        string? tenChuTaiKhoan,
        decimal soTien,
        string noiDungCk,
        string? bienSoXe = null,
        bool choPhepXacNhanChoXeRa = false)
    {
        Text = string.IsNullOrWhiteSpace(bienSoXe)
            ? "Thanh Toán Chuyển Khoản (VietQR)"
            : $"Thanh Toán Chuyển Khoản - Xe [{bienSoXe}]";
        ClientSize = new Size(500, 650);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(15, 23, 42);
        ForeColor = Color.White;
        KeyPreview = true;

        // ─── HEADER ───
        var pnlHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            BackColor = Color.FromArgb(28, 37, 65)
        };
        var lblTitle = new Label
        {
            Dock = DockStyle.Fill,
            Text = "🏦 QUÉT MÃ QR CHUYỂN KHOẢN (VIETQR)",
            Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(56, 189, 248),
            TextAlign = ContentAlignment.MiddleCenter
        };
        pnlHeader.Controls.Add(lblTitle);

        // ─── KHUNG MÃ QR ───
        var pnlQrBg = new Panel
        {
            Location = new Point(105, 72),
            Size = new Size(290, 290),
            BackColor = Color.White,
            Padding = new Padding(8)
        };
        _picQr = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.White
        };
        pnlQrBg.Controls.Add(_picQr);

        var lblQuetQr = new Label
        {
            Location = new Point(24, 368),
            Size = new Size(452, 22),
            Text = "📱 Mở App Ngân hàng bất kỳ và quét mã QR phía trên",
            Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
            ForeColor = Color.FromArgb(148, 163, 184),
            TextAlign = ContentAlignment.MiddleCenter
        };

        // ─── THÔNG TIN CHUYỂN KHOẢN ───
        var pnlInfo = new Panel
        {
            Location = new Point(24, 398),
            Size = new Size(452, 175),
            BackColor = Color.FromArgb(24, 33, 56),
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblNganHangLbl = TaoNhanTieuDe("Ngân hàng:", 14);
        var lblNganHangVal = TaoNhanGiaTri(nganHangTen, 14, Color.White, 10.5F, FontStyle.Bold);

        var lblStkLbl = TaoNhanTieuDe("Số tài khoản:", 46);
        var lblStkVal = new Label
        {
            Location = new Point(132, 44),
            Size = new Size(225, 24),
            Text = soTaiKhoan.Trim(),
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(56, 189, 248),
            TextAlign = ContentAlignment.MiddleLeft
        };
        var btnCopyStk = new Button
        {
            Location = new Point(362, 43),
            Size = new Size(76, 26),
            Text = "📋 Copy",
            BackColor = Color.FromArgb(51, 65, 85),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TabStop = false
        };
        btnCopyStk.FlatAppearance.BorderSize = 0;
        btnCopyStk.Click += (s, e) =>
        {
            try
            {
                Clipboard.SetText(soTaiKhoan.Trim());
                btnCopyStk.Text = "✓ Đã copy";
                btnCopyStk.BackColor = Color.FromArgb(5, 150, 105);
            }
            catch { }
        };

        var lblChuTkLbl = TaoNhanTieuDe("Chủ tài khoản:", 78);
        string chuTkHienThi = string.IsNullOrWhiteSpace(tenChuTaiKhoan) ? "---" : tenChuTaiKhoan.Trim().ToUpperInvariant();
        var lblChuTkVal = TaoNhanGiaTri(chuTkHienThi, 78, Color.FromArgb(226, 232, 240), 10.5F, FontStyle.Bold);

        var lblSoTienLbl = TaoNhanTieuDe("Số tiền thu:", 110);
        string soTienHienThi = soTien > 0 ? $"{soTien:N0} đ" : "Khách tự nhập (QR tĩnh)";
        var lblSoTienVal = TaoNhanGiaTri(
            soTienHienThi,
            108,
            soTien > 0 ? Color.FromArgb(251, 191, 36) : Color.FromArgb(148, 163, 184),
            soTien > 0 ? 14F : 10F,
            FontStyle.Bold);

        string noiDungSach = VietQrHelper.ChuanHoaNoiDungAscii(noiDungCk);
        if (string.IsNullOrWhiteSpace(noiDungSach)) noiDungSach = "THANH TOAN GUI XE";
        var lblNoiDungLbl = TaoNhanTieuDe("Nội dung CK:", 142);
        var lblNoiDungVal = TaoNhanGiaTri(noiDungSach, 142, Color.FromArgb(52, 211, 153), 10F, FontStyle.Bold);

        pnlInfo.Controls.AddRange(new Control[]
        {
            lblNganHangLbl, lblNganHangVal,
            lblStkLbl, lblStkVal, btnCopyStk,
            lblChuTkLbl, lblChuTkVal,
            lblSoTienLbl, lblSoTienVal,
            lblNoiDungLbl, lblNoiDungVal
        });

        // ─── FOOTER BUTTONS ───
        var pnlFooter = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 64,
            BackColor = Color.FromArgb(28, 37, 65)
        };

        if (choPhepXacNhanChoXeRa)
        {
            var btnXacNhan = new Button
            {
                Location = new Point(24, 12),
                Size = new Size(320, 40),
                Text = "✅ ĐÃ NHẬN TIỀN && CHO XE RA (Enter)",
                BackColor = Color.FromArgb(5, 150, 105),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnXacNhan.FlatAppearance.BorderSize = 0;
            btnXacNhan.Click += (s, e) =>
            {
                DialogResult = DialogResult.Yes;
                Close();
            };

            var btnDong = new Button
            {
                Location = new Point(356, 12),
                Size = new Size(120, 40),
                Text = "Đóng (ESC)",
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.FromArgb(226, 232, 240),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            pnlFooter.Controls.Add(btnXacNhan);
            pnlFooter.Controls.Add(btnDong);
        }
        else
        {
            var btnDong = new Button
            {
                Location = new Point(150, 12),
                Size = new Size(200, 40),
                Text = "Đóng (ESC)",
                BackColor = Color.FromArgb(51, 65, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            pnlFooter.Controls.Add(btnDong);
        }

        Controls.Add(pnlQrBg);
        Controls.Add(lblQuetQr);
        Controls.Add(pnlInfo);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);

        // Sinh mã QR VietQR
        try
        {
            string payload = VietQrHelper.TaoChuoiVietQr(nganHangBin, soTaiKhoan, soTien, noiDungSach);
            _qrBitmap = VietQrHelper.TaoAnhQrCode(payload, pixelPerModule: 8);
            _picQr.Image = _qrBitmap;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tạo mã QR: {ex.Message}", "Lỗi tạo QR", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
            else if (e.KeyCode == Keys.Enter && choPhepXacNhanChoXeRa)
            {
                DialogResult = DialogResult.Yes;
                Close();
            }
        };

        FormClosed += (s, e) =>
        {
            _picQr.Image = null;
            _qrBitmap?.Dispose();
            _qrBitmap = null;
        };
    }

    private static Label TaoNhanTieuDe(string text, int y) => new()
    {
        Location = new Point(14, y),
        Size = new Size(112, 22),
        Text = text,
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
        ForeColor = Color.FromArgb(148, 163, 184),
        TextAlign = ContentAlignment.MiddleLeft
    };

    private static Label TaoNhanGiaTri(string text, int y, Color color, float size, FontStyle style) => new()
    {
        Location = new Point(132, y),
        Size = new Size(306, 24),
        Text = text,
        Font = new Font("Segoe UI", size, style),
        ForeColor = color,
        TextAlign = ContentAlignment.MiddleLeft
    };
}
