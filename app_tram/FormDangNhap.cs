using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using app_tram.Services;
using WebAdmin.Entities;

namespace app_tram;

public partial class FormDangNhap : Form
{
    private readonly TramKiemSoatDbService _dbService = new();

    /// <summary>
    /// Thực thể người dùng đã đăng nhập thành công.
    /// </summary>
    public NguoiDung? NguoiDungDangNhap { get; private set; }

    public FormDangNhap()
    {
        InitializeComponent();

        // ═════════════════════════════════════════════════════════════════════════
        // CẤU HÌNH TEST NHANH (Khi phát hành app chỉ cần xóa hoặc sửa thành false)
        // ═════════════════════════════════════════════════════════════════════════
        CauHinhDangNhapMau(bat: true);
    }

    /// <summary>
    /// [DÀNH CHO TEST / DEBUG] Tự động điền tài khoản mẫu và tự động bấm đăng nhập để vào thẳng app.
    /// Khi phát hành app (Production), bạn chỉ cần xóa hàm này và dòng gọi ở Constructor.
    /// </summary>
    private void CauHinhDangNhapMau(bool bat = true)
    {
        if (!bat) return;

        txtTenDangNhap.Text = "nhanvien1";
        txtMatKhau.Text = "123456";

        // Tự động nhấn nút đăng nhập ngay khi form vừa mở
        this.Shown += async (s, e) =>
        {
            await Task.Delay(150);
            await ThucHienDangNhap();
        };
    }

    private void chkHienMatKhau_CheckedChanged(object? sender, EventArgs e)
    {
        txtMatKhau.PasswordChar = chkHienMatKhau.Checked ? '\0' : '●';
    }

    private async void btnDangNhap_Click(object? sender, EventArgs e)
    {
        await ThucHienDangNhap();
    }

    private async Task ThucHienDangNhap()
    {
        string tenDangNhap = txtTenDangNhap.Text.Trim();
        string matKhau = txtMatKhau.Text;

        if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
        {
            lblThongBao.ForeColor = Color.FromArgb(248, 113, 113);
            lblThongBao.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!";
            return;
        }

        btnDangNhap.Enabled = false;
        btnDangNhap.Text = "⏳ Đang kiểm tra...";
        lblThongBao.ForeColor = Color.FromArgb(251, 191, 36);
        lblThongBao.Text = "Đang xác thực thông tin tài khoản...";

        try
        {
            var (thanhCong, thongBao, nguoiDung) = await _dbService.DangNhapAsync(tenDangNhap, matKhau);

            if (thanhCong && nguoiDung != null)
            {
                NguoiDungDangNhap = nguoiDung;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                lblThongBao.ForeColor = Color.FromArgb(248, 113, 113);
                lblThongBao.Text = thongBao;
                txtMatKhau.SelectAll();
                txtMatKhau.Focus();
            }
        }
        catch (Exception ex)
        {
            lblThongBao.ForeColor = Color.FromArgb(248, 113, 113);
            lblThongBao.Text = $"Lỗi hệ thống: {ex.Message}";
        }
        finally
        {
            btnDangNhap.Enabled = true;
            btnDangNhap.Text = "🔑 ĐĂNG NHẬP VÀO CA TRỰC";
        }
    }

    private void btnThoat_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private async void txtTenDangNhap_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            txtMatKhau.Focus();
            txtMatKhau.SelectAll();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private async void txtMatKhau_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            await ThucHienDangNhap();
        }
    }
}
