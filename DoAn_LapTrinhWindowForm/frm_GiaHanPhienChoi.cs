using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace DoAn_LapTrinhWindowForm.UI
{
    public partial class frm_GiaHanPhienChoi : Form
    {
        public frm_GiaHanPhienChoi()
        {
            InitializeComponent();
        }

        public bool ChonGiaHanTheoGio => rdoGiaHanTheoGio.Checked;
        public decimal SoGio => nudSoGio.Value;
        public decimal SoTien => nudSoTien.Value;

        private void btnHuy_Click(object sender, EventArgs e)
        {

        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {

        }

        private void rdoGiaHanTheoGio_CheckedChanged(object sender, EventArgs e)
        {
            nudSoGio.Enabled = rdoGiaHanTheoGio.Checked;
            nudSoTien.Enabled = !rdoGiaHanTheoGio.Checked;
        }

        private void rdoNapTien_CheckedChanged(object sender, EventArgs e)
        {
            nudSoTien.Enabled = rdoNapTien.Checked;
            nudSoGio.Enabled = !rdoNapTien.Checked;
        }
    }
}
