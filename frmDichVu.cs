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
    public partial class frmDichVu : Form
    {
        private int _maVaiTro;
        public frmDichVu(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem = KiemTraPhanQuyen.CoQuyenXem(
                _maVaiTro, "SERVICE");

            bool coQuyenQuanLy = KiemTraPhanQuyen.CoQuyenQuanLy(
                _maVaiTro, "SERVICE");

            // Các control nhập liệu
            txtTenDV.Enabled = coQuyenQuanLy;
            txtDonGia.Enabled = coQuyenQuanLy;
            txtDonViTinh.Enabled = coQuyenQuanLy;
            txtMoTa.Enabled = coQuyenQuanLy;
            cboLoaiDV.Enabled = coQuyenQuanLy;
            cboTrangThai.Enabled = coQuyenQuanLy;

            // Các nút quản lý
            btnThem.Enabled = coQuyenQuanLy;
            btnSua.Enabled = coQuyenQuanLy;
            btnXoa.Enabled = coQuyenQuanLy;

            // Các control tìm kiếm
            txtTimKiem.Enabled = coQuyenXem;
            cboLocLoaiDV.Enabled = coQuyenXem;
            cboLocTrangThai.Enabled = coQuyenXem;
            btnTim.Enabled = coQuyenXem;
            btnLamMoi.Enabled = coQuyenXem;

            // Danh sách dịch vụ
            dgvDichVu.ReadOnly = true;
        }
        private void frmDichVu_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                // ComboBox chọn loại dịch vụ khi thêm, sửa
                cboLoaiDV.DataSource = db.LoaiDichVus.ToList();
                cboLoaiDV.DisplayMember = "TenLoaiDichVu";
                cboLoaiDV.ValueMember = "MaLoaiDichVu";

                // ComboBox lọc loại dịch vụ
                var dsLoai = db.LoaiDichVus.ToList();

                cboLocLoaiDV.DataSource = dsLoai;
                cboLocLoaiDV.DisplayMember = "TenLoaiDichVu";
                cboLocLoaiDV.ValueMember = "MaLoaiDichVu";

                // Thêm lựa chọn Tất cả
                var dsLocLoai = db.LoaiDichVus.ToList();

                dsLocLoai.Insert(0, new LoaiDichVu
                {
                    MaLoaiDichVu = 0,
                    TenLoaiDichVu = "Tất cả loại dịch vụ"
                });

                cboLocLoaiDV.DataSource = dsLocLoai;
                cboLocLoaiDV.DisplayMember = "TenLoaiDichVu";
                cboLocLoaiDV.ValueMember = "MaLoaiDichVu";
                cboLocLoaiDV.SelectedIndex = 0;
            }

            // Trạng thái khi thêm, sửa
            cboTrangThai.Items.Add("Đang kinh doanh");
            cboTrangThai.Items.Add("Ngừng kinh doanh");

            // Trạng thái lọc
            cboLocTrangThai.Items.Add("Tất cả trạng thái");
            cboLocTrangThai.Items.Add("Đang kinh doanh");
            cboLocTrangThai.Items.Add("Ngừng kinh doanh");
            cboLocTrangThai.SelectedIndex = 0;

            txtMaDV.Enabled = false;
            cboLoaiDV.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;
            
            dgvDichVu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDichVu.MultiSelect = false;
            dgvDichVu.ReadOnly = true;
            dgvDichVu.AllowUserToAddRows = false;

            HienThiDanhSachDichVu();
        }
        private void HienThiDanhSachDichVu()
        {
            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                var list = from dv in db.DichVus
                           join ldv in db.LoaiDichVus
                           on dv.MaLoaiDichVu equals ldv.MaLoaiDichVu
                           select new
                           {
                               dv.MaDichVu,
                               dv.TenDichVu,
                               ldv.TenLoaiDichVu,
                               dv.MaLoaiDichVu,
                               dv.DonGia,
                               dv.DonViTinh,
                               dv.TrangThai
                           };

                dgvDichVu.DataSource = list.ToList();
                dgvDichVu.Columns["MaDichVu"].HeaderText = "Mã dịch vụ";
                dgvDichVu.Columns["TenDichVu"].HeaderText = "Tên dịch vụ";
                dgvDichVu.Columns["TenLoaiDichVu"].HeaderText = "Loại dịch vụ";
                dgvDichVu.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvDichVu.Columns["DonViTinh"].HeaderText = "Đơn vị tính";
                dgvDichVu.Columns["TrangThai"].HeaderText = "Trạng thái";

                dgvDichVu.Columns["MaLoaiDichVu"].Visible = false;
            }
        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "SERVICE"))
            {
                MessageBox.Show("Bạn không có quyền thêm dịch vụ!");
                return;
            }
            if (txtTenDV.Text.Trim() == "" ||
        txtDonGia.Text.Trim() == "" ||
        txtDonViTinh.Text.Trim() == "" ||
        cboLoaiDV.SelectedValue == null ||
        cboTrangThai.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            decimal donGia;

            if (!decimal.TryParse(txtDonGia.Text, out donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ!");
                return;
            }

            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                string tenDV = txtTenDV.Text.Trim();
                int maLoai = Convert.ToInt32(cboLoaiDV.SelectedValue);

                // Kiểm tra loại dịch vụ
                LoaiDichVu loai = db.LoaiDichVus.Find(maLoai);

                if (loai == null || loai.TrangThai == "Ngừng kinh doanh")
                {
                    MessageBox.Show("Loại dịch vụ đã ngừng kinh doanh!");
                    return;
                }

                // Kiểm tra dịch vụ trùng tên trong cùng loại
                bool daTonTai = db.DichVus.Any(x =>
                    x.TenDichVu.Trim().ToLower() == tenDV.ToLower() &&
                    x.MaLoaiDichVu == maLoai);

                if (daTonTai)
                {
                    MessageBox.Show("Dịch vụ này đã tồn tại trong loại dịch vụ đã chọn!");
                    return;
                }

                // Thêm dịch vụ
                DichVu dv = new DichVu();

                dv.TenDichVu = tenDV;
                dv.MaLoaiDichVu = maLoai;
                dv.DonGia = donGia;
                dv.DonViTinh = txtDonViTinh.Text.Trim();
                dv.TrangThai = cboTrangThai.Text;
                dv.MoTa = txtMoTa.Text.Trim();

                db.DichVus.Add(dv);
                db.SaveChanges();
            }

            MessageBox.Show("Thêm dịch vụ thành công!");
            HienThiDanhSachDichVu();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "SERVICE"))
            {
                MessageBox.Show("Bạn không có quyền sửa dịch vụ!");
                return;
            }
            if (txtMaDV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn dịch vụ cần sửa!");
                return;
            }

            if (txtTenDV.Text.Trim() == "" ||
                cboLoaiDV.SelectedValue == null ||
                txtDonGia.Text.Trim() == "" ||
                txtDonViTinh.Text.Trim() == "" ||
                cboTrangThai.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            int maDV = int.Parse(txtMaDV.Text);
            decimal donGia;

            if (!decimal.TryParse(txtDonGia.Text, out donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ!");
                return;
            }

            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                // Tìm dịch vụ cần sửa
                var dv = db.DichVus.Find(maDV);

                if (dv == null)
                {
                    MessageBox.Show("Không tìm thấy dịch vụ cần sửa!");
                    return;
                }

                // Kiểm tra có thay đổi thông tin không
                bool coThayDoi =
                    dv.TenDichVu != txtTenDV.Text.Trim() ||
                    dv.MaLoaiDichVu != Convert.ToInt32(cboLoaiDV.SelectedValue) ||
                    dv.DonGia != donGia ||
                    dv.DonViTinh != txtDonViTinh.Text.Trim() ||
                    dv.TrangThai != cboTrangThai.Text ||
                    dv.MoTa != txtMoTa.Text.Trim();

                if (!coThayDoi)
                {
                    MessageBox.Show("Bạn chưa thay đổi thông tin nào!");
                    return;
                }

                // Cập nhật thông tin dịch vụ
                dv.TenDichVu = txtTenDV.Text.Trim();
                dv.MaLoaiDichVu = Convert.ToInt32(cboLoaiDV.SelectedValue);
                dv.DonGia = donGia;
                dv.DonViTinh = txtDonViTinh.Text.Trim();
                dv.TrangThai = cboTrangThai.Text;
                dv.MoTa = txtMoTa.Text.Trim();

                db.SaveChanges();

                MessageBox.Show("Cập nhật dịch vụ thành công!");
            }

            HienThiDanhSachDichVu();
           
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "SERVICE"))
            {
                MessageBox.Show("Bạn không có quyền xóa dịch vụ!");
                return;
            }
            if (txtMaDV.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn dịch vụ cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa dịch vụ này?",
                "Thông báo",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                using (ResortManagementDBEntities db = new ResortManagementDBEntities())
                {
                    int maDV = Convert.ToInt32(txtMaDV.Text);

                    DichVu dv = db.DichVus.Find(maDV);

                    if (dv != null)
                    {
                        bool daSuDung = db.SuDungDichVus.Any(x => x.MaDichVu == maDV);

                        if (daSuDung)
                        {
                            MessageBox.Show("Dịch vụ đã được sử dụng, không thể xóa!");
                            return;
                        }

                        db.DichVus.Remove(dv);
                        db.SaveChanges();

                        MessageBox.Show("Xóa dịch vụ thành công!");
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy dịch vụ!");
                    }
                }

                HienThiDanhSachDichVu();
              
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "SERVICE"))
            {
                MessageBox.Show("Bạn không có quyền thực hiện chức năng này!");
                return;
            }
            txtMaDV.Clear();
            txtTenDV.Clear();
            txtDonGia.Clear();
            txtDonViTinh.Clear();
            txtMoTa.Clear();
            txtTimKiem.Clear();

            cboLoaiDV.SelectedIndex = -1;
            cboTrangThai.SelectedIndex = -1;
            cboLocLoaiDV.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;

            dgvDichVu.ClearSelection();
        }

        private void dgvDichVu_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            
        }





        private void btnTim_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "SERVICE"))
            {
                MessageBox.Show("Bạn không có quyền xem dịch vụ!");
                return;
            }
            string tuKhoa = txtTimKiem.Text.Trim();

            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                var list = from dv in db.DichVus
                           join ldv in db.LoaiDichVus
                           on dv.MaLoaiDichVu equals ldv.MaLoaiDichVu
                           select new
                           {
                               dv.MaDichVu,
                               dv.TenDichVu,
                               ldv.TenLoaiDichVu,
                               dv.MaLoaiDichVu,
                               dv.DonGia,
                               dv.DonViTinh,
                               dv.TrangThai
                           };

                // Tìm kiếm theo tên dịch vụ
                if (tuKhoa != "")
                {
                    list = list.Where(x => x.TenDichVu.Contains(tuKhoa));
                }

                // Lọc theo loại dịch vụ
                int maLoai = Convert.ToInt32(cboLocLoaiDV.SelectedValue);

                if (maLoai != 0)
                {
                    list = list.Where(x => x.MaLoaiDichVu == maLoai);
                }

                // Lọc theo trạng thái
                if (cboLocTrangThai.Text != "Tất cả trạng thái")
                {
                    string trangThai = cboLocTrangThai.Text;
                    list = list.Where(x => x.TrangThai == trangThai);
                }

                dgvDichVu.DataSource = list.ToList();

                if (dgvDichVu.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy dịch vụ phù hợp!");
                }
            }
        }

        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvDichVu.Rows[e.RowIndex];

            txtMaDV.Text = row.Cells["MaDichVu"].Value.ToString();
            txtTenDV.Text = row.Cells["TenDichVu"].Value.ToString();
            txtDonGia.Text = row.Cells["DonGia"].Value.ToString();
            txtDonViTinh.Text = row.Cells["DonViTinh"].Value.ToString();
            cboLoaiDV.SelectedValue = row.Cells["MaLoaiDichVu"].Value;

            cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();

            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                int maDV = Convert.ToInt32(txtMaDV.Text);

                DichVu dv = db.DichVus.Find(maDV);

                if (dv != null)
                    txtMoTa.Text = dv.MoTa;
            }
        }
    }
}
