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
            using (var db = new QLTiemNetDbContext())
            {
                // Cap nhat database theo cac migration hien co
                db.Database.Migrate();

                // Them du lieu mau neu database chua co du lieu
                DataSeeder.Seed(db);
                DataSeeder.CapNhatMonAn(db);
            }

            // Mo giao dien chinh
            Application.Run(new frm_TrangChu());
        }
    }
}