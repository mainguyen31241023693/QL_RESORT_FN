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
    public partial class frmThongKeDichVu : Form
    {
        private int _maVaiTro;
        //lưu dữ liệu thống kê để truyền sang báo cáo rdlc
        private List<ThongKeDichVu> dsThongKeDichVu = new List<ThongKeDichVu>();
        public frmThongKeDichVu(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }

        private void ApDungPhanQuyen()
        {
            bool coQuyenXem = KiemTraPhanQuyen.CoQuyenXem(
                _maVaiTro, "REPORT_SERVICE");

            // Bộ lọc thống kê
            dtpTuNgay.Enabled = coQuyenXem;
            dtpDenNgay.Enabled = coQuyenXem;
            cboLoaiDichVu.Enabled = coQuyenXem;

            // Các nút chức năng
            btnThongKe.Enabled = coQuyenXem;
            btnLamMoi.Enabled = coQuyenXem;
            btnXemBaoCao.Enabled = coQuyenXem;

            // Bảng dữ liệu chỉ cho phép xem
            dgvThongKeDichVu.ReadOnly = true;
        }
        private void frmThongKeDichVu_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "REPORT_SERVICE"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng thống kê dịch vụ.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                this.Close();
                return;
            }
            dtpTuNgay.Value = DateTime.Today.AddMonths(-1);
            dtpDenNgay.Value = DateTime.Today;

            LoadLoaiDichVu();
            LoadThongKeDichVu();
        }
        //load danh sách loại dịch vụ vào combo box
        private void LoadLoaiDichVu()
        {
            using (var db = new ResortManagementDBEntities())
            {
                DataTable dt = new DataTable();

                dt.Columns.Add("MaLoaiDichVu", typeof(int));
                dt.Columns.Add("TenLoaiDichVu", typeof(string));

                dt.Rows.Add(0, "Tất cả dịch vụ");

                var dsLoai = db.LoaiDichVus
                    .Select(ldv => new
                    {
                        ldv.MaLoaiDichVu,
                        ldv.TenLoaiDichVu
                    })
                    .ToList();

                foreach(var item in dsLoai)
                {
                    dt.Rows.Add(
                        item.MaLoaiDichVu,
                        item.TenLoaiDichVu
                        );
                }

                cboLoaiDichVu.DataSource = dt;
                cboLoaiDichVu.DisplayMember = "TenLoaiDichVu";
                cboLoaiDichVu.ValueMember = "MaLoaiDichVu";
                cboLoaiDichVu.SelectedIndex = 0;
            }
        }

        //thống kê dịch vụ theo điều kiện lọc

        private void LoadThongKeDichVu()
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date;

                if (tuNgay > denNgay)
                {
                    MessageBox.Show(
                        "Từ ngày không được lớn hơn đến ngày!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                int maLoaiDichVu =
                    Convert.ToInt32(cboLoaiDichVu.SelectedValue);

                // Ngày kết thúc + 1 để lấy toàn bộ dữ liệu trong ngày được chọn
                DateTime denNgayTiepTheo = denNgay.AddDays(1);

                using (var db = new ResortManagementDBEntities())
                {
                    dsThongKeDichVu = (
                        from sddv in db.SuDungDichVus
                        join dv in db.DichVus
                            on sddv.MaDichVu equals dv.MaDichVu
                        join ldv in db.LoaiDichVus
                            on dv.MaLoaiDichVu equals ldv.MaLoaiDichVu

                        where sddv.NgaySuDung >= tuNgay
                            && sddv.NgaySuDung < denNgayTiepTheo
                            && (maLoaiDichVu == 0 ||
                                ldv.MaLoaiDichVu == maLoaiDichVu)

                        group sddv by new
                        {
                            dv.MaDichVu,
                            dv.TenDichVu,
                            ldv.TenLoaiDichVu
                        }
                        into nhom

                        select new ThongKeDichVu
                        {
                            MaDichVu = nhom.Key.MaDichVu,
                            TenDichVu = nhom.Key.TenDichVu,
                            TenLoaiDichVu = nhom.Key.TenLoaiDichVu,

                            SoLuotSuDung = nhom.Count(),

                            TongSoLuong = nhom.Sum(x => x.SoLuong),

                            DoanhThu = nhom.Sum(x =>
                                x.SoLuong * x.DonGiaTaiThoiDiemSuDung)
                        }
                    )
                    .OrderByDescending(x => x.DoanhThu)
                    .ToList();

                    // Hiển thị dữ liệu trên DataGridView
                    dgvThongKeDichVu.DataSource = dsThongKeDichVu;

                    // Tính tổng các chỉ số
                    int tongLuot = dsThongKeDichVu.Sum(x => x.SoLuotSuDung);

                    int tongSoLuong = dsThongKeDichVu.Sum(x => x.TongSoLuong);

                    decimal tongDoanhThu = dsThongKeDichVu.Sum(x => x.DoanhThu);

                    // Hiển thị lên các Label tổng quan
                    lblTongLuot.Text = tongLuot.ToString("N0");
                    lblTongSoLuong.Text = tongSoLuong.ToString("N0");
                    lblTongDoanhThu.Text = tongDoanhThu.ToString("N0") + " VNĐ";
                }

                // Định dạng DataGridView
                DinhDangDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi thống kê dịch vụ: " + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        //định dạng dgv
        private void DinhDangDataGridView()
        {
            dgvThongKeDichVu.AutoGenerateColumns = true;

            if (dgvThongKeDichVu.Columns.Count == 0)
                return;

            dgvThongKeDichVu.Columns["MaDichVu"].HeaderText = "Mã dịch vụ";
            dgvThongKeDichVu.Columns["TenDichVu"].HeaderText = "Tên dịch vụ";
            dgvThongKeDichVu.Columns["TenLoaiDichVu"].HeaderText = "Loại dịch vụ";
            dgvThongKeDichVu.Columns["SoLuotSuDung"].HeaderText = "Số lượt sử dụng";
            dgvThongKeDichVu.Columns["TongSoLuong"].HeaderText = "Tổng số lượng";
            dgvThongKeDichVu.Columns["DoanhThu"].HeaderText = "Doanh Thu (VNĐ)";
            //định dạng số tiền
            dgvThongKeDichVu.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";
            //căn phải
            dgvThongKeDichVu.Columns["TongSoLuong"]
                .DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;

            dgvThongKeDichVu.Columns["DoanhThu"]
                .DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgvThongKeDichVu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "REPORT_SERVICE"))
            {
                MessageBox.Show("Bạn không có quyền thống kê dịch vụ.");
                return;
            }
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show(
                    "Từ ngày không được lớn hơn đến ngày!",
                    "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning );

                dtpTuNgay.Focus();
                return;
            }

            LoadThongKeDichVu();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "REPORT_SERVICE"))
            {
                MessageBox.Show("Bạn không có quyền sử dụng chức năng này.");
                return;
            }
            dtpTuNgay.Value = DateTime.Today.AddMonths(-1);
            dtpDenNgay.Value = DateTime.Today;

            if (cboLoaiDichVu.Items.Count > 0)
                cboLoaiDichVu.SelectedIndex = 0;

            LoadThongKeDichVu() ;
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "REPORT_SERVICE"))
            {
                MessageBox.Show("Bạn không có quyền xem báo cáo dịch vụ.");
                return;
            }
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date
)
            {
                MessageBox.Show("Từ ngày không được lớn hơn đến ngày!"
        ,
                    "Thông báo"
        ,
                    MessageBoxButtons.OK
        ,
                    MessageBoxIcon.Warning
        );
                return
        ;
            }

            string tenLoaiDichVu = cboLoaiDichVu.Text
        ;

            frmBaoCaoDichVu frm = new frmBaoCaoDichVu
        (
                dsThongKeDichVu
        ,
                dtpTuNgay.Value.Date
        ,
                dtpDenNgay.Value.Date
        ,
                tenLoaiDichVu
            );

            frm.ShowDialog
        ();
        }
    }
}
