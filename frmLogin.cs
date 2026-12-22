using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_RESORT
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }
        private bool KiemTraMatKhau(string matKhauNhap,string matKhauHash)
        {
            try
            {
                // Tách chuỗi Hash thành 4 phần
                string[] parts = matKhauHash.Split('$');

                if (parts.Length != 4 ||
                    parts[0] != "PBKDF2-SHA1")
                {
                    return false;
                }

                // Lấy số vòng lặp
                int iterations = int.Parse(parts[1]);

                if (iterations <= 0 || iterations > 1000000)
                    return false;

                // Lấy Salt và Hash gốc
                byte[] salt =
                    Convert.FromBase64String(parts[2]);

                byte[] hashGoc =
                    Convert.FromBase64String(parts[3]);

                // Mã hóa mật khẩu người dùng vừa nhập
                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    matKhauNhap, salt, iterations))
                {
                    byte[] hashNhap =
                        pbkdf2.GetBytes(hashGoc.Length);

                    // So sánh hai chuỗi Hash
                    int difference = 0;

                    for (int i = 0; i < hashGoc.Length; i++)
                    {
                        difference |= hashNhap[i] ^ hashGoc[i];
                    }

                    return difference == 0;
                }
            }
            catch
            {
                return false;
            }
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // BƯỚC 1: Lấy thông tin người dùng nhập
            string tenDangNhap = txtUsername.Text.Trim();
            string matKhau = txtPassword.Text;

            // BƯỚC 2: Kiểm tra dữ liệu đầu vào
            if (tenDangNhap == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!");

                txtUsername.Focus();
                return;
            }

            if (matKhau == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!");

                txtPassword.Focus();
                return;
            }

            try
            {
                // Kết nối database
                using (var db = new ResortManagementDBEntities())
                {
                    // BƯỚC 3: Tìm tài khoản theo tên đăng nhập
                    TaiKhoan taiKhoan = db.TaiKhoans
                        .FirstOrDefault(x =>
                            x.TenDangNhap == tenDangNhap);

                    // Kiểm tra tài khoản có tồn tại không
                    if (taiKhoan == null)
                    {
                        MessageBox.Show(
                            "Tên đăng nhập hoặc mật khẩu không chính xác!");

                        txtPassword.Clear();
                        txtUsername.Focus();
                        return;
                    }

                    // BƯỚC 4: Kiểm tra mật khẩu
                    bool dungMatKhau = KiemTraMatKhau(
                        matKhau,
                        taiKhoan.MatKhauHash);

                    if (dungMatKhau == false)
                    {
                        MessageBox.Show(
                            "Tên đăng nhập hoặc mật khẩu không chính xác!");

                        txtPassword.Clear();
                        txtPassword.Focus();
                        return;
                    }

                    // BƯỚC 5: Kiểm tra trạng thái tài khoản
                    if (taiKhoan.TrangThai != "Hoạt động")
                    {
                        MessageBox.Show(
                            "Tài khoản hiện không hoạt động!");

                        return;
                    }

                    // BƯỚC 6: Tìm thông tin nhân viên
                    NhanVien nhanVien = db.NhanViens
                        .FirstOrDefault(x =>
                            x.MaNhanVien == taiKhoan.MaNhanVien);

                    // Kiểm tra nhân viên có tồn tại không
                    if (nhanVien == null)
                    {
                        MessageBox.Show(
                            "Không tìm thấy thông tin nhân viên!");

                        return;
                    }

                    // Kiểm tra trạng thái nhân viên
                    if (nhanVien.TrangThai != "Đang làm việc")
                    {
                        MessageBox.Show(
                            "Nhân viên hiện không còn làm việc!");

                        return;
                    }

                    // BƯỚC 7: Tìm thông tin vai trò
                    VaiTro vaiTro = db.VaiTroes
                        .FirstOrDefault(x =>
                            x.MaVaiTro == taiKhoan.MaVaiTro);

                    if (vaiTro == null)
                    {
                        MessageBox.Show(
                            "Tài khoản chưa được thiết lập vai trò!");

                        return;
                    }

                    // BƯỚC 8: Đăng nhập thành công
                    MessageBox.Show(
                        "Đăng nhập thành công!\nXin chào "
                        + nhanVien.HoTen);

                    // BƯỚC 9: Mở form chính và truyền thông tin
                    frmMain main = new frmMain(
                        taiKhoan.MaTaiKhoan,
                        nhanVien.MaNhanVien,
                        vaiTro.MaVaiTro,
                        nhanVien.HoTen,
                        vaiTro.TenVaiTro
                    );

                    main.FormClosed += (s, args) => this.Close();

                    main.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Đã xảy ra lỗi khi đăng nhập!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
   