using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAn_LapTrinhWindowForm.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ThemTTNhanVien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "LuongCoBan",
                table: "NhanViens",
                type: "decimal(18,0)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LuongCoBan",
                table: "NhanViens");
        }
    }
}
