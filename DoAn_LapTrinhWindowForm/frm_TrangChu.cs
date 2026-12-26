using DoAn_LapTrinhWindowForm.UI;

namespace DoAn_LapTrinhWindowForm
{
    public partial class frm_TrangChu : Form
    {
        public frm_TrangChu()
        {
            InitializeComponent();

            lblDate.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy");
        }
        // Mở form con, không mở trùng nếu form đó đã mở
        private void MoFormCon(Form f)
        {
            foreach (Form formCu in pnlContent.Controls.OfType<Form>().ToArray())
            {
                formCu.Close();
                formCu.Dispose();
            }

            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(f);
            f.Show();
            f.BringToFront();
        }

        private void btnKH_Click(object sender, EventArgs e)
        {
            MoFormCon(new frm_NhanVien());
        }

        private void btnMap_Click(object sender, EventArgs e)
        {
            MoFormCon(new frm_SoDoMay());
        }

        private void btnPhien_Click(object sender, EventArgs e)
        {
            MoFormCon(new frm_PhienChoi());
        }

        private void btnFood_Click(object sender, EventArgs e)
        {
            MoFormCon(new frm_Menu());
        }

        private void btnBC_Click(object sender, EventArgs e)
        {
            MoFormCon(new frm_BaoCaoThongKe());
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            // Xóa các form con đang hiển thị
            foreach (Form formCu in pnlContent.Controls.OfType<Form>().ToArray())
            {
                formCu.Close();
                formCu.Dispose();
            }
        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            MoFormCon(new frm_TaiKhoan());
        }
    }
}

