using Microservices.Web.Models;
using Microservices.Web.Models.Game;

namespace Microservices.Web.Service.IService
{
    public interface IGameService
    {
        Task<ResponseDto> GetGameAsync(string gameTitle);
        Task<ResponseDto> GetAllGamesAsync();
        Task<ResponseDto> GetGameByIdAsync(int id);
        Task<ResponseDto> CreateGameAsync(GameRegisterDto gameDto);
        Task<ResponseDto> UpdateGameAsync(GameRegisterDto gameDto);
        Task<ResponseDto> DeleteGameAsync(int id);
    }
}
