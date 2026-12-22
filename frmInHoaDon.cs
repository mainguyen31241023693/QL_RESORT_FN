using Microsoft.Reporting.WinForms;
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
    public partial class frmInHoaDon : Form
    {
        private int maHoaDon;
        public frmInHoaDon(int maHD)
        {
            InitializeComponent();
            maHoaDon = maHD;
        }

        private void frmInHoaDon_Load(object sender, EventArgs e)
        {
            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    // Nối các bảng: HoaDon, ChiTietHoaDon, LuuTru, ChiTietDatPhong,
                    // DatPhong, KhachHang, Phong, NhanVien
                    var query = (from hd in db.HoaDons
                                 join cthd in db.ChiTietHoaDons on hd.MaHoaDon equals cthd.MaHoaDon
                                 join lt in db.LuuTrus on hd.MaLuuTru equals lt.MaLuuTru
                                 join ct in db.ChiTietDatPhongs on lt.MaChiTietDatPhong equals ct.MaChiTietDatPhong
                                 join dp in db.DatPhongs on ct.MaDatPhong equals dp.MaDatPhong
                                 join kh in db.KhachHangs on dp.MaKhachHang equals kh.MaKhachHang
                                 join p in db.Phongs on ct.MaPhong equals p.MaPhong
                                 join nv in db.NhanViens on hd.MaNhanVien equals nv.MaNhanVien
                                 where hd.MaHoaDon == maHoaDon
                                 orderby cthd.LoaiHangMuc descending, cthd.MaChiTietHoaDon
                                 select new
                                 {
                                     MaHoaDon = hd.MaHoaDon,
                                     NgayLap = hd.NgayLap,
                                     KhachHang = kh.HoTen,
                                     Phong = p.TenPhong,
                                     NhanVienLap = nv.HoTen,
                                     TrangThai = hd.TrangThai,
                                     TenHangMuc = cthd.TenHangMuc,
                                     SoLuong = cthd.SoLuong,
                                     DonGia = cthd.DonGia,
                                     ThanhTien = cthd.SoLuong * cthd.DonGia,
                                     TongTienHang = hd.TongTien + hd.GiamGia,   // TongTien đã trừ giảm giá
                                     GiamGia = hd.GiamGia,
                                     TongTien = hd.TongTien
                                 }).ToList();

                    if (query.Count == 0)
                    {
                        MessageBox.Show("Không tìm thấy dữ liệu của hóa đơn này!");
                        this.Close();
                        return;
                    }

                    // Tên file .rdlc phải đúng: <namespace>.<tên file>.rdlc
                    rvHoaDon.LocalReport.ReportEmbeddedResource = "QL_RESORT.rptHoaDon.rdlc";
                    rvHoaDon.LocalReport.DataSources.Clear();

                    // Tên dataset phải đúng như trong tab Report Data
                    rvHoaDon.LocalReport.DataSources.Add(new ReportDataSource("dsHoaDon", query));

                    rvHoaDon.RefreshReport();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo báo cáo: " + ex.GetBaseException().Message);
            }
        }

        private void rvHoaDon_Load(object sender, EventArgs e)
        {

        }
    }
}
