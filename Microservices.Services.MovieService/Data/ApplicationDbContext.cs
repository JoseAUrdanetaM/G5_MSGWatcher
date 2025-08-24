using Microservices.Services.MovieService.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Microservices.Services.MovieService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }
        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    MovieServiceId = 1,
                    MovieTitle = "The Shawshank Redemption",
                    ReleaseYear = 1994,
                    Publisher = "Columbia Pictures",
                    Genres = "Drama",
                    ImageUrl = "https://placehold.co/603x403"
                 }
             );

            modelBuilder.Entity<Movie>().HasData(
                    new Movie
                    {
                        MovieServiceId = 2,
                        MovieTitle = "Inception",
                        ReleaseYear = 2010,
                        Publisher = "Warner Bros. Pictures",
                        Genres = "Science Fiction, Action",
                        ImageUrl = "https://placehold.co/603x403"
                    });

            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    MovieServiceId = 3,
                    MovieTitle = "Parasite",
                    ReleaseYear = 2019,
                    Publisher = "CJ Entertainment",
                    Genres = "Thriller, Drama",
                    ImageUrl = "https://placehold.co/603x403"
                });
        }
    }
}
