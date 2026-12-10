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
            pnlSidebar.Margin = new Padding(4, 5, 4, 5);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(329, 1050);
            pnlSidebar.TabIndex = 0;
            // 
            // btnBC
            // 
            btnBC.Location = new Point(54, 950);
            btnBC.Margin = new Padding(4, 5, 4, 5);
            btnBC.Name = "btnBC";
            btnBC.Size = new Size(206, 68);
            btnBC.TabIndex = 5;
            btnBC.Text = "Báo cáo và thống kê";
            btnBC.UseVisualStyleBackColor = true;
            // 
            // btnFood
            // 
            btnFood.Location = new Point(54, 793);
            btnFood.Margin = new Padding(4, 5, 4, 5);
            btnFood.Name = "btnFood";
            btnFood.Size = new Size(206, 68);
            btnFood.TabIndex = 4;
            btnFood.Text = "Quản lý đồ ăn";
            btnFood.UseVisualStyleBackColor = true;
            // 
            // btnPhien
            // 
            btnPhien.Location = new Point(54, 642);
            btnPhien.Margin = new Padding(4, 5, 4, 5);
            btnPhien.Name = "btnPhien";
            btnPhien.Size = new Size(206, 68);
            btnPhien.TabIndex = 3;
            btnPhien.Text = "Quản lý phiên chơi";
            btnPhien.UseVisualStyleBackColor = true;
            // 
            // btnKH
            // 
            btnKH.Location = new Point(54, 472);
            btnKH.Margin = new Padding(4, 5, 4, 5);
            btnKH.Name = "btnKH";
            btnKH.Size = new Size(206, 68);
            btnKH.TabIndex = 2;
            btnKH.Text = "Quản lý khách hàng";
            btnKH.UseVisualStyleBackColor = true;
            btnKH.Click += btnKH_Click;
            // 
            // btnMap
            // 
            btnMap.Location = new Point(54, 310);
            btnMap.Margin = new Padding(4, 5, 4, 5);
            btnMap.Name = "btnMap";
            btnMap.Size = new Size(206, 68);
            btnMap.TabIndex = 2;
            btnMap.Text = "Sơ đồ máy";
            btnMap.UseVisualStyleBackColor = true;
            btnMap.Click += btnMap_Click;
            // 
            // btnMain
            // 
            btnMain.Location = new Point(54, 153);
            btnMain.Margin = new Padding(4, 5, 4, 5);
            btnMain.Name = "btnMain";
            btnMain.Size = new Size(206, 68);
            btnMain.TabIndex = 1;
            btnMain.Text = "Trang Chủ";
            btnMain.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(37, 35);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(253, 45);
            label1.TabIndex = 0;
            label1.Text = "NET MANAGER";
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(pnlContent);
            pnlRight.Controls.Add(pnlHeader);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(329, 0);
            pnlRight.Margin = new Padding(4, 5, 4, 5);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(1311, 1050);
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
            pnlContent.Location = new Point(0, 148);
            pnlContent.Margin = new Padding(4, 5, 4, 5);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1311, 902);
            pnlContent.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(813, 493);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(445, 37);
            label5.TabIndex = 4;
            label5.Text = "DỊCH VỤ CHUYÊN NGHIỆP";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(446, 298);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(389, 37);
            label4.TabIndex = 4;
            label4.Text = "KHÔNG GIAN HIỆN ĐẠI";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(107, 145);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(348, 37);
            label3.TabIndex = 3;
            label3.Text = "CẤU HÌNH MẠNH MẼ";
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(743, 527);
            pictureBox3.Margin = new Padding(4, 5, 4, 5);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(531, 317);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(417, 328);
            pictureBox2.Margin = new Padding(4, 5, 4, 5);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(467, 303);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(63, 175);
            pictureBox1.Margin = new Padding(4, 5, 4, 5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(457, 250);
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
            pnlHeader.Margin = new Padding(4, 5, 4, 5);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1311, 148);
            pnlHeader.TabIndex = 0;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.ForeColor = Color.FromArgb(224, 224, 224);
            lblDate.Location = new Point(34, 103);
            lblDate.Margin = new Padding(4, 0, 4, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(145, 25);
            lblDate.TabIndex = 1;
            lblDate.Text = "Ngày tháng năm";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(224, 224, 224);
            label2.Location = new Point(9, 35);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(395, 61);
            label2.TabIndex = 0;
            label2.Text = "Hello Manager!";
            // 
            // frm_TrangChu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1640, 1050);
            Controls.Add(pnlRight);
            Controls.Add(pnlSidebar);
            Margin = new Padding(4, 5, 4, 5);
            MinimumSize = new Size(1562, 1006);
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
