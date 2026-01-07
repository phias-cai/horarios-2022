using Microsoft.EntityFrameworkCore.Migrations;

namespace Persistencia.Migrations
{
    public partial class cuatro : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Resultado",
                table: "Datos",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResultadoId",
                table: "Clases",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clases_ResultadoId",
                table: "Clases",
                column: "ResultadoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clases_Resultados_ResultadoId",
                table: "Clases",
                column: "ResultadoId",
                principalTable: "Resultados",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clases_Resultados_ResultadoId",
                table: "Clases");

            migrationBuilder.DropIndex(
                name: "IX_Clases_ResultadoId",
                table: "Clases");

            migrationBuilder.DropColumn(
                name: "Resultado",
                table: "Datos");

            migrationBuilder.DropColumn(
                name: "ResultadoId",
                table: "Clases");
        }
    }
}
