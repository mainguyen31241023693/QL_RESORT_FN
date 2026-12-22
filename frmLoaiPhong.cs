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
    public partial class frmLoaiPhong : Form
    {
        public frmLoaiPhong()
        {
            InitializeComponent();
        }
        private int _maVaiTro;
        public frmLoaiPhong(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenQuanLy =
                KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "ROOM_TYPE");
            btnThem.Enabled = coQuyenQuanLy;
            btnSua.Enabled = coQuyenQuanLy;
            btnXoa.Enabled = coQuyenQuanLy;
            btnLamMoi.Enabled = coQuyenQuanLy;
        }
        private void frmLoaiPhong_Load(object sender, EventArgs e)
        {
            LoadTrangThai();
            LoadLoaiPhong();
            ApDungPhanQuyen();
        }
        private void LoadTrangThai()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Đang kinh doanh");
            cboTrangThai.Items.Add("Ngừng kinh doanh");
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.SelectedIndex = 0;
        }
        private void LoadLoaiPhong()
        {
            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                dgvLoaiPhong.DataSource = db.LoaiPhongs
                    .Select(lp => new
                    {
                        lp.MaLoaiPhong,
                        lp.TenLoaiPhong,
                        lp.GiaCoBan,
                        lp.SucChua,
                        lp.TrangThai
                    })
                    .ToList();
            }

            // Đổi tên tiêu đề cột
            dgvLoaiPhong.Columns["MaLoaiPhong"].HeaderText = "Mã loại phòng";
            dgvLoaiPhong.Columns["TenLoaiPhong"].HeaderText = "Tên loại phòng";
            dgvLoaiPhong.Columns["GiaCoBan"].HeaderText = "Giá cơ bản";
            dgvLoaiPhong.Columns["SucChua"].HeaderText = "Sức chứa";
            dgvLoaiPhong.Columns["TrangThai"].HeaderText = "Trạng thái";

            /* Cấu hình DataGridView
            dgvLoaiPhong.ReadOnly = true;
            dgvLoaiPhong.AllowUserToAddRows = false;
            dgvLoaiPhong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoaiPhong.MultiSelect = false;
            dgvLoaiPhong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;*/
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu
            if (string.IsNullOrWhiteSpace(txtTenLoaiPhong.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại phòng!");
                txtTenLoaiPhong.Focus();
                return;
            }

            if (!decimal.TryParse(txtGiaCoBan.Text.Trim(), out decimal gia))
            {
                MessageBox.Show("Giá cơ bản không hợp lệ!");
                txtGiaCoBan.Focus();
                return;
            }

            if (gia < 0)
            {
                MessageBox.Show("Giá cơ bản không được âm!");
                return;
            }

            if (cboTrangThai.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn trạng thái!");
                return;
            }

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    // Kiểm tra tên loại phòng đã tồn tại
                    string tenLoaiPhong = txtTenLoaiPhong.Text.Trim();

                    bool daTonTai = db.LoaiPhongs.Any(
                        lp => lp.TenLoaiPhong == tenLoaiPhong
                    );

                    if (daTonTai)
                    {
                        MessageBox.Show("Tên loại phòng đã tồn tại!");
                        txtTenLoaiPhong.Focus();
                        return;
                    }

                    LoaiPhong lpMoi = new LoaiPhong
                    {
                        TenLoaiPhong = tenLoaiPhong,
                        GiaCoBan = gia,
                        SucChua = (int)nudSucChua.Value,
                        TrangThai = cboTrangThai.SelectedItem.ToString()
                    };

                    db.LoaiPhongs.Add(lpMoi);
                    db.SaveChanges();
                }

                MessageBox.Show("Thêm loại phòng thành công!");

                LoadLoaiPhong();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm loại phòng: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoaiPhong.Text))
            {
                MessageBox.Show("Vui lòng chọn loại phòng cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenLoaiPhong.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại phòng!");
                txtTenLoaiPhong.Focus();
                return;
            }

            if (!decimal.TryParse(txtGiaCoBan.Text.Trim(), out decimal gia))
            {
                MessageBox.Show("Giá cơ bản không hợp lệ!");
                txtGiaCoBan.Focus();
                return;
            }

            if (gia < 0)
            {
                MessageBox.Show("Giá cơ bản không được âm!");
                return;
            }

            if (cboTrangThai.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn trạng thái!");
                return;
            }

            int maLoaiPhong = int.Parse(txtMaLoaiPhong.Text);
            string tenLoaiPhong = txtTenLoaiPhong.Text.Trim();

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var lp = db.LoaiPhongs.Find(maLoaiPhong);

                    if (lp == null)
                    {
                        MessageBox.Show("Không tìm thấy loại phòng!");
                        return;
                    }

                    // Kiểm tra tên có bị trùng với loại phòng khác không
                    bool trungTen = db.LoaiPhongs.Any(x =>
                        x.TenLoaiPhong == tenLoaiPhong &&
                        x.MaLoaiPhong != maLoaiPhong
                    );

                    if (trungTen)
                    {
                        MessageBox.Show("Tên loại phòng đã tồn tại!");
                        txtTenLoaiPhong.Focus();
                        return;
                    }

                    lp.TenLoaiPhong = tenLoaiPhong;
                    lp.GiaCoBan = gia;
                    lp.SucChua = (int)nudSucChua.Value;
                    lp.TrangThai = cboTrangThai.SelectedItem.ToString();

                    db.SaveChanges();
                }

                MessageBox.Show("Cập nhật loại phòng thành công!");

                LoadLoaiPhong();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa loại phòng: " + ex.Message);
            }
        }

        private void dgvLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLoaiPhong.Rows[e.RowIndex];

            txtMaLoaiPhong.Text = row.Cells["MaLoaiPhong"].Value.ToString();
            txtTenLoaiPhong.Text = row.Cells["TenLoaiPhong"].Value.ToString();
            txtGiaCoBan.Text = Convert.ToDecimal(
                row.Cells["GiaCoBan"].Value
            ).ToString("0.##");

            nudSucChua.Value = Convert.ToDecimal(
                row.Cells["SucChua"].Value
            );

            cboTrangThai.SelectedItem = row.Cells["TrangThai"].Value.ToString();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoaiPhong.Text))
            {
                MessageBox.Show("Vui lòng chọn loại phòng cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa loại phòng này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            int maLoaiPhong = int.Parse(txtMaLoaiPhong.Text);

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var lp = db.LoaiPhongs.Find(maLoaiPhong);

                    if (lp == null)
                    {
                        MessageBox.Show("Không tìm thấy loại phòng!");
                        return;
                    }

                    db.LoaiPhongs.Remove(lp);
                    db.SaveChanges();
                }

                MessageBox.Show("Xóa loại phòng thành công!");

                LoadLoaiPhong();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xóa loại phòng này!\n" +
                    "Có thể loại phòng đã được sử dụng trong dữ liệu phòng.\n\n" +
                    "Chi tiết: " + ex.Message
                );
            }
        }
        private void LamMoi()
        {
            txtMaLoaiPhong.Clear();
            txtTenLoaiPhong.Clear();
            txtGiaCoBan.Clear();

            nudSucChua.Value = nudSucChua.Minimum;

            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;

            dgvLoaiPhong.ClearSelection();

            txtTenLoaiPhong.Focus();
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            txtSearch.Clear();
            LoadLoaiPhong();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtSearch.Text.Trim();

            using (var db = new ResortManagementDBEntities())
            {
                var ketQua = db.LoaiPhongs
                    .Where(lp => lp.TenLoaiPhong.Contains(tuKhoa))
                    .Select(lp => new
                    {
                        lp.MaLoaiPhong,
                        lp.TenLoaiPhong,
                        lp.GiaCoBan,
                        lp.SucChua,
                        lp.TrangThai
                    })
                    .ToList();

                dgvLoaiPhong.DataSource = ketQua;
            }

            if (dgvLoaiPhong.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy loại phòng phù hợp!");
            }
        }
    }
}
