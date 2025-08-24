using Microservices.Web.Models;
using Microservices.Web.Models.Series;
using Microservices.Web.Service.IService;
using Microservices.Web.Utility;

namespace Microservices.Web.Service
{
    public class SeriesService : ISeriesService
    {
        private readonly IBaseService _baseService;
        public SeriesService(IBaseService baseService) => _baseService = baseService;

        // Mostrar todos las series
        public Task<ResponseDto> GetAllSeriesAsync() =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.SeriesAPIBase}/api/SeriesAPI"
            }, withBearer: false)!;

        // Juegos por ID
        public Task<ResponseDto> GetSeriesByIdAsync(int id) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.SeriesAPIBase}/api/SeriesAPI/{id}"
            }, withBearer: false)!;

        // Busqueda según nombre:
        public Task<ResponseDto> GetSeriesAsync(string seriesTitle) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.GET,
                Url = $"{SD.SeriesAPIBase}/api/SeriesAPI/GetByName/{Uri.EscapeDataString(seriesTitle)}"
            }, withBearer: false)!;

        // Crear
        public Task<ResponseDto> CreateSeriesAsync(SeriesRegisterDto seriesDto) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.POST,
                Url = $"{SD.SeriesAPIBase}/api/SeriesAPI",
                Data = seriesDto
            }, withBearer: true)!;

        // Actualizar
        public Task<ResponseDto> UpdateSeriesAsync(SeriesRegisterDto seriesDto) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.PUT,
                Url = $"{SD.SeriesAPIBase}/api/SeriesAPI",
                Data = seriesDto
            }, withBearer: true)!;

        // Eliminar
        public Task<ResponseDto> DeleteSeriesAsync(int id) =>
            _baseService.SendAsync(new RequestDto
            {
                ApiType = SD.ApiType.DELETE,
                Url = $"{SD.SeriesAPIBase}/api/SeriesAPI/{id}"
            }, withBearer: true)!;
    }
}
