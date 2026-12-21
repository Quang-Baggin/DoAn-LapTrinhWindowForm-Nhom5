using DoAn_LapTrinhWindowForm.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_LapTrinhWindowForm.DAL.models
{
    public class HoaDon
    {
        public int Id { get; set; }
        public int NhanVienId { get; set; }
        public double TongTien { get; set; }
        public NhanVien NhanVien { get; set; }

    }
}
