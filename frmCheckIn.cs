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
    public partial class frmCheckIn : Form
    {
        private int _maVaiTro;
        private int _maNhanVien;
        private int _maDatPhongDangChon;
        private int _maChiTietDatPhongDangChon;
        private int _soNguoiO;
        private int _sucChua;
        private DateTime _ngayNhanDuKien;

        public frmCheckIn(int maNhanVien, int maVaiTro)
        {
            InitializeComponent();
            _maNhanVien = maNhanVien;
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem =
                KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "CHECKIN");

            bool coQuyenQuanLy =
                KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "CHECKIN");

            // Điều kiện tìm kiếm
            txtMaDatPhong.Enabled = coQuyenXem;
            txtKhachHang.Enabled = coQuyenXem;

            // Nút tìm kiếm và làm mới
            btnTimKiem.Enabled = coQuyenXem;
            btnLamMoi.Enabled = coQuyenXem;

            // Danh sách đặt phòng và chi tiết phòng
            dgvDSDatPhong.Enabled = coQuyenXem;
            dgvChiTietDP.Enabled = coQuyenXem;

            // Chỉ người có quyền quản lý mới được xác nhận số lượng khách
            chkXacNhanSoLuong.Enabled = coQuyenQuanLy;

            // Chỉ người có quyền quản lý mới được Check-in
            btnCheckIn.Enabled = false;
        }
        private void frmCheckIn_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            dtpNgayCheckIn.Value = DateTime.Now;
            LamMoiThongTin();
            LoadDanhSachDatPhong();
        }
        private void LoadDanhSachDatPhong()
        {
            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var danhSach = db.DatPhongs
                        .Where(dp =>
                            dp.TrangThai == "Đã xác nhận" ||
                            dp.TrangThai == "Đã check-in một phần")
                        .Select(dp => new
                        {
                            dp.MaDatPhong,
                            TenKhachHang = dp.KhachHang.HoTen,
                            SoDienThoai = dp.KhachHang.SoDienThoai,
                            dp.NgayNhanDuKien,
                            dp.NgayTraDuKien,
                            dp.TrangThai,

                            TongSoPhong = dp.ChiTietDatPhongs.Count(),

                            SoPhongDaCheckIn = dp.ChiTietDatPhongs
                                .Count(ct => ct.LuuTrus.Any())
                        })
                        .OrderBy(dp => dp.NgayNhanDuKien)
                        .ToList();

                    dgvDSDatPhong.DataSource = danhSach;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đặt phòng: " + ex.Message);
            }
            // Đổi tên tiêu đề cột
            dgvDSDatPhong.Columns["MaDatPhong"].HeaderText = "Mã đặt phòng";
            dgvDSDatPhong.Columns["TenKhachHang"].HeaderText = "Tên khách hàng";
            dgvDSDatPhong.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            dgvDSDatPhong.Columns["NgayNhanDuKien"].HeaderText = "Ngày nhận dự kiến";
            dgvDSDatPhong.Columns["NgayTraDuKien"].HeaderText = "Ngày trả dự kiến";
            dgvDSDatPhong.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvDSDatPhong.Columns["TongSoPhong"].HeaderText = "Tổng số phòng";
            dgvDSDatPhong.Columns["SoPhongDaCheckIn"].HeaderText = "Số phòng đã CheckIn";
        }
        private void dgvDSDatPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            _maDatPhongDangChon = Convert.ToInt32(
                dgvDSDatPhong.Rows[e.RowIndex]
                .Cells["MaDatPhong"].Value
            );
            LamMoiThongTin();
            HienThiThongTinDon(_maDatPhongDangChon);
            LoadChiTietPhong(_maDatPhongDangChon);
        }
        private void HienThiThongTinDon(int maDatPhong)
        {
            using (var db = new ResortManagementDBEntities())
            {
                var dp = db.DatPhongs
                    .FirstOrDefault(x => x.MaDatPhong == maDatPhong);
                if (dp == null)
                    return;
                txtMaDP.Text = dp.MaDatPhong.ToString();
                // Thông tin khách hàng
                txtTenKhachHang.Text = dp.KhachHang.HoTen;
                txtSoDienThoai.Text = dp.KhachHang.SoDienThoai;
                // Trạng thái đơn
                txtTrangThaiDatPhong.Text = dp.TrangThai;
                // Nhân viên phụ trách
                txtNhanVienDat.Text = dp.NhanVien.HoTen;
                // Ngày nhận và ngày trả
                dtpNgayNhan.Value = dp.NgayNhanDuKien;
                dtpNgayTra.Value = dp.NgayTraDuKien;
            }
        }
        private void LoadChiTietPhong(int maDatPhong)
        {
            using (var db = new ResortManagementDBEntities())
            {
                // Lấy thông tin các phòng thuộc đơn đặt phòng
                var list_result = from ct in db.ChiTietDatPhongs
                                  where ct.MaDatPhong == maDatPhong
                                  select new
                                  {
                                      ct.MaChiTietDatPhong,
                                      ct.MaPhong,
                                      TenPhong = ct.Phong.TenPhong,
                                      TenLoaiPhong = ct.Phong.LoaiPhong.TenLoaiPhong,
                                      ct.SoNguoiO,
                                      SucChua = ct.Phong.LoaiPhong.SucChua,
                                      TrangThaiCheckIn = ct.LuuTrus.Any()
                                          ? ct.LuuTrus.FirstOrDefault().TrangThai
                                          : "Chưa check-in"
                                  };
                dgvChiTietDP.DataSource = list_result.ToList();
                dgvChiTietDP.Columns["MaChiTietDatPhong"].Visible = false;
                dgvChiTietDP.Columns["MaPhong"].HeaderText = "Mã phòng";
                dgvChiTietDP.Columns["TenPhong"].HeaderText = "Tên phòng";
                dgvChiTietDP.Columns["TenLoaiPhong"].HeaderText = "Tên loại phòng";
                dgvChiTietDP.Columns["SoNguoiO"].HeaderText = "Số người ở";
                dgvChiTietDP.Columns["SucChua"].HeaderText = "Sức chứa";
                dgvChiTietDP.Columns["TrangThaiCheckIn"].HeaderText = "Trạng thái CheckIn";

            }
        }

        private void dgvChiTietDP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            int maChiTiet = Convert.ToInt32(dgvChiTietDP.Rows[e.RowIndex].Cells["MaChiTietDatPhong"].Value);
            HienThiThongTinPhong(maChiTiet);
        }

        private void HienThiThongTinPhong(int maChiTiet)
        {
            using (var db = new ResortManagementDBEntities())
            {
                // Lấy thông tin chi tiết phòng và các thông tin liên quan
                var list = from ct in db.ChiTietDatPhongs
                           where ct.MaChiTietDatPhong == maChiTiet
                           select new
                           {
                               ct.MaChiTietDatPhong,
                               ct.MaDatPhong,

                               // Thông tin phòng
                               MaPhong = ct.Phong.MaPhong,
                               TenPhong = ct.Phong.TenPhong,

                               // Thông tin loại phòng
                               SucChua = ct.Phong.LoaiPhong.SucChua,

                               // Thông tin đặt phòng
                               NgayNhanDuKien = ct.DatPhong.NgayNhanDuKien,
                               NgayTraDuKien = ct.DatPhong.NgayTraDuKien,
                               TrangThaiDatPhong = ct.DatPhong.TrangThai,

                               // Thông tin khách hàng
                               TenKhachHang = ct.DatPhong.KhachHang.HoTen,
                               SoDienThoai = ct.DatPhong.KhachHang.SoDienThoai,

                               // Thông tin nhân viên
                               TenNhanVien = ct.DatPhong.NhanVien.HoTen,

                               // Số người đăng ký
                               ct.SoNguoiO,

                               // Kiểm tra đã Check-in chưa
                               DaCheckIn = ct.LuuTrus.Any()
                           };

                var thongTin = list.FirstOrDefault();

                if (thongTin == null)
                    return;

                // Lưu thông tin để kiểm tra điều kiện Check-in
                _maChiTietDatPhongDangChon = thongTin.MaChiTietDatPhong;
                _soNguoiO = thongTin.SoNguoiO;
                _sucChua = thongTin.SucChua;
                _ngayNhanDuKien = thongTin.NgayNhanDuKien;

                // Hiển thị thông tin lên các control
                txtMaDP.Text = thongTin.MaDatPhong.ToString();
                txtTenKhachHang.Text = thongTin.TenKhachHang;
                txtSoDienThoai.Text = thongTin.SoDienThoai;
                txtTenPhong.Text = thongTin.TenPhong;
                txtSoNguoiO.Text = thongTin.SoNguoiO.ToString();
                txtTrangThaiDatPhong.Text = thongTin.TrangThaiDatPhong;
                txtNhanVienDat.Text = thongTin.TenNhanVien;

                dtpNgayNhan.Value = thongTin.NgayNhanDuKien;
                dtpNgayTra.Value = thongTin.NgayTraDuKien;
                dtpNgayCheckIn.Value = DateTime.Now;

                // Kiểm tra phòng đã Check-in hay chưa
                if (thongTin.DaCheckIn)
                {
                    chkXacNhanSoLuong.Checked = false;
                    chkXacNhanSoLuong.Enabled = false;
                    btnCheckIn.Enabled = false;
                }
                else
                {
                    chkXacNhanSoLuong.Enabled = KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "CHECKIN");
                    chkXacNhanSoLuong.Checked = false;

                    KiemTraDieuKienCheckIn();
                }
            }
        }
        private void chkXacNhanSoLuong_CheckedChanged(object sender, EventArgs e)
        {
            KiemTraDieuKienCheckIn();
        }
        private void KiemTraDieuKienCheckIn()
        {
            // Chỉ người có quyền quản lý mới được Check-in
            btnCheckIn.Enabled = false;

            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "CHECKIN"))
                return;

            // Kiểm tra đã chọn phòng chưa
            if (_maChiTietDatPhongDangChon <= 0)
                return;

            // Kiểm tra đã xác nhận số lượng khách chưa
            if (!chkXacNhanSoLuong.Checked)
                return;

            // Kiểm tra số người đăng ký có vượt sức chứa không
            if (_soNguoiO > _sucChua)
                return;

            // Kiểm tra đã đến ngày nhận phòng chưa
            if (DateTime.Today < _ngayNhanDuKien.Date)
                return;

            btnCheckIn.Enabled = true;
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "CHECKIN"))
            {
                MessageBox.Show(
                    "Bạn không có quyền thực hiện Check-in!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            // Bước 1: Kiểm tra người dùng đã chọn phòng và xác nhận số lượng
            if (_maChiTietDatPhongDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn phòng cần Check-in.");
                return;
            }

            if (chkXacNhanSoLuong.Checked == false)
            {
                MessageBox.Show("Vui lòng xác nhận số lượng khách.");
                return;
            }

            // Bước 2: Xác nhận thao tác Check-in
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn Check-in phòng này không?",
                "Xác nhận Check-in",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (xacNhan != DialogResult.Yes)
                return;

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    // Bước 3: Lấy thông tin chi tiết đặt phòng
                    var list = from ct in db.ChiTietDatPhongs
                               where ct.MaChiTietDatPhong == _maChiTietDatPhongDangChon
                               select new
                               {
                                   ct.MaChiTietDatPhong,
                                   ct.MaDatPhong,
                                   ct.MaPhong,
                                   ct.SoNguoiO,

                                   TrangThaiDatPhong = ct.DatPhong.TrangThai,
                                   NgayNhanDuKien = ct.DatPhong.NgayNhanDuKien,

                                   TrangThaiPhong = ct.Phong.TrangThai,
                                   SucChua = ct.Phong.LoaiPhong.SucChua,

                                   MaNhanVienDat = ct.DatPhong.MaNhanVien
                               };

                    var thongTin = list.FirstOrDefault();

                    if (thongTin == null)
                    {
                        MessageBox.Show("Không tìm thấy phòng trong đơn đặt.");
                        return;
                    }

                    // Bước 4: Kiểm tra trạng thái đơn đặt phòng
                    if (thongTin.TrangThaiDatPhong != "Đã xác nhận" &&
                        thongTin.TrangThaiDatPhong != "Đã check-in một phần")
                    {
                        MessageBox.Show("Đơn đặt phòng không đủ điều kiện Check-in.");
                        return;
                    }

                    // Bước 5: Kiểm tra ngày nhận phòng
                    if (DateTime.Today < thongTin.NgayNhanDuKien.Date)
                    {
                        MessageBox.Show("Chưa đến ngày nhận phòng dự kiến.");
                        return;
                    }

                    // Bước 6: Kiểm tra phòng đã Check-in chưa
                    var listLuuTru = from lt in db.LuuTrus
                                     where lt.MaChiTietDatPhong == thongTin.MaChiTietDatPhong
                                     select lt;

                    if (listLuuTru.Any())
                    {
                        MessageBox.Show("Phòng này đã được Check-in.");
                        return;
                    }

                    // Bước 7: Kiểm tra trạng thái phòng
                    var phong = db.Phongs.FirstOrDefault(
                        p => p.MaPhong == thongTin.MaPhong
                    );

                    if (phong == null)
                    {
                        MessageBox.Show("Không tìm thấy thông tin phòng.");
                        return;
                    }

                    if (phong.TrangThai != "Trống")
                    {
                        MessageBox.Show("Phòng hiện không ở trạng thái Trống.");
                        return;
                    }

                    // Bước 8: Kiểm tra sức chứa phòng
                    if (thongTin.SoNguoiO > thongTin.SucChua)
                    {
                        MessageBox.Show("Số người đăng ký vượt quá sức chứa phòng.");
                        return;
                    }

                    // Bước 9: Tạo lượt lưu trú
                    LuuTru luuTru = new LuuTru();

                    luuTru.MaChiTietDatPhong = thongTin.MaChiTietDatPhong;
                    luuTru.NgayGioCheckIn = DateTime.Now;
                    luuTru.NgayGioCheckOut = null;
                    luuTru.TrangThai = "Đang lưu trú";
                    luuTru.MaNVCheckIn = _maNhanVien;
                    luuTru.MaNVCheckOut = null;

                    db.LuuTrus.Add(luuTru);

                    // Bước 10: Cập nhật trạng thái phòng
                    phong.TrangThai = "Đang sử dụng";

                    db.SaveChanges();

                    // Bước 11: Kiểm tra số phòng đã Check-in trong đơn
                    var listChiTiet = from ct in db.ChiTietDatPhongs
                                      where ct.MaDatPhong == thongTin.MaDatPhong
                                      select ct;

                    int tongSoPhong = listChiTiet.Count();

                    var listDaCheckIn = from lt in db.LuuTrus
                                        join ct in db.ChiTietDatPhongs
                                        on lt.MaChiTietDatPhong equals ct.MaChiTietDatPhong
                                        where ct.MaDatPhong == thongTin.MaDatPhong
                                        select lt;

                    int soPhongDaCheckIn = listDaCheckIn.Count();

                    // Bước 12: Cập nhật trạng thái đơn đặt phòng
                    var datPhong = db.DatPhongs.FirstOrDefault(
                        dp => dp.MaDatPhong == thongTin.MaDatPhong
                    );

                    if (soPhongDaCheckIn == tongSoPhong)
                    {
                        datPhong.TrangThai = "Đang lưu trú";
                    }
                    else
                    {
                        datPhong.TrangThai = "Đã check-in một phần";
                    }

                    db.SaveChanges();
                }

                // Bước 13: Thông báo và tải lại dữ liệu
                MessageBox.Show(
                    "Check-in phòng thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                LoadDanhSachDatPhong();
                LoadChiTietPhong(_maDatPhongDangChon);

                LamMoiThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi Check-in: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string maDatPhong = txtMaDatPhong.Text.Trim();
            string tenKhachHang = txtKhachHang.Text.Trim();

            using (var db = new ResortManagementDBEntities())
            {
                var list = db.DatPhongs.Where(dp =>
                    dp.TrangThai == "Đã xác nhận" ||
                    dp.TrangThai == "Đã check-in một phần");

                // Tìm kiếm theo mã đặt phòng
                if (!string.IsNullOrEmpty(maDatPhong))
                {
                    int ma;

                    if (!int.TryParse(maDatPhong, out ma))
                    {
                        MessageBox.Show("Mã đặt phòng phải là số!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    list = list.Where(dp => dp.MaDatPhong == ma);
                }

                // Tìm kiếm theo tên khách hàng
                if (!string.IsNullOrEmpty(tenKhachHang))
                {
                    list = list.Where(dp =>
                        dp.KhachHang.HoTen.Contains(tenKhachHang));
                }

                // Lấy danh sách kết quả
                var list_result = list.Select(dp => new
                {
                    dp.MaDatPhong,
                    TenKhachHang = dp.KhachHang.HoTen,
                    SoDienThoai = dp.KhachHang.SoDienThoai,
                    dp.NgayNhanDuKien,
                    dp.NgayTraDuKien,
                    dp.TrangThai,
                    TongSoPhong = dp.ChiTietDatPhongs.Count(),
                    SoPhongDaCheckIn = dp.ChiTietDatPhongs
                        .Count(ct => ct.LuuTrus.Any())
                }).ToList();

                dgvDSDatPhong.DataSource = list_result;
            }

            // Xóa thông tin phòng đang chọn
            _maDatPhongDangChon = 0;
            dgvChiTietDP.DataSource = null;
            LamMoiThongTin();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaDatPhong.Clear();
            txtKhachHang.Clear();

            _maDatPhongDangChon = 0;

            dgvChiTietDP.DataSource = null;

            LamMoiThongTin();
            LoadDanhSachDatPhong();
        }
        private void LamMoiThongTin()
        {
            _maChiTietDatPhongDangChon = 0;
            _soNguoiO = 0;
            _sucChua = 0;
            _ngayNhanDuKien = DateTime.MinValue;

            txtMaDP.Clear();
            txtTenKhachHang.Clear();
            txtSoDienThoai.Clear();
            txtTrangThaiDatPhong.Clear();
            txtTenPhong.Clear();
            txtSoNguoiO.Clear();
            txtNhanVienDat.Clear();

            dtpNgayNhan.Value = DateTime.Today;
            dtpNgayTra.Value = DateTime.Today;
            dtpNgayCheckIn.Value = DateTime.Now;

            chkXacNhanSoLuong.Checked = false;
            chkXacNhanSoLuong.Enabled = KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "CHECKIN");

            btnCheckIn.Enabled = false;

            dgvChiTietDP.ClearSelection();
        }

        
    }
}
