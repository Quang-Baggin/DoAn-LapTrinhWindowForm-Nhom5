using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_LapTrinhWindowForm.DAL.models
{
    public class PhienChoi
    {
        public int Id { get; set; }
        public List<HoaDon> HoaDon { get; set; }
        public string LicSu { get; set; }
        public double SoGioChoi { get; set; }
        public DateTime ThoiGianBatDau { get; set; }
        public DateTime ThoiGianKetThuc { get; set; }
        public int TaiKhoanId { get; set; }
        public TaiKhoan TaiKhoan { get; set; }
        public List<ChiTietPhienChoi> ChiTietPhienChoi { get; set; }
        public int ThietBiId { get; set; }
        public ThietBi ThietBi { get; set; }
    }
}
