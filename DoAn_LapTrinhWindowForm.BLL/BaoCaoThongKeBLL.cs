using System;
using System.Collections.Generic;
using System.Text;
using DoAn_LapTrinhWindowForm.DAL;
using System.Linq;

namespace DoAn_LapTrinhWindowForm.BLL
{
    public class MonBanChay
    {
        public string TenMon { get; set; } = "";
        public int SoLuong { get; set; }
        public double DoanhThu { get; set; }
    }

    public class KetQuaBaoCao
    {
        public double DoanhThuMay { get; set; }
        public double DoanhThuDoAn { get; set; }
        public double TongDoanhThu => DoanhThuMay + DoanhThuDoAn;
        public int TongPhien { get; set; }

        public List<MonBanChay> Top10Mon { get; set; } = new();
        public List<DoanhThuTheoNgay> DoanhThuTheoNgay { get; set; } = new();
        public bool BieuDoTheoThang { get; set; }

        public List<DoanhThuTheoKy> DuLieuBieuDo { get; set; } = new();
    }
    public class DoanhThuTheoNgay
    {
        public DateTime Ngay { get; set; }

        public double DoanhThuMay { get; set; }

        public double DoanhThuDoAn { get; set; }

        public double TongDoanhThu =>
            DoanhThuMay + DoanhThuDoAn;
    }
    public class DoanhThuTheoKy
    {
        public DateTime Ngay { get; set; }
        public double DoanhThuMay { get; set; }
        public double DoanhThuDoAn { get; set; }
    }

    public class BaoCaoThongKeBLL
    {
        private readonly BaoCaoThongKeDAL baoCaoDAL = new();

        public KetQuaBaoCao LayBaoCao(
            DateTime tuNgay, DateTime denNgay)
        {
            if (denNgay.Date < tuNgay.Date)
                throw new ArgumentException(
                    "Đến ngày phải từ ngày trở đi.");

            DateTime batDau = tuNgay.Date;
            DateTime ketThuc = denNgay.Date.AddDays(1);

            var cacPhien = baoCaoDAL.LayPhienDaKetThuc(
                batDau, ketThuc);

            var cacChiTiet = baoCaoDAL.LayChiTietDaDat(
                batDau, ketThuc);

            double doanhThuMay = cacPhien
                .Where(p => p.ThietBi != null)
                .Sum(p => p.SoGioChoi * p.ThietBi.Gia);

            double doanhThuDoAn = cacChiTiet
                .Where(c => c.DichVu != null)
                .Sum(c => c.SoLuong * c.DichVu.Gia);

            var top10Mon = cacChiTiet
                .Where(c => c.DichVu != null)
                .GroupBy(c => new
                {
                    c.DichVu.Id,
                    c.DichVu.TenDichVu
                })
                .Select(g => new MonBanChay
                {
                    TenMon = g.Key.TenDichVu,
                    SoLuong = g.Sum(c => c.SoLuong),
                    DoanhThu = g.Sum(c => c.SoLuong * c.DichVu.Gia)
                })
                .OrderByDescending(m => m.SoLuong)
                .ThenBy(m => m.TenMon)
                .Take(10)
                .ToList();
            var doanhThuMayTheoNgay = cacPhien
                .Where(p => p.ThietBi != null)
                .GroupBy(p => p.ThoiGianKetThuc.Date)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(p => p.SoGioChoi * p.ThietBi.Gia)
                );

            var doanhThuDoAnTheoNgay = cacChiTiet
                .Where(c => c.DichVu != null)
                .GroupBy(c => c.ThoiGianDat.Date)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(c => c.SoLuong * c.DichVu.Gia)
                );

            var doanhThuTheoNgay = new List<DoanhThuTheoNgay>();

            int soNgay = (ketThuc - batDau).Days;

            for (int i = 0; i < soNgay; i++)
            {
                DateTime ngay = batDau.AddDays(i);

                doanhThuTheoNgay.Add(new DoanhThuTheoNgay
                {
                    Ngay = ngay,

                    DoanhThuMay =
                        doanhThuMayTheoNgay.GetValueOrDefault(ngay),

                    DoanhThuDoAn =
                        doanhThuDoAnTheoNgay.GetValueOrDefault(ngay)
                });
            }
            bool bieuDoTheoThang = soNgay > 31;

            var duLieuBieuDo = doanhThuTheoNgay
                .GroupBy(x => bieuDoTheoThang
                    ? new DateTime(x.Ngay.Year, x.Ngay.Month, 1)
                    : x.Ngay.Date)
                .OrderBy(g => g.Key)
                .Select(g => new DoanhThuTheoKy
                {
                    Ngay = g.Key,
                    DoanhThuMay = g.Sum(x => x.DoanhThuMay),
                    DoanhThuDoAn = g.Sum(x => x.DoanhThuDoAn)
                })
                .ToList();

            return new KetQuaBaoCao
            {
                DoanhThuMay = doanhThuMay,
                DoanhThuDoAn = doanhThuDoAn,
                TongPhien = cacPhien.Count,
                Top10Mon = top10Mon,
                DoanhThuTheoNgay = doanhThuTheoNgay,

                BieuDoTheoThang = bieuDoTheoThang,
                DuLieuBieuDo = duLieuBieuDo
            };
        }
    }
}
