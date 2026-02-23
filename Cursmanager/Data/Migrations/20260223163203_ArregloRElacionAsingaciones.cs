using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursmanager.Data.Migrations
{
    /// <inheritdoc />
    public partial class ArregloRElacionAsingaciones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AsignacionesAlumnos_Alumnos_AlumnoId",
                table: "AsignacionesAlumnos");

            migrationBuilder.DropForeignKey(
                name: "FK_AsignacionesAlumnos_Alumnos_AlumnoId1",
                table: "AsignacionesAlumnos");

            migrationBuilder.DropIndex(
                name: "IX_AsignacionesAlumnos_AlumnoId1",
                table: "AsignacionesAlumnos");

            migrationBuilder.DropColumn(
                name: "AlumnoId1",
                table: "AsignacionesAlumnos");

            migrationBuilder.AddForeignKey(
                name: "FK_AsignacionesAlumnos_Alumnos_AlumnoId",
                table: "AsignacionesAlumnos",
                column: "AlumnoId",
                principalTable: "Alumnos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AsignacionesAlumnos_Alumnos_AlumnoId",
                table: "AsignacionesAlumnos");

            migrationBuilder.AddColumn<int>(
                name: "AlumnoId1",
                table: "AsignacionesAlumnos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionesAlumnos_AlumnoId1",
                table: "AsignacionesAlumnos",
                column: "AlumnoId1");

            migrationBuilder.AddForeignKey(
                name: "FK_AsignacionesAlumnos_Alumnos_AlumnoId",
                table: "AsignacionesAlumnos",
                column: "AlumnoId",
                principalTable: "Alumnos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AsignacionesAlumnos_Alumnos_AlumnoId1",
                table: "AsignacionesAlumnos",
                column: "AlumnoId1",
                principalTable: "Alumnos",
                principalColumn: "Id");
        }
    }
}
