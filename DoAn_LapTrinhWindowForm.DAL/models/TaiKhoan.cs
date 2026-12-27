using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_LapTrinhWindowForm.DAL.models
{
    public class TaiKhoan
    {
        public int Id { get; set; }
        public string TenTaiKhoan { get; set; }
        public string MatKhau { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public string PhanQuyen { get; set; }
        public double SoDu { get; set; }
        public bool TrangThai { get; set; }
        public List<PhienXuLy> PhienXuLy { get; set; }
        public List<PhienChoi> PhienChoi { get; set; }
    }
}
