using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursmanager.Data.Migrations
{
    /// <inheritdoc />
    public partial class CambioClase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clases_AspNetUsers_MaestroId",
                table: "Clases");

            migrationBuilder.DropForeignKey(
                name: "FK_Clases_Aulas_AulaId",
                table: "Clases");

            migrationBuilder.DropIndex(
                name: "IX_Clases_MaestroId",
                table: "Clases");

            migrationBuilder.DropColumn(
                name: "MaestroId",
                table: "Clases");

            migrationBuilder.AlterColumn<int>(
                name: "AulaId",
                table: "Clases",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "TutorId",
                table: "Clases",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clases_TutorId",
                table: "Clases",
                column: "TutorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clases_AspNetUsers_TutorId",
                table: "Clases",
                column: "TutorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Clases_Aulas_AulaId",
                table: "Clases",
                column: "AulaId",
                principalTable: "Aulas",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clases_AspNetUsers_TutorId",
                table: "Clases");

            migrationBuilder.DropForeignKey(
                name: "FK_Clases_Aulas_AulaId",
                table: "Clases");

            migrationBuilder.DropIndex(
                name: "IX_Clases_TutorId",
                table: "Clases");

            migrationBuilder.DropColumn(
                name: "TutorId",
                table: "Clases");

            migrationBuilder.AlterColumn<int>(
                name: "AulaId",
                table: "Clases",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MaestroId",
                table: "Clases",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Clases_MaestroId",
                table: "Clases",
                column: "MaestroId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clases_AspNetUsers_MaestroId",
                table: "Clases",
                column: "MaestroId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Clases_Aulas_AulaId",
                table: "Clases",
                column: "AulaId",
                principalTable: "Aulas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
