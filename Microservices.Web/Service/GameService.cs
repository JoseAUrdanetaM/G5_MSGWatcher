using Microservices.Web.Models;
using Microservices.Web.Models.Game;
using Microservices.Web.Service.IService;
using Microservices.Web.Utility;

namespace Microservices.Web.Service
{
    public class GameService : IGameService
    {
        private readonly IBaseService _baseService;
        public GameService(IBaseService baseService) => _baseService = baseService;

        // Mostrar todos los juegos
        public Task<ResponseDto> GetAllGamesAsync() =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.GameAPIBase}/api/GameAPI"
            }, withBearer: false)!;

        // Juegos por ID
        public Task<ResponseDto> GetGameByIdAsync(int id) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.GameAPIBase}/api/GameAPI/{id}"
            }, withBearer: false)!;

        // Busqueda según nombre:
        public Task<ResponseDto> GetGameAsync(string gameTitle) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.GameAPIBase}/api/GameAPI/GetByName/{Uri.EscapeDataString(gameTitle)}"
            }, withBearer: false)!;

        // Crear
        public Task<ResponseDto> CreateGameAsync(GameRegisterDto gameDto) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.POST,
                Url = $"{SD.GameAPIBase}/api/GameAPI",
                Data = gameDto
            }, withBearer: true)!;

        // Actualizar
        public Task<ResponseDto> UpdateGameAsync(GameRegisterDto gameDto) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.PUT,
                Url = $"{SD.GameAPIBase}/api/GameAPI",
                Data = gameDto
            }, withBearer: true)!;

        // Eliminar
        public Task<ResponseDto> DeleteGameAsync(int id) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.DELETE,
                Url = $"{SD.GameAPIBase}/api/GameAPI/{id}"
            }, withBearer: true)!;
    }
}
