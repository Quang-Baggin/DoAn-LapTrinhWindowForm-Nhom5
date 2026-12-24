using ClosedXML.Excel;
using DoAn_LapTrinhWindowForm.models;

namespace DoAn_LapTrinhWindowForm
{
    public static class ExcelNhanVien
    {
        /// <summary>
        /// Xuất danh sách nhân viên ra file Excel dạng bảng lương.
        /// </summary>
        public static void XuatBangLuong(List<NhanVien> ds, string duongDan)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Bảng lương");

            // Tiêu đề
            ws.Cell(1, 1).Value = "BẢNG LƯƠNG NHÂN VIÊN";
            ws.Range(1, 1, 1, 10).Merge();
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 16;
            ws.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            ws.Cell(2, 1).Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy}";

            // Dòng tiêu đề cột
            string[] tieuDe = { "STT", "Mã NV", "Tên nhân viên", "Số điện thoại", "Chức vụ",
                                "Lương cơ bản", "Ngày công", "Phụ cấp", "Thưởng", "Tổng lương" };
            for (int i = 0; i < tieuDe.Length; i++)
                ws.Cell(4, i + 1).Value = tieuDe[i];

            var dongTieuDe = ws.Range(4, 1, 4, 10);
            dongTieuDe.Style.Font.Bold = true;
            dongTieuDe.Style.Fill.BackgroundColor = XLColor.LightSteelBlue;
            dongTieuDe.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Dữ liệu từng nhân viên
            int dong = 5;
            foreach (var nv in ds)
            {
                ws.Cell(dong, 1).Value = dong - 4;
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
                dong++;
            }

            // Dòng tổng cộng
            ws.Cell(dong, 9).Value = "Tổng cộng:";
            ws.Cell(dong, 9).Style.Font.Bold = true;
            ws.Cell(dong, 10).FormulaA1 = $"=SUM(J5:J{dong - 1})";
            ws.Cell(dong, 10).Style.Font.Bold = true;

            // Định dạng
            ws.Range(5, 6, dong, 10).Style.NumberFormat.Format = "#,##0";
            ws.Range(4, 1, dong, 10).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(4, 1, dong, 10).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            ws.Columns().AdjustToContents();

            wb.SaveAs(duongDan);
        }
    }
}