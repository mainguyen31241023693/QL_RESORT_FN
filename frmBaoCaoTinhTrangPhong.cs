using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_RESORT
{
    public partial class frmBaoCaoTinhTrangPhong : Form
    {
        private DataTable dtTongQuan;
        private DataTable dtChiTiet;

        public frmBaoCaoTinhTrangPhong(
            DataTable tongQuan,
            DataTable chiTiet)
        {
            InitializeComponent();

            dtTongQuan = tongQuan;
            dtChiTiet = chiTiet;
        }


        private void frmBaoCaoTinhTrangPhong_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Nhúng trực tiếp file report (Nếu bạn để file trong thư mục con tên BaoCao thì sửa thành "QL_RESORT.BaoCao.ReportTinhTrangPhong.rdlc")
                reportViewerTinhTrangPhong.LocalReport.ReportEmbeddedResource = "QL_RESORT.ReportTinhTrangPhong.rdlc";

                // 2. Xóa nguồn dữ liệu cũ
                reportViewerTinhTrangPhong.LocalReport.DataSources.Clear();

                // 3. Truyền dữ liệu (LƯU Ý: Tham số đầu tiên phải trùng khít với tên Dataset trong file .rdlc)
                ReportDataSource rdsTongQuan = new ReportDataSource("DataSetTongQuan", dtTongQuan);
                ReportDataSource rdsChiTiet = new ReportDataSource("DataSetChiTiet", dtChiTiet);

                reportViewerTinhTrangPhong.LocalReport.DataSources.Add(rdsTongQuan);
                reportViewerTinhTrangPhong.LocalReport.DataSources.Add(rdsChiTiet);

                // 4. Cấu hình hiển thị
                reportViewerTinhTrangPhong.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewerTinhTrangPhong.ZoomMode = ZoomMode.PageWidth;

                reportViewerTinhTrangPhong.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị báo cáo: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
