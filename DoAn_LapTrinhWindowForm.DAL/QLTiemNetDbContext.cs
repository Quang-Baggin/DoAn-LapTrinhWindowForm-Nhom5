using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using DoAn_LapTrinhWindowForm.DAL.models;
using DoAn_LapTrinhWindowForm.models;

namespace DoAn_LapTrinhWindowForm.DAL
{
    public class QLTiemNetDbContext: DbContext
    {
        public DbSet<DichVu> DichVus { get; set; }
        public DbSet<PhienChoi> PhienChois { get; set; }
        public DbSet<ChiTietPhienChoi> ChiTietPhienChois { get; set; }
        public DbSet<ThietBi> ThietBis { get; set; }
        public DbSet<NhanVien> NhanViens { get; set; }
        public DbSet<HoaDon> HoaDons { get; set; }
        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<PhienXuLy> PhienXuLys { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Sửa lại Server cho đúng máy của bạn trước khi chạy thử
            optionsBuilder.UseSqlServer(
            "Server=LAPTOP-8RMS3EOI;" +
            "Database=QLTiemNet;" +
            "Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }
    }
}
