namespace QL_RESORT
{
    partial class frmThongKeDichVu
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
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.cboLoaiDichVu = new System.Windows.Forms.ComboBox();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.lblLoaiDichVu = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.grpBoLoc = new System.Windows.Forms.GroupBox();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlTongLuot = new System.Windows.Forms.Panel();
            this.lblTongLuot = new System.Windows.Forms.Label();
            this.lblTieuDeLuot = new System.Windows.Forms.Label();
            this.pnlTongSoLuong = new System.Windows.Forms.Panel();
            this.lblTongSoLuong = new System.Windows.Forms.Label();
            this.lblTieuDeSoLuong = new System.Windows.Forms.Label();
            this.pnlTongDoanhThu = new System.Windows.Forms.Panel();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.lblTieuDeDoanhThu = new System.Windows.Forms.Label();
            this.lblDanhSach = new System.Windows.Forms.Label();
            this.dgvThongKeDichVu = new System.Windows.Forms.DataGridView();
            this.btnXemBaoCao = new System.Windows.Forms.Button();
            this.grpBoLoc.SuspendLayout();
            this.pnlTongLuot.SuspendLayout();
            this.pnlTongSoLuong.SuspendLayout();
            this.pnlTongDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKeDichVu)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTuNgay.ForeColor = System.Drawing.Color.Black;
            this.lblTuNgay.Location = new System.Drawing.Point(20, 30);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(71, 23);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(20, 58);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(250, 30);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // cboLoaiDichVu
            // 
            this.cboLoaiDichVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiDichVu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboLoaiDichVu.FormattingEnabled = true;
            this.cboLoaiDichVu.Location = new System.Drawing.Point(590, 58);
            this.cboLoaiDichVu.Name = "cboLoaiDichVu";
            this.cboLoaiDichVu.Size = new System.Drawing.Size(260, 31);
            this.cboLoaiDichVu.TabIndex = 2;
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.btnThongKe.FlatAppearance.BorderSize = 0;
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(890, 58);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(155, 38);
            this.btnThongKe.TabIndex = 3;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDenNgay.ForeColor = System.Drawing.Color.Black;
            this.lblDenNgay.Location = new System.Drawing.Point(300, 30);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(83, 23);
            this.lblDenNgay.TabIndex = 4;
            this.lblDenNgay.Text = "Đến ngày";
            // 
            // lblLoaiDichVu
            // 
            this.lblLoaiDichVu.AutoSize = true;
            this.lblLoaiDichVu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoaiDichVu.ForeColor = System.Drawing.Color.Black;
            this.lblLoaiDichVu.Location = new System.Drawing.Point(590, 30);
            this.lblLoaiDichVu.Name = "lblLoaiDichVu";
            this.lblLoaiDichVu.Size = new System.Drawing.Size(101, 23);
            this.lblLoaiDichVu.TabIndex = 5;
            this.lblLoaiDichVu.Text = "Loại dịch vụ";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(300, 58);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(250, 30);
            this.dtpDenNgay.TabIndex = 7;
            // 
            // grpBoLoc
            // 
            this.grpBoLoc.Controls.Add(this.btnLamMoi);
            this.grpBoLoc.Controls.Add(this.dtpDenNgay);
            this.grpBoLoc.Controls.Add(this.lblTuNgay);
            this.grpBoLoc.Controls.Add(this.dtpTuNgay);
            this.grpBoLoc.Controls.Add(this.lblLoaiDichVu);
            this.grpBoLoc.Controls.Add(this.cboLoaiDichVu);
            this.grpBoLoc.Controls.Add(this.lblDenNgay);
            this.grpBoLoc.Controls.Add(this.btnThongKe);
            this.grpBoLoc.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBoLoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.grpBoLoc.Location = new System.Drawing.Point(20, 60);
            this.grpBoLoc.Name = "grpBoLoc";
            this.grpBoLoc.Size = new System.Drawing.Size(1242, 127);
            this.grpBoLoc.TabIndex = 2;
            this.grpBoLoc.TabStop = false;
            this.grpBoLoc.Text = "BỘ LỌC THỐNG KÊ";
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(233)))), ((int)(((byte)(230)))));
            this.btnLamMoi.FlatAppearance.BorderSize = 0;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamMoi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(53)))), ((int)(((byte)(47)))));
            this.btnLamMoi.Location = new System.Drawing.Point(1060, 58);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(175, 38);
            this.btnLamMoi.TabIndex = 8;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = false;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.lblTieuDe.Location = new System.Drawing.Point(20, 15);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(201, 28);
            this.lblTieuDe.TabIndex = 3;
            this.lblTieuDe.Text = "THỐNG KÊ DỊCH VỤ";
            // 
            // pnlTongLuot
            // 
            this.pnlTongLuot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.pnlTongLuot.Controls.Add(this.lblTongLuot);
            this.pnlTongLuot.Controls.Add(this.lblTieuDeLuot);
            this.pnlTongLuot.Location = new System.Drawing.Point(20, 210);
            this.pnlTongLuot.Name = "pnlTongLuot";
            this.pnlTongLuot.Size = new System.Drawing.Size(365, 105);
            this.pnlTongLuot.TabIndex = 4;
            // 
            // lblTongLuot
            // 
            this.lblTongLuot.AutoSize = true;
            this.lblTongLuot.BackColor = System.Drawing.Color.Transparent;
            this.lblTongLuot.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongLuot.ForeColor = System.Drawing.Color.White;
            this.lblTongLuot.Location = new System.Drawing.Point(156, 42);
            this.lblTongLuot.Name = "lblTongLuot";
            this.lblTongLuot.Size = new System.Drawing.Size(40, 46);
            this.lblTongLuot.TabIndex = 1;
            this.lblTongLuot.Text = "0";
            this.lblTongLuot.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTieuDeLuot
            // 
            this.lblTieuDeLuot.AutoSize = true;
            this.lblTieuDeLuot.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDeLuot.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeLuot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(196)))), ((int)(((byte)(154)))));
            this.lblTieuDeLuot.Location = new System.Drawing.Point(90, 12);
            this.lblTieuDeLuot.Name = "lblTieuDeLuot";
            this.lblTieuDeLuot.Size = new System.Drawing.Size(191, 23);
            this.lblTieuDeLuot.TabIndex = 0;
            this.lblTieuDeLuot.Text = "TỔNG LƯỢT SỬ DỤNG";
            // 
            // pnlTongSoLuong
            // 
            this.pnlTongSoLuong.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.pnlTongSoLuong.Controls.Add(this.lblTongSoLuong);
            this.pnlTongSoLuong.Controls.Add(this.lblTieuDeSoLuong);
            this.pnlTongSoLuong.Location = new System.Drawing.Point(455, 210);
            this.pnlTongSoLuong.Name = "pnlTongSoLuong";
            this.pnlTongSoLuong.Size = new System.Drawing.Size(365, 105);
            this.pnlTongSoLuong.TabIndex = 5;
            // 
            // lblTongSoLuong
            // 
            this.lblTongSoLuong.AutoSize = true;
            this.lblTongSoLuong.BackColor = System.Drawing.Color.Transparent;
            this.lblTongSoLuong.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongSoLuong.ForeColor = System.Drawing.Color.White;
            this.lblTongSoLuong.Location = new System.Drawing.Point(169, 42);
            this.lblTongSoLuong.Name = "lblTongSoLuong";
            this.lblTongSoLuong.Size = new System.Drawing.Size(40, 46);
            this.lblTongSoLuong.TabIndex = 3;
            this.lblTongSoLuong.Text = "0";
            this.lblTongSoLuong.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTieuDeSoLuong
            // 
            this.lblTieuDeSoLuong.AutoSize = true;
            this.lblTieuDeSoLuong.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDeSoLuong.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeSoLuong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(196)))), ((int)(((byte)(154)))));
            this.lblTieuDeSoLuong.Location = new System.Drawing.Point(131, 12);
            this.lblTieuDeSoLuong.Name = "lblTieuDeSoLuong";
            this.lblTieuDeSoLuong.Size = new System.Drawing.Size(151, 23);
            this.lblTieuDeSoLuong.TabIndex = 2;
            this.lblTieuDeSoLuong.Text = "TỔNG SỐ LƯỢNG";
            // 
            // pnlTongDoanhThu
            // 
            this.pnlTongDoanhThu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.pnlTongDoanhThu.Controls.Add(this.lblTongDoanhThu);
            this.pnlTongDoanhThu.Controls.Add(this.lblTieuDeDoanhThu);
            this.pnlTongDoanhThu.Location = new System.Drawing.Point(890, 210);
            this.pnlTongDoanhThu.Name = "pnlTongDoanhThu";
            this.pnlTongDoanhThu.Size = new System.Drawing.Size(372, 105);
            this.pnlTongDoanhThu.TabIndex = 6;
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.BackColor = System.Drawing.Color.Transparent;
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.White;
            this.lblTongDoanhThu.Location = new System.Drawing.Point(85, 42);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(124, 46);
            this.lblTongDoanhThu.TabIndex = 5;
            this.lblTongDoanhThu.Text = "0 VNĐ";
            this.lblTongDoanhThu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTieuDeDoanhThu
            // 
            this.lblTieuDeDoanhThu.AutoSize = true;
            this.lblTieuDeDoanhThu.BackColor = System.Drawing.Color.Transparent;
            this.lblTieuDeDoanhThu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTieuDeDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(196)))), ((int)(((byte)(154)))));
            this.lblTieuDeDoanhThu.Location = new System.Drawing.Point(106, 12);
            this.lblTieuDeDoanhThu.Name = "lblTieuDeDoanhThu";
            this.lblTieuDeDoanhThu.Size = new System.Drawing.Size(167, 23);
            this.lblTieuDeDoanhThu.TabIndex = 4;
            this.lblTieuDeDoanhThu.Text = "TỔNG DOANH THU";
            // 
            // lblDanhSach
            // 
            this.lblDanhSach.AutoSize = true;
            this.lblDanhSach.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDanhSach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.lblDanhSach.Location = new System.Drawing.Point(20, 322);
            this.lblDanhSach.Name = "lblDanhSach";
            this.lblDanhSach.Size = new System.Drawing.Size(325, 28);
            this.lblDanhSach.TabIndex = 7;
            this.lblDanhSach.Text = "DANH SÁCH THỐNG KÊ DỊCH VỤ";
            // 
            // dgvThongKeDichVu
            // 
            this.dgvThongKeDichVu.AllowUserToAddRows = false;
            this.dgvThongKeDichVu.AllowUserToDeleteRows = false;
            this.dgvThongKeDichVu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThongKeDichVu.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(196)))), ((int)(((byte)(154)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvThongKeDichVu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvThongKeDichVu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThongKeDichVu.EnableHeadersVisualStyles = false;
            this.dgvThongKeDichVu.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvThongKeDichVu.Location = new System.Drawing.Point(20, 357);
            this.dgvThongKeDichVu.MultiSelect = false;
            this.dgvThongKeDichVu.Name = "dgvThongKeDichVu";
            this.dgvThongKeDichVu.ReadOnly = true;
            this.dgvThongKeDichVu.RowHeadersVisible = false;
            this.dgvThongKeDichVu.RowHeadersWidth = 51;
            this.dgvThongKeDichVu.RowTemplate.Height = 24;
            this.dgvThongKeDichVu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvThongKeDichVu.Size = new System.Drawing.Size(1242, 323);
            this.dgvThongKeDichVu.TabIndex = 8;
            // 
            // btnXemBaoCao
            // 
            this.btnXemBaoCao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(196)))), ((int)(((byte)(154)))));
            this.btnXemBaoCao.FlatAppearance.BorderSize = 0;
            this.btnXemBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXemBaoCao.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXemBaoCao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(61)))), ((int)(((byte)(53)))));
            this.btnXemBaoCao.Location = new System.Drawing.Point(1034, 686);
            this.btnXemBaoCao.Name = "btnXemBaoCao";
            this.btnXemBaoCao.Size = new System.Drawing.Size(228, 45);
            this.btnXemBaoCao.TabIndex = 9;
            this.btnXemBaoCao.Text = "Xem báo cáo";
            this.btnXemBaoCao.UseVisualStyleBackColor = false;
            this.btnXemBaoCao.Click += new System.EventHandler(this.btnXemBaoCao_Click);
            // 
            // frmThongKeDichVu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1315, 785);
            this.Controls.Add(this.btnXemBaoCao);
            this.Controls.Add(this.dgvThongKeDichVu);
            this.Controls.Add(this.lblDanhSach);
            this.Controls.Add(this.pnlTongDoanhThu);
            this.Controls.Add(this.pnlTongSoLuong);
            this.Controls.Add(this.pnlTongLuot);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.grpBoLoc);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmThongKeDichVu";
            this.Text = "THỐNG KÊ DỊCH VỤ";
            this.Load += new System.EventHandler(this.frmThongKeDichVu_Load);
            this.grpBoLoc.ResumeLayout(false);
            this.grpBoLoc.PerformLayout();
            this.pnlTongLuot.ResumeLayout(false);
            this.pnlTongLuot.PerformLayout();
            this.pnlTongSoLuong.ResumeLayout(false);
            this.pnlTongSoLuong.PerformLayout();
            this.pnlTongDoanhThu.ResumeLayout(false);
            this.pnlTongDoanhThu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKeDichVu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.ComboBox cboLoaiDichVu;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.Label lblLoaiDichVu;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.GroupBox grpBoLoc;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Panel pnlTongLuot;
        private System.Windows.Forms.Panel pnlTongSoLuong;
        private System.Windows.Forms.Panel pnlTongDoanhThu;
        private System.Windows.Forms.Label lblTongLuot;
        private System.Windows.Forms.Label lblTieuDeLuot;
        private System.Windows.Forms.Label lblTongSoLuong;
        private System.Windows.Forms.Label lblTieuDeSoLuong;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Label lblTieuDeDoanhThu;
        private System.Windows.Forms.Label lblDanhSach;
        private System.Windows.Forms.DataGridView dgvThongKeDichVu;
        private System.Windows.Forms.Button btnXemBaoCao;
    }
}