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
            btnBC = new Button();
            btnFood = new Button();
            btnPhien = new Button();
            btnKH = new Button();
            btnMap = new Button();
            btnMain = new Button();
            label1 = new Label();
            pnlRight = new Panel();
            pnlContent = new Panel();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            pnlHeader = new Panel();
            lblDate = new Label();
            label2 = new Label();
            pnlSidebar.SuspendLayout();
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
            pnlSidebar.BackColor = Color.DimGray;
            pnlSidebar.Controls.Add(btnBC);
            pnlSidebar.Controls.Add(btnFood);
            pnlSidebar.Controls.Add(btnPhien);
            pnlSidebar.Controls.Add(btnKH);
            pnlSidebar.Controls.Add(btnMap);
            pnlSidebar.Controls.Add(btnMain);
            pnlSidebar.Controls.Add(label1);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(3, 4, 3, 4);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(263, 840);
            pnlSidebar.TabIndex = 0;
            // 
            // btnBC
            // 
            btnBC.Location = new Point(43, 760);
            btnBC.Margin = new Padding(3, 4, 3, 4);
            btnBC.Name = "btnBC";
            btnBC.Size = new Size(165, 54);
            btnBC.TabIndex = 5;
            btnBC.Text = "Báo cáo và thống kê";
            btnBC.UseVisualStyleBackColor = true;
            btnBC.Click += btnBC_Click;
            // 
            // btnFood
            // 
            btnFood.Location = new Point(43, 634);
            btnFood.Margin = new Padding(3, 4, 3, 4);
            btnFood.Name = "btnFood";
            btnFood.Size = new Size(165, 54);
            btnFood.TabIndex = 4;
            btnFood.Text = "Quản lý đồ ăn";
            btnFood.UseVisualStyleBackColor = true;
            btnFood.Click += btnFood_Click;
            // 
            // btnPhien
            // 
            btnPhien.Location = new Point(43, 514);
            btnPhien.Margin = new Padding(3, 4, 3, 4);
            btnPhien.Name = "btnPhien";
            btnPhien.Size = new Size(165, 54);
            btnPhien.TabIndex = 3;
            btnPhien.Text = "Quản lý phiên chơi";
            btnPhien.UseVisualStyleBackColor = true;
            btnPhien.Click += btnPhien_Click;
            // 
            // btnKH
            // 
            btnKH.Location = new Point(43, 378);
            btnKH.Margin = new Padding(3, 4, 3, 4);
            btnKH.Name = "btnKH";
            btnKH.Size = new Size(165, 54);
            btnKH.TabIndex = 2;
            btnKH.Text = "Quản lý khách hàng";
            btnKH.UseVisualStyleBackColor = true;
            btnKH.Click += btnKH_Click;
            // 
            // btnMap
            // 
            btnMap.Location = new Point(43, 248);
            btnMap.Margin = new Padding(3, 4, 3, 4);
            btnMap.Name = "btnMap";
            btnMap.Size = new Size(165, 54);
            btnMap.TabIndex = 2;
            btnMap.Text = "Sơ đồ máy";
            btnMap.UseVisualStyleBackColor = true;
            btnMap.Click += btnMap_Click;
            // 
            // btnMain
            // 
            btnMain.Location = new Point(43, 122);
            btnMain.Margin = new Padding(3, 4, 3, 4);
            btnMain.Name = "btnMain";
            btnMain.Size = new Size(165, 54);
            btnMain.TabIndex = 1;
            btnMain.Text = "Trang Chủ";
            btnMain.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(30, 28);
            label1.Name = "label1";
            label1.Size = new Size(211, 37);
            label1.TabIndex = 0;
            label1.Text = "NET MANAGER";
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(pnlContent);
            pnlRight.Controls.Add(pnlHeader);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(263, 0);
            pnlRight.Margin = new Padding(3, 4, 3, 4);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(1049, 840);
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
            pnlContent.Location = new Point(0, 118);
            pnlContent.Margin = new Padding(3, 4, 3, 4);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1049, 722);
            pnlContent.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(650, 394);
            label5.Name = "label5";
            label5.Size = new Size(383, 31);
            label5.TabIndex = 4;
            label5.Text = "DỊCH VỤ CHUYÊN NGHIỆP";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(357, 238);
            label4.Name = "label4";
            label4.Size = new Size(333, 31);
            label4.TabIndex = 4;
            label4.Text = "KHÔNG GIAN HIỆN ĐẠI";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(86, 116);
            label3.Name = "label3";
            label3.Size = new Size(297, 31);
            label3.TabIndex = 3;
            label3.Text = "CẤU HÌNH MẠNH MẼ";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(594, 422);
            pictureBox3.Margin = new Padding(3, 4, 3, 4);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(425, 254);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(334, 262);
            pictureBox2.Margin = new Padding(3, 4, 3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(374, 242);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(50, 140);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(366, 200);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(37, 99, 235);
            pnlHeader.Controls.Add(lblDate);
            pnlHeader.Controls.Add(label2);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1049, 118);
            pnlHeader.TabIndex = 0;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.ForeColor = Color.FromArgb(224, 224, 224);
            lblDate.Location = new Point(27, 82);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(119, 20);
            lblDate.TabIndex = 1;
            lblDate.Text = "Ngày tháng năm";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(224, 224, 224);
            label2.Location = new Point(7, 28);
            label2.Name = "label2";
            label2.Size = new Size(332, 52);
            label2.TabIndex = 0;
            label2.Text = "Hello Manager!";
            // 
            // frm_TrangChu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1312, 840);
            Controls.Add(pnlRight);
            Controls.Add(pnlSidebar);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1253, 814);
            Name = "frm_TrangChu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NET MANAGER";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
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
    }
}
