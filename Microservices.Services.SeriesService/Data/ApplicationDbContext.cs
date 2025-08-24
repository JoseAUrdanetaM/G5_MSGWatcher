using Microservices.Services.SeriesService.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Microservices.Services.SeriesService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }
        public DbSet<Series> Series { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Series>().HasData(
                new Series
                {
                    SeriesServiceId = 1,
                    SeriesTitle = "Breaking Bad",
                    ReleaseYear = 2008,
                    FirstAired = "AMC",
                    Genres = "Crime, Drama, Thriller",
                    ImageUrl = "https://placehold.co/603x403"
                }
             );

            modelBuilder.Entity<Series>().HasData(
                    new Series
                    {
                        SeriesServiceId = 2,
                        SeriesTitle = "Stranger Things",
                        ReleaseYear = 2016,
                        FirstAired = "Netflix",
                        Genres = "Sci-Fi, Horror, Mystery",
                        ImageUrl = "https://placehold.co/603x403"
                    });

            modelBuilder.Entity<Series>().HasData(
                    new Series
                    {
                        SeriesServiceId = 3,
                        SeriesTitle = "Chernobyl",
                        ReleaseYear = 2019,
                        FirstAired = "HBO",
                        Genres = "Drama, History",
                        ImageUrl = "https://placehold.co/603x403"
                    });

        }

    }
}
