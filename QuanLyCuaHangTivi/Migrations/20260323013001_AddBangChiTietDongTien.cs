using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyCuaHangTivi.Migrations
{
    /// <inheritdoc />
    public partial class AddBangChiTietDongTien : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChiTietDongTien",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TraGopID = table.Column<int>(type: "int", nullable: false),
                    NgayDong = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SoTienDong = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTietDongTien", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ChiTietDongTien_TraGop_TraGopID",
                        column: x => x.TraGopID,
                        principalTable: "TraGop",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChiTietDongTien_TraGopID",
                table: "ChiTietDongTien",
                column: "TraGopID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChiTietDongTien");
        }
    }
}
