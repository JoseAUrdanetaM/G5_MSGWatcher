namespace Microservices.Services.SeriesService.Models.Dto
{
    public class SeriesRegisterDto
    {
        public int SeriesServiceId { get; set; }
        public string SeriesTitle { get; set; }
        public int ReleaseYear { get; set; }
        public string FirstAired { get; set; }
        public string Genres { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageLocalPath { get; set; }
    }
}
