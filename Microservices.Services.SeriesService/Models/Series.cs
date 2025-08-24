using System.ComponentModel.DataAnnotations;

namespace Microservices.Services.SeriesService.Models
{
    public class Series
    {
        [Key]
        public int SeriesServiceId { get; set; }
        [Required]
        public string SeriesTitle { get; set; }
        public int ReleaseYear { get; set; }
        public string FirstAired { get; set; }
        public string Genres { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageLocalPath { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
