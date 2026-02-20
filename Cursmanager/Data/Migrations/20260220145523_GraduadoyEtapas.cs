using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursmanager.Data.Migrations
{
    /// <inheritdoc />
    public partial class GraduadoyEtapas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EtapaId",
                table: "Clases",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaComunion",
                table: "Alumnos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaConfirmacion",
                table: "Alumnos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Etapa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Color = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etapa", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clases_EtapaId",
                table: "Clases",
                column: "EtapaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clases_Etapa_EtapaId",
                table: "Clases",
                column: "EtapaId",
                principalTable: "Etapa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clases_Etapa_EtapaId",
                table: "Clases");

            migrationBuilder.DropTable(
                name: "Etapa");

            migrationBuilder.DropIndex(
                name: "IX_Clases_EtapaId",
                table: "Clases");

            migrationBuilder.DropColumn(
                name: "EtapaId",
                table: "Clases");

            migrationBuilder.DropColumn(
                name: "FechaComunion",
                table: "Alumnos");

            migrationBuilder.DropColumn(
                name: "FechaConfirmacion",
                table: "Alumnos");
        }
    }
}
