using DoAn_LapTrinhWindowForm.BLL;
using DoAn_LapTrinhWindowForm.DAL.models;
using System.Reflection;

namespace DoAn_LapTrinhWindowForm
{
    public partial class frm_SoDoMay : Form
    {
        private readonly ThietBiBLL thietBiBLL = new ThietBiBLL();
        private List<ThietBi> danhSachGoc = new();

        public frm_SoDoMay()
        {
            InitializeComponent();
        }

        private void frm_SoDoMay_Load(object sender, EventArgs e)
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Tất cả trạng thái");
            cboTrangThai.Items.Add("Hoạt động");
            cboTrangThai.Items.Add("Bảo trì");
            cboTrangThai.Items.Add("Sửa chữa");
            cboTrangThai.Items.Add("Hỏng");
            cboTrangThai.Items.Add("Ngừng sử dụng");
            cboTrangThai.SelectedIndex = 0;

            // Phân chia lại chiều cao các khu vực
            pnlTongQuan.Height = 200;
            pnlDanhSach.Height = 365;

            // Thu gọn bảng danh sách để dành chỗ cho phần chi tiết
            dgvThietBi.Height = 220;

            // Cấu hình vùng hiển thị chi tiết
            flpChiTiet.Location = new Point(31, 115);
            flpChiTiet.Size = new Size(
                pnlChiTiet.ClientSize.Width - 62,
                pnlChiTiet.ClientSize.Height - 135
            );

            flpChiTiet.Anchor = AnchorStyles.Top
                              | AnchorStyles.Bottom
                              | AnchorStyles.Left
                              | AnchorStyles.Right;

            flpChiTiet.FlowDirection = FlowDirection.LeftToRight;
            flpChiTiet.WrapContents = true;
            flpChiTiet.AutoScroll = true;

            TaiDanhSachThietBi();
        }

