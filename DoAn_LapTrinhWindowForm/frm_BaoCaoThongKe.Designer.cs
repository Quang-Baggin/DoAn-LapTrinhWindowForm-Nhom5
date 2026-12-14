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
            lblMonAnBanChay = new Label();
            dgvMonAnBanChay = new DataGridView();
            grpLoc.SuspendLayout();
            pnlTongDoanhThu.SuspendLayout();
            pnlDoanhThuMay.SuspendLayout();
            pnlTongPhien.SuspendLayout();
            pnlDoanhThuDichVu.SuspendLayout();
            grpMonAnBanChay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonAnBanChay).BeginInit();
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
            grpLoc.Size = new Size(1035, 101);
            grpLoc.TabIndex = 1;
            grpLoc.TabStop = false;
            grpLoc.Text = "Bộ lọc";
            // 
            // btnXemBaoCao
            // 
            btnXemBaoCao.Location = new Point(886, 41);
            btnXemBaoCao.Name = "btnXemBaoCao";
            btnXemBaoCao.Size = new Size(143, 35);
            btnXemBaoCao.TabIndex = 2;
            btnXemBaoCao.Text = "XEM BÁO CÁO";
            btnXemBaoCao.UseVisualStyleBackColor = true;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Location = new Point(610, 65);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(250, 30);
            dtpDenNgay.TabIndex = 5;
            // 
            // btnNam
            // 
            btnNam.Location = new Point(384, 41);
            btnNam.Name = "btnNam";
            btnNam.Size = new Size(100, 35);
            btnNam.TabIndex = 0;
            btnNam.Text = "NĂM NAY";
            btnNam.UseVisualStyleBackColor = true;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Location = new Point(520, 65);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(87, 23);
            lblDenNgay.TabIndex = 3;
            lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Location = new Point(610, 22);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(250, 30);
            dtpTuNgay.TabIndex = 4;
            // 
            // btnThang
            // 
            btnThang.Location = new Point(248, 41);
            btnThang.Name = "btnThang";
            btnThang.Size = new Size(117, 35);
            btnThang.TabIndex = 0;
            btnThang.Text = "THÁNG NÀY";
            btnThang.UseVisualStyleBackColor = true;
            // 
            // btnTuan
            // 
            btnTuan.Location = new Point(121, 41);
            btnTuan.Name = "btnTuan";
            btnTuan.Size = new Size(110, 35);
            btnTuan.TabIndex = 0;
            btnTuan.Text = "TUẦN QUA";
            btnTuan.UseVisualStyleBackColor = true;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Location = new Point(520, 22);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(75, 23);
            lblTuNgay.TabIndex = 2;
            lblTuNgay.Text = "Từ ngày:";
            // 
            // btnHomNay
            // 
            btnHomNay.Location = new Point(6, 41);
            btnHomNay.Name = "btnHomNay";
            btnHomNay.Size = new Size(100, 35);
            btnHomNay.TabIndex = 0;
            btnHomNay.Text = "HÔM NAY";
            btnHomNay.UseVisualStyleBackColor = true;
            // 
            // pnlTongDoanhThu
            // 
            pnlTongDoanhThu.BackColor = Color.Honeydew;
            pnlTongDoanhThu.BorderStyle = BorderStyle.FixedSingle;
            pnlTongDoanhThu.Controls.Add(lblTongDoanhThu);
            pnlTongDoanhThu.Controls.Add(lblTieuDeDoanhThu);
            pnlTongDoanhThu.Location = new Point(23, 196);
            pnlTongDoanhThu.Name = "pnlTongDoanhThu";
            pnlTongDoanhThu.Size = new Size(240, 115);
            pnlTongDoanhThu.TabIndex = 2;
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.AutoSize = true;
            lblTongDoanhThu.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTongDoanhThu.ForeColor = Color.ForestGreen;
            lblTongDoanhThu.Location = new Point(-1, 34);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(124, 46);
            lblTongDoanhThu.TabIndex = 4;
            lblTongDoanhThu.Text = "0 VNĐ";
            // 
            // lblTieuDeDoanhThu
            // 
            lblTieuDeDoanhThu.AutoSize = true;
            lblTieuDeDoanhThu.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTieuDeDoanhThu.ForeColor = Color.DarkGreen;
            lblTieuDeDoanhThu.Location = new Point(-1, 90);
            lblTieuDeDoanhThu.Name = "lblTieuDeDoanhThu";
            lblTieuDeDoanhThu.Size = new Size(167, 23);
            lblTieuDeDoanhThu.TabIndex = 4;
            lblTieuDeDoanhThu.Text = "TỔNG DOANH THU";
            // 
            // pnlDoanhThuMay
            // 
            pnlDoanhThuMay.BackColor = Color.AliceBlue;
            pnlDoanhThuMay.BorderStyle = BorderStyle.FixedSingle;
            pnlDoanhThuMay.Controls.Add(lblDoanhThuMay);
            pnlDoanhThuMay.Controls.Add(lblTieuDeMay);
            pnlDoanhThuMay.Location = new Point(285, 196);
            pnlDoanhThuMay.Name = "pnlDoanhThuMay";
            pnlDoanhThuMay.Size = new Size(240, 115);
            pnlDoanhThuMay.TabIndex = 2;
            // 
            // lblDoanhThuMay
            // 
            lblDoanhThuMay.AutoSize = true;
            lblDoanhThuMay.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblDoanhThuMay.ForeColor = Color.RoyalBlue;
            lblDoanhThuMay.Location = new Point(-1, 34);
            lblDoanhThuMay.Name = "lblDoanhThuMay";
            lblDoanhThuMay.Size = new Size(124, 46);
            lblDoanhThuMay.TabIndex = 4;
            lblDoanhThuMay.Text = "0 VNĐ";
            // 
            // lblTieuDeMay
            // 
            lblTieuDeMay.AutoSize = true;
            lblTieuDeMay.BackColor = Color.Transparent;
            lblTieuDeMay.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTieuDeMay.ForeColor = Color.DarkBlue;
            lblTieuDeMay.Location = new Point(-1, 90);
            lblTieuDeMay.Name = "lblTieuDeMay";
            lblTieuDeMay.Size = new Size(156, 23);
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
            pnlTongPhien.Location = new Point(803, 196);
            pnlTongPhien.Name = "pnlTongPhien";
            pnlTongPhien.Size = new Size(240, 115);
            pnlTongPhien.TabIndex = 2;
            // 
            // lblTongPhien
            // 
            lblTongPhien.AutoSize = true;
            lblTongPhien.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTongPhien.ForeColor = Color.SlateBlue;
            lblTongPhien.Location = new Point(-1, 34);
            lblTongPhien.Name = "lblTongPhien";
            lblTongPhien.Size = new Size(40, 46);
            lblTongPhien.TabIndex = 4;
            lblTongPhien.Text = "0";
            // 
            // lblTieuDePhien
            // 
            lblTieuDePhien.AutoSize = true;
            lblTieuDePhien.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTieuDePhien.ForeColor = Color.DarkSlateBlue;
            lblTieuDePhien.Location = new Point(-1, 90);
            lblTieuDePhien.Name = "lblTieuDePhien";
            lblTieuDePhien.Size = new Size(160, 23);
            lblTieuDePhien.TabIndex = 4;
            lblTieuDePhien.Text = "TỔNG PHIÊN CHƠI";
            // 
            // pnlDoanhThuDichVu
            // 
            pnlDoanhThuDichVu.BackColor = Color.LemonChiffon;
            pnlDoanhThuDichVu.BorderStyle = BorderStyle.FixedSingle;
            pnlDoanhThuDichVu.Controls.Add(lblDoanhThuDoAn);
            pnlDoanhThuDichVu.Controls.Add(lblTieuDeDoAn);
            pnlDoanhThuDichVu.Location = new Point(543, 196);
            pnlDoanhThuDichVu.Name = "pnlDoanhThuDichVu";
            pnlDoanhThuDichVu.Size = new Size(240, 115);
            pnlDoanhThuDichVu.TabIndex = 2;
            // 
            // lblDoanhThuDoAn
            // 
            lblDoanhThuDoAn.AutoSize = true;
            lblDoanhThuDoAn.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblDoanhThuDoAn.ForeColor = Color.Goldenrod;
            lblDoanhThuDoAn.Location = new Point(3, 34);
            lblDoanhThuDoAn.Name = "lblDoanhThuDoAn";
            lblDoanhThuDoAn.Size = new Size(124, 46);
            lblDoanhThuDoAn.TabIndex = 4;
            lblDoanhThuDoAn.Text = "0 VNĐ";
            // 
            // lblTieuDeDoAn
            // 
            lblTieuDeDoAn.AutoSize = true;
            lblTieuDeDoAn.BackColor = Color.Transparent;
            lblTieuDeDoAn.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblTieuDeDoAn.ForeColor = Color.DarkGoldenrod;
            lblTieuDeDoAn.Location = new Point(-1, 90);
            lblTieuDeDoAn.Name = "lblTieuDeDoAn";
            lblTieuDeDoAn.Size = new Size(175, 23);
            lblTieuDeDoAn.TabIndex = 4;
            lblTieuDeDoAn.Text = "DOANH THU ĐỒ ĂN";
            // 
            // grpMonAnBanChay
            // 
            grpMonAnBanChay.Controls.Add(dgvMonAnBanChay);
            grpMonAnBanChay.Controls.Add(lblMonAnBanChay);
            grpMonAnBanChay.Location = new Point(25, 330);
            grpMonAnBanChay.Name = "grpMonAnBanChay";
            grpMonAnBanChay.Size = new Size(1035, 275);
            grpMonAnBanChay.TabIndex = 3;
            grpMonAnBanChay.TabStop = false;
            grpMonAnBanChay.Text = "Món ăn bán chạy";
            // 
            // lblMonAnBanChay
            // 
            lblMonAnBanChay.AutoSize = true;
            lblMonAnBanChay.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lblMonAnBanChay.Location = new Point(6, 23);
            lblMonAnBanChay.Name = "lblMonAnBanChay";
            lblMonAnBanChay.Size = new Size(331, 28);
            lblMonAnBanChay.TabIndex = 0;
            lblMonAnBanChay.Text = "TOP 5 MÓN ĂN BÁN CHẠY NHẤT";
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
            dgvMonAnBanChay.Size = new Size(993, 188);
            dgvMonAnBanChay.TabIndex = 1;
            // 
            // frm_BaoCaoThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 703);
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
    }
}