using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_RESORT
{
    public partial class frmNhanVien : Form
    {
        private int _maVaiTro;
        public frmNhanVien(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem =
                KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "EMPLOYEE");

            bool coQuyenQuanLy =
                KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "EMPLOYEE");

            // Các control tìm kiếm
            txtTimKiem.Enabled = coQuyenXem;
            cboLocGioiTinh.Enabled = coQuyenXem;
            cboLocTrangThai.Enabled = coQuyenXem;
            btnTimKiem.Enabled = coQuyenXem;
            btnLamMoi.Enabled = coQuyenXem;

            // Các control nhập thông tin nhân viên
            txtHoTen.Enabled = coQuyenQuanLy;
            dtpNgaySinh.Enabled = coQuyenQuanLy;
            cboGioiTinh.Enabled = coQuyenQuanLy;
            txtSoDienThoai.Enabled = coQuyenQuanLy;
            txtEmail.Enabled = coQuyenQuanLy;
            txtDiaChi.Enabled = coQuyenQuanLy;
            cboTrangThai.Enabled = coQuyenQuanLy;

            // Mã nhân viên chỉ dùng để hiển thị
            txtMaNV.ReadOnly = true;

            // Các nút quản lý nhân viên
            btnThem.Enabled = coQuyenQuanLy;
            btnSua.Enabled = coQuyenQuanLy;
            btnXoa.Enabled = coQuyenQuanLy;

            // Danh sách nhân viên
            dgvNhanVien.Enabled = coQuyenXem;
            dgvNhanVien.ReadOnly = true;
        }
        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");
            cboGioiTinh.Items.Add("Khác");

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Đang làm việc");
            cboTrangThai.Items.Add("Đã nghỉ việc");

            cboLocGioiTinh.Items.Clear();
            cboLocGioiTinh.Items.Add("Tất cả giới tính");
            cboLocGioiTinh.Items.Add("Nam");
            cboLocGioiTinh.Items.Add("Nữ");
            cboLocGioiTinh.Items.Add("Khác");

            cboLocTrangThai.Items.Clear();
            cboLocTrangThai.Items.Add("Tất cả trạng thái");
            cboLocTrangThai.Items.Add("Đang làm việc");
            cboLocTrangThai.Items.Add("Đã nghỉ việc");

            cboLocGioiTinh.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;

            txtMaNV.ReadOnly = true;

            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.AllowUserToAddRows = false;

            HienThiDanhSach();

       
        }
        private void HienThiDanhSach()
        {
            using (QL_RESORT.LINQToSQL.ResortDataClassesDataContext db =
                   new QL_RESORT.LINQToSQL.ResortDataClassesDataContext())
            {
                var ds = from nv in db.NhanViens
                         select nv;

                dgvNhanVien.DataSource = ds.ToList();
                // Đặt tên hiển thị cho các cột
                dgvNhanVien.Columns["MaNhanVien"].HeaderText = "Mã nhân viên";
                dgvNhanVien.Columns["HoTen"].HeaderText = "Họ tên";
                dgvNhanVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                dgvNhanVien.Columns["GioiTinh"].HeaderText = "Giới tính";
                dgvNhanVien.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                dgvNhanVien.Columns["Email"].HeaderText = "Email";
                dgvNhanVien.Columns["DiaChi"].HeaderText = "Địa chỉ";
                dgvNhanVien.Columns["TrangThai"].HeaderText = "Trạng thái";
            }
        }
     
        private void LamMoi()
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();

            dtpNgaySinh.Value = DateTime.Today;

            cboGioiTinh.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;

            txtHoTen.Focus();
        }



        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "EMPLOYEE"))
            {
                MessageBox.Show("Bạn không có quyền thêm nhân viên!");
                return;
            }
            if (txtHoTen.Text.Trim() == "" ||
        txtSoDienThoai.Text.Trim() == "" ||
        cboTrangThai.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc!");
                return;
            }

            try
            {
                using (QL_RESORT.LINQToSQL.ResortDataClassesDataContext db =
                       new QL_RESORT.LINQToSQL.ResortDataClassesDataContext())
                {
                    string sdt = txtSoDienThoai.Text.Trim();
                    string email = txtEmail.Text.Trim();

                    // Kiểm tra trùng số điện thoại
                    bool trungSDT = db.NhanViens.Any(
                        nv => nv.SoDienThoai == sdt);

                    if (trungSDT)
                    {
                        MessageBox.Show("Số điện thoại đã tồn tại!");
                        txtSoDienThoai.Focus();
                        return;
                    }

                    // Kiểm tra trùng email nếu có nhập
                    if (email != "")
                    {
                        bool trungEmail = db.NhanViens.Any(
                            nv => nv.Email == email);

                        if (trungEmail)
                        {
                            MessageBox.Show("Email đã được sử dụng!");
                            txtEmail.Focus();
                            return;
                        }
                    }

                    // Tạo nhân viên mới
                    QL_RESORT.LINQToSQL.NhanVien nvMoi =
                        new QL_RESORT.LINQToSQL.NhanVien();

                    nvMoi.HoTen = txtHoTen.Text.Trim();
                    nvMoi.NgaySinh = dtpNgaySinh.Value.Date;
                    nvMoi.GioiTinh = cboGioiTinh.Text;
                    nvMoi.SoDienThoai = sdt;
                    nvMoi.Email = email == "" ? null : email;
                    nvMoi.DiaChi = txtDiaChi.Text.Trim();
                    nvMoi.TrangThai = cboTrangThai.Text;

                    db.NhanViens.InsertOnSubmit(nvMoi);
                    db.SubmitChanges();

                    MessageBox.Show("Thêm nhân viên thành công!");
                }

                HienThiDanhSach();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm nhân viên: " + ex.Message);
            }
        }

        // 6. Chọn nhân viên trên DataGridView
        private void dgvNhanVien_CellClick(object sender,DataGridViewCellEventArgs e)
                                           
        {
            if (e.RowIndex >= 0)
            {
                QL_RESORT.LINQToSQL.NhanVien nv =
                    (QL_RESORT.LINQToSQL.NhanVien)
                    dgvNhanVien.Rows[e.RowIndex].DataBoundItem;

                txtMaNV.Text = nv.MaNhanVien.ToString();
                txtHoTen.Text = nv.HoTen;
                dtpNgaySinh.Value = nv.NgaySinh ?? DateTime.Today;
                cboGioiTinh.Text = nv.GioiTinh;
                txtSoDienThoai.Text = nv.SoDienThoai;
                txtEmail.Text = nv.Email;
                txtDiaChi.Text = nv.DiaChi;
                cboTrangThai.Text = nv.TrangThai;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "EMPLOYEE"))
            {
                MessageBox.Show("Bạn không có quyền sửa nhân viên!");
                return;
            }
            if (txtMaNV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }

            int maNV = int.Parse(txtMaNV.Text);

            using (QL_RESORT.LINQToSQL.ResortDataClassesDataContext db =
                   new QL_RESORT.LINQToSQL.ResortDataClassesDataContext())
            {
                var nv = db.NhanViens.SingleOrDefault(x => x.MaNhanVien == maNV);

                if (nv == null)
                {
                    MessageBox.Show("Không tìm thấy nhân viên!");
                    return;
                }

                string sdt = txtSoDienThoai.Text.Trim();
                string email = txtEmail.Text.Trim();

                // Kiểm tra có thay đổi thông tin không
                bool coThayDoi =
                    nv.HoTen != txtHoTen.Text.Trim() ||
                    nv.NgaySinh != dtpNgaySinh.Value.Date ||
                    nv.GioiTinh != cboGioiTinh.Text ||
                    nv.SoDienThoai != sdt ||
                    (nv.Email ?? "") != email ||
                    nv.DiaChi != txtDiaChi.Text.Trim() ||
                    nv.TrangThai != cboTrangThai.Text;

                if (!coThayDoi)
                {
                    MessageBox.Show("Bạn chưa thay đổi thông tin nào!");
                    return;
                }

                // Kiểm tra trùng SĐT
                if (db.NhanViens.Any(x => x.SoDienThoai == sdt && x.MaNhanVien != maNV))
                {
                    MessageBox.Show("Số điện thoại đã tồn tại!");
                    return;
                }

                // Kiểm tra trùng Email
                if (email != "" && db.NhanViens.Any(x => x.Email == email && x.MaNhanVien != maNV))
                {
                    MessageBox.Show("Email đã tồn tại!");
                    return;
                }

                // Cập nhật thông tin
                nv.HoTen = txtHoTen.Text.Trim();
                nv.NgaySinh = dtpNgaySinh.Value.Date;
                nv.GioiTinh = cboGioiTinh.Text;
                nv.SoDienThoai = sdt;
                nv.Email = email == "" ? null : email;
                nv.DiaChi = txtDiaChi.Text.Trim();
                nv.TrangThai = cboTrangThai.Text;

                db.SubmitChanges();

                MessageBox.Show("Cập nhật nhân viên thành công!");
            }

            HienThiDanhSach();
            LamMoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "EMPLOYEE"))
            {
                MessageBox.Show("Bạn không có quyền xóa nhân viên!");
                return;
            }
            if (txtMaNV.Text == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            DialogResult kq = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa nhân viên này không?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                int maNV = int.Parse(txtMaNV.Text);

                try
                {
                    using (QL_RESORT.LINQToSQL.ResortDataClassesDataContext db =
                           new QL_RESORT.LINQToSQL.ResortDataClassesDataContext())
                    {
                        var nv = db.NhanViens.SingleOrDefault(
                            x => x.MaNhanVien == maNV);

                        if (nv != null)
                        {
                            db.NhanViens.DeleteOnSubmit(nv);
                            db.SubmitChanges();

                            MessageBox.Show("Xóa nhân viên thành công!");
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy nhân viên!");
                        }
                    }

                    HienThiDanhSach();
                    LamMoi();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa nhân viên: " + ex.Message);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "EMPLOYEE"))
            {
                MessageBox.Show("Bạn không có quyền xem danh sách nhân viên!");
                return;
            }
            using (QL_RESORT.LINQToSQL.ResortDataClassesDataContext db =
                   new QL_RESORT.LINQToSQL.ResortDataClassesDataContext())
            {
                string tuKhoa = txtTimKiem.Text.Trim();
                string gioiTinh = cboLocGioiTinh.Text;
                string trangThai = cboLocTrangThai.Text;

                var ds = from nv in db.NhanViens
                         where
                         (tuKhoa == "" ||
                          nv.HoTen.Contains(tuKhoa) ||
                          nv.SoDienThoai.Contains(tuKhoa))
                         &&
                         (gioiTinh == "Tất cả giới tính" ||
                          nv.GioiTinh == gioiTinh)
                         &&
                         (trangThai == "Tất cả trạng thái" ||
                          nv.TrangThai == trangThai)
                         select nv;

                dgvNhanVien.DataSource = ds.ToList();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "EMPLOYEE"))
            {
                MessageBox.Show("Bạn không có quyền xem danh sách nhân viên!");
                return;
            }
            LamMoi();

            txtTimKiem.Clear();
            cboLocGioiTinh.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;

            HienThiDanhSach();
        }
    }
}
