using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApp.Migrations
{
    /// <inheritdoc />
    public partial class AddPasswordSecurityForNhanVien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "BatBuocDoiMatKhau",
                table: "NhanViens",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "KhoaDenLuc",
                table: "NhanViens",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MatKhau",
                table: "NhanViens",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SoLanDangNhapSai",
                table: "NhanViens",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BatBuocDoiMatKhau",
                table: "NhanViens");

            migrationBuilder.DropColumn(
                name: "KhoaDenLuc",
                table: "NhanViens");

            migrationBuilder.DropColumn(
                name: "MatKhau",
                table: "NhanViens");

            migrationBuilder.DropColumn(
                name: "SoLanDangNhapSai",
                table: "NhanViens");
        }
    }
}
