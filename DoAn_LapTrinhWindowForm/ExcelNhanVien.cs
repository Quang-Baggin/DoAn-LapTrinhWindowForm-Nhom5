using ClosedXML.Excel;
using DoAn_LapTrinhWindowForm.models;

namespace DoAn_LapTrinhWindowForm
{
    public static class ExcelNhanVien
    {
        private const int SoCot = 10;
        private const int DongTieuDeCot = 4;

        // =====================================================================
        //  XUẤT: bảng lương (có tô xen kẽ, AutoFilter, Freeze Panes, công thức)
        // =====================================================================
        public static void XuatBangLuong(List<NhanVien> ds, string duongDan)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Bảng lương");

            // ----- Tiêu đề -----
            ws.Cell(1, 1).Value = "BẢNG LƯƠNG NHÂN VIÊN";
            ws.Range(1, 1, 1, SoCot).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 16;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(2, 1).Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy}";
            ws.Cell(3, 1).Value = "Ghi chú: các ô màu vàng (Ngày công, Phụ cấp, Thưởng) cần nhập tay, cột Tổng lương tự tính.";
            ws.Cell(3, 1).Style.Font.Italic = true;

            // ----- Dòng tiêu đề cột -----
            string[] tieuDe = { "STT", "Mã NV", "Tên nhân viên", "Số điện thoại", "Chức vụ",
                                "Lương cơ bản", "Ngày công", "Phụ cấp", "Thưởng", "Tổng lương" };
            for (int i = 0; i < tieuDe.Length; i++)
                ws.Cell(DongTieuDeCot, i + 1).Value = tieuDe[i];

            var dongTieuDe = ws.Range(DongTieuDeCot, 1, DongTieuDeCot, SoCot);
            dongTieuDe.Style.Font.Bold = true;
            dongTieuDe.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;
            dongTieuDe.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // ----- Dữ liệu từng nhân viên -----
            int dongDau = DongTieuDeCot + 1;
            int dong = dongDau;
            foreach (var nv in ds)
            {
                ws.Cell(dong, 1).Value = dong - DongTieuDeCot;
                ws.Cell(dong, 2).Value = nv.Id;
                ws.Cell(dong, 3).Value = nv.TenNhanVien;
                ws.Cell(dong, 4).Value = nv.SDT;                 // giữ dạng chữ để không mất số 0 đầu
                ws.Cell(dong, 5).Value = nv.ChucVu;
                ws.Cell(dong, 6).Value = nv.LuongCoBan ?? 0;     // bỏ "?? 0" nếu LuongCoBan là decimal (không có dấu ?)
                ws.Cell(dong, 7).Value = 0;                      // ngày công: người dùng nhập trong Excel
                ws.Cell(dong, 8).Value = 0;                      // phụ cấp
                ws.Cell(dong, 9).Value = 0;                      // thưởng

                // Công thức: lương cơ bản / 26 ngày × ngày công + phụ cấp + thưởng
                ws.Cell(dong, 10).FormulaA1 = $"=F{dong}/26*G{dong}+H{dong}+I{dong}";

                // Tô màu xen kẽ: dòng chẵn tô xanh nhạt
                if ((dong - dongDau) % 2 == 1)
                    ws.Range(dong, 1, dong, SoCot).Style.Fill.BackgroundColor = XLColor.FromHtml("#EAF1FB");

                dong++;
            }
            int dongCuoi = dong - 1;

            // Ô cần nhập tay tô vàng (tô sau cùng để đè lên màu xen kẽ)
            if (dongCuoi >= dongDau)
                ws.Range(dongDau, 7, dongCuoi, 9).Style.Fill.BackgroundColor = XLColor.LightYellow;

            // ----- Khối thống kê bằng công thức: SUM, AVERAGE, MAX, MIN -----
            dong++;   // chừa 1 dòng trống
            int dongThongKeDau = dong;
            string[] nhan = { "Tổng cộng", "Trung bình", "Cao nhất", "Thấp nhất" };
            string[] ham = { "SUM", "AVERAGE", "MAX", "MIN" };
            for (int i = 0; i < nhan.Length; i++)
            {
                ws.Cell(dong, 5).Value = nhan[i] + ":";
                ws.Cell(dong, 6).FormulaA1 = $"={ham[i]}(F{dongDau}:F{dongCuoi})";    // cột Lương cơ bản
                ws.Cell(dong, 10).FormulaA1 = $"={ham[i]}(J{dongDau}:J{dongCuoi})";   // cột Tổng lương
                dong++;
            }
            int dongThongKeCuoi = dong - 1;

