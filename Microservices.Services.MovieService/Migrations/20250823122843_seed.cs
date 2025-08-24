using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Microservices.Services.MovieService.Migrations
{
    /// <inheritdoc />
    public partial class seed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "MovieServiceId", "Genres", "ImageLocalPath", "ImageUrl", "IsActive", "MovieTitle", "Publisher", "ReleaseYear" },
                values: new object[,]
                {
                    { 1, "Drama", null, "https://placehold.co/603x403", true, "The Shawshank Redemption", "Columbia Pictures", 1994 },
                    { 2, "Science Fiction, Action", null, "https://placehold.co/603x403", true, "Inception", "Warner Bros. Pictures", 2010 },
                    { 3, "Thriller, Drama", null, "https://placehold.co/603x403", true, "Parasite", "CJ Entertainment", 2019 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "MovieServiceId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "MovieServiceId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "MovieServiceId",
                keyValue: 3);
        }
    }
}
