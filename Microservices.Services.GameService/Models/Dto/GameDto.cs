using System.ComponentModel.DataAnnotations;

namespace Microservices.Services.GameService.Models.Dto
{
    public class GameDto
    {
        public int GameServiceId { get; set; }
        public string GameTitle { get; set; }
        public int ReleaseYear { get; set; }
        public string Developer { get; set; }
        public string Genres { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageLocalPath { get; set; }
    }
}
