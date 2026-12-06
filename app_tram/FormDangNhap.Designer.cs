namespace app_tram;

partial class FormDangNhap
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
        pnlHeader = new System.Windows.Forms.Panel();
        lblSubHeader = new System.Windows.Forms.Label();
        lblHeader = new System.Windows.Forms.Label();
        lblIcon = new System.Windows.Forms.Label();
        pnlCard = new System.Windows.Forms.Panel();
        btnThoat = new System.Windows.Forms.Button();
        btnDangNhap = new System.Windows.Forms.Button();
        lblThongBao = new System.Windows.Forms.Label();
        chkHienMatKhau = new System.Windows.Forms.CheckBox();
        txtMatKhau = new System.Windows.Forms.TextBox();
        lblMatKhau = new System.Windows.Forms.Label();
        txtTenDangNhap = new System.Windows.Forms.TextBox();
        lblTenDangNhap = new System.Windows.Forms.Label();
        pnlHeader.SuspendLayout();
        pnlCard.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(28, 37, 65);
        pnlHeader.Controls.Add(lblSubHeader);
        pnlHeader.Controls.Add(lblHeader);
        pnlHeader.Controls.Add(lblIcon);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new System.Drawing.Size(460, 95);
        pnlHeader.TabIndex = 0;
        // 
        // lblSubHeader
        // 
        lblSubHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblSubHeader.Location = new System.Drawing.Point(75, 48);
        lblSubHeader.Name = "lblSubHeader";
        lblSubHeader.Size = new System.Drawing.Size(360, 20);
        lblSubHeader.TabIndex = 2;
        lblSubHeader.Text = "Đăng nhập ca trực trạm kiểm soát bãi xe";
        // 
        // lblHeader
        // 
        lblHeader.AutoSize = true;
        lblHeader.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        lblHeader.ForeColor = System.Drawing.Color.White;
        lblHeader.Location = new System.Drawing.Point(75, 20);
        lblHeader.Name = "lblHeader";
        lblHeader.Size = new System.Drawing.Size(325, 23);
        lblHeader.TabIndex = 1;
        lblHeader.Text = "HỆ THỐNG QUẢN LÝ BÃI ĐỖ XE";
        // 
        // lblIcon
        // 
        lblIcon.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        lblIcon.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
        lblIcon.Location = new System.Drawing.Point(12, 12);
        lblIcon.Name = "lblIcon";
        lblIcon.Size = new System.Drawing.Size(57, 65);
        lblIcon.TabIndex = 0;
        lblIcon.Text = "🅿️";
        lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // pnlCard
        // 
        pnlCard.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        pnlCard.Controls.Add(btnThoat);
        pnlCard.Controls.Add(btnDangNhap);
        pnlCard.Controls.Add(lblThongBao);
        pnlCard.Controls.Add(chkHienMatKhau);
        pnlCard.Controls.Add(txtMatKhau);
        pnlCard.Controls.Add(lblMatKhau);
        pnlCard.Controls.Add(txtTenDangNhap);
        pnlCard.Controls.Add(lblTenDangNhap);
        pnlCard.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlCard.Location = new System.Drawing.Point(0, 95);
        pnlCard.Name = "pnlCard";
        pnlCard.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
        pnlCard.Size = new System.Drawing.Size(460, 365);
        pnlCard.TabIndex = 1;
        // 
        // btnThoat
        // 
        btnThoat.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnThoat.FlatAppearance.BorderSize = 0;
        btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnThoat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        btnThoat.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnThoat.Location = new System.Drawing.Point(30, 305);
        btnThoat.Name = "btnThoat";
        btnThoat.Size = new System.Drawing.Size(400, 35);
        btnThoat.TabIndex = 7;
        btnThoat.Text = "✕ Thoát Ứng Dụng";
        btnThoat.UseVisualStyleBackColor = false;
        btnThoat.Click += BtnThoat_Click;
        // 
        // btnDangNhap
        // 
        btnDangNhap.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
        btnDangNhap.Cursor = System.Windows.Forms.Cursors.Hand;
        btnDangNhap.FlatAppearance.BorderSize = 0;
        btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        btnDangNhap.ForeColor = System.Drawing.Color.White;
        btnDangNhap.Location = new System.Drawing.Point(30, 250);
        btnDangNhap.Name = "btnDangNhap";
        btnDangNhap.Size = new System.Drawing.Size(400, 45);
        btnDangNhap.TabIndex = 6;
        btnDangNhap.Text = "🔑 ĐĂNG NHẬP VÀO CA TRỰC";
        btnDangNhap.UseVisualStyleBackColor = false;
        btnDangNhap.Click += BtnDangNhap_Click;
        // 
        // lblThongBao
        // 
        lblThongBao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        lblThongBao.ForeColor = System.Drawing.Color.FromArgb(248, 113, 113);
        lblThongBao.Location = new System.Drawing.Point(30, 205);
        lblThongBao.Name = "lblThongBao";
        lblThongBao.Size = new System.Drawing.Size(400, 35);
        lblThongBao.TabIndex = 5;
        lblThongBao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // chkHienMatKhau
        // 
        chkHienMatKhau.AutoSize = true;
        chkHienMatKhau.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        chkHienMatKhau.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        chkHienMatKhau.Location = new System.Drawing.Point(30, 175);
        chkHienMatKhau.Name = "chkHienMatKhau";
        chkHienMatKhau.Size = new System.Drawing.Size(126, 21);
        chkHienMatKhau.TabIndex = 4;
        chkHienMatKhau.Text = "Hiển thị mật khẩu";
        chkHienMatKhau.UseVisualStyleBackColor = true;
        chkHienMatKhau.CheckedChanged += ChkHienMatKhau_CheckedChanged;
        // 
        // txtMatKhau
        // 
        txtMatKhau.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        txtMatKhau.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtMatKhau.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        txtMatKhau.ForeColor = System.Drawing.Color.White;
        txtMatKhau.Location = new System.Drawing.Point(30, 135);
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.PasswordChar = '●';
        txtMatKhau.PlaceholderText = "Nhập mật khẩu...";
        txtMatKhau.Size = new System.Drawing.Size(400, 29);
        txtMatKhau.TabIndex = 3;
        txtMatKhau.Text = "";
        txtMatKhau.KeyDown += TxtMatKhau_KeyDown;
        // 
        // lblMatKhau
        // 
        lblMatKhau.AutoSize = true;
        lblMatKhau.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        lblMatKhau.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblMatKhau.Location = new System.Drawing.Point(30, 110);
        lblMatKhau.Name = "lblMatKhau";
        lblMatKhau.Size = new System.Drawing.Size(76, 19);
        lblMatKhau.TabIndex = 2;
        lblMatKhau.Text = "Mật khẩu:";
        // 
        // txtTenDangNhap
        // 
        txtTenDangNhap.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
        txtTenDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        txtTenDangNhap.ForeColor = System.Drawing.Color.White;
        txtTenDangNhap.Location = new System.Drawing.Point(30, 55);
        txtTenDangNhap.Name = "txtTenDangNhap";
        txtTenDangNhap.PlaceholderText = "Nhập tên đăng nhập...";
        txtTenDangNhap.Size = new System.Drawing.Size(400, 29);
        txtTenDangNhap.TabIndex = 1;
        txtTenDangNhap.Text = "";
        txtTenDangNhap.KeyDown += TxtTenDangNhap_KeyDown;
        // 
        // lblTenDangNhap
        // 
        lblTenDangNhap.AutoSize = true;
        lblTenDangNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        lblTenDangNhap.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblTenDangNhap.Location = new System.Drawing.Point(30, 30);
        lblTenDangNhap.Name = "lblTenDangNhap";
        lblTenDangNhap.Size = new System.Drawing.Size(113, 19);
        lblTenDangNhap.TabIndex = 0;
        lblTenDangNhap.Text = "Tên đăng nhập:";
        // 
        // FormDangNhap
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        ClientSize = new System.Drawing.Size(460, 460);
        Controls.Add(pnlCard);
        Controls.Add(pnlHeader);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormDangNhap";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Đăng Nhập Ca Trực - Hệ Thống Bãi Đỗ Xe";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlCard.ResumeLayout(false);
        pnlCard.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblIcon;
    private System.Windows.Forms.Label lblHeader;
    private System.Windows.Forms.Label lblSubHeader;
    private System.Windows.Forms.Panel pnlCard;
    private System.Windows.Forms.Label lblTenDangNhap;
    private System.Windows.Forms.TextBox txtTenDangNhap;
    private System.Windows.Forms.Label lblMatKhau;
    private System.Windows.Forms.TextBox txtMatKhau;
    private System.Windows.Forms.CheckBox chkHienMatKhau;
    private System.Windows.Forms.Label lblThongBao;
    private System.Windows.Forms.Button btnDangNhap;
    private System.Windows.Forms.Button btnThoat;
}
