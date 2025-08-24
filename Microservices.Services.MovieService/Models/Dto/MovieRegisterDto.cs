namespace Microservices.Services.MovieService.Models.Dto
{
    public class MovieRegisterDto
    {
        public int MovieServiceId { get; set; }
        public string MovieTitle { get; set; }
        public int ReleaseYear { get; set; }
        public string Publisher { get; set; }
        public string Genres { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageLocalPath { get; set; }
    }
}
