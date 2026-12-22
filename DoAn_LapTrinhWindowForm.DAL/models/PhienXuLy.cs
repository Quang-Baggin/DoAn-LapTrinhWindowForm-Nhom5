using DoAn_LapTrinhWindowForm.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_LapTrinhWindowForm.DAL.models
{
    public class PhienXuLy
    {
        public int Id { get; set; }
        public int TaiKhoanId { get; set; }
        public int NhanVienId { get; set; }
        public double SoTienNap { get; set; }
        public TaiKhoan TaiKhoan { get; set; }
        public NhanVien NhanVien { get; set; }
    }
}
