using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;
using System.Linq.Expressions;
using System.Security.Cryptography;

namespace QL_RESORT
{
    public partial class frmPhanQuyen : Form
    {
        private bool dangTaiDuLieu = false;
        private int _maVaiTro;
        private List<string> thuTuQuyen = new List<string>
        {
            "ROOM_TYPE", "ROOM",
            "SERVICE_TYPE", "SERVICE",
            "CUSTOMER", "BOOKING", "ROOM_LOOKUP",
            "CHECKIN", "CHECKOUT", "STAY_HISTORY",
            "SERVICE_USAGE", "INVOICE", "PAYMENT",
            "REPORT_REVENUE", "REPORT_ROOM", "REPORT_SERVICE",
            "EMPLOYEE", "ACCOUNT", "ROLE_PERMISSION"
        };

        //DL hiển thị trên dgv
        private class DongPhanQuyen
        {
            public int STT { get; set; }
            public int MaQuyen { get; set; }
            public string MaQuyenCode { get; set; }
            public string TenQuyen { get; set; }
            public byte MucQuyen { get; set; }
        }

        //các mức quyền bên trong cbo
        private class LuaChonMucQuyen
        {
            public byte GiaTri { get; set; }
            public string TenMucQuyen { get; set; }
        }

        public frmPhanQuyen(int maVaiTro)
        {
            InitializeComponent();
            _maVaiTro = maVaiTro;
        }
        private void ApDungPhanQuyen()
        {
            bool coQuyenXem = KiemTraPhanQuyen.CoQuyenXem(
                _maVaiTro, "ROLE_PERMISSION");

            bool coQuyenQuanLy = KiemTraPhanQuyen.CoQuyenQuanLy(
                _maVaiTro, "ROLE_PERMISSION");

            // Quyền xem dữ liệu
            cboVaiTro.Enabled = coQuyenXem;
            txtMoTa.ReadOnly = true;
            dgvPhanQuyen.ReadOnly = !coQuyenQuanLy;

            // Quyền lưu và làm mới
            btnLuu.Enabled = coQuyenQuanLy;
            btnLamMoi.Enabled = coQuyenXem;
        }
        //khi mở form
        private void frmPhanQuyen_Load(object sender, EventArgs e)
        {
            ApDungPhanQuyen();
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "ROLE_PERMISSION"))
            {
                MessageBox.Show(
                    "Bạn không có quyền truy cập chức năng này.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                this.Close();
                return;
            }
            CauHinhDataGridView();
            LoadVaiTro();
        }

        //các cột dgv
        private void CauHinhDataGridView()
        {
            dgvPhanQuyen.AutoGenerateColumns = false;
            dgvPhanQuyen.Columns.Clear();

            //cột stt
            DataGridViewTextBoxColumn colSTT = new DataGridViewTextBoxColumn();
            colSTT.Name = "colSTT";
            colSTT.HeaderText = "STT";
            colSTT.DataPropertyName = "STT";
            colSTT.FillWeight = 8;
            colSTT.ReadOnly = true;
            colSTT.SortMode = DataGridViewColumnSortMode.NotSortable;

            //cột tên quyền
            DataGridViewTextBoxColumn colTenQuyen = new DataGridViewTextBoxColumn();
            colTenQuyen.Name = "colTenQuyen";
            colTenQuyen.HeaderText = "CHỨC NĂNG";
            colTenQuyen.DataPropertyName = "TenQuyen";
            colTenQuyen.FillWeight = 57;
            colTenQuyen.ReadOnly = true;
            colTenQuyen.SortMode = DataGridViewColumnSortMode.NotSortable;

            //cột mức quyền
            DataGridViewComboBoxColumn colMucQuyen = new DataGridViewComboBoxColumn();
            colMucQuyen.Name = "colMucQuyen";
            colMucQuyen.HeaderText = "MỨC QUYỀN";
            colMucQuyen.DataPropertyName = "MucQuyen";
            colMucQuyen.FillWeight = 35;
            colMucQuyen.ValueType = typeof(byte);
            colMucQuyen.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;

            colMucQuyen.DataSource = new List<LuaChonMucQuyen>
            {
                new LuaChonMucQuyen
                {
                    GiaTri = 0,
                    TenMucQuyen = "Không truy cập"
                },
                new LuaChonMucQuyen
                {
                    GiaTri = 1,
                    TenMucQuyen = "Chỉ xem"
                },
                new LuaChonMucQuyen
                {
                    GiaTri = 2,
                    TenMucQuyen = "Quản lý"
                }
            };

            colMucQuyen.ValueMember = "GiaTri";
            colMucQuyen.DisplayMember = "TenMucQuyen";

            dgvPhanQuyen.Columns.Add(colSTT);
            dgvPhanQuyen.Columns.Add(colTenQuyen);
            dgvPhanQuyen.Columns.Add(colMucQuyen);

            //font cho dl
            dgvPhanQuyen.DefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Regular);

