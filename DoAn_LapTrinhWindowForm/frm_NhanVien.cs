using ClosedXML.Excel;
using DoAn_LapTrinhWindowForm.BLL;
using DoAn_LapTrinhWindowForm.models;
using System.Diagnostics;

namespace DoAn_LapTrinhWindowForm
{
    public partial class frm_NhanVien : Form
    {
        private readonly NhanVienBLL bll = new NhanVienBLL();
        private int? idDangChon = null;   // Id của nhân viên đang được chọn trong bảng

        public frm_NhanVien()
        {
            InitializeComponent();

            this.Text = "Quản lý nhân viên";
            groupBox1.Text = "Thông tin nhân viên";

            CauHinhChucVu();
            CauHinhBang();

            // Gắn sự kiện (Designer chưa gắn nên không bị chạy 2 lần)
            this.Load += frm_NhanVien_Load;
            btnAdd.Click += btnAdd_Click;
            btnAlter.Click += btnAlter_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefesh.Click += btnRefesh_Click;
            btnXuatExcel.Click += btnXuatExcel_Click_1;
            btnEnter.Click += btnEnter_Click;
            txtSearch.TextChanged += txtSearch_TextChanged;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void frm_NhanVien_Load(object? sender, EventArgs e)
        {
            TaiDanhSach();
        }

        // ---------- Cấu hình ô chọn chức vụ ----------
        private void CauHinhChucVu()
        {
            cbmChucVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cbmChucVu.Items.Clear();
            // Sửa danh sách này theo đúng đề bài của bạn
            cbmChucVu.Items.AddRange(new object[] { "Quản lý", "Thu ngân", "Phục vụ", "Kỹ thuật" });
            cbmChucVu.SelectedIndex = -1;
        }

        // ---------- Cấu hình bảng ----------
        private void CauHinhBang()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colId", HeaderText = "Mã", DataPropertyName = "Id", FillWeight = 12 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colTen", HeaderText = "Tên nhân viên", DataPropertyName = "TenNhanVien", FillWeight = 35 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colSDT", HeaderText = "Số điện thoại", DataPropertyName = "SDT", FillWeight = 22 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colChucVu", HeaderText = "Chức vụ", DataPropertyName = "ChucVu", FillWeight = 20 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colDiaChi", HeaderText = "Địa chỉ", DataPropertyName = "DiaChi", FillWeight = 35 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colLuong",
                HeaderText = "Lương cơ bản",
                DataPropertyName = "LuongCoBan",
                FillWeight = 25,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
        }

