using QL_RESORT.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_RESORT.DAL
{
    public class TaiKhoanDAL
    {
        public DataTable LayDanhSach(string tuKhoa)
        {
            string sql = @"SELECT tk.MaTaiKhoan, tk.MaNhanVien, nv.HoTen,
                                  tk.MaVaiTro, vt.TenVaiTro, tk.TenDangNhap, tk.TrangThai
                           FROM TaiKhoan tk
                           JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                           JOIN VaiTro vt ON tk.MaVaiTro = vt.MaVaiTro
                           WHERE tk.TenDangNhap LIKE @kw
                              OR nv.HoTen LIKE @kw
                              OR tk.TrangThai LIKE @kw
                           ORDER BY tk.MaTaiKhoan";
            return DbHelper.ExecuteQuery(sql, new SqlParameter("@kw", "%" + tuKhoa + "%"));
        }

        // Dữ liệu cho 2 combobox
        public DataTable LayNhanVien()
        {
            return DbHelper.ExecuteQuery("SELECT MaNhanVien, HoTen FROM NhanVien ORDER BY MaNhanVien");
        }

        public DataTable LayVaiTro()
        {
            return DbHelper.ExecuteQuery("SELECT MaVaiTro, TenVaiTro FROM VaiTro ORDER BY MaVaiTro");
        }

        // Kiểm tra trùng (maLoaiTru: bỏ qua tài khoản này khi sửa; thêm mới thì truyền 0)
        public bool TrungTenDangNhap(string tenDN, int maLoaiTru)
        {
            string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @ten AND MaTaiKhoan <> @ma";
            object kq = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@ten", tenDN),
                new SqlParameter("@ma", maLoaiTru));
            return System.Convert.ToInt32(kq) > 0;
        }

        public bool NhanVienDaCoTaiKhoan(int maNV, int maLoaiTru)
        {
            string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE MaNhanVien = @nv AND MaTaiKhoan <> @ma";
            object kq = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@nv", maNV),
                new SqlParameter("@ma", maLoaiTru));
            return System.Convert.ToInt32(kq) > 0;
        }

        public int Them(TaiKhoanDTO tk)
        {
            string sql = @"INSERT INTO TaiKhoan (MaNhanVien, MaVaiTro, TenDangNhap, MatKhauHash, TrangThai)
                           VALUES (@nv, @vt, @ten, @hash, @tt)";
            return DbHelper.ExecuteNonQuery(sql,
                new SqlParameter("@nv", tk.MaNhanVien),
                new SqlParameter("@vt", tk.MaVaiTro),
                new SqlParameter("@ten", tk.TenDangNhap),
                new SqlParameter("@hash", tk.MatKhauHash),
                new SqlParameter("@tt", tk.TrangThai));
        }

        // Sửa; MatKhauHash để trống thì giữ nguyên mật khẩu cũ
        public int Sua(TaiKhoanDTO tk)
        {
            string sql = @"UPDATE TaiKhoan
                           SET MaNhanVien = @nv, MaVaiTro = @vt,
                               TenDangNhap = @ten, TrangThai = @tt";

            List<SqlParameter> ps = new List<SqlParameter>
            {
                new SqlParameter("@nv", tk.MaNhanVien),
                new SqlParameter("@vt", tk.MaVaiTro),
                new SqlParameter("@ten", tk.TenDangNhap),
                new SqlParameter("@tt", tk.TrangThai),
                new SqlParameter("@ma", tk.MaTaiKhoan)
            };

            if (!string.IsNullOrEmpty(tk.MatKhauHash))
            {
                sql += ", MatKhauHash = @hash";
                ps.Add(new SqlParameter("@hash", tk.MatKhauHash));
            }

            sql += " WHERE MaTaiKhoan = @ma";
            return DbHelper.ExecuteNonQuery(sql, ps.ToArray());
        }

        public int Xoa(int maTaiKhoan)
        {
            return DbHelper.ExecuteNonQuery(
                "DELETE FROM TaiKhoan WHERE MaTaiKhoan = @ma",
                new SqlParameter("@ma", maTaiKhoan));
        }
    }
}
