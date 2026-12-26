using System.ComponentModel;

namespace DoAn_LapTrinhWindowForm
{
    public partial class frm_MonAnControl : UserControl
    {
        private Image? anhMonAn;

        public frm_MonAnControl()
        {
            InitializeComponent();

            Disposed += (s, e) => anhMonAn?.Dispose();
        }

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public string TenMon
        {
            get => lblTenMon.Text;
            set => lblTenMon.Text = value;
        }

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
        public decimal Gia { get; private set; }

        [DesignerSerializationVisibility(
            DesignerSerializationVisibility.Hidden)]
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
            lblGia.Text = $"{gia:N0} đ";
        }

        public void GanHinhAnh(byte[]? duLieuAnh)
        {
            picDoAn.Image = null;

            anhMonAn?.Dispose();
            anhMonAn = null;

            if (duLieuAnh == null || duLieuAnh.Length == 0)
                return;

            using var ms = new MemoryStream(duLieuAnh);
            using var anhGoc = Image.FromStream(ms);

            anhMonAn = new Bitmap(anhGoc);
            picDoAn.Image = anhMonAn;
        }

        private void btn_Them_Click(object? sender, EventArgs e)
        {
            ThemMon?.Invoke(this, EventArgs.Empty);
        }
    }
}