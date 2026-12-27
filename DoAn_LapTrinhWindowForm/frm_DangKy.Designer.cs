namespace DoAn_LapTrinhWindowForm.UI
{
    partial class frm_DangKy
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTenTK;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.Label lblNhapLai;
        private System.Windows.Forms.TextBox txtTenTK;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.TextBox txtNhapLaiMatKhau;
        private System.Windows.Forms.Button btnDangKy;
        private System.Windows.Forms.Button btnHuy;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblTenTK = new Label();
            lblMatKhau = new Label();
            lblNhapLai = new Label();
            txtTenTK = new TextBox();
            txtMatKhau = new TextBox();
            txtNhapLaiMatKhau = new TextBox();
            btnDangKy = new Button();
            btnHuy = new Button();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.Location = new Point(150, 42);
            lblTieuDe.Margin = new Padding(4, 0, 4, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(272, 45);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "TẠO TÀI KHOẢN";
            // 
            // lblTenTK
            // 
            lblTenTK.AutoSize = true;
            lblTenTK.Location = new Point(57, 150);
            lblTenTK.Margin = new Padding(4, 0, 4, 0);
            lblTenTK.Name = "lblTenTK";
            lblTenTK.Size = new Size(116, 25);
            lblTenTK.TabIndex = 1;
            lblTenTK.Text = "Tên tài khoản";
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(57, 258);
            lblMatKhau.Margin = new Padding(4, 0, 4, 0);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(86, 25);
            lblMatKhau.TabIndex = 3;
            lblMatKhau.Text = "Mật khẩu";
            // 
            // lblNhapLai
            // 
            lblNhapLai.AutoSize = true;
            lblNhapLai.Location = new Point(57, 367);
            lblNhapLai.Margin = new Padding(4, 0, 4, 0);
            lblNhapLai.Name = "lblNhapLai";
            lblNhapLai.Size = new Size(156, 25);
            lblNhapLai.TabIndex = 5;
            lblNhapLai.Text = "Nhập lại mật khẩu";
            // 
            // txtTenTK
            // 
            txtTenTK.Location = new Point(57, 192);
            txtTenTK.Margin = new Padding(4, 5, 4, 5);
            txtTenTK.MaxLength = 50;
            txtTenTK.Name = "txtTenTK";
            txtTenTK.Size = new Size(484, 31);
            txtTenTK.TabIndex = 2;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(57, 300);
            txtMatKhau.Margin = new Padding(4, 5, 4, 5);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(484, 31);
            txtMatKhau.TabIndex = 4;
            txtMatKhau.UseSystemPasswordChar = true;
            // 
            // txtNhapLaiMatKhau
            // 
            txtNhapLaiMatKhau.Location = new Point(57, 408);
            txtNhapLaiMatKhau.Margin = new Padding(4, 5, 4, 5);
            txtNhapLaiMatKhau.Name = "txtNhapLaiMatKhau";
            txtNhapLaiMatKhau.Size = new Size(484, 31);
            txtNhapLaiMatKhau.TabIndex = 6;
            txtNhapLaiMatKhau.UseSystemPasswordChar = true;
            // 
            // btnDangKy
            // 
            btnDangKy.Location = new Point(129, 483);
            btnDangKy.Margin = new Padding(4, 5, 4, 5);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(157, 53);
            btnDangKy.TabIndex = 7;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.Click += btnDangKy_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(314, 483);
            btnHuy.Margin = new Padding(4, 5, 4, 5);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(157, 53);
            btnHuy.TabIndex = 8;
            btnHuy.Text = "Hủy";
            btnHuy.Click += btnHuy_Click;
            // 
            // frm_DangKy
            // 
            AcceptButton = btnDangKy;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnHuy;
            ClientSize = new Size(600, 567);
            Controls.Add(lblTieuDe);
            Controls.Add(lblTenTK);
            Controls.Add(txtTenTK);
            Controls.Add(lblMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(lblNhapLai);
            Controls.Add(txtNhapLaiMatKhau);
            Controls.Add(btnDangKy);
            Controls.Add(btnHuy);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 5, 4, 5);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frm_DangKy";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đăng ký tài khoản";
            Load += frm_DangKy_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}