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
    public partial class frmSuDungDichVu : Form
    {
        private int _maVaiTro;
        public frmSuDungDichVu(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem =
                KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "SERVICE_USAGE");

            bool coQuyenQuanLy =
                KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "SERVICE_USAGE");

            // ===== 1. Nhóm tìm kiếm, lọc dữ liệu =====
            txtLocKhachHang.Enabled = coQuyenXem;
            cboLocDichVu.Enabled = coQuyenXem;
            dtpTuNgay.Enabled = coQuyenXem;
            dtpDenNgay.Enabled = coQuyenXem;

            btnTimKiem.Enabled = coQuyenXem;
            btnLamMoi.Enabled = coQuyenXem;

            // ===== 2. Nhóm thông tin sử dụng dịch vụ =====
            cboLuuTru.Enabled = coQuyenQuanLy;
            cboLoaiDichVu.Enabled = coQuyenQuanLy;
            cboDichVu.Enabled = coQuyenQuanLy;
            cboNhanVien.Enabled = coQuyenQuanLy;

            dtpNgaySuDung.Enabled = coQuyenQuanLy;
            nudSoLuong.Enabled = coQuyenQuanLy;

            // ===== 3. Nhóm thao tác dữ liệu =====
            btnThem.Enabled = coQuyenQuanLy;
            btnSua.Enabled = coQuyenQuanLy;
            btnXoa.Enabled = coQuyenQuanLy;

            // ===== 4. Danh sách sử dụng dịch vụ =====
            dgvSuDungDichVu.Enabled = coQuyenXem;
        }
        private void frmSuDungDichVu_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            CauHinhGiaoDien();
            LoadLuuTru();
            LoadLoaiDichVu();
            LoadDichVu();        // phải gọi sau LoadLoaiDichVu vì phụ thuộc loại đã chọn
            LoadNhanVien();
            LoadLocDichVu();
            LoadSuDungDichVu();

        }
        private void CauHinhGiaoDien()
        {
            // Ngày sử dụng: hiển thị cả ngày và giờ, mặc định là hiện tại
            dtpNgaySuDung.Format = DateTimePickerFormat.Custom;
            dtpNgaySuDung.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpNgaySuDung.Value = DateTime.Now;

            // Lọc thời gian: có ô tick, bỏ tick là không lọc
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.ShowCheckBox = true;
            dtpTuNgay.Checked = false;

            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.ShowCheckBox = true;
            dtpDenNgay.Checked = false;
        }
        private void LoadLuuTru()
        {
            using (var db = new ResortManagementDBEntities())
            {
                // Chỉ lấy các lượt lưu trú đang có khách
                var ds = db.LuuTrus
                    .Where(lt => lt.TrangThai == "Đang lưu trú")
                    .OrderBy(lt => lt.ChiTietDatPhong.MaPhong)
                    .Select(lt => new
                    {
                        lt.MaLuuTru,
                        ThongTin = lt.ChiTietDatPhong.MaPhong + " - "
                                 + lt.ChiTietDatPhong.DatPhong.KhachHang.HoTen
                    })
                    .ToList();

                cboLuuTru.DisplayMember = "ThongTin";
                cboLuuTru.ValueMember = "MaLuuTru";
                cboLuuTru.DataSource = ds;
            }
        }
        private void LoadLoaiDichVu()
        {
            using (var db = new ResortManagementDBEntities())
            {
                var ds = db.LoaiDichVus
                    .Where(l => l.TrangThai == "Đang kinh doanh")
                    .ToList();

                cboLoaiDichVu.DisplayMember = "TenLoaiDichVu";
                cboLoaiDichVu.ValueMember = "MaLoaiDichVu";
                cboLoaiDichVu.DataSource = ds;
            }
        }
        private void LoadDichVu()
        {
            // Lấy loại dịch vụ đang chọn
            LoaiDichVu loai = cboLoaiDichVu.SelectedItem as LoaiDichVu;

            if (loai == null)
            {
                cboDichVu.DataSource = null;
                return;
            }

            int maLoai = loai.MaLoaiDichVu;

            using (var db = new ResortManagementDBEntities())
            {
                // Chỉ lấy dịch vụ thuộc loại đó và đang kinh doanh
                var ds = db.DichVus
                    .Where(dv => dv.MaLoaiDichVu == maLoai
                              && dv.TrangThai == "Đang kinh doanh")
                    .ToList();

                cboDichVu.DisplayMember = "TenDichVu";
                cboDichVu.ValueMember = "MaDichVu";
                cboDichVu.DataSource = ds;
            }
        }
        private void LoadNhanVien()
        {
            using (var db = new ResortManagementDBEntities())
            {
                var ds = db.NhanViens
                    .Where(nv => nv.TrangThai == "Đang làm việc")
                    .ToList();

                cboNhanVien.DisplayMember = "HoTen";
                cboNhanVien.ValueMember = "MaNhanVien";
                cboNhanVien.DataSource = ds;
            }
        }
        private void LoadLocDichVu()
        {
            using (var db = new ResortManagementDBEntities())
            {
                // Lấy tất cả dịch vụ (kể cả đã ngừng, vì dữ liệu cũ vẫn có thể dùng)
                var ds = db.DichVus.ToList();

                ds.Insert(0, new DichVu
                {
                    MaDichVu = 0,
                    TenDichVu = "Tất cả dịch vụ"
                });

                cboLocDichVu.DisplayMember = "TenDichVu";
                cboLocDichVu.ValueMember = "MaDichVu";
                cboLocDichVu.DataSource = ds;
            }
        }
        private void LoadSuDungDichVu()
        {
            string tuKhoa = txtLocKhachHang.Text.Trim();

            int maDichVu = 0;
            if (cboLocDichVu.SelectedValue != null)
                maDichVu = Convert.ToInt32(cboLocDichVu.SelectedValue);

            bool locTuNgay = dtpTuNgay.Checked;
            bool locDenNgay = dtpDenNgay.Checked;

            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1);   // hết ngày "Đến ngày"

            //Lọc
            using (var db = new ResortManagementDBEntities())
            {
                dgvSuDungDichVu.DataSource = db.SuDungDichVus
                    .Where(sd =>
                        (tuKhoa == ""
                            || sd.LuuTru.ChiTietDatPhong.DatPhong.KhachHang.HoTen.Contains(tuKhoa)
                            || sd.LuuTru.ChiTietDatPhong.DatPhong.KhachHang.SoDienThoai.Contains(tuKhoa))
                        && (maDichVu == 0 || sd.MaDichVu == maDichVu)
                        && (!locTuNgay || sd.NgaySuDung >= tuNgay)
                        && (!locDenNgay || sd.NgaySuDung < denNgay))
                    .OrderByDescending(sd => sd.NgaySuDung)
                    .Select(sd => new
                    {
                        sd.MaSuDungDichVu,
                        sd.MaLuuTru,
                        sd.MaDichVu,
                        sd.MaNhanVien,
                        KhachHang = sd.LuuTru.ChiTietDatPhong.DatPhong.KhachHang.HoTen,
                        Phong = sd.LuuTru.ChiTietDatPhong.MaPhong,
                        TenDichVu = sd.DichVu.TenDichVu,
                        TenLoaiDichVu = sd.DichVu.LoaiDichVu.TenLoaiDichVu,
                        sd.NgaySuDung,
                        sd.SoLuong,
                        DonGia = sd.DonGiaTaiThoiDiemSuDung,
                        ThanhTien = sd.SoLuong * sd.DonGiaTaiThoiDiemSuDung,
                        NhanVien = sd.NhanVien.HoTen
                    })
                    .ToList();
            }

            // Ẩn 3 cột mã (dùng cho CellClick, người dùng ko cần thấy)
            dgvSuDungDichVu.Columns["MaLuuTru"].Visible = false;
            dgvSuDungDichVu.Columns["MaDichVu"].Visible = false;
            dgvSuDungDichVu.Columns["MaNhanVien"].Visible = false;

            // Đổi tên tiêu đề cột
            dgvSuDungDichVu.Columns["MaSuDungDichVu"].HeaderText = "Mã SD";
            dgvSuDungDichVu.Columns["KhachHang"].HeaderText = "Khách hàng";
            dgvSuDungDichVu.Columns["Phong"].HeaderText = "Phòng";
            dgvSuDungDichVu.Columns["TenDichVu"].HeaderText = "Dịch vụ";
            dgvSuDungDichVu.Columns["TenLoaiDichVu"].HeaderText = "Loại DV";
            dgvSuDungDichVu.Columns["NgaySuDung"].HeaderText = "Ngày sử dụng";
            dgvSuDungDichVu.Columns["SoLuong"].HeaderText = "SL";
            dgvSuDungDichVu.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvSuDungDichVu.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dgvSuDungDichVu.Columns["NhanVien"].HeaderText = "Nhân viên";

            // Định dạng ngày và số
            dgvSuDungDichVu.Columns["NgaySuDung"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            dgvSuDungDichVu.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvSuDungDichVu.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";

            dgvSuDungDichVu.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSuDungDichVu.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvSuDungDichVu.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void cboLuuTru_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!(cboLuuTru.SelectedValue is int))
                return;

            int maLuuTru = (int)cboLuuTru.SelectedValue;

            using (var db = new ResortManagementDBEntities())
            {
                var lt = db.LuuTrus.Find(maLuuTru);

                if (lt == null)
                    return;

                txtKhachHang.Text = lt.ChiTietDatPhong.DatPhong.KhachHang.HoTen;
                txtPhong.Text = lt.ChiTietDatPhong.MaPhong; 
            }
        }

        private void cboLoaiDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDichVu();
        }

        private void cboDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            DichVu dv = cboDichVu.SelectedItem as DichVu;

            if (dv == null)
            {
                txtDonGia.Clear();
                txtDonViTinh.Clear();
                txtThanhTien.Clear();
                return;
            }

            txtDonGia.Text = dv.DonGia.ToString("N0");
            txtDonViTinh.Text = dv.DonViTinh;

            TinhThanhTien();
        }

        private void nudSoLuong_ValueChanged(object sender, EventArgs e)
        {
            TinhThanhTien();
        }
        private void TinhThanhTien()
        {
            DichVu dv = cboDichVu.SelectedItem as DichVu;

            if (dv == null)
            {
                txtThanhTien.Clear();
                return;
            }

            decimal thanhTien = nudSoLuong.Value * dv.DonGia;
            txtThanhTien.Text = thanhTien.ToString("N0");
        }
        private void dgvSuDungDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvSuDungDichVu.Rows[e.RowIndex];

            txtMaSuDung.Text = row.Cells["MaSuDungDichVu"].Value.ToString();

            // Khách hàng và phòng lấy thẳng từ dòng trên lưới
            txtKhachHang.Text = row.Cells["KhachHang"].Value.ToString();
            txtPhong.Text = row.Cells["Phong"].Value.ToString();

            // Chọn lại các combo theo mã
            cboLuuTru.SelectedValue = Convert.ToInt32(row.Cells["MaLuuTru"].Value);

            // Chọn loại dịch vụ trước (để combo Dịch vụ tải đúng danh sách) rồi mới chọn dịch vụ
            cboLoaiDichVu.SelectedIndex = cboLoaiDichVu.FindStringExact(
                row.Cells["TenLoaiDichVu"].Value.ToString());
            cboDichVu.SelectedValue = Convert.ToInt32(row.Cells["MaDichVu"].Value);

            cboNhanVien.SelectedValue = Convert.ToInt32(row.Cells["MaNhanVien"].Value);

            nudSoLuong.Value = Convert.ToDecimal(row.Cells["SoLuong"].Value);
            dtpNgaySuDung.Value = Convert.ToDateTime(row.Cells["NgaySuDung"].Value);

            // Đơn giá và thành tiền lấy theo lúc đã sử dụng (không lấy giá hiện tại của dịch vụ)
            txtDonGia.Text = Convert.ToDecimal(row.Cells["DonGia"].Value).ToString("N0");
            txtThanhTien.Text = Convert.ToDecimal(row.Cells["ThanhTien"].Value).ToString("N0");

            // Đã ghi cho lượt lưu trú nào thì không đổi sang lượt khác
            cboLuuTru.Enabled = false;
        }
        // Kiểm tra ngày sử dụng có nằm trong thời gian lưu trú không
        private bool NgayHopLe(LuuTru lt, DateTime ngay)
        {
            if (ngay < lt.NgayGioCheckIn)
            {
                MessageBox.Show("Ngày sử dụng không được trước giờ check-in ("
                    + lt.NgayGioCheckIn.ToString("dd/MM/yyyy HH:mm") + ")!");
                return false;
            }

            if (lt.NgayGioCheckOut != null && ngay >= lt.NgayGioCheckOut)
            {
                MessageBox.Show("Ngày sử dụng phải trước giờ check-out!");
                return false;
            }

            return true;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "SERVICE_USAGE"))
            {
                MessageBox.Show(
                    "Bạn không có quyền thêm dịch vụ sử dụng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // Kiểm tra dữ liệu
            if (cboLuuTru.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn lượt lưu trú!");
                return;
            }

            if (cboDichVu.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ!");
                return;
            }

            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên ghi nhận!");
                return;
            }

            int maLuuTru = Convert.ToInt32(cboLuuTru.SelectedValue);
            int maNhanVien = Convert.ToInt32(cboNhanVien.SelectedValue);
            DichVu dv = cboDichVu.SelectedItem as DichVu;
            DateTime ngaySuDung = dtpNgaySuDung.Value;
            int soLuong = (int)nudSoLuong.Value;

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var lt = db.LuuTrus.Find(maLuuTru);

                    if (lt == null)
                    {
                        MessageBox.Show("Không tìm thấy lượt lưu trú!");
                        return;
                    }

                    // Khách đã check-out thì không ghi thêm dịch vụ
                    if (lt.TrangThai != "Đang lưu trú")
                    {
                        MessageBox.Show("Lượt lưu trú này đã hoàn tất, không thể thêm dịch vụ!");
                        return;
                    }

                    // Kiểm tra ngày sử dụng
                    if (!NgayHopLe(lt, ngaySuDung))
                        return;

                    SuDungDichVu sdMoi = new SuDungDichVu
                    {
                        MaLuuTru = maLuuTru,
                        MaDichVu = dv.MaDichVu,
                        MaNhanVien = maNhanVien,
                        NgaySuDung = ngaySuDung,
                        SoLuong = soLuong,
                        DonGiaTaiThoiDiemSuDung = dv.DonGia   // lưu lại giá tại lúc dùng
                    };

                    db.SuDungDichVus.Add(sdMoi);
                    db.SaveChanges();
                }

                MessageBox.Show("Thêm sử dụng dịch vụ thành công!");

                LoadSuDungDichVu();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "SERVICE_USAGE"))
            {
                MessageBox.Show(
                    "Bạn không có quyền chỉnh sửa dịch vụ sử dụng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMaSuDung.Text))
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!");
                return;
            }

            if (cboDichVu.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ!");
                return;
            }

            if (cboNhanVien.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên ghi nhận!");
                return;
            }

            int maSuDung = int.Parse(txtMaSuDung.Text);
            int maNhanVien = Convert.ToInt32(cboNhanVien.SelectedValue);
            DichVu dv = cboDichVu.SelectedItem as DichVu;
            DateTime ngaySuDung = dtpNgaySuDung.Value;

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var sd = db.SuDungDichVus.Find(maSuDung);

                    if (sd == null)
                    {
                        MessageBox.Show("Không tìm thấy dòng này!");
                        return;
                    }

                    // Đã nằm trong hóa đơn thì không cho sửa
                    bool daCoHoaDon = db.ChiTietHoaDons.Any(ct => ct.MaSuDungDichVu == maSuDung);

                    if (daCoHoaDon)
                    {
                        MessageBox.Show("Dịch vụ này đã được tính vào hóa đơn, không thể sửa!");
                        return;
                    }

                    // Lượt lưu trú đã hoàn tất thì không cho sửa
                    var lt = db.LuuTrus.Find(sd.MaLuuTru);

                    if (lt.TrangThai != "Đang lưu trú")
                    {
                        MessageBox.Show("Lượt lưu trú này đã hoàn tất, không thể sửa!");
                        return;
                    }

                    // Kiểm tra ngày sử dụng
                    if (!NgayHopLe(lt, ngaySuDung))
                        return;

                    // Nếu đổi sang dịch vụ khác thì lấy giá của dịch vụ mới
                    // Nếu giữ nguyên dịch vụ thì giữ giá cũ
                    if (sd.MaDichVu != dv.MaDichVu)
                    {
                        sd.DonGiaTaiThoiDiemSuDung = dv.DonGia;
                    }

                    sd.MaDichVu = dv.MaDichVu;
                    sd.MaNhanVien = maNhanVien;
                    sd.NgaySuDung = ngaySuDung;
                    sd.SoLuong = (int)nudSoLuong.Value;

                    db.SaveChanges();
                }

                MessageBox.Show("Cập nhật thành công!");

                LoadSuDungDichVu();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message);
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "SERVICE_USAGE"))
            {
                MessageBox.Show(
                    "Bạn không có quyền xóa dịch vụ sử dụng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMaSuDung.Text))
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa dòng này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            int maSuDung = int.Parse(txtMaSuDung.Text);

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var sd = db.SuDungDichVus.Find(maSuDung);

                    if (sd == null)
                    {
                        MessageBox.Show("Không tìm thấy dòng này!");
                        return;
                    }

                    // Đã nằm trong hóa đơn thì không cho xóa
                    bool daCoHoaDon = db.ChiTietHoaDons.Any(ct => ct.MaSuDungDichVu == maSuDung);

                    if (daCoHoaDon)
                    {
                        MessageBox.Show("Dịch vụ này đã được tính vào hóa đơn, không thể xóa!");
                        return;
                    }

                    // Lượt lưu trú đã hoàn tất thì không cho xóa
                    var lt = db.LuuTrus.Find(sd.MaLuuTru);

                    if (lt.TrangThai != "Đang lưu trú")
                    {
                        MessageBox.Show("Lượt lưu trú này đã hoàn tất, không thể xóa!");
                        return;
                    }

                    db.SuDungDichVus.Remove(sd);
                    db.SaveChanges();
                }

                MessageBox.Show("Xóa thành công!");

                LoadSuDungDichVu();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }
        private void LamMoi()
        {
            txtMaSuDung.Clear();

            cboLuuTru.Enabled = true;   // mở khóa lại (CellClick đã khóa)

            if (cboLuuTru.Items.Count > 0)
                cboLuuTru.SelectedIndex = 0;
            cboLuuTru_SelectedIndexChanged(null, null);   // cập nhật khách hàng và phòng

            if (cboLoaiDichVu.Items.Count > 0)
                cboLoaiDichVu.SelectedIndex = 0;

            nudSoLuong.Value = 1;

            if (cboDichVu.Items.Count > 0)
                cboDichVu.SelectedIndex = 0;
            cboDichVu_SelectedIndexChanged(null, null);   // cập nhật đơn giá, đơn vị, thành tiền

            if (cboNhanVien.Items.Count > 0)
                cboNhanVien.SelectedIndex = 0;

            dtpNgaySuDung.Value = DateTime.Now;

            dgvSuDungDichVu.ClearSelection();
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();

            txtLocKhachHang.Clear();
            cboLocDichVu.SelectedIndex = 0;
            dtpTuNgay.Checked = false;
            dtpDenNgay.Checked = false;

            LoadSuDungDichVu();
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadSuDungDichVu();

            if (dgvSuDungDichVu.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy dữ liệu phù hợp!");
            }
        }
    }
}
