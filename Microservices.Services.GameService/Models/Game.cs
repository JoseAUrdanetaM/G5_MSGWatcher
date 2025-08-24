using System.ComponentModel.DataAnnotations;

namespace Microservices.Services.GameService.Models
{
    public class Game
    {
        [Key]
        public int GameServiceId { get; set; }
        [Required]
        public string GameTitle { get; set; }
        public int ReleaseYear { get; set; }
        public string Developer { get; set; }
        public string Genres { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageLocalPath { get; set; }
    }
}
