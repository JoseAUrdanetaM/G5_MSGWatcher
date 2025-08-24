using AutoMapper;
using Microservices.Services.MovieService.Models;
using Microservices.Services.MovieService.Models.Dto;

namespace Microservices.Services.MovieService
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappinfConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Movie, MovieDto>().ReverseMap();
            });

            return mappinfConfig;
        }
    }
}
