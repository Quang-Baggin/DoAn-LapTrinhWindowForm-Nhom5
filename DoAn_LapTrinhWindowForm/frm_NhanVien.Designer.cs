namespace DoAn_LapTrinhWindowForm
{
    partial class frm_NhanVien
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
            txtLuong = new TextBox();
            label7 = new Label();
            cbmChucVu = new ComboBox();
            txtDiaChi = new TextBox();
            label5 = new Label();
            txtSDT = new TextBox();
            txtTen = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            btnAlter = new Button();
            btnDelete = new Button();
            txtSearch = new TextBox();
            label6 = new Label();
            btnEnter = new Button();
            btnRefesh = new Button();
            btnXuatExcel = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtLuong);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(cbmChucVu);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtSDT);
            groupBox1.Controls.Add(txtTen);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Black;
            groupBox1.Location = new Point(24, 64);
            groupBox1.Margin = new Padding(3, 2, 3, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 2, 3, 2);
            groupBox1.Size = new Size(1384, 172);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin nhân viên";
            // 
            // txtLuong
            // 
            txtLuong.Location = new Point(761, 81);
            txtLuong.Margin = new Padding(3, 2, 3, 2);
            txtLuong.Name = "txtLuong";
            txtLuong.Size = new Size(526, 25);
            txtLuong.TabIndex = 10;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(639, 84);
            label7.Name = "label7";
            label7.Size = new Size(86, 15);
            label7.TabIndex = 9;
            label7.Text = "Lương cơ bản: ";
            // 
            // cbmChucVu
            // 
            cbmChucVu.FormattingEnabled = true;
            cbmChucVu.Location = new Point(144, 111);
            cbmChucVu.Margin = new Padding(3, 2, 3, 2);
            cbmChucVu.Name = "cbmChucVu";
            cbmChucVu.Size = new Size(377, 25);
            cbmChucVu.TabIndex = 8;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(761, 36);
            txtDiaChi.Margin = new Padding(3, 2, 3, 2);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(526, 25);
            txtDiaChi.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(639, 39);
            label5.Name = "label5";
            label5.Size = new Size(49, 15);
            label5.TabIndex = 6;
            label5.Text = "Địa chỉ: ";
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(144, 74);
            txtSDT.Margin = new Padding(3, 2, 3, 2);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(377, 25);
            txtSDT.TabIndex = 4;
            // 
            // txtTen
            // 
            txtTen.Location = new Point(144, 36);
            txtTen.Margin = new Padding(3, 2, 3, 2);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(377, 25);
            txtTen.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(18, 114);
            label4.Name = "label4";
            label4.Size = new Size(57, 15);
            label4.TabIndex = 2;
            label4.Text = "Chức vụ: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(18, 76);
            label3.Name = "label3";
            label3.Size = new Size(85, 15);
            label3.TabIndex = 1;
            label3.Text = "Số điện thoại:  ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(18, 39);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 0;
            label2.Text = "Tên nhân viên:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.Location = new Point(503, 9);
            label1.Name = "label1";
            label1.Size = new Size(326, 41);
            label1.TabIndex = 1;
            label1.Text = "QUẢN LÝ NHÂN VIÊN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(24, 356);
            dataGridView1.Margin = new Padding(3, 2, 3, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1384, 315);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkOliveGreen;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.Transparent;
            btnAdd.Location = new Point(262, 255);
            btnAdd.Margin = new Padding(3, 2, 3, 2);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(131, 36);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnAlter
            // 
            btnAlter.BackColor = Color.SteelBlue;
            btnAlter.Cursor = Cursors.Hand;
            btnAlter.FlatStyle = FlatStyle.Flat;
            btnAlter.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlter.ForeColor = SystemColors.ButtonHighlight;
            btnAlter.Location = new Point(424, 255);
            btnAlter.Margin = new Padding(3, 2, 3, 2);
            btnAlter.Name = "btnAlter";
            btnAlter.Size = new Size(131, 36);
            btnAlter.TabIndex = 4;
            btnAlter.Text = "Sửa";
            btnAlter.UseVisualStyleBackColor = false;
            btnAlter.Click += btnAlter_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Chocolate;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.ControlLightLight;
            btnDelete.Location = new Point(586, 255);
            btnDelete.Margin = new Padding(3, 2, 3, 2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(131, 36);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(109, 311);
            txtSearch.Margin = new Padding(3, 2, 3, 2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(377, 23);
            txtSearch.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(24, 315);
            label6.Name = "label6";
            label6.Size = new Size(63, 15);
            label6.TabIndex = 8;
            label6.Text = "Tìm kiếm: ";
            // 
            // btnEnter
            // 
            btnEnter.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEnter.Location = new Point(503, 310);
            btnEnter.Margin = new Padding(3, 2, 3, 2);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(96, 28);
            btnEnter.TabIndex = 10;
            btnEnter.Text = "Nhập";
            btnEnter.UseVisualStyleBackColor = true;
            btnEnter.Click += btnEnter_Click;
            // 
            // btnRefesh
            // 
            btnRefesh.BackColor = Color.LightSlateGray;
            btnRefesh.Cursor = Cursors.Hand;
            btnRefesh.FlatStyle = FlatStyle.Flat;
            btnRefesh.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefesh.ForeColor = SystemColors.ControlLightLight;
            btnRefesh.Location = new Point(748, 255);
            btnRefesh.Margin = new Padding(3, 2, 3, 2);
            btnRefesh.Name = "btnRefesh";
            btnRefesh.Size = new Size(131, 36);
            btnRefesh.TabIndex = 11;
            btnRefesh.Text = "Làm Mới";
            btnRefesh.UseVisualStyleBackColor = false;
            btnRefesh.Click += btnRefesh_Click;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.BackColor = Color.Goldenrod;
            btnXuatExcel.Cursor = Cursors.Hand;
            btnXuatExcel.FlatStyle = FlatStyle.Flat;
            btnXuatExcel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnXuatExcel.ForeColor = SystemColors.ControlLightLight;
            btnXuatExcel.Location = new Point(910, 255);
            btnXuatExcel.Margin = new Padding(3, 2, 3, 2);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(149, 36);
            btnXuatExcel.TabIndex = 12;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = false;
            btnXuatExcel.Click += btnXuatExcel_Click_1;
            // 
            // frm_NhanVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1432, 710);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnRefesh);
            Controls.Add(btnEnter);
            Controls.Add(txtSearch);
            Controls.Add(label6);
            Controls.Add(btnDelete);
            Controls.Add(btnAlter);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "frm_NhanVien";
            Text = "Quản lý nhân viên";
            Load += frm_NhanVien_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label4;
        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnAlter;
        private Button btnDelete;
        private TextBox txtSDT;
        private TextBox txtTen;
        private TextBox txtDiaChi;
        private Label label5;
        private TextBox txtSearch;
        private Label label6;
        private Button btnEnter;
        private ComboBox cbmChucVu;
        private Button btnRefesh;
        private TextBox txtLuong;
        private Label label7;
        private Button btnXuatExcel;

    }
}