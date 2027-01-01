namespace DoAn_LapTrinhWindowForm
{
    partial class frm_TrangChu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_TrangChu));
            pnlSidebar = new Panel();
            label1 = new Label();
            btnToggle = new Button();
            btnDangXuat = new Button();
            flowMenu = new FlowLayoutPanel();
            btnMain = new Button();
            btnMap = new Button();
            btnPhien = new Button();
            btnFood = new Button();
            btnBC = new Button();
            btnNhomQT = new Button();
            pnlSubQT = new FlowLayoutPanel();
            btnKH = new Button();
            btnTK = new Button();
            pnlRight = new Panel();
            pnlContent = new Panel();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            pnlHeader = new Panel();
            lblPhanQuyen = new Label();
            lblTenTaiKhoan = new Label();
            lblDate = new Label();
            label2 = new Label();
            pnlSidebar.SuspendLayout();
            flowMenu.SuspendLayout();
            pnlSubQT.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(23, 32, 51);
            pnlSidebar.Controls.Add(label1);
            pnlSidebar.Controls.Add(btnToggle);
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Controls.Add(flowMenu);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(230, 908);
            pnlSidebar.TabIndex = 0;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(0, 40);
            label1.Name = "label1";
            label1.Size = new Size(230, 60);
            label1.TabIndex = 0;
            label1.Text = "NET MANAGER";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnToggle
            // 
            btnToggle.BackColor = Color.FromArgb(35, 48, 74);
            btnToggle.Dock = DockStyle.Top;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 85, 125);
            btnToggle.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 67, 97);
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.ForeColor = SystemColors.ButtonHighlight;
            btnToggle.Location = new Point(0, 0);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(230, 40);
            btnToggle.TabIndex = 7;
            btnToggle.Text = "☰  Thu gọn";
            btnToggle.UseVisualStyleBackColor = false;
            btnToggle.Click += btnToggle_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(30, 41, 64);
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 85, 125);
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 67, 97);
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.ForeColor = SystemColors.ControlLightLight;
            btnDangXuat.Location = new Point(0, 868);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(230, 40);
            btnDangXuat.TabIndex = 7;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // flowMenu
            // 
            flowMenu.AutoScroll = true;
            flowMenu.Controls.Add(btnMain);
            flowMenu.Controls.Add(btnMap);
            flowMenu.Controls.Add(btnPhien);
            flowMenu.Controls.Add(btnFood);
            flowMenu.Controls.Add(btnBC);
            flowMenu.Controls.Add(btnNhomQT);
            flowMenu.Controls.Add(pnlSubQT);
            flowMenu.FlowDirection = FlowDirection.TopDown;
            flowMenu.Location = new Point(0, 94);
            flowMenu.Name = "flowMenu";
            flowMenu.Padding = new Padding(15, 10, 0, 0);
            flowMenu.Size = new Size(230, 908);
            flowMenu.TabIndex = 8;
            flowMenu.WrapContents = false;
            // 
            // btnMain
            // 
            btnMain.BackColor = Color.FromArgb(35, 48, 74);
            btnMain.FlatAppearance.BorderSize = 0;
            btnMain.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 85, 125);
            btnMain.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 67, 97);
            btnMain.FlatStyle = FlatStyle.Flat;
            btnMain.ForeColor = SystemColors.ButtonHighlight;
            btnMain.Location = new Point(18, 13);
            btnMain.Name = "btnMain";
            btnMain.Size = new Size(200, 40);
            btnMain.TabIndex = 1;
            btnMain.Text = "Trang Chủ";
            btnMain.UseVisualStyleBackColor = false;
            btnMain.Click += btnMain_Click;
            // 
            // btnMap
            // 
            btnMap.BackColor = Color.FromArgb(35, 48, 74);
            btnMap.FlatAppearance.BorderSize = 0;
            btnMap.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 85, 125);
            btnMap.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 67, 97);
            btnMap.FlatStyle = FlatStyle.Flat;
            btnMap.ForeColor = SystemColors.ButtonHighlight;
            btnMap.Location = new Point(18, 59);
            btnMap.Name = "btnMap";
            btnMap.Size = new Size(200, 40);
            btnMap.TabIndex = 2;
            btnMap.Text = "Sơ đồ máy";
            btnMap.UseVisualStyleBackColor = false;
            btnMap.Click += btnMap_Click;
            // 
            // btnPhien
            // 
            btnPhien.BackColor = Color.FromArgb(35, 48, 74);
            btnPhien.FlatAppearance.BorderSize = 0;
            btnPhien.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 85, 125);
            btnPhien.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 67, 97);
            btnPhien.FlatStyle = FlatStyle.Flat;
            btnPhien.ForeColor = SystemColors.ButtonHighlight;
            btnPhien.Location = new Point(18, 105);
            btnPhien.Name = "btnPhien";
            btnPhien.Size = new Size(200, 40);
            btnPhien.TabIndex = 3;
            btnPhien.Text = "Quản lý phiên chơi";
            btnPhien.UseVisualStyleBackColor = false;
            btnPhien.Click += btnPhien_Click;
            // 
            // btnFood
            // 
            btnFood.BackColor = Color.FromArgb(35, 48, 74);
            btnFood.FlatAppearance.BorderSize = 0;
            btnFood.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 85, 125);
            btnFood.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 67, 97);
            btnFood.FlatStyle = FlatStyle.Flat;
            btnFood.ForeColor = SystemColors.ButtonHighlight;
            btnFood.Location = new Point(18, 151);
            btnFood.Name = "btnFood";
            btnFood.Size = new Size(200, 40);
            btnFood.TabIndex = 4;
            btnFood.Text = "Quản lý đồ ăn";
            btnFood.UseVisualStyleBackColor = false;
            btnFood.Click += btnFood_Click;
            // 
            // btnBC
            // 
            btnBC.BackColor = Color.FromArgb(35, 48, 74);
            btnBC.FlatAppearance.BorderSize = 0;
            btnBC.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 85, 125);
            btnBC.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 67, 97);
            btnBC.FlatStyle = FlatStyle.Flat;
            btnBC.ForeColor = SystemColors.ButtonHighlight;
            btnBC.Location = new Point(18, 197);
            btnBC.Name = "btnBC";
            btnBC.Size = new Size(200, 40);
            btnBC.TabIndex = 5;
            btnBC.Text = "Báo cáo và thống kê";
            btnBC.UseVisualStyleBackColor = false;
            btnBC.Click += btnBC_Click;
            // 
            // btnNhomQT
            // 
            btnNhomQT.BackColor = Color.FromArgb(30, 41, 64);
            btnNhomQT.FlatAppearance.BorderSize = 0;
            btnNhomQT.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 85, 125);
            btnNhomQT.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 67, 97);
            btnNhomQT.FlatStyle = FlatStyle.Flat;
            btnNhomQT.ForeColor = SystemColors.ControlLightLight;
            btnNhomQT.Location = new Point(18, 243);
            btnNhomQT.Name = "btnNhomQT";
            btnNhomQT.Size = new Size(200, 40);
            btnNhomQT.TabIndex = 7;
            btnNhomQT.Text = "▶  Quản trị";
            btnNhomQT.UseVisualStyleBackColor = false;
            btnNhomQT.Click += btnNhomQT_Click;
            // 
            // pnlSubQT
            // 
            pnlSubQT.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlSubQT.Controls.Add(btnKH);
            pnlSubQT.Controls.Add(btnTK);
            pnlSubQT.FlowDirection = FlowDirection.TopDown;
            pnlSubQT.Location = new Point(18, 289);
            pnlSubQT.Name = "pnlSubQT";
            pnlSubQT.Size = new Size(200, 100);
            pnlSubQT.TabIndex = 8;
            // 
            // btnKH
            // 
            btnKH.BackColor = Color.FromArgb(35, 48, 74);
            btnKH.FlatAppearance.BorderSize = 0;
            btnKH.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 85, 125);
            btnKH.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 67, 97);
            btnKH.FlatStyle = FlatStyle.Flat;
            btnKH.ForeColor = SystemColors.ButtonHighlight;
            btnKH.Location = new Point(3, 3);
            btnKH.Name = "btnKH";
            btnKH.Size = new Size(176, 36);
            btnKH.TabIndex = 2;
            btnKH.Text = "Quản lý nhân viên";
            btnKH.UseVisualStyleBackColor = false;
            btnKH.Click += btnKH_Click;
            // 
            // btnTK
            // 
            btnTK.BackColor = Color.FromArgb(35, 48, 74);
            btnTK.FlatAppearance.BorderSize = 0;
            btnTK.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 85, 125);
            btnTK.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 67, 97);
            btnTK.FlatStyle = FlatStyle.Flat;
            btnTK.ForeColor = SystemColors.ButtonHighlight;
            btnTK.Location = new Point(3, 45);
            btnTK.Name = "btnTK";
            btnTK.Size = new Size(176, 36);
            btnTK.TabIndex = 6;
            btnTK.Text = "Quản lý tài khoản";
            btnTK.UseVisualStyleBackColor = false;
            btnTK.Click += btnTK_Click;
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(pnlContent);
            pnlRight.Controls.Add(pnlHeader);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(230, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(1390, 908);
            pnlRight.TabIndex = 1;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.BackgroundImage = (Image)resources.GetObject("pnlContent.BackgroundImage");
            pnlContent.Controls.Add(label5);
            pnlContent.Controls.Add(label4);
            pnlContent.Controls.Add(label3);
            pnlContent.Controls.Add(pictureBox3);
            pnlContent.Controls.Add(pictureBox2);
            pnlContent.Controls.Add(pictureBox1);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 88);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1390, 820);
            pnlContent.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(921, 444);
            label5.Name = "label5";
            label5.Size = new Size(298, 25);
            label5.TabIndex = 4;
            label5.Text = "DỊCH VỤ CHUYÊN NGHIỆP";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(570, 284);
            label4.Name = "label4";
            label4.Size = new Size(258, 25);
            label4.TabIndex = 4;
            label4.Text = "KHÔNG GIAN HIỆN ĐẠI";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(256, 130);
            label3.Name = "label3";
            label3.Size = new Size(234, 25);
            label3.TabIndex = 3;
            label3.Text = "CẤU HÌNH MẠNH MẼ";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(848, 460);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(428, 217);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(532, 298);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(337, 191);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(207, 149);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(345, 160);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(37, 99, 235);
            pnlHeader.Controls.Add(lblPhanQuyen);
            pnlHeader.Controls.Add(lblTenTaiKhoan);
            pnlHeader.Controls.Add(lblDate);
            pnlHeader.Controls.Add(label2);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1390, 88);
            pnlHeader.TabIndex = 0;
            // 
            // lblPhanQuyen
            // 
            lblPhanQuyen.AutoSize = true;
            lblPhanQuyen.ForeColor = SystemColors.ControlLightLight;
            lblPhanQuyen.Location = new Point(1318, 45);
            lblPhanQuyen.Name = "lblPhanQuyen";
            lblPhanQuyen.Size = new Size(38, 15);
            lblPhanQuyen.TabIndex = 5;
            lblPhanQuyen.Text = "label6";
            // 
            // lblTenTaiKhoan
            // 
            lblTenTaiKhoan.AutoSize = true;
            lblTenTaiKhoan.ForeColor = SystemColors.ControlLightLight;
            lblTenTaiKhoan.Location = new Point(1318, 21);
            lblTenTaiKhoan.Name = "lblTenTaiKhoan";
            lblTenTaiKhoan.Size = new Size(38, 15);
            lblTenTaiKhoan.TabIndex = 5;
            lblTenTaiKhoan.Text = "label6";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.ForeColor = Color.FromArgb(224, 224, 224);
            lblDate.Location = new Point(24, 62);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(96, 15);
            lblDate.TabIndex = 1;
            lblDate.Text = "Ngày tháng năm";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(224, 224, 224);
            label2.Location = new Point(6, 21);
            label2.Name = "label2";
            label2.Size = new Size(265, 39);
            label2.TabIndex = 0;
            label2.Text = "Hello Manager!";
            // 
            // frm_TrangChu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1620, 908);
            Controls.Add(pnlRight);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1098, 620);
            Name = "frm_TrangChu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NET MANAGER";
            WindowState = FormWindowState.Maximized;
            Load += frm_TrangChu_Load;
            pnlSidebar.ResumeLayout(false);
            flowMenu.ResumeLayout(false);
            pnlSubQT.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlRight;
        private Panel pnlHeader;
        private Panel pnlContent;
        private Label label1;
        private Button btnMain;
        private Button btnMap;
        private Label label2;
        private Button btnBC;
        private Button btnFood;
        private Button btnPhien;
        private Button btnKH;
        private Label lblDate;
        private PictureBox pictureBox3;
        private PictureBox pictureBox2;
        private PictureBox pictureBox1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button btnTK;
        private Label lblTenTaiKhoan;
        private Label lblPhanQuyen;
        private FlowLayoutPanel flowMenu;
        private Button btnDangXuat;
        private Button btnToggle;
        private Button btnNhomQT;
        private FlowLayoutPanel pnlSubQT;
    }
}
