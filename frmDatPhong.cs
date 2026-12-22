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
        public partial class frmDatPhong : Form
    {
        private int maNhanVien;
        private int _maVaiTro;
        public frmDatPhong(int maNV, int maVaiTro)
        {
            InitializeComponent();
            maNhanVien = maNV;
            _maVaiTro = maVaiTro;
        }

        private int? maKhachHang = null;
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem =
                KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "BOOKING");

            bool coQuyenQuanLy =
                KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "BOOKING");

            // Tab lập đơn đặt phòng
            txtHoTenKH.Enabled = coQuyenQuanLy;
            txtSoDienThoai.Enabled = coQuyenQuanLy;

            dtpNgayNhanDuKien.Enabled = coQuyenQuanLy;
            dtpNgayTraDuKien.Enabled = coQuyenQuanLy;

            cboPhong.Enabled = coQuyenQuanLy;
            txtSoNguoiO.Enabled = coQuyenQuanLy;
            txtDonGiaThoaThuan.Enabled = coQuyenQuanLy;

            btnThemPhong.Enabled = coQuyenQuanLy;
            btnXoaPhong.Enabled = coQuyenQuanLy;
            btnXacNhanDatPhong.Enabled = coQuyenQuanLy;

            // Tra cứu khách hàng
            btnTimKiemKH.Enabled = coQuyenXem;
            btnLamMoiKH.Enabled = coQuyenXem;

            // Tab danh sách đặt phòng
            cboTenCot.Enabled = coQuyenXem;
            cboToanTu.Enabled = coQuyenXem;
            txtGiaTri.Enabled = coQuyenXem;

            dtpTuNgay.Enabled = coQuyenXem;
            dtpDenNgay.Enabled = coQuyenXem;
            dtpGiaTri.Enabled = coQuyenXem;
            cboGiaTriTrangThai.Enabled = coQuyenXem;

            rdbAnd.Enabled = coQuyenXem;
            rdbOr.Enabled = coQuyenXem;

            lstDieuKien.Enabled = coQuyenXem;
            btnThemDieuKien.Enabled = coQuyenXem;
            btnXoaDieuKien.Enabled = coQuyenXem;

            btnTimKiem.Enabled = coQuyenXem;
            btnLamMoi.Enabled = coQuyenXem;

            // Chỉnh sửa và hủy đơn
            btnChinhSua.Enabled = coQuyenQuanLy;
            btnHuyDatPhong.Enabled = coQuyenQuanLy;

            // Xuất phiếu đặt phòng
            btnXuatPhieuDatPhong.Enabled = coQuyenXem;
        }
        private void frmDatPhong_Load(object sender, EventArgs e)
        {
            LoadDanhSachPhong();
            LoadDanhSachDatPhong();
            LoadTenCotTimKiem();
            LoadTrangThaiDatPhong();
            ApDungPhanQuyen();
        }

        private void btnTimKiemKH_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoTenKH.Text.Trim();
            string soDienThoai = txtSoDienThoai.Text.Trim();
            if (hoTen == "" || soDienThoai == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ họ tên và số điện thoại!");
                return;
            }
            int? maKH = null;
            string gioiTinh = "";
            using (var db = new ResortManagementDBEntities())
            {
                var kh = (from x in db.KhachHangs
                          where x.HoTen == hoTen
                             && x.SoDienThoai == soDienThoai
                          select x).FirstOrDefault();
                if (kh != null)
                {
                    maKH = kh.MaKhachHang;
                    gioiTinh = kh.GioiTinh;
                }
            }
            if (maKH != null)
            {
                maKhachHang = maKH;
                txtGioiTinh.Text = gioiTinh;
                MessageBox.Show("Tìm thấy khách hàng!");
            }
            else
            {
                maKhachHang = null;
                txtGioiTinh.Clear();
                DialogResult ketQua = MessageBox.Show(
                    "Không tìm thấy khách hàng. Bạn có muốn thêm khách hàng mới không?",
                    "Thông báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (ketQua == DialogResult.Yes)
                {
                    frmKhachHang frm = new frmKhachHang(_maVaiTro);
                    frm.ShowDialog();
                    // Tìm lại khách hàng sau khi đóng Form thêm khách hàng
                    using (var db = new ResortManagementDBEntities())
                    {
                        var kh = (from x in db.KhachHangs
                                  where x.HoTen == hoTen
                                     && x.SoDienThoai == soDienThoai
                                  select x).FirstOrDefault();
                        if (kh != null)
                        {
                            maKhachHang = kh.MaKhachHang;
                            txtGioiTinh.Text = kh.GioiTinh;
                            MessageBox.Show("Đã xác định khách hàng!");
                        }
                        else
                        {
                            MessageBox.Show(
                                "Chưa có thông tin khách hàng phù hợp. Vui lòng kiểm tra lại!"
                            );
                        }
                    }
                }
            }

        }
        private void btnLamMoiKH_Click(object sender, EventArgs e)
        {
            txtHoTenKH.Clear();
            txtSoDienThoai.Clear();
            txtGioiTinh.Clear();
            maKhachHang = null;
            txtHoTenKH.Focus();
        }
        private bool KiemTraNgayDatPhong()
        {
            DateTime ngayNhan = dtpNgayNhanDuKien.Value.Date;
            DateTime ngayTra = dtpNgayTraDuKien.Value.Date;

            if (ngayNhan < DateTime.Today)
            {
                MessageBox.Show("Ngày nhận phòng không được nhỏ hơn ngày hiện tại!");
                return false;
            }

            if (ngayTra <= ngayNhan)
            {
                MessageBox.Show("Ngày trả phòng phải lớn hơn ngày nhận phòng!");
                return false;
            }

            return true;
        }
        private void LoadDanhSachPhong()
        {
            DateTime ngayNhan = dtpNgayNhanDuKien.Value.Date;
            DateTime ngayTra = dtpNgayTraDuKien.Value.Date;

            using (var db = new ResortManagementDBEntities())
            {
                var danhSachPhong = (from p in db.Phongs
                                     where p.TrangThai == "Trống"
                                     && !(from ct in db.ChiTietDatPhongs
                                          join dp in db.DatPhongs
                                          on ct.MaDatPhong equals dp.MaDatPhong
                                          where ct.MaPhong == p.MaPhong
                                          && dp.TrangThai != "Đã hủy"
                                          && ngayNhan < dp.NgayTraDuKien
                                          && ngayTra > dp.NgayNhanDuKien
                                          select ct.MaPhong).Any()
                                     select new
                                     {
                                         p.MaPhong,
                                         p.TenPhong
                                     }).ToList();

                cboPhong.DataSource = danhSachPhong;
                cboPhong.DisplayMember = "TenPhong";
                cboPhong.ValueMember = "MaPhong";
                cboPhong.SelectedIndex = -1;
            }
        }
        private void cboPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhong.SelectedIndex == -1 || cboPhong.SelectedValue == null)
            {
                txtDonGiaThoaThuan.Clear();
                return;
            }

            string maPhong = cboPhong.SelectedValue.ToString();

            using (var db = new ResortManagementDBEntities())
            {
                var phong = (from p in db.Phongs
                             where p.MaPhong == maPhong
                             select p).FirstOrDefault();

                if (phong != null)
                {
                    txtDonGiaThoaThuan.Text =
                        phong.LoaiPhong.GiaCoBan.ToString("N0");
                }
            }
        }
        private List<ChiTietDatPhong> danhSachPhongDaChon = new List<ChiTietDatPhong>();
        private bool KiemTraPhongKhaDung(string maPhong)
        {
            DateTime ngayNhan = dtpNgayNhanDuKien.Value.Date;
            DateTime ngayTra = dtpNgayTraDuKien.Value.Date;

            using (var db = new ResortManagementDBEntities())
            {
                var phongBiTrung = (from ct in db.ChiTietDatPhongs
                                    join dp in db.DatPhongs
                                    on ct.MaDatPhong equals dp.MaDatPhong
                                    where ct.MaPhong == maPhong
                                       && dp.TrangThai != "Đã hủy"
                                       && ngayNhan < dp.NgayTraDuKien
                                       && ngayTra > dp.NgayNhanDuKien
                                    select ct).Any();

                return !phongBiTrung;
            }
        }
        private void btnThemPhong_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "BOOKING"))
            {
                MessageBox.Show(
                    "Bạn không có quyền thêm phòng vào đơn đặt phòng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            // 1. Kiểm tra phòng đã được chọn
            if (cboPhong.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn phòng!");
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
            // 3. Lấy mã phòng
            string maPhong = cboPhong.SelectedValue.ToString();
            using (var db = new ResortManagementDBEntities())
            {
                // 4. Lấy thông tin phòng và loại phòng
                var phong = (from p in db.Phongs
                             where p.MaPhong == maPhong
                             select p).FirstOrDefault();

                if (phong == null)
                {
                    MessageBox.Show("Không tìm thấy phòng!");
                    return;
                }
                // 5. Kiểm tra sức chứa
                int sucChua = phong.LoaiPhong.SucChua;
                if (soNguoiO > sucChua)
                {
                    MessageBox.Show("Số người ở vượt quá sức chứa của phòng!");
                    return;
                }
                // 6. Kiểm tra phòng đã được thêm chưa
                if (danhSachPhongDaChon.Any(x => x.MaPhong == maPhong))
                {
                    MessageBox.Show("Phòng này đã có trong danh sách!");
                    return;
                }
                // 7. Kiểm tra đơn giá
                decimal donGia;
                if (!decimal.TryParse(txtDonGiaThoaThuan.Text.Trim(), out donGia)
                    || donGia <= 0)
                {
                    MessageBox.Show("Đơn giá thỏa thuận không hợp lệ!");
                    return;
                }
                // 8. Tạo chi tiết đặt phòng tạm thời
                var chiTiet = new ChiTietDatPhong
                {
                    MaPhong = maPhong,
                    SoNguoiO = soNguoiO,
                    DonGiaThoaThuan = donGia
                };
                danhSachPhongDaChon.Add(chiTiet);
                HienThiDanhSachPhong();
                CapNhatTongTien();
                if (!KiemTraNgayDatPhong())
                {
                    return;
                }
                if (!KiemTraPhongKhaDung(maPhong))
                {
                    MessageBox.Show(
                        "Phòng này đã được đặt trong khoảng thời gian bạn chọn!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }
            }
        }
        private void HienThiDanhSachPhong()
        {
            using (var db = new ResortManagementDBEntities())
            {
                var danhSach = (from ct in danhSachPhongDaChon
                                join p in db.Phongs
                                on ct.MaPhong equals p.MaPhong
                                select new
                                {
                                    ct.MaPhong,
                                    p.TenPhong,
                                    ct.SoNguoiO,
                                    ct.DonGiaThoaThuan
                                }).ToList();
                dgvPhongDaChon.DataSource = danhSach;
                dgvPhongDaChon.Columns["MaPhong"].HeaderText = "Mã phòng";
                dgvPhongDaChon.Columns["TenPhong"].HeaderText = "Tên phòng";
                dgvPhongDaChon.Columns["SoNguoiO"].HeaderText = "Số người ở";
                dgvPhongDaChon.Columns["DonGiaThoaThuan"].HeaderText = "Đơn giá thỏa thuận (VNĐ)";
            }
        }
        private void CapNhatTongTien()
        {
            int soDem = (dtpNgayTraDuKien.Value.Date
                         - dtpNgayNhanDuKien.Value.Date).Days;

            int soLuongPhong = danhSachPhongDaChon.Count;

            decimal tongTien = danhSachPhongDaChon.Sum(
                x => x.DonGiaThoaThuan * soDem
            );

            txtSoLuongPhong.Text = soLuongPhong.ToString();
            txtTongTienDuKien.Text = tongTien.ToString("N0");
        }

        private void btnXoaPhong_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "BOOKING"))
            {
                MessageBox.Show(
                    "Bạn không có quyền xóa phòng khỏi đơn đặt phòng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            // Kiểm tra đã chọn phòng trong DataGridView chưa
            if (dgvPhongDaChon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa!");
                return;
            }
            // Lấy mã phòng của dòng đang chọn
            string maPhong = dgvPhongDaChon.CurrentRow
                             .Cells["MaPhong"].Value.ToString();

            // Xóa phòng khỏi danh sách tạm
            var phongCanXoa = danhSachPhongDaChon
                              .FirstOrDefault(x => x.MaPhong == maPhong);
            if (phongCanXoa != null)
            {
                danhSachPhongDaChon.Remove(phongCanXoa);
                // Cập nhật lại DataGridView
                HienThiDanhSachPhong();
                // Cập nhật số lượng phòng và tổng tiền
                CapNhatTongTien();
                MessageBox.Show("Đã xóa phòng khỏi danh sách!");
            }
        }
        private void dtpNgayNhanDuKien_ValueChanged(object sender, EventArgs e)
        {
            CapNhatTongTien();
            LoadDanhSachPhong();
        }
        private void dtpNgayTraDuKien_ValueChanged(object sender, EventArgs e)
        {
            CapNhatTongTien();
            LoadDanhSachPhong();
        }
        private bool KiemTraDanhSachPhongDaChon()
        {
            foreach (var phong in danhSachPhongDaChon)
            {
                if (!KiemTraPhongKhaDung(phong.MaPhong))
                {
                    MessageBox.Show(
                        "Phòng có mã " + phong.MaPhong
                        + " không còn khả dụng trong khoảng thời gian đã chọn!"
                    );

                    return false;
                }
            }

            return true;
        }
        private bool KiemTraThongTinDatPhong()
        {
            // Kiểm tra khách hàng
            if (maKhachHang == null)
            {
                MessageBox.Show("Vui lòng tìm kiếm và xác định khách hàng!");
                return false;
            }

            // Kiểm tra ngày nhận và ngày trả
            if (!KiemTraNgayDatPhong())
            {
                return false;
            }

            // Kiểm tra danh sách phòng
            if (danhSachPhongDaChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một phòng!");
                return false;
            }

            // Kiểm tra lại khả dụng của các phòng
            if (!KiemTraDanhSachPhongDaChon())
            {
                return false;
            }

            return true;
        }

        private void btnXacNhanDatPhong_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "BOOKING"))
            {
                MessageBox.Show(
                    "Bạn không có quyền xác nhận đặt phòng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            if (!KiemTraThongTinDatPhong())
            {
                return;
            }

            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn xác nhận đơn đặt phòng này không?",
                "Xác nhận đặt phòng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (ketQua != DialogResult.Yes)
            {
                return;
            }
            using (var db = new ResortManagementDBEntities())
            {
                db.Database.Connection.Open();

                using (var transaction = db.Database.Connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Tạo đơn đặt phòng
                        var datPhong = new DatPhong
                        {
                            MaKhachHang = maKhachHang.Value,
                            MaNhanVien = maNhanVien,
                            NgayDat = DateTime.Now,
                            NgayNhanDuKien = dtpNgayNhanDuKien.Value.Date,
                            NgayTraDuKien = dtpNgayTraDuKien.Value.Date,
                            TrangThai = "Đã xác nhận"
                        };

                        db.DatPhongs.Add(datPhong);

                        // 2. Lưu đơn để SQL Server sinh MaDatPhong
                        db.SaveChanges();

                        // 3. Tạo chi tiết đặt phòng
                        foreach (var phong in danhSachPhongDaChon)
                        {
                            var chiTiet = new ChiTietDatPhong
                            {
                                MaDatPhong = datPhong.MaDatPhong,
                                MaPhong = phong.MaPhong,
                                SoNguoiO = phong.SoNguoiO,
                                DonGiaThoaThuan = phong.DonGiaThoaThuan
                            };

                            db.ChiTietDatPhongs.Add(chiTiet);
                        }
                        db.SaveChanges();
                        transaction.Commit();
                        MessageBox.Show(
                            "Đặt phòng thành công!\nMã đặt phòng: "
                            + datPhong.MaDatPhong,
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                        
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            // Xóa thông tin khách hàng
            txtHoTenKH.Clear();
            txtSoDienThoai.Clear();
            txtGioiTinh.Clear();
            maKhachHang = null;
            // Đặt lại ngày nhận và ngày trả
            dtpNgayNhanDuKien.Value = DateTime.Today;
            dtpNgayTraDuKien.Value = DateTime.Today.AddDays(1);
            // Làm mới thông tin phòng
            cboPhong.SelectedIndex = -1;
            txtSoNguoiO.Clear();
            txtDonGiaThoaThuan.Clear();
            // Xóa danh sách phòng đã chọn
            danhSachPhongDaChon.Clear();
            HienThiDanhSachPhong();
            // Đặt lại thông tin tổng hợp
            txtSoLuongPhong.Text = "0";
            txtTongTienDuKien.Text = "0";
            // Tải lại danh sách phòng khả dụng
            LoadDanhSachPhong();
        }
        private void LoadDanhSachDatPhong()
        {
            using (var db = new ResortManagementDBEntities())
            {
                var danhSach = (from dp in db.DatPhongs
                                select new
                                {
                                    dp.MaDatPhong,
                                    KhachHang = dp.KhachHang.HoTen,
                                    NhanVien = dp.NhanVien.HoTen,
                                    dp.NgayDat,
                                    dp.NgayNhanDuKien,
                                    dp.NgayTraDuKien,
                                    dp.TrangThai
                                }).ToList();
                dgvDanhSachDatPhong.DataSource = danhSach;
                dgvDanhSachDatPhong.Columns["MaDatPhong"].HeaderText = "Mã đặt phòng";
                dgvDanhSachDatPhong.Columns["KhachHang"].HeaderText = "Khách hàng";
                dgvDanhSachDatPhong.Columns["NhanVien"].HeaderText = "Nhân viên";
                dgvDanhSachDatPhong.Columns["NgayDat"].HeaderText = "Ngày đặt";
                dgvDanhSachDatPhong.Columns["NgayNhanDuKien"].HeaderText = "Ngày nhận";
                dgvDanhSachDatPhong.Columns["NgayTraDuKien"].HeaderText = "Ngày trả";
                dgvDanhSachDatPhong.Columns["TrangThai"].HeaderText = "Trạng thái";
            }
        }
        private void LoadChiTietPhong(int maDatPhong)
        {
            using (var db = new ResortManagementDBEntities())
            {
                var danhSach = from ct in db.ChiTietDatPhongs
                               where ct.MaDatPhong == maDatPhong
                               select new
                               {
                                   ct.MaChiTietDatPhong,
                                   ct.MaPhong,
                                   ct.Phong.TenPhong,
                                   ct.SoNguoiO,
                                   ct.DonGiaThoaThuan
                               };

                dgvChiTietPhong.DataSource = danhSach.ToList();
            }
            dgvChiTietPhong.Columns["MaChiTietDatPhong"].HeaderText = "Mã chi tiết";
            dgvChiTietPhong.Columns["MaPhong"].HeaderText = "Mã phòng";
            dgvChiTietPhong.Columns["TenPhong"].HeaderText = "Tên phòng";
            dgvChiTietPhong.Columns["SoNguoiO"].HeaderText = "Số người ở";
            dgvChiTietPhong.Columns["DonGiaThoaThuan"].HeaderText = "Đơn giá thỏa thuận";
            dgvChiTietPhong.Columns["DonGiaThoaThuan"].DefaultCellStyle.Format = "N0";

        }
        private void dgvDanhSachDatPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            int maDatPhong = Convert.ToInt32(
                dgvDanhSachDatPhong.Rows[e.RowIndex]
                .Cells["MaDatPhong"].Value
            );
            LoadChiTietPhong(maDatPhong);
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            danhSachDieuKien.Clear();
            lstDieuKien.Items.Clear();
            cboTenCot.SelectedIndex = -1;
            cboToanTu.DataSource = null;
            cboToanTu.SelectedIndex = -1;
            txtGiaTri.Clear();
            dtpGiaTri.Value = DateTime.Today;
            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today;
            cboGiaTriTrangThai.SelectedIndex = -1;
            rdbAnd.Checked = true;
            rdbOr.Checked = false;
            HienThiControlTimKiem();
            dgvChiTietPhong.DataSource = null;
            LoadDanhSachDatPhong();
        }
        private void LoadTenCotTimKiem()
        {
            var danhSachCot = new List<string>
        {
            "Mã đặt phòng",
            "Khách hàng",
            "Nhân viên",
            "Ngày đặt",
            "Ngày nhận phòng",
            "Ngày trả phòng",
            "Trạng thái"
        };
            cboTenCot.DataSource = danhSachCot;
            cboTenCot.SelectedIndex = -1;
        }
        private void LoadTrangThaiDatPhong()
        {
            var danhSachTrangThai = new List<string>
            {
                "Đã xác nhận",
                "Đã check-in một phần",
                "Đã check-in",
                "Đã hủy"
            };
            cboGiaTriTrangThai.DataSource = danhSachTrangThai;
            cboGiaTriTrangThai.SelectedIndex = -1;
        }
        private void cboTenCot_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTenCot.SelectedIndex < 0)
                return;
            string tenCot = cboTenCot.SelectedItem.ToString();
            List<string> danhSachToanTu = new List<string>();
            switch (tenCot)
            {
                case "Mã đặt phòng":
                    danhSachToanTu = new List<string>
            {
                "=", ">", ">=", "<", "<=", "<>"
            };
                    break;

                case "Khách hàng":
                case "Nhân viên":
                    danhSachToanTu = new List<string>
            {
                "=", "LIKE", "<>"
            };
                    break;
                case "Ngày đặt":
                case "Ngày nhận phòng":
                case "Ngày trả phòng":
                    danhSachToanTu = new List<string>
            {
                "=", ">", ">=", "<", "<=", "<>", "BETWEEN"
            };
                    break;

                case "Trạng thái":
                    danhSachToanTu = new List<string>
            {
                "="
            };
                    break;
            }
            cboToanTu.DataSource = null;
            cboToanTu.DataSource = danhSachToanTu;
            cboToanTu.SelectedIndex = -1;
            HienThiControlTimKiem();
        }
        private void HienThiControlTimKiem()
        {
            // Ẩn tất cả ô nhập liệu trước
            txtGiaTri.Visible = false;
            dtpGiaTri.Visible = false;
            dtpTuNgay.Visible = false;
            dtpDenNgay.Visible = false;
            cboGiaTriTrangThai.Visible = false;

            if (cboTenCot.SelectedIndex < 0)
                return;

            string tenCot = cboTenCot.SelectedItem.ToString();

            // Trường văn bản hoặc số nguyên
            if (tenCot == "Mã đặt phòng" ||
                tenCot == "Khách hàng" ||
                tenCot == "Nhân viên")
            {
                txtGiaTri.Visible = true;
            }
            // Trường ngày tháng
            else if (tenCot == "Ngày đặt" ||
                     tenCot == "Ngày nhận phòng" ||
                     tenCot == "Ngày trả phòng")
            {
                if (cboToanTu.SelectedItem == null)
                    return;

                string toanTu = cboToanTu.SelectedItem.ToString();

                if (toanTu == "BETWEEN")
                {
                    dtpTuNgay.Visible = true;
                    dtpDenNgay.Visible = true;
                }
                else
                {
                    dtpGiaTri.Visible = true;
                }
            }
            // Trường trạng thái
            else if (tenCot == "Trạng thái")
            {
                cboGiaTriTrangThai.Visible = true;
            }
        }

        private void cboToanTu_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiControlTimKiem();
        }
        private bool KiemTraDieuKienTimKiem()
        {
            if (cboTenCot.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn trường tìm kiếm!");
                return false;
            }

            if (cboToanTu.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn toán tử!");
                return false;
            }

            string tenCot = cboTenCot.SelectedItem.ToString();
            string toanTu = cboToanTu.SelectedItem.ToString();

            if (tenCot == "Mã đặt phòng")
            {
                if (!int.TryParse(txtGiaTri.Text.Trim(), out int maDatPhong)
                    || maDatPhong <= 0)
                {
                    MessageBox.Show("Mã đặt phòng phải là số nguyên dương!");
                    txtGiaTri.Focus();
                    return false;
                }
            }
            else if (tenCot == "Khách hàng" || tenCot == "Nhân viên")
            {
                if (string.IsNullOrWhiteSpace(txtGiaTri.Text))
                {
                    MessageBox.Show("Vui lòng nhập giá trị tìm kiếm!");
                    txtGiaTri.Focus();
                    return false;
                }
            }
            else if (tenCot == "Ngày đặt" ||
                     tenCot == "Ngày nhận phòng" ||
                     tenCot == "Ngày trả phòng")
            {
                if (toanTu == "BETWEEN" && dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
                {
                    MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!");
                    return false;
                }
            }
            else if (tenCot == "Trạng thái")
            {
                if (cboGiaTriTrangThai.SelectedIndex < 0)
                {
                    MessageBox.Show("Vui lòng chọn trạng thái!");
                    return false;
                }
            }
            return true;
        }
        private void btnThemDieuKien_Click(object sender, EventArgs e)
        {
            if (!KiemTraDieuKienTimKiem())
                return;
            DieuKienTimKiem dieuKien = new DieuKienTimKiem();
            dieuKien.TenCot = cboTenCot.SelectedItem.ToString();
            dieuKien.ToanTu = cboToanTu.SelectedItem.ToString();
            // Điều kiện đầu tiên không cần phép kết hợp
            if (danhSachDieuKien.Count > 0)
            {
                if (!rdbAnd.Checked && !rdbOr.Checked)
                {
                    MessageBox.Show("Vui lòng chọn AND hoặc OR!");
                    return;
                }

                dieuKien.PhepKetHop = rdbAnd.Checked ? "AND" : "OR";
            }
            if (dieuKien.TenCot == "Mã đặt phòng" ||
                dieuKien.TenCot == "Khách hàng" ||
                dieuKien.TenCot == "Nhân viên")
            {
                dieuKien.GiaTri = txtGiaTri.Text.Trim();
            }
            else if (dieuKien.TenCot == "Trạng thái")
            {
                dieuKien.GiaTri =
                    cboGiaTriTrangThai.SelectedItem.ToString();
            }
            else if (dieuKien.ToanTu == "BETWEEN")
            {
                dieuKien.TuNgay = dtpTuNgay.Value.Date;
                dieuKien.DenNgay = dtpDenNgay.Value.Date;
            }
            else
            {
                dieuKien.GiaTri =
                    dtpGiaTri.Value.ToString("dd/MM/yyyy");
            }
            danhSachDieuKien.Add(dieuKien);
            lstDieuKien.Items.Add(dieuKien);
        }
        private List<DieuKienTimKiem> danhSachDieuKien = new List<DieuKienTimKiem>();


        private void btnXoaDieuKien_Click(object sender, EventArgs e)
        {
            if (lstDieuKien.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn điều kiện cần xóa!");
                return;
            }
            int viTri = lstDieuKien.SelectedIndex;
            danhSachDieuKien.RemoveAt(viTri);
            lstDieuKien.Items.RemoveAt(viTri);
            // Nếu xóa điều kiện đầu tiên thì điều kiện mới đứng đầu
            // không cần phép kết hợp
            if (danhSachDieuKien.Count > 0)
            {
                danhSachDieuKien[0].PhepKetHop = null;
                lstDieuKien.Items[0] = danhSachDieuKien[0];
            }
        }
        private bool KiemTraDieuKien(DatPhong dp, DieuKienTimKiem dk)
        {
            switch (dk.TenCot)
            {
                case "Mã đặt phòng":
                    {
                        int ma = int.Parse(dk.GiaTri);

                        switch (dk.ToanTu)
                        {
                            case "=": return dp.MaDatPhong == ma;
                            case ">": return dp.MaDatPhong > ma;
                            case ">=": return dp.MaDatPhong >= ma;
                            case "<": return dp.MaDatPhong < ma;
                            case "<=": return dp.MaDatPhong <= ma;
                            case "<>": return dp.MaDatPhong != ma;
                        }
                        break;
                    }

                case "Khách hàng":
                    {
                        string ten = dp.KhachHang.HoTen ?? "";

                        switch (dk.ToanTu)
                        {
                            case "=":
                                return ten.Equals(dk.GiaTri,
                                    StringComparison.OrdinalIgnoreCase);

                            case "LIKE":
                                return ten.IndexOf(dk.GiaTri,
                                    StringComparison.OrdinalIgnoreCase) >= 0;

                            case "<>":
                                return !ten.Equals(dk.GiaTri,
                                    StringComparison.OrdinalIgnoreCase);
                        }
                        break;
                    }

                case "Nhân viên":
                    {
                        string ten = dp.NhanVien.HoTen ?? "";

                        switch (dk.ToanTu)
                        {
                            case "=":
                                return ten.Equals(dk.GiaTri,
                                    StringComparison.OrdinalIgnoreCase);

                            case "LIKE":
                                return ten.IndexOf(dk.GiaTri,
                                    StringComparison.OrdinalIgnoreCase) >= 0;

                            case "<>":
                                return !ten.Equals(dk.GiaTri,
                                    StringComparison.OrdinalIgnoreCase);
                        }
                        break;
                    }

                case "Trạng thái":
                    return dp.TrangThai == dk.GiaTri;

                case "Ngày đặt":
                case "Ngày nhận phòng":
                case "Ngày trả phòng":
                    {
                        DateTime ngay;

                        if (dk.TenCot == "Ngày đặt")
                            ngay = dp.NgayDat.Date;
                        else if (dk.TenCot == "Ngày nhận phòng")
                            ngay = dp.NgayNhanDuKien.Date;
                        else
                            ngay = dp.NgayTraDuKien.Date;

                        if (dk.ToanTu == "BETWEEN")
                        {
                            return ngay >= dk.TuNgay.Value.Date
                                && ngay <= dk.DenNgay.Value.Date;
                        }

                        DateTime giaTriNgay = DateTime.ParseExact(
                            dk.GiaTri,
                            "dd/MM/yyyy",
                            System.Globalization.CultureInfo.InvariantCulture);

                        switch (dk.ToanTu)
                        {
                            case "=": return ngay == giaTriNgay;
                            case ">": return ngay > giaTriNgay;
                            case ">=": return ngay >= giaTriNgay;
                            case "<": return ngay < giaTriNgay;
                            case "<=": return ngay <= giaTriNgay;
                            case "<>": return ngay != giaTriNgay;
                        }
                        break;
                    }
            }

            return false;
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {

            if (danhSachDieuKien.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một điều kiện!");
                return;
            }

            using (var db = new ResortManagementDBEntities())
            {
                var danhSach = db.DatPhongs.ToList();

                var ketQua = from dp in danhSach
                             where KiemTraTatCaDieuKien(dp)
                             select new
                             {
                                 dp.MaDatPhong,
                                 KhachHang = dp.KhachHang.HoTen,
                                 NhanVien = dp.NhanVien.HoTen,
                                 dp.NgayDat,
                                 dp.NgayNhanDuKien,
                                 dp.NgayTraDuKien,
                                 dp.TrangThai
                             };

                dgvDanhSachDatPhong.DataSource = ketQua.ToList();
                dgvChiTietPhong.DataSource = null;
            }

            if (dgvDanhSachDatPhong.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy đơn đặt phòng phù hợp!");
            }
        }
        private int? LayMaDatPhongDangChon()
        {
            if (dgvDanhSachDatPhong.CurrentRow == null)
                return null;

            return Convert.ToInt32(
                dgvDanhSachDatPhong.CurrentRow.Cells["MaDatPhong"].Value
            );
        }

        private bool KiemTraTatCaDieuKien(DatPhong dp)
        {
            List<List<DieuKienTimKiem>> cacNhom =
                new List<List<DieuKienTimKiem>>();

            List<DieuKienTimKiem> nhomHienTai =
                new List<DieuKienTimKiem>();

            for (int i = 0; i < danhSachDieuKien.Count; i++)
            {
                DieuKienTimKiem dk = danhSachDieuKien[i];

                if (i > 0 && dk.PhepKetHop == "OR")
                {
                    cacNhom.Add(nhomHienTai);
                    nhomHienTai = new List<DieuKienTimKiem>();
                }

                nhomHienTai.Add(dk);
            }

            if (nhomHienTai.Count > 0)
                cacNhom.Add(nhomHienTai);

            return cacNhom.Any(nhom =>
                KiemTraNhomDieuKien(dp, nhom));
        }
        private bool KiemTraNhomDieuKien(DatPhong dp,List<DieuKienTimKiem> nhom)
        {
            return nhom.All(dk => KiemTraDieuKien(dp, dk));
        }
        public class DieuKienTimKiem
        {
            public string TenCot { get; set; }
            public string ToanTu { get; set; }
            public string GiaTri { get; set; }
            public DateTime? TuNgay { get; set; }
            public DateTime? DenNgay { get; set; }
            public string PhepKetHop { get; set; }
            public override string ToString()
            {
                string ketQua = TenCot + " " + ToanTu + " ";

                if (ToanTu == "BETWEEN")
                {
                    ketQua += TuNgay.Value.ToString("dd/MM/yyyy")
                        + " - "
                        + DenNgay.Value.ToString("dd/MM/yyyy");
                }
                else
                {
                    ketQua += GiaTri;
                }

                if (!string.IsNullOrEmpty(PhepKetHop))
                    ketQua = PhepKetHop + " " + ketQua;

                return ketQua;
            }
        }

        private void btnHuyDatPhong_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "BOOKING"))
            {
                MessageBox.Show(
                    "Bạn không có quyền hủy đơn đặt phòng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            int? maDatPhong = LayMaDatPhongDangChon();
            if (maDatPhong == null)
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần hủy!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn hủy đơn đặt phòng này không?",
                "Xác nhận hủy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (xacNhan != DialogResult.Yes)
                return;
            using (var db = new ResortManagementDBEntities())
            {
                var datPhong = db.DatPhongs
                    .FirstOrDefault(dp => dp.MaDatPhong == maDatPhong.Value);
                if (datPhong == null)
                {
                    MessageBox.Show("Không tìm thấy đơn đặt phòng!");
                    return;
                }

                if (datPhong.TrangThai == "Đã hủy")
                {
                    MessageBox.Show("Đơn đặt phòng này đã được hủy trước đó!");
                    return;
                }
                if (datPhong.TrangThai == "Đã check-in" ||
                    datPhong.TrangThai == "Đã check-in một phần")
                {
                    MessageBox.Show(
                        "Đơn đặt phòng đã có khách check-in, không thể hủy trực tiếp!");
                    return;
                }
                datPhong.TrangThai = "Đã hủy";
                db.SaveChanges();
            }
            MessageBox.Show("Hủy đơn đặt phòng thành công!");
            LoadDanhSachDatPhong();
            dgvChiTietPhong.DataSource = null;
        }

        private void btnChinhSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "BOOKING"))
            {
                MessageBox.Show(
                    "Bạn không có quyền chỉnh sửa đơn đặt phòng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            int? maDatPhong = LayMaDatPhongDangChon();

            if (maDatPhong == null)
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần chỉnh sửa!");
                return;
            }

            using (frmChiTietDatPhong frm = new frmChiTietDatPhong(maDatPhong.Value))
            {
                frm.ShowDialog();
            }

            LoadDanhSachDatPhong();
            dgvChiTietPhong.DataSource = null;
        }

        private void btnXuatPhieuDatPhong_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "BOOKING"))
            {
                MessageBox.Show(
                    "Bạn không có quyền xuất phiếu đặt phòng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            if (dgvDanhSachDatPhong.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn đơn đặt phòng cần xuất phiếu!");
                return;
            }

            int maDP = Convert.ToInt32(
                dgvDanhSachDatPhong.CurrentRow.Cells["MaDatPhong"].Value
            );

            frmXuatPhieuDatPhong frm = new frmXuatPhieuDatPhong(maDP);
            frm.ShowDialog();
        }
    }
}
