using DoAn_LapTrinhWindowForm.BLL;
using DoAn_LapTrinhWindowForm.DAL.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DoAn_LapTrinhWindowForm.UI
{
    public partial class frm_TaiKhoan : Form
    {
        private readonly TaiKhoanBLL bll = new TaiKhoanBLL();
        private readonly NhanVienBLL nhanVienBLL = new NhanVienBLL();
        private TaiKhoan? taiKhoanDangChon = null;
        public frm_TaiKhoan()
        {
            InitializeComponent();
            CauHinhPhanQuyen();
            CauHinhBangTaiKhoan();
            CauHinhBangLichSu();
        }

        private TaiKhoanBLL taiKhoanBLL = new TaiKhoanBLL();

        private void frm_TaiKhoan_Load(object sender, EventArgs e)
        {
            NapDanhSachNhanVien();
            TaiDanhSach();
        }
        // ================= CẤU HÌNH GIAO DIỆN =================

        private void CauHinhPhanQuyen()
        {
            cboPhanQuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhanQuyen.Items.Clear();
            cboPhanQuyen.Items.AddRange(TaiKhoanBLL.DanhSachPhanQuyen);
            cboPhanQuyen.SelectedIndex = 0;     // mặc định là KhachHang
        }

        private void CauHinhBangTaiKhoan()
        {
            dgvTaiKhoan.AutoGenerateColumns = false;
            dgvTaiKhoan.AllowUserToAddRows = false;
            dgvTaiKhoan.ReadOnly = true;
            dgvTaiKhoan.MultiSelect = false;
            dgvTaiKhoan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTaiKhoan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaiKhoan.Columns.Clear();

            // Không đưa cột Mật khẩu lên bảng
            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colId", HeaderText = "Mã", DataPropertyName = "Id", FillWeight = 12 });
            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colTen", HeaderText = "Tên tài khoản", DataPropertyName = "TenTaiKhoan", FillWeight = 35 });
            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colQuyen", HeaderText = "Phân quyền", DataPropertyName = "PhanQuyen", FillWeight = 25 });
            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoDu",
                HeaderText = "Số dư (đ)",
                DataPropertyName = "SoDu",
                FillWeight = 28,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            dgvTaiKhoan.Columns.Add(new DataGridViewCheckBoxColumn
            { Name = "colTrangThai", HeaderText = "Hoạt động", DataPropertyName = "TrangThai", FillWeight = 18 });
        }

        private void CauHinhBangLichSu()
        {
            dgvLichSu.AutoGenerateColumns = false;
            dgvLichSu.AllowUserToAddRows = false;
            dgvLichSu.ReadOnly = true;
            dgvLichSu.MultiSelect = false;
            dgvLichSu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichSu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichSu.Columns.Clear();

            dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colMaGD", HeaderText = "Mã GD", DataPropertyName = "Id", FillWeight = 20 });
            dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colNhanVienNap", HeaderText = "Nhân viên nạp", DataPropertyName = "TenNhanVien", FillWeight = 50 });
            dgvLichSu.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSoTienNap",
                HeaderText = "Số tiền (đ)",
                DataPropertyName = "SoTienNap",
                FillWeight = 40,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
        }

        // ================= TẢI DỮ LIỆU =================

        private void NapDanhSachNhanVien()
        {
            try
            {
                // Phải đặt DisplayMember/ValueMember trước khi gán DataSource
                cboNhanVien.DisplayMember = "TenNhanVien";
                cboNhanVien.ValueMember = "Id";
                cboNhanVien.DataSource = nhanVienBLL.GetList();
                cboNhanVien.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void TaiDanhSach()
        {
            try
            {
                var ds = bll.GetList().OrderBy(t => t.Id).ToList();
                string tuKhoa = txtTimKiem.Text.Trim();

                if (tuKhoa != "")
                {
                    ds = ds.Where(t =>
                        (t.TenTaiKhoan ?? "").Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        (t.PhanQuyen ?? "").Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                dgvTaiKhoan.DataSource = ds;
                dgvTaiKhoan.ClearSelection();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void TaiLichSu(int taiKhoanId)
        {
            try
            {
                dgvLichSu.DataSource = bll.LayLichSuNap(taiKhoanId);
                dgvLichSu.ClearSelection();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // ================= HỖ TRỢ =================

        private void BaoLoi(Exception ex)
        {
            string noiDung = ex.InnerException?.Message ?? ex.Message;
            MessageBox.Show(noiDung, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // Đọc dữ liệu từ các ô nhập (số dư và Id do BLL tự xử lý)
        private TaiKhoan LayTuForm()
        {
            return new TaiKhoan
            {
                TenTaiKhoan = txtTenTK.Text.Trim(),
                MatKhau = txtMatKhau.Text,
                PhanQuyen = cboPhanQuyen.SelectedItem?.ToString() ?? "",
                SoDu = 0,
                TrangThai = chkTrangThai.Checked
            };
        }

        // Đưa thông tin một tài khoản lên các ô nhập
        private void HienLenForm(TaiKhoan tk)
        {
            taiKhoanDangChon = tk;

            txtTenTK.Text = tk.TenTaiKhoan;
            txtMatKhau.Text = string.IsNullOrEmpty(tk.PasswordHash)
    ? "Chưa thiết lập"
    : "Đã thiết lập";
            cboPhanQuyen.SelectedIndex = cboPhanQuyen.FindStringExact(tk.PhanQuyen);
            txtSoDu.Text = tk.SoDu.ToString("N0");
            chkTrangThai.Checked = tk.TrangThai;

            lblTaiKhoanChon.Text = $"Tài khoản đang chọn: {tk.TenTaiKhoan} (số dư {tk.SoDu:N0}đ)";
            TaiLichSu(tk.Id);
        }

        private void LamMoiForm()
        {
            taiKhoanDangChon = null;

            txtTenTK.Clear();
            txtMatKhau.Clear();
            cboPhanQuyen.SelectedIndex = 0;
            txtSoDu.Clear();
            chkTrangThai.Checked = true;
            numSoTien.Value = 0;

            lblTaiKhoanChon.Text = "Tài khoản đang chọn: (chưa chọn)";
            dgvLichSu.DataSource = null;
            txtTenTK.Focus();
        }

        // Chọn lại dòng của một tài khoản sau khi tải lại bảng
        private void ChonDong(int taiKhoanId)
        {
            foreach (DataGridViewRow dong in dgvTaiKhoan.Rows)
            {
                if (dong.DataBoundItem is TaiKhoan tk && tk.Id == taiKhoanId)
                {
                    dong.Selected = true;
                    dgvTaiKhoan.CurrentCell = dong.Cells[0];
                    HienLenForm(tk);
                    return;
                }
            }

            // Dòng đang bị lọc ẩn (do ô tìm kiếm) thì lấy thẳng từ cơ sở dữ liệu
            var taiKhoan = bll.GetById(taiKhoanId);
            if (taiKhoan != null)
                HienLenForm(taiKhoan);
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvTaiKhoan.Rows[e.RowIndex].DataBoundItem is TaiKhoan tk)
                HienLenForm(tk);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            txtTimKiem.Clear();    // bảng tự tải lại đầy đủ
            TaiDanhSach();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                bll.Add(LayTuForm());
                MessageBox.Show("Thêm tài khoản thành công! Số dư ban đầu là 0đ, hãy dùng mục Nạp tiền để nạp.");
                LamMoiForm();
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (taiKhoanDangChon == null)
            {
                MessageBox.Show("Hãy chọn một tài khoản trong bảng để sửa!");
                return;
            }

            try
            {
                bll.Update(taiKhoanDangChon.Id, LayTuForm());
                MessageBox.Show("Cập nhật thành công!");
                LamMoiForm();
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (taiKhoanDangChon == null)
            {
                MessageBox.Show("Hãy chọn một tài khoản trong bảng để xóa!");
                return;
            }

            var hoi = MessageBox.Show(
                $"Bạn có chắc muốn xóa tài khoản \"{taiKhoanDangChon.TenTaiKhoan}\"?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            try
            {
                bll.Delete(taiKhoanDangChon.Id);
                MessageBox.Show("Đã xóa tài khoản!");
                LamMoiForm();
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.Message ?? ex.Message;
                if (msg.Contains("REFERENCE", StringComparison.OrdinalIgnoreCase))
                    MessageBox.Show("Không thể xóa vì tài khoản này đã có phiên chơi hoặc lịch sử nạp tiền.\n" +
                                    "Hãy bỏ tích \"Đang hoạt động\" rồi bấm Sửa để khóa tài khoản.");
                else
                    BaoLoi(ex);
            }
        }

        private void btnNapTien_Click(object sender, EventArgs e)
        {
            if (taiKhoanDangChon == null)
            {
                MessageBox.Show("Hãy chọn tài khoản cần nạp tiền trong bảng!");
                return;
            }

            if (cboNhanVien.SelectedValue is not int nhanVienId)
            {
                MessageBox.Show("Hãy chọn nhân viên thực hiện!");
                return;
            }

            double soTien = (double)numSoTien.Value;
            if (soTien <= 0)
            {
                MessageBox.Show("Hãy nhập số tiền cần nạp!");
                return;
            }

            var hoi = MessageBox.Show(
                $"Nạp {soTien:N0}đ vào tài khoản \"{taiKhoanDangChon.TenTaiKhoan}\"?",
                "Xác nhận nạp tiền", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            try
            {
                int taiKhoanId = taiKhoanDangChon.Id;

                bll.NapTien(taiKhoanId, nhanVienId, soTien);
                MessageBox.Show("Nạp tiền thành công!");

                numSoTien.Value = 0;
                TaiDanhSach();
                ChonDong(taiKhoanId);   // chọn lại dòng để số dư và lịch sử được cập nhật
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        private void dgvTaiKhoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
