using Microservices.Web.Models.Movie;
using Microservices.Web.Models;
using Microservices.Web.Service.IService;
using Microservices.Web.Utility;

namespace Microservices.Web.Service
{
    public class MovieService : IMovieService
    {
        private readonly IBaseService _baseService;
        public MovieService(IBaseService baseService) => _baseService = baseService;

        // Mostrar todos las películas
        public Task<ResponseDto> GetAllMoviesAsync() =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.MovieAPIBase}/api/MovieAPI"
            }, withBearer: false)!;

        // Película por ID
        public Task<ResponseDto> GetMovieByIdAsync(int id) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.MovieAPIBase}/api/MovieAPI/{id}"
            }, withBearer: false)!;

        // Busqueda según nombre:
        public Task<ResponseDto> GetMovieAsync(string movieTitle) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.MovieAPIBase}/api/MovieAPI/GetByName/{Uri.EscapeDataString(movieTitle)}"
            }, withBearer: false)!;

        // Crear
        public Task<ResponseDto> CreateMovieAsync(MovieRegisterDto movieDto) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.POST,
                Url = $"{SD.MovieAPIBase}/api/MovieAPI",
                Data = movieDto
            }, withBearer: true)!;

        // Actualizar
        public Task<ResponseDto> UpdateMovieAsync(MovieRegisterDto movieDto) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.PUT,
                Url = $"{SD.MovieAPIBase}/api/MovieAPI",
                Data = movieDto
            }, withBearer: true)!;

        // Eliminar
        public Task<ResponseDto> DeleteMovieAsync(int id) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.DELETE,
                Url = $"{SD.MovieAPIBase}/api/MovieAPI/{id}"
            }, withBearer: true)!;
    }
}
