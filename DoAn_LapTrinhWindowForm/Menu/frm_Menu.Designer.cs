namespace Menu
{
    partial class MenuForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            colTenMon = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlDanhMuc = new Panel();
            btn_Combo = new Button();
            btn_Food = new Button();
            btn_Drink = new Button();
            btn_All = new Button();
            pnlThanhToan = new Panel();
            btn_ThanhToan = new Button();
            lblTongTien = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvGioHang = new DataGridView();
            lblGioHang = new Label();
            pnlDoAn = new Panel();
            flpMonAn = new FlowLayoutPanel();
            textBox1 = new TextBox();
            lblDanhSach = new Label();
            pnlHeader.SuspendLayout();
            pnlDanhMuc.SuspendLayout();
            pnlThanhToan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).BeginInit();
            pnlDoAn.SuspendLayout();
            SuspendLayout();
            // 
            // colTenMon
            // 
            colTenMon.FillWeight = 34F;
            colTenMon.HeaderText = "Món";
            colTenMon.Name = "colTenMon";
            colTenMon.ReadOnly = true;
            // 
            // colDonGia
            // 
            colDonGia.FillWeight = 22F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            // 
            // colSoLuong
            // 
            colSoLuong.FillWeight = 12F;
            colSoLuong.HeaderText = "SL";
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            // 
            // colThanhTien
            // 
            colThanhTien.FillWeight = 32F;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(25, 48, 87);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1280, 86);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(28, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(215, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MENU ĐỒ ĂN";
            // 
            // pnlDanhMuc
            // 
            pnlDanhMuc.BackColor = Color.FromArgb(237, 242, 248);
            pnlDanhMuc.Controls.Add(btn_Combo);
            pnlDanhMuc.Controls.Add(btn_Food);
            pnlDanhMuc.Controls.Add(btn_Drink);
            pnlDanhMuc.Controls.Add(btn_All);
            pnlDanhMuc.Dock = DockStyle.Left;
            pnlDanhMuc.Location = new Point(0, 86);
            pnlDanhMuc.Name = "pnlDanhMuc";
            pnlDanhMuc.Padding = new Padding(12, 18, 12, 18);
            pnlDanhMuc.Size = new Size(205, 674);
            pnlDanhMuc.TabIndex = 1;
            // 
            // btn_Combo
            // 
            btn_Combo.BackColor = Color.White;
            btn_Combo.DialogResult = DialogResult.Cancel;
            btn_Combo.FlatAppearance.BorderColor = Color.FromArgb(220, 228, 238);
            btn_Combo.FlatStyle = FlatStyle.Flat;
            btn_Combo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn_Combo.ForeColor = Color.FromArgb(54, 70, 91);
            btn_Combo.Location = new Point(14, 206);
            btn_Combo.Name = "btn_Combo";
            btn_Combo.Padding = new Padding(12, 0, 0, 0);
            btn_Combo.Size = new Size(177, 44);
            btn_Combo.TabIndex = 9;
            btn_Combo.Text = "Combo";
            btn_Combo.TextAlign = ContentAlignment.MiddleLeft;
            btn_Combo.UseVisualStyleBackColor = false;
            // 
            // btn_Food
            // 
            btn_Food.BackColor = Color.White;
            btn_Food.DialogResult = DialogResult.Cancel;
            btn_Food.FlatAppearance.BorderColor = Color.FromArgb(220, 228, 238);
            btn_Food.FlatStyle = FlatStyle.Flat;
            btn_Food.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn_Food.ForeColor = Color.FromArgb(54, 70, 91);
            btn_Food.Location = new Point(14, 150);
            btn_Food.Name = "btn_Food";
            btn_Food.Padding = new Padding(12, 0, 0, 0);
            btn_Food.Size = new Size(177, 44);
            btn_Food.TabIndex = 8;
            btn_Food.Text = "Đồ Ăn";
            btn_Food.TextAlign = ContentAlignment.MiddleLeft;
            btn_Food.UseVisualStyleBackColor = false;
            // 
            // btn_Drink
            // 
            btn_Drink.BackColor = Color.White;
            btn_Drink.DialogResult = DialogResult.Cancel;
            btn_Drink.FlatAppearance.BorderColor = Color.FromArgb(220, 228, 238);
            btn_Drink.FlatStyle = FlatStyle.Flat;
            btn_Drink.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn_Drink.ForeColor = Color.FromArgb(54, 70, 91);
            btn_Drink.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Drink.Location = new Point(14, 94);
            btn_Drink.Name = "btn_Drink";
            btn_Drink.Padding = new Padding(12, 0, 0, 0);
            btn_Drink.Size = new Size(177, 44);
            btn_Drink.TabIndex = 7;
            btn_Drink.Text = "Đồ uống";
            btn_Drink.TextAlign = ContentAlignment.MiddleLeft;
            btn_Drink.UseVisualStyleBackColor = false;
            // 
            // btn_All
            // 
            btn_All.BackColor = Color.FromArgb(37, 99, 168);
            btn_All.DialogResult = DialogResult.Cancel;
            btn_All.FlatAppearance.BorderSize = 0;
            btn_All.FlatStyle = FlatStyle.Flat;
            btn_All.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn_All.ForeColor = Color.White;
            btn_All.Location = new Point(14, 38);
            btn_All.Name = "btn_All";
            btn_All.Padding = new Padding(12, 0, 0, 0);
            btn_All.Size = new Size(177, 44);
            btn_All.TabIndex = 6;
            btn_All.Text = "Tất cả";
            btn_All.TextAlign = ContentAlignment.MiddleLeft;
            btn_All.UseVisualStyleBackColor = false;
            // 
            // pnlThanhToan
            // 
            pnlThanhToan.BackColor = Color.White;
            pnlThanhToan.Controls.Add(btn_ThanhToan);
            pnlThanhToan.Controls.Add(lblTongTien);
            pnlThanhToan.Controls.Add(label2);
            pnlThanhToan.Controls.Add(label1);
            pnlThanhToan.Controls.Add(dgvGioHang);
            pnlThanhToan.Controls.Add(lblGioHang);
            pnlThanhToan.Dock = DockStyle.Right;
            pnlThanhToan.ForeColor = Color.FromArgb(37, 51, 71);
            pnlThanhToan.Location = new Point(930, 86);
            pnlThanhToan.Name = "pnlThanhToan";
            pnlThanhToan.Padding = new Padding(16);
            pnlThanhToan.Size = new Size(350, 674);
            pnlThanhToan.TabIndex = 3;
            // 
            // btn_ThanhToan
            // 
            btn_ThanhToan.BackColor = Color.FromArgb(37, 99, 168);
            btn_ThanhToan.FlatAppearance.BorderSize = 0;
            btn_ThanhToan.FlatStyle = FlatStyle.Flat;
            btn_ThanhToan.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn_ThanhToan.ForeColor = Color.White;
            btn_ThanhToan.Location = new Point(16, 620);
            btn_ThanhToan.Name = "btn_ThanhToan";
            btn_ThanhToan.Size = new Size(318, 42);
            btn_ThanhToan.TabIndex = 9;
            btn_ThanhToan.Text = "Thanh Toán";
            btn_ThanhToan.TextAlign = ContentAlignment.MiddleLeft;
            btn_ThanhToan.UseVisualStyleBackColor = false;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(37, 99, 168);
            lblTongTien.Location = new Point(16, 583);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(22, 25);
            lblTongTien.TabIndex = 5;
            lblTongTien.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(65, 78, 96);
            label2.Location = new Point(16, 555);
            label2.Name = "label2";
            label2.Size = new Size(76, 19);
            label2.TabIndex = 4;
            label2.Text = "Tổng tiền:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(45, 19);
            label1.TabIndex = 3;
            label1.Text = "label1";
            // 
            // dgvGioHang
            // 
            dgvGioHang.AllowUserToAddRows = false;
            dgvGioHang.AllowUserToDeleteRows = false;
            dgvGioHang.AllowUserToResizeColumns = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvGioHang.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGioHang.BackgroundColor = Color.White;
            dgvGioHang.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(237, 242, 248);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(44, 59, 79);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(225, 237, 252);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(25, 48, 87);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvGioHang.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvGioHang.ColumnHeadersHeight = 38;
            dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvGioHang.Columns.AddRange(new DataGridViewColumn[] { colTenMon, colDonGia, colSoLuong, colThanhTien });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(37, 51, 71);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(225, 237, 252);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(25, 48, 87);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvGioHang.DefaultCellStyle = dataGridViewCellStyle3;
            dgvGioHang.EnableHeadersVisualStyles = false;
            dgvGioHang.GridColor = Color.FromArgb(232, 237, 244);
            dgvGioHang.Location = new Point(16, 58);
            dgvGioHang.MultiSelect = false;
            dgvGioHang.Name = "dgvGioHang";
            dgvGioHang.ReadOnly = true;
            dgvGioHang.RowHeadersVisible = false;
            dgvGioHang.RowTemplate.Height = 36;
            dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGioHang.Size = new Size(318, 472);
            dgvGioHang.TabIndex = 2;
            // 
            // lblGioHang
            // 
            lblGioHang.AutoSize = true;
            lblGioHang.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblGioHang.ForeColor = Color.FromArgb(37, 51, 71);
            lblGioHang.Location = new Point(16, 16);
            lblGioHang.Name = "lblGioHang";
            lblGioHang.Size = new Size(93, 25);
            lblGioHang.TabIndex = 1;
            lblGioHang.Text = "Giỏ hàng";
            // 
            // pnlDoAn
            // 
            pnlDoAn.BackColor = Color.FromArgb(244, 247, 251);
            pnlDoAn.Controls.Add(flpMonAn);
            pnlDoAn.Controls.Add(textBox1);
            pnlDoAn.Controls.Add(lblDanhSach);
            pnlDoAn.Dock = DockStyle.Fill;
            pnlDoAn.Location = new Point(205, 86);
            pnlDoAn.Name = "pnlDoAn";
            pnlDoAn.Padding = new Padding(20, 18, 20, 16);
            pnlDoAn.Size = new Size(725, 674);
            pnlDoAn.TabIndex = 0;
            // 
            // flpMonAn
            // 
            flpMonAn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpMonAn.AutoScroll = true;
            flpMonAn.BackColor = Color.FromArgb(244, 247, 251);
            flpMonAn.Location = new Point(20, 66);
            flpMonAn.Name = "flpMonAn";
            flpMonAn.Padding = new Padding(4);
            flpMonAn.Size = new Size(685, 590);
            flpMonAn.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.BackColor = Color.White;
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.ForeColor = Color.FromArgb(37, 51, 71);
            textBox1.Location = new Point(190, 18);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Tìm kiếm món ăn...";
            textBox1.Size = new Size(515, 25);
            textBox1.TabIndex = 1;
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDanhSach.ForeColor = Color.FromArgb(37, 51, 71);
            lblDanhSach.Location = new Point(20, 17);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(153, 25);
            lblDanhSach.TabIndex = 0;
            lblDanhSach.Text = "Danh sách món ";
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(244, 247, 251);
            ClientSize = new Size(1280, 760);
            Controls.Add(pnlDoAn);
            Controls.Add(pnlThanhToan);
            Controls.Add(pnlDanhMuc);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
<<<<<<< Updated upstream:DoAn_LapTrinhWindowForm/Menu/frm_Menu.Designer.cs
            MinimumSize = new Size(900, 600);
            Name = "MenuForm";
=======
            MinimumSize = new Size(1120, 700);
            Name = "frm_Menu";
>>>>>>> Stashed changes:DoAn_LapTrinhWindowForm/frm_Menu.Designer.cs
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MENU ĐỒ ĂN";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDanhMuc.ResumeLayout(false);
            pnlThanhToan.ResumeLayout(false);
            pnlThanhToan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGioHang).EndInit();
            pnlDoAn.ResumeLayout(false);
            pnlDoAn.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlDanhMuc;
        private Panel panel2;
        private Panel pnlThanhToan;
        private Button btn_All;
        private Button btn_Combo;
        private Button btn_Food;
        private Button btn_Drink;
        private Panel pnlDoAn;
        private FlowLayoutPanel flpMonAn;
        private TextBox textBox1;
        private Label lblDanhSach;
        private DataGridView dgvGioHang;
        private Label lblGioHang;
        private Label lblTongTien;
        private Label label2;
        private Label label1;
        private Button btn_ThanhToan;
        private DataGridViewTextBoxColumn colTenMon;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colThanhTien;
    }
}
