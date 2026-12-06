namespace app_tram;

partial class FormTramKiemSoat
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        pnlTieuDe = new System.Windows.Forms.Panel();
        btnDangXuat = new System.Windows.Forms.Button();
        lblThongTinNhanVien = new System.Windows.Forms.Label();
        lblBadgeCheDoLan = new System.Windows.Forms.Label();
        btnCaiDatCamera = new System.Windows.Forms.Button();
        lblDongHo = new System.Windows.Forms.Label();
        lblTieuDe = new System.Windows.Forms.Label();
        lblIconLogo = new System.Windows.Forms.Label();
        pnlThongBaoHeThong = new System.Windows.Forms.Panel();
        lblThongBaoHeThong = new System.Windows.Forms.Label();
        tblKhuVucChinh = new System.Windows.Forms.TableLayoutPanel();
        pnlCameraContainer = new System.Windows.Forms.Panel();
        tblCameraSplit = new System.Windows.Forms.TableLayoutPanel();
        pnlCamLiveWrapper = new System.Windows.Forms.Panel();
        picCamera = new System.Windows.Forms.PictureBox();
        pnlCameraHeader = new System.Windows.Forms.Panel();
        lblLiveBadge = new System.Windows.Forms.Label();
        pnlAnhVaoWrapper = new System.Windows.Forms.Panel();
        picAnhXeVao = new System.Windows.Forms.PictureBox();
        pnlAnhVaoHeader = new System.Windows.Forms.Panel();
        lblBadgeAnhVao = new System.Windows.Forms.Label();
        pnlRightContainer = new System.Windows.Forms.Panel();
        pnlThaoTacVao = new System.Windows.Forms.Panel();
        dgvLichSuVao = new System.Windows.Forms.DataGridView();
        lblTieuDeLichSuVao = new System.Windows.Forms.Label();
        lblThongBaoVao = new System.Windows.Forms.Label();
        txtMaTheNfcVao = new app_tram.Controls.NoFocusTextBox();
        lblNhanTheNfcVao = new System.Windows.Forms.Label();
        pnlKhungBienSoVao = new System.Windows.Forms.Panel();
        txtBienSoVao = new app_tram.Controls.NoFocusTextBox();
        btnChupBienSoVao = new System.Windows.Forms.Button();
        btnXeKhongBienSoVao = new System.Windows.Forms.Button();
        lblNhanBienSoVao = new System.Windows.Forms.Label();
        pnlLoaiXe = new System.Windows.Forms.Panel();
        radXeDap = new System.Windows.Forms.RadioButton();
        radOTo = new System.Windows.Forms.RadioButton();
        radXeMay = new System.Windows.Forms.RadioButton();
        lblNhanLoaiXe = new System.Windows.Forms.Label();
        lblTieuDeVao = new System.Windows.Forms.Label();
        pnlThaoTacRa = new System.Windows.Forms.Panel();
        dgvLichSuRa = new System.Windows.Forms.DataGridView();
        lblTieuDeLichSuRa = new System.Windows.Forms.Label();
        lblThongBaoRa = new System.Windows.Forms.Label();
        btnChoXeRa = new System.Windows.Forms.Button();
        pnlPhuongThucThanhToan = new System.Windows.Forms.Panel();
        btnChuyenKhoan = new System.Windows.Forms.Button();
        btnTienMat = new System.Windows.Forms.Button();
        lblHinhThucThanhToan = new System.Windows.Forms.Label();
        pnlKhungTienPhi = new System.Windows.Forms.Panel();
        lblSoTienThu = new System.Windows.Forms.Label();
        lblChiTietThoiGian = new System.Windows.Forms.Label();
        lblNhanTienThu = new System.Windows.Forms.Label();
        pnlKhungDoiSoat = new System.Windows.Forms.Panel();
        lblTrangThaiKhop = new System.Windows.Forms.Label();
        btnGiaLapSaiBienSo = new System.Windows.Forms.Button();
        lblGioRaDoiSoat = new System.Windows.Forms.Label();
        txtBienSoRaDoiSoat = new app_tram.Controls.NoFocusTextBox();
        lblTieuDeCameraRa = new System.Windows.Forms.Label();
        lblGioVaoDoiSoat = new System.Windows.Forms.Label();
        lblBienSoDoiSoat = new System.Windows.Forms.Label();
        lblTieuDeBienSoGoc = new System.Windows.Forms.Label();
        txtMaTheNfcRa = new app_tram.Controls.NoFocusTextBox();
        lblNhanTheNfcRa = new System.Windows.Forms.Label();
        lblTieuDeRa = new System.Windows.Forms.Label();
        dongHoTimer = new System.Windows.Forms.Timer(components);
        thongKeTimer = new System.Windows.Forms.Timer(components);
        pnlTieuDe.SuspendLayout();
        pnlThongBaoHeThong.SuspendLayout();
        tblKhuVucChinh.SuspendLayout();
        pnlCameraContainer.SuspendLayout();
        tblCameraSplit.SuspendLayout();
        pnlCamLiveWrapper.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picCamera).BeginInit();
        pnlCameraHeader.SuspendLayout();
        pnlAnhVaoWrapper.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picAnhXeVao).BeginInit();
        pnlAnhVaoHeader.SuspendLayout();
        pnlRightContainer.SuspendLayout();
        pnlThaoTacVao.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuVao).BeginInit();
        pnlLoaiXe.SuspendLayout();
        pnlThaoTacRa.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuRa).BeginInit();
        pnlPhuongThucThanhToan.SuspendLayout();
        pnlKhungTienPhi.SuspendLayout();
        pnlKhungDoiSoat.SuspendLayout();
        pnlKhungBienSoVao.SuspendLayout();
        SuspendLayout();
        // 
        // pnlTieuDe
        // 
        pnlTieuDe.BackColor = System.Drawing.Color.FromArgb(28, 37, 65);
        pnlTieuDe.Controls.Add(btnDangXuat);
        pnlTieuDe.Controls.Add(lblThongTinNhanVien);
        pnlTieuDe.Controls.Add(lblBadgeCheDoLan);
        pnlTieuDe.Controls.Add(btnCaiDatCamera);
        pnlTieuDe.Controls.Add(lblDongHo);
        pnlTieuDe.Controls.Add(lblTieuDe);
        pnlTieuDe.Controls.Add(lblIconLogo);
        pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
        pnlTieuDe.Location = new System.Drawing.Point(0, 0);
        pnlTieuDe.Name = "pnlTieuDe";
        pnlTieuDe.Size = new System.Drawing.Size(1264, 75);
        pnlTieuDe.TabIndex = 0;
        // 
        // btnDangXuat
        // 
        btnDangXuat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnDangXuat.BackColor = System.Drawing.Color.FromArgb(153, 27, 27);
        btnDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
        btnDangXuat.FlatAppearance.BorderSize = 0;
        btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        btnDangXuat.ForeColor = System.Drawing.Color.White;
        btnDangXuat.Location = new System.Drawing.Point(1115, 12);
        btnDangXuat.Name = "btnDangXuat";
        btnDangXuat.Size = new System.Drawing.Size(95, 30);
        btnDangXuat.TabIndex = 9;
        btnDangXuat.TabStop = false;
        btnDangXuat.Text = "🚪 Đăng xuất";
        btnDangXuat.UseVisualStyleBackColor = false;
        btnDangXuat.Click += btnDangXuat_Click;
        // 
        // lblThongTinNhanVien
        // 
        lblThongTinNhanVien.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        lblThongTinNhanVien.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblThongTinNhanVien.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblThongTinNhanVien.Location = new System.Drawing.Point(840, 15);
        lblThongTinNhanVien.Name = "lblThongTinNhanVien";
        lblThongTinNhanVien.Size = new System.Drawing.Size(265, 24);
        lblThongTinNhanVien.TabIndex = 8;
        lblThongTinNhanVien.Text = "👤 Nhân viên: nhanvien1 [Ca trực]";
        lblThongTinNhanVien.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // lblBadgeCheDoLan
        // 
        lblBadgeCheDoLan.BackColor = System.Drawing.Color.FromArgb(6, 78, 59);
        lblBadgeCheDoLan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        lblBadgeCheDoLan.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblBadgeCheDoLan.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        lblBadgeCheDoLan.Location = new System.Drawing.Point(410, 18);
        lblBadgeCheDoLan.Name = "lblBadgeCheDoLan";
        lblBadgeCheDoLan.Size = new System.Drawing.Size(215, 38);
        lblBadgeCheDoLan.TabIndex = 6;
        lblBadgeCheDoLan.Text = "\U0001f7e2 LÀN VÀO (IN)";
        lblBadgeCheDoLan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // btnCaiDatCamera
        // 
        btnCaiDatCamera.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnCaiDatCamera.BackColor = System.Drawing.Color.FromArgb(79, 70, 229);
        btnCaiDatCamera.Cursor = System.Windows.Forms.Cursors.Hand;
        btnCaiDatCamera.FlatAppearance.BorderSize = 0;
        btnCaiDatCamera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnCaiDatCamera.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        btnCaiDatCamera.ForeColor = System.Drawing.Color.White;
        btnCaiDatCamera.Location = new System.Drawing.Point(1218, 12);
        btnCaiDatCamera.Name = "btnCaiDatCamera";
        btnCaiDatCamera.Size = new System.Drawing.Size(34, 30);
        btnCaiDatCamera.TabIndex = 5;
        btnCaiDatCamera.TabStop = false;
        btnCaiDatCamera.Text = "⚙️";
        btnCaiDatCamera.UseVisualStyleBackColor = false;
        btnCaiDatCamera.Click += btnCaiDatCamera_Click;
        // 
        // lblDongHo
        // 
        lblDongHo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        lblDongHo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblDongHo.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
        lblDongHo.Location = new System.Drawing.Point(1050, 48);
        lblDongHo.Name = "lblDongHo";
        lblDongHo.Size = new System.Drawing.Size(200, 20);
        lblDongHo.TabIndex = 4;
        lblDongHo.Text = "14:00:00 - 16/11/2026";
        lblDongHo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // lblTieuDe
        // 
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
        lblTieuDe.ForeColor = System.Drawing.Color.White;
        lblTieuDe.Location = new System.Drawing.Point(70, 25);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new System.Drawing.Size(285, 25);
        lblTieuDe.TabIndex = 1;
        lblTieuDe.Text = "HỆ THỐNG QUẢN LÝ BÃI ĐỖ XE";
        // 
        // lblIconLogo
        // 
        lblIconLogo.Font = new System.Drawing.Font("Segoe UI", 26F);
        lblIconLogo.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
        lblIconLogo.Location = new System.Drawing.Point(12, 12);
        lblIconLogo.Name = "lblIconLogo";
        lblIconLogo.Size = new System.Drawing.Size(52, 50);
        lblIconLogo.TabIndex = 0;
        lblIconLogo.Text = "🅿️";
        lblIconLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // pnlThongBaoHeThong
        // 
        pnlThongBaoHeThong.BackColor = System.Drawing.Color.FromArgb(11, 19, 43);
        pnlThongBaoHeThong.Controls.Add(lblThongBaoHeThong);
        pnlThongBaoHeThong.Dock = System.Windows.Forms.DockStyle.Top;
        pnlThongBaoHeThong.Location = new System.Drawing.Point(0, 75);
        pnlThongBaoHeThong.Name = "pnlThongBaoHeThong";
        pnlThongBaoHeThong.Padding = new System.Windows.Forms.Padding(12, 6, 12, 4);
        pnlThongBaoHeThong.Size = new System.Drawing.Size(1264, 46);
        pnlThongBaoHeThong.TabIndex = 1;
        // 
        // lblThongBaoHeThong
        // 
        lblThongBaoHeThong.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblThongBaoHeThong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        lblThongBaoHeThong.Dock = System.Windows.Forms.DockStyle.Fill;
        lblThongBaoHeThong.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
        lblThongBaoHeThong.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblThongBaoHeThong.Location = new System.Drawing.Point(12, 6);
        lblThongBaoHeThong.Name = "lblThongBaoHeThong";
        lblThongBaoHeThong.Size = new System.Drawing.Size(1240, 36);
        lblThongBaoHeThong.TabIndex = 0;
        lblThongBaoHeThong.Text = "📢 THÔNG BÁO: Trạm kiểm soát sẵn sàng làm việc • Vui lòng kiểm tra xe và quẹt thẻ";
        lblThongBaoHeThong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // tblKhuVucChinh
        // 
        tblKhuVucChinh.ColumnCount = 2;
        tblKhuVucChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tblKhuVucChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tblKhuVucChinh.Controls.Add(pnlCameraContainer, 0, 0);
        tblKhuVucChinh.Controls.Add(pnlRightContainer, 1, 0);
        tblKhuVucChinh.Dock = System.Windows.Forms.DockStyle.Fill;
        tblKhuVucChinh.Location = new System.Drawing.Point(0, 121);
        tblKhuVucChinh.Name = "tblKhuVucChinh";
        tblKhuVucChinh.Padding = new System.Windows.Forms.Padding(10);
        tblKhuVucChinh.RowCount = 1;
        tblKhuVucChinh.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tblKhuVucChinh.Size = new System.Drawing.Size(1264, 604);
        tblKhuVucChinh.TabIndex = 2;
        // 
        // pnlCameraContainer
        // 
        pnlCameraContainer.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        pnlCameraContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlCameraContainer.Controls.Add(tblCameraSplit);
        pnlCameraContainer.Controls.Add(pnlKhungDoiSoat);
        pnlCameraContainer.Controls.Add(pnlKhungBienSoVao);
        pnlCameraContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlCameraContainer.Location = new System.Drawing.Point(13, 13);
        pnlCameraContainer.Name = "pnlCameraContainer";
        pnlCameraContainer.Padding = new System.Windows.Forms.Padding(6);
        pnlCameraContainer.Size = new System.Drawing.Size(678, 578);
        pnlCameraContainer.TabIndex = 0;
        // 
        // tblCameraSplit
        // 
        tblCameraSplit.ColumnCount = 1;
        tblCameraSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tblCameraSplit.Controls.Add(pnlCamLiveWrapper, 0, 0);
        tblCameraSplit.Controls.Add(pnlAnhVaoWrapper, 0, 1);
        tblCameraSplit.Dock = System.Windows.Forms.DockStyle.Fill;
        tblCameraSplit.Location = new System.Drawing.Point(6, 6);
        tblCameraSplit.Name = "tblCameraSplit";
        tblCameraSplit.RowCount = 2;
        tblCameraSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tblCameraSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
        tblCameraSplit.Size = new System.Drawing.Size(664, 564);
        tblCameraSplit.TabIndex = 0;
        // 
        // pnlCamLiveWrapper
        // 
        pnlCamLiveWrapper.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        pnlCamLiveWrapper.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlCamLiveWrapper.Controls.Add(picCamera);
        pnlCamLiveWrapper.Controls.Add(pnlCameraHeader);
        pnlCamLiveWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlCamLiveWrapper.Margin = new System.Windows.Forms.Padding(2);
        pnlCamLiveWrapper.Padding = new System.Windows.Forms.Padding(6);
        pnlCamLiveWrapper.Name = "pnlCamLiveWrapper";
        pnlCamLiveWrapper.Size = new System.Drawing.Size(660, 278);
        pnlCamLiveWrapper.TabIndex = 0;
        // 
        // picCamera
        // 
        picCamera.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        picCamera.BorderStyle = System.Windows.Forms.BorderStyle.None;
        picCamera.Dock = System.Windows.Forms.DockStyle.Fill;
        picCamera.Location = new System.Drawing.Point(6, 42);
        picCamera.Name = "picCamera";
        picCamera.Size = new System.Drawing.Size(646, 228);
        picCamera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        picCamera.TabIndex = 1;
        picCamera.TabStop = false;
        // 
        // pnlCameraHeader
        // 
        pnlCameraHeader.Controls.Add(lblLiveBadge);
        pnlCameraHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlCameraHeader.Location = new System.Drawing.Point(6, 6);
        pnlCameraHeader.Name = "pnlCameraHeader";
        pnlCameraHeader.Size = new System.Drawing.Size(646, 36);
        pnlCameraHeader.TabIndex = 0;
        // 
        // lblLiveBadge
        // 
        lblLiveBadge.AutoSize = true;
        lblLiveBadge.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblLiveBadge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        lblLiveBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblLiveBadge.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        lblLiveBadge.Location = new System.Drawing.Point(3, 8);
        lblLiveBadge.Name = "lblLiveBadge";
        lblLiveBadge.Size = new System.Drawing.Size(134, 19);
        lblLiveBadge.TabIndex = 0;
        lblLiveBadge.Text = "● LIVE • Camera Làn";
        // 
        // pnlAnhVaoWrapper
        // 
        pnlAnhVaoWrapper.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        pnlAnhVaoWrapper.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlAnhVaoWrapper.Controls.Add(picAnhXeVao);
        pnlAnhVaoWrapper.Controls.Add(pnlAnhVaoHeader);
        pnlAnhVaoWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlAnhVaoWrapper.Margin = new System.Windows.Forms.Padding(2);
        pnlAnhVaoWrapper.Padding = new System.Windows.Forms.Padding(6);
        pnlAnhVaoWrapper.Name = "pnlAnhVaoWrapper";
        pnlAnhVaoWrapper.Size = new System.Drawing.Size(660, 278);
        pnlAnhVaoWrapper.TabIndex = 1;
        pnlAnhVaoWrapper.Visible = false;
        // 
        // picAnhXeVao
        // 
        picAnhXeVao.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        picAnhXeVao.BorderStyle = System.Windows.Forms.BorderStyle.None;
        picAnhXeVao.Cursor = System.Windows.Forms.Cursors.Hand;
        picAnhXeVao.Dock = System.Windows.Forms.DockStyle.Fill;
        picAnhXeVao.Location = new System.Drawing.Point(6, 42);
        picAnhXeVao.Name = "picAnhXeVao";
        picAnhXeVao.Size = new System.Drawing.Size(646, 228);
        picAnhXeVao.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        picAnhXeVao.TabIndex = 1;
        picAnhXeVao.TabStop = false;
        // 
        // pnlAnhVaoHeader
        // 
        pnlAnhVaoHeader.Controls.Add(lblBadgeAnhVao);
        pnlAnhVaoHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlAnhVaoHeader.Location = new System.Drawing.Point(6, 6);
        pnlAnhVaoHeader.Name = "pnlAnhVaoHeader";
        pnlAnhVaoHeader.Size = new System.Drawing.Size(646, 36);
        pnlAnhVaoHeader.TabIndex = 0;
        // 
        // lblBadgeAnhVao
        // 
        lblBadgeAnhVao.AutoSize = true;
        lblBadgeAnhVao.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblBadgeAnhVao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        lblBadgeAnhVao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblBadgeAnhVao.ForeColor = System.Drawing.Color.FromArgb(96, 165, 250);
        lblBadgeAnhVao.Location = new System.Drawing.Point(3, 8);
        lblBadgeAnhVao.Name = "lblBadgeAnhVao";
        lblBadgeAnhVao.Size = new System.Drawing.Size(235, 19);
        lblBadgeAnhVao.TabIndex = 0;
        lblBadgeAnhVao.Text = "📸 ẢNH CHỤP LÚC XE VÀO (ĐỐI SOÁT)";
        // 
        // pnlRightContainer
        // 
        pnlRightContainer.Controls.Add(pnlThaoTacVao);
        pnlRightContainer.Controls.Add(pnlThaoTacRa);
        pnlRightContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlRightContainer.Location = new System.Drawing.Point(697, 13);
        pnlRightContainer.Name = "pnlRightContainer";
        pnlRightContainer.Size = new System.Drawing.Size(554, 578);
        pnlRightContainer.TabIndex = 1;
        // 
        // pnlThaoTacVao
        // 
        pnlThaoTacVao.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        pnlThaoTacVao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlThaoTacVao.Controls.Add(dgvLichSuVao);
        pnlThaoTacVao.Controls.Add(lblTieuDeLichSuVao);
        pnlThaoTacVao.Controls.Add(lblThongBaoVao);
        pnlThaoTacVao.Controls.Add(txtMaTheNfcVao);
        pnlThaoTacVao.Controls.Add(lblNhanTheNfcVao);
        pnlThaoTacVao.Controls.Add(pnlLoaiXe);
        pnlThaoTacVao.Controls.Add(lblNhanLoaiXe);
        pnlThaoTacVao.Controls.Add(lblTieuDeVao);
        pnlThaoTacVao.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlThaoTacVao.Location = new System.Drawing.Point(0, 0);
        pnlThaoTacVao.Name = "pnlThaoTacVao";
        pnlThaoTacVao.Padding = new System.Windows.Forms.Padding(14);
        pnlThaoTacVao.Size = new System.Drawing.Size(554, 578);
        pnlThaoTacVao.TabIndex = 0;
        // 
        // dgvLichSuVao
        // 
        dgvLichSuVao.AllowUserToAddRows = false;
        dgvLichSuVao.AllowUserToDeleteRows = false;
        dgvLichSuVao.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        dgvLichSuVao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvLichSuVao.BackgroundColor = System.Drawing.Color.FromArgb(24, 33, 56);
        dgvLichSuVao.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dgvLichSuVao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvLichSuVao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dgvLichSuVao.DefaultCellStyle = dataGridViewCellStyle2;
        dgvLichSuVao.EnableHeadersVisualStyles = false;
        dgvLichSuVao.Location = new System.Drawing.Point(14, 280);
        dgvLichSuVao.Name = "dgvLichSuVao";
        dgvLichSuVao.ReadOnly = true;
        dgvLichSuVao.RowHeadersVisible = false;
        dgvLichSuVao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvLichSuVao.Size = new System.Drawing.Size(524, 284);
        dgvLichSuVao.TabIndex = 11;
        // 
        // lblTieuDeLichSuVao
        // 
        lblTieuDeLichSuVao.AutoSize = true;
        lblTieuDeLichSuVao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTieuDeLichSuVao.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblTieuDeLichSuVao.Location = new System.Drawing.Point(14, 258);
        lblTieuDeLichSuVao.Name = "lblTieuDeLichSuVao";
        lblTieuDeLichSuVao.Size = new System.Drawing.Size(185, 15);
        lblTieuDeLichSuVao.TabIndex = 10;
        lblTieuDeLichSuVao.Text = "📋 Các lượt xe vào trong ngày:";
        // 
        // lblThongBaoVao
        // 
        lblThongBaoVao.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblThongBaoVao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        lblThongBaoVao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblThongBaoVao.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblThongBaoVao.Location = new System.Drawing.Point(14, 212);
        lblThongBaoVao.Name = "lblThongBaoVao";
        lblThongBaoVao.Size = new System.Drawing.Size(524, 38);
        lblThongBaoVao.TabIndex = 9;
        lblThongBaoVao.Text = "Trạng thái: Sẵn sàng kiểm soát xe vào";
        lblThongBaoVao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // txtMaTheNfcVao
        // 
        txtMaTheNfcVao.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        txtMaTheNfcVao.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        txtMaTheNfcVao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtMaTheNfcVao.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        txtMaTheNfcVao.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        txtMaTheNfcVao.Location = new System.Drawing.Point(14, 168);
        txtMaTheNfcVao.Name = "txtMaTheNfcVao";
        txtMaTheNfcVao.PlaceholderText = "Đang chờ quẹt thẻ NFC...";
        txtMaTheNfcVao.ReadOnly = true;
        txtMaTheNfcVao.Size = new System.Drawing.Size(524, 31);
        txtMaTheNfcVao.TabIndex = 6;
        txtMaTheNfcVao.TabStop = false;
        // 
        // lblNhanTheNfcVao
        // 
        lblNhanTheNfcVao.AutoSize = true;
        lblNhanTheNfcVao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        lblNhanTheNfcVao.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblNhanTheNfcVao.Location = new System.Drawing.Point(14, 146);
        lblNhanTheNfcVao.Name = "lblNhanTheNfcVao";
        lblNhanTheNfcVao.Size = new System.Drawing.Size(315, 19);
        lblNhanTheNfcVao.TabIndex = 5;
        lblNhanTheNfcVao.Text = "Mã thẻ NFC (Tự động nhận diện từ đầu đọc USB):";
        // 
        // pnlKhungBienSoVao
        // 
        pnlKhungBienSoVao.BackColor = System.Drawing.Color.FromArgb(24, 33, 56);
        pnlKhungBienSoVao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlKhungBienSoVao.Controls.Add(lblNhanBienSoVao);
        pnlKhungBienSoVao.Controls.Add(txtBienSoVao);
        pnlKhungBienSoVao.Controls.Add(btnChupBienSoVao);
        pnlKhungBienSoVao.Controls.Add(btnXeKhongBienSoVao);
        pnlKhungBienSoVao.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlKhungBienSoVao.Location = new System.Drawing.Point(6, 484);
        pnlKhungBienSoVao.Name = "pnlKhungBienSoVao";
        pnlKhungBienSoVao.Padding = new System.Windows.Forms.Padding(8);
        pnlKhungBienSoVao.Size = new System.Drawing.Size(664, 88);
        pnlKhungBienSoVao.TabIndex = 2;
        // 
        // lblNhanBienSoVao
        // 
        lblNhanBienSoVao.AutoSize = true;
        lblNhanBienSoVao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblNhanBienSoVao.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
        lblNhanBienSoVao.Location = new System.Drawing.Point(12, 6);
        lblNhanBienSoVao.Name = "lblNhanBienSoVao";
        lblNhanBienSoVao.Size = new System.Drawing.Size(320, 17);
        lblNhanBienSoVao.TabIndex = 0;
        lblNhanBienSoVao.Text = "📸 BIỂN SỐ XE VÀO (AI TỰ ĐỘNG NHẬN DIỆN):";
        // 
        // txtBienSoVao
        // 
        txtBienSoVao.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        txtBienSoVao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtBienSoVao.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
        txtBienSoVao.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        txtBienSoVao.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
        txtBienSoVao.Location = new System.Drawing.Point(12, 28);
        txtBienSoVao.Name = "txtBienSoVao";
        txtBienSoVao.PlaceholderText = "Ấn Chụp hoặc Space...";
        txtBienSoVao.ReadOnly = true;
        txtBienSoVao.Size = new System.Drawing.Size(320, 43);
        txtBienSoVao.TabIndex = 1;
        txtBienSoVao.TabStop = false;
        txtBienSoVao.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
        txtBienSoVao.KeyDown += txtBienSoVao_KeyDown;
        // 
        // btnChupBienSoVao
        // 
        btnChupBienSoVao.BackColor = System.Drawing.Color.FromArgb(14, 116, 144);
        btnChupBienSoVao.Cursor = System.Windows.Forms.Cursors.Hand;
        btnChupBienSoVao.FlatAppearance.BorderSize = 0;
        btnChupBienSoVao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnChupBienSoVao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        btnChupBienSoVao.ForeColor = System.Drawing.Color.White;
        btnChupBienSoVao.Location = new System.Drawing.Point(344, 28);
        btnChupBienSoVao.Name = "btnChupBienSoVao";
        btnChupBienSoVao.Size = new System.Drawing.Size(155, 43);
        btnChupBienSoVao.TabIndex = 2;
        btnChupBienSoVao.TabStop = false;
        btnChupBienSoVao.Text = "📸 Chụp (Space)";
        btnChupBienSoVao.UseVisualStyleBackColor = false;
        btnChupBienSoVao.Click += btnChupBienSoVao_Click;
        // 
        // btnXeKhongBienSoVao
        // 
        btnXeKhongBienSoVao.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnXeKhongBienSoVao.Cursor = System.Windows.Forms.Cursors.Hand;
        btnXeKhongBienSoVao.FlatAppearance.BorderSize = 0;
        btnXeKhongBienSoVao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnXeKhongBienSoVao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnXeKhongBienSoVao.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        btnXeKhongBienSoVao.Location = new System.Drawing.Point(508, 28);
        btnXeKhongBienSoVao.Name = "btnXeKhongBienSoVao";
        btnXeKhongBienSoVao.Size = new System.Drawing.Size(145, 43);
        btnXeKhongBienSoVao.TabIndex = 3;
        btnXeKhongBienSoVao.TabStop = false;
        btnXeKhongBienSoVao.Text = "🚲 Không biển (F4)";
        btnXeKhongBienSoVao.UseVisualStyleBackColor = false;
        // 
        // pnlLoaiXe
        // 
        pnlLoaiXe.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        pnlLoaiXe.BackColor = System.Drawing.Color.FromArgb(24, 33, 56);
        pnlLoaiXe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlLoaiXe.Controls.Add(radXeDap);
        pnlLoaiXe.Controls.Add(radOTo);
        pnlLoaiXe.Controls.Add(radXeMay);
        pnlLoaiXe.Location = new System.Drawing.Point(14, 75);
        pnlLoaiXe.Name = "pnlLoaiXe";
        pnlLoaiXe.Size = new System.Drawing.Size(524, 65);
        pnlLoaiXe.TabIndex = 2;
        // 
        // radXeDap
        // 
        radXeDap.AutoSize = true;
        radXeDap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        radXeDap.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        radXeDap.Location = new System.Drawing.Point(340, 20);
        radXeDap.Name = "radXeDap";
        radXeDap.Size = new System.Drawing.Size(162, 23);
        radXeDap.TabIndex = 2;
        radXeDap.Text = "🚲 Xe đạp / Xe điện";
        radXeDap.UseVisualStyleBackColor = true;
        // 
        // radOTo
        // 
        radOTo.AutoSize = true;
        radOTo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        radOTo.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        radOTo.Location = new System.Drawing.Point(170, 20);
        radOTo.Name = "radOTo";
        radOTo.Size = new System.Drawing.Size(144, 23);
        radOTo.TabIndex = 1;
        radOTo.Text = "🚗 Ô tô (4-7 chỗ)";
        radOTo.UseVisualStyleBackColor = true;
        // 
        // radXeMay
        // 
        radXeMay.AutoSize = true;
        radXeMay.Checked = true;
        radXeMay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        radXeMay.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        radXeMay.Location = new System.Drawing.Point(20, 20);
        radXeMay.Name = "radXeMay";
        radXeMay.Size = new System.Drawing.Size(101, 23);
        radXeMay.TabIndex = 0;
        radXeMay.TabStop = true;
        radXeMay.Text = "🏍️ Xe máy";
        radXeMay.UseVisualStyleBackColor = true;
        // 
        // lblNhanLoaiXe
        // 
        lblNhanLoaiXe.AutoSize = true;
        lblNhanLoaiXe.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        lblNhanLoaiXe.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblNhanLoaiXe.Location = new System.Drawing.Point(14, 50);
        lblNhanLoaiXe.Name = "lblNhanLoaiXe";
        lblNhanLoaiXe.Size = new System.Drawing.Size(161, 19);
        lblNhanLoaiXe.TabIndex = 1;
        lblNhanLoaiXe.Text = "Chọn loại phương tiện:";
        // 
        // lblTieuDeVao
        // 
        lblTieuDeVao.AutoSize = true;
        lblTieuDeVao.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        lblTieuDeVao.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        lblTieuDeVao.Location = new System.Drawing.Point(14, 14);
        lblTieuDeVao.Name = "lblTieuDeVao";
        lblTieuDeVao.Size = new System.Drawing.Size(279, 21);
        lblTieuDeVao.TabIndex = 0;
        lblTieuDeVao.Text = "\U0001f7e2 KIỂM SOÁT XE VÀO (CHECK - IN)";
        // 
        // pnlThaoTacRa
        // 
        pnlThaoTacRa.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        pnlThaoTacRa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlThaoTacRa.Controls.Add(dgvLichSuRa);
        pnlThaoTacRa.Controls.Add(lblTieuDeLichSuRa);
        pnlThaoTacRa.Controls.Add(lblThongBaoRa);
        pnlThaoTacRa.Controls.Add(btnChoXeRa);
        pnlThaoTacRa.Controls.Add(pnlPhuongThucThanhToan);
        pnlThaoTacRa.Controls.Add(pnlKhungTienPhi);
        pnlThaoTacRa.Controls.Add(txtMaTheNfcRa);
        pnlThaoTacRa.Controls.Add(lblNhanTheNfcRa);
        pnlThaoTacRa.Controls.Add(lblTieuDeRa);
        pnlThaoTacRa.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlThaoTacRa.Location = new System.Drawing.Point(0, 0);
        pnlThaoTacRa.Name = "pnlThaoTacRa";
        pnlThaoTacRa.Padding = new System.Windows.Forms.Padding(14);
        pnlThaoTacRa.Size = new System.Drawing.Size(554, 578);
        pnlThaoTacRa.TabIndex = 1;
        pnlThaoTacRa.Visible = false;
        // 
        // dgvLichSuRa
        // 
        dgvLichSuRa.AllowUserToAddRows = false;
        dgvLichSuRa.AllowUserToDeleteRows = false;
        dgvLichSuRa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        dgvLichSuRa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvLichSuRa.BackgroundColor = System.Drawing.Color.FromArgb(24, 33, 56);
        dgvLichSuRa.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvLichSuRa.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvLichSuRa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvLichSuRa.DefaultCellStyle = dataGridViewCellStyle2;
        dgvLichSuRa.EnableHeadersVisualStyles = false;
        dgvLichSuRa.Location = new System.Drawing.Point(14, 386);
        dgvLichSuRa.Name = "dgvLichSuRa";
        dgvLichSuRa.ReadOnly = true;
        dgvLichSuRa.RowHeadersVisible = false;
        dgvLichSuRa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvLichSuRa.Size = new System.Drawing.Size(524, 178);
        dgvLichSuRa.TabIndex = 9;
        // 
        // lblTieuDeLichSuRa
        // 
        lblTieuDeLichSuRa.AutoSize = true;
        lblTieuDeLichSuRa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTieuDeLichSuRa.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblTieuDeLichSuRa.Location = new System.Drawing.Point(14, 364);
        lblTieuDeLichSuRa.Name = "lblTieuDeLichSuRa";
        lblTieuDeLichSuRa.Size = new System.Drawing.Size(176, 15);
        lblTieuDeLichSuRa.TabIndex = 8;
        lblTieuDeLichSuRa.Text = "📋 Các lượt xe ra trong ngày:";
        // 
        // lblThongBaoRa
        // 
        lblThongBaoRa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblThongBaoRa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblThongBaoRa.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblThongBaoRa.Location = new System.Drawing.Point(14, 326);
        lblThongBaoRa.Name = "lblThongBaoRa";
        lblThongBaoRa.Size = new System.Drawing.Size(524, 30);
        lblThongBaoRa.TabIndex = 7;
        lblThongBaoRa.Text = "Trạng thái: Sẵn sàng kiểm soát xe ra";
        lblThongBaoRa.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // btnChoXeRa
        // 
        btnChoXeRa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        btnChoXeRa.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnChoXeRa.Cursor = System.Windows.Forms.Cursors.No;
        btnChoXeRa.Enabled = false;
        btnChoXeRa.FlatAppearance.BorderSize = 0;
        btnChoXeRa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnChoXeRa.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        btnChoXeRa.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        btnChoXeRa.Location = new System.Drawing.Point(14, 269);
        btnChoXeRa.Name = "btnChoXeRa";
        btnChoXeRa.Size = new System.Drawing.Size(524, 50);
        btnChoXeRa.TabIndex = 6;
        btnChoXeRa.TabStop = false;
        btnChoXeRa.Text = "💰 XÁC NHẬN THU TIỀN && CHO XE RA (Enter / F9)";
        btnChoXeRa.UseVisualStyleBackColor = false;
        btnChoXeRa.Click += btnChoXeRa_Click;
        // 
        // pnlPhuongThucThanhToan
        // 
        pnlPhuongThucThanhToan.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        pnlPhuongThucThanhToan.BackColor = System.Drawing.Color.FromArgb(24, 33, 56);
        pnlPhuongThucThanhToan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlPhuongThucThanhToan.Controls.Add(btnChuyenKhoan);
        pnlPhuongThucThanhToan.Controls.Add(btnTienMat);
        pnlPhuongThucThanhToan.Controls.Add(lblHinhThucThanhToan);
        pnlPhuongThucThanhToan.Location = new System.Drawing.Point(14, 215);
        pnlPhuongThucThanhToan.Name = "pnlPhuongThucThanhToan";
        pnlPhuongThucThanhToan.Size = new System.Drawing.Size(524, 46);
        pnlPhuongThucThanhToan.TabIndex = 10;
        // 
        // lblHinhThucThanhToan
        // 
        lblHinhThucThanhToan.AutoSize = true;
        lblHinhThucThanhToan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblHinhThucThanhToan.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
        lblHinhThucThanhToan.Location = new System.Drawing.Point(12, 13);
        lblHinhThucThanhToan.Name = "lblHinhThucThanhToan";
        lblHinhThucThanhToan.Size = new System.Drawing.Size(80, 17);
        lblHinhThucThanhToan.TabIndex = 0;
        lblHinhThucThanhToan.Text = "Thanh toán:";
        // 
        // btnTienMat
        // 
        btnTienMat.BackColor = System.Drawing.Color.FromArgb(6, 95, 70);
        btnTienMat.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTienMat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(16, 185, 129);
        btnTienMat.FlatAppearance.BorderSize = 1;
        btnTienMat.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(6, 78, 59);
        btnTienMat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(4, 120, 87);
        btnTienMat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTienMat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnTienMat.ForeColor = System.Drawing.Color.White;
        btnTienMat.Location = new System.Drawing.Point(108, 6);
        btnTienMat.Name = "btnTienMat";
        btnTienMat.Size = new System.Drawing.Size(195, 32);
        btnTienMat.TabIndex = 1;
        btnTienMat.TabStop = false;
        btnTienMat.Text = "✓ 💵 Tiền mặt";
        btnTienMat.UseVisualStyleBackColor = false;
        // 
        // btnChuyenKhoan
        // 
        btnChuyenKhoan.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        btnChuyenKhoan.Cursor = System.Windows.Forms.Cursors.Hand;
        btnChuyenKhoan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnChuyenKhoan.FlatAppearance.BorderSize = 1;
        btnChuyenKhoan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(12, 74, 110);
        btnChuyenKhoan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnChuyenKhoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnChuyenKhoan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnChuyenKhoan.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        btnChuyenKhoan.Location = new System.Drawing.Point(313, 6);
        btnChuyenKhoan.Name = "btnChuyenKhoan";
        btnChuyenKhoan.Size = new System.Drawing.Size(198, 32);
        btnChuyenKhoan.TabIndex = 2;
        btnChuyenKhoan.TabStop = false;
        btnChuyenKhoan.Text = "🏦 Chuyển khoản (QR)";
        btnChuyenKhoan.UseVisualStyleBackColor = false;
        // 
        // pnlKhungTienPhi
        // 
        pnlKhungTienPhi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        pnlKhungTienPhi.BackColor = System.Drawing.Color.FromArgb(24, 33, 56);
        pnlKhungTienPhi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlKhungTienPhi.Controls.Add(lblSoTienThu);
        pnlKhungTienPhi.Controls.Add(lblChiTietThoiGian);
        pnlKhungTienPhi.Controls.Add(lblNhanTienThu);
        pnlKhungTienPhi.Location = new System.Drawing.Point(14, 114);
        pnlKhungTienPhi.Name = "pnlKhungTienPhi";
        pnlKhungTienPhi.Padding = new System.Windows.Forms.Padding(10);
        pnlKhungTienPhi.Size = new System.Drawing.Size(524, 95);
        pnlKhungTienPhi.TabIndex = 5;
        // 
        // lblSoTienThu
        // 
        lblSoTienThu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        lblSoTienThu.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
        lblSoTienThu.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
        lblSoTienThu.Location = new System.Drawing.Point(232, 10);
        lblSoTienThu.Name = "lblSoTienThu";
        lblSoTienThu.Size = new System.Drawing.Size(280, 50);
        lblSoTienThu.TabIndex = 2;
        lblSoTienThu.Text = "0 VNĐ";
        lblSoTienThu.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // lblChiTietThoiGian
        // 
        lblChiTietThoiGian.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        lblChiTietThoiGian.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
        lblChiTietThoiGian.Location = new System.Drawing.Point(10, 42);
        lblChiTietThoiGian.Name = "lblChiTietThoiGian";
        lblChiTietThoiGian.Size = new System.Drawing.Size(260, 40);
        lblChiTietThoiGian.TabIndex = 1;
        lblChiTietThoiGian.Text = "Thời gian gửi: --- | Loại xe: ---";
        // 
        // lblNhanTienThu
        // 
        lblNhanTienThu.AutoSize = true;
        lblNhanTienThu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblNhanTienThu.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblNhanTienThu.Location = new System.Drawing.Point(10, 15);
        lblNhanTienThu.Name = "lblNhanTienThu";
        lblNhanTienThu.Size = new System.Drawing.Size(141, 20);
        lblNhanTienThu.TabIndex = 0;
        lblNhanTienThu.Text = "SỐ TIỀN CẦN THU:";
        // 
        // pnlKhungDoiSoat
        // 
        pnlKhungDoiSoat.BackColor = System.Drawing.Color.FromArgb(24, 33, 56);
        pnlKhungDoiSoat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlKhungDoiSoat.Controls.Add(lblTrangThaiKhop);
        pnlKhungDoiSoat.Controls.Add(btnGiaLapSaiBienSo);
        pnlKhungDoiSoat.Controls.Add(lblGioRaDoiSoat);
        pnlKhungDoiSoat.Controls.Add(txtBienSoRaDoiSoat);
        pnlKhungDoiSoat.Controls.Add(lblTieuDeCameraRa);
        pnlKhungDoiSoat.Controls.Add(lblGioVaoDoiSoat);
        pnlKhungDoiSoat.Controls.Add(lblBienSoDoiSoat);
        pnlKhungDoiSoat.Controls.Add(lblTieuDeBienSoGoc);
        pnlKhungDoiSoat.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlKhungDoiSoat.Location = new System.Drawing.Point(6, 424);
        pnlKhungDoiSoat.Name = "pnlKhungDoiSoat";
        pnlKhungDoiSoat.Padding = new System.Windows.Forms.Padding(8);
        pnlKhungDoiSoat.Size = new System.Drawing.Size(664, 148);
        pnlKhungDoiSoat.TabIndex = 1;
        pnlKhungDoiSoat.Visible = false;
        // 
        // lblTrangThaiKhop
        // 
        lblTrangThaiKhop.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblTrangThaiKhop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        lblTrangThaiKhop.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblTrangThaiKhop.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblTrangThaiKhop.Location = new System.Drawing.Point(10, 102);
        lblTrangThaiKhop.Name = "lblTrangThaiKhop";
        lblTrangThaiKhop.Size = new System.Drawing.Size(500, 36);
        lblTrangThaiKhop.TabIndex = 7;
        lblTrangThaiKhop.Text = "⏳ Chờ quẹt thẻ để đối soát...";
        lblTrangThaiKhop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // btnGiaLapSaiBienSo
        // 
        btnGiaLapSaiBienSo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnGiaLapSaiBienSo.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnGiaLapSaiBienSo.FlatAppearance.BorderSize = 0;
        btnGiaLapSaiBienSo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnGiaLapSaiBienSo.Font = new System.Drawing.Font("Segoe UI", 8F);
        btnGiaLapSaiBienSo.ForeColor = System.Drawing.Color.FromArgb(248, 113, 113);
        btnGiaLapSaiBienSo.Location = new System.Drawing.Point(400, 8);
        btnGiaLapSaiBienSo.Name = "btnGiaLapSaiBienSo";
        btnGiaLapSaiBienSo.Size = new System.Drawing.Size(110, 24);
        btnGiaLapSaiBienSo.TabIndex = 6;
        btnGiaLapSaiBienSo.TabStop = false;
        btnGiaLapSaiBienSo.Text = "⚠️ Test Sai Lệch";
        btnGiaLapSaiBienSo.UseVisualStyleBackColor = false;
        btnGiaLapSaiBienSo.Click += btnGiaLapSaiBienSo_Click;
        // 
        // lblGioRaDoiSoat
        // 
        lblGioRaDoiSoat.AutoSize = true;
        lblGioRaDoiSoat.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblGioRaDoiSoat.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblGioRaDoiSoat.Location = new System.Drawing.Point(270, 78);
        lblGioRaDoiSoat.Name = "lblGioRaDoiSoat";
        lblGioRaDoiSoat.Size = new System.Drawing.Size(85, 15);
        lblGioRaDoiSoat.TabIndex = 5;
        lblGioRaDoiSoat.Text = "Giờ ra: Hiện tại";
        // 
        // txtBienSoRaDoiSoat
        // 
        txtBienSoRaDoiSoat.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        txtBienSoRaDoiSoat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtBienSoRaDoiSoat.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        txtBienSoRaDoiSoat.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
        txtBienSoRaDoiSoat.Location = new System.Drawing.Point(270, 30);
        txtBienSoRaDoiSoat.Name = "txtBienSoRaDoiSoat";
        txtBienSoRaDoiSoat.ReadOnly = true;
        txtBienSoRaDoiSoat.TabStop = false;
        txtBienSoRaDoiSoat.Size = new System.Drawing.Size(240, 43);
        txtBienSoRaDoiSoat.TabIndex = 4;
        txtBienSoRaDoiSoat.Text = "---";
        txtBienSoRaDoiSoat.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
        // 
        // lblTieuDeCameraRa
        // 
        lblTieuDeCameraRa.AutoSize = true;
        lblTieuDeCameraRa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTieuDeCameraRa.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
        lblTieuDeCameraRa.Location = new System.Drawing.Point(270, 10);
        lblTieuDeCameraRa.Name = "lblTieuDeCameraRa";
        lblTieuDeCameraRa.Size = new System.Drawing.Size(123, 15);
        lblTieuDeCameraRa.TabIndex = 3;
        lblTieuDeCameraRa.Text = "2. Biển số xe quét ra:";
        // 
        // lblGioVaoDoiSoat
        // 
        lblGioVaoDoiSoat.AutoSize = true;
        lblGioVaoDoiSoat.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblGioVaoDoiSoat.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblGioVaoDoiSoat.Location = new System.Drawing.Point(10, 78);
        lblGioVaoDoiSoat.Name = "lblGioVaoDoiSoat";
        lblGioVaoDoiSoat.Size = new System.Drawing.Size(68, 15);
        lblGioVaoDoiSoat.TabIndex = 2;
        lblGioVaoDoiSoat.Text = "Giờ vào: ---";
        // 
        // lblBienSoDoiSoat
        // 
        lblBienSoDoiSoat.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        lblBienSoDoiSoat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        lblBienSoDoiSoat.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        lblBienSoDoiSoat.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
        lblBienSoDoiSoat.Location = new System.Drawing.Point(10, 30);
        lblBienSoDoiSoat.Name = "lblBienSoDoiSoat";
        lblBienSoDoiSoat.Size = new System.Drawing.Size(240, 44);
        lblBienSoDoiSoat.TabIndex = 1;
        lblBienSoDoiSoat.Text = "---";
        lblBienSoDoiSoat.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblTieuDeBienSoGoc
        // 
        lblTieuDeBienSoGoc.AutoSize = true;
        lblTieuDeBienSoGoc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTieuDeBienSoGoc.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
        lblTieuDeBienSoGoc.Location = new System.Drawing.Point(10, 10);
        lblTieuDeBienSoGoc.Name = "lblTieuDeBienSoGoc";
        lblTieuDeBienSoGoc.Size = new System.Drawing.Size(128, 15);
        lblTieuDeBienSoGoc.TabIndex = 0;
        lblTieuDeBienSoGoc.Text = "1. Biển số gốc lúc vào:";
        // 
        // txtMaTheNfcRa
        // 
        txtMaTheNfcRa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        txtMaTheNfcRa.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        txtMaTheNfcRa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtMaTheNfcRa.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        txtMaTheNfcRa.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
        txtMaTheNfcRa.Location = new System.Drawing.Point(14, 71);
        txtMaTheNfcRa.Name = "txtMaTheNfcRa";
        txtMaTheNfcRa.PlaceholderText = "Đang chờ quẹt thẻ NFC lúc ra...";
        txtMaTheNfcRa.ReadOnly = true;
        txtMaTheNfcRa.Size = new System.Drawing.Size(524, 31);
        txtMaTheNfcRa.TabIndex = 2;
        txtMaTheNfcRa.TabStop = false;
        // 
        // lblNhanTheNfcRa
        // 
        lblNhanTheNfcRa.AutoSize = true;
        lblNhanTheNfcRa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        lblNhanTheNfcRa.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblNhanTheNfcRa.Location = new System.Drawing.Point(14, 48);
        lblNhanTheNfcRa.Name = "lblNhanTheNfcRa";
        lblNhanTheNfcRa.Size = new System.Drawing.Size(311, 19);
        lblNhanTheNfcRa.TabIndex = 1;
        lblNhanTheNfcRa.Text = "Quẹt thẻ NFC ra (Tự động nhận diện từ đầu đọc USB):";
        // 
        // lblTieuDeRa
        // 
        lblTieuDeRa.AutoSize = true;
        lblTieuDeRa.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        lblTieuDeRa.ForeColor = System.Drawing.Color.FromArgb(248, 113, 113);
        lblTieuDeRa.Location = new System.Drawing.Point(14, 14);
        lblTieuDeRa.Name = "lblTieuDeRa";
        lblTieuDeRa.Size = new System.Drawing.Size(282, 21);
        lblTieuDeRa.TabIndex = 0;
        lblTieuDeRa.Text = "🔴 KIỂM SOÁT XE RA (CHECK - OUT)";
        // 
        // dongHoTimer
        // 
        dongHoTimer.Interval = 1000;
        dongHoTimer.Tick += dongHoTimer_Tick;
        // 
        // thongKeTimer
        // 
        thongKeTimer.Interval = 5000;
        thongKeTimer.Tick += thongKeTimer_Tick;
        // 
        // FormTramKiemSoat
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(11, 19, 43);
        ClientSize = new System.Drawing.Size(1264, 725);
        Controls.Add(tblKhuVucChinh);
        Controls.Add(pnlThongBaoHeThong);
        Controls.Add(pnlTieuDe);
        MinimumSize = new System.Drawing.Size(1024, 650);
        Name = "FormTramKiemSoat";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Trạm Kiểm Soát Bãi Xe Thông Minh (WinForms)";
        WindowState = System.Windows.Forms.FormWindowState.Maximized;
        KeyPreview = true;
        KeyDown += FormTramKiemSoat_KeyDown;
        pnlTieuDe.ResumeLayout(false);
        pnlTieuDe.PerformLayout();
        pnlThongBaoHeThong.ResumeLayout(false);
        tblKhuVucChinh.ResumeLayout(false);
        pnlCameraContainer.ResumeLayout(false);
        tblCameraSplit.ResumeLayout(false);
        pnlCamLiveWrapper.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picCamera).EndInit();
        pnlCameraHeader.ResumeLayout(false);
        pnlCameraHeader.PerformLayout();
        pnlAnhVaoWrapper.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picAnhXeVao).EndInit();
        pnlAnhVaoHeader.ResumeLayout(false);
        pnlAnhVaoHeader.PerformLayout();
        pnlRightContainer.ResumeLayout(false);
        pnlThaoTacVao.ResumeLayout(false);
        pnlThaoTacVao.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuVao).EndInit();
        pnlLoaiXe.ResumeLayout(false);
        pnlLoaiXe.PerformLayout();
        pnlThaoTacRa.ResumeLayout(false);
        pnlThaoTacRa.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuRa).EndInit();
        pnlPhuongThucThanhToan.ResumeLayout(false);
        pnlPhuongThucThanhToan.PerformLayout();
        pnlKhungTienPhi.ResumeLayout(false);
        pnlKhungTienPhi.PerformLayout();
        pnlKhungDoiSoat.ResumeLayout(false);
        pnlKhungDoiSoat.PerformLayout();
        pnlKhungBienSoVao.ResumeLayout(false);
        pnlKhungBienSoVao.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlTieuDe;
    private System.Windows.Forms.Panel pnlThongBaoHeThong;
    private System.Windows.Forms.Label lblThongBaoHeThong;
    private System.Windows.Forms.Label lblIconLogo;
    private System.Windows.Forms.Label lblTieuDe;
    private System.Windows.Forms.Label lblBadgeCheDoLan;
    private System.Windows.Forms.Label lblThongTinNhanVien;
    private System.Windows.Forms.Button btnDangXuat;
    private System.Windows.Forms.Button btnCaiDatCamera;
    private System.Windows.Forms.Label lblDongHo;
    private System.Windows.Forms.TableLayoutPanel tblKhuVucChinh;
    private System.Windows.Forms.Panel pnlCameraContainer;
    private System.Windows.Forms.TableLayoutPanel tblCameraSplit;
    private System.Windows.Forms.Panel pnlCamLiveWrapper;
    private System.Windows.Forms.Panel pnlAnhVaoWrapper;
    private System.Windows.Forms.Panel pnlAnhVaoHeader;
    private System.Windows.Forms.Label lblBadgeAnhVao;
    private System.Windows.Forms.PictureBox picAnhXeVao;
    private System.Windows.Forms.Panel pnlCameraHeader;
    private System.Windows.Forms.Label lblLiveBadge;
    private System.Windows.Forms.PictureBox picCamera;
    private System.Windows.Forms.Panel pnlRightContainer;
    private System.Windows.Forms.Panel pnlThaoTacVao;
    private System.Windows.Forms.Label lblTieuDeVao;
    private System.Windows.Forms.Label lblNhanLoaiXe;
    private System.Windows.Forms.Panel pnlLoaiXe;
    private System.Windows.Forms.RadioButton radXeMay;
    private System.Windows.Forms.RadioButton radOTo;
    private System.Windows.Forms.RadioButton radXeDap;
    private System.Windows.Forms.Label lblNhanBienSoVao;
    private System.Windows.Forms.Panel pnlKhungBienSoVao;
    private app_tram.Controls.NoFocusTextBox txtBienSoVao;
    private System.Windows.Forms.Button btnChupBienSoVao;
    private System.Windows.Forms.Button btnXeKhongBienSoVao;
    private System.Windows.Forms.Label lblNhanTheNfcVao;
    private app_tram.Controls.NoFocusTextBox txtMaTheNfcVao;
    private System.Windows.Forms.Label lblThongBaoVao;
    private System.Windows.Forms.Label lblTieuDeLichSuVao;
    private System.Windows.Forms.DataGridView dgvLichSuVao;
    private System.Windows.Forms.Panel pnlThaoTacRa;
    private System.Windows.Forms.Label lblTieuDeRa;
    private System.Windows.Forms.Label lblNhanTheNfcRa;
    private app_tram.Controls.NoFocusTextBox txtMaTheNfcRa;
    private System.Windows.Forms.Panel pnlKhungDoiSoat;
    private System.Windows.Forms.Label lblTieuDeBienSoGoc;
    private System.Windows.Forms.Label lblBienSoDoiSoat;
    private System.Windows.Forms.Label lblGioVaoDoiSoat;
    private System.Windows.Forms.Label lblTieuDeCameraRa;
    private app_tram.Controls.NoFocusTextBox txtBienSoRaDoiSoat;
    private System.Windows.Forms.Label lblGioRaDoiSoat;
    private System.Windows.Forms.Button btnGiaLapSaiBienSo;
    private System.Windows.Forms.Label lblTrangThaiKhop;
    private System.Windows.Forms.Panel pnlKhungTienPhi;
    private System.Windows.Forms.Label lblNhanTienThu;
    private System.Windows.Forms.Label lblChiTietThoiGian;
    private System.Windows.Forms.Label lblSoTienThu;
    private System.Windows.Forms.Panel pnlPhuongThucThanhToan;
    private System.Windows.Forms.Label lblHinhThucThanhToan;
    private System.Windows.Forms.Button btnTienMat;
    private System.Windows.Forms.Button btnChuyenKhoan;
    private System.Windows.Forms.Button btnChoXeRa;
    private System.Windows.Forms.Label lblThongBaoRa;
    private System.Windows.Forms.Label lblTieuDeLichSuRa;
    private System.Windows.Forms.DataGridView dgvLichSuRa;
    private System.Windows.Forms.Timer dongHoTimer;
    private System.Windows.Forms.Timer thongKeTimer;
}
