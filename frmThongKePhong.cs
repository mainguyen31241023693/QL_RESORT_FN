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
    public partial class frmThongKePhong : Form
    {
        private int _maVaiTro;
        public frmThongKePhong(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem = KiemTraPhanQuyen.CoQuyenXem(
                _maVaiTro, "REPORT_ROOM");

            // Bộ lọc thống kê
            cboLoaiPhong.Enabled = coQuyenXem;
            cboTrangThai.Enabled = coQuyenXem;

            // Các nút chức năng
            btnThongKe.Enabled = coQuyenXem;
            btnXuatBaoCao.Enabled = coQuyenXem;

            // Thông tin người lập báo cáo
            txtNguoiLap.Enabled = coQuyenXem;

            // Bảng và thông tin thống kê chỉ để xem
            dgvTinhTrangPhong.ReadOnly = true;
        }
        private void frmThongKePhong_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            KhoiTaoComboBox();
            HienThiDanhSachPhong();
            ThongKeTongQuan();
        }
        private void KhoiTaoComboBox()
        {
            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                // 1. Khởi tạo ComboBox loại phòng
                cboLoaiPhong.Items.Clear();
                cboLoaiPhong.Items.Add("Tất cả");

                var danhSachLoaiPhong = db.LoaiPhongs
                    .Select(lp => lp.TenLoaiPhong)
                    .ToList();

                foreach (var tenLoai in danhSachLoaiPhong)
                {
                    cboLoaiPhong.Items.Add(tenLoai);
                }

                cboLoaiPhong.SelectedIndex = 0;

                // 2. Khởi tạo ComboBox trạng thái
                cboTrangThai.Items.Clear();
                cboTrangThai.Items.Add("Tất cả");

                var danhSachTrangThai = db.Phongs
                    .Select(p => p.TrangThai)
                    .Distinct()
                    .ToList();

                foreach (var trangThai in danhSachTrangThai)
                {
                    cboTrangThai.Items.Add(trangThai);
                }

                cboTrangThai.SelectedIndex = 0;

                
            }
        }
        private void HienThiDanhSachPhong()
        {
            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                var danhSachPhong = (
                    from p in db.Phongs
                    join lp in db.LoaiPhongs
                        on p.MaLoaiPhong equals lp.MaLoaiPhong
                    select new
                    {
                        p.MaPhong,
                        p.TenPhong,
                        lp.TenLoaiPhong,
                        p.TrangThai
                    }).ToList();

                if (cboLoaiPhong.Text != "Tất cả")
                {
                    danhSachPhong = danhSachPhong
                        .Where(p => p.TenLoaiPhong == cboLoaiPhong.Text)
                        .ToList();
                }

                if (cboTrangThai.Text != "Tất cả")
                {
                    danhSachPhong = danhSachPhong
                        .Where(p => p.TrangThai == cboTrangThai.Text)
                        .ToList();
                }

                dgvTinhTrangPhong.DataSource = danhSachPhong;

                dgvTinhTrangPhong.Columns["MaPhong"].HeaderText = "Mã phòng";
                dgvTinhTrangPhong.Columns["TenPhong"].HeaderText = "Tên phòng";
                dgvTinhTrangPhong.Columns["TenLoaiPhong"].HeaderText = "Loại phòng";
                dgvTinhTrangPhong.Columns["TrangThai"].HeaderText = "Tình trạng";
            }
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "REPORT_ROOM"))
            {
                MessageBox.Show("Bạn không có quyền thống kê tình trạng phòng.");
                return;
            }
            HienThiDanhSachPhong();
            ThongKeTongQuan();
        }
        private void ThongKeTongQuan()
        {
            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                var danhSachPhong = (from p in db.Phongs
                                     join lp in db.LoaiPhongs
                                     on p.MaLoaiPhong equals lp.MaLoaiPhong
                                     select new
                                     {
                                         p.MaPhong,
                                         p.TrangThai,
                                         LoaiPhong = lp.TenLoaiPhong
                                     }).ToList();

                // Lọc theo loại phòng
                if (cboLoaiPhong.Text != "Tất cả")
                {
                    danhSachPhong = danhSachPhong
                        .Where(p => p.LoaiPhong == cboLoaiPhong.Text)
                        .ToList();
                }

                int tongPhong = danhSachPhong.Count();

                int phongTrong = danhSachPhong.Count(p =>
                    p.TrangThai == "Trống");

                int dangSuDung = danhSachPhong.Count(p =>
                    p.TrangThai == "Đang sử dụng");

                int choDonDep = danhSachPhong.Count(p =>
                    p.TrangThai == "Chờ dọn dẹp");

                int baoTri = danhSachPhong.Count(p =>
                    p.TrangThai == "Bảo trì");

                double congSuat = tongPhong > 0
                    ? (double)dangSuDung / tongPhong * 100
                    : 0;

                // Hiển thị kết quả lên Label
                lblTongPhong.Text = "Tổng số phòng: " + tongPhong;
                lblPhongTrong.Text = "Phòng trống: " + phongTrong;
                lblDangSuDung.Text = "Đang sử dụng: " + dangSuDung;
                lblChoDonDep.Text = "Chờ dọn dẹp: " + choDonDep;
                lblBaoTri.Text = "Bảo trì: " + baoTri;
                lblCongSuat.Text = "Công suất phòng: " +
                                    congSuat.ToString("0.00") + "%";
            }
        }

        private void lblTongPhong_Click(object sender, EventArgs e)
        {

        }

        private void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "REPORT_ROOM"))
            {
                MessageBox.Show("Bạn không có quyền xuất báo cáo tình trạng phòng.");
                return;
            }
            // 1. Kiểm tra tên người lập
            string nguoiLap = txtNguoiLap.Text.Trim();

            if (string.IsNullOrEmpty(nguoiLap))
            {
                MessageBox.Show("Vui lòng nhập tên người lập báo cáo!");
                txtNguoiLap.Focus();
                return;
            }

            DataTable dtTongQuan = new DataTable();
            DataTable dtChiTiet = new DataTable();

            using (ResortManagementDBEntities db = new ResortManagementDBEntities())
            {
                // 2. Lấy danh sách phòng
                var danhSachPhong = (
                    from p in db.Phongs
                    join lp in db.LoaiPhongs
                        on p.MaLoaiPhong equals lp.MaLoaiPhong
                    select new
                    {
                        p.MaPhong,
                        p.TenPhong,
                        TenLoaiPhong = lp.TenLoaiPhong,
                        p.TrangThai
                    }).ToList();

                // 3. Lọc theo loại phòng được chọn
                if (cboLoaiPhong.Text != "Tất cả")
                {
                    danhSachPhong = danhSachPhong
                        .Where(p => p.TenLoaiPhong == cboLoaiPhong.Text)
                        .ToList();
                }

                // 4. Tạo cấu trúc bảng tổng quan
                dtTongQuan.Columns.Add("ThoiDiemThongKe", typeof(string));
                dtTongQuan.Columns.Add("NgayLap", typeof(string));
                dtTongQuan.Columns.Add("NguoiLap", typeof(string));
                dtTongQuan.Columns.Add("LoaiPhong", typeof(string));
                dtTongQuan.Columns.Add("TrangThaiLoc", typeof(string));
                dtTongQuan.Columns.Add("TongPhong", typeof(int));
                dtTongQuan.Columns.Add("PhongTrong", typeof(int));
                dtTongQuan.Columns.Add("DangSuDung", typeof(int));
                dtTongQuan.Columns.Add("ChoDonDep", typeof(int));
                dtTongQuan.Columns.Add("BaoTri", typeof(int));
                dtTongQuan.Columns.Add("CongSuat", typeof(string));

                // 5. Nhóm và thống kê theo từng loại phòng
                var danhSachThongKe = danhSachPhong
                    .GroupBy(p => p.TenLoaiPhong)
                    .Select(g => new
                    {
                        LoaiPhong = g.Key,
                        TongPhong = g.Count(),
                        PhongTrong = g.Count(p => p.TrangThai == "Trống"),
                        DangSuDung = g.Count(p => p.TrangThai == "Đang sử dụng"),
                        ChoDonDep = g.Count(p => p.TrangThai == "Chờ dọn dẹp"),
                        BaoTri = g.Count(p => p.TrangThai == "Bảo trì")
                    })
                    .ToList();

                // 6. Thêm dữ liệu từng loại phòng vào bảng tổng quan
                foreach (var item in danhSachThongKe)
                {
                    double congSuat = item.TongPhong > 0
                        ? (double)item.DangSuDung / item.TongPhong * 100
                        : 0;

                    dtTongQuan.Rows.Add(
                        DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                        DateTime.Now.ToString("dd/MM/yyyy"),
                        nguoiLap,
                        item.LoaiPhong,
                        cboTrangThai.Text,
                        item.TongPhong,
                        item.PhongTrong,
                        item.DangSuDung,
                        item.ChoDonDep,
                        item.BaoTri,
                        congSuat.ToString("0.00") + "%"
                    );
                }

                // 7. Thêm dòng tổng cộng
                int tongPhong = danhSachPhong.Count();
                int phongTrong = danhSachPhong.Count(p => p.TrangThai == "Trống");
                int dangSuDung = danhSachPhong.Count(p => p.TrangThai == "Đang sử dụng");
                int choDonDep = danhSachPhong.Count(p => p.TrangThai == "Chờ dọn dẹp");
                int baoTri = danhSachPhong.Count(p => p.TrangThai == "Bảo trì");

                double congSuatTong = tongPhong > 0
                    ? (double)dangSuDung / tongPhong * 100
                    : 0;

                dtTongQuan.Rows.Add(
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                    DateTime.Now.ToString("dd/MM/yyyy"),
                    nguoiLap,
                    "TỔNG CỘNG",
                    cboTrangThai.Text,
                    tongPhong,
                    phongTrong,
                    dangSuDung,
                    choDonDep,
                    baoTri,
                    congSuatTong.ToString("0.00") + "%"
                );

                // 8. Lọc danh sách phòng theo trạng thái
                var danhSachChiTiet = danhSachPhong;

                if (cboTrangThai.Text != "Tất cả")
                {
                    danhSachChiTiet = danhSachChiTiet
                        .Where(p => p.TrangThai == cboTrangThai.Text)
                        .ToList();
                }

                // 9. Tạo bảng chi tiết
                dtChiTiet.Columns.Add("MaPhong", typeof(string));
                dtChiTiet.Columns.Add("TenPhong", typeof(string));
                dtChiTiet.Columns.Add("TenLoaiPhong", typeof(string));
                dtChiTiet.Columns.Add("TrangThai", typeof(string));

                foreach (var p in danhSachChiTiet)
                {
                    dtChiTiet.Rows.Add(
                        p.MaPhong,
                        p.TenPhong,
                        p.TenLoaiPhong,
                        p.TrangThai
                    );
                }
            }

            // 10. Mở Form báo cáo
            frmBaoCaoTinhTrangPhong frm =
                new frmBaoCaoTinhTrangPhong(dtTongQuan, dtChiTiet);

            frm.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