            dgvPhanQuyen.AlternatingRowsDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Regular);

            //Font cho tiêu đề cột
            dgvPhanQuyen.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            //xử lý lỗi cbo
            dgvPhanQuyen.DataError += (s, e) =>
            {
                e.ThrowException = false;
            };
        }

        //Tải ds vai trò từ db
        private void LoadVaiTro()
        {
            try
            {
                dangTaiDuLieu = true;

                using (var db = new ResortManagementDBEntities())
                {
                    cboVaiTro.DataSource = db.VaiTroes
                        .OrderBy(vt => vt.MaVaiTro)
                        .ToList();

                    cboVaiTro.DisplayMember = "TenVaiTro";
                    cboVaiTro.ValueMember = "MaVaiTro";
                    cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
                }

                dangTaiDuLieu = false;

                if (cboVaiTro.Items.Count > 0)
                {
                    cboVaiTro.SelectedIndex = 0;
                    HienThiQuyen();
                }
            }
            catch (Exception ex)
            {
                dangTaiDuLieu = false;

                MessageBox.Show(
                    ex.ToString(),
                    "Chi tiết lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //người dùng chọn 1 vai trò khác
        private void cboVaiTro_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangTaiDuLieu)
                return;
            HienThiQuyen();
        }

        //hiển thị thông tin và quyền của vai trò đang chọn
        private void HienThiQuyen()
        {
            if (cboVaiTro.SelectedValue == null) 
                return;

            try
            {
                int maVaiTro;

                if (!int.TryParse(cboVaiTro.SelectedValue.ToString(), out maVaiTro))
                    return;

                dangTaiDuLieu = true;


                using (var db = new ResortManagementDBEntities())
                {
                    //tìm vai trò
                    var vaiTro = db.VaiTroes
                        .FirstOrDefault(vt => vt.MaVaiTro == maVaiTro);

                    if (vaiTro != null)
                    {
                        txtMoTa.Text = vaiTro.MoTa;
                    }

                    //lấy ds quyền của vai trò
                    var danhSachQuyen = db.PhanQuyens
                        .Include("Quyen")
                        .Where(pq => pq.MaVaiTro == maVaiTro)
                        .ToList();

                    //sắp xếp quyền theo thứ tự
                    var danhSachSapXep = danhSachQuyen
                        .Where(pq => pq.Quyen != null)
                        .OrderBy(pq =>
                            thuTuQuyen.IndexOf(pq.Quyen.MaQuyenCode) == -1
                            ? int.MaxValue
                            : thuTuQuyen.IndexOf(pq.Quyen.MaQuyenCode))
                        .ToList();

                    //chuyển dl sang dgv
                    var danhSachHienThi = danhSachSapXep
                        .Select((pq, index) => new DongPhanQuyen
                        {
                            STT = index + 1,
                            MaQuyen = pq.MaQuyen,
                            MaQuyenCode = pq.Quyen.MaQuyenCode,
                            TenQuyen = pq.Quyen.TenQuyen,
                            MucQuyen = pq.MucQuyen
                        })
                        .ToList();

                    dgvPhanQuyen.DataSource =
                        new BindingList<DongPhanQuyen>(danhSachHienThi);
                }    
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị quyền: " + ex.Message);
            }
            finally
            {
                dangTaiDuLieu = false;
            }
        }
        
      

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lblTieuDe_Click(object sender, EventArgs e)
        {

        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenQuanLy(_maVaiTro, "ROLE_PERMISSION"))
            {
                MessageBox.Show("Bạn không có quyền lưu thay đổi phân quyền.");
                return;
            }
            if (cboVaiTro.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn vai trò cần phân quyền.");
                return;
            }
            //kết thúc chỉnh sửa trên dgv
            dgvPhanQuyen.EndEdit();
            var danhSachHienThi =
                dgvPhanQuyen.DataSource as BindingList<DongPhanQuyen>;

            if (danhSachHienThi == null)
                return;

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn lưu thay đổi quyền cho vai trò này?",
                "Xác nhận lưu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
             );

            if (xacNhan == DialogResult.No)
                return;

            try
            {
                int maVaiTro = Convert.ToInt32(cboVaiTro.SelectedValue);

                using (var db = new ResortManagementDBEntities())
                {
                    //tìm các quyền hiện tại của vai trò
                    var danhSachPhanQuyen = db.PhanQuyens
                        .Where(pq => pq.MaVaiTro == maVaiTro)
                        .ToList();

                    //cập nhật mức quyền
                    foreach (var dong in danhSachHienThi)
                    {
                        var phanQuyen = danhSachPhanQuyen
                            .FirstOrDefault(pq => pq.MaQuyen == dong.MaQuyen);

                        if (phanQuyen != null)
                        {
                            phanQuyen.MucQuyen = dong.MucQuyen;
                        }    
                    }
                    db.SaveChanges();
                }

                MessageBox.Show(
                    "Lưu phân quyền thành công.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                //tải lại sau lưu
                HienThiQuyen();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi lưu phân quyền: " + ex.Message,
                    "Thông báo lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraPhanQuyen.CoQuyenXem(_maVaiTro, "ROLE_PERMISSION"))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này.");
                return;
            }
            HienThiQuyen();

            MessageBox.Show(
                "Đã làm mới dữ liệu.",
                "Thông Báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        
    }
}
