using Microsoft.EntityFrameworkCore;
using DoAn_LapTrinhWindowForm.DAL.models;

namespace DoAn_LapTrinhWindowForm.DAL
{
    public class ThietBiDAL
    {
        public List<ThietBi> LayDanhSachThietBi()
        {
            using var db = new QLTiemNetDbContext();

            return db.ThietBis
                .AsNoTracking()
                .ToList();
        }
    }
}