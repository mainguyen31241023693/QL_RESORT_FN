using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_RESORT
{
    public partial class frmChiTietDatPhong : Form
    {
        private int maDatPhong;
        private string maPhongDangChon = null;
        private string duLieuBanDau;
        private List<ChiTietDatPhong> danhSachPhongDaChon = new List<ChiTietDatPhong>();
        public frmChiTietDatPhong(int maDP)
        {
            InitializeComponent();
            maDatPhong = maDP;
        }
        private void KiemTraQuyenChinhSua()
        {
            bool duocChinhSua = cboTrangThai.Text == "Đã xác nhận";

            // Thông tin đơn đặt phòng
            txtMaDatPhong.Enabled = duocChinhSua;
            txtKhachHang.Enabled = duocChinhSua;
            txtNhanVien.Enabled = duocChinhSua;
            cboTrangThai.Enabled = duocChinhSua;

            dtpNgayDat.Enabled = duocChinhSua;
            dtpNgayNhan.Enabled = duocChinhSua;
            dtpNgayTra.Enabled = duocChinhSua;

            txtTongTien.Enabled = duocChinhSua;

            // Danh sách phòng
            cboPhong.Enabled = duocChinhSua;
            txtSoNguoiO.Enabled = duocChinhSua;
            txtDonGiaThoaThuan.Enabled = duocChinhSua;
            // Các nút chức năng
            btnThemPhong.Enabled = duocChinhSua;
            btnXoaPhong.Enabled = duocChinhSua;
            btnLuu.Enabled = duocChinhSua;
            if (!duocChinhSua)
            {
                MessageBox.Show(
                    "Đơn đặt phòng đã phát sinh Check-in hoặc đã bị hủy. " +
                    "Bạn chỉ được xem và không được phép chỉnh sửa đơn này.",
                    "Không thể chỉnh sửa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
        private void frmChiTietDatPhong_Load(object sender, EventArgs e)
        {
            LoadThongTinDatPhong();
            LoadPhong();
        }
        private void LoadPhong()
        {
            using (var db = new ResortManagementDBEntities())
            {
                DateTime ngayNhan = dtpNgayNhan.Value.Date;
                DateTime ngayTra = dtpNgayTra.Value.Date;

                // Bước 1: Lấy mã các phòng đã có trong danh sách tạm
                List<string> danhSachMaPhongDaChon =
                    danhSachPhongDaChon
                    .Select(x => x.MaPhong)
                    .ToList();

                // Bước 2: Lấy mã các phòng đã được đặt
                // trong khoảng thời gian đang xét
                List<string> danhSachMaPhongDangDat =
                    (from ct in db.ChiTietDatPhongs
                     where ct.MaDatPhong != maDatPhong
                           && ct.DatPhong.TrangThai != "Đã hủy"
                           && ct.DatPhong.NgayNhanDuKien < ngayTra
                           && ct.DatPhong.NgayTraDuKien > ngayNhan
                     select ct.MaPhong)
                    .Distinct()
                    .ToList();

                // Bước 3: Lấy các phòng còn khả dụng
                var danhSachPhong =
                    (from p in db.Phongs
                     where p.TrangThai == "Trống"
                           && !danhSachMaPhongDaChon.Contains(p.MaPhong)
                           && !danhSachMaPhongDangDat.Contains(p.MaPhong)
                     select new
                     {
                         p.MaPhong,
                         p.TenPhong
                     }).ToList();

                // Bước 4: Hiển thị lên ComboBox
                cboPhong.DataSource = null;
                cboPhong.DataSource = danhSachPhong;
                cboPhong.DisplayMember = "TenPhong";
                cboPhong.ValueMember = "MaPhong";
                cboPhong.SelectedIndex = -1;
            }
        }
        private void LoadThongTinDatPhong()
        {
            using (var db = new ResortManagementDBEntities())
            {
                // 1. Lấy thông tin đơn đặt phòng
                var datPhong = (from dp in db.DatPhongs
                                where dp.MaDatPhong == maDatPhong
                                select dp).FirstOrDefault();

                if (datPhong == null)
                {
                    MessageBox.Show("Không tìm thấy đơn đặt phòng!");
                    this.Close();
                    return;
                }

                // 2. Hiển thị thông tin chung
                txtMaDatPhong.Text = datPhong.MaDatPhong.ToString();
                txtKhachHang.Text = datPhong.KhachHang.HoTen;
                txtNhanVien.Text = datPhong.NhanVien.HoTen;
                dtpNgayDat.Value = datPhong.NgayDat;
                dtpNgayNhan.Value = datPhong.NgayNhanDuKien;
                dtpNgayTra.Value = datPhong.NgayTraDuKien;
                cboTrangThai.Text = datPhong.TrangThai;
                KiemTraQuyenChinhSua();
                // 3. Lấy danh sách phòng thuộc đơn đặt phòng
                danhSachPhongDaChon = (from ct in db.ChiTietDatPhongs
                                       where ct.MaDatPhong == maDatPhong
                                       select ct).ToList();
                // 4. Tạo danh sách hiển thị
                var danhSachPhong = (from ct in danhSachPhongDaChon
                                     select new
                                     {
                                         ct.MaPhong,
                                         ct.Phong.TenPhong,
                                         ct.SoNguoiO,
                                         ct.DonGiaThoaThuan
                                     }).ToList();
                // 5. Hiển thị lên DataGridView
                dgvPhongDaChon.DataSource = danhSachPhong;
                dgvPhongDaChon.Columns["MaPhong"].HeaderText = "Mã phòng";
                dgvPhongDaChon.Columns["TenPhong"].HeaderText = "Tên phòng";
                dgvPhongDaChon.Columns["SoNguoiO"].HeaderText = "Số người ở";
                dgvPhongDaChon.Columns["DonGiaThoaThuan"].HeaderText = "Đơn giá thỏa thuận";
                dgvPhongDaChon.Columns["DonGiaThoaThuan"].DefaultCellStyle.Format = "N0";
                // 6. Tính tổng tiền dự kiến
                int soDem = (dtpNgayTra.Value.Date - dtpNgayNhan.Value.Date).Days;
                decimal tongTien = danhSachPhong.Sum(x => x.DonGiaThoaThuan * soDem);
                txtTongTien.Text = tongTien.ToString("N0");
            }
        }
        private void HienThiDanhSachPhong()
        {
            using (var db = new ResortManagementDBEntities())
            {
                var danhSachMaPhong = danhSachPhongDaChon
                    .Select(x => x.MaPhong)
                    .ToList();

                var danhSachTenPhong = (from p in db.Phongs
                                        where danhSachMaPhong.Contains(p.MaPhong)
                                        select new
                                        {
                                            p.MaPhong,
                                            p.TenPhong
                                        }).ToList();

                var danhSach = (from ct in danhSachPhongDaChon
                                join p in danhSachTenPhong
                                on ct.MaPhong equals p.MaPhong
                                select new
                                {
                                    ct.MaPhong,
                                    p.TenPhong,
                                    ct.SoNguoiO,
                                    ct.DonGiaThoaThuan
                                }).ToList();

                dgvPhongDaChon.DataSource = null;
                dgvPhongDaChon.DataSource = danhSach;

                dgvPhongDaChon.Columns["MaPhong"].HeaderText = "Mã phòng";
                dgvPhongDaChon.Columns["TenPhong"].HeaderText = "Tên phòng";
                dgvPhongDaChon.Columns["SoNguoiO"].HeaderText = "Số người ở";
                dgvPhongDaChon.Columns["DonGiaThoaThuan"].HeaderText = "Đơn giá thỏa thuận";

                dgvPhongDaChon.Columns["DonGiaThoaThuan"].DefaultCellStyle.Format = "N0";
            }
        }
        private void CapNhatTongTien()
        {
            // Tính số đêm lưu trú
            int soDem = (dtpNgayTra.Value.Date - dtpNgayNhan.Value.Date).Days;

            // Tính tổng tiền dự kiến của tất cả phòng
            decimal tongTien = danhSachPhongDaChon.Sum(
                x => x.DonGiaThoaThuan * soDem
            );

            // Hiển thị tổng tiền
            txtTongTien.Text = tongTien.ToString("N0");
        }

        private void dgvPhongDaChon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            // Lấy dòng đang chọn
            DataGridViewRow dong = dgvPhongDaChon.Rows[e.RowIndex];
            // Lấy mã phòng
            maPhongDangChon = dong.Cells["MaPhong"].Value.ToString();
            // Hiển thị thông tin lên các control
            txtSoNguoiO.Text = dong.Cells["SoNguoiO"].Value.ToString();
            txtDonGiaThoaThuan.Text =Convert.ToDecimal(dong.Cells["DonGiaThoaThuan"].Value).ToString("N0");
        }

        private void btnThemPhong_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra ngày nhận và ngày trả
            DateTime ngayNhan = dtpNgayNhan.Value.Date;
            DateTime ngayTra = dtpNgayTra.Value.Date;

            if (ngayNhan < DateTime.Today || ngayTra <= ngayNhan)
            {
                MessageBox.Show("Ngày nhận hoặc ngày trả không hợp lệ!");
                return;
            }

            // 2. Kiểm tra số người ở
            int soNguoiO;

            if (!int.TryParse(txtSoNguoiO.Text.Trim(), out soNguoiO)
                || soNguoiO <= 0)
            {
                MessageBox.Show("Số người ở phải là số nguyên lớn hơn 0!");
                return;
            }

            // 3. Kiểm tra đơn giá
            decimal donGia;

            if (!decimal.TryParse(
                txtDonGiaThoaThuan.Text.Replace(",", "").Trim(),
                out donGia) || donGia <= 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ!");
                return;
            }

            using (var db = new ResortManagementDBEntities())
            {
                // TRƯỜNG HỢP 1: Cập nhật phòng đang chọn
                if (!string.IsNullOrEmpty(maPhongDangChon))
                {
                    var phong = danhSachPhongDaChon
                        .FirstOrDefault(x => x.MaPhong == maPhongDangChon);

                    if (phong == null)
                    {
                        MessageBox.Show("Không tìm thấy phòng cần cập nhật!");
                        return;
                    }

                    var thongTinPhong = (from p in db.Phongs
                                         where p.MaPhong == maPhongDangChon
                                         select new
                                         {
                                             p.LoaiPhong.SucChua
                                         }).FirstOrDefault();

                    if (thongTinPhong == null || soNguoiO > thongTinPhong.SucChua)
                    {
                        MessageBox.Show("Số người ở vượt quá sức chứa của phòng!");
                        return;
                    }

                    phong.SoNguoiO = soNguoiO;
                    phong.DonGiaThoaThuan = donGia;
                }
                // TRƯỜNG HỢP 2: Thêm phòng mới
                else
                {
                    if (cboPhong.SelectedIndex < 0)
                    {
                        MessageBox.Show("Vui lòng chọn phòng cần thêm!");
                        return;
                    }

                    string maPhong = cboPhong.SelectedValue.ToString();

                    if (danhSachPhongDaChon.Any(x => x.MaPhong == maPhong))
                    {
                        MessageBox.Show("Phòng này đã có trong đơn đặt phòng!");
                        return;
                    }

                    var phong = (from p in db.Phongs
                                 where p.MaPhong == maPhong
                                 select new
                                 {
                                     p.LoaiPhong.SucChua,
                                     p.TrangThai
                                 }).FirstOrDefault();

                    if (phong == null || phong.TrangThai != "Trống")
                    {
                        MessageBox.Show("Phòng không còn khả dụng!");
                        return;
                    }

                    if (soNguoiO > phong.SucChua)
                    {
                        MessageBox.Show("Số người ở vượt quá sức chứa của phòng!");
                        return;
                    }

                    var chiTiet = new ChiTietDatPhong
                    {
                        MaDatPhong = maDatPhong,
                        MaPhong = maPhong,
                        SoNguoiO = soNguoiO,
                        DonGiaThoaThuan = donGia
                    };

                    danhSachPhongDaChon.Add(chiTiet);
                }
            }
            maPhongDangChon = null;

            HienThiDanhSachPhong();
            CapNhatTongTien();
            LoadPhong();

            // Xóa lựa chọn sau khi thêm thành công
            cboPhong.SelectedIndex = -1;
            txtSoNguoiO.Clear();
            txtDonGiaThoaThuan.Clear();

            MessageBox.Show("Đã cập nhật thông tin thành công!");
        }

        private void btnXoaPhong_Click(object sender, EventArgs e)
        {
            // Kiểm tra đã chọn phòng chưa
            if (string.IsNullOrEmpty(maPhongDangChon))
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa!");
                return;
            }

            // Tìm phòng trong danh sách tạm
            var phongCanXoa = danhSachPhongDaChon
                .FirstOrDefault(x => x.MaPhong == maPhongDangChon);

            if (phongCanXoa == null)
            {
                MessageBox.Show("Không tìm thấy phòng cần xóa!");
                return;
            }

            // Xóa khỏi danh sách tạm
            danhSachPhongDaChon.Remove(phongCanXoa);

            // Xóa trạng thái đang chọn
            maPhongDangChon = null;

            // Làm mới giao diện
            HienThiDanhSachPhong();
            CapNhatTongTien();
            LoadPhong();

            // Xóa dữ liệu nhập
            txtSoNguoiO.Clear();
            txtDonGiaThoaThuan.Clear();

            MessageBox.Show("Đã xóa phòng khỏi danh sách!");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra ngày nhận và ngày trả
            DateTime ngayNhan = dtpNgayNhan.Value.Date;
            DateTime ngayTra = dtpNgayTra.Value.Date;

            if (ngayTra <= ngayNhan)
            {
                MessageBox.Show("Ngày trả phòng phải lớn hơn ngày nhận phòng!");
                return;
            }

            // 2. Kiểm tra danh sách phòng
            if (danhSachPhongDaChon.Count == 0)
            {
                MessageBox.Show("Đơn đặt phòng phải có ít nhất một phòng!");
                return;
            }

            using (var db = new ResortManagementDBEntities())
            {
                // 3. Lấy đơn đặt phòng cần cập nhật
                var datPhong = (from dp in db.DatPhongs
                                where dp.MaDatPhong == maDatPhong
                                select dp).FirstOrDefault();

                if (datPhong == null)
                {
                    MessageBox.Show("Không tìm thấy đơn đặt phòng!");
                    return;
                }
                if (datPhong.TrangThai != "Đã xác nhận")
                {
                    MessageBox.Show(
                        "Đơn đặt phòng không còn ở trạng thái Đã xác nhận. " +
                        "Không thể thực hiện chỉnh sửa!",
                        "Không thể chỉnh sửa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    KiemTraQuyenChinhSua();
                    return;
                }
                // 4. Cập nhật ngày nhận và ngày trả
                datPhong.NgayNhanDuKien = ngayNhan;
                datPhong.NgayTraDuKien = ngayTra;

                // 5. Lấy danh sách chi tiết phòng hiện có trong database
                var danhSachChiTietTrongDB =
                    (from ct in db.ChiTietDatPhongs
                     where ct.MaDatPhong == maDatPhong
                     select ct).ToList();

                // 6. Xử lý phòng cũ
                foreach (var ctDB in danhSachChiTietTrongDB)
                {
                    var phongTrongDanhSach = danhSachPhongDaChon
                        .FirstOrDefault(x =>
                            x.MaChiTietDatPhong == ctDB.MaChiTietDatPhong);

                    if (phongTrongDanhSach == null)
                    {
                        // Phòng đã bị xóa khỏi danh sách tạm
                        db.ChiTietDatPhongs.Remove(ctDB);
                    }
                    else
                    {
                        // Cập nhật thông tin phòng
                        ctDB.SoNguoiO = phongTrongDanhSach.SoNguoiO;
                        ctDB.DonGiaThoaThuan =
                            phongTrongDanhSach.DonGiaThoaThuan;
                    }
                }

                // 7. Thêm những phòng mới
                foreach (var phongMoi in danhSachPhongDaChon
                    .Where(x => x.MaChiTietDatPhong == 0))
                {
                    var chiTietMoi = new ChiTietDatPhong
                    {
                        MaDatPhong = maDatPhong,
                        MaPhong = phongMoi.MaPhong,
                        SoNguoiO = phongMoi.SoNguoiO,
                        DonGiaThoaThuan = phongMoi.DonGiaThoaThuan
                    };

                    db.ChiTietDatPhongs.Add(chiTietMoi);
                }

                // 8. Lưu thay đổi
                db.SaveChanges();
            }
            MessageBox.Show("Cập nhật đơn đặt phòng thành công!");
            // 9. Tải lại dữ liệu mới nhất
            danhSachPhongDaChon.Clear();
            LoadThongTinDatPhong();
            HienThiDanhSachPhong();
            LoadPhong();
        }

        private void cboPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhong.SelectedIndex < 0 || cboPhong.SelectedValue == null)
                return;

            // Chuyển sang chế độ thêm phòng mới
            maPhongDangChon = null;

            string maPhong = cboPhong.SelectedValue.ToString();

            using (var db = new ResortManagementDBEntities())
            {
                var donGia = (from p in db.Phongs
                              where p.MaPhong == maPhong
                              select p.LoaiPhong.GiaCoBan)
                             .FirstOrDefault();
                txtDonGiaThoaThuan.Text = donGia.ToString("N0");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show(
                  "Làm mới sẽ hủy các thay đổi chưa lưu. Bạn có chắc chắn muốn tiếp tục?",
                  "Xác nhận làm mới",
                  MessageBoxButtons.YesNo,
                  MessageBoxIcon.Question );
            if (ketQua != DialogResult.Yes)
                return;
            // Xóa trạng thái phòng đang chọn
            maPhongDangChon = null;
            // Xóa dữ liệu nhập phòng
            txtSoNguoiO.Clear();
            txtDonGiaThoaThuan.Clear();
            // Tải lại thông tin từ database
            LoadThongTinDatPhong();
            // Hiển thị lại danh sách phòng
            HienThiDanhSachPhong();
            // Cập nhật tổng tiền
            CapNhatTongTien();
            // Tải lại danh sách phòng có thể thêm
            LoadPhong();
            MessageBox.Show("Đã làm mới dữ liệu!");
        }
    }
}
