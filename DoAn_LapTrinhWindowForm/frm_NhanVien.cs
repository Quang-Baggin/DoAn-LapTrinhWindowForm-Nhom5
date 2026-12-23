using DoAn_LapTrinhWindowForm.BLL;
using DoAn_LapTrinhWindowForm.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DoAn_LapTrinhWindowForm
{
    public partial class frm_NhanVien : Form
    {
        private readonly NhanVienBLL bll = new NhanVienBLL();
        private int? idDangChon = null;
        public frm_NhanVien()
        {
            InitializeComponent();
            CauHinhChucVu();
            CauHinhBang();
        }

        private void frm_NhanVien_Load(object sender, EventArgs e)
        {
            TaiDanhSach();
        }
        // ---------- Cấu hình ô chọn chức vụ ----------
        private void CauHinhChucVu()
        {
            cbmChucVu.DropDownStyle = ComboBoxStyle.DropDownList;   // chỉ cho chọn, không cho gõ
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
            { Name = "colId", HeaderText = "Mã", DataPropertyName = "Id", FillWeight = 15 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colTen", HeaderText = "Tên nhân viên", DataPropertyName = "TenNhanVien", FillWeight = 40 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colSDT", HeaderText = "Số điện thoại", DataPropertyName = "SDT", FillWeight = 25 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colChucVu", HeaderText = "Chức vụ", DataPropertyName = "ChucVu", FillWeight = 25 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "colDiaChi", HeaderText = "Địa chỉ", DataPropertyName = "DiaChi", FillWeight = 40 });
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
            return new NhanVien
            {
                TenNhanVien = textBox1.Text.Trim(),
                SDT = textBox2.Text.Trim(),
                ChucVu = cbmChucVu.SelectedItem?.ToString() ?? "",
                DiaChi = textBox4.Text.Trim()
            };
        }

        private void LamMoiForm()
        {
            textBox1.Clear();
            textBox2.Clear();
            cbmChucVu.SelectedIndex = -1;
            textBox4.Clear();
            idDangChon = null;
            textBox1.Focus();
        }

        private void BaoLoi(Exception ex)
        {
            string noiDung = ex.InnerException?.Message ?? ex.Message;
            MessageBox.Show(noiDung, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnAdd_Click(object sender, EventArgs e)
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

        private void btnAlter_Click(object sender, EventArgs e)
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

        private void btnDelete_Click(object sender, EventArgs e)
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

        private void btnEnter_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView1.Rows[e.RowIndex].DataBoundItem is NhanVien nv)
            {
                idDangChon = nv.Id;
                textBox1.Text = nv.TenNhanVien;
                textBox2.Text = nv.SDT;
                cbmChucVu.SelectedIndex = cbmChucVu.FindStringExact(nv.ChucVu);
                textBox4.Text = nv.DiaChi;
            }
        }

        private void btnRefesh_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            txtSearch.Clear();     // xóa từ khóa tìm kiếm
            TaiDanhSach();         // tải lại đầy đủ danh sách
            dataGridView1.ClearSelection();
        }
    }
}
