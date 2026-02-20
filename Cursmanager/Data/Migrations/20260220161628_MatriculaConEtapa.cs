using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursmanager.Data.Migrations
{
    /// <inheritdoc />
    public partial class MatriculaConEtapa : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EtapaId",
                table: "Matriculas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Matriculas_EtapaId",
                table: "Matriculas",
                column: "EtapaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Matriculas_Etapas_EtapaId",
                table: "Matriculas",
                column: "EtapaId",
                principalTable: "Etapas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Matriculas_Etapas_EtapaId",
                table: "Matriculas");

            migrationBuilder.DropIndex(
                name: "IX_Matriculas_EtapaId",
                table: "Matriculas");

            migrationBuilder.DropColumn(
                name: "EtapaId",
                table: "Matriculas");
        }
    }
}
