using DoAn_LapTrinhWindowForm.DAL;
using DoAn_LapTrinhWindowForm.DAL.models;

namespace DoAn_LapTrinhWindowForm.BLL
{
    public class ThietBiBLL
    {
        private readonly ThietBiDAL thietBiDAL = new ThietBiDAL();

        public List<ThietBi> LayDanhSachThietBi()
        {
            return thietBiDAL.LayDanhSachThietBi();
        }
    }
}