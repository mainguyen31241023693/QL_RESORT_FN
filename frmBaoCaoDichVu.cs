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
    public partial class frmBaoCaoDichVu : Form
    {
        private ReportViewer reportViewer1;

        // Dữ liệu thống kê nhận từ form thống kê
        private List<ThongKeDichVu> duLieuBaoCao;

        // Các thông tin lọc báo cáo
        private DateTime tuNgay;
        private DateTime denNgay;
        private string tenLoaiDichVu;

        // Constructor nhận dữ liệu từ frmThongKeDichVu
        public frmBaoCaoDichVu(
            List<ThongKeDichVu> duLieu,
            DateTime ngayBatDau,
            DateTime ngayKetThuc,
            string loaiDichVu)
        {
            InitializeComponent();

            duLieuBaoCao = duLieu;
            tuNgay = ngayBatDau;
            denNgay = ngayKetThuc;
            tenLoaiDichVu = loaiDichVu;

            // Khởi tạo ReportViewer bằng code
            reportViewer1 = new ReportViewer();
            reportViewer1.Dock = DockStyle.Fill;

            this.Controls.Add(reportViewer1);
        }

        private void frmBaoCaoDichVu_Load(object sender, EventArgs e)
        {
            try
            {
                reportViewer1.ProcessingMode = ProcessingMode.Local;

                reportViewer1.LocalReport.ReportEmbeddedResource =
                    "QL_RESORT.rptSuDungDichVu.rdlc";

                reportViewer1.LocalReport.DataSources.Clear();

                ReportDataSource rds = new ReportDataSource(
                    "dsThongKeDichVu",
                    duLieuBaoCao
                );

                reportViewer1.LocalReport.DataSources.Add(rds);

                ReportParameter[] parameters =
                {
                    new ReportParameter("pTuNgay", tuNgay.ToString("yyyy-MM-dd")),
                    new ReportParameter("pDenNgay", denNgay.ToString("yyyy-MM-dd")),
                    new ReportParameter("pLoaiDichVu", tenLoaiDichVu)
                };

                reportViewer1.LocalReport.SetParameters(parameters);

                reportViewer1.ZoomMode = ZoomMode.PageWidth; //điều chỉnh size
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Chi tiết lỗi báo cáo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
