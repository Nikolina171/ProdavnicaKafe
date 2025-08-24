using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProdavnicaKafe.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
           
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Izvestaj");

            migrationBuilder.DropTable(
                name: "KorisceniPromoKod");

            migrationBuilder.DropTable(
                name: "Recenzija");

            migrationBuilder.DropTable(
                name: "StavkaPorudzbine");

            migrationBuilder.DropTable(
                name: "PromoKod");

            migrationBuilder.DropTable(
                name: "Porudzbina");

            migrationBuilder.DropTable(
                name: "Proizvod");

            migrationBuilder.DropTable(
                name: "Brend");

            migrationBuilder.DropTable(
                name: "Kategorija");
        }
    }
}
