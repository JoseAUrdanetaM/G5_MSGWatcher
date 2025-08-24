namespace Microservices.Web.Models.Movie
{
    public class MovieDto
    {
        public int MovieServiceId { get; set; }
        public string MovieTitle { get; set; }
        public int ReleaseYear { get; set; }
        public string Publisher { get; set; }
        public string Genres { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageLocalPath { get; set; }
        public bool IsActive { get; set; }
    }
}
