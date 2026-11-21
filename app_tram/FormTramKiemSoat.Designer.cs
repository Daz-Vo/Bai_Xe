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
        picCamera = new System.Windows.Forms.PictureBox();
        pnlCameraHeader = new System.Windows.Forms.Panel();
        lblLiveBadge = new System.Windows.Forms.Label();
        pnlRightContainer = new System.Windows.Forms.Panel();
        pnlThaoTacVao = new System.Windows.Forms.Panel();
        dgvLichSuVao = new System.Windows.Forms.DataGridView();
        lblTieuDeLichSuVao = new System.Windows.Forms.Label();
        lblThongBaoVao = new System.Windows.Forms.Label();
        txtMaTheNfcVao = new app_tram.Controls.NoFocusTextBox();
        lblNhanTheNfcVao = new System.Windows.Forms.Label();
        txtBienSoVao = new app_tram.Controls.NoFocusTextBox();
        btnChupBienSoVao = new System.Windows.Forms.Button();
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
        ((System.ComponentModel.ISupportInitialize)picCamera).BeginInit();
        pnlCameraHeader.SuspendLayout();
        pnlRightContainer.SuspendLayout();
        pnlThaoTacVao.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuVao).BeginInit();
        pnlLoaiXe.SuspendLayout();
        pnlThaoTacRa.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuRa).BeginInit();
        pnlKhungTienPhi.SuspendLayout();
        pnlKhungDoiSoat.SuspendLayout();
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
        tblKhuVucChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
        tblKhuVucChinh.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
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
        pnlCameraContainer.Controls.Add(picCamera);
        pnlCameraContainer.Controls.Add(pnlCameraHeader);
        pnlCameraContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlCameraContainer.Location = new System.Drawing.Point(13, 13);
        pnlCameraContainer.Name = "pnlCameraContainer";
        pnlCameraContainer.Padding = new System.Windows.Forms.Padding(12);
        pnlCameraContainer.Size = new System.Drawing.Size(678, 578);
        pnlCameraContainer.TabIndex = 0;
        // 
        // picCamera
        // 
        picCamera.BackColor = System.Drawing.Color.Black;
        picCamera.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        picCamera.Dock = System.Windows.Forms.DockStyle.Fill;
        picCamera.Location = new System.Drawing.Point(12, 48);
        picCamera.Name = "picCamera";
        picCamera.Size = new System.Drawing.Size(652, 516);
        picCamera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        picCamera.TabIndex = 1;
        picCamera.TabStop = false;
        // 
        // pnlCameraHeader
        // 
        pnlCameraHeader.Controls.Add(lblLiveBadge);
        pnlCameraHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlCameraHeader.Location = new System.Drawing.Point(12, 12);
        pnlCameraHeader.Name = "pnlCameraHeader";
        pnlCameraHeader.Size = new System.Drawing.Size(652, 36);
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
        pnlThaoTacVao.Controls.Add(btnChupBienSoVao);
        pnlThaoTacVao.Controls.Add(txtBienSoVao);
        pnlThaoTacVao.Controls.Add(lblNhanBienSoVao);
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
        dgvLichSuVao.Location = new System.Drawing.Point(14, 376);
        dgvLichSuVao.Name = "dgvLichSuVao";
        dgvLichSuVao.ReadOnly = true;
        dgvLichSuVao.RowHeadersVisible = false;
        dgvLichSuVao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvLichSuVao.Size = new System.Drawing.Size(524, 188);
        dgvLichSuVao.TabIndex = 11;
        // 
        // lblTieuDeLichSuVao
        // 
        lblTieuDeLichSuVao.AutoSize = true;
        lblTieuDeLichSuVao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTieuDeLichSuVao.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblTieuDeLichSuVao.Location = new System.Drawing.Point(14, 355);
        lblTieuDeLichSuVao.Name = "lblTieuDeLichSuVao";
        lblTieuDeLichSuVao.Size = new System.Drawing.Size(185, 15);
        lblTieuDeLichSuVao.TabIndex = 10;
        lblTieuDeLichSuVao.Text = "📋 Các lượt xe vừa vào trong ca:";
        // 
        // lblThongBaoVao
        // 
        lblThongBaoVao.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblThongBaoVao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        lblThongBaoVao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblThongBaoVao.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblThongBaoVao.Location = new System.Drawing.Point(14, 305);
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
        txtMaTheNfcVao.Location = new System.Drawing.Point(14, 260);
        txtMaTheNfcVao.Name = "txtMaTheNfcVao";
        txtMaTheNfcVao.PlaceholderText = "Đang chờ quẹt thẻ NFC";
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
        lblNhanTheNfcVao.Location = new System.Drawing.Point(14, 238);
        lblNhanTheNfcVao.Name = "lblNhanTheNfcVao";
        lblNhanTheNfcVao.Size = new System.Drawing.Size(315, 19);
        lblNhanTheNfcVao.TabIndex = 5;
        lblNhanTheNfcVao.Text = "Mã thẻ NFC (Tự động nhận diện từ đầu đọc USB):";
        // 
        // txtBienSoVao
        // 
        txtBienSoVao.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        txtBienSoVao.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        txtBienSoVao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtBienSoVao.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
        txtBienSoVao.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        txtBienSoVao.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
        txtBienSoVao.Location = new System.Drawing.Point(14, 182);
        txtBienSoVao.Name = "txtBienSoVao";
        txtBienSoVao.PlaceholderText = "Ấn Enter hoặc nút Chụp để nhận diện...";
        txtBienSoVao.ReadOnly = true;
        txtBienSoVao.Size = new System.Drawing.Size(375, 32);
        txtBienSoVao.TabIndex = 0;
        txtBienSoVao.TabStop = false;
        txtBienSoVao.KeyDown += txtBienSoVao_KeyDown;
        // 
        // btnChupBienSoVao
        // 
        btnChupBienSoVao.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnChupBienSoVao.BackColor = System.Drawing.Color.FromArgb(14, 116, 144);
        btnChupBienSoVao.Cursor = System.Windows.Forms.Cursors.Hand;
        btnChupBienSoVao.FlatAppearance.BorderSize = 0;
        btnChupBienSoVao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnChupBienSoVao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnChupBienSoVao.ForeColor = System.Drawing.Color.White;
        btnChupBienSoVao.Location = new System.Drawing.Point(395, 181);
        btnChupBienSoVao.Name = "btnChupBienSoVao";
        btnChupBienSoVao.Size = new System.Drawing.Size(143, 34);
        btnChupBienSoVao.TabIndex = 5;
        btnChupBienSoVao.TabStop = false;
        btnChupBienSoVao.Text = "📸 Chụp (Space)";
        btnChupBienSoVao.UseVisualStyleBackColor = false;
        btnChupBienSoVao.Click += btnChupBienSoVao_Click;
        // 
        // lblNhanBienSoVao
        // 
        lblNhanBienSoVao.AutoSize = true;
        lblNhanBienSoVao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        lblNhanBienSoVao.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblNhanBienSoVao.Location = new System.Drawing.Point(14, 159);
        lblNhanBienSoVao.Name = "lblNhanBienSoVao";
        lblNhanBienSoVao.Size = new System.Drawing.Size(335, 19);
        lblNhanBienSoVao.TabIndex = 3;
        lblNhanBienSoVao.Text = "Biển số xe vào (AI tự động nhận diện từ camera):";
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
        pnlThaoTacRa.Controls.Add(pnlKhungTienPhi);
        pnlThaoTacRa.Controls.Add(pnlKhungDoiSoat);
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
        dgvLichSuRa.Location = new System.Drawing.Point(14, 465);
        dgvLichSuRa.Name = "dgvLichSuRa";
        dgvLichSuRa.ReadOnly = true;
        dgvLichSuRa.RowHeadersVisible = false;
        dgvLichSuRa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvLichSuRa.Size = new System.Drawing.Size(524, 99);
        dgvLichSuRa.TabIndex = 9;
        // 
        // lblTieuDeLichSuRa
        // 
        lblTieuDeLichSuRa.AutoSize = true;
        lblTieuDeLichSuRa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblTieuDeLichSuRa.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblTieuDeLichSuRa.Location = new System.Drawing.Point(14, 444);
        lblTieuDeLichSuRa.Name = "lblTieuDeLichSuRa";
        lblTieuDeLichSuRa.Size = new System.Drawing.Size(176, 15);
        lblTieuDeLichSuRa.TabIndex = 8;
        lblTieuDeLichSuRa.Text = "📋 Các lượt xe vừa ra trong ca:";
        // 
        // lblThongBaoRa
        // 
        lblThongBaoRa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblThongBaoRa.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblThongBaoRa.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblThongBaoRa.Location = new System.Drawing.Point(14, 415);
        lblThongBaoRa.Name = "lblThongBaoRa";
        lblThongBaoRa.Size = new System.Drawing.Size(524, 25);
        lblThongBaoRa.TabIndex = 7;
        lblThongBaoRa.Text = "Trạng thái: Sẵn sàng kiểm soát xe ra";
        lblThongBaoRa.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // btnChoXeRa
        // 
        btnChoXeRa.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        btnChoXeRa.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
        btnChoXeRa.Cursor = System.Windows.Forms.Cursors.Hand;
        btnChoXeRa.FlatAppearance.BorderSize = 0;
        btnChoXeRa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnChoXeRa.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        btnChoXeRa.ForeColor = System.Drawing.Color.White;
        btnChoXeRa.Location = new System.Drawing.Point(14, 355);
        btnChoXeRa.Name = "btnChoXeRa";
        btnChoXeRa.Size = new System.Drawing.Size(524, 52);
        btnChoXeRa.TabIndex = 6;
        btnChoXeRa.TabStop = false;
        btnChoXeRa.Text = "💰 XÁC NHẬN THU TIỀN && CHO XE RA (Enter / F9)";
        btnChoXeRa.UseVisualStyleBackColor = false;
        btnChoXeRa.Click += btnChoXeRa_Click;
        // 
        // pnlKhungTienPhi
        // 
        pnlKhungTienPhi.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        pnlKhungTienPhi.BackColor = System.Drawing.Color.FromArgb(24, 33, 56);
        pnlKhungTienPhi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pnlKhungTienPhi.Controls.Add(lblSoTienThu);
        pnlKhungTienPhi.Controls.Add(lblChiTietThoiGian);
        pnlKhungTienPhi.Controls.Add(lblNhanTienThu);
        pnlKhungTienPhi.Location = new System.Drawing.Point(14, 250);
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
        pnlKhungDoiSoat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
        pnlKhungDoiSoat.Location = new System.Drawing.Point(14, 115);
        pnlKhungDoiSoat.Name = "pnlKhungDoiSoat";
        pnlKhungDoiSoat.Padding = new System.Windows.Forms.Padding(8);
        pnlKhungDoiSoat.Size = new System.Drawing.Size(524, 125);
        pnlKhungDoiSoat.TabIndex = 4;
        // 
        // lblTrangThaiKhop
        // 
        lblTrangThaiKhop.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        lblTrangThaiKhop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        lblTrangThaiKhop.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        lblTrangThaiKhop.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblTrangThaiKhop.Location = new System.Drawing.Point(10, 85);
        lblTrangThaiKhop.Name = "lblTrangThaiKhop";
        lblTrangThaiKhop.Size = new System.Drawing.Size(500, 28);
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
        lblGioRaDoiSoat.Location = new System.Drawing.Point(270, 62);
        lblGioRaDoiSoat.Name = "lblGioRaDoiSoat";
        lblGioRaDoiSoat.Size = new System.Drawing.Size(85, 15);
        lblGioRaDoiSoat.TabIndex = 5;
        lblGioRaDoiSoat.Text = "Giờ ra: Hiện tại";
        // 
        // txtBienSoRaDoiSoat
        // 
        txtBienSoRaDoiSoat.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        txtBienSoRaDoiSoat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtBienSoRaDoiSoat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        txtBienSoRaDoiSoat.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
        txtBienSoRaDoiSoat.Location = new System.Drawing.Point(270, 30);
        txtBienSoRaDoiSoat.Name = "txtBienSoRaDoiSoat";
        txtBienSoRaDoiSoat.ReadOnly = true;
        txtBienSoRaDoiSoat.TabStop = false;
        txtBienSoRaDoiSoat.Size = new System.Drawing.Size(240, 29);
        txtBienSoRaDoiSoat.TabIndex = 4;
        txtBienSoRaDoiSoat.Text = "---";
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
        lblGioVaoDoiSoat.Location = new System.Drawing.Point(10, 62);
        lblGioVaoDoiSoat.Name = "lblGioVaoDoiSoat";
        lblGioVaoDoiSoat.Size = new System.Drawing.Size(68, 15);
        lblGioVaoDoiSoat.TabIndex = 2;
        lblGioVaoDoiSoat.Text = "Giờ vào: ---";
        // 
        // lblBienSoDoiSoat
        // 
        lblBienSoDoiSoat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
        lblBienSoDoiSoat.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
        lblBienSoDoiSoat.Location = new System.Drawing.Point(10, 30);
        lblBienSoDoiSoat.Name = "lblBienSoDoiSoat";
        lblBienSoDoiSoat.Size = new System.Drawing.Size(240, 28);
        lblBienSoDoiSoat.TabIndex = 1;
        lblBienSoDoiSoat.Text = "---";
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
        ((System.ComponentModel.ISupportInitialize)picCamera).EndInit();
        pnlCameraHeader.ResumeLayout(false);
        pnlCameraHeader.PerformLayout();
        pnlRightContainer.ResumeLayout(false);
        pnlThaoTacVao.ResumeLayout(false);
        pnlThaoTacVao.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuVao).EndInit();
        pnlLoaiXe.ResumeLayout(false);
        pnlLoaiXe.PerformLayout();
        pnlThaoTacRa.ResumeLayout(false);
        pnlThaoTacRa.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvLichSuRa).EndInit();
        pnlKhungTienPhi.ResumeLayout(false);
        pnlKhungTienPhi.PerformLayout();
        pnlKhungDoiSoat.ResumeLayout(false);
        pnlKhungDoiSoat.PerformLayout();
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
    private app_tram.Controls.NoFocusTextBox txtBienSoVao;
    private System.Windows.Forms.Button btnChupBienSoVao;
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
    private System.Windows.Forms.Button btnChoXeRa;
    private System.Windows.Forms.Label lblThongBaoRa;
    private System.Windows.Forms.Label lblTieuDeLichSuRa;
    private System.Windows.Forms.DataGridView dgvLichSuRa;
    private System.Windows.Forms.Timer dongHoTimer;
    private System.Windows.Forms.Timer thongKeTimer;
}
