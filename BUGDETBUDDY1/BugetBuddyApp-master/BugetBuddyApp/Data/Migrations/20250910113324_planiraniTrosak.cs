using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BugetBuddyApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class planiraniTrosak : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PlaniraniTrosak",
                columns: table => new
                {
                    PlaniraniTrosakId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Iznos = table.Column<double>(type: "float", nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DatumTroska = table.Column<DateTime>(type: "datetime2", nullable: false),
                    kategorijaId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlaniraniTrosak", x => x.PlaniraniTrosakId);
                    table.ForeignKey(
                        name: "FK_PlaniraniTrosak_kategorija_kategorijaId",
                        column: x => x.kategorijaId,
                        principalTable: "kategorija",
                        principalColumn: "kategorijaId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlaniraniTrosak_kategorijaId",
                table: "PlaniraniTrosak",
                column: "kategorijaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlaniraniTrosak");
        }
    }
}
