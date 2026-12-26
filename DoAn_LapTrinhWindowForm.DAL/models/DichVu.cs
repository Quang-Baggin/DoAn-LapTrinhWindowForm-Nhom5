using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_LapTrinhWindowForm.DAL.models
{
    public class DichVu
    {
        public int Id { get; set; }
        public string? LoaiMon { get; set; }
        public string TenDichVu { get; set; }
        public double Gia { get; set; }
        public byte[]? HinhAnh { get; set; }
        public List<ChiTietPhienChoi> ChiTietPhienChoi { get; set; }
        public string TrangThai { get; set; }
    }
}
