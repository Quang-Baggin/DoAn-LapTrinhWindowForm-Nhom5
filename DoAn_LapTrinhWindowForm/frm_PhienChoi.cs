using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;
using DoAn_LapTrinhWindowForm.UI;
using DoAn_LapTrinhWindowForm.BLL;

namespace DoAn_LapTrinhWindowForm
{
    public partial class frm_PhienChoi : Form
    {
        private readonly PhienChoiBLL phienChoiBLL = new PhienChoiBLL();
        private readonly ThietBiBLL thietBiBLL = new ThietBiBLL();
        private Button[] cacNutMay;
        private System.Windows.Forms.Timer timerTrangThai;
        private Button? nutMayDangChon;
        public frm_PhienChoi()
        {
            InitializeComponent();
        }
        private void frm_PhienChoi_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            cacNutMay = new Button[]
            {
                btnPC01, btnPC02, btnPC03, btnPC04, btnPC05,
                btnPC06, btnPC07, btnPC08, btnPC09, btnPC10,
                btnPC11, btnPC12, btnPC13, btnPC14, btnPC15,
                btnPC16, btnPC17, btnPC18, btnPC19, btnPC20,

                btnPC21, btnPC22, btnPC23, btnPC24, btnPC25,
                btnPC26, btnPC27, btnPC28, btnPC29, btnPC30,
                btnPC31, btnPC32, btnPC33, btnPC34, btnPC35,
                btnPC36, btnPC37, btnPC38, btnPC39, btnPC40,

                btnVIP01, btnVIP02, btnVIP03, btnVIP04,
                btnVIP05, btnVIP06, btnVIP07, btnVIP08
            };

            GanMaThietBiChoNut();

            foreach (Button nut in cacNutMay)
            {
                nut.Click += NutMay_Click;
            }

            CapNhatMauMay();

            timerTrangThai = new System.Windows.Forms.Timer();
            timerTrangThai.Interval = 15000;
            timerTrangThai.Tick += (s, args) => CapNhatMauMay();
            timerTrangThai.Start();

            FormClosed += (s, args) => timerTrangThai.Dispose();
        }

        //Hiển thị thông tin phiên chơi khi bấm vào nút máy
        private void NutMay_Click(object sender, EventArgs e)
        {
            Button nutDuocBam = (Button)sender;

            // PC01 -> 1, PC02 -> 2, ...
            if (nutDuocBam.Tag is not int maMay)
            {
                MessageBox.Show($"Không tìm thấy thiết bị cho nút {nutDuocBam.Text}.");
                return;
            }

            nutMayDangChon = nutDuocBam;

            DateTime hienTai = DateTime.Now;

            var phien = phienChoiBLL.LayPhienTheoMay(maMay, hienTai);

            lblTenMay.Text = nutDuocBam.Text;

            if (phien == null)
            {
                lblTrangThai.Text = "Trạng thái: Máy trống";
                lblTrangThai.ForeColor = Color.ForestGreen;

                lblKhachHang.Text = "Khách hàng: --";
                lblTaiKhoan.Text = "Tài khoản: --";
                lblGioBatDau.Text = "Giờ bắt đầu: --";
                lblThoiGian.Text = "Đã chơi: --";
                lblConLai.Text = "Còn lại: --";
                lblSoDu.Text = "Số dư: --";
                lblDonGia.Text = "Đơn giá: --";
                lblTamTinh.Text = "Tiền tạm tính: --";

                return;
            }

            var thongTin = phienChoiBLL.TinhThongTinPhien(phien, hienTai);

            if (thongTin.DaDat)
            {
                TimeSpan choDenGioBatDau = thongTin.ChoBatDau;
                double tienDuKien = thongTin.Tien;

                lblTrangThai.Text = "Trạng thái: Đã đặt";
                lblTrangThai.ForeColor = Color.Goldenrod;

                lblKhachHang.Text = $"Khách hàng: {phien.TaiKhoan.TenTaiKhoan}";
                lblTaiKhoan.Text = $"Tài khoản: {phien.TaiKhoan.TenTaiKhoan}";
                lblGioBatDau.Text =
                    $"Giờ bắt đầu: {phien.ThoiGianBatDau:HH:mm dd/MM/yyyy}";
                lblThoiGian.Text = $"Đã chơi: Chưa bắt đầu";
                lblConLai.Text =
                    $"Bắt đầu sau: {(int)choDenGioBatDau.TotalMinutes} phút";
                lblSoDu.Text = $"Số dư: {phien.TaiKhoan.SoDu:N0}đ";
                lblDonGia.Text = $"Đơn giá: {phien.ThietBi.Gia:N0}đ/giờ";
                lblTamTinh.Text = $"Tiền dự kiến: {tienDuKien:N0}đ";

                return;
            }

            TimeSpan daChoi = thongTin.DaChoi;
            TimeSpan conLai = thongTin.ConLai;
            double tienTamTinh = thongTin.Tien;

            lblTrangThai.Text = "Trạng thái: Đang chơi";
            lblTrangThai.ForeColor = Color.Firebrick;

            // Model hiện chỉ lưu tên tài khoản, chưa có tên thật khách hàng
            lblKhachHang.Text = $"Khách hàng: {phien.TaiKhoan.TenTaiKhoan}";
            lblTaiKhoan.Text = $"Tài khoản: {phien.TaiKhoan.TenTaiKhoan}";
            lblGioBatDau.Text =
                $"Giờ bắt đầu: {phien.ThoiGianBatDau:HH:mm dd/MM/yyyy}";
            lblThoiGian.Text = $"Đã chơi: {(int)daChoi.TotalMinutes} phút";
            lblConLai.Text = $"Còn lại: {(int)conLai.TotalMinutes} phút";
            lblSoDu.Text = $"Số dư: {phien.TaiKhoan.SoDu:N0}đ";
            lblDonGia.Text = $"Đơn giá: {phien.ThietBi.Gia:N0}đ/giờ";
            lblTamTinh.Text = $"Tiền tạm tính: {tienTamTinh:N0}đ";
        }

