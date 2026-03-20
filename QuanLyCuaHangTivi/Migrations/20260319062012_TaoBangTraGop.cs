using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyCuaHangTivi.Migrations
{
    /// <inheritdoc />
    public partial class TaoBangTraGop : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TraGop",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KhachHangID = table.Column<int>(type: "int", nullable: false),
                    HoaDonID = table.Column<int>(type: "int", nullable: false),
                    TongTien = table.Column<int>(type: "int", nullable: false),
                    TraTruoc = table.Column<int>(type: "int", nullable: false),
                    ConLai = table.Column<int>(type: "int", nullable: false),
                    SoThang = table.Column<int>(type: "int", nullable: false),
                    LaiSuat = table.Column<double>(type: "float", nullable: false),
                    NgayLap = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TraGop", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TraGop_HoaDon_HoaDonID",
                        column: x => x.HoaDonID,
                        principalTable: "HoaDon",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_TraGop_KhachHang_KhachHangID",
                        column: x => x.KhachHangID,
                        principalTable: "KhachHang",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TraGop_HoaDonID",
                table: "TraGop",
                column: "HoaDonID");

            migrationBuilder.CreateIndex(
                name: "IX_TraGop_KhachHangID",
                table: "TraGop",
                column: "KhachHangID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TraGop");
        }
    }
}