        private void TaiDanhSachThietBi()
        {
            try
            {
                danhSachGoc = thietBiBLL.LayDanhSachThietBi() ?? new List<ThietBi>();
                CapNhatThongKe();
                LocDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách thiết bị.\n" + ex.Message,
                    "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatThongKe()
        {
            lblTongSo.Text = danhSachGoc.Count.ToString();
            lblSoHoatDong.Text = danhSachGoc.Count(x => LaTrangThai(x, "hoạt động", "đang hoạt động")).ToString();
            lblSoBaoTri.Text = danhSachGoc.Count(x => LaTrangThai(x, "bảo trì", "đang bảo trì")).ToString();
            lblSoHong.Text = danhSachGoc.Count(x => LaTrangThai(x, "hỏng", "đang sửa chữa", "sửa chữa")).ToString();
        }

        private static bool LaTrangThai(ThietBi tb, params string[] cacTrangThai)
        {
            string trangThai = (tb.TrangThai ?? "").Trim();
            return cacTrangThai.Any(x => trangThai.Equals(x, StringComparison.OrdinalIgnoreCase));
        }

        private void LocDanhSach()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            string trangThai = cboTrangThai.SelectedItem?.ToString() ?? "Tất cả trạng thái";

            var ketQua = danhSachGoc.Where(tb =>
            {
                bool khopTuKhoa = string.IsNullOrWhiteSpace(tuKhoa)
                    || (GiaTri(tb, "MaThietBi")?.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ?? false)
                    || (tb.TenThietBi?.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ?? false);

                bool khopTrangThai = trangThai == "Tất cả trạng thái"
                    || string.Equals(tb.TrangThai, trangThai, StringComparison.OrdinalIgnoreCase)
                    || (trangThai == "Hoạt động" && LaTrangThai(tb, "đang hoạt động"))
                    || (trangThai == "Bảo trì" && LaTrangThai(tb, "đang bảo trì"));

                return khopTuKhoa && khopTrangThai;
            }).ToList();

            dgvThietBi.DataSource = null;
            dgvThietBi.Columns.Clear();
            dgvThietBi.AutoGenerateColumns = false;
            ThemCot("Id", "ID", 55);
            ThemCot("MaThietBi", "Mã thiết bị", 100);
            ThemCot("TenThietBi", "Tên thiết bị", 180);
            ThemCot("LoaiThietBi", "Loại", 110);
            ThemCot("ViTri", "Vị trí", 110);
            ThemCot("TrangThai", "Trạng thái", 110);
            ThemCot("Gia", "Giá nhập", 100);
            ThemCot("NgayNhap", "Ngày nhập", 110);
            dgvThietBi.DataSource = ketQua;

            if (dgvThietBi.Columns.Contains("Gia"))
                dgvThietBi.Columns["Gia"].DefaultCellStyle.Format = "N0";
            if (dgvThietBi.Columns.Contains("NgayNhap"))
                dgvThietBi.Columns["NgayNhap"].DefaultCellStyle.Format = "dd/MM/yyyy";

            if (dgvThietBi.Rows.Count > 0)
            {
                dgvThietBi.ClearSelection();
                dgvThietBi.Rows[0].Selected = true;
                HienThiChiTiet(dgvThietBi.Rows[0].DataBoundItem as ThietBi);
            }
            else
            {
                HienThiChiTiet(null);
            }
        }

        private void ThemCot(string propertyName, string header, int minWidth)
        {
            // Chỉ tạo cột nếu thuộc tính đã có trong class ThietBi.
            if (typeof(ThietBi).GetProperty(propertyName) == null) return;
            dgvThietBi.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = propertyName,
                DataPropertyName = propertyName,
                HeaderText = header,
                MinimumWidth = minWidth,
                SortMode = DataGridViewColumnSortMode.Automatic
            });
        }

        private void HienThiChiTiet(ThietBi? thietBi)
        {
            flpChiTiet.Controls.Clear();

            if (thietBi == null)
            {
                lblHuongDan.Text = "Chưa có thiết bị được chọn.";
                return;
            }

            lblHuongDan.Text = $"Đang xem: {thietBi.TenThietBi}";

            string[,] cacTruong =
            {
        // Thông tin cơ bản
        { "Id", "ID thiết bị" },
        { "MaThietBi", "Mã thiết bị" },
        { "TenThietBi", "Tên thiết bị" },
        { "LoaiThietBi", "Loại thiết bị" },
        { "ViTri", "Vị trí" },
        { "TrangThai", "Trạng thái" },

        // Thông tin nhập và bảo hành
        { "Gia", "Giá nhập" },
        { "NgayNhap", "Ngày nhập" },
        { "HanBaoHanh", "Hạn bảo hành" },

        // Cấu hình máy
        { "CPU", "CPU" },
        { "RAM", "RAM" },
        { "GPU", "Card đồ họa" },
        { "Mainboard", "Mainboard" },
        { "OCung", "Ổ cứng" },

        // Lịch bảo trì
        { "NgayBaoTriGanNhat", "Bảo trì gần nhất" },
        { "NgayBaoTriTiepTheo", "Bảo trì tiếp theo" }
    };

            for (int i = 0; i < cacTruong.GetLength(0); i++)
            {
                string property = cacTruong[i, 0];
                string caption = cacTruong[i, 1];

                string value = GiaTri(thietBi, property);

                flpChiTiet.Controls.Add(
                    TaoOChiTiet(caption, value)
                );
            }
        }

        private static string? GiaTri(object doiTuong, string propertyName)
        {
            PropertyInfo? property =
       doiTuong.GetType().GetProperty(propertyName);

            object? value = property?.GetValue(doiTuong);

            // Không có dữ liệu thì để trống
            if (value == null)
                return "";

            // Xử lý ngày tháng
            if (value is DateTime date)
            {
                if (date == DateTime.MinValue)
                    return "";

                return date.ToString("dd/MM/yyyy");
            }

            // Xử lý giá tiền
            if (value is double || value is decimal)
                return Convert.ToDecimal(value).ToString("N0");

            return value.ToString() ?? "";
        }

        private static Control TaoOChiTiet(string tieuDe, string noiDung)
        {
            Panel panel = new Panel
            {
                Width = 250,
                Height = 76,
                Margin = new Padding(0, 0, 12, 10),
                Padding = new Padding(10),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTieuDe = new Label
            {
                Text = tieuDe,
                AutoSize = false,
                Location = new Point(10, 8),
                Size = new Size(225, 20),
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 8.5F)
            };

            Label lblNoiDung = new Label
            {
                Text = noiDung,
                AutoSize = false,
                Location = new Point(10, 31),
                Size = new Size(225, 35),
                ForeColor = Color.FromArgb(35, 48, 68),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                AutoEllipsis = true
            };

            panel.Controls.Add(lblTieuDe);
            panel.Controls.Add(lblNoiDung);

            return panel;
        }

        private void dgvThietBi_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvThietBi.CurrentRow?.DataBoundItem is ThietBi thietBi)
                HienThiChiTiet(thietBi);
        }

        private void txtTimKiem_TextChanged(object? sender, EventArgs e) => LocDanhSach();
        private void cboTrangThai_SelectedIndexChanged(object? sender, EventArgs e) => LocDanhSach();
        private void btnTaiLai_Click(object? sender, EventArgs e) => TaiDanhSachThietBi();

        // Các nút CRUD sẽ nối với DAL/BLL sau khi hoàn thiện phần lưu dữ liệu.
        private void btnThem_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Phần thêm thiết bị sẽ được nối với form nhập liệu và chức năng lưu database ở bước tiếp theo.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (dgvThietBi.CurrentRow?.DataBoundItem is not ThietBi)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần sửa.");
                return;
            }
            MessageBox.Show("Đã chọn thiết bị. Phần cập nhật sẽ được nối với form nhập liệu ở bước tiếp theo.");
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvThietBi.CurrentRow?.DataBoundItem is not ThietBi)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần xóa.");
                return;
            }
            MessageBox.Show("Chưa bật chức năng xóa để tránh ảnh hưởng dữ liệu phiên chơi đang liên kết.");
        }
    }
}
