using DoAn_LapTrinhWindowForm.DAL.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DoAn_LapTrinhWindowForm.DAL
{
    public class PhienChoiDAL
    {
        // Lấy các phiên chưa kết thúc
        public List<PhienChoi> LayPhienChuaKetThuc(DateTime hienTai)
        {
            using var db = new QLTiemNetDbContext();

            return db.PhienChois
                .AsNoTracking()
                .Include(p => p.TaiKhoan)
                .Include(p => p.ThietBi)
                .Where(p => p.ThoiGianKetThuc > hienTai)
                .ToList();
        }
        public PhienChoi? LayPhienTheoMay(int maMay, DateTime hienTai)
        {
            using var db = new QLTiemNetDbContext();

            return db.PhienChois
                .AsNoTracking()
                .Include(p => p.TaiKhoan)
                .Include(p => p.ThietBi)
                .Where(p =>
                    p.ThietBiId == maMay &&
                    p.ThoiGianKetThuc > hienTai)
                .OrderBy(p => p.ThoiGianBatDau > hienTai ? 1 : 0)
                .ThenBy(p => p.ThoiGianBatDau)
                .FirstOrDefault();
        }
        public bool NgatPhien(int phienId, DateTime hienTai, double soGioChoi)
        {
            using var db = new QLTiemNetDbContext();

            var phien = db.PhienChois.FirstOrDefault(p =>
                p.Id == phienId &&
                p.ThoiGianBatDau <= hienTai &&
                p.ThoiGianKetThuc > hienTai);

            if (phien == null)
                return false;

            phien.ThoiGianKetThuc = hienTai;
            phien.SoGioChoi = soGioChoi;

            db.SaveChanges();

            return true;
        }
        public bool GiaHanPhien(int phienId, DateTime hienTai, double soGio)
        {
            using var db = new QLTiemNetDbContext();

            var phien = db.PhienChois.FirstOrDefault(p =>
                p.Id == phienId &&
                p.ThoiGianBatDau <= hienTai &&
                p.ThoiGianKetThuc > hienTai);

            if (phien == null)
                return false;

            phien.ThoiGianKetThuc = phien.ThoiGianKetThuc.AddHours(soGio);
            phien.SoGioChoi += soGio;

            db.SaveChanges();

            return true;
        }
        public bool NapTienPhien(int phienId, DateTime hienTai, double soTien)
        {
            using var db = new QLTiemNetDbContext();

            var phien = db.PhienChois
                .Include(p => p.TaiKhoan)
                .FirstOrDefault(p =>
                    p.Id == phienId &&
                    p.ThoiGianBatDau <= hienTai &&
                    p.ThoiGianKetThuc > hienTai);

            if (phien == null || phien.TaiKhoan == null)
                return false;

            phien.TaiKhoan.SoDu += soTien;

            db.SaveChanges();

            return true;
        }
    }
}