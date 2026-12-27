namespace DoAn_LapTrinhWindowForm
{
    partial class frm_SoDoMay
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTongQuan;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel cardTong;
        private System.Windows.Forms.Panel cardHoatDong;
        private System.Windows.Forms.Panel cardBaoTri;
        private System.Windows.Forms.Panel cardHong;
        private System.Windows.Forms.Label lblTongSo;
        private System.Windows.Forms.Label lblSoHoatDong;
        private System.Windows.Forms.Label lblSoBaoTri;
        private System.Windows.Forms.Label lblSoHong;
        private System.Windows.Forms.Label lblCaptionTong;
        private System.Windows.Forms.Label lblCaptionHoatDong;
        private System.Windows.Forms.Label lblCaptionBaoTri;
        private System.Windows.Forms.Label lblCaptionHong;
        private System.Windows.Forms.Panel pnlDanhSach;
        private System.Windows.Forms.Label lblDanhSach;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Button btnTaiLai;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridView dgvThietBi;
        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Label lblChiTiet;
        private System.Windows.Forms.FlowLayoutPanel flpChiTiet;
        private System.Windows.Forms.Label lblHuongDan;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTongQuan = new Panel();
            cardHong = new Panel();
            lblSoHong = new Label();
            lblCaptionHong = new Label();
            cardBaoTri = new Panel();
            lblSoBaoTri = new Label();
            lblCaptionBaoTri = new Label();
            cardHoatDong = new Panel();
            lblSoHoatDong = new Label();
            lblCaptionHoatDong = new Label();
            cardTong = new Panel();
            lblTongSo = new Label();
            lblCaptionTong = new Label();
            lblTieuDe = new Label();
            pnlDanhSach = new Panel();
            dgvThietBi = new DataGridView();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            btnTaiLai = new Button();
            cboTrangThai = new ComboBox();
            txtTimKiem = new TextBox();
            lblDanhSach = new Label();
            pnlChiTiet = new Panel();
            lblHuongDan = new Label();
            flpChiTiet = new FlowLayoutPanel();
            lblChiTiet = new Label();
            pnlTongQuan.SuspendLayout();
            cardHong.SuspendLayout();
            cardBaoTri.SuspendLayout();
            cardHoatDong.SuspendLayout();
            cardTong.SuspendLayout();
            pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThietBi).BeginInit();
            pnlChiTiet.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTongQuan
            // 
            pnlTongQuan.BackColor = Color.FromArgb(245, 247, 250);
            pnlTongQuan.Controls.Add(cardHong);
            pnlTongQuan.Controls.Add(cardBaoTri);
            pnlTongQuan.Controls.Add(cardHoatDong);
            pnlTongQuan.Controls.Add(cardTong);
            pnlTongQuan.Controls.Add(lblTieuDe);
            pnlTongQuan.Dock = DockStyle.Top;
            pnlTongQuan.Location = new Point(0, 0);
            pnlTongQuan.Name = "pnlTongQuan";
            pnlTongQuan.Padding = new Padding(18, 12, 18, 10);
            pnlTongQuan.Size = new Size(1160, 145);
            pnlTongQuan.TabIndex = 2;
            // 
            // cardHong
            // 
            cardHong.Controls.Add(lblSoHong);
            cardHong.Controls.Add(lblCaptionHong);
            cardHong.Location = new Point(948, 39);
            cardHong.Name = "cardHong";
            cardHong.Size = new Size(200, 100);
            cardHong.TabIndex = 0;
            // 
            // lblSoHong
            // 
            lblSoHong.Location = new Point(0, 0);
            lblSoHong.Name = "lblSoHong";
            lblSoHong.Size = new Size(100, 23);
            lblSoHong.TabIndex = 0;
            // 
            // lblCaptionHong
            // 
            lblCaptionHong.Location = new Point(0, 0);
            lblCaptionHong.Name = "lblCaptionHong";
            lblCaptionHong.Size = new Size(100, 23);
            lblCaptionHong.TabIndex = 1;
            // 
            // cardBaoTri
            // 
            cardBaoTri.Controls.Add(lblSoBaoTri);
            cardBaoTri.Controls.Add(lblCaptionBaoTri);
            cardBaoTri.Location = new Point(733, 39);
            cardBaoTri.Name = "cardBaoTri";
            cardBaoTri.Size = new Size(200, 100);
            cardBaoTri.TabIndex = 1;
            // 
            // lblSoBaoTri
            // 
            lblSoBaoTri.Location = new Point(0, 0);
            lblSoBaoTri.Name = "lblSoBaoTri";
            lblSoBaoTri.Size = new Size(100, 23);
            lblSoBaoTri.TabIndex = 0;
            // 
            // lblCaptionBaoTri
            // 
            lblCaptionBaoTri.Location = new Point(0, 0);
            lblCaptionBaoTri.Name = "lblCaptionBaoTri";
            lblCaptionBaoTri.Size = new Size(100, 23);
            lblCaptionBaoTri.TabIndex = 1;
            // 
            // cardHoatDong
            // 
            cardHoatDong.Controls.Add(lblSoHoatDong);
            cardHoatDong.Controls.Add(lblCaptionHoatDong);
            cardHoatDong.Location = new Point(510, 39);
            cardHoatDong.Name = "cardHoatDong";
            cardHoatDong.Size = new Size(200, 100);
            cardHoatDong.TabIndex = 2;
            // 
            // lblSoHoatDong
            // 
            lblSoHoatDong.Location = new Point(0, 0);
            lblSoHoatDong.Name = "lblSoHoatDong";
            lblSoHoatDong.Size = new Size(100, 23);
            lblSoHoatDong.TabIndex = 0;
            // 
            // lblCaptionHoatDong
            // 
            lblCaptionHoatDong.Location = new Point(0, 0);
            lblCaptionHoatDong.Name = "lblCaptionHoatDong";
            lblCaptionHoatDong.Size = new Size(100, 23);
            lblCaptionHoatDong.TabIndex = 1;
            // 
            // cardTong
            // 
            cardTong.Controls.Add(lblTongSo);
            cardTong.Controls.Add(lblCaptionTong);
            cardTong.Location = new Point(293, 39);
            cardTong.Name = "cardTong";
            cardTong.Size = new Size(200, 100);
            cardTong.TabIndex = 3;
            // 
            // lblTongSo
            // 
            lblTongSo.Location = new Point(0, 0);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(100, 23);
            lblTongSo.TabIndex = 0;
            // 
            // lblCaptionTong
            // 
            lblCaptionTong.Location = new Point(0, 0);
            lblCaptionTong.Name = "lblCaptionTong";
            lblCaptionTong.Size = new Size(100, 23);
            lblCaptionTong.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(35, 48, 68);
            lblTieuDe.Location = new Point(18, 8);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(210, 31);
            lblTieuDe.TabIndex = 4;
            lblTieuDe.Text = "QUẢN LÝ THIẾT BỊ";
            // 
            // pnlDanhSach
            // 
            pnlDanhSach.BackColor = Color.White;
            pnlDanhSach.Controls.Add(dgvThietBi);
            pnlDanhSach.Controls.Add(btnXoa);
            pnlDanhSach.Controls.Add(btnSua);
            pnlDanhSach.Controls.Add(btnThem);
            pnlDanhSach.Controls.Add(btnTaiLai);
            pnlDanhSach.Controls.Add(cboTrangThai);
            pnlDanhSach.Controls.Add(txtTimKiem);
            pnlDanhSach.Controls.Add(lblDanhSach);
            pnlDanhSach.Dock = DockStyle.Top;
            pnlDanhSach.Location = new Point(0, 145);
            pnlDanhSach.Name = "pnlDanhSach";
            pnlDanhSach.Padding = new Padding(18, 10, 18, 8);
            pnlDanhSach.Size = new Size(1160, 241);
            pnlDanhSach.TabIndex = 1;
            // 
            // dgvThietBi
            // 
            dgvThietBi.AllowUserToAddRows = false;
            dgvThietBi.AllowUserToDeleteRows = false;
            dgvThietBi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThietBi.BackgroundColor = Color.White;
            dgvThietBi.ColumnHeadersHeight = 38;
            dgvThietBi.Location = new Point(22, 80);
            dgvThietBi.MultiSelect = false;
            dgvThietBi.Name = "dgvThietBi";
            dgvThietBi.ReadOnly = true;
            dgvThietBi.RowHeadersVisible = false;
            dgvThietBi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThietBi.Size = new Size(1120, 131);
            dgvThietBi.TabIndex = 0;
            dgvThietBi.SelectionChanged += dgvThietBi_SelectionChanged;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Firebrick;
            btnXoa.Location = new Point(867, 40);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 30);
            btnXoa.TabIndex = 1;
            btnXoa.Text = "Xóa";
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(786, 40);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 30);
            btnSua.TabIndex = 2;
            btnSua.Text = "Sửa";
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(37, 99, 235);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(690, 40);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(90, 30);
            btnThem.TabIndex = 3;
            btnThem.Text = "+ Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnTaiLai
            // 
            btnTaiLai.Location = new Point(482, 40);
            btnTaiLai.Name = "btnTaiLai";
            btnTaiLai.Size = new Size(85, 30);
            btnTaiLai.TabIndex = 4;
            btnTaiLai.Text = "Tải lại";
            btnTaiLai.Click += btnTaiLai_Click;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Font = new Font("Segoe UI", 9.5F);
            cboTrangThai.Location = new Point(302, 42);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(170, 25);
            cboTrangThai.TabIndex = 5;
            cboTrangThai.SelectedIndexChanged += cboTrangThai_SelectedIndexChanged;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 9.5F);
            txtTimKiem.Location = new Point(22, 42);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tìm mã hoặc tên thiết bị...";
            txtTimKiem.Size = new Size(270, 24);
            txtTimKiem.TabIndex = 6;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDanhSach.Location = new Point(18, 8);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(171, 21);
            lblDanhSach.TabIndex = 7;
            lblDanhSach.Text = "DANH SÁCH THIẾT BỊ";
            // 
            // pnlChiTiet
            // 
            pnlChiTiet.BackColor = Color.FromArgb(245, 247, 250);
            pnlChiTiet.Controls.Add(lblHuongDan);
            pnlChiTiet.Controls.Add(flpChiTiet);
            pnlChiTiet.Controls.Add(lblChiTiet);
            pnlChiTiet.Dock = DockStyle.Fill;
            pnlChiTiet.Location = new Point(0, 386);
            pnlChiTiet.Name = "pnlChiTiet";
            pnlChiTiet.Padding = new Padding(18, 12, 18, 12);
            pnlChiTiet.Size = new Size(1160, 434);
            pnlChiTiet.TabIndex = 0;
            // 
            // lblHuongDan
            // 
            lblHuongDan.AutoSize = true;
            lblHuongDan.Font = new Font("Segoe UI", 9F);
            lblHuongDan.ForeColor = Color.Gray;
            lblHuongDan.Location = new Point(22, 48);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Size = new Size(316, 15);
            lblHuongDan.TabIndex = 0;
            lblHuongDan.Text = "Chọn một dòng trong danh sách để xem thông tin chi tiết.";
            // 
            // flpChiTiet
            // 
            flpChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpChiTiet.AutoScroll = true;
            flpChiTiet.Location = new Point(22, 76);
            flpChiTiet.Name = "flpChiTiet";
            flpChiTiet.Size = new Size(1120, 343);
            flpChiTiet.TabIndex = 1;
            // 
            // lblChiTiet
            // 
            lblChiTiet.AutoSize = true;
            lblChiTiet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblChiTiet.Location = new Point(18, 10);
            lblChiTiet.Name = "lblChiTiet";
            lblChiTiet.Size = new Size(242, 21);
            lblChiTiet.TabIndex = 2;
            lblChiTiet.Text = "CHI TIẾT THIẾT BỊ ĐANG CHỌN";
            // 
            // frm_SoDoMay
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1160, 820);
            Controls.Add(pnlChiTiet);
            Controls.Add(pnlDanhSach);
            Controls.Add(pnlTongQuan);
            MinimumSize = new Size(1000, 700);
            Name = "frm_SoDoMay";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý thiết bị";
            Load += frm_SoDoMay_Load;
            pnlTongQuan.ResumeLayout(false);
            pnlTongQuan.PerformLayout();
            cardHong.ResumeLayout(false);
            cardBaoTri.ResumeLayout(false);
            cardHoatDong.ResumeLayout(false);
            cardTong.ResumeLayout(false);
            pnlDanhSach.ResumeLayout(false);
            pnlDanhSach.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThietBi).EndInit();
            pnlChiTiet.ResumeLayout(false);
            pnlChiTiet.PerformLayout();
            ResumeLayout(false);
        }

        private void ConfigureCard(System.Windows.Forms.Panel card, System.Windows.Forms.Label number,
            System.Windows.Forms.Label caption, string captionText, System.Drawing.Color accent, int left)
        {
            card.Location = new System.Drawing.Point(left, 42);
            card.Size = new System.Drawing.Size(260, 86);
            card.BackColor = System.Drawing.Color.White;
            card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            number.AutoSize = true;
            number.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            number.ForeColor = accent;
            number.Location = new System.Drawing.Point(14, 7);
            number.Text = "0";
            caption.AutoSize = true;
            caption.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            caption.ForeColor = System.Drawing.Color.DimGray;
            caption.Location = new System.Drawing.Point(17, 53);
            caption.Text = captionText;
        }
    }
}
