using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Microservices.Services.SeriesService.Migrations
{
    /// <inheritdoc />
    public partial class seed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Series",
                columns: new[] { "SeriesServiceId", "FirstAired", "Genres", "ImageLocalPath", "ImageUrl", "IsActive", "ReleaseYear", "SeriesTitle" },
                values: new object[,]
                {
                    { 1, "AMC", "Crime, Drama, Thriller", null, "https://placehold.co/603x403", true, 2008, "Breaking Bad" },
                    { 2, "Netflix", "Sci-Fi, Horror, Mystery", null, "https://placehold.co/603x403", true, 2016, "Stranger Things" },
                    { 3, "HBO", "Drama, History", null, "https://placehold.co/603x403", true, 2019, "Chernobyl" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Series",
                keyColumn: "SeriesServiceId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Series",
                keyColumn: "SeriesServiceId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Series",
                keyColumn: "SeriesServiceId",
                keyValue: 3);
        }
    }
}
