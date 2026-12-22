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
    public partial class frmTraCuuPhong : Form
    {
        private int _maVaiTro;
        public frmTraCuuPhong(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem =
                KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "ROOM_LOOKUP");

            // Điều kiện ngày
            dtpTuNgay.Enabled = coQuyenXem;
            dtpDenNgay.Enabled = coQuyenXem;

            // Điều kiện tìm kiếm nâng cao
            cboCot.Enabled = coQuyenXem;
            cboToanTu.Enabled = coQuyenXem;
            txtGiaTri.Enabled = coQuyenXem;

            // Điều kiện AND / OR
            rdoAnd.Enabled = coQuyenXem;
            rdoOr.Enabled = coQuyenXem;

            // Danh sách điều kiện
            lstDieuKien.Enabled = coQuyenXem;

            // Các nút chức năng
            btnThemDieuKien.Enabled = coQuyenXem;
            btnXoaDieuKien.Enabled = coQuyenXem;
            btnTimKiem.Enabled = coQuyenXem;
            btnLamMoi.Enabled = coQuyenXem;

            // Kết quả tra cứu
            dgvKetQua.Enabled = coQuyenXem;
        }
        private List<DieuKien> dsDieuKien = new List<DieuKien>();

        private void frmTraCuuPhong_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today.AddDays(1);

            rdoAnd.Checked = true;

            LoadCot();
            HienThiDieuKien();
            //TimPhong();
            
        }
        private void LoadCot()
        {
            cboCot.Items.Clear();
            cboCot.Items.Add("Mã phòng");
            cboCot.Items.Add("Tên phòng");
            cboCot.Items.Add("Loại phòng");
            cboCot.Items.Add("Sức chứa");
            cboCot.Items.Add("Giá cơ bản");
            cboCot.Items.Add("Tình trạng");

            cboCot.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCot.SelectedIndex = 0;     // chọn xong sẽ tự chạy sự kiện đổi cột bên dưới
        }
        // Cột nào là cột số?
        private bool LaCotSo(string tenCot)
        {
            return tenCot == "Sức chứa" || tenCot == "Giá cơ bản";
        }

        private void cboCot_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCot.SelectedItem == null)
                return;

            cboToanTu.Items.Clear();

            if (LaCotSo(cboCot.SelectedItem.ToString()))
            {
                // Cột số
                cboToanTu.Items.Add("=");
                cboToanTu.Items.Add("<>");
                cboToanTu.Items.Add(">");
                cboToanTu.Items.Add(">=");
                cboToanTu.Items.Add("<");
                cboToanTu.Items.Add("<=");
            }
            else
            {
                // Cột chữ
                cboToanTu.Items.Add("like");
                cboToanTu.Items.Add("=");
                cboToanTu.Items.Add("<>");
            }

            cboToanTu.SelectedIndex = 0;
        }

        private void btnThemDieuKien_Click(object sender, EventArgs e)
        {
            string cot = cboCot.SelectedItem.ToString();
            string giaTri = txtGiaTri.Text.Trim();

            if (giaTri == "")
            {
                MessageBox.Show("Vui lòng nhập giá trị!");
                txtGiaTri.Focus();
                return;
            }

            // Cột số thì giá trị phải là số
            if (LaCotSo(cot))
            {
                decimal so;
                if (!decimal.TryParse(giaTri, out so))
                {
                    MessageBox.Show("Giá trị của cột " + cot + " phải là số!");
                    txtGiaTri.Focus();
                    return;
                }
            }

            DieuKien dk = new DieuKien();
            dk.Cot = cot;
            dk.ToanTu = cboToanTu.SelectedItem.ToString();
            dk.GiaTri = giaTri;

            if (rdoOr.Checked)
                dk.Noi = "or";
            else
                dk.Noi = "and";

            dsDieuKien.Add(dk);
            HienThiDieuKien();

            txtGiaTri.Clear();
            txtGiaTri.Focus();
        }
        private void btnXoaDieuKien_Click(object sender, EventArgs e)
        {
            if (lstDieuKien.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn điều kiện cần xóa!");
                return;
            }

            dsDieuKien.RemoveAt(lstDieuKien.SelectedIndex);   // xóa khỏi danh sách lưu trữ
            HienThiDieuKien();
        }
        private void HienThiDieuKien()
        {
            lstDieuKien.Items.Clear();

            for (int i = 0; i < dsDieuKien.Count; i++)
            {
                DieuKien dk = dsDieuKien[i];

                // Cột chữ thì đặt giá trị trong dấu nháy kép
                string giaTri = dk.GiaTri;
                if (!LaCotSo(dk.Cot))
                    giaTri = "\"" + dk.GiaTri + "\"";

                string dong = "(" + dk.Cot + " " + dk.ToanTu + " " + giaTri + ")";

                // Điều kiện đầu tiên không cần and/or
                if (i > 0)
                    dong = dk.Noi + " " + dong;

                lstDieuKien.Items.Add(dong);
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            if (dtpTuNgay.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Từ ngày không được trước hôm nay!");
                return;
            }

            if (dtpDenNgay.Value.Date <= dtpTuNgay.Value.Date)
            {
                MessageBox.Show("Đến ngày phải sau Từ ngày!");
                return;
            }

            TimPhong();

            if (dgvKetQua.Rows.Count == 0)
            {
                MessageBox.Show("Không có phòng nào phù hợp!");
            }
        }
        private void TimPhong()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            // Bước 1: lấy các phòng còn trống trong khoảng ngày
            List<PhongTraCuu> dsPhong;

            using (var db = new ResortManagementDBEntities())
            {
                dsPhong = db.Phongs
                    .Where(p => p.TrangThai != "Bảo trì"
                        && !p.ChiTietDatPhongs.Any(ct =>
                            ct.DatPhong.TrangThai != "Đã hủy"
                            && ct.DatPhong.NgayNhanDuKien < denNgay
                            && ct.DatPhong.NgayTraDuKien > tuNgay))
                    .OrderBy(p => p.MaPhong)
                    .Select(p => new PhongTraCuu
                    {
                        MaPhong = p.MaPhong,
                        TenPhong = p.TenPhong,
                        TenLoaiPhong = p.LoaiPhong.TenLoaiPhong,
                        SucChua = p.LoaiPhong.SucChua,
                        GiaCoBan = p.LoaiPhong.GiaCoBan,
                        TrangThai = p.TrangThai
                    })
                    .ToList();
            }

            // Bước 2: lọc tiếp theo các điều kiện nâng cao
            List<PhongTraCuu> ketQua = new List<PhongTraCuu>();

            foreach (PhongTraCuu p in dsPhong)
            {
                if (ThoaTatCaDieuKien(p))
                    ketQua.Add(p);
            }

            dgvKetQua.DataSource = ketQua;

            // Đổi tên tiêu đề cột
            dgvKetQua.Columns["MaPhong"].HeaderText = "Mã phòng";
            dgvKetQua.Columns["TenPhong"].HeaderText = "Tên phòng";
            dgvKetQua.Columns["TenLoaiPhong"].HeaderText = "Loại phòng";
            dgvKetQua.Columns["SucChua"].HeaderText = "Sức chứa";
            dgvKetQua.Columns["GiaCoBan"].HeaderText = "Giá cơ bản";
            dgvKetQua.Columns["TrangThai"].HeaderText = "Tình trạng hiện tại";

            // Định dạng số, căn phải
            dgvKetQua.Columns["GiaCoBan"].DefaultCellStyle.Format = "N0";
            dgvKetQua.Columns["GiaCoBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvKetQua.Columns["SucChua"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            lblKetQua.Text = "Tìm thấy " + ketQua.Count + " phòng từ "
                + tuNgay.ToString("dd/MM/yyyy") + " đến " + denNgay.ToString("dd/MM/yyyy");
        }
        private bool ThoaTatCaDieuKien(PhongTraCuu p)
        {
            // Chưa thêm điều kiện nào thì phòng nào cũng được
            if (dsDieuKien.Count == 0)
                return true;

            // Bắt đầu bằng điều kiện đầu tiên
            bool ketQua = KiemTraMotDieuKien(p, dsDieuKien[0]);

            // Các điều kiện sau: nối bằng and hoặc or với kết quả phía trước
            for (int i = 1; i < dsDieuKien.Count; i++)
            {
                bool tiep = KiemTraMotDieuKien(p, dsDieuKien[i]);

                if (dsDieuKien[i].Noi == "and")
                    ketQua = ketQua && tiep;
                else
                    ketQua = ketQua || tiep;
            }
            return ketQua;
        }

        // Kiểm tra 1 phòng có thỏa 1 điều kiện không
        private bool KiemTraMotDieuKien(PhongTraCuu p, DieuKien dk)
        {
            if (LaCotSo(dk.Cot))
            {
                // ----- Cột số -----
                decimal soCuaPhong;

                if (dk.Cot == "Sức chứa")
                    soCuaPhong = p.SucChua;
                else
                    soCuaPhong = p.GiaCoBan;

                decimal soSoSanh = decimal.Parse(dk.GiaTri);

                switch (dk.ToanTu)
                {
                    case "=": return soCuaPhong == soSoSanh;
                    case "<>": return soCuaPhong != soSoSanh;
                    case ">": return soCuaPhong > soSoSanh;
                    case ">=": return soCuaPhong >= soSoSanh;
                    case "<": return soCuaPhong < soSoSanh;
                    case "<=": return soCuaPhong <= soSoSanh;
                }
            }
            else
            {
                // ----- Cột chữ -----
                string chuCuaPhong = "";

                switch (dk.Cot)
                {
                    case "Mã phòng": chuCuaPhong = p.MaPhong; break;
                    case "Tên phòng": chuCuaPhong = p.TenPhong; break;
                    case "Loại phòng": chuCuaPhong = p.TenLoaiPhong; break;
                    case "Tình trạng": chuCuaPhong = p.TrangThai; break;
                }

                // Đổi về chữ thường để không phân biệt hoa thường
                chuCuaPhong = chuCuaPhong.ToLower();
                string chuSoSanh = dk.GiaTri.ToLower();

                switch (dk.ToanTu)
                {
                    case "like": return chuCuaPhong.Contains(chuSoSanh);
                    case "=": return chuCuaPhong == chuSoSanh;
                    case "<>": return chuCuaPhong != chuSoSanh;
                }
            }

            return false;
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dsDieuKien.Clear();
            HienThiDieuKien();

            txtGiaTri.Clear();
            cboCot.SelectedIndex = 0;
            rdoAnd.Checked = true;

            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today.AddDays(1);

            TimPhong();
        }
    }
}
    // 1 điều kiện mà người dùng đã thêm
    public class DieuKien
    {
        public string Cot { get; set; }
        public string ToanTu { get; set; }
        public string GiaTri { get; set; }
        public string Noi { get; set; }     // "and" hoặc "or" (nối với điều kiện đứng trước)
    }

    // 1 dòng kết quả tra cứu phòng
    public class PhongTraCuu
    {
        public string MaPhong { get; set; }
        public string TenPhong { get; set; }
        public string TenLoaiPhong { get; set; }
        public int SucChua { get; set; }
        public decimal GiaCoBan { get; set; }
        public string TrangThai { get; set; }
    }
    

