using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursmanager.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AsignacionesAlumnos_AspNetUsers_AlumnoId",
                table: "AsignacionesAlumnos");

            migrationBuilder.AlterColumn<int>(
                name: "AlumnoId",
                table: "AsignacionesAlumnos",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateTable(
                name: "Alumnos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ape1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ape2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alumnos", x => x.Id);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_AsignacionesAlumnos_Alumnos_AlumnoId",
                table: "AsignacionesAlumnos",
                column: "AlumnoId",
                principalTable: "Alumnos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AsignacionesAlumnos_Alumnos_AlumnoId",
                table: "AsignacionesAlumnos");

            migrationBuilder.DropTable(
                name: "Alumnos");

            migrationBuilder.AlterColumn<string>(
                name: "AlumnoId",
                table: "AsignacionesAlumnos",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_AsignacionesAlumnos_AspNetUsers_AlumnoId",
                table: "AsignacionesAlumnos",
                column: "AlumnoId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
