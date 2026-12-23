namespace DoAn_LapTrinhWindowForm.UI
{
    partial class frm_GiaHanPhienChoi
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
            rdoGiaHanTheoGio = new RadioButton();
            nudSoGio = new NumericUpDown();
            rdoNapTien = new RadioButton();
            nudSoTien = new NumericUpDown();
            btnXacNhan = new Button();
            btnHuy = new Button();
            ((System.ComponentModel.ISupportInitialize)nudSoGio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoTien).BeginInit();
            SuspendLayout();
            // 
            // rdoGiaHanTheoGio
            // 
            rdoGiaHanTheoGio.AutoSize = true;
            rdoGiaHanTheoGio.Checked = true;
            rdoGiaHanTheoGio.Location = new Point(33, 31);
            rdoGiaHanTheoGio.Name = "rdoGiaHanTheoGio";
            rdoGiaHanTheoGio.Size = new Size(140, 24);
            rdoGiaHanTheoGio.TabIndex = 0;
            rdoGiaHanTheoGio.TabStop = true;
            rdoGiaHanTheoGio.Text = "Gia hạn theo giờ";
            rdoGiaHanTheoGio.UseVisualStyleBackColor = true;
            rdoGiaHanTheoGio.CheckedChanged += rdoGiaHanTheoGio_CheckedChanged;
            // 
            // nudSoGio
            // 
            nudSoGio.Location = new Point(193, 28);
            nudSoGio.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoGio.Name = "nudSoGio";
            nudSoGio.Size = new Size(150, 27);
            nudSoGio.TabIndex = 1;
            nudSoGio.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // rdoNapTien
            // 
            rdoNapTien.AutoSize = true;
            rdoNapTien.Location = new Point(33, 83);
            rdoNapTien.Name = "rdoNapTien";
            rdoNapTien.Size = new Size(156, 24);
            rdoNapTien.TabIndex = 2;
            rdoNapTien.Text = "Nạp tiền vào số dư";
            rdoNapTien.UseVisualStyleBackColor = true;
            rdoNapTien.CheckedChanged += rdoNapTien_CheckedChanged;
            // 
            // nudSoTien
            // 
            nudSoTien.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            nudSoTien.Location = new Point(195, 83);
            nudSoTien.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudSoTien.Minimum = new decimal(new int[] { 5000, 0, 0, 0 });
            nudSoTien.Name = "nudSoTien";
            nudSoTien.Size = new Size(150, 27);
            nudSoTien.TabIndex = 1;
            nudSoTien.ThousandsSeparator = true;
            nudSoTien.Value = new decimal(new int[] { 5000, 0, 0, 0 });
            // 
            // btnXacNhan
            // 
            btnXacNhan.BackColor = Color.LightGreen;
            btnXacNhan.DialogResult = DialogResult.OK;
            btnXacNhan.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnXacNhan.ForeColor = Color.White;
            btnXacNhan.Location = new Point(51, 153);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(122, 41);
            btnXacNhan.TabIndex = 3;
            btnXacNhan.Text = "XÁC NHẬN";
            btnXacNhan.UseVisualStyleBackColor = false;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // btnHuy
            // 
            btnHuy.BackColor = Color.IndianRed;
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(212, 153);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(109, 41);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "HỦY";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // frm_GiaHanPhienChoi
            // 
            AcceptButton = btnXacNhan;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnHuy;
            ClientSize = new Size(380, 241);
            Controls.Add(btnHuy);
            Controls.Add(btnXacNhan);
            Controls.Add(rdoNapTien);
            Controls.Add(nudSoTien);
            Controls.Add(nudSoGio);
            Controls.Add(rdoGiaHanTheoGio);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "frm_GiaHanPhienChoi";
            Text = "frm_GiaHanPhienChoi";
            ((System.ComponentModel.ISupportInitialize)nudSoGio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoTien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rdoGiaHanTheoGio;
        private NumericUpDown nudSoGio;
        private RadioButton rdoNapTien;
        private NumericUpDown nudSoTien;
        private Button btnXacNhan;
        private Button btnHuy;
    }
}