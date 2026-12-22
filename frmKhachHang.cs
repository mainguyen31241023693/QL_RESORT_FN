using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QL_RESORT
{
    public partial class frmKhachHang : Form
    {
        private int _maVaiTro;
        //danh sách lưu các điều kiện tìm kiếm
        private List<DieuKienTimKiem> danhSachDieuKien =
            new List<DieuKienTimKiem>();

        //lớp lưu thông tin một điều kiện tìm kiếm
        private class DieuKienTimKiem
        {
            public string TenCot { get; set; }
            public string ToanTu { get; set; }
            public string GiaTri { get; set; }
            public string KetHop { get; set; }
        }
        private void LoadDanhSachKhachHang()
        {
            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var danhSach = db.KhachHangs
                        .Select(kh => new
                        {
                            kh.MaKhachHang,
                            kh.HoTen,
                            kh.SoDienThoai,
                            kh.Email,
                            kh.GioiTinh,
                            kh.SoDinhDanhCaNhan,
                            kh.DiaChi
                        })
                        .ToList();

                    dgvKhachHang.DataSource = danhSach;

                    dgvKhachHang.Columns["MaKhachHang"].HeaderText = "Mã khách hàng";
                    dgvKhachHang.Columns["HoTen"].HeaderText = "Họ và tên";
                    dgvKhachHang.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                    dgvKhachHang.Columns["Email"].HeaderText = "Email";
                    dgvKhachHang.Columns["GioiTinh"].HeaderText = "Giới tính";
                    dgvKhachHang.Columns["SoDinhDanhCaNhan"].HeaderText = "Số CCCD";
                    dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa chỉ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách khách hàng.\n" + ex.Message,
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error );
            }
        }
        public frmKhachHang(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenQuanLy =
                KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "CUSTOMER");

            // Các nút quản lý dữ liệu
            btnThem.Enabled = coQuyenQuanLy;
            btnSua.Enabled = coQuyenQuanLy;
            btnXoa.Enabled = coQuyenQuanLy;

            // Các trường nhập thông tin khách hàng
            txtHoTen.Enabled = coQuyenQuanLy;
            txtSoDienThoai.Enabled = coQuyenQuanLy;
            txtEmail.Enabled = coQuyenQuanLy;
            cboGioiTinh.Enabled = coQuyenQuanLy;
            txtSoDinhDanhCaNhan.Enabled = coQuyenQuanLy;
            txtDiaChi.Enabled = coQuyenQuanLy;

            // Mã khách hàng chỉ hiển thị, không cho chỉnh sửa
            txtMaKhachHang.Enabled = false;

            // Nút làm mới vẫn được sử dụng
            btnLamMoi.Enabled = true;
        }

        private void KhoiTaoComboBox()
        {
            //cbo giới tính trong thông tin
            cboGioiTinh.Items.Clear();

            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");
            cboGioiTinh.Items.Add("Khác");

            cboGioiTinh.SelectedIndex = -1;
        }
        //khởi tạo các cbo trong tìm kiếm nâng cao
        private void KhoiTaoTimKiemNangCao()
        {   //chọn cột
            cboTenCot.Items.Clear();

            cboTenCot.Items.Add("Họ và tên");
            cboTenCot.Items.Add("Số điện thoại");
            cboTenCot.Items.Add("Email");
            cboTenCot.Items.Add("Giới tính");
            cboTenCot.Items.Add("Địa chỉ");
            cboTenCot.Items.Add("Số định danh cá nhân");

            cboTenCot.SelectedIndex = 0;
            cboTenCot.DropDownStyle = ComboBoxStyle.DropDownList;


            //chọn toán tử
            cboToanTu.Items.Clear();

            cboToanTu.Items.Add("LIKE");
            cboToanTu.Items.Add("=");
            cboToanTu.Items.Add("Khác");

            cboToanTu.SelectedIndex = 0;
            cboToanTu.DropDownStyle = ComboBoxStyle.DropDownList;


            // Chọn cách kết hợp điều kiện
            cboKetHop.Items.Clear();

            cboKetHop.Items.Add("AND");
            cboKetHop.Items.Add("OR");

            cboKetHop.SelectedIndex = 0;
            cboKetHop.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LamSachThongTin()
        {
            txtMaKhachHang.Clear();
            txtHoTen.Clear();
            txtSoDienThoai.Clear();
            txtEmail.Clear();
            txtSoDinhDanhCaNhan.Clear();
            txtDiaChi.Clear();

            cboGioiTinh.SelectedIndex = -1;

            txtHoTen.Focus();
        }
        //hiển thị thông tin KH
        private void HienThiThongTinKhachHang()
        {
            if (dgvKhachHang.CurrentRow == null)
                return;

            if (dgvKhachHang.CurrentRow.IsNewRow)
                return;

            txtMaKhachHang.Text =
                dgvKhachHang.CurrentRow.Cells["MaKhachHang"].Value?.ToString();

            txtHoTen.Text =
                dgvKhachHang.CurrentRow.Cells["HoTen"].Value?.ToString();

            txtSoDienThoai.Text =
                dgvKhachHang.CurrentRow.Cells["SoDienThoai"].Value?.ToString();

            txtEmail.Text =
                dgvKhachHang.CurrentRow.Cells["Email"].Value?.ToString();

            txtSoDinhDanhCaNhan.Text =
                dgvKhachHang.CurrentRow.Cells["SoDinhDanhCaNhan"].Value?.ToString();

            txtDiaChi.Text =
                dgvKhachHang.CurrentRow.Cells["DiaChi"].Value?.ToString();

            //hiển thị giới tính KH
            string gioiTinh = dgvKhachHang.CurrentRow.Cells["GioiTinh"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(gioiTinh))
            {
                cboGioiTinh.SelectedIndex = -1;
            }
            else
            {
                int viTri = cboGioiTinh.Items.IndexOf(gioiTinh.Trim());

                if (viTri >=0)
                {
                    cboGioiTinh.SelectedIndex = viTri;
                }
                else
                {
                    cboGioiTinh.SelectedIndex = -1;
                }
            }
        }
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();
            KhoiTaoTimKiemNangCao();
            LoadDanhSachKhachHang();
            ApDungPhanQuyen();
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >=0)
            {
                HienThiThongTinKhachHang();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "CUSTOMER"))
            {
                MessageBox.Show("Bạn không có quyền thêm khách hàng!");
                return;
            }
            //Ktra họ tên
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên khách hàng!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtHoTen.Focus();
                return;
            }

            //Ktra số điện thoại
            string soDienThoai = txtSoDienThoai.Text.Trim();

            //ktra k đc để trống
            if (string.IsNullOrWhiteSpace (soDienThoai))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtSoDienThoai.Focus(); return;
            }

            //ktra định dạng số điện thoại
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                soDienThoai, @"0\d{9}$"))
            {
                MessageBox.Show(
                    "Số điện thoại phải có đúng 10 chữ số và bắt đầu bằng số 0!",
                    "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtSoDienThoai.Focus();
                return;
            }

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    string cccd = txtSoDinhDanhCaNhan.Text.Trim();

                    //ktra cccd đã tồn tại
                    if (!string.IsNullOrWhiteSpace(cccd))
                    {
                        bool daTonTai = db.KhachHangs.Any(kh => kh.SoDinhDanhCaNhan == cccd);
                        if (daTonTai)
                        {
                            MessageBox.Show("Số CCCD này đã tồn tại!",
                                "Thông báo", MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            txtSoDinhDanhCaNhan.Focus();
                            return;
                        }
                    }

                    //tạo đối tượng khách hàng mới
                    KhachHang khachHang = new KhachHang
                    {
                        HoTen = txtHoTen.Text.Trim(),
                        SoDienThoai = soDienThoai,

                        Email = string.IsNullOrWhiteSpace(txtEmail.Text)
                            ? null : txtEmail.Text.Trim(),

                        GioiTinh = cboGioiTinh.SelectedItem == null
                            ? null : cboGioiTinh.SelectedItem.ToString(),

                        SoDinhDanhCaNhan = string.IsNullOrWhiteSpace(cccd)
                            ? null : cccd,

                        DiaChi = string.IsNullOrWhiteSpace(txtDiaChi.Text)
                            ? null : txtDiaChi.Text.Trim()
                    };

                    //thêm vào db
                    db.KhachHangs.Add(khachHang);
                    db.SaveChanges();
                }
                MessageBox.Show("Thêm khách hàng thành công.",
                    "Thông báo", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                //cập nhật lại danh sách
                LoadDanhSachKhachHang();

                LamSachThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thêm khách hàng.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "CUSTOMER"))
            {
                MessageBox.Show("Bạn không có quyền sửa khách hàng!");
                return;
            }
            //ktra đã chọn KH chưa
            if (string.IsNullOrWhiteSpace(txtMaKhachHang.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //ktra họ tên
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên khách hàng!",
                    "Thông báo", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtHoTen.Focus();
                return;
            }

            //ktra số điện thoại
            string soDienThoai = txtSoDienThoai.Text.Trim();

            if (string.IsNullOrWhiteSpace (soDienThoai))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại!",
                    "Thông báo", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtSoDienThoai.Focus();
                return;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                soDienThoai, @"0\d{9}$"))
            {
                MessageBox.Show(
                    "Số điện thoại phải có đúng 10 chữ số và bắt đầu bằng số 0!",
                    "Thông báo", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtSoDienThoai.Focus();
                return;
            }

            try
            {
                int maKhachHang = int.Parse(txtMaKhachHang.Text);

                using (var db = new ResortManagementDBEntities())
                {
                    //tìm khách hàng cần sửa
                    var khachHang = db.KhachHangs
                        .FirstOrDefault(kh => kh.MaKhachHang == maKhachHang);

                    if (khachHang == null)
                    {
                        MessageBox.Show("Không tìm thấy khách hàng cần sửa!",
                            "Thông báo", MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    //ktra cccd trùng vs khách hàng khác
                    string cccd = txtSoDinhDanhCaNhan.Text.Trim();

                    if (!string.IsNullOrWhiteSpace(cccd))
                    {
                        bool daTonTai = db.KhachHangs.Any(kh =>
                            kh.SoDinhDanhCaNhan == cccd 
                            && kh.MaKhachHang != maKhachHang);

                        if (daTonTai)
                        {
                            MessageBox.Show("Số CCCD này đã thuộc về khách hàng khác!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                            txtSoDinhDanhCaNhan.Focus();
                            return;
                        }
                    }

                    //cập nhật thông tin khách hàng
                    khachHang.HoTen = txtHoTen.Text.Trim();

                    khachHang.SoDienThoai = soDienThoai;

                    khachHang.Email = string.IsNullOrWhiteSpace(txtEmail.Text)
                        ? null : txtEmail.Text.Trim();

                    khachHang.GioiTinh = cboGioiTinh.SelectedItem == null
                        ? null : cboGioiTinh.SelectedItem.ToString();

                    khachHang.SoDinhDanhCaNhan = string.IsNullOrWhiteSpace(cccd)
                        ? null : cccd;

                    khachHang.DiaChi = string.IsNullOrWhiteSpace(txtDiaChi.Text)
                        ? null : txtDiaChi.Text.Trim();

                    db.SaveChanges();
                }

                MessageBox.Show("Cập nhật thông tin khách hàng thành công!",
                    "Thông báo", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                //tải lại danh sách
                LoadDanhSachKhachHang();

                LamSachThongTin();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể cập nhật thông tin khách hàng!\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "CUSTOMER"))
            {
                MessageBox.Show("Bạn không có quyền xóa khách hàng!");
                return;
            }
            //ktra đã chọn khách hàng chưa
            if (string.IsNullOrWhiteSpace(txtMaKhachHang.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //lấy mã khách hàng
            if (!int.TryParse(txtMaKhachHang.Text, out int maKhachHang))
            {
                MessageBox.Show("Mã khách hàng không hợp lệ!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //xác nhận
            DialogResult ketQua = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa khách hàng này không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes)
                return;

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    var khachHang = db.KhachHangs.FirstOrDefault(kh => kh.MaKhachHang == maKhachHang);

                    if (khachHang == null)
                    {
                        MessageBox.Show("Không tìm thấy khách hàng cần xóa!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    db.KhachHangs.Remove(khachHang);
                    db.SaveChanges();
                }

                MessageBox.Show("Xóa khách hàng thành công!",
                    "Thông báo", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadDanhSachKhachHang();
                LamSachThongTin();
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException)
            {
                MessageBox.Show(
                    "Không thể xóa khách hàng này vì khách hàng đã có lịch sử đặt phòng hoặc đang được dữ liệu khác tham chiếu!",
                    "Không thể xóa",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show
                    ("Không thể xóa khách hàng!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamSachThongTin();

            dgvKhachHang.ClearSelection();
            dgvKhachHang.CurrentCell = null;

        }

        private void btnXoaDieuKien_Click(object sender, EventArgs e)
        {
            //xóa các tiêu chí tìm kiếm
            danhSachDieuKien.Clear();

            //xóa nội dung listbox
            lstDieuKien.Items.Clear();

            //xóa giá trị đang nhập
            txtGiaTri.Clear();

            //đưa ComboBox về mặc định
            cboTenCot.SelectedIndex = 0;
            cboToanTu.SelectedIndex = 0;
            cboKetHop.SelectedIndex = 0;

            //tải lại danh sách khách hàng
            LoadDanhSachKhachHang();

            LamSachThongTin();

            dgvKhachHang.ClearSelection();
            dgvKhachHang.CurrentCell = null;
        }


        private Expression TaoBieuThucDieuKien(
    ParameterExpression thamSo,
    DieuKienTimKiem dieuKien)
        {
            string tenThuocTinh = "";

            // Xác định cột trong bảng KhachHang
            switch (dieuKien.TenCot)
            {
                case "Họ và tên":
                    tenThuocTinh = "HoTen";
                    break;

                case "Số điện thoại":
                    tenThuocTinh = "SoDienThoai";
                    break;

                case "Email":
                    tenThuocTinh = "Email";
                    break;

                case "Giới tính":
                    tenThuocTinh = "GioiTinh";
                    break;

                case "Địa chỉ":
                    tenThuocTinh = "DiaChi";
                    break;

                case "Số định danh cá nhân":
                    tenThuocTinh = "SoDinhDanhCaNhan";
                    break;

                default:
                    throw new Exception("Cột tìm kiếm không hợp lệ!");
            }

            // Lấy thuộc tính cần tìm
            Expression thuocTinh =
                Expression.Property(thamSo, tenThuocTinh);

            // Giá trị người dùng nhập
            Expression giaTri =
                Expression.Constant(dieuKien.GiaTri, typeof(string));

            switch (dieuKien.ToanTu)
            {
                case "LIKE":

                    Expression khacNull =
                        Expression.NotEqual(
                            thuocTinh,
                            Expression.Constant(null, typeof(string)));

                    Expression chuaChuoi =
                        Expression.Call(
                            thuocTinh,
                            typeof(string).GetMethod(
                                "Contains",
                                new Type[] { typeof(string) }),
                            giaTri);

                    return Expression.AndAlso(khacNull, chuaChuoi);


                case "=":

                    return Expression.Equal(thuocTinh, giaTri);


                case "Khác":

                    return Expression.NotEqual(thuocTinh, giaTri);


                default:
                    throw new Exception("Toán tử tìm kiếm không hợp lệ!");
            }
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
                // Kiểm tra đã có điều kiện tìm kiếm chưa
            if (danhSachDieuKien.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng thêm ít nhất một điều kiện tìm kiếm!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (var db = new ResortManagementDBEntities())
                {
                    ParameterExpression thamSo =
                        Expression.Parameter(typeof(KhachHang), "kh");

                    //tạo biểu thức từ điều kiện đầu
                    Expression bieuThuc =
                        TaoBieuThucDieuKien(
                            thamSo,
                            danhSachDieuKien[0]);

                    //kết hợp các điều kiện
                    for (int i = 1; i < danhSachDieuKien.Count; i++)
                    {
                        DieuKienTimKiem dk = danhSachDieuKien[i];

                        Expression dieuKienMoi =
                            TaoBieuThucDieuKien(thamSo, dk);

                        if (dk.KetHop == "AND")
                        {
                            bieuThuc = Expression.AndAlso(
                                bieuThuc,
                                dieuKienMoi);
                        }
                        else if (dk.KetHop == "OR")
                        {
                            bieuThuc = Expression.OrElse(
                                bieuThuc,
                                dieuKienMoi);
                        }
                    }

                    Expression<Func<KhachHang, bool>> dieuKienTruyVan =
                        Expression.Lambda<Func<KhachHang, bool>>(
                            bieuThuc,
                            thamSo);

                    //truy vấn dữ liệu bằng Entity Framework
                    var danhSach = db.KhachHangs
                        .Where(dieuKienTruyVan)
                        .Select(kh => new
                        {
                            kh.MaKhachHang,
                            kh.HoTen,
                            kh.SoDienThoai,
                            kh.Email,
                            kh.GioiTinh,
                            kh.SoDinhDanhCaNhan,
                            kh.DiaChi
                        })
                        .ToList();

                    dgvKhachHang.DataSource = danhSach;

                    //đặt tên cột
                    dgvKhachHang.Columns["MaKhachHang"].HeaderText = "Mã khách hàng";
                    dgvKhachHang.Columns["HoTen"].HeaderText = "Họ và tên";
                    dgvKhachHang.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                    dgvKhachHang.Columns["Email"].HeaderText = "Email";
                    dgvKhachHang.Columns["GioiTinh"].HeaderText = "Giới tính";
                    dgvKhachHang.Columns["SoDinhDanhCaNhan"].HeaderText = "Số định danh cá nhân";
                    dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa chỉ";

                    
                    LamSachThongTin();

                    dgvKhachHang.ClearSelection();
                    dgvKhachHang.CurrentCell = null;

                    //kiểm tra kết quả tìm kiếm
                    if (danhSach.Count == 0)
                    {
                        MessageBox.Show(
                            "Không tìm thấy khách hàng phù hợp với điều kiện tìm kiếm!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tìm kiếm khách hàng!\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
                    }

        private void lstDieuKien_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnThemDieuKien_Click(object sender, EventArgs e)
        {
            string giaTri = txtGiaTri.Text.Trim();

            //kiểm tra giá trị tìm kiếm
            if (string.IsNullOrWhiteSpace(giaTri))
            {
                MessageBox.Show(
                    "Vui lòng nhập giá trị tìm kiếm!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtGiaTri.Focus();
                return;
            }

            //kiểm tra các lựa chọn
            if (cboTenCot.SelectedItem == null ||
                cboToanTu.SelectedItem == null ||
                cboKetHop.SelectedItem == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn đầy đủ thông tin tìm kiếm!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            //thêm đk mới
            DieuKienTimKiem dieuKien = new DieuKienTimKiem();

            dieuKien.TenCot = cboTenCot.SelectedItem.ToString();
            dieuKien.ToanTu = cboToanTu.SelectedItem.ToString();
            dieuKien.GiaTri = giaTri;

            
            if (danhSachDieuKien.Count == 0)
            {
                dieuKien.KetHop = "";
            }
            else
            {
                dieuKien.KetHop = cboKetHop.SelectedItem.ToString();
            }

            //lưu điều kiện vào danh sách
            danhSachDieuKien.Add(dieuKien);

            //hiển thị danh sách điều kiện
            HienThiDanhSachDieuKien();

            txtGiaTri.Clear();
            txtGiaTri.Focus();
        }

        private void HienThiDanhSachDieuKien()
        {
            lstDieuKien.Items.Clear();

            for (int i = 0; i < danhSachDieuKien.Count; i++)
            {
                DieuKienTimKiem dk = danhSachDieuKien[i];

                string dong = "";

                if (i > 0)
                {
                    dong = dk.KetHop + " ";
                }

                dong += dk.TenCot + " "
                      + dk.ToanTu + " "
                      + "'" + dk.GiaTri + "'";

                lstDieuKien.Items.Add(dong);
            }
        }

        private void btnXoaDieuKienCuoi_Click(object sender, EventArgs e)
        {
            if (danhSachDieuKien.Count == 0)
            {
                MessageBox.Show(
                    "Danh sách điều kiện đang trống!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            //xóa điều kiện cuối
            danhSachDieuKien.RemoveAt(danhSachDieuKien.Count - 1);

            HienThiDanhSachDieuKien();
        }

        private void btnDatLai_Click(object sender, EventArgs e)
        {
            txtGiaTri.Clear();

            cboTenCot.SelectedIndex = 0;
            cboToanTu.SelectedIndex = 0;
            cboKetHop.SelectedIndex = 0;

            lstDieuKien.Items.Clear();

        }
    }
}
