using DoAn_LapTrinhWindowForm.DAL;
using DoAn_LapTrinhWindowForm.DAL.models;
using DoAn_LapTrinhWindowForm.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DoAn_LapTrinhWindowForm.BLL
{
    public class NhanVienBLL : TemplateBLL<NhanVien>
    {
        public NhanVienBLL() : base(new TemplateDAL<NhanVien>(() => new QLTiemNetDbContext()))
        {
        }

        protected override void Validate(NhanVien nhanVien)
        {
            base.Validate(nhanVien);

            if (string.IsNullOrWhiteSpace(nhanVien.TenNhanVien))
                throw new Exception("Họ tên nhân viên không được trống!");

            if (nhanVien.TenNhanVien.Length > 100)
                throw new Exception("Họ tên nhân viên quá dài (tối đa 100 ký tự)!");

            if (string.IsNullOrWhiteSpace(nhanVien.SDT))
                throw new Exception("Số điện thoại không được trống!");

            if (nhanVien.SDT.Length != 10 || !nhanVien.SDT.All(char.IsDigit) || nhanVien.SDT[0] != '0')
                throw new Exception("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0!");

            if (string.IsNullOrWhiteSpace(nhanVien.ChucVu))
                throw new Exception("Chức vụ không được trống!");

            if (string.IsNullOrWhiteSpace(nhanVien.DiaChi))
                throw new Exception("Địa chỉ không được trống!");

            if ((nhanVien.LuongCoBan ?? 0) <= 0)
                throw new Exception("Lương cơ bản phải là số lớn hơn 0!");
        }
    }
}