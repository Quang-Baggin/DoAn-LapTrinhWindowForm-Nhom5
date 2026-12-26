using System;
using System.Collections.Generic;
using System.Linq;
using DoAn_LapTrinhWindowForm.DAL;
using DoAn_LapTrinhWindowForm.DAL.models;
using DoAn_LapTrinhWindowForm.models;
using Microsoft.EntityFrameworkCore;

namespace DoAn_LapTrinhWindowForm.DAL
{
    public static class DataSeeder
    {
        // Cập nhật dữ liệu phiên chơi mẫu để hiển thị trạng thái thời gian thực.
        private static void CapNhatPhienDemo(QLTiemNetDbContext context)
        {
            DateTime hienTai = DateTime.Now;
            var danhSachMay = context.ThietBis.ToList();

            // Tạo đủ máy trước khi cập nhật phiên.
            for (int i = 1; i <= 40; i++)
            {
                string tenMay = $"May tinh Gaming {i:00}";
                if (!danhSachMay.Any(tb => tb.TenThietBi == tenMay))
                {
                    var may = new ThietBi
                    {
                        TenThietBi = tenMay,
                        Gia = 10000 + (i % 4) * 5000,
                        TrangThai = "Hoat dong"
                    };
                    context.ThietBis.Add(may);
                    danhSachMay.Add(may);
                }
            }

            for (int i = 1; i <= 8; i++)
            {
                string tenMayVip = $"VIP{i:00}";
                if (!danhSachMay.Any(tb => tb.TenThietBi == tenMayVip))
                {
                    var may = new ThietBi
                    {
                        TenThietBi = tenMayVip,
                        Gia = 30000,
                        TrangThai = "Hoat dong"
                    };
                    context.ThietBis.Add(may);
                    danhSachMay.Add(may);
                }
            }
            context.SaveChanges();
            var danhSachTaiKhoan = context.TaiKhoans.ToList();
            var cacPhienDemo = context.PhienChois
                .Where(p => p.LicSu.StartsWith("DEMO_REALTIME_PC"))
                .ToList();

            int[] mayDangChoi = { 1, 2, 3, 4, 15, 16, 20, 21, 22, 30, 33, 34, 35, 38 };
            int[] mayDaDat = { 9, 13, 14, 18, 23, 27, 28, 31 };

            // Cập nhật dữ liệu phiên chơi mẫu cho các máy tính demo.
            for (int i = 1; i <= 40; i++)
            {
                string maDemo = $"DEMO_REALTIME_PC{i:00}";

                var phien = cacPhienDemo.FirstOrDefault(p => p.LicSu == maDemo);

                bool dangChoi = mayDangChoi.Contains(i);
                bool daDat = mayDaDat.Contains(i);

                // Máy trống: không tạo phiên mới.
                // Nếu từng có phiên demo, chuyển phiên đó về quá khứ.
                if (!dangChoi && !daDat)
                {
                    if (phien != null)
                    {
                        phien.ThoiGianBatDau = hienTai.AddHours(-4);
                        phien.ThoiGianKetThuc = hienTai.AddHours(-3);
                        phien.SoGioChoi = 1;
                    }

                    continue;
                }

                // Chỉ tạo phiên sau khi đã biết máy cần có phiên,
                // tránh thêm phiên thiếu dữ liệu cho máy trống.
                if (phien == null)
                {
                    phien = new PhienChoi();
                    context.PhienChois.Add(phien);
                }

                DateTime batDau;
                DateTime ketThuc;

                if (dangChoi)
                {
                    // Bắt đầu 2 tiếng trước, kết thúc sau 2 tiếng.
                    batDau = hienTai.AddHours(-2);
                    ketThuc = hienTai.AddHours(2);
                }
                else
                {
                    // Đặt trước 1 tiếng, thời lượng đặt là 2 tiếng.
                    batDau = hienTai.AddHours(1);
                    ketThuc = batDau.AddHours(2);
                }

                // Số máy trên nút có thể khác ID trong database.
                string tenThietBi = $"May tinh Gaming {i:00}";
                int soTaiKhoan = i switch
                {
                    21 => 5, 22 => 6, 30 => 10, 33 => 11,
                    34 => 12, 35 => 17, 38 => 19,
                    23 => 1, 27 => 2, 28 => 3, 31 => 4,
                    _ => i
                };
                string tenTaiKhoan = $"khach{soTaiKhoan:00}";
                var thietBi = danhSachMay.First(tb => tb.TenThietBi == tenThietBi);
                var taiKhoan = danhSachTaiKhoan.First(tk => tk.TenTaiKhoan == tenTaiKhoan);

                phien.LicSu = maDemo;
                phien.ThoiGianBatDau = batDau;
                phien.ThoiGianKetThuc = ketThuc;
                phien.SoGioChoi = (ketThuc - batDau).TotalHours;
                phien.TaiKhoanId = taiKhoan.Id;
                phien.ThietBiId = thietBi.Id;
            }

            // Tạo thêm 4 máy VIP nếu chưa tồn tại.
            for (int i = 1; i <= 4; i++)
            {
                string tenMayVip = $"VIP{i:00}";

                bool daTonTai = context.ThietBis
                    .Any(tb => tb.TenThietBi == tenMayVip);

                if (!daTonTai)
                {
                    context.ThietBis.Add(new ThietBi
                    {
                        TenThietBi = tenMayVip,
                        Gia = 30000,
                        TrangThai = "Hoat dong"
                    });
                }
            }
            context.SaveChanges();
            CapNhatPhienVip(context);
        }

