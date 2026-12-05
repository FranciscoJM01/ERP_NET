using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ErpUnicah.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductosEducativos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "Codigo", "Exento", "Existencia", "ExistenciaMinima", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, "EDU-001", false, 25, 10, "Cuaderno universitario", 45.50m },
                    { 2, "EDU-002", true, 8, 10, "Lapicero azul", 12.75m },
                    { 3, "EDU-003", false, 5, 5, "Libro de Matemática", 320.00m },
                    { 4, "EDU-004", true, 18, 6, "Juego de reglas", 85.00m },
                    { 5, "EDU-005", false, 3, 4, "Mochila escolar", 650.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
