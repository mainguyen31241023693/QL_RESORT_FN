using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_RESORT.DTO
{
    public class TaiKhoanDTO
    {
        public int MaTaiKhoan { get; set; }
        public int MaNhanVien { get; set; }
        public int MaVaiTro { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhauHash { get; set; }
        public string TrangThai { get; set; }
    }
}
