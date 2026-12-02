namespace DoAn_LapTrinhWindowForm
{
    public partial class frm_TrangChu : Form
    {
        public frm_TrangChu()
        {
            InitializeComponent();
            pnlSidebar.BackColor = Color.FromArgb(23, 32, 51);
            pnlRight.BackColor = Color.FromArgb(244, 246, 250);
            pnlContent.BackColor = Color.FromArgb(244, 246, 250);
            lblDate.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy");
        }
        // Mở form con, không mở trùng nếu form đó đã mở
        private void MoFormCon<T>() where T : Form, new()
        {
            foreach (Form form in MdiChildren)
            {
                if (form is T)
                {
                    form.Activate();
                    return;
                }
            }

            var formMoi = new T
            {
                MdiParent = this
            };

            formMoi.Show(); // Form MDI con dùng Show(), không dùng ShowDialog()
        }
    }
}
