using System.ComponentModel.DataAnnotations;

namespace Microservices.Services.MovieService.Models
{
    public class Movie
    {
        [Key]
        public int MovieServiceId { get; set; }
        [Required]
        public string MovieTitle { get; set; }
        public int ReleaseYear { get; set; }
        public string Publisher { get; set; }
        public string Genres { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageLocalPath { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
