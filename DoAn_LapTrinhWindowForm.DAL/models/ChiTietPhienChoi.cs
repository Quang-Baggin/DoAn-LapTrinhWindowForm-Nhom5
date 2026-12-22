using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_LapTrinhWindowForm.DAL.models
{
    public class ChiTietPhienChoi
    {
        public int Id { get; set; }
        public int SoLuong { get; set; }
        public int PhienChoiId { get; set; }
        public PhienChoi PhienChoi { get; set; }
        public DateTime ThoiGianDat { get; set; }
        public DichVu DichVu { get; set; }
    }
}
