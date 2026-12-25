using DoAn_LapTrinhWindowForm.DAL;
using DoAn_LapTrinhWindowForm.DAL.models;

namespace DoAn_LapTrinhWindowForm.BLL
{
    public class PhienChoiBLL
    {
        private readonly PhienChoiDAL phienChoiDAL = new PhienChoiDAL();

        public List<PhienChoi> LayPhienChuaKetThuc(DateTime hienTai)
        {
            return phienChoiDAL.LayPhienChuaKetThuc(hienTai);
        }

        public string XacDinhTrangThai(
            int maMay,
            List<PhienChoi> danhSachPhien,
            DateTime hienTai)
        {
            bool dangChoi = danhSachPhien.Any(p =>
                p.ThietBiId == maMay &&
                p.ThoiGianBatDau <= hienTai &&
                p.ThoiGianKetThuc > hienTai);

            if (dangChoi)
                return "Đang chơi";

            bool daDat = danhSachPhien.Any(p =>
                p.ThietBiId == maMay &&
                p.ThoiGianBatDau > hienTai &&
                p.ThoiGianKetThuc > p.ThoiGianBatDau);

            if (daDat)
                return "Đã đặt";

            return "Máy trống";
        }
        public PhienChoi? LayPhienTheoMay(int maMay, DateTime hienTai)
        {
            return phienChoiDAL.LayPhienTheoMay(maMay, hienTai);
        }

        public (
            bool DaDat,
            TimeSpan DaChoi,
            TimeSpan ConLai,
            TimeSpan ChoBatDau,
            double Tien
        ) TinhThongTinPhien(PhienChoi phien, DateTime hienTai)
        {
            bool daDat = phien.ThoiGianBatDau > hienTai;

            TimeSpan daChoi = daDat
                ? TimeSpan.Zero
                : hienTai - phien.ThoiGianBatDau;

            TimeSpan conLai = phien.ThoiGianKetThuc > hienTai
                ? phien.ThoiGianKetThuc - hienTai
                : TimeSpan.Zero;

            TimeSpan choBatDau = daDat
                ? phien.ThoiGianBatDau - hienTai
                : TimeSpan.Zero;

            double tien = daDat
                ? phien.SoGioChoi * phien.ThietBi.Gia
                : daChoi.TotalHours * phien.ThietBi.Gia;

            return (daDat, daChoi, conLai, choBatDau, tien);
        }
        public bool NgatPhien(int maMay)
        {
            DateTime hienTai = DateTime.Now;

            var phien = phienChoiDAL.LayPhienTheoMay(maMay, hienTai);

            if (phien == null || phien.ThoiGianBatDau > hienTai)
                return false;

            double soGioChoi =
                (hienTai - phien.ThoiGianBatDau).TotalHours;

            return phienChoiDAL.NgatPhien(phien.Id, hienTai, soGioChoi);
        }
        public bool GiaHanTheoGio(int maMay, double soGio)
        {
            if (!double.IsFinite(soGio) || soGio <= 0)
                return false;

            DateTime hienTai = DateTime.Now;

            var phien = phienChoiDAL.LayPhienTheoMay(maMay, hienTai);

            if (phien == null || phien.ThoiGianBatDau > hienTai)
                return false;

            return phienChoiDAL.GiaHanPhien(phien.Id, hienTai, soGio);
        }
        public bool NapTienTheoMay(int maMay, double soTien)
        {
            if (!double.IsFinite(soTien) || soTien <= 0)
                return false;

            DateTime hienTai = DateTime.Now;

            var phien = phienChoiDAL.LayPhienTheoMay(maMay, hienTai);

            if (phien == null || phien.ThoiGianBatDau > hienTai)
                return false;

            return phienChoiDAL.NapTienPhien(phien.Id, hienTai, soTien);
        }
    }
}