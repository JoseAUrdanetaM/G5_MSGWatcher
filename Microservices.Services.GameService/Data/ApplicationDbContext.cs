using Microservices.Services.GameService.Models;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Microservices.Services.GameService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }
        public DbSet<Game> Games { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Game>().HasData(new Game
            {
               GameServiceId = 1,
               GameTitle = "Jet Set Radio",
               ReleaseYear = 2000,
               Developer = "Smilebit ",
               Genres = "Platform game",   
               ImageUrl = "https://placehold.co/603x403",
            });

            modelBuilder.Entity<Game>().HasData(new Game
            {
                GameServiceId = 2,
                GameTitle = "The Legend of Zelda: Breath of the Wild",
                ReleaseYear = 2017,
                Developer = "Nintendo EPD",
                Genres = "Action-adventure",
                ImageUrl = "https://placehold.co/603x403"
            });

            modelBuilder.Entity<Game>().HasData(new Game
            {
                GameServiceId = 3,
                GameTitle = "The Witcher 3: Wild Hunt",
                ReleaseYear = 2015,
                Developer = "CD Projekt Red",
                Genres = "Action role-playing",
                ImageUrl = "https://placehold.co/603x403"
            });

        }
    }
}
