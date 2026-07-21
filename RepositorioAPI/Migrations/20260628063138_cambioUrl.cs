using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RepositorioAPI.Migrations
{
    /// <inheritdoc />
    public partial class cambioUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UrlDemo",
                table: "Publicaciones");

            migrationBuilder.AddColumn<string>(
                name: "UrlExterno",
                table: "Publicaciones",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UrlExterno",
                table: "Publicaciones");

            migrationBuilder.AddColumn<string>(
                name: "UrlDemo",
                table: "Publicaciones",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);
        }
    }
}
