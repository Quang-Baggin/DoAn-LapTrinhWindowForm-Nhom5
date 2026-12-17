using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace DoAn_LapTrinhWindowForm
{
    public partial class frm_MonAnControl : UserControl
    {
        public frm_MonAnControl()
        {
            InitializeComponent();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TenMon
        {
            get => lblTenMon.Text;
            set => lblTenMon.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal Gia { get; private set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image? HinhAnh
        {
            get => picDoAn.Image;
            set => picDoAn.Image = value;
        }

        public event EventHandler? ThemMon;

        public void GanDuLieu(string ten, decimal gia)
        {
            TenMon = ten;
            Gia = gia;
            lblGia.Text = $"{gia:N0}đ";
        }

        private void btn_Them_Click(object? sender, EventArgs e)
        {
            ThemMon?.Invoke(this, EventArgs.Empty);
        }
    }
}