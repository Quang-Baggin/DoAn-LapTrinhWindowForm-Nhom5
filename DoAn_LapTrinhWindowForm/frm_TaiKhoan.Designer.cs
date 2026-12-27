namespace DoAn_LapTrinhWindowForm.UI
{
    partial class frm_TaiKhoan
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
            groupBox1 = new GroupBox();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            chkTrangThai = new CheckBox();
            txtSoDu = new TextBox();
            label6 = new Label();
            cboPhanQuyen = new ComboBox();
            label5 = new Label();
            txtMatKhau = new TextBox();
            label4 = new Label();
            txtTenTK = new TextBox();
            label3 = new Label();
            groupBox2 = new GroupBox();
            lblNhanVien = new Label();
            cboNhanVien = new ComboBox();
            lblSoTien = new Label();
            numSoTien = new NumericUpDown();
            lblTaiKhoanChon = new Label();
            btnNapTien = new Button();
            dgvTaiKhoan = new DataGridView();
            dgvLichSu = new DataGridView();
            label2 = new Label();
            txtTimKiem = new TextBox();
            label1 = new Label();
            lblLichSu = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoTien).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(chkTrangThai);
            groupBox1.Controls.Add(txtSoDu);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(cboPhanQuyen);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtMatKhau);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtTenTK);
            groupBox1.Controls.Add(label3);
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 68);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(596, 294);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin tài khoản";
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DarkGray;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.ForeColor = SystemColors.ControlLightLight;
            btnLamMoi.Location = new Point(423, 244);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 38);
            btnLamMoi.TabIndex = 16;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Chocolate;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.ForeColor = SystemColors.ControlLightLight;
            btnXoa.Location = new Point(289, 244);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 38);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.SteelBlue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.ForeColor = SystemColors.ControlLightLight;
            btnSua.Location = new Point(148, 244);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 38);
            btnSua.TabIndex = 14;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.DarkOliveGreen;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.ForeColor = SystemColors.ControlLightLight;
            btnThem.Location = new Point(10, 244);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 38);
            btnThem.TabIndex = 13;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // chkTrangThai
            // 
            chkTrangThai.AutoSize = true;
            chkTrangThai.Checked = true;
            chkTrangThai.CheckState = CheckState.Checked;
            chkTrangThai.Location = new Point(95, 217);
            chkTrangThai.Name = "chkTrangThai";
            chkTrangThai.Size = new Size(128, 21);
            chkTrangThai.TabIndex = 12;
            chkTrangThai.Text = "Đang hoạt động";
            chkTrangThai.UseVisualStyleBackColor = true;
            // 
            // txtSoDu
            // 
            txtSoDu.Location = new Point(148, 186);
            txtSoDu.Name = "txtSoDu";
            txtSoDu.ReadOnly = true;
            txtSoDu.Size = new Size(391, 25);
            txtSoDu.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(10, 189);
            label6.Name = "label6";
            label6.Size = new Size(46, 17);
            label6.TabIndex = 10;
            label6.Text = "Số dư:";
            // 
            // cboPhanQuyen
            // 
            cboPhanQuyen.FormattingEnabled = true;
            cboPhanQuyen.Location = new Point(148, 132);
            cboPhanQuyen.Name = "cboPhanQuyen";
            cboPhanQuyen.Size = new Size(391, 25);
            cboPhanQuyen.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(10, 132);
            label5.Name = "label5";
            label5.Size = new Size(78, 17);
            label5.TabIndex = 8;
            label5.Text = "Phân quyền:";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(148, 79);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(391, 25);
            txtMatKhau.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(10, 82);
            label4.Name = "label4";
            label4.Size = new Size(65, 17);
            label4.TabIndex = 6;
            label4.Text = "Mật khẩu:";
            // 
            // txtTenTK
            // 
            txtTenTK.Location = new Point(148, 24);
            txtTenTK.Name = "txtTenTK";
            txtTenTK.Size = new Size(391, 25);
            txtTenTK.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(10, 27);
            label3.Name = "label3";
            label3.Size = new Size(88, 17);
            label3.TabIndex = 4;
            label3.Text = "Tên tài khoản:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblNhanVien);
            groupBox2.Controls.Add(cboNhanVien);
            groupBox2.Controls.Add(lblSoTien);
            groupBox2.Controls.Add(numSoTien);
            groupBox2.Controls.Add(lblTaiKhoanChon);
            groupBox2.Controls.Add(btnNapTien);
            groupBox2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox2.Location = new Point(642, 68);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(446, 294);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Nạp tiền";
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNhanVien.Location = new Point(15, 54);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(126, 17);
            lblNhanVien.TabIndex = 6;
            lblNhanVien.Text = "Nhân viên thực hiện:";
            // 
            // cboNhanVien
            // 
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.Font = new Font("Segoe UI", 9F);
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(175, 51);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(245, 23);
            cboNhanVien.TabIndex = 7;
            // 
            // lblSoTien
            // 
            lblSoTien.AutoSize = true;
            lblSoTien.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSoTien.Location = new Point(15, 99);
            lblSoTien.Name = "lblSoTien";
            lblSoTien.Size = new Size(116, 17);
            lblSoTien.TabIndex = 8;
            lblSoTien.Text = "Số tiền nạp (VNĐ):";
            // 
            // numSoTien
            // 
            numSoTien.Font = new Font("Segoe UI", 9F);
            numSoTien.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            numSoTien.Location = new Point(175, 96);
            numSoTien.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            numSoTien.Name = "numSoTien";
            numSoTien.Size = new Size(135, 23);
            numSoTien.TabIndex = 9;
            numSoTien.ThousandsSeparator = true;
            // 
            // lblTaiKhoanChon
            // 
            lblTaiKhoanChon.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTaiKhoanChon.ForeColor = Color.DarkBlue;
            lblTaiKhoanChon.Location = new Point(15, 142);
            lblTaiKhoanChon.Name = "lblTaiKhoanChon";
            lblTaiKhoanChon.Size = new Size(405, 40);
            lblTaiKhoanChon.TabIndex = 10;
            lblTaiKhoanChon.Text = "Tài khoản đang chọn: (chưa chọn)";
            // 
            // btnNapTien
            // 
            btnNapTien.BackColor = Color.Goldenrod;
            btnNapTien.Cursor = Cursors.Hand;
            btnNapTien.FlatStyle = FlatStyle.Flat;
            btnNapTien.ForeColor = Color.White;
            btnNapTien.Location = new Point(165, 204);
            btnNapTien.Name = "btnNapTien";
            btnNapTien.Size = new Size(135, 44);
            btnNapTien.TabIndex = 11;
            btnNapTien.Text = "NẠP TIỀN";
            btnNapTien.UseVisualStyleBackColor = false;
            btnNapTien.Click += btnNapTien_Click;
            // 
            // dgvTaiKhoan
            // 
            dgvTaiKhoan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTaiKhoan.Location = new Point(12, 413);
            dgvTaiKhoan.Name = "dgvTaiKhoan";
            dgvTaiKhoan.Size = new Size(596, 275);
            dgvTaiKhoan.TabIndex = 4;
            dgvTaiKhoan.CellClick += dgvTaiKhoan_CellClick;
            dgvTaiKhoan.CellContentClick += dgvTaiKhoan_CellContentClick;
            // 
            // dgvLichSu
            // 
            dgvLichSu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLichSu.Location = new Point(642, 413);
            dgvLichSu.Name = "dgvLichSu";
            dgvLichSu.Size = new Size(446, 275);
            dgvLichSu.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(398, 9);
            label2.Name = "label2";
            label2.Size = new Size(272, 40);
            label2.TabIndex = 6;
            label2.Text = "Quản Lý Tài Khoản";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(85, 384);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(328, 23);
            txtTimKiem.TabIndex = 3;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 387);
            label1.Name = "label1";
            label1.Size = new Size(60, 15);
            label1.TabIndex = 2;
            label1.Text = "Tìm kiếm:";
            // 
            // lblLichSu
            // 
            lblLichSu.AutoSize = true;
            lblLichSu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblLichSu.Location = new Point(657, 384);
            lblLichSu.Name = "lblLichSu";
            lblLichSu.Size = new Size(230, 15);
            lblLichSu.TabIndex = 7;
            lblLichSu.Text = "Lịch sử nạp tiền của tài khoản đang chọn";
            // 
            // frm_TaiKhoan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(lblLichSu);
            Controls.Add(label2);
            Controls.Add(dgvLichSu);
            Controls.Add(dgvTaiKhoan);
            Controls.Add(txtTimKiem);
            Controls.Add(label1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frm_TaiKhoan";
            Text = "Quản Lý Tài Khoản ";
            Load += frm_TaiKhoan_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoTien).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTaiKhoan).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridView dgvTaiKhoan;
        private DataGridView dgvLichSu;
        private Label label2;
        private TextBox txtTenTK;
        private Label label3;
        private TextBox txtTimKiem;
        private Label label1;
        private TextBox txtMatKhau;
        private Label label4;
        private ComboBox cboPhanQuyen;
        private Label label5;
        private TextBox txtSoDu;
        private Label label6;
        private CheckBox chkTrangThai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Label lblNhanVien;
        private ComboBox cboNhanVien;
        private Label lblSoTien;
        private NumericUpDown numSoTien;
        private Label lblTaiKhoanChon;
        private Button btnNapTien;
        private Label lblLichSu;
    }
}