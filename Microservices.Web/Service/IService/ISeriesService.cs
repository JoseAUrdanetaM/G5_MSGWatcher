using Microservices.Web.Models;
using Microservices.Web.Models.Series;

namespace Microservices.Web.Service.IService
{
    public interface ISeriesService
    {
        Task<ResponseDto> GetSeriesAsync(string seriesTitle);
        Task<ResponseDto> GetAllSeriesAsync();
        Task<ResponseDto> GetSeriesByIdAsync(int id);
        Task<ResponseDto> CreateSeriesAsync(SeriesRegisterDto seriesDto);
        Task<ResponseDto> UpdateSeriesAsync(SeriesRegisterDto seriesDto);
        Task<ResponseDto> DeleteSeriesAsync(int id);
    }
}
