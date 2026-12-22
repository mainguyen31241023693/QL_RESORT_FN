using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq.Expressions;

namespace QL_RESORT
{
    
    public partial class frmLichSuLuuTru : Form
    {
        private int _maVaiTro;
        public frmLichSuLuuTru(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private List<DieuKienTimKiem> danhSachDieuKien = new List<DieuKienTimKiem>();
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem =
                KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "STAY_HISTORY");

            // Điều kiện tìm kiếm
            cboTenCot.Enabled = coQuyenXem;
            cboToanTu.Enabled = coQuyenXem;
            cboKetHop.Enabled = coQuyenXem;
            txtGiaTri.Enabled = coQuyenXem;

            // Danh sách điều kiện đã thêm
            txtDieuKien.Enabled = coQuyenXem;

            // Các nút tìm kiếm
            btnThemDieuKien.Enabled = coQuyenXem;
            btnXoaDieuKien.Enabled = coQuyenXem;
            btnTimKiem.Enabled = coQuyenXem;
            btnDatLai.Enabled = coQuyenXem;

            // Danh sách lịch sử lưu trú và dịch vụ đã sử dụng
            dgvLichSuLuuTru.Enabled = coQuyenXem;
            dgvDichVuDaSuDung.Enabled = coQuyenXem;
        }

