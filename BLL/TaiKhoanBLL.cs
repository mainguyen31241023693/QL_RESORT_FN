using QL_RESORT.DAL;
using QL_RESORT.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_RESORT.BLL
{
    public class TaiKhoanBLL
    {
        private TaiKhoanDAL dal = new TaiKhoanDAL();

        public DataTable LayDanhSach(string tuKhoa)
        {
            return dal.LayDanhSach(tuKhoa);
        }

        public DataTable LayNhanVien()
        {
            return dal.LayNhanVien();
        }

        public DataTable LayVaiTro()
        {
            return dal.LayVaiTro();
        }

        public string Them(TaiKhoanDTO tk, string matKhau)
        {
            tk.TenDangNhap = (tk.TenDangNhap ?? "").Trim();

            if (tk.TenDangNhap == "")
                return "Vui lòng nhập tên đăng nhập!";

            if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 6)
                return "Mật khẩu phải có ít nhất 6 ký tự!";

            if (dal.TrungTenDangNhap(tk.TenDangNhap, 0))
                return "Tên đăng nhập đã tồn tại!";

            if (dal.NhanVienDaCoTaiKhoan(tk.MaNhanVien, 0))
                return "Nhân viên này đã có tài khoản!";

            tk.MatKhauHash = PasswordHelper.Hash(matKhau); // mã hóa trước khi lưu
            dal.Them(tk);
            return "";
        }

        // matKhauMoi để trống = giữ mật khẩu cũ
        public string Sua(TaiKhoanDTO tk, string matKhauMoi)
        {
            tk.TenDangNhap = (tk.TenDangNhap ?? "").Trim();

            if (tk.TenDangNhap == "")
                return "Vui lòng nhập tên đăng nhập!";

            if (!string.IsNullOrEmpty(matKhauMoi) && matKhauMoi.Length < 6)
                return "Mật khẩu mới phải có ít nhất 6 ký tự!";

            if (dal.TrungTenDangNhap(tk.TenDangNhap, tk.MaTaiKhoan))
                return "Tên đăng nhập đã tồn tại!";

            if (dal.NhanVienDaCoTaiKhoan(tk.MaNhanVien, tk.MaTaiKhoan))
                return "Nhân viên này đã có tài khoản khác!";

            if (!string.IsNullOrEmpty(matKhauMoi))
                tk.MatKhauHash = PasswordHelper.Hash(matKhauMoi);
            else
                tk.MatKhauHash = null; // DAL sẽ không cập nhật cột mật khẩu

            if (dal.Sua(tk) == 0)
                return "Không tìm thấy tài khoản!";
            return "";
        }

        public string Xoa(int maTaiKhoan)
        {
            if (dal.Xoa(maTaiKhoan) == 0)
                return "Không tìm thấy tài khoản!";
            return "";
        }
    }
}
