using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyCuaHangTivi.Migrations
{
    /// <inheritdoc />
    public partial class Update_HoaDonChiTiet : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DonGia",
                table: "HoaDon_ChiTiet");

            migrationBuilder.DropColumn(
                name: "TongTien",
                table: "HoaDon");

            migrationBuilder.RenameColumn(
                name: "SoLuong",
                table: "HoaDon_ChiTiet",
                newName: "DonGiaBan");

            migrationBuilder.AddColumn<short>(
                name: "SoLuongBan",
                table: "HoaDon_ChiTiet",
                type: "smallint",
                nullable: false,
                defaultValue: (short)0);

            migrationBuilder.AddColumn<string>(
                name: "GhiChuHoaDon",
                table: "HoaDon",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SoLuongBan",
                table: "HoaDon_ChiTiet");

            migrationBuilder.DropColumn(
                name: "GhiChuHoaDon",
                table: "HoaDon");

            migrationBuilder.RenameColumn(
                name: "DonGiaBan",
                table: "HoaDon_ChiTiet",
                newName: "SoLuong");

            migrationBuilder.AddColumn<int>(
                name: "DonGia",
                table: "HoaDon_ChiTiet",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TongTien",
                table: "HoaDon",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
