using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAn_LapTrinhWindowForm.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AllowNullThietBiConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Cột chuỗi: chưa có thì thêm, có rồi thì cho phép null
            string[] cotChuoi = { "MaThietBi", "LoaiThietBi", "ViTri", "CPU", "RAM", "GPU", "Mainboard", "OCung" };
            foreach (var cot in cotChuoi)
            {
                migrationBuilder.Sql($@"
            IF COL_LENGTH('ThietBis', '{cot}') IS NULL
                ALTER TABLE ThietBis ADD [{cot}] nvarchar(max) NULL;
            ELSE
                ALTER TABLE ThietBis ALTER COLUMN [{cot}] nvarchar(max) NULL;");
            }

            // Cột ngày
            string[] cotNgay = { "NgayNhap", "HanBaoHanh", "NgayBaoTriGanNhat", "NgayBaoTriTiepTheo" };
            foreach (var cot in cotNgay)
            {
                migrationBuilder.Sql($@"
            IF COL_LENGTH('ThietBis', '{cot}') IS NULL
                ALTER TABLE ThietBis ADD [{cot}] datetime2 NULL;");
            }

            // TenThietBi và TrangThai trong model giờ cho phép null
            migrationBuilder.Sql("ALTER TABLE ThietBis ALTER COLUMN TenThietBi nvarchar(max) NULL;");
            migrationBuilder.Sql("ALTER TABLE ThietBis ALTER COLUMN TrangThai nvarchar(max) NULL;");
            // Cột mã hóa mật khẩu của bảng TaiKhoans
            migrationBuilder.Sql(@"
        IF COL_LENGTH('TaiKhoans', 'PasswordHash') IS NULL
            ALTER TABLE TaiKhoans ADD PasswordHash nvarchar(max) NOT NULL DEFAULT '';");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
