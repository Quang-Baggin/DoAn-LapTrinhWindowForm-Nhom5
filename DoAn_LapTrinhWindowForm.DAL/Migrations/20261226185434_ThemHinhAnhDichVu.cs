using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAn_LapTrinhWindowForm.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ThemHinhAnhDichVu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "HinhAnh",
                table: "DichVus",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HinhAnh",
                table: "DichVus");
        }
    }
}
