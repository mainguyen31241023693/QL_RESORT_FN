using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_RESORT
{
    internal class KiemTraPhanQuyen
    {
        // Lấy mức quyền của một chức năng
        public static byte LayMucQuyen(
            int maVaiTro,
            string maQuyenCode)
        {
            using (var db = new ResortManagementDBEntities())
            {
                var phanQuyen = db.PhanQuyens
                    .FirstOrDefault(p =>
                        p.MaVaiTro == maVaiTro &&
                        p.Quyen.MaQuyenCode == maQuyenCode);

                if (phanQuyen == null)
                    return 0;

                return phanQuyen.MucQuyen;
            }
        }

        // Kiểm tra có được xem chức năng không
        public static bool CoQuyenXem(
            int maVaiTro,
            string maQuyenCode)
        {
            return LayMucQuyen(maVaiTro, maQuyenCode) >= 1;
        }

        // Kiểm tra có quyền quản lý không
        public static bool CoQuyenQuanLy(
            int maVaiTro,
            string maQuyenCode)
        {
            return LayMucQuyen(maVaiTro, maQuyenCode) == 2;
        }
    }
}
