using AutoMapper;
using Microservices.Services.SeriesService.Models;
using Microservices.Services.SeriesService.Models.Dto;

namespace Microservices.Services.SeriesService
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappinfConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Series, SeriesDto>().ReverseMap();
            });

            return mappinfConfig;
        }
    }
}
