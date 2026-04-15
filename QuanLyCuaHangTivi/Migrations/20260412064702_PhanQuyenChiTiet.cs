using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyCuaHangTivi.Migrations
{
    /// <inheritdoc />
    public partial class PhanQuyenChiTiet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "QuyenBaoHanh",
                table: "NhanVien",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "QuyenDoiTra",
                table: "NhanVien",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "QuyenHoaDon",
                table: "NhanVien",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "QuyenKho",
                table: "NhanVien",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "QuyenTraGop",
                table: "NhanVien",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "QuyenBaoHanh",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "QuyenDoiTra",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "QuyenHoaDon",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "QuyenKho",
                table: "NhanVien");

            migrationBuilder.DropColumn(
                name: "QuyenTraGop",
                table: "NhanVien");
        }
    }
}
