using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAn_LapTrinhWindowForm.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ThemLoaiMonDichVu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LoaiMon",
                table: "DichVus",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoaiMon",
                table: "DichVus");
        }
    }
}
