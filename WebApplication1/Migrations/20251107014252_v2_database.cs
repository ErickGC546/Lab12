using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class v2_database : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FotoUrl",
                table: "Estudiantes");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Matriculas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Estudiantes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Cursos",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Matriculas");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Estudiantes");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Cursos");

            migrationBuilder.AddColumn<string>(
                name: "FotoUrl",
                table: "Estudiantes",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
