using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using DoAn_LapTrinhWindowForm.DAL.models;
using System.Linq;
namespace DoAn_LapTrinhWindowForm.DAL
{
    public class BaoCaoThongKeDAL
    {
        public List<PhienChoi> LayPhienDaKetThuc(
            DateTime tuNgay, DateTime denNgay)
        {
            using var db = new QLTiemNetDbContext();

            return db.PhienChois
                .AsNoTracking()
                .Include(p => p.ThietBi)
                .Where(p =>
                    p.ThoiGianKetThuc >= tuNgay &&
                    p.ThoiGianKetThuc < denNgay &&
                    p.ThoiGianKetThuc <= DateTime.Now)
                .ToList();
        }

        public List<ChiTietPhienChoi> LayChiTietDaDat(
            DateTime tuNgay, DateTime denNgay)
        {
            using var db = new QLTiemNetDbContext();

            return db.ChiTietPhienChois
                .AsNoTracking()
                .Include(c => c.DichVu)
                .Where(c =>
                    c.ThoiGianDat >= tuNgay &&
                    c.ThoiGianDat < denNgay)
                .ToList();
        }
    }
}
