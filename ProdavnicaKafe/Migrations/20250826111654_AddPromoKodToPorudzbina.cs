using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProdavnicaKafe.Migrations
{
    /// <inheritdoc />
    public partial class AddPromoKodToPorudzbina : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Cena",
                table: "StavkaPorudzbine",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Cena",
                table: "Proizvod",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)");

            migrationBuilder.AddColumn<int>(
                name: "PromoKodID",
                table: "Porudzbina",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Porudzbina_PromoKodID",
                table: "Porudzbina",
                column: "PromoKodID");

            migrationBuilder.AddForeignKey(
                name: "FK_Porudzbina_PromoKod_PromoKodID",
                table: "Porudzbina",
                column: "PromoKodID",
                principalTable: "PromoKod",
                principalColumn: "PromoKodID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Porudzbina_PromoKod_PromoKodID",
                table: "Porudzbina");

            migrationBuilder.DropIndex(
                name: "IX_Porudzbina_PromoKodID",
                table: "Porudzbina");

            migrationBuilder.DropColumn(
                name: "PromoKodID",
                table: "Porudzbina");

            migrationBuilder.AlterColumn<decimal>(
                name: "Cena",
                table: "StavkaPorudzbine",
                type: "decimal(10,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Cena",
                table: "Proizvod",
                type: "decimal(10,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");
        }
    }
}
