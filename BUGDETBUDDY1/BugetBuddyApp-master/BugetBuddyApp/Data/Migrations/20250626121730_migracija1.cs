using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BugetBuddyApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class migracija1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "izvjestaj",
                columns: table => new
                {
                    izvjestajId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    vremenskiOpseg = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_izvjestaj", x => x.izvjestajId);
                });

            migrationBuilder.CreateTable(
                name: "kalkulatorStednje",
                columns: table => new
                {
                    kalkulatorStenjeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cilj = table.Column<double>(type: "float", nullable: false),
                    Mjeseci = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kalkulatorStednje", x => x.kalkulatorStenjeId);
                });

            migrationBuilder.CreateTable(
                name: "postavke",
                columns: table => new
                {
                    postavkeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    valuta = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_postavke", x => x.postavkeId);
                });

            migrationBuilder.CreateTable(
                name: "savjet",
                columns: table => new
                {
                    savjetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Savjet = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_savjet", x => x.savjetId);
                });

            migrationBuilder.CreateTable(
                name: "prihod",
                columns: table => new
                {
                    prihodId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Iznos = table.Column<double>(type: "float", nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DatumPrihoda = table.Column<DateTime>(type: "datetime2", nullable: false),
                    izvjestajId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prihod", x => x.prihodId);
                    table.ForeignKey(
                        name: "FK_prihod_izvjestaj_izvjestajId",
                        column: x => x.izvjestajId,
                        principalTable: "izvjestaj",
                        principalColumn: "izvjestajId");
                });

            migrationBuilder.CreateTable(
                name: "trosak",
                columns: table => new
                {
                    trosakId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Iznos = table.Column<double>(type: "float", nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DatumTroska = table.Column<DateTime>(type: "datetime2", nullable: false),
                    kategorijaId = table.Column<int>(type: "int", nullable: false),
                    izvjestajId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_trosak", x => x.trosakId);
                    table.ForeignKey(
                        name: "FK_trosak_izvjestaj_izvjestajId",
                        column: x => x.izvjestajId,
                        principalTable: "izvjestaj",
                        principalColumn: "izvjestajId");
                    table.ForeignKey(
                        name: "FK_trosak_kategorija_kategorijaId",
                        column: x => x.kategorijaId,
                        principalTable: "kategorija",
                        principalColumn: "kategorijaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "korisnik",
                columns: table => new
                {
                    korisnikId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    korisnickoIme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    lozinka = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    postavkeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_korisnik", x => x.korisnikId);
                    table.ForeignKey(
                        name: "FK_korisnik_postavke_postavkeId",
                        column: x => x.postavkeId,
                        principalTable: "postavke",
                        principalColumn: "postavkeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_korisnik_postavkeId",
                table: "korisnik",
                column: "postavkeId");

            migrationBuilder.CreateIndex(
                name: "IX_prihod_izvjestajId",
                table: "prihod",
                column: "izvjestajId");

            migrationBuilder.CreateIndex(
                name: "IX_trosak_izvjestajId",
                table: "trosak",
                column: "izvjestajId");

            migrationBuilder.CreateIndex(
                name: "IX_trosak_kategorijaId",
                table: "trosak",
                column: "kategorijaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "kalkulatorStednje");

            migrationBuilder.DropTable(
                name: "korisnik");

            migrationBuilder.DropTable(
                name: "prihod");

            migrationBuilder.DropTable(
                name: "savjet");

            migrationBuilder.DropTable(
                name: "trosak");

            migrationBuilder.DropTable(
                name: "postavke");

            migrationBuilder.DropTable(
                name: "izvjestaj");
        }
    }
}
