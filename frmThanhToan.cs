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
    public partial class frmThanhToan : Form
    {
        private int _maVaiTro;
        public frmThanhToan(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem =
                KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "PAYMENT");

            bool coQuyenQuanLy =
                KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "PAYMENT");

            // Các control tìm kiếm và lọc hóa đơn
            txtLocMaHoaDon.Enabled = coQuyenXem;
            cboLocTrangThai.Enabled = coQuyenXem;
            cboLocPhuongThuc.Enabled = coQuyenXem;
            btnTimKiem.Enabled = coQuyenXem;
            btnLamMoi.Enabled = coQuyenXem;

            // Các control nhập thông tin thanh toán
            cboPhuongThuc.Enabled = coQuyenQuanLy;
            cboNhanVien.Enabled = coQuyenQuanLy;
            btnThanhToan.Enabled = false;

            // Các control xem thông tin hóa đơn và chi tiết
            txtMaHoaDon.Enabled = coQuyenXem;
            txtKhachHang.Enabled = coQuyenXem;
            txtPhong.Enabled = coQuyenXem;
            txtGiamGia.Enabled = coQuyenXem;
            txtSoTien.Enabled = coQuyenXem;
            txtTrangThaiHoaDon.Enabled = coQuyenXem;
            txtNgayThanhToan.Enabled = coQuyenXem;

            dgvHoaDon.Enabled = coQuyenXem;
            dgvChiTietHoaDon.Enabled = coQuyenXem;
        }
        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            LoadPhuongThuc();
            LoadTrangThai();
            LoadNhanVien();
            LoadHoaDon();
        }
        private void LoadPhuongThuc()
        {
            string[] dsPhuongThuc = { "Tiền mặt", "Chuyển khoản" };

            // Combo nhập liệu: chỉ 2 phương thức
            cboPhuongThuc.Items.Clear();
            cboPhuongThuc.Items.AddRange(dsPhuongThuc);
            cboPhuongThuc.SelectedIndex = 0;

            // Combo lọc: thêm mục "Tất cả phương thức" ở đầu
            cboLocPhuongThuc.Items.Clear();
            cboLocPhuongThuc.Items.Add("Tất cả phương thức");
            cboLocPhuongThuc.Items.AddRange(dsPhuongThuc);
            cboLocPhuongThuc.SelectedIndex = 0;
        }
        private void LoadTrangThai()
        {
            // Load combo lọc
            cboLocTrangThai.Items.Clear();
            cboLocTrangThai.Items.Add("Tất cả trạng thái");
            cboLocTrangThai.Items.Add("Chưa thanh toán");
            cboLocTrangThai.Items.Add("Đã thanh toán");
            cboLocTrangThai.Items.Add("Đã hủy");
            cboLocTrangThai.SelectedIndex = 0;
        }
        private void LoadNhanVien()
        {
            using (var db = new ResortManagementDBEntities())
            {
                // Chỉ lấy nhân viên đang làm việc
                var ds = db.NhanViens
                    .Where(nv => nv.TrangThai == "Đang làm việc")
                    .ToList();

                cboNhanVien.DisplayMember = "HoTen";
                cboNhanVien.ValueMember = "MaNhanVien";
                cboNhanVien.DataSource = ds;
            }
        }
        private void LoadHoaDon()
        {
            // Bước 1: đọc giá trị 3 bộ lọc
            int maHoaDon = 0;

            if (txtLocMaHoaDon.Text.Trim() != "")
            {
                if (!int.TryParse(txtLocMaHoaDon.Text.Trim(), out maHoaDon))
                {
                    MessageBox.Show("Mã hóa đơn phải là số!");
                    txtLocMaHoaDon.Focus();
                    return;
                }
            }

            string trangThai = "";
            if (cboLocTrangThai.SelectedIndex > 0)
                trangThai = cboLocTrangThai.SelectedItem.ToString();

            string phuongThuc = "";
            if (cboLocPhuongThuc.SelectedIndex > 0)
                phuongThuc = cboLocPhuongThuc.SelectedItem.ToString();

            // Bước 2: lọc bằng một câu Where
            using (var db = new ResortManagementDBEntities())
            {
                dgvHoaDon.DataSource = db.HoaDons
                    .Where(hd =>
                        (maHoaDon == 0 || hd.MaHoaDon == maHoaDon)
                        && (trangThai == "" || hd.TrangThai == trangThai)
                        && (phuongThuc == "" || hd.ThanhToans.Any(t => t.PhuongThuc == phuongThuc)))
                    .OrderByDescending(hd => hd.MaHoaDon)
                    .Select(hd => new
                    {
                        hd.MaHoaDon,
                        KhachHang = hd.LuuTru.ChiTietDatPhong.DatPhong.KhachHang.HoTen,
                        Phong = hd.LuuTru.ChiTietDatPhong.MaPhong,
                        hd.NgayLap,
                        hd.GiamGia,
                        hd.TongTien,
                        hd.TrangThai,

                        // Hóa đơn chưa thanh toán thì chưa có dòng ThanhToan, các cột này sẽ để trống
                        PhuongThuc = hd.ThanhToans.Select(t => t.PhuongThuc).FirstOrDefault(),
                        NgayThanhToan = hd.ThanhToans.Select(t => (DateTime?)t.NgayThanhToan).FirstOrDefault(),
                        NhanVienThu = hd.ThanhToans.Select(t => t.NhanVien.HoTen).FirstOrDefault(),
                        MaNhanVienThu = hd.ThanhToans.Select(t => (int?)t.MaNhanVien).FirstOrDefault()
                    })
                    .ToList();
            }

            // Ẩn cột mã nhân viên (dùng cho CellClick, người dùng không cần thấy)
            dgvHoaDon.Columns["MaNhanVienThu"].Visible = false;

            // Đổi tên tiêu đề cột
            dgvHoaDon.Columns["MaHoaDon"].HeaderText = "Mã HĐ";
            dgvHoaDon.Columns["KhachHang"].HeaderText = "Khách hàng";
            dgvHoaDon.Columns["Phong"].HeaderText = "Phòng";
            dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";
            dgvHoaDon.Columns["GiamGia"].HeaderText = "Giảm giá";
            dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền";
            dgvHoaDon.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvHoaDon.Columns["PhuongThuc"].HeaderText = "Phương thức";
            dgvHoaDon.Columns["NgayThanhToan"].HeaderText = "Ngày thanh toán";
            dgvHoaDon.Columns["NhanVienThu"].HeaderText = "NV thu tiền";

            // Định dạng ngày và số
            dgvHoaDon.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvHoaDon.Columns["NgayThanhToan"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            dgvHoaDon.Columns["GiamGia"].DefaultCellStyle.Format = "N0";
            dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "N0";

            dgvHoaDon.Columns["GiamGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];
            bool coQuyenQuanLy =   KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "PAYMENT");
            // Thông tin chung của hóa đơn
            txtMaHoaDon.Text = row.Cells["MaHoaDon"].Value.ToString();
            txtKhachHang.Text = row.Cells["KhachHang"].Value.ToString();
            txtPhong.Text = row.Cells["Phong"].Value.ToString();
            txtGiamGia.Text = Convert.ToDecimal(row.Cells["GiamGia"].Value).ToString("N0");
            txtSoTien.Text = Convert.ToDecimal(row.Cells["TongTien"].Value).ToString("N0");

            string trangThai = row.Cells["TrangThai"].Value.ToString();
            txtTrangThaiHoaDon.Text = trangThai;

            // Chi tiết hóa đơn
            LoadChiTietHoaDon(Convert.ToInt32(row.Cells["MaHoaDon"].Value));

            if (trangThai == "Chưa thanh toán")
            {
                // Chờ thu tiền: cho chọn phương thức, nhân viên và bấm Thanh toán
                txtNgayThanhToan.Clear();

                cboPhuongThuc.SelectedIndex = 0;
                if (cboNhanVien.Items.Count > 0)
                    cboNhanVien.SelectedIndex = 0;

                cboPhuongThuc.Enabled = coQuyenQuanLy;
                cboNhanVien.Enabled = coQuyenQuanLy;
                btnThanhToan.Enabled = coQuyenQuanLy;
            }
            else
            {
                // Đã thanh toán hoặc đã hủy: chỉ xem, không cho thu tiền
                cboPhuongThuc.Enabled = false;
                cboNhanVien.Enabled = false;
                btnThanhToan.Enabled = false;

                if (row.Cells["PhuongThuc"].Value != null)
                {
                    // Đã thanh toán: hiện lại thông tin lúc thu tiền
                    cboPhuongThuc.SelectedItem = row.Cells["PhuongThuc"].Value.ToString();
                    cboNhanVien.SelectedValue = Convert.ToInt32(row.Cells["MaNhanVienThu"].Value);

                    txtNgayThanhToan.Text = Convert.ToDateTime(row.Cells["NgayThanhToan"].Value)
                        .ToString("dd/MM/yyyy HH:mm");
                }
                else
                {
                    // Đã hủy: không có thông tin thanh toán
                    cboPhuongThuc.SelectedIndex = -1; //ko chọn phương thức thanh toán nào
                    cboNhanVien.SelectedIndex = -1; //ko chọn nhân viên nào
                    txtNgayThanhToan.Clear(); //xóa nd trong textbox ngày thanh toán
                }
            }
        }
        private void LoadChiTietHoaDon(int maHoaDon)
        {
            using (var db = new ResortManagementDBEntities())
            {
                dgvChiTietHoaDon.DataSource = db.ChiTietHoaDons
                    .Where(ct => ct.MaHoaDon == maHoaDon)
                    .Select(ct => new
                    {
                        ct.TenHangMuc,
                        ct.SoLuong,
                        ct.DonGia,
                        ct.ThanhTien
                    })
                    .ToList();
            }

            // Đổi tên tiêu đề cột
            dgvChiTietHoaDon.Columns["TenHangMuc"].HeaderText = "Hạng mục";
            dgvChiTietHoaDon.Columns["SoLuong"].HeaderText = "SL";
            dgvChiTietHoaDon.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvChiTietHoaDon.Columns["ThanhTien"].HeaderText = "Thành tiền";

            // Định dạng số, căn phải
            dgvChiTietHoaDon.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvChiTietHoaDon.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";

            dgvChiTietHoaDon.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvChiTietHoaDon.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvChiTietHoaDon.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "PAYMENT"))
            {
                MessageBox.Show("Bạn không có quyền thực hiện thanh toán!");
                return;
            }
            // Kiểm tra dữ liệu
            if (string.IsNullOrWhiteSpace(txtMaHoaDon.Text))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần thanh toán!");
                return;
            }

            if (cboPhuongThuc.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn phương thức thanh toán!");
                return;
            }

            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên thu tiền!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Xác nhận thu " + txtSoTien.Text + " đồng cho hóa đơn " + txtMaHoaDon.Text + "?",
                "Xác nhận thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            int maHoaDon = int.Parse(txtMaHoaDon.Text);
            int maNhanVien = Convert.ToInt32(cboNhanVien.SelectedValue);
            string phuongThuc = cboPhuongThuc.SelectedItem.ToString();

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var hd = db.HoaDons.Find(maHoaDon);

                    if (hd == null)
                    {
                        MessageBox.Show("Không tìm thấy hóa đơn!");
                        return;
                    }

                    // Chỉ thu tiền hóa đơn chưa thanh toán
                    if (hd.TrangThai != "Chưa thanh toán")
                    {
                        MessageBox.Show("Hóa đơn này đã " + hd.TrangThai.ToLower() + ", không thể thanh toán!");
                        return;
                    }

                    // Số tiền thu phải lớn hơn 0
                    if (hd.TongTien <= 0)
                    {
                        MessageBox.Show("Tổng tiền hóa đơn không hợp lệ!");
                        return;
                    }

                    // Mỗi hóa đơn chỉ có 1 dòng thanh toán
                    bool daCoThanhToan = db.ThanhToans.Any(t => t.MaHoaDon == maHoaDon);

                    if (daCoThanhToan)
                    {
                        MessageBox.Show("Hóa đơn này đã có giao dịch thanh toán!");
                        return;
                    }

                    // Việc 1: thêm dòng thanh toán
                    ThanhToan ttMoi = new ThanhToan
                    {
                        MaHoaDon = maHoaDon,
                        NgayThanhToan = DateTime.Now,
                        SoTien = hd.TongTien,          // thu đúng bằng tổng tiền hóa đơn
                        PhuongThuc = phuongThuc,
                        TrangThai = "Thành công",
                        MaNhanVien = maNhanVien
                    };

                    db.ThanhToans.Add(ttMoi);

                    // Việc 2: đổi trạng thái hóa đơn
                    hd.TrangThai = "Đã thanh toán";

                    // Lưu cả 2 việc cùng lúc
                    db.SaveChanges();
                }

                MessageBox.Show("Thanh toán thành công!");

                LoadHoaDon();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thanh toán: " + ex.Message);
            }
        }
        private void LamMoi()
        {
            txtMaHoaDon.Clear();
            txtKhachHang.Clear();
            txtPhong.Clear();
            txtGiamGia.Clear();
            txtSoTien.Clear();
            txtTrangThaiHoaDon.Clear();
            txtNgayThanhToan.Clear();

            // Mở khóa lại (CellClick có thể đã khóa)
            bool coQuyenQuanLy =  KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "PAYMENT");

            cboPhuongThuc.Enabled = coQuyenQuanLy;
            cboNhanVien.Enabled = coQuyenQuanLy;
            btnThanhToan.Enabled = false;

            cboPhuongThuc.SelectedIndex = 0;

            if (cboNhanVien.Items.Count > 0)
                cboNhanVien.SelectedIndex = 0;

            // Xóa lưới chi tiết hóa đơn
            dgvChiTietHoaDon.DataSource = null;

            dgvHoaDon.ClearSelection();
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "PAYMENT"))
            {
                MessageBox.Show("Bạn không có quyền xem thông tin thanh toán!");
                return;
            }
            LamMoi();

            txtLocMaHoaDon.Clear();
            cboLocTrangThai.SelectedIndex = 0;
            cboLocPhuongThuc.SelectedIndex = 0;

            LoadHoaDon();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "PAYMENT"))
            {
                MessageBox.Show("Bạn không có quyền xem thông tin thanh toán!");
                return;
            }
            LoadHoaDon();

            if (dgvHoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy hóa đơn phù hợp!");
            }
        }
    }
}
