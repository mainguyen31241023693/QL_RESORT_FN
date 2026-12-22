namespace QL_RESORT
{
    partial class frmCheckIn
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtKhachHang = new System.Windows.Forms.TextBox();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.txtMaDatPhong = new System.Windows.Forms.TextBox();
            this.lblMaDatPhong = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkXacNhanSoLuong = new System.Windows.Forms.CheckBox();
            this.txtSoNguoiO = new System.Windows.Forms.TextBox();
            this.txtTenPhong = new System.Windows.Forms.TextBox();
            this.txtMaDP = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpNgayTra = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayNhan = new System.Windows.Forms.DateTimePicker();
            this.dtpNgayCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblNgayTra = new System.Windows.Forms.Label();
            this.lblNgayNhan = new System.Windows.Forms.Label();
            this.lblNgayCheckIn = new System.Windows.Forms.Label();
            this.txtNhanVienDat = new System.Windows.Forms.TextBox();
            this.txtTrangThaiDatPhong = new System.Windows.Forms.TextBox();
            this.txtSoDienThoai = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTenKhachHang = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvDSDatPhong = new System.Windows.Forms.DataGridView();
            this.dgvChiTietDP = new System.Windows.Forms.DataGridView();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSDatPhong)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietDP)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtKhachHang);
            this.groupBox1.Controls.Add(this.lblKhachHang);
            this.groupBox1.Controls.Add(this.btnLamMoi);
            this.groupBox1.Controls.Add(this.btnTimKiem);
            this.groupBox1.Controls.Add(this.txtMaDatPhong);
            this.groupBox1.Controls.Add(this.lblMaDatPhong);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.groupBox1.Location = new System.Drawing.Point(19, 1);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.groupBox1.Size = new System.Drawing.Size(1259, 95);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "TRA CỨU ĐƠN ĐẶT PHÒNG";
            // 
            // txtKhachHang
            // 
            this.txtKhachHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKhachHang.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtKhachHang.Location = new System.Drawing.Point(468, 51);
            this.txtKhachHang.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtKhachHang.MaxLength = 10;
            this.txtKhachHang.Name = "txtKhachHang";
            this.txtKhachHang.Size = new System.Drawing.Size(397, 30);
            this.txtKhachHang.TabIndex = 5;
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKhachHang.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblKhachHang.Location = new System.Drawing.Point(464, 26);
            this.lblKhachHang.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(101, 23);
            this.lblKhachHang.TabIndex = 4;
            this.lblKhachHang.Text = "Khách hàng";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(235)))), ((int)(((byte)(230)))));
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(53)))), ((int)(((byte)(47)))));
            this.btnLamMoi.Location = new System.Drawing.Point(1106, 44);
            this.btnLamMoi.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(141, 40);
            this.btnLamMoi.TabIndex = 3;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.btnTimKiem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.ForeColor = System.Drawing.Color.White;
            this.btnTimKiem.Location = new System.Drawing.Point(929, 44);
            this.btnTimKiem.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(141, 40);
            this.btnTimKiem.TabIndex = 2;
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // txtMaDatPhong
            // 
            this.txtMaDatPhong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaDatPhong.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaDatPhong.Location = new System.Drawing.Point(16, 51);
            this.txtMaDatPhong.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtMaDatPhong.MaxLength = 10;
            this.txtMaDatPhong.Name = "txtMaDatPhong";
            this.txtMaDatPhong.Size = new System.Drawing.Size(397, 30);
            this.txtMaDatPhong.TabIndex = 1;
            // 
            // lblMaDatPhong
            // 
            this.lblMaDatPhong.AutoSize = true;
            this.lblMaDatPhong.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMaDatPhong.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblMaDatPhong.Location = new System.Drawing.Point(12, 26);
            this.lblMaDatPhong.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMaDatPhong.Name = "lblMaDatPhong";
            this.lblMaDatPhong.Size = new System.Drawing.Size(119, 23);
            this.lblMaDatPhong.TabIndex = 0;
            this.lblMaDatPhong.Text = "Mã đặt phòng";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkXacNhanSoLuong);
            this.groupBox2.Controls.Add(this.txtSoNguoiO);
            this.groupBox2.Controls.Add(this.txtTenPhong);
            this.groupBox2.Controls.Add(this.txtMaDP);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.dtpNgayTra);
            this.groupBox2.Controls.Add(this.dtpNgayNhan);
            this.groupBox2.Controls.Add(this.dtpNgayCheckIn);
            this.groupBox2.Controls.Add(this.lblNgayTra);
            this.groupBox2.Controls.Add(this.lblNgayNhan);
            this.groupBox2.Controls.Add(this.lblNgayCheckIn);
            this.groupBox2.Controls.Add(this.txtNhanVienDat);
            this.groupBox2.Controls.Add(this.txtTrangThaiDatPhong);
            this.groupBox2.Controls.Add(this.txtSoDienThoai);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtTenKhachHang);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.groupBox2.Location = new System.Drawing.Point(19, 461);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.groupBox2.Size = new System.Drawing.Size(1259, 228);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "THÔNG TIN NHẬN PHÒNG";
            // 
            // chkXacNhanSoLuong
            // 
            this.chkXacNhanSoLuong.AutoSize = true;
            this.chkXacNhanSoLuong.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkXacNhanSoLuong.Location = new System.Drawing.Point(337, 189);
            this.chkXacNhanSoLuong.Name = "chkXacNhanSoLuong";
            this.chkXacNhanSoLuong.Size = new System.Drawing.Size(528, 27);
            this.chkXacNhanSoLuong.TabIndex = 22;
            this.chkXacNhanSoLuong.Text = "Đã kiểm tra và xác nhận số khách thực tế bằng số khách đăng ký";
            this.chkXacNhanSoLuong.UseVisualStyleBackColor = true;
            this.chkXacNhanSoLuong.CheckedChanged += new System.EventHandler(this.chkXacNhanSoLuong_CheckedChanged);
            // 
            // txtSoNguoiO
            // 
            this.txtSoNguoiO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoNguoiO.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoNguoiO.Location = new System.Drawing.Point(16, 188);
            this.txtSoNguoiO.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtSoNguoiO.MaxLength = 10;
            this.txtSoNguoiO.Name = "txtSoNguoiO";
            this.txtSoNguoiO.ReadOnly = true;
            this.txtSoNguoiO.Size = new System.Drawing.Size(263, 30);
            this.txtSoNguoiO.TabIndex = 21;
            // 
            // txtTenPhong
            // 
            this.txtTenPhong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenPhong.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenPhong.Location = new System.Drawing.Point(337, 122);
            this.txtTenPhong.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtTenPhong.MaxLength = 10;
            this.txtTenPhong.Name = "txtTenPhong";
            this.txtTenPhong.ReadOnly = true;
            this.txtTenPhong.Size = new System.Drawing.Size(263, 30);
            this.txtTenPhong.TabIndex = 20;
            // 
            // txtMaDP
            // 
            this.txtMaDP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaDP.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaDP.Location = new System.Drawing.Point(16, 122);
            this.txtMaDP.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtMaDP.MaxLength = 10;
            this.txtMaDP.Name = "txtMaDP";
            this.txtMaDP.ReadOnly = true;
            this.txtMaDP.Size = new System.Drawing.Size(263, 30);
            this.txtMaDP.TabIndex = 19;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label7.Location = new System.Drawing.Point(12, 159);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(93, 23);
            this.label7.TabIndex = 18;
            this.label7.Text = "Số người ở";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label6.Location = new System.Drawing.Point(333, 93);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 23);
            this.label6.TabIndex = 17;
            this.label6.Text = "Tên Phòng";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label5.Location = new System.Drawing.Point(12, 93);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 23);
            this.label5.TabIndex = 16;
            this.label5.Text = "Mã đặt phòng";
            // 
            // dtpNgayTra
            // 
            this.dtpNgayTra.CalendarFont = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgayTra.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayTra.Enabled = false;
            this.dtpNgayTra.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgayTra.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayTra.Location = new System.Drawing.Point(984, 122);
            this.dtpNgayTra.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dtpNgayTra.Name = "dtpNgayTra";
            this.dtpNgayTra.Size = new System.Drawing.Size(263, 30);
            this.dtpNgayTra.TabIndex = 15;
            // 
            // dtpNgayNhan
            // 
            this.dtpNgayNhan.CalendarFont = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgayNhan.CustomFormat = "dd/MM/yyyy";
            this.dtpNgayNhan.Enabled = false;
            this.dtpNgayNhan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgayNhan.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayNhan.Location = new System.Drawing.Point(984, 57);
            this.dtpNgayNhan.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dtpNgayNhan.Name = "dtpNgayNhan";
            this.dtpNgayNhan.Size = new System.Drawing.Size(263, 30);
            this.dtpNgayNhan.TabIndex = 14;
            // 
            // dtpNgayCheckIn
            // 
            this.dtpNgayCheckIn.CalendarFont = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgayCheckIn.CustomFormat = "dd/MM/yyyy HH:mm:ss";
            this.dtpNgayCheckIn.Enabled = false;
            this.dtpNgayCheckIn.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpNgayCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgayCheckIn.Location = new System.Drawing.Point(984, 188);
            this.dtpNgayCheckIn.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dtpNgayCheckIn.Name = "dtpNgayCheckIn";
            this.dtpNgayCheckIn.ShowUpDown = true;
            this.dtpNgayCheckIn.Size = new System.Drawing.Size(263, 30);
            this.dtpNgayCheckIn.TabIndex = 13;
            // 
            // lblNgayTra
            // 
            this.lblNgayTra.AutoSize = true;
            this.lblNgayTra.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayTra.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblNgayTra.Location = new System.Drawing.Point(980, 93);
            this.lblNgayTra.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNgayTra.Name = "lblNgayTra";
            this.lblNgayTra.Size = new System.Drawing.Size(137, 23);
            this.lblNgayTra.TabIndex = 12;
            this.lblNgayTra.Text = "Ngày trả dự kiến";
            // 
            // lblNgayNhan
            // 
            this.lblNgayNhan.AutoSize = true;
            this.lblNgayNhan.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayNhan.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblNgayNhan.Location = new System.Drawing.Point(980, 28);
            this.lblNgayNhan.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNgayNhan.Name = "lblNgayNhan";
            this.lblNgayNhan.Size = new System.Drawing.Size(155, 23);
            this.lblNgayNhan.TabIndex = 11;
            this.lblNgayNhan.Text = "Ngày nhận dự kiến";
            // 
            // lblNgayCheckIn
            // 
            this.lblNgayCheckIn.AutoSize = true;
            this.lblNgayCheckIn.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNgayCheckIn.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblNgayCheckIn.Location = new System.Drawing.Point(980, 159);
            this.lblNgayCheckIn.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNgayCheckIn.Name = "lblNgayCheckIn";
            this.lblNgayCheckIn.Size = new System.Drawing.Size(145, 23);
            this.lblNgayCheckIn.TabIndex = 10;
            this.lblNgayCheckIn.Text = "Ngày giờ CheckIn";
            // 
            // txtNhanVienDat
            // 
            this.txtNhanVienDat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNhanVienDat.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNhanVienDat.Location = new System.Drawing.Point(660, 122);
            this.txtNhanVienDat.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtNhanVienDat.MaxLength = 10;
            this.txtNhanVienDat.Name = "txtNhanVienDat";
            this.txtNhanVienDat.ReadOnly = true;
            this.txtNhanVienDat.Size = new System.Drawing.Size(263, 30);
            this.txtNhanVienDat.TabIndex = 9;
            // 
            // txtTrangThaiDatPhong
            // 
            this.txtTrangThaiDatPhong.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrangThaiDatPhong.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrangThaiDatPhong.Location = new System.Drawing.Point(660, 57);
            this.txtTrangThaiDatPhong.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtTrangThaiDatPhong.MaxLength = 10;
            this.txtTrangThaiDatPhong.Name = "txtTrangThaiDatPhong";
            this.txtTrangThaiDatPhong.ReadOnly = true;
            this.txtTrangThaiDatPhong.Size = new System.Drawing.Size(263, 30);
            this.txtTrangThaiDatPhong.TabIndex = 8;
            // 
            // txtSoDienThoai
            // 
            this.txtSoDienThoai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoDienThoai.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSoDienThoai.Location = new System.Drawing.Point(337, 57);
            this.txtSoDienThoai.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtSoDienThoai.MaxLength = 10;
            this.txtSoDienThoai.Name = "txtSoDienThoai";
            this.txtSoDienThoai.ReadOnly = true;
            this.txtSoDienThoai.Size = new System.Drawing.Size(263, 30);
            this.txtSoDienThoai.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label4.Location = new System.Drawing.Point(656, 93);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 23);
            this.label4.TabIndex = 6;
            this.label4.Text = "Nhân viên phụ trách";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label3.Location = new System.Drawing.Point(333, 28);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 23);
            this.label3.TabIndex = 5;
            this.label3.Text = "Số điện thoại";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(656, 28);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(122, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "Trạng thái đơn";
            // 
            // txtTenKhachHang
            // 
            this.txtTenKhachHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTenKhachHang.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTenKhachHang.Location = new System.Drawing.Point(16, 57);
            this.txtTenKhachHang.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtTenKhachHang.MaxLength = 10;
            this.txtTenKhachHang.Name = "txtTenKhachHang";
            this.txtTenKhachHang.ReadOnly = true;
            this.txtTenKhachHang.Size = new System.Drawing.Size(263, 30);
            this.txtTenKhachHang.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(12, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Khách hàng";
            // 
            // dgvDSDatPhong
            // 
            this.dgvDSDatPhong.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDSDatPhong.BackgroundColor = System.Drawing.Color.White;
            this.dgvDSDatPhong.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDSDatPhong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDSDatPhong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(196)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(53)))), ((int)(((byte)(47)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDSDatPhong.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDSDatPhong.EnableHeadersVisualStyles = false;
            this.dgvDSDatPhong.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(235)))), ((int)(((byte)(230)))));
            this.dgvDSDatPhong.Location = new System.Drawing.Point(19, 125);
            this.dgvDSDatPhong.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dgvDSDatPhong.MultiSelect = false;
            this.dgvDSDatPhong.Name = "dgvDSDatPhong";
            this.dgvDSDatPhong.ReadOnly = true;
            this.dgvDSDatPhong.RowHeadersVisible = false;
            this.dgvDSDatPhong.RowHeadersWidth = 51;
            this.dgvDSDatPhong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDSDatPhong.Size = new System.Drawing.Size(1259, 160);
            this.dgvDSDatPhong.TabIndex = 6;
            this.dgvDSDatPhong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDSDatPhong_CellClick);
            // 
            // dgvChiTietDP
            // 
            this.dgvChiTietDP.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTietDP.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTietDP.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvChiTietDP.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvChiTietDP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(196)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(53)))), ((int)(((byte)(47)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvChiTietDP.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvChiTietDP.EnableHeadersVisualStyles = false;
            this.dgvChiTietDP.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(235)))), ((int)(((byte)(230)))));
            this.dgvChiTietDP.Location = new System.Drawing.Point(19, 316);
            this.dgvChiTietDP.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.dgvChiTietDP.MultiSelect = false;
            this.dgvChiTietDP.Name = "dgvChiTietDP";
            this.dgvChiTietDP.ReadOnly = true;
            this.dgvChiTietDP.RowHeadersVisible = false;
            this.dgvChiTietDP.RowHeadersWidth = 51;
            this.dgvChiTietDP.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTietDP.Size = new System.Drawing.Size(1259, 140);
            this.dgvChiTietDP.TabIndex = 6;
            this.dgvChiTietDP.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvChiTietDP_CellClick);
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(196)))), ((int)(((byte)(154)))));
            this.btnCheckIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckIn.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckIn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(53)))), ((int)(((byte)(47)))));
            this.btnCheckIn.Location = new System.Drawing.Point(1045, 698);
            this.btnCheckIn.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.Size = new System.Drawing.Size(202, 34);
            this.btnCheckIn.TabIndex = 14;
            this.btnCheckIn.Text = "XÁC NHẬN CHECK-IN";
            this.btnCheckIn.UseVisualStyleBackColor = false;
            this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.label8.Location = new System.Drawing.Point(29, 285);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(337, 28);
            this.label8.TabIndex = 15;
            this.label8.Text = "DANH SÁCH PHÒNG TRONG ĐƠN";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.label9.Location = new System.Drawing.Point(29, 93);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(295, 28);
            this.label9.TabIndex = 16;
            this.label9.Text = "DANH SÁCH ĐƠN ĐẶT HÀNG";
            // 
            // frmCheckIn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1297, 738);
            this.Controls.Add(this.dgvChiTietDP);
            this.Controls.Add(this.dgvDSDatPhong);
            this.Controls.Add(this.btnCheckIn);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "frmCheckIn";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.Text = "Check-in phòng";
            this.Load += new System.EventHandler(this.frmCheckIn_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSDatPhong)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietDP)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.TextBox txtMaDatPhong;
        internal System.Windows.Forms.Label lblMaDatPhong;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtNhanVienDat;
        private System.Windows.Forms.TextBox txtTrangThaiDatPhong;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        internal System.Windows.Forms.Label label4;
        internal System.Windows.Forms.Label label3;
        internal System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTenKhachHang;
        internal System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpNgayCheckIn;
        internal System.Windows.Forms.Label lblNgayTra;
        internal System.Windows.Forms.Label lblNgayNhan;
        internal System.Windows.Forms.Label lblNgayCheckIn;
        private System.Windows.Forms.DateTimePicker dtpNgayTra;
        private System.Windows.Forms.DateTimePicker dtpNgayNhan;
        private System.Windows.Forms.DataGridView dgvDSDatPhong;
        private System.Windows.Forms.TextBox txtKhachHang;
        internal System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.DataGridView dgvChiTietDP;
        internal System.Windows.Forms.Label label7;
        internal System.Windows.Forms.Label label6;
        internal System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMaDP;
        private System.Windows.Forms.TextBox txtSoNguoiO;
        private System.Windows.Forms.TextBox txtTenPhong;
        private System.Windows.Forms.CheckBox chkXacNhanSoLuong;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
    }
}