using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TSI.Practico.Web.Migrations
{
    /// <inheritdoc />
    public partial class ActualizarRelacionPaisConfederacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Paises_ConfederacionId",
                table: "Paises",
                column: "ConfederacionId");

            migrationBuilder.AddForeignKey(
                name: "FK_Paises_Confederaciones_ConfederacionId",
                table: "Paises",
                column: "ConfederacionId",
                principalTable: "Confederaciones",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Paises_Confederaciones_ConfederacionId",
                table: "Paises");

            migrationBuilder.DropIndex(
                name: "IX_Paises_ConfederacionId",
                table: "Paises");
        }
    }
}
