using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RepositorioAPI.Migrations
{
    /// <inheritdoc />
    public partial class AgregarDoi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Doi",
                table: "Publicaciones",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Doi",
                table: "Publicaciones");
        }
    }
}
