using DoAn_LapTrinhWindowForm.UI;
using DoAn_LapTrinhWindowForm.DAL.models;

namespace DoAn_LapTrinhWindowForm
{
    public partial class frm_TrangChu : Form
    {
        private bool daThu = false;
        private readonly Dictionary<Button, string> chuDay = new();
        public frm_TrangChu(TaiKhoan taiKhoan)
        {
            InitializeComponent();
            foreach (Button b in flowMenu.Controls.OfType<Button>())
                chuDay[b] = b.Text;           // nhớ chữ đầy đủ của từng nút
            chuDay[btnDangXuat] = btnDangXuat.Text;
            TaiKhoanDangNhap = taiKhoan;
            lblDate.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy");
            PhanQuyenGiaoDien();
            pnlSubQT.Visible = false;     // lúc đầu nhóm đóng
            lblTenTaiKhoan.Text = "Tài khoản: " + taiKhoan.TenTaiKhoan;
            lblPhanQuyen.Text = "Quyền: " + taiKhoan.PhanQuyen;
        }

        public TaiKhoan TaiKhoanDangNhap { get; private set; }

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

        private void PhanQuyenGiaoDien()
        {
            bool laAdmin = TaiKhoanDangNhap.PhanQuyen == "Admin";

            btnMap.Visible = laAdmin;
            btnKH.Visible = laAdmin;
            btnPhien.Visible = laAdmin;
            btnBC.Visible = laAdmin;
            btnTK.Visible = laAdmin;
            btnNhomQT.Visible = laAdmin;
            btnMain.Visible = true;
            btnFood.Visible = true;
        }

        private void btnTK_Click(object sender, EventArgs e)
        {
            MoFormCon(new frm_TaiKhoan());
        }
   
        private void frm_TrangChu_Load(object sender, EventArgs e)
        {

        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            var xacNhan = MessageBox.Show(
        "Bạn có chắc muốn đăng xuất?",
        "Xác nhận",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question
    );

            if (xacNhan != DialogResult.Yes)
                return;

            this.Close();
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            if (daThu) pnlSubQT.Visible = false;
            daThu = !daThu;

            pnlSidebar.Width = daThu ? 60 : 230;
            label1.Visible = !daThu;
            flowMenu.Padding = new Padding(daThu ? 8 : 15, 10, 0, 0);
            btnToggle.Text = daThu ? "☰" : "☰  Thu gọn";

            foreach (var cap in chuDay)
            {
                Button b = cap.Key;
                string chuDayDu = cap.Value;
                b.Text = daThu ? chuDayDu.Substring(0, 1) : chuDayDu;   // thu gọn thì chỉ giữ chữ cái đầu
                if (b != btnDangXuat) b.Width = daThu ? 44 : 200;
            }
        }
        private void CapNhatMuiTen()
        {
            if (daThu) return;
            btnNhomQT.Text = (pnlSubQT.Visible ? "▼  " : "▶  ") + "Quản trị";
            chuDay[btnNhomQT] = btnNhomQT.Text;   // để lần mở rộng sau khôi phục đúng chữ
        }
        private void btnNhomQT_Click(object sender, EventArgs e)
        {
            if (daThu) btnToggle_Click(sender, e);   // đang thu gọn thì mở sidebar ra trước
            pnlSubQT.Visible = !pnlSubQT.Visible;
            CapNhatMuiTen();
        }
    }
}

