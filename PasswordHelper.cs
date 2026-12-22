using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace QL_RESORT
{
    public static class PasswordHelper
    {
        // Mã hóa mật khẩu -> chuỗi để lưu vào cột MatKhauHash
        public static string Hash(string matKhau)
        {
            // Bước 1: tạo "muối" = 16 byte ngẫu nhiên (mỗi lần mã hóa một muối khác nhau)
            byte[] muoi = new byte[16];
            new RNGCryptoServiceProvider().GetBytes(muoi);

            // Bước 2: trộn mật khẩu với muối, lặp 100000 lần, lấy ra 32 byte kết quả
            byte[] ketQua = new Rfc2898DeriveBytes(matKhau, muoi, 100000).GetBytes(32);

            // Bước 3: ghép thành 1 chuỗi theo mẫu: PBKDF2-SHA1$100000$muối$kếtquả
            return "PBKDF2-SHA1$100000$"
                 + Convert.ToBase64String(muoi) + "$"
                 + Convert.ToBase64String(ketQua);
        }

        // Kiểm tra mật khẩu nhập vào có đúng với chuỗi đã lưu trong DB không
        // (dùng cho form Đăng nhập sau này)
        public static bool Verify(string matKhau, string chuoiDaLuu)
        {
            if (string.IsNullOrEmpty(matKhau) || string.IsNullOrEmpty(chuoiDaLuu))
                return false;

            // Bước 1: tách chuỗi đã lưu thành 4 phần bằng dấu $
            string[] phan = chuoiDaLuu.Split('$');
            if (phan.Length != 4)
                return false;

            int soLan = int.Parse(phan[1]);                  // 100000
            byte[] muoi = Convert.FromBase64String(phan[2]); // lấy lại muối đã dùng lúc lưu

            // Bước 2: trộn mật khẩu vừa nhập với CHÍNH muối đó
            byte[] ketQua = new Rfc2898DeriveBytes(matKhau, muoi, soLan).GetBytes(32);

            // Bước 3: giống kết quả đã lưu thì mật khẩu đúng
            return Convert.ToBase64String(ketQua) == phan[3];
        }
    }
}
