using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DoAn_LapTrinhWindowForm.BLL;
using System.Linq;

namespace DoAn_LapTrinhWindowForm
{
    public partial class frm_BaoCaoThongKe : Form
    {
        private readonly BaoCaoThongKeBLL baoCaoBLL = new();
        public frm_BaoCaoThongKe()
        {
            InitializeComponent();
        }

        private void frm_BaoCaoThongKe_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today;

            HienThiBaoCao();
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            HienThiBaoCao();
        }
        private void HienThiBaoCao()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            if (denNgay < tuNgay)
            {
                MessageBox.Show(
                    "Đến ngày phải lớn hơn hoặc bằng từ ngày.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                var ketQua = baoCaoBLL.LayBaoCao(
                    tuNgay, denNgay);


                VeBieuDoDoanhThu(ketQua);

                lblTongDoanhThu.Text =
                    $"{ketQua.TongDoanhThu:N0} VNĐ";

                lblDoanhThuMay.Text =
                    $"{ketQua.DoanhThuMay:N0} VNĐ";

                lblDoanhThuDoAn.Text =
                    $"{ketQua.DoanhThuDoAn:N0} VNĐ";

                lblTongPhien.Text =
                    ketQua.TongPhien.ToString();

                dgvMonAnBanChay.DataSource = null;
                dgvMonAnBanChay.Columns.Clear();
                dgvMonAnBanChay.AutoGenerateColumns = true;

                dgvMonAnBanChay.DataSource = ketQua.Top10Mon;

                dgvMonAnBanChay.Columns["TenMon"].HeaderText = "Tên món";
                dgvMonAnBanChay.Columns["SoLuong"].HeaderText = "Số lượng bán";
                dgvMonAnBanChay.Columns["DoanhThu"].HeaderText = "Doanh thu";

                dgvMonAnBanChay.Columns["DoanhThu"].DefaultCellStyle.Format = "N0";

                dgvMonAnBanChay.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvMonAnBanChay.ReadOnly = true;
                dgvMonAnBanChay.AllowUserToAddRows = false;
                dgvMonAnBanChay.RowHeadersVisible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải báo cáo.\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void VeBieuDoDoanhThu(KetQuaBaoCao ketQua)
        {
            var plot = formsPlotDoanhThu.Plot;

            plot.Clear();
            plot.Legend.ManualItems.Clear();

            bool theoThang = ketQua.BieuDoTheoThang;

            var duLieu = ketQua.DuLieuBieuDo;

            var mauMay = ScottPlot.Color.FromHex("#3563E9");
            var mauDoAn = ScottPlot.Color.FromHex("#F59E0B");

            var bars = new List<ScottPlot.Bar>();
            var ticks = new List<ScottPlot.Tick>();

            int buocNhan = Math.Max(1,
                (int)Math.Ceiling(duLieu.Count / 12.0));

            for (int i = 0; i < duLieu.Count; i++)
            {
                bars.Add(new ScottPlot.Bar
                {
                    Position = i - 0.2,
                    Value = duLieu[i].DoanhThuMay,
                    Size = 0.38,
                    FillColor = mauMay
                });

                bars.Add(new ScottPlot.Bar
                {
                    Position = i + 0.2,
                    Value = duLieu[i].DoanhThuDoAn,
                    Size = 0.38,
                    FillColor = mauDoAn
                });

                if (i % buocNhan == 0)
                {
                    string nhan = theoThang
                        ? duLieu[i].Ngay.ToString("MM/yyyy")
                        : duLieu[i].Ngay.ToString("dd/MM");

                    ticks.Add(new ScottPlot.Tick(i, nhan));
                }
            }

            if (bars.Count > 0)
                plot.Add.Bars(bars.ToArray());

            plot.Axes.Bottom.TickGenerator =
                new ScottPlot.TickGenerators.NumericManual(
                    ticks.ToArray());

            plot.Axes.Bottom.MajorTickStyle.Length = 0;

            plot.Legend.ManualItems.Add(new()
            {
                LabelText = "Doanh thu máy",
                FillColor = mauMay
            });

            plot.Legend.ManualItems.Add(new()
            {
                LabelText = "Doanh thu đồ ăn",
                FillColor = mauDoAn
            });

            plot.Legend.IsVisible = true;

            plot.Axes.Left.Label.Text = "Doanh thu (VNĐ)";

            plot.Axes.AutoScale();
            formsPlotDoanhThu.Refresh();
        }

        private void ChonKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            dtpTuNgay.Value = tuNgay;
            dtpDenNgay.Value = denNgay;

            HienThiBaoCao();
        }

        private void btnHomNay_Click(object sender, EventArgs e)
        {
            ChonKhoangNgay(DateTime.Today, DateTime.Today);
        }

        private void btnTuan_Click(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;

            int soNgayTuThuHai = ((int)homNay.DayOfWeek + 6) % 7;

            DateTime dauTuanNay = homNay.AddDays(-soNgayTuThuHai);

            DateTime dauTuanTruoc = dauTuanNay.AddDays(-7);
            DateTime cuoiTuanTruoc = dauTuanNay.AddDays(-1);

            ChonKhoangNgay(dauTuanTruoc, cuoiTuanTruoc);
        }

        private void btnThang_Click(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;

            DateTime dauThang = new DateTime(
                homNay.Year, homNay.Month, 1);

            ChonKhoangNgay(dauThang, homNay);
        }

        private void btnNam_Click(object sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;

            DateTime dauNam = new DateTime(
                homNay.Year, 1, 1);

            ChonKhoangNgay(dauNam, homNay);
        }
    }
}
