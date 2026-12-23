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
            cbmChucVu = new ComboBox();
            textBox4 = new TextBox();
            label5 = new Label();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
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
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbmChucVu);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.ForeColor = Color.Black;
            groupBox1.Location = new Point(234, 84);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(467, 198);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin nhân viên";
            // 
            // cbmChucVu
            // 
            cbmChucVu.FormattingEnabled = true;
            cbmChucVu.Location = new Point(129, 108);
            cbmChucVu.Name = "cbmChucVu";
            cbmChucVu.Size = new Size(276, 25);
            cbmChucVu.TabIndex = 8;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(126, 146);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(279, 25);
            textBox4.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(19, 149);
            label5.Name = "label5";
            label5.Size = new Size(49, 15);
            label5.TabIndex = 6;
            label5.Text = "Địa chỉ: ";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(126, 64);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(279, 25);
            textBox2.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(126, 23);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(279, 25);
            textBox1.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(19, 111);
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
            label3.Location = new Point(18, 67);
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
            label2.Location = new Point(19, 26);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 0;
            label2.Text = "Tên nhân viên:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(326, 20);
            label1.Name = "label1";
            label1.Size = new Size(280, 40);
            label1.TabIndex = 1;
            label1.Text = "Quản Lý Nhân Viên";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 393);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(926, 253);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.DarkOliveGreen;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.Transparent;
            btnAdd.Location = new Point(31, 299);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(73, 35);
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
            btnAlter.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlter.ForeColor = SystemColors.ButtonHighlight;
            btnAlter.Location = new Point(169, 299);
            btnAlter.Name = "btnAlter";
            btnAlter.Size = new Size(73, 35);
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
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.ControlLightLight;
            btnDelete.Location = new Point(317, 299);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(73, 35);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(86, 363);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(317, 23);
            txtSearch.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(17, 366);
            label6.Name = "label6";
            label6.Size = new Size(63, 15);
            label6.TabIndex = 8;
            label6.Text = "Tìm kiếm: ";
            // 
            // btnEnter
            // 
            btnEnter.Location = new Point(419, 359);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(73, 28);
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
            btnRefesh.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRefesh.ForeColor = SystemColors.ControlLightLight;
            btnRefesh.Location = new Point(448, 299);
            btnRefesh.Name = "btnRefesh";
            btnRefesh.Size = new Size(73, 35);
            btnRefesh.TabIndex = 11;
            btnRefesh.Text = "Làm Mới";
            btnRefesh.UseVisualStyleBackColor = false;
            btnRefesh.Click += btnRefesh_Click;
            // 
            // frm_NhanVien
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 658);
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
        private TextBox textBox2;
        private TextBox textBox1;
        private TextBox textBox4;
        private Label label5;
        private TextBox txtSearch;
        private Label label6;
        private Button btnEnter;
        private ComboBox cbmChucVu;
        private Button btnRefesh;
    }
}