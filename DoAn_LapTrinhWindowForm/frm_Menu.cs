using System.ComponentModel;
using System.Globalization;
using System.Text;
using DoAn_LapTrinhWindowForm.BLL;

namespace DoAn_LapTrinhWindowForm
{
    public partial class frm_Menu : Form
    {
        private readonly DichVuBLL dichVuBLL = new DichVuBLL();

        private readonly CultureInfo tienViet =
            CultureInfo.GetCultureInfo("vi-VN");

        public frm_Menu()
        {
            InitializeComponent();

            Load += frm_Menu_Load;

            btn_All.Click += (s, e) => ChonLoaiMon(btn_All, null);
            btn_Food.Click += (s, e) => ChonLoaiMon(btn_Food, "Đồ ăn");
            btn_Drink.Click += (s, e) => ChonLoaiMon(btn_Drink, "Đồ uống");
            btn_Combo.Click += (s, e) => ChonLoaiMon(btn_Combo, "Combo");

            textBox1.TextChanged += (s, e) => LocTheoTuKhoa();

            dgvGioHang.KeyDown += dgvGioHang_KeyDown;
            btn_ThanhToan.Click += btn_ThanhToan_Click;
        }

        private void frm_Menu_Load(object? sender, EventArgs e)
        {
            if (DesignMode ||
                LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            colDonGia.DefaultCellStyle.Format = "N0";
            colDonGia.DefaultCellStyle.FormatProvider = tienViet;

            colThanhTien.DefaultCellStyle.Format = "N0";
            colThanhTien.DefaultCellStyle.FormatProvider = tienViet;

            HienThiMonAn();
            CapNhatTongTien();
        }

        // Hiển thị món ăn từ BLL
        private void HienThiMonAn(string? loaiMon = null)
        {
            flpMonAn.SuspendLayout();

            try
            {
                foreach (Control control in
                    flpMonAn.Controls.Cast<Control>().ToArray())
                {
                    flpMonAn.Controls.Remove(control);
                    control.Dispose();
                }

                var danhSach =
                    dichVuBLL.LayDanhSachMonAn(loaiMon);

                foreach (var dichVu in danhSach)
                {
                    frm_MonAnControl monAn =
                        new frm_MonAnControl();

                    monAn.GanDuLieu(
                        dichVu.TenDichVu,
                        (decimal)dichVu.Gia);

                    monAn.GanHinhAnh(dichVu.HinhAnh);

                    monAn.Tag = dichVu.Id;
                    monAn.ThemMon += MonAn_ThemMon;

                    flpMonAn.Controls.Add(monAn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải món ăn: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                flpMonAn.ResumeLayout(true);
            }

            LocTheoTuKhoa();
        }

        // Chọn danh mục món ăn
        private void ChonLoaiMon(Button nutChon, string? loaiMon)
        {
            Button[] danhSachNut =
            {
                btn_All, btn_Food, btn_Drink, btn_Combo
            };

            foreach (Button nut in danhSachNut)
            {
                nut.BackColor = nut == nutChon
                    ? Color.FromArgb(37, 99, 168)
                    : Color.White;

                nut.ForeColor = nut == nutChon
                    ? Color.White
                    : Color.FromArgb(54, 70, 91);
            }

            HienThiMonAn(loaiMon);
        }

        // Tìm kiếm món ăn
        private void LocTheoTuKhoa()
        {
            string tuKhoa = ChuanHoa(textBox1.Text);

            flpMonAn.SuspendLayout();

            try
            {
                foreach (var monAn in
                    flpMonAn.Controls.OfType<frm_MonAnControl>())
                {
                    monAn.Visible =
                        ChuanHoa(monAn.TenMon).Contains(tuKhoa);
                }
            }
            finally
            {
                flpMonAn.ResumeLayout(true);
            }
        }

        // Hỗ trợ tìm kiếm tiếng Việt không dấu
        private static string ChuanHoa(string chuoi)
        {
            string text = chuoi.Trim()
                .ToLowerInvariant()
                .Replace('đ', 'd')
                .Normalize(NormalizationForm.FormD);

            var ketQua = new StringBuilder();

            foreach (char c in text)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c)
                    != UnicodeCategory.NonSpacingMark)
                {
                    ketQua.Append(c);
                }
            }

            return ketQua.ToString()
                .Normalize(NormalizationForm.FormC);
        }

        // Thêm món vào giỏ hàng
        private void MonAn_ThemMon(object? sender, EventArgs e)
        {
            if (sender is not frm_MonAnControl monAn ||
                monAn.Tag is not int id)
                return;

            var dong = dgvGioHang.Rows
                .Cast<DataGridViewRow>()
                .FirstOrDefault(r =>
                    r.Tag is int maMon && maMon == id);

            if (dong != null)
            {
                // Món đã có thì tăng số lượng
                int soLuong = Convert.ToInt32(
                    dong.Cells["colSoLuong"].Value) + 1;

                decimal donGia = Convert.ToDecimal(
                    dong.Cells["colDonGia"].Value);

                dong.Cells["colSoLuong"].Value = soLuong;

                dong.Cells["colThanhTien"].Value =
                    soLuong * donGia;
            }
            else
            {
                // Món chưa có thì thêm dòng mới
                int index = dgvGioHang.Rows.Add(
                    monAn.TenMon,
                    monAn.Gia,
                    1,
                    monAn.Gia);

                dgvGioHang.Rows[index].Tag = id;
            }

            CapNhatTongTien();
        }

        // Tính tổng tiền
        private decimal TinhTongTien()
        {
            decimal tongTien = 0;

            foreach (DataGridViewRow dong in dgvGioHang.Rows)
            {
                tongTien += Convert.ToDecimal(
                    dong.Cells["colThanhTien"].Value);
            }

            return tongTien;
        }

        private void CapNhatTongTien()
        {
            lblTongTien.Text =
                TinhTongTien().ToString("N0", tienViet) + " đ";

            btn_ThanhToan.Enabled =
                dgvGioHang.Rows.Count > 0;
        }

        // Xóa món khỏi giỏ hàng bằng phím Delete
        private void dgvGioHang_KeyDown(
            object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete &&
                dgvGioHang.SelectedRows.Count > 0)
            {
                dgvGioHang.Rows.Remove(
                    dgvGioHang.SelectedRows[0]);

                CapNhatTongTien();

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        // Thanh toán demo
        private void btn_ThanhToan_Click(
            object? sender, EventArgs e)
        {
            if (dgvGioHang.Rows.Count == 0)
                return;

            string tongTien =
                TinhTongTien().ToString("N0", tienViet) + " đ";

            DialogResult ketQua = MessageBox.Show(
                $"Tổng tiền: {tongTien}\nXác nhận giỏ hàng (demo)?",
                "Thanh toán",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                dgvGioHang.Rows.Clear();
                CapNhatTongTien();

                MessageBox.Show(
                    "Đã xác nhận giỏ hàng (demo).",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}