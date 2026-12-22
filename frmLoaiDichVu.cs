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
    public partial class frmLoaiDichVu : Form
    {
        private int _maVaiTro;
        public frmLoaiDichVu(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenQuanLy =
                KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "SERVICE_TYPE");

            btnThem.Enabled = coQuyenQuanLy;
            btnSua.Enabled = coQuyenQuanLy;
            btnXoa.Enabled = coQuyenQuanLy;
        }
        private void LoadTrangThai()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Đang kinh doanh");
            cboTrangThai.Items.Add("Ngừng kinh doanh");
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.SelectedIndex = 0;
        }

        private void LoadLoaiDichVu()
        {
            using (var db = new ResortManagementDBEntities())
            {
                dgvLoaiDichVu.DataSource = db.LoaiDichVus
                    .Select(x => new { x.MaLoaiDichVu, x.TenLoaiDichVu, x.TrangThai })
                    .ToList();
            }

            dgvLoaiDichVu.Columns["MaLoaiDichVu"].HeaderText = "Mã loại dịch vụ";
            dgvLoaiDichVu.Columns["TenLoaiDichVu"].HeaderText = "Tên loại dịch vụ";
            dgvLoaiDichVu.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        private void LamMoi()
        {
            txtMaLoaiDichVu.Text = "Tự động";
            txtTenLoaiDichVu.Clear();
            cboTrangThai.SelectedIndex = 0;
            dgvLoaiDichVu.ClearSelection();
            txtTenLoaiDichVu.Focus();
        }

        private void frmLoaiDichVu_Load(object sender, EventArgs e)
        {
            LoadTrangThai();
            LoadLoaiDichVu();
            ApDungPhanQuyen();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "SERVICE_TYPE"))
            {
                MessageBox.Show("Bạn không có quyền thực hiện chức năng này!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenLoaiDichVu.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại dịch vụ!");
                txtTenLoaiDichVu.Focus();
                return;
            }

            string ten = txtTenLoaiDichVu.Text.Trim();

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    // Kiểm tra trùng tên
                    if (db.LoaiDichVus.Any(x => x.TenLoaiDichVu == ten))
                    {
                        MessageBox.Show("Tên loại dịch vụ đã tồn tại!");
                        txtTenLoaiDichVu.Focus();
                        return;
                    }

                    LoaiDichVu moi = new LoaiDichVu
                    {
                        TenLoaiDichVu = ten,
                        TrangThai = cboTrangThai.SelectedItem.ToString()
                    };

                    db.LoaiDichVus.Add(moi);
                    db.SaveChanges();
                }

                MessageBox.Show("Thêm loại dịch vụ thành công!");
                LoadLoaiDichVu();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm loại dịch vụ: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "SERVICE_TYPE"))
            {
                MessageBox.Show("Bạn không có quyền thực hiện chức năng này!");
                return;
            }
            if (txtMaLoaiDichVu.Text == "Tự động" || string.IsNullOrWhiteSpace(txtMaLoaiDichVu.Text))
            {
                MessageBox.Show("Vui lòng chọn loại dịch vụ cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenLoaiDichVu.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại dịch vụ!");
                txtTenLoaiDichVu.Focus();
                return;
            }

            int ma = int.Parse(txtMaLoaiDichVu.Text);
            string ten = txtTenLoaiDichVu.Text.Trim();

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var ldv = db.LoaiDichVus.Find(ma);

                    if (ldv == null)
                    {
                        MessageBox.Show("Không tìm thấy loại dịch vụ!");
                        return;
                    }

                    // Trùng tên với loại dịch vụ KHÁC (không tính chính nó)
                    if (db.LoaiDichVus.Any(x => x.TenLoaiDichVu == ten && x.MaLoaiDichVu != ma))
                    {
                        MessageBox.Show("Tên loại dịch vụ đã tồn tại!");
                        txtTenLoaiDichVu.Focus();
                        return;
                    }

                    ldv.TenLoaiDichVu = ten;
                    ldv.TrangThai = cboTrangThai.SelectedItem.ToString();
                    db.SaveChanges();
                }

                MessageBox.Show("Cập nhật loại dịch vụ thành công!");
                LoadLoaiDichVu();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa loại dịch vụ: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "SERVICE_TYPE"))
            {
                MessageBox.Show("Bạn không có quyền thực hiện chức năng này!");
                return;
            }
            if (txtMaLoaiDichVu.Text == "Tự động" || string.IsNullOrWhiteSpace(txtMaLoaiDichVu.Text))
            {
                MessageBox.Show("Vui lòng chọn loại dịch vụ cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa loại dịch vụ này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            int ma = int.Parse(txtMaLoaiDichVu.Text);

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var ldv = db.LoaiDichVus.Find(ma);

                    if (ldv == null)
                    {
                        MessageBox.Show("Không tìm thấy loại dịch vụ!");
                        return;
                    }

                    // Đã có dịch vụ thuộc loại này thì không được xóa
                    if (db.DichVus.Any(x => x.MaLoaiDichVu == ma))
                    {
                        MessageBox.Show("Loại dịch vụ này đã có dịch vụ sử dụng nên không thể xóa!\n" +
                                        "Bạn có thể đổi trạng thái sang \"Ngừng kinh doanh\".");
                        return;
                    }

                    db.LoaiDichVus.Remove(ldv);
                    db.SaveChanges();
                }

                MessageBox.Show("Xóa loại dịch vụ thành công!");
                LoadLoaiDichVu();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa loại dịch vụ: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            txtSearch.Clear();
            LoadLoaiDichVu();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtSearch.Text.Trim();

            using (var db = new ResortManagementDBEntities())
            {
                dgvLoaiDichVu.DataSource = db.LoaiDichVus
                    .Where(x => x.TenLoaiDichVu.Contains(tuKhoa))
                    .Select(x => new { x.MaLoaiDichVu, x.TenLoaiDichVu, x.TrangThai })
                    .ToList();
            }

            if (dgvLoaiDichVu.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy loại dịch vụ phù hợp!");
            }
        }

        private void dgvLoaiDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLoaiDichVu.Rows[e.RowIndex];

            txtMaLoaiDichVu.Text = row.Cells["MaLoaiDichVu"].Value.ToString();
            txtTenLoaiDichVu.Text = row.Cells["TenLoaiDichVu"].Value.ToString();
            cboTrangThai.SelectedItem = row.Cells["TrangThai"].Value.ToString();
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
