using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QL_RESORT.BLL;
using QL_RESORT.DTO;

namespace QL_RESORT
{
    public partial class frmTaiKhoan : Form
    {
        private int _maVaiTro;
        private TaiKhoanBLL bll = new TaiKhoanBLL();
        public frmTaiKhoan(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem =
                KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "ACCOUNT");

            bool coQuyenQuanLy =
                KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "ACCOUNT");

            // Các control tìm kiếm
            txtSearch.Enabled = coQuyenXem;
            btnTim.Enabled = coQuyenXem;
            btnLamMoi.Enabled = coQuyenXem;

            // Các control nhập thông tin tài khoản
            cboNhanVien.Enabled = coQuyenQuanLy;
            cboVaiTro.Enabled = coQuyenQuanLy;
            txtTenDangNhap.Enabled = coQuyenQuanLy;
            txtMatKhau.Enabled = coQuyenQuanLy;
            cboTrangThai.Enabled = coQuyenQuanLy;

            // Mã tài khoản chỉ hiển thị
            txtMaTaiKhoan.ReadOnly = true;

            // Các nút quản lý tài khoản
            btnThem.Enabled = coQuyenQuanLy;
            btnSua.Enabled = coQuyenQuanLy;
            btnXoa.Enabled = coQuyenQuanLy;

            // Danh sách tài khoản
            dgvTaiKhoan.Enabled = coQuyenXem;
            dgvTaiKhoan.ReadOnly = true;
        }
        private void LoadComboBox()
        {
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNhanVien";
            cboNhanVien.DataSource = bll.LayNhanVien();

            cboVaiTro.DisplayMember = "TenVaiTro";
            cboVaiTro.ValueMember = "MaVaiTro";
            cboVaiTro.DataSource = bll.LayVaiTro();
        }

        private void LoadTaiKhoan(string tuKhoa = "")
        {
            dgvTaiKhoan.DataSource = bll.LayDanhSach(tuKhoa);

            // Ẩn 2 cột mã khóa ngoại (chỉ dùng để chọn combobox khi bấm vào dòng)
            dgvTaiKhoan.Columns["MaNhanVien"].Visible = false;
            dgvTaiKhoan.Columns["MaVaiTro"].Visible = false;

            dgvTaiKhoan.Columns["MaTaiKhoan"].HeaderText = "Mã tài khoản";
            dgvTaiKhoan.Columns["HoTen"].HeaderText = "Nhân viên";
            dgvTaiKhoan.Columns["TenVaiTro"].HeaderText = "Vai trò";
            dgvTaiKhoan.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            dgvTaiKhoan.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        private void LamMoi()
        {
            txtMaTaiKhoan.Text = "Tự động";
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            lblMatKhau.Text = "Mật khẩu";

            if (cboNhanVien.Items.Count > 0) cboNhanVien.SelectedIndex = 0;
            if (cboVaiTro.Items.Count > 0) cboVaiTro.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0;

            dgvTaiKhoan.ClearSelection();
            txtTenDangNhap.Focus();
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            LoadComboBox();
            LoadTaiKhoan();
            LamMoi();
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];

            txtMaTaiKhoan.Text = row.Cells["MaTaiKhoan"].Value.ToString();
            cboNhanVien.SelectedValue = Convert.ToInt32(row.Cells["MaNhanVien"].Value);
            cboVaiTro.SelectedValue = Convert.ToInt32(row.Cells["MaVaiTro"].Value);
            txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value.ToString();
            cboTrangThai.SelectedItem = row.Cells["TrangThai"].Value.ToString();

            txtMatKhau.Clear();
            lblMatKhau.Text = "Mật khẩu (bỏ trống nếu không đổi)";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "ACCOUNT"))
            {
                MessageBox.Show("Bạn không có quyền thêm tài khoản!");
                return;
            }
            if (cboNhanVien.SelectedValue == null || cboVaiTro.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên và vai trò!");
                return;
            }

            TaiKhoanDTO tk = new TaiKhoanDTO
            {
                MaNhanVien = Convert.ToInt32(cboNhanVien.SelectedValue),
                MaVaiTro = Convert.ToInt32(cboVaiTro.SelectedValue),
                TenDangNhap = txtTenDangNhap.Text,
                TrangThai = cboTrangThai.SelectedItem.ToString()
            };

            try
            {
                string loi = bll.Them(tk, txtMatKhau.Text);

                if (loi != "")
                {
                    MessageBox.Show(loi);
                    return;
                }

                MessageBox.Show("Thêm tài khoản thành công!");
                LoadTaiKhoan();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm tài khoản: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "ACCOUNT"))
            {
                MessageBox.Show("Bạn không có quyền sửa tài khoản!");
                return;
            }
            int ma;
            if (!int.TryParse(txtMaTaiKhoan.Text, out ma))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!");
                return;
            }

            if (cboNhanVien.SelectedValue == null || cboVaiTro.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên và vai trò!");
                return;
            }

            TaiKhoanDTO tk = new TaiKhoanDTO
            {
                MaTaiKhoan = ma,
                MaNhanVien = Convert.ToInt32(cboNhanVien.SelectedValue),
                MaVaiTro = Convert.ToInt32(cboVaiTro.SelectedValue),
                TenDangNhap = txtTenDangNhap.Text,
                TrangThai = cboTrangThai.SelectedItem.ToString()
            };

            try
            {
                string loi = bll.Sua(tk, txtMatKhau.Text);

                if (loi != "")
                {
                    MessageBox.Show(loi);
                    return;
                }

                MessageBox.Show("Cập nhật tài khoản thành công!");
                LoadTaiKhoan();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa tài khoản: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "ACCOUNT"))
            {
                MessageBox.Show("Bạn không có quyền xóa tài khoản!");
                return;
            }
            int ma;
            if (!int.TryParse(txtMaTaiKhoan.Text, out ma))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa tài khoản này không?\n" +
                "(Nếu chỉ muốn ngăn đăng nhập, hãy đổi trạng thái sang \"Khóa\".)",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                string loi = bll.Xoa(ma);

                if (loi != "")
                {
                    MessageBox.Show(loi);
                    return;
                }

                MessageBox.Show("Xóa tài khoản thành công!");
                LoadTaiKhoan();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa tài khoản: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "ACCOUNT"))
            {
                MessageBox.Show("Bạn không có quyền xem danh sách tài khoản!");
                return;
            }
            LamMoi();
            txtSearch.Clear();
            LoadTaiKhoan();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "ACCOUNT"))
            {
                MessageBox.Show("Bạn không có quyền xem danh sách tài khoản!");
                return;
            }
            LoadTaiKhoan(txtSearch.Text.Trim());

            if (dgvTaiKhoan.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy tài khoản phù hợp!");
            }
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnTim.PerformClick();
            }
        }
    }
}
