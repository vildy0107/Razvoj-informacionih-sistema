using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BugetBuddyApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class PrvaMigracija : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "kategorija",
                columns: table => new
                {
                    kategorijaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_kategorija", x => x.kategorijaId);
                });

            migrationBuilder.CreateTable(
                name: "budzet",
                columns: table => new
                {
                    budzetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    kategorijaId = table.Column<int>(type: "int", nullable: false),
                    Limit = table.Column<double>(type: "float", nullable: false),
                    Potroseno = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_budzet", x => x.budzetId);
                    table.ForeignKey(
                        name: "FK_budzet_kategorija_kategorijaId",
                        column: x => x.kategorijaId,
                        principalTable: "kategorija",
                        principalColumn: "kategorijaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_budzet_kategorijaId",
                table: "budzet",
                column: "kategorijaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "budzet");

            migrationBuilder.DropTable(
                name: "kategorija");
        }
    }
}
