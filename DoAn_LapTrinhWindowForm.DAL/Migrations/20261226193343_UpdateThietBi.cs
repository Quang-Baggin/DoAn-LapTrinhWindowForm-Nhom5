using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoAn_LapTrinhWindowForm.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateThietBi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CPU",
                table: "ThietBis",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GPU",
                table: "ThietBis",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "HanBaoHanh",
                table: "ThietBis",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LoaiThietBi",
                table: "ThietBis",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MaThietBi",
                table: "ThietBis",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Mainboard",
                table: "ThietBis",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayBaoTriGanNhat",
                table: "ThietBis",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayBaoTriTiepTheo",
                table: "ThietBis",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayNhap",
                table: "ThietBis",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "OCung",
                table: "ThietBis",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RAM",
                table: "ThietBis",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ViTri",
                table: "ThietBis",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CPU",
                table: "ThietBis");

            migrationBuilder.DropColumn(
                name: "GPU",
                table: "ThietBis");

            migrationBuilder.DropColumn(
                name: "HanBaoHanh",
                table: "ThietBis");

            migrationBuilder.DropColumn(
                name: "LoaiThietBi",
                table: "ThietBis");

            migrationBuilder.DropColumn(
                name: "MaThietBi",
                table: "ThietBis");

            migrationBuilder.DropColumn(
                name: "Mainboard",
                table: "ThietBis");

            migrationBuilder.DropColumn(
                name: "NgayBaoTriGanNhat",
                table: "ThietBis");

            migrationBuilder.DropColumn(
                name: "NgayBaoTriTiepTheo",
                table: "ThietBis");

            migrationBuilder.DropColumn(
                name: "NgayNhap",
                table: "ThietBis");

            migrationBuilder.DropColumn(
                name: "OCung",
                table: "ThietBis");

            migrationBuilder.DropColumn(
                name: "RAM",
                table: "ThietBis");

            migrationBuilder.DropColumn(
                name: "ViTri",
                table: "ThietBis");
        }
    }
}
