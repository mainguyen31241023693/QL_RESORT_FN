using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;
using System.Linq.Expressions;

namespace QL_RESORT
{
    public partial class frmCheckOut : Form
    {
        private int _maVaiTro;
        public frmCheckOut(int maVaiTro)
        {
            InitializeComponent();
            this.Load += frmCheckOut_Load;
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem =
                KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "CHECKOUT");

            bool coQuyenQuanLy =
                KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "CHECKOUT");

            // Nhóm tìm kiếm
            txtTimMaLuuTru.Enabled = coQuyenXem;
            txtTimKhachHang.Enabled = coQuyenXem;

            btnTimKiem.Enabled = coQuyenXem;
            btnLamMoi.Enabled = coQuyenXem;

            // Danh sách lưu trú
            dgvLuuTru.Enabled = coQuyenXem;

            // Chọn nhân viên thực hiện Check-out
            cboNhanVienCheckOut.Enabled = coQuyenQuanLy;

            // Nút xác nhận Check-out
            btnXacNhanCheckOut.Enabled = coQuyenQuanLy;
        }
        private void LoadDanhSachNhanVien()
        {
            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var danhSach = db.NhanViens
                        .Where(x => x.TrangThai == "Đang làm việc")
                        .Select(x => new
                        {
                            x.MaNhanVien,
                            x.HoTen
                        })
                        .ToList();

                    cboNhanVienCheckOut.DataSource = danhSach;
                    cboNhanVienCheckOut.DisplayMember = "HoTen";
                    cboNhanVienCheckOut.ValueMember = "MaNhanVien";
                    cboNhanVienCheckOut.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách nhân viên: " + ex.Message,
                    "Thông báo",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmCheckOut_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            LoadDanhSachNhanVien();
            LoadDanhSachLuuTru();
        }

        private void LoadDanhSachLuuTru(int? maLuuTru = null, string tenKhachHang = null)
        {
            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var danhSach = (from lt in db.LuuTrus
                                    join ct in db.ChiTietDatPhongs
                                    on lt.MaChiTietDatPhong equals ct.MaChiTietDatPhong

                                    join dp in db.DatPhongs
                                    on ct.MaDatPhong equals dp.MaDatPhong

                                    join kh in db.KhachHangs
                                    on dp.MaKhachHang equals kh.MaKhachHang

                                    join p in db.Phongs
                                    on ct.MaPhong equals p.MaPhong

                                    where lt.TrangThai == "Đang lưu trú"
                                        && (!maLuuTru.HasValue || lt.MaLuuTru == maLuuTru.Value)
                                        && (string.IsNullOrEmpty(tenKhachHang) || kh.HoTen.Contains(tenKhachHang))

                                    select new
                                    {
                                        lt.MaLuuTru,
                                        dp.MaDatPhong,
                                        kh.HoTen,
                                        kh.SoDienThoai,
                                        p.MaPhong,
                                        p.TenPhong,
                                        lt.NgayGioCheckIn,
                                        dp.NgayTraDuKien,
                                        lt.NgayGioCheckOut,
                                        lt.TrangThai
                                    }).ToList();

                    dgvLuuTru.DataSource = danhSach;

                    //đặt tên cho cột
                    dgvLuuTru.Columns["MaLuuTru"].HeaderText = "Mã lưu trú";
                    dgvLuuTru.Columns["MaDatPhong"].HeaderText = "Mã đặt phòng";
                    dgvLuuTru.Columns["HoTen"].HeaderText = "Khách hàng";
                    dgvLuuTru.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                    dgvLuuTru.Columns["MaPhong"].HeaderText = "Mã phòng";
                    dgvLuuTru.Columns["TenPhong"].HeaderText = "Tên phòng";
                    dgvLuuTru.Columns["NgayGioCheckIn"].HeaderText = "Ngày giờ Check-in";
                    dgvLuuTru.Columns["NgayTraDuKien"].HeaderText = "Ngày trả dự kiến";
                    dgvLuuTru.Columns["NgayGioCheckOut"].HeaderText = "Ngày giờ Check-out";
                    dgvLuuTru.Columns["TrangThai"].HeaderText = "Trạng thái";

                    //định dạng ngày giờ
                    dgvLuuTru.Columns["NgayGioCheckIn"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    dgvLuuTru.Columns["NgayTraDuKien"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvLuuTru.Columns["NgayGioCheckOut"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách lưu trú: " + ex.Message,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error );
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            int? maLuuTru = null;

            string tenKhachHang = txtTimKhachHang.Text.Trim();

            //ktra mã lưu trú
            if (!string.IsNullOrWhiteSpace(txtTimMaLuuTru.Text))
            {
                int ma;

                if (!int.TryParse(txtTimMaLuuTru.Text.Trim(), out ma))
                {
                    MessageBox.Show(
                        "Mã lưu trú phải là số nguyên!",
                        "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    txtTimMaLuuTru.Focus();
                    return;
                }

                maLuuTru = ma;
            }

            //thực hiện tìm kiếm
            LoadDanhSachLuuTru(maLuuTru, tenKhachHang);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimMaLuuTru.Clear();
            txtTimKhachHang.Clear();

            LoadDanhSachLuuTru();
        }

        private void dgvLuuTru_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvLuuTru.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dgvLuuTru.SelectedRows[0];

            //hiển thị thông tin lưu trú
            txtMaLuuTru.Text = row.Cells["MaLuuTru"].Value.ToString();

            txtMaDatPhong.Text = row.Cells["MaDatPhong"].Value.ToString();

            txtHoTen.Text = row.Cells["HoTen"].Value.ToString();

            txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value.ToString();

            txtPhong.Text = row.Cells["MaPhong"].Value.ToString()
                + " - "
                + row.Cells["TenPhong"].Value.ToString();

            txtNgayGioCheckIn.Text =
                Convert.ToDateTime(row.Cells["NgayGioCheckIn"].Value)
                .ToString("dd/MM/yyyy HH:mm");

            //hiển thị ngày trả dự kiến
            if (row.Cells["NgayTraDuKien"].Value != null
                && row.Cells["NgayTraDuKien"].Value != DBNull.Value)
            {
                txtNgayTraDuKien.Text =
                    Convert.ToDateTime(row.Cells["NgayTraDuKien"].Value)
                    .ToString("dd/MM/yyyy");
            }
            else
            {
                txtNgayTraDuKien.Clear();
            }

            txtTrangThai.Text = row.Cells["TrangThai"].Value.ToString();

            int maLuuTru = Convert.ToInt32(row.Cells["MaLuuTru"].Value);

            TinhChiPhi(maLuuTru);

        }

        private void TinhChiPhi(int maLuuTru)
        {
            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    // Lấy thông tin lượt lưu trú và giá phòng đã thỏa thuận
                    var thongTin = (from lt in db.LuuTrus
                                       join ct in db.ChiTietDatPhongs
                                       on lt.MaChiTietDatPhong equals ct.MaChiTietDatPhong
                                       where lt.MaLuuTru == maLuuTru
                                       select new
                                       {
                                           lt.NgayGioCheckIn,
                                           ct.DonGiaThoaThuan
                                       }).FirstOrDefault();

                    if (thongTin == null)
                        return;

                    //tính số đêm lưu trú
                    DateTime ngayCheckIn = thongTin.NgayGioCheckIn;
                    DateTime ngayCheckOut = DateTime.Now;

                    int soDem = (ngayCheckOut.Date - ngayCheckIn.Date).Days;

                    if (soDem < 0)
                        soDem = 0;

                    //tính tiền phòng
                    decimal tienPhong = soDem * thongTin.DonGiaThoaThuan;

                    //tính tổng tiền dịch vụ đã sử dụng
                    decimal tienDichVu = db.SuDungDichVus
                        .Where(x => x.MaLuuTru == maLuuTru)
                        .ToList()
                        .Sum(x => x.SoLuong * x.DonGiaTaiThoiDiemSuDung);

                    //tính tổng chi phí dự kiến
                    decimal tongChiPhi = tienPhong + tienDichVu;

                    //hiển thị chi phí
                    lblGiaTriTienPhong.Text = tienPhong.ToString("N0") + " đ";
                    lblGiaTriTienDichVu.Text = tienDichVu.ToString("N0") + " đ";
                    lblGiaTriTongChiPhi.Text = tongChiPhi.ToString("N0") + " đ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tính chi phí lưu trú: " + ex.Message,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXacNhanCheckOut_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "CHECKOUT"))
            {
                MessageBox.Show(
                    "Bạn không có quyền thực hiện Check-out!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            //ktra đã chọn lượt lưu trú chưa
            if (string.IsNullOrWhiteSpace(txtMaLuuTru.Text))
            {
                MessageBox.Show("Vui lòng chọn lượt lưu trú cần Check-Out!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maLuuTru = Convert.ToInt32(txtMaLuuTru.Text);

            //ktra nhân viên thực hiện check out
            if (cboNhanVienCheckOut.SelectedIndex == -1)
            {
                MessageBox.Show(
                   "Vui lòng chọn nhân viên thực hiện Check-out!",
                   "Thông báo",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning);

                cboNhanVienCheckOut.Focus();
                return;
            }
            int maNhanVien = Convert.ToInt32(
                cboNhanVienCheckOut.SelectedValue);
            //xác nhận
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn xác nhận Check-out cho lượt lưu trú này không?",
                "Xác nhận Check-out",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    //tìm lượt lưu trú
                    var luuTru = db.LuuTrus
                        .FirstOrDefault(x => x.MaLuuTru == maLuuTru);

                    if (luuTru == null)
                    {
                        MessageBox.Show("Không tìm thấy lượt lưu trú!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    //chỉ cho phép check out lượt đang lưu trú
                    if (luuTru.TrangThai != "Đang lưu trú")
                    {
                        MessageBox.Show("Lượt lưu trú này đã được Check-out hoặc không hợp lệ!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        LoadDanhSachLuuTru();
                        return;
                    }

                    //lấy thông tin chi tiết đặt phòng
                    var chiTiet = db.ChiTietDatPhongs
                        .FirstOrDefault(x =>
                            x.MaChiTietDatPhong == luuTru.MaChiTietDatPhong);

                    if (chiTiet == null)
                    {
                        MessageBox.Show("Không tìm thấy thông tin chi tiết đặt phòng!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    //lấy thông tin phòng
                    var phong = db.Phongs
                        .FirstOrDefault(x => x.MaPhong == chiTiet.MaPhong);

                    if (phong == null)
                    {
                        MessageBox.Show("Không tìm thấy thông tin phòng!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    //ktra trạng thái phòng
                    if (phong.TrangThai != "Đang sử dụng")
                    {
                        MessageBox.Show(
                            "Phòng không ở trạng thái Đang sử dụng nên không thể Check-out!",
                            "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    //ghi nhận thời gian chechk out thực tế
                    DateTime ngayGioCheckOut = DateTime.Now;

                    //Tính lại chi phí tại thời điểm xác nhận
                    int soDem = (ngayGioCheckOut.Date - luuTru.NgayGioCheckIn.Date).Days;

                    if (soDem < 0)
                        soDem = 0;

                    decimal tienPhong = soDem * chiTiet.DonGiaThoaThuan;

                    decimal tienDichVu = db.SuDungDichVus
                        .Where(x => x.MaLuuTru == maLuuTru)
                        .ToList()
                        .Sum(x => x.SoLuong * x.DonGiaTaiThoiDiemSuDung);

                    decimal tongChiPhi = tienPhong + tienDichVu;

                    //cập nhật thông tin lưu trú sang "hoàn tất"
                    luuTru.NgayGioCheckOut = ngayGioCheckOut;
                    luuTru.TrangThai = "Hoàn tất";

                    //ghi nhận nv thực hiện check out
                    luuTru.MaNVCheckOut = maNhanVien;



                    //cập nhật trạng thái phòng
                    phong.TrangThai = "Chờ dọn dẹp";

                    //ktra các phòng thuộc cùng đơn đặt phòng
                    var danhSachMaChiTiet = db.ChiTietDatPhongs
                        .Where(x => x.MaDatPhong == chiTiet.MaDatPhong)
                        .Select(x => x.MaChiTietDatPhong)
                        .ToList();

                    //lấy danh sách lượt lưu trú của các phòng trong đơn
                    var danhSachLuuTru = db.LuuTrus
                        .Where(x => danhSachMaChiTiet.Contains(x.MaChiTietDatPhong))
                        .ToList();

                    //ktra tất cả phòng đã có lượt lưu trú và tất cà lượt lưu trú đều đã hoàn tất
                    bool tatCaDaCheckOut =
                        danhSachLuuTru.Count == danhSachMaChiTiet.Count
                        && danhSachLuuTru.All(x => x.TrangThai == "Hoàn tất");

                    //nếu tất cả phòng đã check out thì hoàn tất đơn
                    if (tatCaDaCheckOut)
                    {
                        var datPhong = db.DatPhongs
                            .FirstOrDefault(x => x.MaDatPhong == chiTiet.MaDatPhong);

                        if (datPhong != null)
                        {
                            datPhong.TrangThai = "Hoàn tất";
                        }
                    }
                    //lưu
                    db.SaveChanges();

                    MessageBox.Show(
                        "Check-out thành công!\n\n"
                        + "Tiền phòng: " + tienPhong.ToString("N0") + "đ\n"
                        + "Tiền dịch vụ: " + tienDichVu.ToString("N0") + "đ\n"
                        + "Tổng chi phí dự kiến: " + tongChiPhi.ToString("N0") + "đ",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                //tải lại danh sách sau khi check out
                LoadDanhSachLuuTru();
                //xóa thông tin đang hiển thị
                btnLamMoiThongTin_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xác nhận Check-out: " + ex.Message,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoiThongTin_Click(object sender, EventArgs e)
        {
            txtMaLuuTru.Clear();
            txtMaDatPhong.Clear();
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            txtNgayGioCheckIn.Clear();
            txtNgayTraDuKien.Clear();
            txtPhong.Clear();
            txtTrangThai.Clear();

            lblGiaTriTienPhong.Text = "0 đ";
            lblGiaTriTienDichVu.Text = "0 đ";
            lblGiaTriTongChiPhi.Text = "0 đ";

            cboNhanVienCheckOut.SelectedIndex = -1;

            dgvLuuTru.ClearSelection();
        }

        
    }
}
