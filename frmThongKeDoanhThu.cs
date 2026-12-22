using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace QL_RESORT
{
    public partial class frmThongKeDoanhThu : Form
    {
       
        private ReportViewer rpvDoanhThu;
        private int _maVaiTro;
        public frmThongKeDoanhThu(int maVaiTro)
        {
            InitializeComponent();

            // Tạo ReportViewer bằng code, đặt vào Panel
            rpvDoanhThu = new ReportViewer();
            rpvDoanhThu.Dock = DockStyle.Fill;
            pnlBaoCao.Controls.Add(rpvDoanhThu);
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem = KiemTraPhanQuyen.CoQuyenXem(
                _maVaiTro, "REPORT_REVENUE");

            // Bộ lọc thống kê
            dtpTuNgay.Enabled = coQuyenXem;
            dtpDenNgay.Enabled = coQuyenXem;
            cboNhomTheo.Enabled = coQuyenXem;

            // Các nút chức năng
            btnXemBaoCao.Enabled = coQuyenXem;
            btnLamMoi.Enabled = coQuyenXem;
        }
        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Format = DateTimePickerFormat.Short;

            // Mặc định: từ đầu năm đến hôm nay
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Today;

            cboNhomTheo.Items.Clear();
            cboNhomTheo.Items.Add("Theo ngày");
            cboNhomTheo.Items.Add("Theo tháng");
            cboNhomTheo.Items.Add("Theo năm");
            cboNhomTheo.Items.Add("Theo phương thức thanh toán");
            cboNhomTheo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhomTheo.SelectedIndex = 1;      // mặc định theo tháng
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "REPORT_REVENUE"))
            {
                MessageBox.Show("Bạn không có quyền xem báo cáo doanh thu.");
                return;
            }
            if (dtpDenNgay.Value.Date < dtpTuNgay.Value.Date)
            {
                MessageBox.Show("Đến ngày không được trước Từ ngày!");
                return;
            }

            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1);   // lấy hết cả ngày "Đến ngày"
            int nhom = cboNhomTheo.SelectedIndex;   // 0: ngày, 1: tháng, 2: năm, 3: phương thức

            using (var db = new ResortManagementDBEntities())
            {
                // Bước 1: lấy các khoản đã thu thành công, sắp theo thời gian
                var dsThu = db.ThanhToans
                    .Where(t => t.TrangThai == "Thành công"
                             && t.NgayThanhToan >= tuNgay
                             && t.NgayThanhToan < denNgay)
                    .OrderBy(t => t.NgayThanhToan)
                    .Select(t => new
                    {
                        t.NgayThanhToan,
                        t.PhuongThuc,
                        t.SoTien,
                        t.HoaDon.GiamGia,
                        TienPhong = t.HoaDon.ChiTietHoaDons
                            .Where(ct => ct.LoaiHangMuc == "Tiền phòng")
                            .Sum(ct => (decimal?)ct.ThanhTien) ?? 0,
                        TienDichVu = t.HoaDon.ChiTietHoaDons
                            .Where(ct => ct.LoaiHangMuc != "Tiền phòng")
                            .Sum(ct => (decimal?)ct.ThanhTien) ?? 0
                    })
                    .ToList();

                // Bước 2: gom theo kỳ, mỗi nhóm thành 1 dòng báo cáo
                var query = dsThu
                    .GroupBy(x => LayKy(x.NgayThanhToan, x.PhuongThuc, nhom))
                    .Select(g => new
                    {
                        Ky = g.Key,
                        SoHoaDon = g.Count(),
                        TienPhong = g.Sum(x => x.TienPhong),
                        TienDichVu = g.Sum(x => x.TienDichVu),
                        GiamGia = g.Sum(x => x.GiamGia),
                        DoanhThu = g.Sum(x => x.SoTien)
                    })
                    .ToList();

                if (query.Count == 0)
                {
                    MessageBox.Show("Không có doanh thu trong khoảng thời gian này!");
                }

                // Bước 3: chuẩn bị 2 tham số cho report
                string[] dsTenCot = { "Ngày", "Tháng", "Năm", "Phương thức" };

                string moTa = "Từ " + tuNgay.ToString("dd/MM/yyyy")
                    + " đến " + dtpDenNgay.Value.ToString("dd/MM/yyyy")
                    + " - Nhóm " + cboNhomTheo.Text.ToLower();

                // Bước 4: đưa dữ liệu vào report và hiển thị
                rpvDoanhThu.LocalReport.ReportEmbeddedResource = "QL_RESORT.rptDoanhThu.rdlc";

                rpvDoanhThu.LocalReport.DataSources.Clear();
                rpvDoanhThu.LocalReport.DataSources.Add(
                    new ReportDataSource("DoanhThuDataSet", query));

                rpvDoanhThu.LocalReport.SetParameters(new ReportParameter[]
                {
                    new ReportParameter("MoTaBoLoc", moTa),
                    new ReportParameter("TenCotNhom", dsTenCot[nhom])
                });

                rpvDoanhThu.SetDisplayMode(DisplayMode.PrintLayout);
                rpvDoanhThu.ZoomMode = ZoomMode.PageWidth;
                rpvDoanhThu.RefreshReport();
            }
        }
        private string LayKy(DateTime ngay, string phuongThuc, int nhom)
        {
            switch (nhom)
            {
                case 0: return ngay.ToString("dd/MM/yyyy");
                case 1: return ngay.ToString("MM/yyyy");
                case 2: return ngay.ToString("yyyy");
                default: return phuongThuc;
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "REPORT_REVENUE"))
            {
                MessageBox.Show("Bạn không có quyền sử dụng chức năng này.");
                return;
            }
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Today;
            cboNhomTheo.SelectedIndex = 1;

            rpvDoanhThu.Reset();     // xóa báo cáo đang hiển thị
        }
    }
}
