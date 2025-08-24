using AutoMapper;
using Microservices.Services.GameService.Models;
using Microservices.Services.GameService.Models.Dto;

namespace Microservices.Services.GameService
{
    public class MappingConfig
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappinfConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<Game, GameDto>().ReverseMap();
            });

            return mappinfConfig;
        }
    }
}
