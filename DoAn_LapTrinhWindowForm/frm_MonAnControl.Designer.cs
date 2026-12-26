namespace DoAn_LapTrinhWindowForm
{
    partial class frm_MonAnControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            picDoAn = new PictureBox();
            lblTenMon = new Label();
            lblGia = new Label();
            btn_Them = new Button();

            ((System.ComponentModel.ISupportInitialize)picDoAn).BeginInit();
            SuspendLayout();

            //
            // picDoAn
            //
            picDoAn.BackColor = Color.FromArgb(237, 242, 248);
            picDoAn.Location = new Point(10, 10);
            picDoAn.Name = "picDoAn";
            picDoAn.Size = new Size(182, 144);
            picDoAn.SizeMode = PictureBoxSizeMode.Zoom;
            picDoAn.TabIndex = 0;
            picDoAn.TabStop = false;

            //
            // lblTenMon
            //
            lblTenMon.AutoEllipsis = true;
            lblTenMon.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTenMon.ForeColor = Color.FromArgb(25, 48, 87);
            lblTenMon.Location = new Point(10, 162);
            lblTenMon.Name = "lblTenMon";
            lblTenMon.Size = new Size(182, 30);
            lblTenMon.TabIndex = 1;
            lblTenMon.Text = "Tên món ăn";
            lblTenMon.TextAlign = ContentAlignment.MiddleLeft;

            //
            // lblGia
            //
            lblGia.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblGia.ForeColor = Color.FromArgb(37, 99, 168);
            lblGia.Location = new Point(10, 202);
            lblGia.Name = "lblGia";
            lblGia.Size = new Size(100, 36);
            lblGia.TabIndex = 2;
            lblGia.Text = "0 đ";
            lblGia.TextAlign = ContentAlignment.MiddleLeft;

            //
            // btn_Them
            //
            btn_Them.BackColor = Color.FromArgb(37, 99, 168);
            btn_Them.FlatAppearance.BorderSize = 0;
            btn_Them.FlatStyle = FlatStyle.Flat;
            btn_Them.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_Them.ForeColor = Color.White;
            btn_Them.Location = new Point(116, 202);
            btn_Them.Name = "btn_Them";
            btn_Them.Size = new Size(76, 36);
            btn_Them.TabIndex = 3;
            btn_Them.Text = "Thêm";
            btn_Them.UseVisualStyleBackColor = false;
            btn_Them.Click += btn_Them_Click;

            //
            // frm_MonAnControl
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;

            Controls.Add(picDoAn);
            Controls.Add(lblTenMon);
            Controls.Add(lblGia);
            Controls.Add(btn_Them);

            Font = new Font("Segoe UI", 10F);
            Margin = new Padding(6);
            Name = "frm_MonAnControl";
            Size = new Size(204, 250);

            ((System.ComponentModel.ISupportInitialize)picDoAn).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picDoAn;
        private Label lblTenMon;
        private Label lblGia;
        private Button btn_Them;
    }
}