using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BugetBuddyApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class trosak1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_budzet_kategorija_kategorijaId",
                table: "budzet");

            migrationBuilder.AddColumn<int>(
                name: "KorisnikUloga",
                table: "korisnik",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "kategorijaId",
                table: "budzet",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_budzet_kategorija_kategorijaId",
                table: "budzet",
                column: "kategorijaId",
                principalTable: "kategorija",
                principalColumn: "kategorijaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_budzet_kategorija_kategorijaId",
                table: "budzet");

            migrationBuilder.DropColumn(
                name: "KorisnikUloga",
                table: "korisnik");

            migrationBuilder.AlterColumn<int>(
                name: "kategorijaId",
                table: "budzet",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_budzet_kategorija_kategorijaId",
                table: "budzet",
                column: "kategorijaId",
                principalTable: "kategorija",
                principalColumn: "kategorijaId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
