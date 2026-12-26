using DoAn_LapTrinhWindowForm.DAL;
using DoAn_LapTrinhWindowForm.DAL.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoAn_LapTrinhWindowForm.BLL
{
    public class DichVuBLL
    {
        private readonly TemplateDAL<DichVu> dichVuDAL =
            new TemplateDAL<DichVu>(() => new QLTiemNetDbContext());

        public List<DichVu> LayDanhSachMonAn(string? loaiMon = null)
        {
            return dichVuDAL.GetList()
                .Where(dv =>
                    (dv.TrangThai == "Hoat dong" ||
                     dv.TrangThai == "Hoạt động") &&
                    (loaiMon == null || dv.LoaiMon == loaiMon))
                .OrderBy(dv => dv.Id)
                .ToList();
        }
    }
}
