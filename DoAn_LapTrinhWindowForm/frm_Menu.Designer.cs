namespace DoAn_LapTrinhWindowForm
{
    partial class frm_Menu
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
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(45, 45, 48);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1135, 93);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(26, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(243, 46);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MENU ĐỒ ĂN";
            // 
            // pnlDanhMuc
            // 
            pnlDanhMuc.BackColor = Color.FromArgb(248, 249, 250);
            pnlDanhMuc.Controls.Add(btn_Combo);
            pnlDanhMuc.Controls.Add(btn_Food);
            pnlDanhMuc.Controls.Add(btn_Drink);
            pnlDanhMuc.Controls.Add(btn_All);
            pnlDanhMuc.Dock = DockStyle.Left;
            pnlDanhMuc.Location = new Point(0, 93);
            pnlDanhMuc.Name = "pnlDanhMuc";
            pnlDanhMuc.Size = new Size(188, 513);
            pnlDanhMuc.TabIndex = 1;
            // 
            // btn_Combo
            // 
            btn_Combo.BackColor = Color.WhiteSmoke;
            btn_Combo.FlatStyle = FlatStyle.Flat;
            btn_Combo.Font = new Font("Segoe UI", 15F);
            btn_Combo.Location = new Point(12, 162);
            btn_Combo.Name = "btn_Combo";
            btn_Combo.Size = new Size(170, 45);
            btn_Combo.TabIndex = 9;
            btn_Combo.Text = "Combo";
            btn_Combo.TextAlign = ContentAlignment.MiddleLeft;
            btn_Combo.UseVisualStyleBackColor = false;
            // 
            // btn_Food
            // 
            btn_Food.BackColor = Color.WhiteSmoke;
            btn_Food.FlatStyle = FlatStyle.Flat;
            btn_Food.Font = new Font("Segoe UI", 15F);
            btn_Food.Location = new Point(12, 111);
            btn_Food.Name = "btn_Food";
            btn_Food.Size = new Size(170, 45);
            btn_Food.TabIndex = 8;
            btn_Food.Text = "Đồ Ăn";
            btn_Food.TextAlign = ContentAlignment.MiddleLeft;
            btn_Food.UseVisualStyleBackColor = false;
            // 
            // btn_Drink
            // 
            btn_Drink.BackColor = Color.WhiteSmoke;
            btn_Drink.FlatStyle = FlatStyle.Flat;
            btn_Drink.Font = new Font("Segoe UI", 15F);
            btn_Drink.ImageAlign = ContentAlignment.MiddleLeft;
            btn_Drink.Location = new Point(12, 60);
            btn_Drink.Name = "btn_Drink";
            btn_Drink.Size = new Size(170, 45);
            btn_Drink.TabIndex = 7;
            btn_Drink.Text = "Đồ uống";
            btn_Drink.TextAlign = ContentAlignment.MiddleLeft;
            btn_Drink.UseVisualStyleBackColor = false;
            // 
            // btn_All
            // 
            btn_All.BackColor = Color.WhiteSmoke;
            btn_All.FlatStyle = FlatStyle.Flat;
            btn_All.Font = new Font("Segoe UI", 15F);
            btn_All.Location = new Point(12, 9);
            btn_All.Name = "btn_All";
            btn_All.Size = new Size(170, 45);
            btn_All.TabIndex = 6;
            btn_All.Text = "Tất cả";
            btn_All.TextAlign = ContentAlignment.MiddleLeft;
            btn_All.UseVisualStyleBackColor = false;
            // 
            // pnlThanhToan
            // 
            pnlThanhToan.BackColor = Color.WhiteSmoke;
            pnlThanhToan.Controls.Add(btn_ThanhToan);
            pnlThanhToan.Controls.Add(lblTongTien);
            pnlThanhToan.Controls.Add(label2);
            pnlThanhToan.Controls.Add(label1);
            pnlThanhToan.Controls.Add(dgvGioHang);
            pnlThanhToan.Controls.Add(lblGioHang);
            pnlThanhToan.Dock = DockStyle.Right;
            pnlThanhToan.Location = new Point(916, 93);
            pnlThanhToan.Name = "pnlThanhToan";
            pnlThanhToan.Size = new Size(219, 513);
            pnlThanhToan.TabIndex = 3;
            // 
            // btn_ThanhToan
            // 
            btn_ThanhToan.BackColor = Color.WhiteSmoke;
            btn_ThanhToan.FlatStyle = FlatStyle.Flat;
            btn_ThanhToan.Font = new Font("Segoe UI", 15F);
            btn_ThanhToan.Location = new Point(3, 457);
            btn_ThanhToan.Name = "btn_ThanhToan";
            btn_ThanhToan.Size = new Size(203, 45);
            btn_ThanhToan.TabIndex = 9;
            btn_ThanhToan.Text = "Thanh Toán";
            btn_ThanhToan.TextAlign = ContentAlignment.MiddleLeft;
            btn_ThanhToan.UseVisualStyleBackColor = false;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 15F);
            lblTongTien.Location = new Point(16, 417);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(23, 28);
            lblTongTien.TabIndex = 5;
            lblTongTien.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(9, 389);
            label2.Name = "label2";
            label2.Size = new Size(99, 28);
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
            dgvGioHang.BackgroundColor = Color.WhiteSmoke;
            dgvGioHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGioHang.GridColor = SystemColors.Menu;
            dgvGioHang.Location = new Point(0, 40);
            dgvGioHang.Name = "dgvGioHang";
            dgvGioHang.Size = new Size(216, 346);
            dgvGioHang.TabIndex = 2;
            // 
            // lblGioHang
            // 
            lblGioHang.AutoSize = true;
            lblGioHang.Font = new Font("Segoe UI", 15F);
            lblGioHang.Location = new Point(16, 9);
            lblGioHang.Name = "lblGioHang";
            lblGioHang.Size = new Size(92, 28);
            lblGioHang.TabIndex = 1;
            lblGioHang.Text = "Giỏ hàng";
            // 
            // pnlDoAn
            // 
            pnlDoAn.BackColor = Color.LightGray;
            pnlDoAn.Controls.Add(flpMonAn);
            pnlDoAn.Controls.Add(textBox1);
            pnlDoAn.Controls.Add(lblDanhSach);
            pnlDoAn.Dock = DockStyle.Fill;
            pnlDoAn.Location = new Point(188, 93);
            pnlDoAn.Name = "pnlDoAn";
            pnlDoAn.Size = new Size(728, 513);
            pnlDoAn.TabIndex = 0;
            // 
            // flpMonAn
            // 
            flpMonAn.AutoScroll = true;
            flpMonAn.Location = new Point(20, 60);
            flpMonAn.Name = "flpMonAn";
            flpMonAn.Size = new Size(663, 435);
            flpMonAn.TabIndex = 2;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.WhiteSmoke;
            textBox1.Location = new Point(371, 15);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(299, 25);
            textBox1.TabIndex = 1;
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Font = new Font("Segoe UI", 15F);
            lblDanhSach.Location = new Point(3, 12);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(151, 28);
            lblDanhSach.TabIndex = 0;
            lblDanhSach.Text = "Danh sách món ";
            // 
            // frm_Menu
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1135, 606);
            Controls.Add(pnlDoAn);
            Controls.Add(pnlThanhToan);
            Controls.Add(pnlDanhMuc);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(900, 600);
            Name = "frm_Menu";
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
    }
}
