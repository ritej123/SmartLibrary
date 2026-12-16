using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiblioApp.Migrations
{
    /// <inheritdoc />
    public partial class AddExemplairesLivres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NombreDisponibles",
                table: "Livres",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "NombreExemplaires",
                table: "Livres",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NombreDisponibles",
                table: "Livres");

            migrationBuilder.DropColumn(
                name: "NombreExemplaires",
                table: "Livres");
        }
    }
}
