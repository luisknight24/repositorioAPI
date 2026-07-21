using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RepositorioAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedCarreras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Carreras",
                columns: new[] { "id", "Activa", "descripcion", "nombre" },
                values: new object[,]
                {
                    { 1, true, "Repositorio de la carrera de Administración", "Tecnología Superior en Administración" },
                    { 2, true, "Repositorio de la carrera de Desarrollo de Software", "Tecnología Superior en Desarrollo de Software" },
                    { 3, true, "Repositorio de la carrera de Asistencia Pedagógica", "Asistencia Pedagógica" },
                    { 4, true, "Repositorio de la carrera de Teología", "Teología" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Carreras",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Carreras",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Carreras",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Carreras",
                keyColumn: "id",
                keyValue: 4);
        }
    }
}
