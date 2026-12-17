using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieCatalog.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    GenreId = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    Director = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Rating = table.Column<decimal>(type: "decimal(4,2)", precision: 4, scale: 2, nullable: false),
                    PremiereDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Movies_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Історії про людські долі та переживання.", "Драма" },
                    { 2, "Вигадані світи, технології та незвичайні події.", "Фантастика" },
                    { 3, "Мандрівки, пошуки та випробування.", "Пригоди" },
                    { 4, "Гумористичні історії.", "Комедія" },
                    { 5, "Розслідування та загадки.", "Детектив" }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Director", "Duration", "GenreId", "PremiereDate", "Rating", "Title", "Year" },
                values: new object[,]
                {
                    { 1, "Олена Коваль", 108, 1, null, 8.2m, "Останній сеанс", 2021 },
                    { 2, "Максим Левченко", 126, 2, null, 8.8m, "Орбіта тиші", 2024 },
                    { 3, "Ірина Савчук", 96, 3, null, 7.4m, "Дорога до моря", 2019 },
                    { 4, "Андрій Бондар", 89, 4, null, 7.6m, "Кава о сьомій", 2023 },
                    { 5, "Марія Гнатюк", 114, 5, null, 8.1m, "Сліди на склі", 2022 },
                    { 6, "Олена Коваль", 102, 1, null, 7.9m, "Після дощу", 2020 },
                    { 7, "Максим Левченко", 135, 2, null, 8.5m, "Місто без меж", 2025 },
                    { 8, "Ірина Савчук", 101, 1, null, 7.8m, "Теплий вітер", 2022 },
                    { 9, "Андрій Бондар", 110, 3, null, 8.0m, "Загублена карта", 2023 },
                    { 10, "Марія Гнатюк", 117, 5, null, 8.4m, "Код опівночі", 2024 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Genres_Name",
                table: "Genres",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Movies_GenreId",
                table: "Movies",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_Movies_Title_Year",
                table: "Movies",
                columns: new[] { "Title", "Year" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Movies");

            migrationBuilder.DropTable(
                name: "Genres");
        }
    }
}
