using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BugetBuddyApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class velikoSlovo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_trosak_izvjestaj_izvjestajId",
                table: "trosak");

            migrationBuilder.DropForeignKey(
                name: "FK_trosak_kategorija_kategorijaId",
                table: "trosak");

            migrationBuilder.DropPrimaryKey(
                name: "PK_trosak",
                table: "trosak");

            migrationBuilder.RenameTable(
                name: "trosak",
                newName: "Trosak");

            migrationBuilder.RenameColumn(
                name: "trosakId",
                table: "Trosak",
                newName: "TrosakId");

            migrationBuilder.RenameIndex(
                name: "IX_trosak_kategorijaId",
                table: "Trosak",
                newName: "IX_Trosak_kategorijaId");

            migrationBuilder.RenameIndex(
                name: "IX_trosak_izvjestajId",
                table: "Trosak",
                newName: "IX_Trosak_izvjestajId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trosak",
                table: "Trosak",
                column: "TrosakId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trosak_izvjestaj_izvjestajId",
                table: "Trosak",
                column: "izvjestajId",
                principalTable: "izvjestaj",
                principalColumn: "izvjestajId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trosak_kategorija_kategorijaId",
                table: "Trosak",
                column: "kategorijaId",
                principalTable: "kategorija",
                principalColumn: "kategorijaId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trosak_izvjestaj_izvjestajId",
                table: "Trosak");

            migrationBuilder.DropForeignKey(
                name: "FK_Trosak_kategorija_kategorijaId",
                table: "Trosak");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trosak",
                table: "Trosak");

            migrationBuilder.RenameTable(
                name: "Trosak",
                newName: "trosak");

            migrationBuilder.RenameColumn(
                name: "TrosakId",
                table: "trosak",
                newName: "trosakId");

            migrationBuilder.RenameIndex(
                name: "IX_Trosak_kategorijaId",
                table: "trosak",
                newName: "IX_trosak_kategorijaId");

            migrationBuilder.RenameIndex(
                name: "IX_Trosak_izvjestajId",
                table: "trosak",
                newName: "IX_trosak_izvjestajId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_trosak",
                table: "trosak",
                column: "trosakId");

            migrationBuilder.AddForeignKey(
                name: "FK_trosak_izvjestaj_izvjestajId",
                table: "trosak",
                column: "izvjestajId",
                principalTable: "izvjestaj",
                principalColumn: "izvjestajId");

            migrationBuilder.AddForeignKey(
                name: "FK_trosak_kategorija_kategorijaId",
                table: "trosak",
                column: "kategorijaId",
                principalTable: "kategorija",
                principalColumn: "kategorijaId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
