using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_LapTrinhWindowForm.DAL.models
{
    public class ThietBi
    {
        public int Id { get; set; }

        // Thông tin cơ bản
        public string? MaThietBi { get; set; }
        public string? TenThietBi { get; set; }
        public string? LoaiThietBi { get; set; }
        public string? ViTri { get; set; }

        // Thông tin cấu hình
        public string? CPU { get; set; }
        public string? RAM { get; set; }
        public string? GPU { get; set; }
        public string? Mainboard { get; set; }
        public string? OCung { get; set; }

        // Thông tin nhập và bảo hành
        public double Gia { get; set; }
        public DateTime? NgayNhap { get; set; }
        public DateTime? HanBaoHanh { get; set; }

        // Trạng thái
        public string? TrangThai { get; set; }

        // Lịch bảo trì
        public DateTime? NgayBaoTriGanNhat { get; set; }
        public DateTime? NgayBaoTriTiepTheo { get; set; }

        public List<PhienChoi> PhienChoi { get; set; }
    }
}
