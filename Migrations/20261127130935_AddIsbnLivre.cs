using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BiblioApp.Migrations
{
    /// <inheritdoc />
    public partial class AddIsbnLivre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ISBN",
                table: "Livres",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ISBN",
                table: "Livres");
        }
    }
}
