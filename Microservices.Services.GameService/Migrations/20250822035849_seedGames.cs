using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Microservices.Services.GameService.Migrations
{
    /// <inheritdoc />
    public partial class seedGames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Games",
                columns: new[] { "GameServiceId", "Developer", "GameTitle", "Genres", "ImageLocalPath", "ImageUrl", "ReleaseYear" },
                values: new object[,]
                {
                    { 1, "Smilebit ", "Jet Set Radio", "Platform game", null, "https://placehold.co/603x403", 2000 },
                    { 2, "Nintendo EPD", "The Legend of Zelda: Breath of the Wild", "Action-adventure", null, "https://placehold.co/603x403", 2017 },
                    { 3, "CD Projekt Red", "The Witcher 3: Wild Hunt", "Action role-playing", null, "https://placehold.co/603x403", 2015 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "GameServiceId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "GameServiceId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Games",
                keyColumn: "GameServiceId",
                keyValue: 3);
        }
    }
}
