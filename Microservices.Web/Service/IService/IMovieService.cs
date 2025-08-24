using Microservices.Web.Models;
using Microservices.Web.Models.Movie;

namespace Microservices.Web.Service.IService
{
    public interface IMovieService
    {
        Task<ResponseDto> GetMovieAsync(string movieTitle);
        Task<ResponseDto> GetAllMoviesAsync();
        Task<ResponseDto> GetMovieByIdAsync(int id);
        Task<ResponseDto> CreateMovieAsync(MovieRegisterDto movieDto);
        Task<ResponseDto> UpdateMovieAsync(MovieRegisterDto movieDto);
        Task<ResponseDto> DeleteMovieAsync(int id);
    }
}