        private static void CapNhatPhienVip(QLTiemNetDbContext context)
        {
            DateTime hienTai = DateTime.Now;

            var cacPhienVip = new[]
            {
                new
                {
                    TenMay = "VIP01",
                    MaDemo = "DEMO_REALTIME_VIP01",
                    SoTaiKhoan = 7,
                    BatDau = hienTai.AddHours(-2),
                    SoGio = 3.0
                },
                new
                {
                    TenMay = "VIP02",
                    MaDemo = "DEMO_REALTIME_VIP02",
                    SoTaiKhoan = 8,
                    BatDau = hienTai.AddHours(-1),
                    SoGio = 3.0
                },
                new
                {
                    TenMay = "VIP04",
                    MaDemo = "DEMO_REALTIME_VIP04",
                    SoTaiKhoan = 9,
                    BatDau = hienTai.AddHours(1),
                    SoGio = 2.0
                },
                new
                {
                    TenMay = "VIP06",
                    MaDemo = "DEMO_REALTIME_VIP06",
                    SoTaiKhoan = 18,
                    BatDau = hienTai.AddHours(-2),
                    SoGio = 3.0
                },
                new
                {
                    TenMay = "VIP08",
                    MaDemo = "DEMO_REALTIME_VIP08",
                    SoTaiKhoan = 9,
                    BatDau = hienTai.AddHours(-2),
                    SoGio = 3.0
                }

            };

            foreach (var demo in cacPhienVip)
            {
                var thietBi = context.ThietBis
                    .FirstOrDefault(tb => tb.TenThietBi == demo.TenMay);

                if (thietBi == null)
                    continue;

                var phien = context.PhienChois
                    .FirstOrDefault(p => p.LicSu == demo.MaDemo);

                if (phien == null)
                {
                    phien = new PhienChoi();
                    context.PhienChois.Add(phien);
                }

                phien.LicSu = demo.MaDemo;
                string tenTaiKhoan = $"khach{demo.SoTaiKhoan:00}";
                phien.TaiKhoanId = context.TaiKhoans
                    .First(tk => tk.TenTaiKhoan == tenTaiKhoan).Id;
                phien.ThietBiId = thietBi.Id;
                phien.ThoiGianBatDau = demo.BatDau;
                phien.ThoiGianKetThuc = demo.BatDau.AddHours(demo.SoGio);
                phien.SoGioChoi = demo.SoGio;
            }

            context.SaveChanges();
        }

        
        public static void Seed(QLTiemNetDbContext context)
        {
            // Neu da co bat ky du lieu nao trong cac bang thi khong seed lai,
            // tranh them trung du lieu khi mo ung dung nhieu lan.
            bool daCoDuLieu =
                context.NhanViens.Any() ||
                context.TaiKhoans.Any() ||
                context.ThietBis.Any() ||
                context.DichVus.Any() ||
                context.PhienXuLys.Any() ||
                context.PhienChois.Any() ||
                context.HoaDons.Any() ||
                context.ChiTietPhienChois.Any();

            if (daCoDuLieu)
            {
                CapNhatPhienDemo(context);
                return;
            }

            using var transaction = context.Database.BeginTransaction();

            // 1. NHAN VIEN - 20 ban ghi
            var tenNhanViens = new[]
            {
                "Nguyen Van An", "Tran Thi Binh", "Le Minh Cuong", "Pham Thu Dung",
                "Hoang Quoc Dat", "Vo Ngoc Ha", "Dang Thanh Huy", "Bui Thi Lan",
                "Do Minh Long", "Ngo Thao My", "Duong Quoc Nam", "Ly Thanh Nga",
                "Mai Hoang Phuc", "Trinh Hai Quan", "Phan Kim Sa", "Huynh Duc Tai",
                "Cao My Uyen", "Ta Van Vinh", "Dinh Bao Yen", "Chau Nhat Minh"
            };

            var nhanViens = new List<NhanVien>();
            for (int i = 0; i < 20; i++)
            {
                nhanViens.Add(new NhanVien
                {
                    TenNhanVien = tenNhanViens[i],
                    SDT = $"090{1000000 + i:0000000}",
                    ChucVu = i < 3 ? "Quan ly" : "Nhan vien",
                    DiaChi = $"So {i + 1}, Duong Mau, TP. Ho Chi Minh"
                });
            }

            // 2. TAI KHOAN - 20 ban ghi
            var taiKhoans = new List<TaiKhoan>();
            for (int i = 1; i <= 20; i++)
            {
                taiKhoans.Add(new TaiKhoan
                {
                    TenTaiKhoan = $"khach{i:00}",
                    MatKhau = "123456",
                    PhanQuyen = i <= 2 ? "Admin" : "KhachHang",
                    SoDu = 100000 + (i * 25000),
                    TrangThai = true
                });
            }

            // 3. THIET BI - 20 ban ghi
            var thietBis = new List<ThietBi>();
            for (int i = 1; i <= 20; i++)
            {
                thietBis.Add(new ThietBi
                {
                    TenThietBi = $"May tinh Gaming {i:00}",
                    Gia = 10000 + (i % 4) * 5000, // Gia su dung moi gio
                    TrangThai = i % 7 == 0 ? "Bao tri" : "Hoat dong"
                });
            }

            // 4. DICH VU - 20 ban ghi
            string[] tenDichVus =
            {
                "Nuoc suoi", "Coca-Cola", "Pepsi", "Tra dao", "Tra sua",
                "Mi ly", "Xuc xich", "Kho ga", "Banh mi", "Snack khoai tay",
                "Ca phe", "Nuoc tang luc", "Banh trang", "Com hop", "Nuoc cam",
                "Sua tuoi", "Mi tron", "Banh quy", "Kem", "Combo an nhe"
            };

            double[] giaDichVus =
            {
                10000, 15000, 15000, 25000, 30000,
                20000, 15000, 35000, 20000, 18000,
                22000, 20000, 25000, 35000, 25000,
                18000, 30000, 16000, 12000, 45000
            };

            var dichVus = new List<DichVu>();
            for (int i = 0; i < 20; i++)
            {
                dichVus.Add(new DichVu
                {
                    TenDichVu = tenDichVus[i],
                    Gia = giaDichVus[i],
                    TrangThai = "Hoat dong"
                });
            }

            context.NhanViens.AddRange(nhanViens);
            context.TaiKhoans.AddRange(taiKhoans);
            context.ThietBis.AddRange(thietBis);
            context.DichVus.AddRange(dichVus);

            // Luu lan 1 de SQL Server tu sinh Id cho cac bang cha.
            context.SaveChanges();

            // 5. PHIEN XU LY - 20 ban ghi
            var phienXuLys = new List<PhienXuLy>();
            for (int i = 0; i < 20; i++)
            {
                phienXuLys.Add(new PhienXuLy
                {
                    TaiKhoanId = taiKhoans[i].Id,
                    NhanVienId = nhanViens[i].Id,
                    SoTienNap = 50000 + (i % 5) * 50000
                });
            }

            // 6. PHIEN CHOI - 20 ban ghi
            var phienChois = new List<PhienChoi>();
            DateTime mocThoiGian = new DateTime(2026, 12, 1, 8, 0, 0);

            for (int i = 0; i < 20; i++)
            {
                DateTime batDau = mocThoiGian.AddHours(i * 2);
                double soGio = (i % 4) + 1;

                phienChois.Add(new PhienChoi
                {
                    LicSu = $"Lich su phien choi {i + 1}",
                    SoGioChoi = soGio,
                    ThoiGianBatDau = batDau,
                    ThoiGianKetThuc = batDau.AddHours(soGio),
                    TaiKhoanId = taiKhoans[i].Id,
                    ThietBiId = thietBis[i].Id
                });
            }

            // 7. HOA DON - 20 ban ghi
            // PhienChoi co collection HoaDon, nen gan hoa don vao phien choi
            // de EF Core tu quan ly shadow FK theo convention.
            var hoaDons = new List<HoaDon>();
            for (int i = 0; i < 20; i++)
            {
                hoaDons.Add(new HoaDon
                {
                    NhanVienId = nhanViens[i].Id,
                    TongTien = 50000 + (i + 1) * 15000
                });
            }

            for (int i = 0; i < 20; i++)
            {
                phienChois[i].HoaDon = new List<HoaDon> { hoaDons[i] };
            }

            context.PhienXuLys.AddRange(phienXuLys);
            context.PhienChois.AddRange(phienChois);
            context.HoaDons.AddRange(hoaDons);

            // Luu lan 2 de tao Id cho PhienChoi truoc khi tao chi tiet.
            context.SaveChanges();

            // 8. CHI TIET PHIEN CHOI - 20 ban ghi
            // Model hien tai khong khai bao DichVuId; gan navigation DichVu
            // de EF Core lien ket bang DichVu theo convention.
            var chiTiets = new List<ChiTietPhienChoi>();
            for (int i = 0; i < 20; i++)
            {
                chiTiets.Add(new ChiTietPhienChoi
                {
                    SoLuong = (i % 3) + 1,
                    ThoiGianDat = phienChois[i].ThoiGianBatDau.AddMinutes(15),
                    PhienChoiId = phienChois[i].Id,
                    DichVu = dichVus[i]
                });
            }

            context.ChiTietPhienChois.AddRange(chiTiets);
            context.SaveChanges();
            transaction.Commit();
            CapNhatPhienDemo(context);
        }
     
