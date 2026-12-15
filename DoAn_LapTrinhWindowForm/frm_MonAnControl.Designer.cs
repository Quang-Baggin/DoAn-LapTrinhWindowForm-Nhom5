namespace DoAn_LapTrinhWindowForm
{
    partial class frm_MonAnControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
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
            picDoAn.Location = new Point(10, 10);
            picDoAn.Name = "picDoAn";
            picDoAn.Size = new Size(178, 125);
            picDoAn.SizeMode = PictureBoxSizeMode.Zoom;
            picDoAn.TabIndex = 0;
            picDoAn.TabStop = false;
            // 
            // lblTenMon
            // 
            lblTenMon.Location = new Point(10, 145);
            lblTenMon.Name = "lblTenMon";
            lblTenMon.Size = new Size(178, 25);
            lblTenMon.TabIndex = 1;
            lblTenMon.Text = "label1";
            // 
            // lblGia
            // 
            lblGia.ImageAlign = ContentAlignment.BottomCenter;
            lblGia.Location = new Point(10, 175);
            lblGia.Name = "lblGia";
            lblGia.Size = new Size(83, 25);
            lblGia.TabIndex = 2;
            lblGia.Text = "label2";
            // 
            // btn_Them
            // 
            btn_Them.Location = new Point(105, 175);
            btn_Them.Name = "btn_Them";
            btn_Them.Size = new Size(83, 35);
            btn_Them.TabIndex = 3;
            btn_Them.Text = "Thêm";
            btn_Them.UseVisualStyleBackColor = true;
            btn_Them.Click += btn_Them_Click;
            // 
            // MonAnControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(btn_Them);
            Controls.Add(lblGia);
            Controls.Add(lblTenMon);
            Controls.Add(picDoAn);
            Name = "frm_MonAnControl";
            Size = new Size(227, 238);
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
