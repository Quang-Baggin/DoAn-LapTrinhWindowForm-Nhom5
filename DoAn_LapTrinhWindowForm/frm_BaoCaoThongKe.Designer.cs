namespace DoAn_LapTrinhWindowForm
{
    partial class frm_BaoCaoThongKe
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            grpLoc = new GroupBox();
            btnXemBaoCao = new Button();
            dtpDenNgay = new DateTimePicker();
            btnNam = new Button();
            lblDenNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            btnThang = new Button();
            btnTuan = new Button();
            lblTuNgay = new Label();
            btnHomNay = new Button();
            pnlTongDoanhThu = new Panel();
            lblTongDoanhThu = new Label();
            lblTieuDeDoanhThu = new Label();
            pnlDoanhThuMay = new Panel();
            lblDoanhThuMay = new Label();
            lblTieuDeMay = new Label();
            label4 = new Label();
            label5 = new Label();
            pnlTongPhien = new Panel();
            lblTongPhien = new Label();
            lblTieuDePhien = new Label();
            pnlDoanhThuDichVu = new Panel();
            lblDoanhThuDoAn = new Label();
            lblTieuDeDoAn = new Label();
            grpMonAnBanChay = new GroupBox();
            dgvMonAnBanChay = new DataGridView();
            lblMonAnBanChay = new Label();
            grpDoanhThuTheoThoiGian = new GroupBox();
            formsPlotDoanhThu = new ScottPlot.WinForms.FormsPlot();
            grpLoc.SuspendLayout();
            pnlTongDoanhThu.SuspendLayout();
            pnlDoanhThuMay.SuspendLayout();
            pnlTongPhien.SuspendLayout();
            pnlDoanhThuDichVu.SuspendLayout();
            grpMonAnBanChay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonAnBanChay).BeginInit();
            grpDoanhThuTheoThoiGian.SuspendLayout();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.BackColor = Color.Transparent;
            lblTieuDe.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTieuDe.Location = new Point(200, 15);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(700, 55);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "BÁO CÁO VÀ THỐNG KÊ";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpLoc
            // 
            grpLoc.Controls.Add(btnXemBaoCao);
            grpLoc.Controls.Add(dtpDenNgay);
            grpLoc.Controls.Add(btnNam);
            grpLoc.Controls.Add(lblDenNgay);
            grpLoc.Controls.Add(dtpTuNgay);
            grpLoc.Controls.Add(btnThang);
            grpLoc.Controls.Add(btnTuan);
            grpLoc.Controls.Add(lblTuNgay);
            grpLoc.Controls.Add(btnHomNay);
            grpLoc.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            grpLoc.Location = new Point(25, 85);
            grpLoc.Name = "grpLoc";
            grpLoc.Size = new Size(1579, 109);
            grpLoc.TabIndex = 1;
            grpLoc.TabStop = false;
            grpLoc.Text = "Bộ lọc";
            // 
            // btnXemBaoCao
            // 
            btnXemBaoCao.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnXemBaoCao.Location = new Point(1324, 33);
            btnXemBaoCao.Name = "btnXemBaoCao";
            btnXemBaoCao.Size = new Size(231, 47);
            btnXemBaoCao.TabIndex = 2;
            btnXemBaoCao.Text = "XEM BÁO CÁO";
            btnXemBaoCao.UseVisualStyleBackColor = true;
            btnXemBaoCao.Click += btnXemBaoCao_Click;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Location = new Point(924, 67);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(305, 30);
            dtpDenNgay.TabIndex = 5;
            // 
            // btnNam
            // 
            btnNam.Font = new Font("Segoe UI", 12F);
            btnNam.Location = new Point(575, 41);
            btnNam.Name = "btnNam";
            btnNam.Size = new Size(153, 39);
            btnNam.TabIndex = 0;
            btnNam.Text = "NĂM NAY";
            btnNam.UseVisualStyleBackColor = true;
            btnNam.Click += btnNam_Click;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Font = new Font("Segoe UI", 12F);
            lblDenNgay.Location = new Point(819, 69);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(99, 28);
            lblDenNgay.TabIndex = 3;
            lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Location = new Point(924, 29);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(303, 30);
            dtpTuNgay.TabIndex = 4;
            // 
            // btnThang
            // 
            btnThang.Font = new Font("Segoe UI", 12F);
            btnThang.Location = new Point(391, 41);
            btnThang.Name = "btnThang";
            btnThang.Size = new Size(170, 39);
            btnThang.TabIndex = 0;
            btnThang.Text = "THÁNG NÀY";
            btnThang.UseVisualStyleBackColor = true;
            btnThang.Click += btnThang_Click;
            // 
            // btnTuan
            // 
            btnTuan.Font = new Font("Segoe UI", 12F);
            btnTuan.Location = new Point(210, 41);
            btnTuan.Name = "btnTuan";
            btnTuan.Size = new Size(163, 39);
            btnTuan.TabIndex = 0;
            btnTuan.Text = "TUẦN QUA";
            btnTuan.UseVisualStyleBackColor = true;
            btnTuan.Click += btnTuan_Click;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Font = new Font("Segoe UI", 12F);
            lblTuNgay.Location = new Point(819, 26);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(86, 28);
            lblTuNgay.TabIndex = 2;
            lblTuNgay.Text = "Từ ngày:";
            // 
            // btnHomNay
            // 
            btnHomNay.Font = new Font("Segoe UI", 12F);
            btnHomNay.Location = new Point(41, 41);
            btnHomNay.Name = "btnHomNay";
            btnHomNay.Size = new Size(153, 39);
            btnHomNay.TabIndex = 0;
            btnHomNay.Text = "HÔM NAY";
            btnHomNay.UseVisualStyleBackColor = true;
            btnHomNay.Click += btnHomNay_Click;
            // 
            // pnlTongDoanhThu
            // 
            pnlTongDoanhThu.BackColor = Color.Honeydew;
            pnlTongDoanhThu.BorderStyle = BorderStyle.FixedSingle;
            pnlTongDoanhThu.Controls.Add(lblTongDoanhThu);
            pnlTongDoanhThu.Controls.Add(lblTieuDeDoanhThu);
            pnlTongDoanhThu.Location = new Point(31, 214);
            pnlTongDoanhThu.Name = "pnlTongDoanhThu";
            pnlTongDoanhThu.Size = new Size(350, 115);
            pnlTongDoanhThu.TabIndex = 2;
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.AutoSize = true;
            lblTongDoanhThu.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold);
            lblTongDoanhThu.ForeColor = Color.ForestGreen;
            lblTongDoanhThu.Location = new Point(-1, 21);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(134, 50);
            lblTongDoanhThu.TabIndex = 4;
            lblTongDoanhThu.Text = "0 VNĐ";
            // 
            // lblTieuDeDoanhThu
            // 
            lblTieuDeDoanhThu.AutoSize = true;
            lblTieuDeDoanhThu.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblTieuDeDoanhThu.ForeColor = Color.DarkGreen;
            lblTieuDeDoanhThu.Location = new Point(2, 85);
            lblTieuDeDoanhThu.Name = "lblTieuDeDoanhThu";
            lblTieuDeDoanhThu.Size = new Size(180, 25);
            lblTieuDeDoanhThu.TabIndex = 4;
            lblTieuDeDoanhThu.Text = "TỔNG DOANH THU";
            // 
            // pnlDoanhThuMay
            // 
            pnlDoanhThuMay.BackColor = Color.AliceBlue;
            pnlDoanhThuMay.BorderStyle = BorderStyle.FixedSingle;
            pnlDoanhThuMay.Controls.Add(lblDoanhThuMay);
            pnlDoanhThuMay.Controls.Add(lblTieuDeMay);
            pnlDoanhThuMay.Location = new Point(443, 214);
            pnlDoanhThuMay.Name = "pnlDoanhThuMay";
            pnlDoanhThuMay.Size = new Size(350, 115);
            pnlDoanhThuMay.TabIndex = 2;
            // 
            // lblDoanhThuMay
            // 
            lblDoanhThuMay.AutoSize = true;
            lblDoanhThuMay.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold);
            lblDoanhThuMay.ForeColor = Color.RoyalBlue;
            lblDoanhThuMay.Location = new Point(-1, 21);
            lblDoanhThuMay.Name = "lblDoanhThuMay";
            lblDoanhThuMay.Size = new Size(134, 50);
            lblDoanhThuMay.TabIndex = 4;
            lblDoanhThuMay.Text = "0 VNĐ";
            // 
            // lblTieuDeMay
            // 
            lblTieuDeMay.AutoSize = true;
            lblTieuDeMay.BackColor = Color.Transparent;
            lblTieuDeMay.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblTieuDeMay.ForeColor = Color.DarkBlue;
            lblTieuDeMay.Location = new Point(2, 85);
            lblTieuDeMay.Name = "lblTieuDeMay";
            lblTieuDeMay.Size = new Size(168, 25);
            lblTieuDeMay.TabIndex = 4;
            lblTieuDeMay.Text = "DOANH THU MÁY";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label4.ForeColor = Color.ForestGreen;
            label4.Location = new Point(-1, 34);
            label4.Name = "label4";
            label4.Size = new Size(124, 46);
            label4.TabIndex = 4;
            label4.Text = "0 VNĐ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label5.ForeColor = Color.DarkGreen;
            label5.Location = new Point(-1, 90);
            label5.Name = "label5";
            label5.Size = new Size(167, 23);
            label5.TabIndex = 4;
            label5.Text = "TỔNG DOANH THU";
            // 
            // pnlTongPhien
            // 
            pnlTongPhien.BackColor = Color.Lavender;
            pnlTongPhien.BorderStyle = BorderStyle.FixedSingle;
            pnlTongPhien.Controls.Add(lblTongPhien);
            pnlTongPhien.Controls.Add(lblTieuDePhien);
            pnlTongPhien.Location = new Point(1263, 214);
            pnlTongPhien.Name = "pnlTongPhien";
            pnlTongPhien.Size = new Size(350, 115);
            pnlTongPhien.TabIndex = 2;
            // 
            // lblTongPhien
            // 
            lblTongPhien.AutoSize = true;
            lblTongPhien.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold);
            lblTongPhien.ForeColor = Color.SlateBlue;
            lblTongPhien.Location = new Point(-1, 21);
            lblTongPhien.Name = "lblTongPhien";
            lblTongPhien.Size = new Size(43, 50);
            lblTongPhien.TabIndex = 4;
            lblTongPhien.Text = "0";
            // 
            // lblTieuDePhien
            // 
            lblTieuDePhien.AutoSize = true;
            lblTieuDePhien.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblTieuDePhien.ForeColor = Color.DarkSlateBlue;
            lblTieuDePhien.Location = new Point(2, 85);
            lblTieuDePhien.Name = "lblTieuDePhien";
            lblTieuDePhien.Size = new Size(174, 25);
            lblTieuDePhien.TabIndex = 4;
            lblTieuDePhien.Text = "TỔNG PHIÊN CHƠI";
            // 
            // pnlDoanhThuDichVu
            // 
            pnlDoanhThuDichVu.BackColor = Color.LemonChiffon;
            pnlDoanhThuDichVu.BorderStyle = BorderStyle.FixedSingle;
            pnlDoanhThuDichVu.Controls.Add(lblDoanhThuDoAn);
            pnlDoanhThuDichVu.Controls.Add(lblTieuDeDoAn);
            pnlDoanhThuDichVu.Location = new Point(858, 214);
            pnlDoanhThuDichVu.Name = "pnlDoanhThuDichVu";
            pnlDoanhThuDichVu.Size = new Size(350, 115);
            pnlDoanhThuDichVu.TabIndex = 2;
            // 
            // lblDoanhThuDoAn
            // 
            lblDoanhThuDoAn.AutoSize = true;
            lblDoanhThuDoAn.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold);
            lblDoanhThuDoAn.ForeColor = Color.Goldenrod;
            lblDoanhThuDoAn.Location = new Point(3, 21);
            lblDoanhThuDoAn.Name = "lblDoanhThuDoAn";
            lblDoanhThuDoAn.Size = new Size(134, 50);
            lblDoanhThuDoAn.TabIndex = 4;
            lblDoanhThuDoAn.Text = "0 VNĐ";
            // 
            // lblTieuDeDoAn
            // 
            lblTieuDeDoAn.AutoSize = true;
            lblTieuDeDoAn.BackColor = Color.Transparent;
            lblTieuDeDoAn.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            lblTieuDeDoAn.ForeColor = Color.DarkGoldenrod;
            lblTieuDeDoAn.Location = new Point(2, 85);
            lblTieuDeDoAn.Name = "lblTieuDeDoAn";
            lblTieuDeDoAn.Size = new Size(187, 25);
            lblTieuDeDoAn.TabIndex = 4;
            lblTieuDeDoAn.Text = "DOANH THU ĐỒ ĂN";
            // 
            // grpMonAnBanChay
            // 
            grpMonAnBanChay.Controls.Add(dgvMonAnBanChay);
            grpMonAnBanChay.Controls.Add(lblMonAnBanChay);
            grpMonAnBanChay.Location = new Point(25, 347);
            grpMonAnBanChay.Name = "grpMonAnBanChay";
            grpMonAnBanChay.Size = new Size(482, 588);
            grpMonAnBanChay.TabIndex = 3;
            grpMonAnBanChay.TabStop = false;
            grpMonAnBanChay.Text = "Món ăn bán chạy";
            // 
            // dgvMonAnBanChay
            // 
            dgvMonAnBanChay.AllowUserToAddRows = false;
            dgvMonAnBanChay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMonAnBanChay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMonAnBanChay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMonAnBanChay.Location = new Point(25, 69);
            dgvMonAnBanChay.MultiSelect = false;
            dgvMonAnBanChay.Name = "dgvMonAnBanChay";
            dgvMonAnBanChay.ReadOnly = true;
            dgvMonAnBanChay.RowHeadersVisible = false;
            dgvMonAnBanChay.RowHeadersWidth = 51;
            dgvMonAnBanChay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonAnBanChay.Size = new Size(440, 501);
            dgvMonAnBanChay.TabIndex = 1;
            // 
            // lblMonAnBanChay
            // 
            lblMonAnBanChay.AutoSize = true;
            lblMonAnBanChay.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblMonAnBanChay.Location = new Point(6, 23);
            lblMonAnBanChay.Name = "lblMonAnBanChay";
            lblMonAnBanChay.Size = new Size(343, 28);
            lblMonAnBanChay.TabIndex = 0;
            lblMonAnBanChay.Text = "TOP 10 MÓN ĂN BÁN CHẠY NHẤT";
            // 
            // grpDoanhThuTheoThoiGian
            // 
            grpDoanhThuTheoThoiGian.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDoanhThuTheoThoiGian.Controls.Add(formsPlotDoanhThu);
            grpDoanhThuTheoThoiGian.Location = new Point(535, 360);
            grpDoanhThuTheoThoiGian.Name = "grpDoanhThuTheoThoiGian";
            grpDoanhThuTheoThoiGian.Size = new Size(1078, 564);
            grpDoanhThuTheoThoiGian.TabIndex = 4;
            grpDoanhThuTheoThoiGian.TabStop = false;
            grpDoanhThuTheoThoiGian.Text = "Doanh thu theo thời gian";
            // 
            // formsPlotDoanhThu
            // 
            formsPlotDoanhThu.Dock = DockStyle.Fill;
            formsPlotDoanhThu.Location = new Point(3, 23);
            formsPlotDoanhThu.Name = "formsPlotDoanhThu";
            formsPlotDoanhThu.Size = new Size(1072, 538);
            formsPlotDoanhThu.TabIndex = 0;
            // 
            // frm_BaoCaoThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1636, 947);
            Controls.Add(grpDoanhThuTheoThoiGian);
            Controls.Add(grpMonAnBanChay);
            Controls.Add(pnlTongPhien);
            Controls.Add(pnlDoanhThuDichVu);
            Controls.Add(pnlDoanhThuMay);
            Controls.Add(pnlTongDoanhThu);
            Controls.Add(grpLoc);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frm_BaoCaoThongKe";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frm_BaoCaoThongKe";
            Load += frm_BaoCaoThongKe_Load;
            grpLoc.ResumeLayout(false);
            grpLoc.PerformLayout();
            pnlTongDoanhThu.ResumeLayout(false);
            pnlTongDoanhThu.PerformLayout();
            pnlDoanhThuMay.ResumeLayout(false);
            pnlDoanhThuMay.PerformLayout();
            pnlTongPhien.ResumeLayout(false);
            pnlTongPhien.PerformLayout();
            pnlDoanhThuDichVu.ResumeLayout(false);
            pnlDoanhThuDichVu.PerformLayout();
            grpMonAnBanChay.ResumeLayout(false);
            grpMonAnBanChay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonAnBanChay).EndInit();
            grpDoanhThuTheoThoiGian.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox grpLoc;
        private Button btnHomNay;
        private Button btnNam;
        private Button btnThang;
        private Button btnTuan;
        private Label lblTuNgay;
        private Label lblDenNgay;
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private Button btnXemBaoCao;
        private Panel pnlTongDoanhThu;
        private Label label1;
        private Label lblTieuDeDoanhThu;
        private Label lblTongDoanhThu;
        private Panel pnlDoanhThuMay;
        private Label lblDoanhThuMay;
        private Label label3;
        private Panel panel2;
        private Label label4;
        private Label label5;
        private Panel pnlTongPhien;
        private Label lblTongPhien;
        private Label lblTieuDePhien;
        private Panel pnlDoanhThuDichVu;
        private Label label8;
        private Label lblTieuDeDoAn;
        private Label lblTieuDeMay;
        private Label lblDoanhThuDoAn;
        private GroupBox grpMonAnBanChay;
        private DataGridView dgvMonAnBanChay;
        private Label lblMonAnBanChay;
        private DataGridView dataGridView1;
        private GroupBox grpDoanhThuTheoThoiGian;
        private ScottPlot.WinForms.FormsPlot formsPlotDoanhThu;
    }
}