       public static void CapNhatMonAn(QLTiemNetDbContext context)
        {
            string[] doUong =
            {
                "Nuoc suoi", "Coca-Cola", "Pepsi",
                "Tra dao", "Tra sua", "Ca phe",
                "Nuoc tang luc", "Nuoc cam", "Sua tuoi"
            };

            string[] doAn =
            {
                "Mi ly", "Xuc xich", "Kho ga",
                "Banh mi", "Snack khoai tay",
                "Banh trang", "Com hop", "Mi tron",
                "Banh quy", "Kem"
            };

            var danhSach = context.DichVus.ToList();

            foreach (var mon in danhSach)
            {
                if (string.IsNullOrWhiteSpace(mon.LoaiMon))
                {
                    if (doUong.Contains(mon.TenDichVu))
                    {
                        mon.LoaiMon = "Đồ uống";
                    }
                    else if (doAn.Contains(mon.TenDichVu))
                    {
                        mon.LoaiMon = "Đồ ăn";
                    }
                    else if (mon.TenDichVu == "Combo an nhe")
                    {
                        mon.LoaiMon = "Combo";
                    }
                }

                if (mon.HinhAnh == null || mon.HinhAnh.Length == 0)
                {
                    string tenResource =
                        $"HinhDichVu/{mon.TenDichVu}.jpg";

                    using var stream = typeof(DataSeeder).Assembly
                        .GetManifestResourceStream(tenResource);

                    if (stream != null)
                    {
                        using var ms = new MemoryStream();

                        stream.CopyTo(ms);

                        mon.HinhAnh = ms.ToArray();
                    }
                }
            }

            context.SaveChanges();
        }
    }
}