        public class DieuKienTimKiem
        {
            public string TenCot { get; set; }
            public string ToanTu { get; set; }
            public string GiaTri { get; set; }
            public string KetHop { get; set; }
        }
        public class LuuTruTimKiem
        {
            public int MaLuuTru { get; set; }
            public string KhachHang { get; set; }
            public string SoDienThoai { get; set; }
            public string Phong { get; set; }
            public string LoaiPhong { get; set; }
            public DateTime? NgayGioCheckIn { get; set; }
            public DateTime? NgayGioCheckOut { get; set; }
            public string TrangThai { get; set; }
            public string NhanVienCheckIn { get; set; }
            public string NhanVienCheckOut { get; set; }
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void HienThiDanhSachLuuTru()
        {
            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                var dsLuuTru = (from lt in db.LuuTrus
                                join ct in db.ChiTietDatPhongs
                                    on lt.MaChiTietDatPhong equals ct.MaChiTietDatPhong
                                join dp in db.DatPhongs
                                    on ct.MaDatPhong equals dp.MaDatPhong
                                join kh in db.KhachHangs
                                    on dp.MaKhachHang equals kh.MaKhachHang
                                join p in db.Phongs
                                    on ct.MaPhong equals p.MaPhong
                                join lp in db.LoaiPhongs
                                    on p.MaLoaiPhong equals lp.MaLoaiPhong
                                join nvIn in db.NhanViens
                                    on lt.MaNVCheckIn equals nvIn.MaNhanVien
                                join nvOutTemp in db.NhanViens
                                    on lt.MaNVCheckOut equals nvOutTemp.MaNhanVien
                                    into nvOutGroup
                                from nvOut in nvOutGroup.DefaultIfEmpty()
                                select new
                                {
                                    lt.MaLuuTru,
                                    KhachHang = kh.HoTen,
                                    Phong = p.TenPhong,
                                    LoaiPhong = lp.TenLoaiPhong,
                                    lt.NgayGioCheckIn,
                                    NgayGioCheckOut = lt.NgayGioCheckOut,
                                    lt.TrangThai,
                                    NhanVienCheckIn = nvIn.HoTen,
                                    NhanVienCheckOut = nvOut == null
                                        ? ""
                                        : nvOut.HoTen
                                }).ToList();

                dgvLichSuLuuTru.DataSource = dsLuuTru;
                dgvLichSuLuuTru.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                DatTieuDeCotLuuTru();
            }
        }
        private void HienThiDichVuDaSuDung(int maLuuTru)
        {
            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                var dsDichVu = (from sd in db.SuDungDichVus
                                join dv in db.DichVus
                                    on sd.MaDichVu equals dv.MaDichVu
                                join nv in db.NhanViens
                                    on sd.MaNhanVien equals nv.MaNhanVien
                                where sd.MaLuuTru == maLuuTru
                                select new
                                {
                                    TenDichVu = dv.TenDichVu,
                                    sd.NgaySuDung,
                                    sd.SoLuong,
                                    sd.DonGiaTaiThoiDiemSuDung,
                                    ThanhTien = sd.SoLuong * sd.DonGiaTaiThoiDiemSuDung,
                                    NhanVien = nv.HoTen
                                }).ToList();

                dgvDichVuDaSuDung.DataSource = dsDichVu;
               
                dgvDichVuDaSuDung.Columns["TenDichVu"].HeaderText = "Tên dịch vụ";
                dgvDichVuDaSuDung.Columns["NgaySuDung"].HeaderText = "Ngày sử dụng";
                dgvDichVuDaSuDung.Columns["SoLuong"].HeaderText = "Số lượng";
                dgvDichVuDaSuDung.Columns["DonGiaTaiThoiDiemSuDung"].HeaderText = "Đơn giá";
                dgvDichVuDaSuDung.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvDichVuDaSuDung.Columns["NhanVien"].HeaderText = "Nhân viên phụ trách";
            }
        }
        private void frmLichSuLuuTru_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            HienThiDanhSachLuuTru();
            KhoiTaoTimKiemNangCao();
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Đang lưu trú");
            cboTrangThai.Items.Add("Hoàn tất");
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }
        

        private void dgvLichSuLuuTru_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvLichSuLuuTru.Rows[e.RowIndex];

            txtMaLuuTru.Text = row.Cells["MaLuuTru"].Value.ToString();

            txtKhachHang.Text = row.Cells["KhachHang"].Value.ToString();

            cboPhong.Text = row.Cells["Phong"].Value.ToString();

            cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();

            dtpNgayCheckIn.Value =
                Convert.ToDateTime(row.Cells["NgayGioCheckIn"].Value);

            if (row.Cells["NgayGioCheckOut"].Value == null ||
    row.Cells["NgayGioCheckOut"].Value == DBNull.Value)
            {
                dtpNgayCheckOut.Checked = false;
            }
            else
            {
                DateTime ngayCheckOut =
                    Convert.ToDateTime(row.Cells["NgayGioCheckOut"].Value);

                if (ngayCheckOut >= dtpNgayCheckOut.MinDate &&
                    ngayCheckOut <= dtpNgayCheckOut.MaxDate)
                {
                    dtpNgayCheckOut.Value = ngayCheckOut;
                    dtpNgayCheckOut.Checked = true;
                }
                else
                {
                    dtpNgayCheckOut.Checked = false;
                }
            }
            int maLuuTru = Convert.ToInt32(row.Cells["MaLuuTru"].Value);

            HienThiDichVuDaSuDung(maLuuTru);
        }
        private void KhoiTaoTimKiemNangCao()
        {
            cboTenCot.Items.Clear();

            cboTenCot.Items.Add("Mã lưu trú");
            cboTenCot.Items.Add("Khách hàng");
            cboTenCot.Items.Add("Số điện thoại");
            cboTenCot.Items.Add("Phòng");
            cboTenCot.Items.Add("Loại phòng");
            cboTenCot.Items.Add("Ngày check-in");
            cboTenCot.Items.Add("Ngày check-out");
            cboTenCot.Items.Add("Trạng thái");
            cboTenCot.Items.Add("Nhân viên check-in");
            cboTenCot.Items.Add("Nhân viên check-out");

            cboToanTu.Items.Clear();
            cboToanTu.Items.Add("LIKE");
            cboToanTu.Items.Add("NOT LIKE");
            cboToanTu.Items.Add("=");
            cboToanTu.Items.Add("!=");
            cboToanTu.Items.Add(">");
            cboToanTu.Items.Add("<");
            cboToanTu.Items.Add(">=");
            cboToanTu.Items.Add("<=");

            cboKetHop.Items.Clear();
            cboKetHop.Items.Add("AND");
            cboKetHop.Items.Add("OR");

            cboTenCot.SelectedIndex = 0;
            cboToanTu.SelectedIndex = 0;
            cboKetHop.SelectedIndex = 0;

            txtDieuKien.ReadOnly = true;
        }
        private IQueryable<LuuTruTimKiem> TaoTruyVanLuuTru(
    ResortManagementDBEntities db)
        {
            var query = from lt in db.LuuTrus
                        join ct in db.ChiTietDatPhongs
                            on lt.MaChiTietDatPhong equals ct.MaChiTietDatPhong
                        join dp in db.DatPhongs
                            on ct.MaDatPhong equals dp.MaDatPhong
                        join kh in db.KhachHangs
                            on dp.MaKhachHang equals kh.MaKhachHang
                        join p in db.Phongs
                            on ct.MaPhong equals p.MaPhong
                        join lp in db.LoaiPhongs
                            on p.MaLoaiPhong equals lp.MaLoaiPhong
                        join nvIn in db.NhanViens
                            on lt.MaNVCheckIn equals nvIn.MaNhanVien
                        join nvOutTemp in db.NhanViens
                            on lt.MaNVCheckOut equals nvOutTemp.MaNhanVien
                            into nvOutGroup
                        from nvOut in nvOutGroup.DefaultIfEmpty()
                        select new LuuTruTimKiem
                        {
                            MaLuuTru = lt.MaLuuTru,
                            KhachHang = kh.HoTen,
                            SoDienThoai = kh.SoDienThoai,
                            Phong = p.TenPhong,
                            LoaiPhong = lp.TenLoaiPhong,
                            NgayGioCheckIn = lt.NgayGioCheckIn,
                            NgayGioCheckOut = lt.NgayGioCheckOut,
                            TrangThai = lt.TrangThai,
                            NhanVienCheckIn = nvIn.HoTen,
                            NhanVienCheckOut = nvOut == null
                                ? ""
                                : nvOut.HoTen
                        };

            return query;
        }
        private Expression<Func<LuuTruTimKiem, bool>> TaoDieuKien(
    DieuKienTimKiem dk,
    ParameterExpression parameter)
        {
            Expression property;
            Expression body;

            switch (dk.TenCot)
            {
                case "Mã lưu trú":
                    property = Expression.Property(parameter, "MaLuuTru");

                    int ma = int.Parse(dk.GiaTri);
                    Expression maValue = Expression.Constant(ma);

                    switch (dk.ToanTu)
                    {
                        case "=":
                            body = Expression.Equal(property, maValue);
                            break;
                        case "!=":
                            body = Expression.NotEqual(property, maValue);
                            break;
                        case ">":
                            body = Expression.GreaterThan(property, maValue);
                            break;
                        case "<":
                            body = Expression.LessThan(property, maValue);
                            break;
                        case ">=":
                            body = Expression.GreaterThanOrEqual(property, maValue);
                            break;
                        case "<=":
                            body = Expression.LessThanOrEqual(property, maValue);
                            break;
                        default:
                            throw new Exception("Toán tử không phù hợp với mã lưu trú.");
                    }
                    break;

                case "Ngày check-in":
                case "Ngày check-out":

                    string tenNgay = dk.TenCot == "Ngày check-in"
                        ? "NgayGioCheckIn"
                        : "NgayGioCheckOut";

                    property = Expression.Property(parameter, tenNgay);

                    DateTime ngay = DateTime.Parse(dk.GiaTri);

                    Expression hasValue = Expression.Property(property, "HasValue");
                    Expression ngayValue = Expression.Property(property, "Value");
                    Expression ngayDate = Expression.Property(ngayValue, "Date");
                    Expression ngayNhap = Expression.Constant(ngay.Date);

                    switch (dk.ToanTu)
                    {
                        case "=":
                            body = Expression.Equal(ngayDate, ngayNhap);
                            break;
                        case "!=":
                            body = Expression.NotEqual(ngayDate, ngayNhap);
                            break;
                        case ">":
                            body = Expression.GreaterThan(ngayDate, ngayNhap);
                            break;
                        case "<":
                            body = Expression.LessThan(ngayDate, ngayNhap);
                            break;
                        case ">=":
                            body = Expression.GreaterThanOrEqual(ngayDate, ngayNhap);
                            break;
                        case "<=":
                            body = Expression.LessThanOrEqual(ngayDate, ngayNhap);
                            break;
                        default:
                            throw new Exception("Toán tử không phù hợp với ngày tháng.");
                    }

                    body = Expression.AndAlso(hasValue, body);
                    break;

                default:

                    string tenThuocTinh = "";

                    switch (dk.TenCot)
                    {
                        case "Khách hàng":
                            tenThuocTinh = "KhachHang";
                            break;
                        case "Số điện thoại":
                            tenThuocTinh = "SoDienThoai";
                            break;
                        case "Phòng":
                            tenThuocTinh = "Phong";
                            break;
                        case "Loại phòng":
                            tenThuocTinh = "LoaiPhong";
                            break;
                        case "Trạng thái":
                            tenThuocTinh = "TrangThai";
                            break;
                        case "Nhân viên check-in":
                            tenThuocTinh = "NhanVienCheckIn";
                            break;
                        case "Nhân viên check-out":
                            tenThuocTinh = "NhanVienCheckOut";
                            break;
                    }

                    property = Expression.Property(parameter, tenThuocTinh);

                    Expression giaTri = Expression.Constant(dk.GiaTri);

                    switch (dk.ToanTu)
                    {
                        case "LIKE":
                            body = Expression.Call(
                                property,
                                typeof(string).GetMethod("Contains", new[] { typeof(string) }),
                                giaTri);
                            break;

                        case "NOT LIKE":
                            body = Expression.Not(
                                Expression.Call(
                                    property,
                                    typeof(string).GetMethod("Contains", new[] { typeof(string) }),
                                    giaTri));
                            break;

                        case "=":
                            body = Expression.Equal(property, giaTri);
                            break;

                        case "!=":
                            body = Expression.NotEqual(property, giaTri);
                            break;

                        default:
                            throw new Exception("Toán tử không phù hợp với trường dữ liệu.");
                    }

                    break;
            }

            return Expression.Lambda<Func<LuuTruTimKiem, bool>>(
                body, parameter);
        }

        private void btnThemDieuKien_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "STAY_HISTORY"))
            {
                MessageBox.Show("Bạn không có quyền tra cứu lịch sử lưu trú!");
                return;
            }
            if (cboTenCot.SelectedIndex == -1 ||
        cboToanTu.SelectedIndex == -1 ||
        string.IsNullOrWhiteSpace(txtGiaTri.Text))
            {
                MessageBox.Show("Vui lòng chọn cột, toán tử và nhập giá trị!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (danhSachDieuKien.Count > 0 &&
                cboKetHop.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn AND hoặc OR!");
                return;
            }

            DieuKienTimKiem dk = new DieuKienTimKiem
            {
                TenCot = cboTenCot.Text,
                ToanTu = cboToanTu.Text,
                GiaTri = txtGiaTri.Text.Trim(),
                KetHop = danhSachDieuKien.Count == 0
                    ? ""
                    : cboKetHop.Text
            };

            try
            {
                // Kiểm tra điều kiện có hợp lệ không
                TaoDieuKien(
                    dk,
                    Expression.Parameter(typeof(LuuTruTimKiem), "x"));

                danhSachDieuKien.Add(dk);

                string noiDung = string.Join(" ",
                    danhSachDieuKien.Select((x, i) =>
                        (i == 0 ? "" : x.KetHop + " ") +
                        x.TenCot + " " + x.ToanTu + " " + x.GiaTri));

                txtDieuKien.Text = noiDung;

                txtGiaTri.Clear();
            }
            catch
            {
                MessageBox.Show("Giá trị tìm kiếm không hợp lệ!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "STAY_HISTORY"))
            {
                MessageBox.Show("Bạn không có quyền tra cứu lịch sử lưu trú!");
                return;
            }
            if (danhSachDieuKien.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất một điều kiện tìm kiếm!");
                return;
            }

            try
            {
                using (ResortManagementDBEntities db = new ResortManagementDBEntities())
                {
                    var query = TaoTruyVanLuuTru(db);

                    ParameterExpression parameter =
                        Expression.Parameter(typeof(LuuTruTimKiem), "x");

                    Expression body = TaoDieuKien(
                        danhSachDieuKien[0], parameter).Body;

                    for (int i = 1; i < danhSachDieuKien.Count; i++)
                    {
                        Expression dieuKienMoi =
                            TaoDieuKien(danhSachDieuKien[i], parameter).Body;

                        if (danhSachDieuKien[i].KetHop == "AND")
                        {
                            body = Expression.AndAlso(body, dieuKienMoi);
                        }
                        else
                        {
                            body = Expression.OrElse(body, dieuKienMoi);
                        }
                    }

                    var predicate =
                        Expression.Lambda<Func<LuuTruTimKiem, bool>>(
                            body, parameter);

                    var ketQua = query.Where(predicate).ToList();

                    dgvLichSuLuuTru.DataSource = ketQua;

                    DatTieuDeCotLuuTru();

                    dgvDichVuDaSuDung.DataSource = null;

                    if (ketQua.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy dữ liệu phù hợp!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
            }

        }
        private void DatTieuDeCotLuuTru()
        {
            dgvLichSuLuuTru.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvLichSuLuuTru.MultiSelect = false;
            dgvLichSuLuuTru.ReadOnly = true;
            dgvLichSuLuuTru.AllowUserToAddRows = false;
            dgvLichSuLuuTru.AllowUserToDeleteRows = false;
            dgvLichSuLuuTru.RowHeadersVisible = false;

            dgvLichSuLuuTru.Columns["MaLuuTru"].HeaderText = "Mã lưu trú";
            dgvLichSuLuuTru.Columns["KhachHang"].HeaderText = "Khách hàng";
            dgvLichSuLuuTru.Columns["Phong"].HeaderText = "Phòng";
            dgvLichSuLuuTru.Columns["LoaiPhong"].HeaderText = "Loại phòng";
            dgvLichSuLuuTru.Columns["NgayGioCheckIn"].HeaderText = "Ngày giờ check-in";
            dgvLichSuLuuTru.Columns["NgayGioCheckOut"].HeaderText = "Ngày giờ check-out";
            dgvLichSuLuuTru.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvLichSuLuuTru.Columns["NhanVienCheckIn"].HeaderText = "Nhân viên check-in";
            dgvLichSuLuuTru.Columns["NhanVienCheckOut"].HeaderText = "Nhân viên check-out";
            
        }

        private void btnXoaDieuKien_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "STAY_HISTORY"))
            {
                MessageBox.Show("Bạn không có quyền thao tác trên điều kiện tìm kiếm!");
                return;
            }
            if (danhSachDieuKien.Count == 0)
            {
                MessageBox.Show("Không có điều kiện để xóa!");
                return;
            }

            danhSachDieuKien.RemoveAt(danhSachDieuKien.Count - 1);

            txtDieuKien.Text = string.Join(" ",
                danhSachDieuKien.Select((x, i) =>
                    (i == 0 ? "" : x.KetHop + " ") +
                    x.TenCot + " " + x.ToanTu + " " + x.GiaTri));
        }

        private void btnDatLai_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "STAY_HISTORY"))
            {
                MessageBox.Show("Bạn không có quyền tra cứu lịch sử lưu trú!");
                return;
            }
            danhSachDieuKien.Clear();

            txtDieuKien.Clear();
            txtGiaTri.Clear();

            cboTenCot.SelectedIndex = 0;
            cboToanTu.SelectedIndex = 0;
            cboKetHop.SelectedIndex = 0;

            HienThiDanhSachLuuTru();

            dgvDichVuDaSuDung.DataSource = null;
        }
    }
}