        // Cập nhật màu nút máy dựa trên trạng thái phiên chơi
        private void CapNhatMauMay()
        {
            DateTime hienTai = DateTime.Now;

            var cacPhien = phienChoiBLL.LayPhienChuaKetThuc(hienTai);

            foreach (Button nut in cacNutMay)
            {
                if (nut.Tag is not int maMay)
                {
                    nut.BackColor = Color.LightGray;
                    continue;
                }

                string trangThai = phienChoiBLL.XacDinhTrangThai(
                    maMay, cacPhien, hienTai);

                switch (trangThai)
                {
                    case "Đang chơi":
                        nut.BackColor = Color.IndianRed;
                        break;

                    case "Đã đặt":
                        nut.BackColor = Color.Gold;
                        break;

                    default:
                        nut.BackColor = Color.LightGreen;
                        break;
                }
            }
        }
        private void GanMaThietBiChoNut()
        {
            var danhSachThietBi = thietBiBLL.LayDanhSachThietBi();

            foreach (Button nut in cacNutMay)
            {
                string tenThietBi;

                if (nut.Text.StartsWith("VIP"))
                {
                    tenThietBi = nut.Text;
                }
                else
                {
                    int soMay = int.Parse(nut.Text.Substring(2));
                    tenThietBi = $"May tinh Gaming {soMay:00}";
                }

                var thietBi = danhSachThietBi
                    .FirstOrDefault(tb => tb.TenThietBi == tenThietBi);

                nut.Tag = thietBi?.Id;
            }
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            CapNhatMauMay();

            if (nutMayDangChon != null)
            {
                NutMay_Click(nutMayDangChon, EventArgs.Empty);
            }
        }

        private void btnNgatPhien_Click(object sender, EventArgs e)
        {
            if (nutMayDangChon == null ||
                nutMayDangChon.Tag is not int maMay)
            {
                MessageBox.Show("Hãy chọn một máy trước.");
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                $"Bạn có chắc muốn ngắt phiên tại {nutMayDangChon.Text} không?",
                "Xác nhận ngắt phiên",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes)
                return;

            bool thanhCong = phienChoiBLL.NgatPhien(maMay);

            if (!thanhCong)
            {
                MessageBox.Show("Máy này hiện không có phiên đang chơi để ngắt.");
                CapNhatMauMay();
                NutMay_Click(nutMayDangChon, EventArgs.Empty);
                return;
            }

            MessageBox.Show("Ngắt phiên thành công.");

            CapNhatMauMay();
            NutMay_Click(nutMayDangChon, EventArgs.Empty);
        }

        private void btnGiaHan_Click(object sender, EventArgs e)
        {
            if (nutMayDangChon == null ||
                nutMayDangChon.Tag is not int maMay)
            {
                MessageBox.Show("Hãy chọn một máy trước.");
                return;
            }

            Button mayDuocChon = nutMayDangChon;

            DateTime hienTai = DateTime.Now;
            var phien = phienChoiBLL.LayPhienTheoMay(maMay, hienTai);

            if (phien == null || phien.ThoiGianBatDau > hienTai)
            {
                MessageBox.Show("Chỉ có thể gia hạn hoặc nạp tiền cho máy đang chơi.");
                return;
            }

            using var formGiaHan = new frm_GiaHanPhienChoi();

            if (formGiaHan.ShowDialog(this) != DialogResult.OK)
                return;

            bool thanhCong;

            if (formGiaHan.ChonGiaHanTheoGio)
            {
                thanhCong = phienChoiBLL.GiaHanTheoGio(
                    maMay, (double)formGiaHan.SoGio);
            }
            else
            {
                thanhCong = phienChoiBLL.NapTienTheoMay(
                    maMay, (double)formGiaHan.SoTien);
            }

            if (!thanhCong)
            {
                MessageBox.Show("Không thể thực hiện. Hãy kiểm tra phiên và giá trị nhập.");
                CapNhatMauMay();
                NutMay_Click(mayDuocChon, EventArgs.Empty);
                return;
            }

            MessageBox.Show("Thực hiện thành công.");

            CapNhatMauMay();
            NutMay_Click(mayDuocChon, EventArgs.Empty);
        }
    }
}
