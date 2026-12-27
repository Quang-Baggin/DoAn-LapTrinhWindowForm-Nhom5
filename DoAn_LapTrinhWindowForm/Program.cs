using DoAn_LapTrinhWindowForm.DAL;
using Microsoft.EntityFrameworkCore;

namespace DoAn_LapTrinhWindowForm
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Khoi tao database va them du lieu mau
            try
            {
                using var db = new QLTiemNetDbContext();
                db.Database.Migrate();
                DataSeeder.Seed(db);
                DataSeeder.CapNhatMonAn(db);
                new DoAn_LapTrinhWindowForm.BLL.TaiKhoanBLL().ChuyenMatKhauSangHash();   // <-- tự động chuyển mật khẩu sang hash
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể khởi tạo cơ sở dữ liệu QLTiemNet.\n" +
                    ex.GetBaseException().Message,
                    "Lỗi khởi động",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Mo giao dien chinh
            Application.Run(new log());   // TẠM TẮT đăng nhập

            //Application.Run(new frm_TrangChu(new DoAn_LapTrinhWindowForm.DAL.models.TaiKhoan
            //{
            //    TenTaiKhoan = "tam",
            //    PhanQuyen = "Admin"
            //}));
        }
    }
}