        // ---------- Tải danh sách (có lọc theo ô tìm kiếm) ----------
        private void TaiDanhSach()
        {
            try
            {
                var ds = bll.GetList();
                string tuKhoa = txtSearch.Text.Trim();

                if (tuKhoa != "")
                {
                    ds = ds.Where(n =>
                        (n.TenNhanVien ?? "").Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        (n.SDT ?? "").Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        (n.ChucVu ?? "").Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                        (n.DiaChi ?? "").Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                dataGridView1.DataSource = ds;
                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // ---------- Đọc dữ liệu từ các ô nhập ----------
        private NhanVien LayTuForm()
        {
            // Nếu người dùng nhập chữ thay vì số thì gán -1 để BLL báo lỗi
            decimal luong = decimal.TryParse(txtLuong.Text.Trim(), out var l) ? l : -1;

            return new NhanVien
            {
                TenNhanVien = txtTen.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                ChucVu = cbmChucVu.SelectedItem?.ToString() ?? "",
                DiaChi = txtDiaChi.Text.Trim(),
                LuongCoBan = luong
            };
        }

        private void LamMoiForm()
        {
            txtTen.Clear();
            txtSDT.Clear();
            cbmChucVu.SelectedIndex = -1;
            txtDiaChi.Clear();
            txtLuong.Clear();
            idDangChon = null;
            txtTen.Focus();
        }

        private void BaoLoi(Exception ex)
        {
            string noiDung = ex.InnerException?.Message ?? ex.Message;
            MessageBox.Show(noiDung, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        // ---------- Thêm ----------
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                bll.Add(LayTuForm());
                MessageBox.Show("Thêm nhân viên thành công!");
                LamMoiForm();
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // ---------- Sửa ----------
        private void btnAlter_Click(object? sender, EventArgs e)
        {
            if (idDangChon == null)
            {
                MessageBox.Show("Hãy chọn một nhân viên trong bảng để sửa!");
                return;
            }

            try
            {
                var nv = LayTuForm();
                nv.Id = idDangChon.Value;     // bắt buộc gán Id, nếu không sẽ bị lỗi khi lưu
                bll.Update(idDangChon.Value, nv);
                MessageBox.Show("Cập nhật thành công!");
                LamMoiForm();
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

        // ---------- Xóa ----------
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (idDangChon == null)
            {
                MessageBox.Show("Hãy chọn một nhân viên trong bảng để xóa!");
                return;
            }

            var hoi = MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận",
                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi != DialogResult.Yes) return;

            try
            {
                bll.Delete(idDangChon.Value);
                MessageBox.Show("Đã xóa nhân viên!");
                LamMoiForm();
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException?.Message ?? ex.Message;
                if (msg.Contains("REFERENCE", StringComparison.OrdinalIgnoreCase))
                    MessageBox.Show("Không thể xóa vì nhân viên này đã có hóa đơn hoặc phiên xử lý!");
                else
                    BaoLoi(ex);
            }
        }

        // ---------- Làm mới ----------
        private void btnRefesh_Click(object? sender, EventArgs e)
        {
            LamMoiForm();
            txtSearch.Clear();     // xóa từ khóa tìm kiếm (bảng tự tải lại đầy đủ)
            TaiDanhSach();
        }

        // ---------- Tìm kiếm ----------
        private void btnEnter_Click(object? sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            TaiDanhSach();   // vừa gõ vừa lọc
        }

        // ---------- Bấm vào dòng trong bảng thì hiện lên ô nhập ----------
        private void dataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is NhanVien nv)
            {
                idDangChon = nv.Id;
                txtTen.Text = nv.TenNhanVien;
                txtSDT.Text = nv.SDT;
                cbmChucVu.SelectedIndex = cbmChucVu.FindStringExact(nv.ChucVu);
                txtDiaChi.Text = nv.DiaChi;
                txtLuong.Text = (nv.LuongCoBan ?? 0).ToString("0");
            }
        }

        // ---------- Xuất bảng lương ra Excel ----------
        private void btnXuatExcel_Click_1(object? sender, EventArgs e)
        {
            try
            {
                var ds = bll.GetList();
                if (ds.Count == 0)
                {
                    MessageBox.Show("Không có nhân viên nào để xuất!");
                    return;
                }

                using var hopLuu = new SaveFileDialog
                {
                    Filter = "Excel (*.xlsx)|*.xlsx",
                    FileName = $"BangLuong_{DateTime.Now:yyyyMMdd}.xlsx"
                };
                if (hopLuu.ShowDialog() != DialogResult.OK) return;

                ExcelNhanVien.XuatBangLuong(ds, hopLuu.FileName);   // việc tạo Excel nằm bên file riêng

                var hoi = MessageBox.Show("Xuất file thành công! Bạn có muốn mở file ngay không?",
                                          "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (hoi == DialogResult.Yes)
                    Process.Start(new ProcessStartInfo(hopLuu.FileName) { UseShellExecute = true });
            }
            catch (IOException)
            {
                MessageBox.Show("Không ghi được file. Nếu file đang mở trong Excel thì hãy đóng lại rồi thử lại!");
            }
            catch (Exception ex)
            {
                BaoLoi(ex);
            }
        }

       
    }
}