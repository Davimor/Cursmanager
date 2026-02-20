using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursmanager.Data.Migrations
{
    /// <inheritdoc />
    public partial class GraduadoyEtapas2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clases_Etapa_EtapaId",
                table: "Clases");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Etapa",
                table: "Etapa");

            migrationBuilder.RenameTable(
                name: "Etapa",
                newName: "Etapas");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Etapas",
                table: "Etapas",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clases_Etapas_EtapaId",
                table: "Clases",
                column: "EtapaId",
                principalTable: "Etapas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clases_Etapas_EtapaId",
                table: "Clases");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Etapas",
                table: "Etapas");

            migrationBuilder.RenameTable(
                name: "Etapas",
                newName: "Etapa");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Etapa",
                table: "Etapa",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clases_Etapa_EtapaId",
                table: "Clases",
                column: "EtapaId",
                principalTable: "Etapa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
