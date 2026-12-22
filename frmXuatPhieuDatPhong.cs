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
    public partial class frmXuatPhieuDatPhong : Form
    {
        private int maDatPhong;
        public frmXuatPhieuDatPhong(int maDP)
        {
            InitializeComponent();
            maDatPhong = maDP;
        }

        private void frmXuatPhieuDatPhong_Load(object sender, EventArgs e)
        {
            LoadReport();
            this.reportViewerPhieuDatPhong.RefreshReport();
        }
        private void LoadReport()
        {
            using (var db = new ResortManagementDBEntities())
            {
                var danhSach = (from dp in db.DatPhongs
                                join ct in db.ChiTietDatPhongs
                                    on dp.MaDatPhong equals ct.MaDatPhong
                                join kh in db.KhachHangs
                                    on dp.MaKhachHang equals kh.MaKhachHang
                                join nv in db.NhanViens
                                    on dp.MaNhanVien equals nv.MaNhanVien
                                join p in db.Phongs
                                    on ct.MaPhong equals p.MaPhong
                                where dp.MaDatPhong == maDatPhong
                                select new
                                {
                                    dp.MaDatPhong,
                                    dp.MaKhachHang,
                                    dp.MaNhanVien,

                                    TenKhachHang = kh.HoTen,
                                    SoDienThoai = kh.SoDienThoai,
                                    TenNhanVien = nv.HoTen,

                                    dp.NgayDat,
                                    dp.NgayNhanDuKien,
                                    dp.NgayTraDuKien,
                                    dp.TrangThai,

                                    ct.MaPhong,
                                    p.TenPhong,
                                    ct.SoNguoiO,
                                    ct.DonGiaThoaThuan
                                }).ToList();

                if (danhSach.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy thông tin đơn đặt phòng!");
                    this.Close();
                    return;
                }
                int soDem = (danhSach[0].NgayTraDuKien.Date
           - danhSach[0].NgayNhanDuKien.Date).Days;

                var danhSachBaoCao = (from x in danhSach
                                      select new
                                      {
                                          x.MaDatPhong,
                                          x.MaKhachHang,
                                          x.MaNhanVien,

                                          x.TenKhachHang,
                                          x.SoDienThoai,
                                          x.TenNhanVien,

                                          x.NgayDat,
                                          x.NgayNhanDuKien,
                                          x.NgayTraDuKien,
                                          x.TrangThai,

                                          x.MaPhong,
                                          x.TenPhong,
                                          x.SoNguoiO,
                                          x.DonGiaThoaThuan,
                                          SoDem = soDem,
                                          ThanhTien = x.DonGiaThoaThuan * soDem
                                      }).ToList();
                decimal tongTien = danhSachBaoCao.Sum(x => x.ThanhTien);
                var duLieuReport = (from x in danhSachBaoCao
                                    select new
                                    {
                                        x.MaDatPhong,
                                        x.MaKhachHang,
                                        x.MaNhanVien,
                                        x.TenKhachHang,
                                        x.SoDienThoai,
                                        x.TenNhanVien,
                                        x.NgayDat,
                                        x.NgayNhanDuKien,
                                        x.NgayTraDuKien,
                                        x.TrangThai,
                                        x.MaPhong,
                                        x.TenPhong,
                                        x.SoNguoiO,
                                        x.DonGiaThoaThuan,
                                        x.SoDem,
                                        x.ThanhTien,
                                        TongTienDuKien = tongTien
                                    }).ToList();
                reportViewerPhieuDatPhong.LocalReport.DataSources.Clear();
                ReportDataSource rds = new ReportDataSource(
                    "DataSetPhieuDatPhong",
                    duLieuReport
                );

                reportViewerPhieuDatPhong.LocalReport.DataSources.Add(rds);
                reportViewerPhieuDatPhong.LocalReport.ReportEmbeddedResource =
    "QL_RESORT.ReportPhieuDatPhong.rdlc";

                //reportViewerPhieuDatPhong.SetDisplayMode(DisplayMode.PrintLayout);
                //reportViewerPhieuDatPhong.ZoomMode = ZoomMode.PageWidth;

                reportViewerPhieuDatPhong.RefreshReport();
            }
        }
    }
}
