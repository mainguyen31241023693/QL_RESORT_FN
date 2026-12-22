using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_RESORT
{

    public partial class frmHoaDon : Form
    {
        private int _maVaiTro;
        private int maHDChon = 0;   // hóa đơn đang chọn ở Tab 1

        // Một dòng chi tiết sẽ được lưu khi lập hóa đơn (tiền phòng hoặc 1 lần dùng dịch vụ)
        private class DongChiTiet
        {
            public string TenHangMuc { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
            public int? MaSuDungDichVu { get; set; }
            public string LoaiHangMuc { get; set; }
        }

        private List<DongChiTiet> dsDong = new List<DongChiTiet>();
        private decimal tienPhong = 0;
        private decimal tienDichVu = 0;
        // ===== Tìm kiếm nâng cao (bộ dựng truy vấn động) =====

        // Một cột có thể chọn để lọc
        private class CotLoc
        {
            public string HienThi { get; set; }       // chữ hiện trong combobox
            public string TenCot { get; set; }        // tên hiện trong chuỗi điều kiện
            public string BieuThucSql { get; set; }   // biểu thức cột dùng thật trong SQL
            public string Kieu { get; set; }          // "chu", "so" hoặc "ngay"
        }

        // Một điều kiện người dùng đã thêm
        private class DieuKienLoc
        {
            public string Noi { get; set; }           // AND / OR (điều kiện đầu tiên thì bỏ qua)
            public string TenCot { get; set; }
            public string BieuThucSql { get; set; }
            public string ToanTu { get; set; }        // like, =, <>, >, >=, <, <=, between
            public string Kieu { get; set; }
            public object Gia1 { get; set; }
            public object Gia2 { get; set; }          // chỉ dùng cho between
        }

        // Dòng kết quả hứng dữ liệu từ câu SELECT (tên thuộc tính trùng tên cột trong SELECT)
        public class HoaDonView
        {
            public int MaHoaDon { get; set; }
            public string KhachHang { get; set; }
            public string Phong { get; set; }
            public DateTime NgayLap { get; set; }
            public string NhanVienLap { get; set; }
            public decimal GiamGia { get; set; }
            public decimal TongTien { get; set; }
            public string TrangThai { get; set; }
        }

        private List<CotLoc> dsCot = new List<CotLoc>();
        private List<DieuKienLoc> dsDieuKien = new List<DieuKienLoc>();
        public frmHoaDon(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem =
                KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "INVOICE");

            bool coQuyenQuanLy =
                KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "INVOICE");

            // ===== TAB LẬP HÓA ĐƠN =====

            cboLuuTru.Enabled = coQuyenQuanLy;
            cboNhanVienLap.Enabled = coQuyenQuanLy;
            txtGiamGiaLap.Enabled = coQuyenQuanLy;

            btnLap.Enabled = coQuyenQuanLy;
            btnLamMoiLap.Enabled = coQuyenQuanLy;

            // ===== TAB DANH SÁCH HÓA ĐƠN =====

            // Tìm kiếm nâng cao
            cboCot.Enabled = coQuyenXem;
            cboNoi.Enabled = coQuyenXem;
            cboToanTu.Enabled = coQuyenXem;
            txtGiaTri.Enabled = coQuyenXem;
            txtGiaTri2.Enabled = coQuyenXem;

            btnThemDK.Enabled = coQuyenXem;
            btnXoaDK.Enabled = coQuyenXem;
            btnTimKiem.Enabled = coQuyenXem;
            btnDatLai.Enabled = coQuyenXem;

            // Danh sách và chi tiết hóa đơn
            dgvHoaDon.Enabled = coQuyenXem;
            dgvChiTiet.Enabled = coQuyenXem;

            // Thông tin chi tiết hóa đơn
            txtGiamGia.Enabled = coQuyenQuanLy;

            // Thao tác quản lý hóa đơn
            btnGiamGia.Enabled = coQuyenQuanLy;
            btnHuy.Enabled = coQuyenQuanLy;

            // In hóa đơn là thao tác xem
            btnIn.Enabled = coQuyenXem;
        }
        // Nạp danh sách cột vào combobox lọc
        private void KhoiTaoBoLoc()
        {
            dsCot = new List<CotLoc>
    {
        new CotLoc { HienThi = "Mã hóa đơn",    TenCot = "MaHoaDon",    BieuThucSql = "hd.MaHoaDon",              Kieu = "so" },
        new CotLoc { HienThi = "Khách hàng",    TenCot = "KhachHang",   BieuThucSql = "kh.HoTen",                 Kieu = "chu" },
        new CotLoc { HienThi = "Phòng",         TenCot = "Phong",       BieuThucSql = "p.TenPhong",               Kieu = "chu" },
        new CotLoc { HienThi = "Nhân viên lập", TenCot = "NhanVienLap", BieuThucSql = "nv.HoTen",                 Kieu = "chu" },
        new CotLoc { HienThi = "Ngày lập",      TenCot = "NgayLap",     BieuThucSql = "CAST(hd.NgayLap AS DATE)", Kieu = "ngay" },
        new CotLoc { HienThi = "Giảm giá",      TenCot = "GiamGia",     BieuThucSql = "hd.GiamGia",               Kieu = "so" },
        new CotLoc { HienThi = "Tổng tiền",     TenCot = "TongTien",    BieuThucSql = "hd.TongTien",              Kieu = "so" },
        new CotLoc { HienThi = "Trạng thái",    TenCot = "TrangThai",   BieuThucSql = "hd.TrangThai",             Kieu = "chu" }
    };

            cboCot.DisplayMember = "HienThi";
            cboCot.DataSource = dsCot;

            cboNoi.SelectedIndex = 0;     // AND
            cboNoi.Enabled = false;       // chưa có điều kiện nào thì chưa cần chọn AND/OR
            CapNhatToanTu();
        }

        // Đổi danh sách toán tử và gợi ý nhập theo kiểu dữ liệu của cột đang chọn
        private void CapNhatToanTu()
        {
            CotLoc cot = cboCot.SelectedItem as CotLoc;
            if (cot == null)
                return;

            cboToanTu.Items.Clear();

            if (cot.Kieu == "chu")
            {
                cboToanTu.Items.AddRange(new object[] { "like", "=", "<>" });
                lblGoiY.Text = (cot.TenCot == "TrangThai")
                    ? "Nhập: Chưa thanh toán / Đã thanh toán / Đã hủy"
                    : "Nhập chữ cần tìm (like = chứa chữ này)";
            }
            else
            {
                cboToanTu.Items.AddRange(new object[] { "=", "<>", ">", ">=", "<", "<=", "between" });
                lblGoiY.Text = (cot.Kieu == "ngay")
                    ? "Nhập ngày dạng dd/MM/yyyy, ví dụ: 25/03/2026"
                    : "Nhập số, ví dụ: 1500000";
            }

            cboToanTu.SelectedIndex = 0;
        }

        // Đổi chữ người dùng nhập sang đúng kiểu dữ liệu. Sai thì báo lỗi và trả về false.
        private bool ChuyenGiaTri(string kieu, string toanTu, string nhap, out object ketQua)
        {
            ketQua = null;

            if (kieu == "so")
            {
                decimal so;
                if (!decimal.TryParse(nhap, out so))
                {
                    MessageBox.Show("Giá trị phải là số!");
                    return false;
                }
                ketQua = so;
                return true;
            }

            if (kieu == "ngay")
            {
                DateTime ngay;
                if (!DateTime.TryParseExact(nhap, new string[] { "dd/MM/yyyy", "d/M/yyyy" },
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out ngay))
                {
                    MessageBox.Show("Ngày phải có dạng dd/MM/yyyy, ví dụ 25/03/2026!");
                    return false;
                }
                ketQua = ngay.Date;
                return true;
            }

            // Kiểu chữ: toán tử like thì thêm % hai đầu để tìm "chứa"
            ketQua = (toanTu == "like") ? "%" + nhap + "%" : nhap;
            return true;
        }

        // Một giá trị trong mệnh đề.
        // hienThi = true : chèn thẳng giá trị để người dùng đọc.
        // hienThi = false: dùng tham số @p0, @p1... để chạy SQL (an toàn, không bị SQL injection).
        private string GiaTriSql(object giaTri, bool hienThi, List<SqlParameter> ps)
        {
            if (!hienThi)
            {
                string ten = "@p" + ps.Count;
                ps.Add(new SqlParameter(ten, giaTri));
                return ten;
            }

            if (giaTri is string)
                return "N'" + giaTri.ToString().Replace("'", "''") + "'";

            if (giaTri is DateTime)
                return "'" + ((DateTime)giaTri).ToString("dd/MM/yyyy") + "'";

            return Convert.ToDecimal(giaTri).ToString("0.##", CultureInfo.InvariantCulture);
        }

        // Ghép tất cả điều kiện thành một mệnh đề WHERE (kết hợp từ trái sang phải)
        private string GhepDieuKien(bool hienThi, List<SqlParameter> ps)
        {
            string kq = "";

            for (int i = 0; i < dsDieuKien.Count; i++)
            {
                DieuKienLoc dk = dsDieuKien[i];
                string cot = hienThi ? dk.TenCot : dk.BieuThucSql;
                string ve;

                if (dk.ToanTu == "between")
                    ve = cot + " between " + GiaTriSql(dk.Gia1, hienThi, ps)
                             + " and " + GiaTriSql(dk.Gia2, hienThi, ps);
                else
                    ve = cot + " " + dk.ToanTu + " " + GiaTriSql(dk.Gia1, hienThi, ps);

                string c = "(" + ve + ")";

                if (i == 0)
                {
                    kq = c;
                }
                else
                {
                    if (i >= 2)
                        kq = "(" + kq + ")";      // bọc phần đã ghép để thứ tự AND/OR rõ ràng
                    kq = kq + " " + dk.Noi + " " + c;
                }
            }

            return kq;
        }

        // Hiện mệnh đề WHERE vào khung bên dưới
        private void HienThiDieuKien()
        {
            txtDieuKien.Text = dsDieuKien.Count == 0 ? "" : GhepDieuKien(true, null);
            cboNoi.Enabled = dsDieuKien.Count > 0;
        }

        // Ghép câu SELECT + WHERE rồi chạy bằng Entity Framework.
        // Trả về false nếu có lỗi (đã báo), true nếu chạy xong.
        private bool LoadHoaDon()
        {
            string sql = @"SELECT hd.MaHoaDon, kh.HoTen AS KhachHang, p.TenPhong AS Phong,
                          hd.NgayLap, nv.HoTen AS NhanVienLap,
                          hd.GiamGia, hd.TongTien, hd.TrangThai
                   FROM HoaDon hd
                   JOIN LuuTru lt ON hd.MaLuuTru = lt.MaLuuTru
                   JOIN ChiTietDatPhong ct ON lt.MaChiTietDatPhong = ct.MaChiTietDatPhong
                   JOIN DatPhong dp ON ct.MaDatPhong = dp.MaDatPhong
                   JOIN KhachHang kh ON dp.MaKhachHang = kh.MaKhachHang
                   JOIN Phong p ON ct.MaPhong = p.MaPhong
                   JOIN NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien";

            List<SqlParameter> ps = new List<SqlParameter>();

            // Có điều kiện thì nối mệnh đề WHERE vào câu SELECT
            if (dsDieuKien.Count > 0)
                sql += " WHERE " + GhepDieuKien(false, ps);

            sql += " ORDER BY hd.NgayLap DESC";

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var ds = db.Database.SqlQuery<HoaDonView>(sql, ps.Cast<object>().ToArray()).ToList();
                    dgvHoaDon.DataSource = ds;

                    // Dòng tổng kết (không tính hóa đơn đã hủy)
                    decimal tong = ds.Where(x => x.TrangThai != "Đã hủy").Sum(x => x.TongTien);
                    lblKetQua.Text = "Tìm thấy " + ds.Count + " hóa đơn  |  Tổng tiền: "
                                     + tong.ToString("N0") + " VNĐ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.GetBaseException().Message);
                return false;
            }

            dgvHoaDon.Columns["MaHoaDon"].HeaderText = "Mã HĐ";
            dgvHoaDon.Columns["KhachHang"].HeaderText = "Khách hàng";
            dgvHoaDon.Columns["Phong"].HeaderText = "Phòng";
            dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";
            dgvHoaDon.Columns["NhanVienLap"].HeaderText = "Nhân viên lập";
            dgvHoaDon.Columns["GiamGia"].HeaderText = "Giảm giá";
            dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền";
            dgvHoaDon.Columns["TrangThai"].HeaderText = "Trạng thái";

            dgvHoaDon.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvHoaDon.Columns["GiamGia"].DefaultCellStyle.Format = "N0";
            dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "N0";

            dgvHoaDon.ClearSelection();
            return true;
        }
        // Hiện chi tiết của hóa đơn đang chọn
        private void LoadChiTiet()
        {
            using (var db = new ResortManagementDBEntities())
            {
                dgvChiTiet.DataSource = db.ChiTietHoaDons
                    .Where(x => x.MaHoaDon == maHDChon)
                    .Select(x => new
                    {
                        x.LoaiHangMuc,
                        x.TenHangMuc,
                        x.SoLuong,
                        x.DonGia,
                        ThanhTien = x.SoLuong * x.DonGia
                    })
                    .ToList();

                var hd = db.HoaDons.Find(maHDChon);
                if (hd != null)
                {
                    // TongTien đã trừ giảm giá, nên tổng tiền hàng = TongTien + GiamGia
                    txtTongHang.Text = (hd.TongTien + hd.GiamGia).ToString("N0");
                    txtGiamGia.Text = hd.GiamGia.ToString("0.##");
                    txtThanhTien.Text = hd.TongTien.ToString("N0");
                }
            }

            dgvChiTiet.Columns["LoaiHangMuc"].HeaderText = "Loại";
            dgvChiTiet.Columns["TenHangMuc"].HeaderText = "Hạng mục";
            dgvChiTiet.Columns["SoLuong"].HeaderText = "SL";
            dgvChiTiet.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền";

            dgvChiTiet.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvChiTiet.ClearSelection();
        }

        private void XoaChiTiet()
        {
            maHDChon = 0;
            dgvChiTiet.DataSource = null;
            txtTongHang.Clear();
            txtGiamGia.Clear();
            txtThanhTien.Clear();
        }
        // Nạp các lượt lưu trú đã hoàn tất mà chưa có hóa đơn
        private void LoadLuuTru()
        {
            using (var db = new ResortManagementDBEntities())
            {
                var ds = (from lt in db.LuuTrus
                          join ct in db.ChiTietDatPhongs on lt.MaChiTietDatPhong equals ct.MaChiTietDatPhong
                          join dp in db.DatPhongs on ct.MaDatPhong equals dp.MaDatPhong
                          join kh in db.KhachHangs on dp.MaKhachHang equals kh.MaKhachHang
                          join p in db.Phongs on ct.MaPhong equals p.MaPhong
                          where lt.TrangThai == "Hoàn tất"
                             && lt.NgayGioCheckOut != null
                             && !db.HoaDons.Any(h => h.MaLuuTru == lt.MaLuuTru)
                          orderby lt.NgayGioCheckOut descending
                          select new { lt.MaLuuTru, kh.HoTen, p.TenPhong, lt.NgayGioCheckOut })
                         .ToList()
                         .Select(x => new
                         {
                             Ma = x.MaLuuTru,
                             Ten = "LT" + x.MaLuuTru + " - " + x.HoTen + " - " + x.TenPhong
                                   + " - Check-out " + x.NgayGioCheckOut.Value.ToString("dd/MM/yyyy HH:mm")
                         })
                         .ToList();

                ds.Insert(0, new { Ma = 0, Ten = "-- Chọn lượt lưu trú --" });

                cboLuuTru.DisplayMember = "Ten";
                cboLuuTru.ValueMember = "Ma";
                cboLuuTru.DataSource = ds;
            }
        }

        // Nhân viên lập hóa đơn (chỉ nhân viên đang làm việc)
        private void LoadNhanVienLap()
        {
            using (var db = new ResortManagementDBEntities())
            {
                cboNhanVienLap.DisplayMember = "Ten";
                cboNhanVienLap.ValueMember = "Ma";
                cboNhanVienLap.DataSource = db.NhanViens
                    .Where(x => x.TrangThai == "Đang làm việc")
                    .Select(x => new { Ma = x.MaNhanVien, Ten = x.HoTen })
                    .ToList();
            }
        }

        // Tính sẵn tiền phòng + dịch vụ của lượt lưu trú đang chọn rồi hiện xem trước
        private void XemTruoc()
        {
            dsDong.Clear();
            tienPhong = 0;
            tienDichVu = 0;

            int maLT = cboLuuTru.SelectedValue is int ? (int)cboLuuTru.SelectedValue : 0;

            if (maLT == 0)
            {
                dgvXemTruoc.DataSource = null;
                txtTienPhong.Clear();
                txtTienDichVu.Clear();
                txtTongThanhToan.Clear();
                return;
            }

            using (var db = new ResortManagementDBEntities())
            {
                var lt = db.LuuTrus.Find(maLT);
                var ct = db.ChiTietDatPhongs.Find(lt.MaChiTietDatPhong);

                // Tiền phòng = số đêm x đơn giá đã thỏa thuận
                int soDem = (lt.NgayGioCheckOut.Value.Date - lt.NgayGioCheckIn.Date).Days;
                if (soDem < 1) soDem = 1;   // ở trong ngày vẫn tính tối thiểu 1 đêm

                dsDong.Add(new DongChiTiet
                {
                    TenHangMuc = "Tiền phòng - " + ct.MaPhong,
                    SoLuong = soDem,
                    DonGia = ct.DonGiaThoaThuan,
                    MaSuDungDichVu = null,
                    LoaiHangMuc = "Tiền phòng"
                });

                // Mỗi lần sử dụng dịch vụ là một dòng, lấy giá tại thời điểm sử dụng
                var dichVus = (from sd in db.SuDungDichVus
                               join dv in db.DichVus on sd.MaDichVu equals dv.MaDichVu
                               where sd.MaLuuTru == maLT
                               orderby sd.NgaySuDung
                               select new
                               {
                                   sd.MaSuDungDichVu,
                                   dv.TenDichVu,
                                   sd.SoLuong,
                                   sd.DonGiaTaiThoiDiemSuDung
                               }).ToList();

                foreach (var d in dichVus)
                {
                    dsDong.Add(new DongChiTiet
                    {
                        TenHangMuc = d.TenDichVu,
                        SoLuong = d.SoLuong,
                        DonGia = d.DonGiaTaiThoiDiemSuDung,
                        MaSuDungDichVu = d.MaSuDungDichVu,
                        LoaiHangMuc = "Dịch vụ"
                    });
                }
            }

            // Hiện lên bảng xem trước
            dgvXemTruoc.DataSource = dsDong
                .Select(x => new
                {
                    x.LoaiHangMuc,
                    x.TenHangMuc,
                    x.SoLuong,
                    x.DonGia,
                    ThanhTien = x.SoLuong * x.DonGia
                })
                .ToList();

            dgvXemTruoc.Columns["LoaiHangMuc"].HeaderText = "Loại";
            dgvXemTruoc.Columns["TenHangMuc"].HeaderText = "Hạng mục";
            dgvXemTruoc.Columns["SoLuong"].HeaderText = "SL";
            dgvXemTruoc.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvXemTruoc.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dgvXemTruoc.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvXemTruoc.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvXemTruoc.ClearSelection();

            tienPhong = dsDong.Where(x => x.LoaiHangMuc == "Tiền phòng").Sum(x => x.SoLuong * x.DonGia);
            tienDichVu = dsDong.Where(x => x.LoaiHangMuc == "Dịch vụ").Sum(x => x.SoLuong * x.DonGia);

            txtTienPhong.Text = tienPhong.ToString("N0");
            txtTienDichVu.Text = tienDichVu.ToString("N0");
            TinhTong();
        }

        // Tổng thanh toán = Tiền phòng + Tiền dịch vụ - Giảm giá
        private void TinhTong()
        {
            decimal giamGia;
            decimal.TryParse(txtGiamGiaLap.Text.Trim(), out giamGia);   // để trống hoặc sai thì coi như 0

            txtTongThanhToan.Text = (tienPhong + tienDichVu - giamGia).ToString("N0");
        }

        // Đưa Tab 2 về trạng thái ban đầu
        private void LamMoiLap()
        {
            txtGiamGiaLap.Text = "0";
            LoadLuuTru();
            if (cboNhanVienLap.Items.Count > 0)
                cboNhanVienLap.SelectedIndex = 0;
            XemTruoc();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            KhoiTaoBoLoc();
            LoadNhanVienLap();
            LoadHoaDon();
        }

        private void tabHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabHoaDon.SelectedTab == tabLap)
            {
                LamMoiLap();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Đã gõ giá trị mà quên bấm "Thêm điều kiện" thì nhắc, tránh tìm thiếu điều kiện
            if (txtGiaTri.Text.Trim() != "")
            {
                MessageBox.Show("Bạn đã nhập giá trị nhưng chưa bấm 'Thêm điều kiện'!");
                txtGiaTri.Focus();
                return;
            }

            XoaChiTiet();

            if (LoadHoaDon() && dgvHoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy hóa đơn phù hợp!");
            }
        }

        private void btnDatLai_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "INVOICE"))
            {
                MessageBox.Show("Bạn không có quyền xem và tra cứu hóa đơn!");
                return;
            }
            dsDieuKien.Clear();
            HienThiDieuKien();

            txtGiaTri.Clear();
            txtGiaTri2.Clear();
            cboCot.SelectedIndex = 0;

            XoaChiTiet();
            LoadHoaDon();
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            maHDChon = Convert.ToInt32(dgvHoaDon.Rows[e.RowIndex].Cells["MaHoaDon"].Value);
            LoadChiTiet();
        }

        private void btnGiamGia_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "INVOICE"))
            {
                MessageBox.Show("Bạn không có quyền cập nhật giảm giá hóa đơn!");
                return;
            }
            if (maHDChon == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần cập nhật!");
                return;
            }

            decimal giamGia;
            if (!decimal.TryParse(txtGiamGia.Text.Trim(), out giamGia) || giamGia < 0)
            {
                MessageBox.Show("Giảm giá không hợp lệ!");
                txtGiamGia.Focus();
                return;
            }

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var hd = db.HoaDons.Find(maHDChon);

                    if (hd == null)
                    {
                        MessageBox.Show("Không tìm thấy hóa đơn!");
                        return;
                    }

                    if (hd.TrangThai != "Chưa thanh toán")
                    {
                        MessageBox.Show("Chỉ được sửa giảm giá của hóa đơn CHƯA THANH TOÁN!");
                        return;
                    }

                    // Tổng tiền hàng trước khi giảm
                    decimal tongHang = hd.TongTien + hd.GiamGia;

                    if (giamGia > tongHang)
                    {
                        MessageBox.Show("Giảm giá không được lớn hơn tổng tiền hàng!");
                        return;
                    }

                    hd.GiamGia = giamGia;
                    hd.TongTien = tongHang - giamGia;
                    db.SaveChanges();
                }

                MessageBox.Show("Cập nhật giảm giá thành công!");
                LoadHoaDon();
                LoadChiTiet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật giảm giá: " + ex.Message);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "INVOICE"))
            {
                MessageBox.Show("Bạn không có quyền hủy hóa đơn!");
                return;
            }
            if (maHDChon == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần hủy!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn hủy hóa đơn này không?",
                "Xác nhận hủy",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var hd = db.HoaDons.Find(maHDChon);

                    if (hd == null)
                    {
                        MessageBox.Show("Không tìm thấy hóa đơn!");
                        return;
                    }

                    if (hd.TrangThai == "Đã thanh toán")
                    {
                        MessageBox.Show("Hóa đơn đã thanh toán, không thể hủy!");
                        return;
                    }

                    if (hd.TrangThai == "Đã hủy")
                    {
                        MessageBox.Show("Hóa đơn này đã được hủy trước đó!");
                        return;
                    }

                    hd.TrangThai = "Đã hủy";
                    db.SaveChanges();
                }

                MessageBox.Show("Hủy hóa đơn thành công!");
                LoadHoaDon();
                LoadChiTiet();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hủy hóa đơn: " + ex.Message);
            }
        }

        private void cboLuuTru_SelectedIndexChanged(object sender, EventArgs e)
        {
            XemTruoc();
        }

        private void txtGiamGiaLap_TextChanged(object sender, EventArgs e)
        {
            TinhTong();
        }

        private void btnLap_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "INVOICE"))
            {
                MessageBox.Show("Bạn không có quyền lập hóa đơn!");
                return;
            }
            int maLT = cboLuuTru.SelectedValue is int ? (int)cboLuuTru.SelectedValue : 0;

            if (maLT == 0)
            {
                MessageBox.Show("Vui lòng chọn lượt lưu trú cần lập hóa đơn!");
                return;
            }

            if (!(cboNhanVienLap.SelectedValue is int))
            {
                MessageBox.Show("Vui lòng chọn nhân viên lập hóa đơn!");
                return;
            }

            decimal giamGia = 0;
            if (txtGiamGiaLap.Text.Trim() != "" &&
                (!decimal.TryParse(txtGiamGiaLap.Text.Trim(), out giamGia) || giamGia < 0))
            {
                MessageBox.Show("Giảm giá không hợp lệ!");
                txtGiamGiaLap.Focus();
                return;
            }

            decimal tongGoc = tienPhong + tienDichVu;

            if (giamGia > tongGoc)
            {
                MessageBox.Show("Giảm giá không được lớn hơn tổng tiền phòng và dịch vụ!");
                txtGiamGiaLap.Focus();
                return;
            }

            decimal tongTien = tongGoc - giamGia;

            DialogResult result = MessageBox.Show(
                "Xác nhận lập hóa đơn?\nTổng thanh toán: " + tongTien.ToString("N0") + " VNĐ",
                "Xác nhận lập hóa đơn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;
            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    if (db.HoaDons.Any(h => h.MaLuuTru == maLT))
                    {
                        MessageBox.Show("Lượt lưu trú này đã có hóa đơn!");
                        return;
                    }

                    HoaDon hd = new HoaDon
                    {
                        MaLuuTru = maLT,
                        MaNhanVien = (int)cboNhanVienLap.SelectedValue,
                        NgayLap = DateTime.Now,
                        TongTien = tongTien,
                        GiamGia = giamGia,
                        TrangThai = "Chưa thanh toán"
                    };

                    db.HoaDons.Add(hd);

                    foreach (var d in dsDong)
                    {
                        db.ChiTietHoaDons.Add(new ChiTietHoaDon
                        {
                            HoaDon = hd, // EF tự động lấy MaHoaDon sau khi insert hd
                            TenHangMuc = d.TenHangMuc,
                            SoLuong = d.SoLuong,
                            DonGia = d.DonGia,
                            MaSuDungDichVu = d.MaSuDungDichVu,
                            LoaiHangMuc = d.LoaiHangMuc
                        });
                    }

                    // Tự động chạy trong 1 Transaction duy nhất; lỗi ở chi tiết sẽ tự rollback cả hóa đơn
                    db.SaveChanges();
                }

                MessageBox.Show("Lập hóa đơn thành công!");

                btnDatLai.PerformClick();
                tabHoaDon.SelectedTab = tabDanhSach;
                LamMoiLap();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lập hóa đơn: " + ex.GetBaseException().Message);
            }
        }

        private void btnLamMoiLap_Click(object sender, EventArgs e)
        {
            LamMoiLap();
        }

        private void cboCot_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatToanTu();
        }

        private void cboToanTu_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool laBetween = cboToanTu.Text == "between";

            lblGiaTri2.Visible = laBetween;
            txtGiaTri2.Visible = laBetween;

            if (!laBetween)
                txtGiaTri2.Clear();
        }

        private void btnThemDK_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "INVOICE"))
            {
                MessageBox.Show("Bạn không có quyền xem và tra cứu hóa đơn!");
                return;
            }
            CotLoc cot = cboCot.SelectedItem as CotLoc;
            if (cot == null)
                return;

            string toanTu = cboToanTu.Text;
            string nhap1 = txtGiaTri.Text.Trim();
            string nhap2 = txtGiaTri2.Text.Trim();

            if (nhap1 == "")
            {
                MessageBox.Show("Vui lòng nhập giá trị!");
                txtGiaTri.Focus();
                return;
            }

            object g1;
            object g2 = null;

            if (!ChuyenGiaTri(cot.Kieu, toanTu, nhap1, out g1))
            {
                txtGiaTri.Focus();
                return;
            }

            if (toanTu == "between")
            {
                if (nhap2 == "")
                {
                    MessageBox.Show("Vui lòng nhập giá trị thứ hai cho between!");
                    txtGiaTri2.Focus();
                    return;
                }

                if (!ChuyenGiaTri(cot.Kieu, toanTu, nhap2, out g2))
                {
                    txtGiaTri2.Focus();
                    return;
                }

                if (((IComparable)g1).CompareTo(g2) > 0)
                {
                    MessageBox.Show("Giá trị đầu không được lớn hơn giá trị sau!");
                    return;
                }
            }

            dsDieuKien.Add(new DieuKienLoc
            {
                Noi = cboNoi.Text,
                TenCot = cot.TenCot,
                BieuThucSql = cot.BieuThucSql,
                ToanTu = toanTu,
                Kieu = cot.Kieu,
                Gia1 = g1,
                Gia2 = g2
            });

            HienThiDieuKien();

            txtGiaTri.Clear();
            txtGiaTri2.Clear();
            txtGiaTri.Focus();
        }

        private void btnXoaDK_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "INVOICE"))
            {
                MessageBox.Show("Bạn không có quyền xem và tra cứu hóa đơn!");
                return;
            }
            if (dsDieuKien.Count == 0)
            {
                MessageBox.Show("Chưa có điều kiện nào để xóa!");
                return;
            }

            dsDieuKien.RemoveAt(dsDieuKien.Count - 1);
            HienThiDieuKien();
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "INVOICE"))
            {
                MessageBox.Show("Bạn không có quyền in hóa đơn!");
                return;
            }
            if (maHDChon == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần in!");
                return;
            }

            frmInHoaDon f = new frmInHoaDon(maHDChon);
            f.ShowDialog();
        }
    }
}
