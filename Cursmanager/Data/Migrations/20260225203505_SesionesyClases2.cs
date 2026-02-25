using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cursmanager.Data.Migrations
{
    /// <inheritdoc />
    public partial class SesionesyClases2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Ejecutada",
                table: "Sesiones",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Ejecutada",
                table: "Sesiones");
        }
    }
}