            var khoiThongKe = ws.Range(dongThongKeDau, 5, dongThongKeCuoi, SoCot);
            khoiThongKe.Style.Font.Bold = true;
            khoiThongKe.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFF2CC");
            ws.Range(dongThongKeDau, 5, dongThongKeCuoi, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

            // ----- Định dạng -----
            ws.Range(dongDau, 6, dongThongKeCuoi, SoCot).Style.NumberFormat.Format = "#,##0";
            ws.Range(DongTieuDeCot, 1, dongCuoi, SoCot).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(DongTieuDeCot, 1, dongCuoi, SoCot).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // ----- Tính năng nâng cao -----
            ws.Range(DongTieuDeCot, 1, dongCuoi, SoCot).SetAutoFilter();   // nút lọc ở dòng tiêu đề
            ws.SheetView.FreezeRows(DongTieuDeCot);                        // cố định các dòng từ đầu đến dòng tiêu đề khi cuộn

            ws.Columns().AdjustToContents();
            ws.Column(1).Width = 8;   // thu hẹp cột STT (AdjustToContents ở trên bị các dòng tiêu đề dài kéo rộng ra)

            wb.SaveAs(duongDan);
        }

        // =====================================================================
        //  NHẬP: đọc file .xlsx (cột: Tên | SĐT | Chức vụ | Địa chỉ | Lương cơ bản)
        // =====================================================================
        // Trả về danh sách (số dòng trong file, nhân viên) và danh sách các dòng bị bỏ qua kèm lý do.
        public static List<(int Dong, NhanVien Nv)> DocDanhSach(string duongDan, out List<string> loi)
        {
            var ketQua = new List<(int Dong, NhanVien Nv)>();
            loi = new List<string>();

            using var wb = new XLWorkbook(duongDan);
            var ws = wb.Worksheet(1);

            foreach (var dong in ws.RowsUsed().Skip(1))   // Skip(1): bỏ dòng tiêu đề
            {
                int soDong = dong.RowNumber();

                string ten = dong.Cell(1).GetString().Trim();
                string sdt = dong.Cell(2).GetString().Trim();
                string chucVu = dong.Cell(3).GetString().Trim();
                string diaChi = dong.Cell(4).GetString().Trim();
                string chuoiLuong = dong.Cell(5).GetString().Trim();

                // Bỏ qua dòng trống hoàn toàn
                if (ten == "" && sdt == "" && chucVu == "" && diaChi == "" && chuoiLuong == "")
                    continue;

                // Excel hay làm mất số 0 đầu của số điện thoại (0912... thành 912...)
                if (sdt.Length == 9 && sdt.All(char.IsDigit))
                    sdt = "0" + sdt;

                decimal luong = 0;
                if (chuoiLuong != "" && !dong.Cell(5).TryGetValue<decimal>(out luong))
                {
                    loi.Add($"Dòng {soDong}: lương cơ bản \"{chuoiLuong}\" không phải là số.");
                    continue;
                }

                ketQua.Add((soDong, new NhanVien
                {
                    TenNhanVien = ten,
                    SDT = sdt,
                    ChucVu = chucVu,
                    DiaChi = diaChi,
                    LuongCoBan = luong
                }));
            }

            return ketQua;
        }

        // =====================================================================
        //  FILE MẪU để người dùng điền rồi nhập vào
        // =====================================================================
        public static void TaoFileMau(string duongDan)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Nhân viên");

            string[] tieuDe = { "Tên nhân viên", "Số điện thoại", "Chức vụ", "Địa chỉ", "Lương cơ bản" };
            for (int i = 0; i < tieuDe.Length; i++)
                ws.Cell(1, i + 1).Value = tieuDe[i];

            var dongTieuDe = ws.Range(1, 1, 1, tieuDe.Length);
            dongTieuDe.Style.Font.Bold = true;
            dongTieuDe.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;

            ws.Column(2).Style.NumberFormat.Format = "@";   // cột SĐT là dạng chữ để giữ số 0 đầu

            ws.Cell(2, 1).Value = "Nguyễn Văn A";
            ws.Cell(2, 2).Value = "0912345678";
            ws.Cell(2, 3).Value = "Thu ngân";
            ws.Cell(2, 4).Value = "12 Lê Lợi, TP.HCM";
            ws.Cell(2, 5).Value = 8000000;

            ws.Cell(3, 1).Value = "Trần Thị B";
            ws.Cell(3, 2).Value = "0987654321";
            ws.Cell(3, 3).Value = "Phục vụ";
            ws.Cell(3, 4).Value = "45 Hai Bà Trưng, TP.HCM";
            ws.Cell(3, 5).Value = 7000000;

            ws.Column(5).Style.NumberFormat.Format = "#,##0";
            ws.Columns().AdjustToContents();

            wb.SaveAs(duongDan);
        }
    }
}
