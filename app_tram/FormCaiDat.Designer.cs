namespace app_tram;

partial class FormCaiDat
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
        lblHeaderSub = new System.Windows.Forms.Label();
        lblHeaderTitle = new System.Windows.Forms.Label();
        pnlFooter = new System.Windows.Forms.Panel();
        btnLuu = new System.Windows.Forms.Button();
        btnHuy = new System.Windows.Forms.Button();
        pnlBody = new System.Windows.Forms.Panel();
        grpCamera = new System.Windows.Forms.GroupBox();
        lblStatus = new System.Windows.Forms.Label();
        btnTest = new System.Windows.Forms.Button();
        txtRtsp = new System.Windows.Forms.TextBox();
        radRtsp = new System.Windows.Forms.RadioButton();
        cboCamera = new System.Windows.Forms.ComboBox();
        radUsb = new System.Windows.Forms.RadioButton();
        grpCheDoLan = new System.Windows.Forms.GroupBox();
        lblGoiYHaiLan = new System.Windows.Forms.Label();
        radLanRa = new System.Windows.Forms.RadioButton();
        radLanVao = new System.Windows.Forms.RadioButton();
        grpLoaiXeMacDinh = new System.Windows.Forms.GroupBox();
        radXeMayMacDinh = new System.Windows.Forms.RadioButton();
        radOToMacDinh = new System.Windows.Forms.RadioButton();
        radXeDapMacDinh = new System.Windows.Forms.RadioButton();
        grpDauDocNfc = new System.Windows.Forms.GroupBox();
        lblNhanTestNfc = new System.Windows.Forms.Label();
        txtTestNfc = new System.Windows.Forms.TextBox();
        lblHuongDanCongUsb = new System.Windows.Forms.Label();
        btnLamMoiCongUsb = new System.Windows.Forms.Button();
        cboCongUsb = new System.Windows.Forms.ComboBox();
        lblNhanCongUsb = new System.Windows.Forms.Label();
        pnlHeader.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlBody.SuspendLayout();
        grpCamera.SuspendLayout();
        grpCheDoLan.SuspendLayout();
        grpLoaiXeMacDinh.SuspendLayout();
        grpDauDocNfc.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = System.Drawing.Color.FromArgb(28, 37, 65);
        pnlHeader.Controls.Add(lblHeaderSub);
        pnlHeader.Controls.Add(lblHeaderTitle);
        pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        pnlHeader.Location = new System.Drawing.Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
        pnlHeader.Size = new System.Drawing.Size(640, 72);
        pnlHeader.TabIndex = 0;
        // 
        // lblHeaderSub
        // 
        lblHeaderSub.AutoSize = true;
        lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblHeaderSub.Location = new System.Drawing.Point(18, 42);
        lblHeaderSub.Name = "lblHeaderSub";
        lblHeaderSub.Size = new System.Drawing.Size(434, 15);
        lblHeaderSub.TabIndex = 1;
        lblHeaderSub.Text = "Phần mềm hoạt động đơn lẻ - Mỗi cửa sổ phụ trách 1 làn và 1 camera duy nhất";
        // 
        // lblHeaderTitle
        // 
        lblHeaderTitle.AutoSize = true;
        lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        lblHeaderTitle.ForeColor = System.Drawing.Color.White;
        lblHeaderTitle.Location = new System.Drawing.Point(16, 15);
        lblHeaderTitle.Name = "lblHeaderTitle";
        lblHeaderTitle.Size = new System.Drawing.Size(350, 21);
        lblHeaderTitle.TabIndex = 0;
        lblHeaderTitle.Text = "⚙️ CẤU HÌNH TRẠM KIỂM SOÁT ĐƠN LÀN";
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = System.Drawing.Color.FromArgb(28, 37, 65);
        pnlFooter.Controls.Add(btnLuu);
        pnlFooter.Controls.Add(btnHuy);
        pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
        pnlFooter.Location = new System.Drawing.Point(0, 440);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Size = new System.Drawing.Size(640, 60);
        pnlFooter.TabIndex = 1;
        // 
        // btnLuu
        // 
        btnLuu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnLuu.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
        btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLuu.FlatAppearance.BorderSize = 0;
        btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLuu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        btnLuu.ForeColor = System.Drawing.Color.White;
        btnLuu.Location = new System.Drawing.Point(474, 12);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new System.Drawing.Size(150, 36);
        btnLuu.TabIndex = 0;
        btnLuu.TabStop = false;
        btnLuu.Text = "💾 LƯU CẤU HÌNH";
        btnLuu.UseVisualStyleBackColor = false;
        btnLuu.Click += btnLuu_Click;
        // 
        // btnHuy
        // 
        btnHuy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        btnHuy.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
        btnHuy.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        btnHuy.FlatAppearance.BorderSize = 0;
        btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnHuy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        btnHuy.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
        btnHuy.Location = new System.Drawing.Point(362, 12);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new System.Drawing.Size(100, 36);
        btnHuy.TabIndex = 1;
        btnHuy.Text = "Đóng";
        btnHuy.UseVisualStyleBackColor = false;
        // 
        // pnlBody
        // 
        pnlBody.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        pnlBody.Controls.Add(grpCamera);
        pnlBody.Controls.Add(grpDauDocNfc);
        pnlBody.Controls.Add(grpLoaiXeMacDinh);
        pnlBody.Controls.Add(grpCheDoLan);
        pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlBody.Location = new System.Drawing.Point(0, 72);
        pnlBody.Name = "pnlBody";
        pnlBody.Padding = new System.Windows.Forms.Padding(16);
        pnlBody.Size = new System.Drawing.Size(640, 488);
        pnlBody.TabIndex = 2;
        // 
        // grpCamera
        // 
        grpCamera.BackColor = System.Drawing.Color.FromArgb(28, 37, 65);
        grpCamera.Controls.Add(lblStatus);
        grpCamera.Controls.Add(btnTest);
        grpCamera.Controls.Add(txtRtsp);
        grpCamera.Controls.Add(radRtsp);
        grpCamera.Controls.Add(cboCamera);
        grpCamera.Controls.Add(radUsb);
        grpCamera.Dock = System.Windows.Forms.DockStyle.Fill;
        grpCamera.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        grpCamera.ForeColor = System.Drawing.Color.FromArgb(254, 243, 199);
        grpCamera.Location = new System.Drawing.Point(16, 146);
        grpCamera.Name = "grpCamera";
        grpCamera.Padding = new System.Windows.Forms.Padding(14);
        grpCamera.Size = new System.Drawing.Size(608, 168);
        grpCamera.TabIndex = 1;
        grpCamera.TabStop = false;
        grpCamera.Text = "  📷 CẤU HÌNH CAMERA CỦA TRẠM  ";
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        lblStatus.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblStatus.Location = new System.Drawing.Point(202, 126);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new System.Drawing.Size(126, 15);
        lblStatus.TabIndex = 5;
        lblStatus.Text = "Trạng thái: Chưa kiểm tra";
        // 
        // btnTest
        // 
        btnTest.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnTest.Cursor = System.Windows.Forms.Cursors.Hand;
        btnTest.FlatAppearance.BorderSize = 0;
        btnTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTest.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        btnTest.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
        btnTest.Location = new System.Drawing.Point(20, 118);
        btnTest.Name = "btnTest";
        btnTest.Size = new System.Drawing.Size(168, 32);
        btnTest.TabIndex = 4;
        btnTest.Text = "🔍 Thử kết nối Camera";
        btnTest.UseVisualStyleBackColor = false;
        btnTest.Click += btnTest_Click;
        // 
        // txtRtsp
        // 
        txtRtsp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        txtRtsp.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        txtRtsp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtRtsp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        txtRtsp.ForeColor = System.Drawing.Color.White;
        txtRtsp.Location = new System.Drawing.Point(180, 75);
        txtRtsp.Name = "txtRtsp";
        txtRtsp.PlaceholderText = "rtsp://admin:pass@192.168.1.100:554/stream1";
        txtRtsp.Size = new System.Drawing.Size(410, 24);
        txtRtsp.TabIndex = 3;
        // 
        // radRtsp
        // 
        radRtsp.AutoSize = true;
        radRtsp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        radRtsp.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        radRtsp.Location = new System.Drawing.Point(20, 76);
        radRtsp.Name = "radRtsp";
        radRtsp.Size = new System.Drawing.Size(147, 21);
        radRtsp.TabIndex = 2;
        radRtsp.Text = "Camera IP (RTSP URL):";
        radRtsp.UseVisualStyleBackColor = true;
        radRtsp.CheckedChanged += radRtsp_CheckedChanged;
        // 
        // cboCamera
        // 
        cboCamera.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        cboCamera.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        cboCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboCamera.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        cboCamera.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        cboCamera.ForeColor = System.Drawing.Color.White;
        cboCamera.FormattingEnabled = true;
        cboCamera.Location = new System.Drawing.Point(180, 32);
        cboCamera.Name = "cboCamera";
        cboCamera.Size = new System.Drawing.Size(410, 25);
        cboCamera.TabIndex = 1;
        // 
        // radUsb
        // 
        radUsb.AutoSize = true;
        radUsb.Checked = true;
        radUsb.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        radUsb.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        radUsb.Location = new System.Drawing.Point(20, 34);
        radUsb.Name = "radUsb";
        radUsb.Size = new System.Drawing.Size(133, 21);
        radUsb.TabIndex = 0;
        radUsb.TabStop = true;
        radUsb.Text = "Webcam cổng USB:";
        radUsb.UseVisualStyleBackColor = true;
        radUsb.CheckedChanged += radUsb_CheckedChanged;
        // 
        // grpCheDoLan
        // 
        grpCheDoLan.BackColor = System.Drawing.Color.FromArgb(28, 37, 65);
        grpCheDoLan.Controls.Add(lblGoiYHaiLan);
        grpCheDoLan.Controls.Add(radLanRa);
        grpCheDoLan.Controls.Add(radLanVao);
        grpCheDoLan.Dock = System.Windows.Forms.DockStyle.Top;
        grpCheDoLan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        grpCheDoLan.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
        grpCheDoLan.Location = new System.Drawing.Point(16, 16);
        grpCheDoLan.Name = "grpCheDoLan";
        grpCheDoLan.Padding = new System.Windows.Forms.Padding(14);
        grpCheDoLan.Size = new System.Drawing.Size(608, 130);
        grpCheDoLan.TabIndex = 0;
        grpCheDoLan.TabStop = false;
        grpCheDoLan.Text = "  🏷️ CHỨC NĂNG LÀN CHO CỬA SỔ PHẦN MỀM NÀY  ";
        // 
        // lblGoiYHaiLan
        // 
        lblGoiYHaiLan.AutoSize = true;
        lblGoiYHaiLan.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
        lblGoiYHaiLan.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblGoiYHaiLan.Location = new System.Drawing.Point(20, 96);
        lblGoiYHaiLan.Name = "lblGoiYHaiLan";
        lblGoiYHaiLan.Size = new System.Drawing.Size(460, 15);
        lblGoiYHaiLan.TabIndex = 2;
        lblGoiYHaiLan.Text = "💡 Để quản lý cả 2 làn trên 1 máy tính: Hãy mở thêm 1 cửa sổ phần mềm nữa và chọn Làn Ra.";
        // 
        // radLanRa
        // 
        radLanRa.AutoSize = true;
        radLanRa.Cursor = System.Windows.Forms.Cursors.Hand;
        radLanRa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        radLanRa.ForeColor = System.Drawing.Color.FromArgb(248, 113, 113);
        radLanRa.Location = new System.Drawing.Point(20, 64);
        radLanRa.Name = "radLanRa";
        radLanRa.Size = new System.Drawing.Size(370, 23);
        radLanRa.TabIndex = 1;
        radLanRa.Text = "🔴 LÀN RA (Check - Out: Quẹt thẻ, đối soát & xe ra)";
        radLanRa.UseVisualStyleBackColor = true;
        radLanRa.CheckedChanged += radCheDoLan_CheckedChanged;
        // 
        // radLanVao
        // 
        radLanVao.AutoSize = true;
        radLanVao.Checked = true;
        radLanVao.Cursor = System.Windows.Forms.Cursors.Hand;
        radLanVao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        radLanVao.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        radLanVao.Location = new System.Drawing.Point(20, 32);
        radLanVao.Name = "radLanVao";
        radLanVao.Size = new System.Drawing.Size(374, 23);
        radLanVao.TabIndex = 0;
        radLanVao.TabStop = true;
        radLanVao.Text = "🟢 LÀN VÀO (Check - In: Tạo phiếu & kiểm soát xe vào)";
        radLanVao.UseVisualStyleBackColor = true;
        radLanVao.CheckedChanged += radCheDoLan_CheckedChanged;
        // 
        // grpLoaiXeMacDinh
        // 
        grpLoaiXeMacDinh.BackColor = System.Drawing.Color.FromArgb(28, 37, 65);
        grpLoaiXeMacDinh.Controls.Add(radXeDapMacDinh);
        grpLoaiXeMacDinh.Controls.Add(radOToMacDinh);
        grpLoaiXeMacDinh.Controls.Add(radXeMayMacDinh);
        grpLoaiXeMacDinh.Dock = System.Windows.Forms.DockStyle.Top;
        grpLoaiXeMacDinh.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        grpLoaiXeMacDinh.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        grpLoaiXeMacDinh.Location = new System.Drawing.Point(16, 146);
        grpLoaiXeMacDinh.Name = "grpLoaiXeMacDinh";
        grpLoaiXeMacDinh.Padding = new System.Windows.Forms.Padding(14);
        grpLoaiXeMacDinh.Size = new System.Drawing.Size(608, 72);
        grpLoaiXeMacDinh.TabIndex = 1;
        grpLoaiXeMacDinh.TabStop = false;
        grpLoaiXeMacDinh.Text = "  🏍️ LOẠI PHƯƠNG TIỆN MẶC ĐỊNH CHO TRẠM  ";
        // 
        // radXeMayMacDinh
        // 
        radXeMayMacDinh.AutoSize = true;
        radXeMayMacDinh.Checked = true;
        radXeMayMacDinh.Cursor = System.Windows.Forms.Cursors.Hand;
        radXeMayMacDinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        radXeMayMacDinh.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        radXeMayMacDinh.Location = new System.Drawing.Point(20, 30);
        radXeMayMacDinh.Name = "radXeMayMacDinh";
        radXeMayMacDinh.Size = new System.Drawing.Size(104, 23);
        radXeMayMacDinh.TabIndex = 0;
        radXeMayMacDinh.TabStop = true;
        radXeMayMacDinh.Text = "🏍️ Xe máy";
        radXeMayMacDinh.UseVisualStyleBackColor = true;
        // 
        // radOToMacDinh
        // 
        radOToMacDinh.AutoSize = true;
        radOToMacDinh.Cursor = System.Windows.Forms.Cursors.Hand;
        radOToMacDinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        radOToMacDinh.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        radOToMacDinh.Location = new System.Drawing.Point(180, 30);
        radOToMacDinh.Name = "radOToMacDinh";
        radOToMacDinh.Size = new System.Drawing.Size(155, 23);
        radOToMacDinh.TabIndex = 1;
        radOToMacDinh.Text = "🚗 Ô tô (4-7 chỗ)";
        radOToMacDinh.UseVisualStyleBackColor = true;
        // 
        // radXeDapMacDinh
        // 
        radXeDapMacDinh.AutoSize = true;
        radXeDapMacDinh.Cursor = System.Windows.Forms.Cursors.Hand;
        radXeDapMacDinh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        radXeDapMacDinh.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        radXeDapMacDinh.Location = new System.Drawing.Point(380, 30);
        radXeDapMacDinh.Name = "radXeDapMacDinh";
        radXeDapMacDinh.Size = new System.Drawing.Size(175, 23);
        radXeDapMacDinh.TabIndex = 2;
        radXeDapMacDinh.Text = "🚲 Xe đạp / Xe điện";
        radXeDapMacDinh.UseVisualStyleBackColor = true;
        // 
        // grpDauDocNfc
        // 
        grpDauDocNfc.BackColor = System.Drawing.Color.FromArgb(28, 37, 65);
        grpDauDocNfc.Controls.Add(txtTestNfc);
        grpDauDocNfc.Controls.Add(lblNhanTestNfc);
        grpDauDocNfc.Controls.Add(lblHuongDanCongUsb);
        grpDauDocNfc.Controls.Add(btnLamMoiCongUsb);
        grpDauDocNfc.Controls.Add(cboCongUsb);
        grpDauDocNfc.Controls.Add(lblNhanCongUsb);
        grpDauDocNfc.Dock = System.Windows.Forms.DockStyle.Top;
        grpDauDocNfc.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        grpDauDocNfc.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
        grpDauDocNfc.Location = new System.Drawing.Point(16, 218);
        grpDauDocNfc.Name = "grpDauDocNfc";
        grpDauDocNfc.Padding = new System.Windows.Forms.Padding(14);
        grpDauDocNfc.Size = new System.Drawing.Size(608, 126);
        grpDauDocNfc.TabIndex = 2;
        grpDauDocNfc.TabStop = false;
        grpDauDocNfc.Text = "  💳 ĐẦU ĐỌC THẺ NFC / RFID (CỔNG USB)  ";
        // 
        // lblNhanCongUsb
        // 
        lblNhanCongUsb.AutoSize = true;
        lblNhanCongUsb.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        lblNhanCongUsb.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblNhanCongUsb.Location = new System.Drawing.Point(20, 32);
        lblNhanCongUsb.Name = "lblNhanCongUsb";
        lblNhanCongUsb.Size = new System.Drawing.Size(160, 17);
        lblNhanCongUsb.TabIndex = 0;
        lblNhanCongUsb.Text = "Cổng kết nối đầu đọc:";
        // 
        // cboCongUsb
        // 
        cboCongUsb.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        cboCongUsb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cboCongUsb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        cboCongUsb.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        cboCongUsb.ForeColor = System.Drawing.Color.White;
        cboCongUsb.FormattingEnabled = true;
        cboCongUsb.Location = new System.Drawing.Point(190, 29);
        cboCongUsb.Name = "cboCongUsb";
        cboCongUsb.Size = new System.Drawing.Size(260, 25);
        cboCongUsb.TabIndex = 1;
        // 
        // btnLamMoiCongUsb
        // 
        btnLamMoiCongUsb.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
        btnLamMoiCongUsb.Cursor = System.Windows.Forms.Cursors.Hand;
        btnLamMoiCongUsb.FlatAppearance.BorderSize = 0;
        btnLamMoiCongUsb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnLamMoiCongUsb.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        btnLamMoiCongUsb.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        btnLamMoiCongUsb.Location = new System.Drawing.Point(460, 27);
        btnLamMoiCongUsb.Name = "btnLamMoiCongUsb";
        btnLamMoiCongUsb.Size = new System.Drawing.Size(130, 28);
        btnLamMoiCongUsb.TabIndex = 2;
        btnLamMoiCongUsb.Text = "🔄 Quét lại cổng";
        btnLamMoiCongUsb.UseVisualStyleBackColor = false;
        btnLamMoiCongUsb.Click += btnLamMoiCongUsb_Click;
        // 
        // lblHuongDanCongUsb
        // 
        lblHuongDanCongUsb.AutoSize = true;
        lblHuongDanCongUsb.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
        lblHuongDanCongUsb.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
        lblHuongDanCongUsb.Location = new System.Drawing.Point(20, 60);
        lblHuongDanCongUsb.Name = "lblHuongDanCongUsb";
        lblHuongDanCongUsb.Size = new System.Drawing.Size(535, 15);
        lblHuongDanCongUsb.TabIndex = 3;
        lblHuongDanCongUsb.Text = "💡 Đầu đọc thẻ cắm qua cổng USB laptop hoạt động tự động. Chỉ cần cắm cáp USB và quẹt thẻ.";
        // 
        // lblNhanTestNfc
        // 
        lblNhanTestNfc.AutoSize = true;
        lblNhanTestNfc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        lblNhanTestNfc.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
        lblNhanTestNfc.Location = new System.Drawing.Point(20, 88);
        lblNhanTestNfc.Name = "lblNhanTestNfc";
        lblNhanTestNfc.Size = new System.Drawing.Size(160, 17);
        lblNhanTestNfc.TabIndex = 4;
        lblNhanTestNfc.Text = "Dữ liệu quẹt thử thẻ:";
        // 
        // txtTestNfc
        // 
        txtTestNfc.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        txtTestNfc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtTestNfc.Cursor = System.Windows.Forms.Cursors.Default;
        txtTestNfc.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        txtTestNfc.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
        txtTestNfc.Location = new System.Drawing.Point(190, 85);
        txtTestNfc.Name = "txtTestNfc";
        txtTestNfc.PlaceholderText = "🟢 Đang chờ quẹt thẻ thử vào đầu đọc USB...";
        txtTestNfc.ReadOnly = true;
        txtTestNfc.Size = new System.Drawing.Size(400, 24);
        txtTestNfc.TabIndex = 5;
        txtTestNfc.TabStop = false;
        // 
        // FormCaiDat
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
        CancelButton = btnHuy;
        ClientSize = new System.Drawing.Size(640, 660);
        Controls.Add(pnlBody);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormCaiDat";
        ShowInTaskbar = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Cài đặt";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        grpCamera.ResumeLayout(false);
        grpCamera.PerformLayout();
        grpCheDoLan.ResumeLayout(false);
        grpCheDoLan.PerformLayout();
        grpLoaiXeMacDinh.ResumeLayout(false);
        grpLoaiXeMacDinh.PerformLayout();
        grpDauDocNfc.ResumeLayout(false);
        grpDauDocNfc.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblHeaderTitle;
    private System.Windows.Forms.Label lblHeaderSub;
    private System.Windows.Forms.Panel pnlFooter;
    private System.Windows.Forms.Button btnLuu;
    private System.Windows.Forms.Button btnHuy;
    private System.Windows.Forms.Panel pnlBody;
    private System.Windows.Forms.GroupBox grpCheDoLan;
    private System.Windows.Forms.RadioButton radLanVao;
    private System.Windows.Forms.RadioButton radLanRa;
    private System.Windows.Forms.Label lblGoiYHaiLan;
    private System.Windows.Forms.GroupBox grpLoaiXeMacDinh;
    private System.Windows.Forms.RadioButton radXeMayMacDinh;
    private System.Windows.Forms.RadioButton radOToMacDinh;
    private System.Windows.Forms.RadioButton radXeDapMacDinh;
    private System.Windows.Forms.GroupBox grpDauDocNfc;
    private System.Windows.Forms.Label lblNhanCongUsb;
    private System.Windows.Forms.ComboBox cboCongUsb;
    private System.Windows.Forms.Button btnLamMoiCongUsb;
    private System.Windows.Forms.Label lblHuongDanCongUsb;
    private System.Windows.Forms.Label lblNhanTestNfc;
    private System.Windows.Forms.TextBox txtTestNfc;
    private System.Windows.Forms.GroupBox grpCamera;
    private System.Windows.Forms.RadioButton radUsb;
    private System.Windows.Forms.ComboBox cboCamera;
    private System.Windows.Forms.RadioButton radRtsp;
    private System.Windows.Forms.TextBox txtRtsp;
    private System.Windows.Forms.Button btnTest;
    private System.Windows.Forms.Label lblStatus;
}
