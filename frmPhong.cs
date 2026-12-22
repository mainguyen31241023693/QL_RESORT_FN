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
    public partial class frmPhong : Form
    {
        private int _maVaiTro;
        public frmPhong(int maVaiTro)
        {
            InitializeComponent();
        }
        private void ApDungPhanQuyen()
        {
            int mucQuyen = KiemTraPhanQuyen.LayMucQuyen(_maVaiTro, "ROOM");

            // Không có quyền quản lý thì khóa các chức năng thêm, sửa, xóa
            bool coQuyenQuanLy = mucQuyen == 2;

            btnThem.Enabled = coQuyenQuanLy;
            btnSua.Enabled = coQuyenQuanLy;
            btnXoa.Enabled = coQuyenQuanLy;
        }
        private void frmPhong_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            LoadTrangThai();
            LoadLoaiPhong();
            LoadPhong();
        }

        private void LoadTrangThai()
        {
            string[] dsTrangThai = { "Trống", "Đang sử dụng", "Chờ dọn dẹp", "Bảo trì" };

            // Combo nhập liệu: 4 trạng thái
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.AddRange(dsTrangThai);
            cboTrangThai.SelectedIndex = 0;

            // Combo lọc: thêm mục "Tất cả trạng thái" ở đầu
            cboLocTrangThai.Items.Clear();
            cboLocTrangThai.Items.Add("Tất cả trạng thái");
            cboLocTrangThai.Items.AddRange(dsTrangThai);
            cboLocTrangThai.SelectedIndex = 0;
        }
        private void LoadLoaiPhong()
        {
            using (var db = new ResortManagementDBEntities())
            {
                // Combo nhập liệu: chỉ lấy loại phòng đang kinh doanh
                var dsDangKinhDoanh = db.LoaiPhongs
                    .Where(lp => lp.TrangThai == "Đang kinh doanh")
                    .ToList();

                cboLoaiPhong.DisplayMember = "TenLoaiPhong";
                cboLoaiPhong.ValueMember = "MaLoaiPhong";
                cboLoaiPhong.DataSource = dsDangKinhDoanh;
                cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;

                // Combo lọc: lấy tất cả loại phòng + thêm mục "Tất cả loại" ở đầu
                var dsTatCa = db.LoaiPhongs.ToList();
                dsTatCa.Insert(0, new LoaiPhong
                {
                    MaLoaiPhong = 0,
                    TenLoaiPhong = "Tất cả loại"
                });

                cboLocLoaiPhong.DisplayMember = "TenLoaiPhong";
                cboLocLoaiPhong.ValueMember = "MaLoaiPhong";
                cboLocLoaiPhong.DataSource = dsTatCa;
                cboLocLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            }
        }
        private void LoadPhong()
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            int maLoai = 0;
            if (cboLocLoaiPhong.SelectedValue != null)
                maLoai = Convert.ToInt32(cboLocLoaiPhong.SelectedValue);

            string trangThai = "";
            if (cboLocTrangThai.SelectedIndex > 0)
                trangThai = cboLocTrangThai.SelectedItem.ToString();

            using (var db = new ResortManagementDBEntities())
            {
                dgvPhong.DataSource = db.Phongs
                    .Where(p =>
                        (tuKhoa == "" || p.MaPhong.Contains(tuKhoa) || p.TenPhong.Contains(tuKhoa))
                        && (maLoai == 0 || p.MaLoaiPhong == maLoai)
                        && (trangThai == "" || p.TrangThai == trangThai))
                    .OrderBy(p => p.MaPhong)
                    .Select(p => new
                    {
                        p.MaPhong,
                        p.TenPhong,
                        TenLoaiPhong = p.LoaiPhong.TenLoaiPhong,
                        p.LoaiPhong.GiaCoBan,
                        p.LoaiPhong.SucChua,
                        p.TrangThai
                    })
                    .ToList();
            }

            // Đổi tên tiêu đề cột
            dgvPhong.Columns["MaPhong"].HeaderText = "Mã phòng";
            dgvPhong.Columns["TenPhong"].HeaderText = "Tên phòng";
            dgvPhong.Columns["TenLoaiPhong"].HeaderText = "Loại phòng";
            dgvPhong.Columns["GiaCoBan"].HeaderText = "Giá cơ bản";
            dgvPhong.Columns["SucChua"].HeaderText = "Sức chứa";
            dgvPhong.Columns["TrangThai"].HeaderText = "Trạng thái";

            // Định dạng giá cơ bản: có dấu phân cách hàng nghìn, căn phải
            dgvPhong.Columns["GiaCoBan"].DefaultCellStyle.Format = "N0";
            dgvPhong.Columns["GiaCoBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvPhong.Columns["SucChua"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPhong.Rows[e.RowIndex];

            txtMaPhong.Text = row.Cells["MaPhong"].Value.ToString();
            txtTenPhong.Text = row.Cells["TenPhong"].Value.ToString();

            cboLoaiPhong.SelectedIndex = cboLoaiPhong.FindStringExact(row.Cells["TenLoaiPhong"].Value.ToString());
            cboTrangThai.SelectedItem = row.Cells["TrangThai"].Value.ToString();

            txtGiaCoBan.Text = Convert.ToDecimal(row.Cells["GiaCoBan"].Value).ToString("N0");
            txtSucChua.Text = row.Cells["SucChua"].Value.ToString();

            // Mã phòng là khóa chính, đang sửa thì không cho đổi
            txtMaPhong.ReadOnly = true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "ROOM"))
            {
                MessageBox.Show("Bạn không có quyền thực hiện chức năng này!");
                return;
            }
            string maPhong = txtMaPhong.Text.Trim();
            string tenPhong = txtTenPhong.Text.Trim();

            // Kiểm tra dữ liệu
            if (maPhong == "")
            {
                MessageBox.Show("Vui lòng nhập mã phòng!");
                txtMaPhong.Focus();
                return;
            }

            if (tenPhong == "")
            {
                MessageBox.Show("Vui lòng nhập tên phòng!");
                txtTenPhong.Focus();
                return;
            }

            if (cboLoaiPhong.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại phòng!");
                return;
            }

            if (cboTrangThai.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn trạng thái!");
                return;
            }

            // Phòng "Đang sử dụng" chỉ phát sinh khi check-in, không tạo thủ công
            if (cboTrangThai.SelectedItem.ToString() == "Đang sử dụng")
            {
                MessageBox.Show("Không thể thêm phòng ở trạng thái Đang sử dụng!");
                return;
            }

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    // Kiểm tra trùng mã phòng
                    bool daTonTai = db.Phongs.Any(p => p.MaPhong == maPhong);

                    if (daTonTai)
                    {
                        MessageBox.Show("Mã phòng đã tồn tại!");
                        return;
                    }

                    Phong phongMoi = new Phong
                    {
                        MaPhong = maPhong,
                        TenPhong = tenPhong,
                        MaLoaiPhong = (int)cboLoaiPhong.SelectedValue,
                        TrangThai = cboTrangThai.SelectedItem.ToString()
                    };

                    db.Phongs.Add(phongMoi);
                    db.SaveChanges();
                }

                MessageBox.Show("Thêm phòng thành công!");

                LoadPhong();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm phòng: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "ROOM"))
            {
                MessageBox.Show("Bạn không có quyền thực hiện chức năng này!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMaPhong.Text))
            {
                MessageBox.Show("Vui lòng chọn phòng cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenPhong.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phòng!");
                txtTenPhong.Focus();
                return;
            }

            if (cboLoaiPhong.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn loại phòng!");
                return;
            }

            if (cboTrangThai.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn trạng thái!");
                return;
            }

            string maPhong = txtMaPhong.Text.Trim();
            string trangThaiMoi = cboTrangThai.SelectedItem.ToString();

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var phong = db.Phongs.Find(maPhong);

                    if (phong == null)
                    {
                        MessageBox.Show("Không tìm thấy phòng!");
                        return;
                    }

                    // Trạng thái "Đang sử dụng" chỉ thay đổi qua check-in / check-out
                    if (phong.TrangThai != trangThaiMoi &&
                        (phong.TrangThai == "Đang sử dụng" || trangThaiMoi == "Đang sử dụng"))
                    {
                        MessageBox.Show(
                            "Không thể đổi trạng thái Đang sử dụng bằng tay.\n" +
                            "Trạng thái này thay đổi qua check-in / check-out."
                        );
                        return;
                    }

                    phong.TenPhong = txtTenPhong.Text.Trim();
                    phong.MaLoaiPhong = (int)cboLoaiPhong.SelectedValue;
                    phong.TrangThai = trangThaiMoi;

                    db.SaveChanges();
                }

                MessageBox.Show("Cập nhật phòng thành công!");

                LoadPhong();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa phòng: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "ROOM"))
            {
                MessageBox.Show("Bạn không có quyền thực hiện chức năng này!");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMaPhong.Text))
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa phòng này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            string maPhong = txtMaPhong.Text.Trim();

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var phong = db.Phongs.Find(maPhong);

                    if (phong == null)
                    {
                        MessageBox.Show("Không tìm thấy phòng!");
                        return;
                    }

                    // Phòng đã từng được đặt thì không xóa, gợi ý chuyển sang Bảo trì
                    bool daPhatSinhDatPhong = db.ChiTietDatPhongs.Any(ct => ct.MaPhong == maPhong);

                    if (daPhatSinhDatPhong)
                    {
                        MessageBox.Show(
                            "Phòng này đã phát sinh đặt phòng nên không thể xóa.\n" +
                            "Bạn có thể chuyển trạng thái sang Bảo trì nếu không muốn sử dụng nữa."
                        );
                        return;
                    }

                    db.Phongs.Remove(phong);
                    db.SaveChanges();
                }

                MessageBox.Show("Xóa phòng thành công!");

                LoadPhong();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa phòng: " + ex.Message);
            }
        }
        private void LamMoi()
        {
            txtMaPhong.Clear();
            txtTenPhong.Clear();
            txtGiaCoBan.Clear();
            txtSucChua.Clear();

            txtMaPhong.ReadOnly = false;   // mở khóa lại để thêm phòng mới

            if (cboLoaiPhong.Items.Count > 0)
                cboLoaiPhong.SelectedIndex = 0;

            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;

            dgvPhong.ClearSelection();

            txtMaPhong.Focus();
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();

            // Đưa bộ lọc về mặc định
            txtTimKiem.Clear();
            cboLocLoaiPhong.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;

            LoadPhong();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadPhong();

            if (dgvPhong.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy phòng phù hợp!");
            }
        }
        
    }

}
