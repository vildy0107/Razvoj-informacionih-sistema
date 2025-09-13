using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BugetBuddyApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class KalkulatorStednje : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_prihod_izvjestaj_izvjestajId",
                table: "prihod");

            migrationBuilder.DropForeignKey(
                name: "FK_Trosak_izvjestaj_izvjestajId",
                table: "Trosak");

            migrationBuilder.DropIndex(
                name: "IX_Trosak_izvjestajId",
                table: "Trosak");

            migrationBuilder.DropIndex(
                name: "IX_prihod_izvjestajId",
                table: "prihod");

            migrationBuilder.DropPrimaryKey(
                name: "PK_kalkulatorStednje",
                table: "kalkulatorStednje");

            migrationBuilder.DropPrimaryKey(
                name: "PK_izvjestaj",
                table: "izvjestaj");

            migrationBuilder.DropColumn(
                name: "izvjestajId",
                table: "Trosak");

            migrationBuilder.DropColumn(
                name: "izvjestajId",
                table: "prihod");

            migrationBuilder.DropColumn(
                name: "vremenskiOpseg",
                table: "izvjestaj");

            migrationBuilder.RenameTable(
                name: "kalkulatorStednje",
                newName: "KalkulatorStednje");

            migrationBuilder.RenameTable(
                name: "izvjestaj",
                newName: "Izvjestaj");

            migrationBuilder.RenameColumn(
                name: "Mjeseci",
                table: "KalkulatorStednje",
                newName: "BrojMjeseci");

            migrationBuilder.RenameColumn(
                name: "Cilj",
                table: "KalkulatorStednje",
                newName: "TrenutniSaldo");

            migrationBuilder.RenameColumn(
                name: "kalkulatorStenjeId",
                table: "KalkulatorStednje",
                newName: "KalkulatorStednjeId");

            migrationBuilder.RenameColumn(
                name: "izvjestajId",
                table: "Izvjestaj",
                newName: "IzvjestajId");

            migrationBuilder.AddColumn<double>(
                name: "CiljaniIznos",
                table: "KalkulatorStednje",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "IznosPoMjesecu",
                table: "KalkulatorStednje",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "Godina",
                table: "Izvjestaj",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Mjesec",
                table: "Izvjestaj",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "UkupniPrihod",
                table: "Izvjestaj",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "UkupniTrosak",
                table: "Izvjestaj",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_KalkulatorStednje",
                table: "KalkulatorStednje",
                column: "KalkulatorStednjeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Izvjestaj",
                table: "Izvjestaj",
                column: "IzvjestajId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_KalkulatorStednje",
                table: "KalkulatorStednje");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Izvjestaj",
                table: "Izvjestaj");

            migrationBuilder.DropColumn(
                name: "CiljaniIznos",
                table: "KalkulatorStednje");

            migrationBuilder.DropColumn(
                name: "IznosPoMjesecu",
                table: "KalkulatorStednje");

            migrationBuilder.DropColumn(
                name: "Godina",
                table: "Izvjestaj");

            migrationBuilder.DropColumn(
                name: "Mjesec",
                table: "Izvjestaj");

            migrationBuilder.DropColumn(
                name: "UkupniPrihod",
                table: "Izvjestaj");

            migrationBuilder.DropColumn(
                name: "UkupniTrosak",
                table: "Izvjestaj");

            migrationBuilder.RenameTable(
                name: "KalkulatorStednje",
                newName: "kalkulatorStednje");

            migrationBuilder.RenameTable(
                name: "Izvjestaj",
                newName: "izvjestaj");

            migrationBuilder.RenameColumn(
                name: "TrenutniSaldo",
                table: "kalkulatorStednje",
                newName: "Cilj");

            migrationBuilder.RenameColumn(
                name: "BrojMjeseci",
                table: "kalkulatorStednje",
                newName: "Mjeseci");

            migrationBuilder.RenameColumn(
                name: "KalkulatorStednjeId",
                table: "kalkulatorStednje",
                newName: "kalkulatorStenjeId");

            migrationBuilder.RenameColumn(
                name: "IzvjestajId",
                table: "izvjestaj",
                newName: "izvjestajId");

            migrationBuilder.AddColumn<int>(
                name: "izvjestajId",
                table: "Trosak",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "izvjestajId",
                table: "prihod",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "vremenskiOpseg",
                table: "izvjestaj",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_kalkulatorStednje",
                table: "kalkulatorStednje",
                column: "kalkulatorStenjeId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_izvjestaj",
                table: "izvjestaj",
                column: "izvjestajId");

            migrationBuilder.CreateIndex(
                name: "IX_Trosak_izvjestajId",
                table: "Trosak",
                column: "izvjestajId");

            migrationBuilder.CreateIndex(
                name: "IX_prihod_izvjestajId",
                table: "prihod",
                column: "izvjestajId");

            migrationBuilder.AddForeignKey(
                name: "FK_prihod_izvjestaj_izvjestajId",
                table: "prihod",
                column: "izvjestajId",
                principalTable: "izvjestaj",
                principalColumn: "izvjestajId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trosak_izvjestaj_izvjestajId",
                table: "Trosak",
                column: "izvjestajId",
                principalTable: "izvjestaj",
                principalColumn: "izvjestajId");
        }
    }
}
