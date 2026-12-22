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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        public int MaTaiKhoan { get; set; }
        public int MaNhanVien { get; set; }
        public int MaVaiTro { get; set; }
        public string HoTenNhanVien { get; set; }
        public string TenVaiTro { get; set; }
        public frmMain(
            int maTaiKhoan,
            int maNhanVien,
            int maVaiTro,
            string hoTen,
            string tenVaiTro)
        {
            InitializeComponent();
            MaTaiKhoan = maTaiKhoan;
            MaNhanVien = maNhanVien;
            MaVaiTro = maVaiTro;
            HoTenNhanVien = hoTen;
            TenVaiTro = tenVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            // 1. Phân quyền Loại phòng
            btnLoaiPhong.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "ROOM_TYPE");
            // 2. Phân quyền Phòng
            btnPhong.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "ROOM");
            // 3. Phân quyền Loại Dịch Vụ
            btnLoaiDichVu.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "SERVICE_TYPE");
            // 4 . Phân quyền Dịch Vụ
            btnDichVu.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "SERVICE");
            // 5. Phân quyền Khách Hàng
            btnKhachHang.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "CUSTOMER");
            // 6. Phân quyền Đặt phòng
            btnDatPhong.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "BOOKING");
            // 7. Phân quyền Tra cứu phòng
            btnTraCuuPhong.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "ROOM_LOOKUP");
            // 8. Phân quyền Check-in
            btnCheckIn.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "CHECKIN");
            // 9. Phân quyền Check-out
            btnCheckOut.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "CHECKOUT");
            // 10. Phân quyền Lịch sử lưu trú
            btnLichSuLuuTru.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "STAY_HISTORY");
            // 11. Phân quyền Sử dụng dịch vụ
            btnSuDungDichVu.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "SERVICE_USAGE");
            // 12. Phân quyền Hóa đơn
            btnHoaDon.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "INVOICE");
            // 13. Phân quyền Thanh toán
            btnThanhToan.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "PAYMENT");
            // 14. Phân quyền Thống kê doanh thu
            btnThongKeDoanhThu.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "REPORT_REVENUE");
            // 15. Phân quyền Thống kê phòng
            btnThongKePhong.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "REPORT_ROOM");
            // 16. Phân quyền Thống kê dịch vụ
            btnThongKeDichVu.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "REPORT_SERVICE");
            // 17. Phân quyền Nhân viên
            btnNhanVien.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "EMPLOYEE");
            // 18. Phân quyền Tài khoản
            btnTaiKhoan.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "ACCOUNT");
            // 19. Phân quyền Phân quyền
            btnPhanQuyen.Visible =
                KiemTraPhanQuyen.CoQuyenXem(
                    MaVaiTro, "ROLE_PERMISSION");
        }
        private Form currentForm;
        private Button btnDangChon = null;
        private void DoiMauMenu(Button btn)
        {
            // Trả màu nút cũ
            if (btnDangChon != null)
            {
                btnDangChon.BackColor = Color.FromArgb(23, 61, 53);
                btnDangChon.ForeColor = Color.White;
            }

            // Đổi màu nút mới
            btn.BackColor = Color.FromArgb(51, 83, 67);
            btn.ForeColor = Color.White;

            btnDangChon = btn;
        }
        private void OpenChildForm(Form childForm)
        {
            // Đóng Form con đang mở
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm.Dispose();
            }
            // Lưu Form con hiện tại
            currentForm = childForm;
            // Thiết lập Form con
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            // Hiển thị trong pnlContent
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            childForm.Show();
            lblTieuDe.Text = LayTenChucNang(childForm);
        }
        private string LayTenChucNang(Form form)
        {
            switch (form.GetType().Name)
            {
                case "frmPhong":
                    return "Quản lý phòng";

                case "frmLoaiPhong":
                    return "Quản lý loại phòng";

                case "frmLoaiDichVu":
                    return "Quản lý loại dịch vụ";

                case "frmDichVu":
                    return "Quản lý dịch vụ";

                case "frmKhachHang":
                    return "Quản lý khách hàng";

                case "frmDatPhong":
                    return "Quản lý đặt phòng";

                case "frmTraCuuPhong":
                    return "Tra cứu phòng";

                case "frmCheckIn":
                    return "Quản lý nhận phòng";

                case "frmCheckOut":
                    return "Quản lý trả phòng";

                case "frmLichSuLuuTru":
                    return "Lịch sử lưu trú";

                case "frmSuDungDichVu":
                    return "Quản lý sử dụng dịch vụ";

                case "frmHoaDon":
                    return "Quản lý hóa đơn";

                case "frmThanhToan":
                    return "Thanh toán";

                case "frmNhanVien":
                    return "Quản lý nhân viên";

                case "frmTaiKhoan":
                    return "Quản lý tài khoản";

                case "frmPhanQuyen":
                    return "Quản lý phân quyền";

                case "frmThongKeDoanhThu":
                    return "Thống kê doanh thu";

                case "frmThongKePhong":
                    return "Thống kê phòng";

                case "frmThongKeDichVu":
                    return "Thống kê dịch vụ";

                default:
                    return "Tổng quan";
            }
        }
        private void btnLoaiPhong_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "ROOM_TYPE"))
            {
                MessageBox.Show("Bạn không có quyền truy cập!");
                return;
            }
            OpenChildForm(new frmLoaiPhong(MaVaiTro));
            DoiMauMenu((Button)sender);
        }
        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "CHECKIN"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng Check-in!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            OpenChildForm(new frmCheckIn(MaNhanVien, MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnPhong_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem( MaVaiTro, "ROOM"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng này!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            OpenChildForm(new frmPhong(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            lblHoTen.Text = HoTenNhanVien;
            lblVaiTro.Text = TenVaiTro;

            lblTieuDe.Text = "Tổng quan";
        }

        private void btnLoaiDichVu_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "SERVICE_TYPE"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng Loại dịch vụ!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            OpenChildForm(new frmLoaiDichVu(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnDatPhong_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "BOOKING"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng Đặt phòng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }
            OpenChildForm(new frmDatPhong(MaNhanVien,MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "CUSTOMER"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng Khách hàng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            OpenChildForm(new frmKhachHang(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnTraCuuPhong_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "ROOM_LOOKUP"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng Tra cứu phòng!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            OpenChildForm(new frmTraCuuPhong(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "CHECKOUT"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng Check-out!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            OpenChildForm(new frmCheckOut(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnLichSuLuuTru_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "STAY_HISTORY"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng Lịch sử lưu trú!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            OpenChildForm(new frmLichSuLuuTru(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnSuDungDichVu_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "SERVICE_USAGE"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng Sử dụng dịch vụ!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            OpenChildForm(new frmSuDungDichVu(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "INVOICE"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng Hóa đơn!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            OpenChildForm(new frmHoaDon(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "PAYMENT"))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng thanh toán!");
                return;
            }


            OpenChildForm(new frmThanhToan(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "EMPLOYEE"))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!");
                return;
            }

            OpenChildForm(new frmNhanVien(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "ACCOUNT"))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!");
                return;
            }

            OpenChildForm(new frmTaiKhoan(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnPhanQuyen_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "ROLE_PERMISSION"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng này.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            OpenChildForm(new frmPhanQuyen(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "REPORT_REVENUE"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng này.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            OpenChildForm(new frmThongKeDoanhThu(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnThongKePhong_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "REPORT_ROOM"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng này.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            OpenChildForm(new frmThongKePhong(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnThongKeDichVu_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "REPORT_SERVICE"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng này.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            OpenChildForm(new frmThongKeDichVu(MaVaiTro));
            DoiMauMenu((Button)sender);

        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Bạn có chắc chắn muốn đăng xuất không?",
        "Xác nhận đăng xuất",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (result == DialogResult.Yes)
            {
                this.Hide();

                frmLogin frm = new frmLogin();
                frm.ShowDialog();

                this.Close();
            }
        }

        private void btnDichVu_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(MaVaiTro, "SERVICE"))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!");
                return;
            }
            DoiMauMenu((Button)sender);
            OpenChildForm(new frmDichVu(MaVaiTro));
            DoiMauMenu((Button)sender);

        }
    }
}
