using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_LapTrinhWindowForm.DAL.models
{
    public class ThietBi
    {
        public int Id { get; set; }
        public string TenThietBi { get; set; }
        public double Gia { get; set; }
        public string TrangThai { get; set; }
       
        public List<PhienChoi> PhienChoi { get; set; }
    }
}
