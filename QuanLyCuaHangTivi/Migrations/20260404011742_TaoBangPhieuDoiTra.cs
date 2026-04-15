using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyCuaHangTivi.Migrations
{
    /// <inheritdoc />
    public partial class TaoBangPhieuDoiTra : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PhieuDoiTra",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HoaDonID = table.Column<int>(type: "int", nullable: false),
                    SanPhamCuID = table.Column<int>(type: "int", nullable: false),
                    SanPhamMoiID = table.Column<int>(type: "int", nullable: true),
                    SoLuong = table.Column<int>(type: "int", nullable: false),
                    LoaiPhieu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TienChenhLech = table.Column<double>(type: "float", nullable: false),
                    NgayTao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NhanVienID = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true) // Sửa thành nullable: true cho an toàn
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuDoiTra", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PhieuDoiTra_HoaDon_HoaDonID",
                        column: x => x.HoaDonID,
                        principalTable: "HoaDon",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction); // Đã sửa thành NoAction
                    table.ForeignKey(
                        name: "FK_PhieuDoiTra_NhanVien_NhanVienID",
                        column: x => x.NhanVienID,
                        principalTable: "NhanVien",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction); // Đã sửa thành NoAction
                    table.ForeignKey(
                        name: "FK_PhieuDoiTra_SanPham_SanPhamCuID",
                        column: x => x.SanPhamCuID,
                        principalTable: "SanPham",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.NoAction); // Đã sửa thành NoAction
                    table.ForeignKey(
                        name: "FK_PhieuDoiTra_SanPham_SanPhamMoiID",
                        column: x => x.SanPhamMoiID,
                        principalTable: "SanPham",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDoiTra_HoaDonID",
                table: "PhieuDoiTra",
                column: "HoaDonID");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDoiTra_NhanVienID",
                table: "PhieuDoiTra",
                column: "NhanVienID");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDoiTra_SanPhamCuID",
                table: "PhieuDoiTra",
                column: "SanPhamCuID");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuDoiTra_SanPhamMoiID",
                table: "PhieuDoiTra",
                column: "SanPhamMoiID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PhieuDoiTra");
        }
    }
}