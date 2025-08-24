using Microservices.Web.Models;
using Microservices.Web.Models.Series;
using Microservices.Web.Service;
using Microservices.Web.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Microservices.Web.Controllers
{
    public class SeriesController : Controller
    {
        private readonly ISeriesService _seriesService;

        public SeriesController(ISeriesService seriesService)
        {
            _seriesService = seriesService;
        }

        #region Index
        [HttpGet]
        public async Task<IActionResult> SeriesIndex()
        {
            List<SeriesDto>? list = new();
            ResponseDto? response = await _seriesService.GetAllSeriesAsync();

            if (response != null && response.IsSuccess)
            {
                list = JsonConvert.DeserializeObject<List<SeriesDto>>(
                    Convert.ToString(response.Result) ?? "[]"
                );
            }
            else
            {
                TempData["error"] = response?.Message ?? "Error obteniendo las series.";
            }
            return View(list);
        }
        #endregion

        [HttpGet]
        public async Task<IActionResult> SeriesDetails(int id)
        {
            var response = await _seriesService.GetSeriesByIdAsync(id);
            if (response == null || !response.IsSuccess || response.Result == null)
            {
                TempData["error"] = response?.Message ?? "Serie no encontrada.";
                return RedirectToAction(nameof(SeriesIndex));
            }

            var vm = JsonConvert.DeserializeObject<SeriesDto>(Convert.ToString(response.Result) ?? "{}");
            if (vm == null)
            {
                TempData["error"] = "Serie no encontrada.";
                return RedirectToAction(nameof(SeriesIndex));
            }
            return View(vm);
        }

        #region Create
        [HttpGet]
        public IActionResult SeriesCreate()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SeriesCreate(SeriesRegisterDto seriesDto)
        {
            if (ModelState.IsValid)
            {
                ResponseDto? responseDto = await _seriesService.CreateSeriesAsync(seriesDto);
                if (responseDto != null && responseDto.IsSuccess)
                {
                    TempData["success"] = "Serie creada correctamente.";
                    return RedirectToAction(nameof(SeriesIndex));
                }
                TempData["error"] = responseDto?.Message ?? "Error creando la serie.";
            }
            return View(seriesDto);
        }
        #endregion

        #region Update
        [HttpGet]
        public async Task<IActionResult> SeriesUpdate(int seriesServiceId)
        {
            ResponseDto? responseDto = await _seriesService.GetSeriesByIdAsync(seriesServiceId);
            if (responseDto != null && responseDto.IsSuccess)
            {
                SeriesDto? seriesDto = JsonConvert.DeserializeObject<SeriesDto>(
                    Convert.ToString(responseDto.Result) ?? "{}"
                );
                if (seriesDto != null)
                {
                    return View(new SeriesRegisterDto
                    {
                        SeriesServiceId = seriesDto.SeriesServiceId,
                        SeriesTitle = seriesDto.SeriesTitle,
                        ReleaseYear = seriesDto.ReleaseYear,
                        FirstAired = seriesDto.FirstAired,
                        Genres = seriesDto.Genres,
                        ImageUrl = seriesDto.ImageUrl,
                    });
                }
                else
                {
                    TempData["error"] = "Serie no encontrada.";
                }
            }
            else
            {
                TempData["error"] = responseDto?.Message ?? "Error al obtener la Serie.";
            }

            return RedirectToAction(nameof(SeriesIndex));
        }

        [HttpPost]
        public async Task<IActionResult> SeriesEdit(SeriesRegisterDto seriesDto)
        {
            if (ModelState.IsValid)
            {
                ResponseDto responseDto = await _seriesService.UpdateSeriesAsync(seriesDto);
                if (responseDto != null && responseDto.IsSuccess)
                {
                    TempData["success"] = responseDto.Message ?? "Serie actualizada correctamente.";
                    return RedirectToAction(nameof(SeriesIndex));
                }
                else
                {
                    TempData["error"] = responseDto?.Message ?? "Error al actualizar la Serie.";
                }
            }
            return View(seriesDto);
        }
        #endregion

        #region Delete Product
        [HttpGet]
        public async Task<IActionResult> SeriesDelete(int seriesServiceId)
        {
            var response = await _seriesService.GetSeriesByIdAsync(seriesServiceId);
            if (response != null && response.IsSuccess && response.Result != null)
            {
                var vm = JsonConvert.DeserializeObject<SeriesDto>(Convert.ToString(response.Result) ?? "{}");
                if (vm != null) return View(vm);
            }

            TempData["error"] = response?.Message ?? "Serie no encontrada.";
            return RedirectToAction(nameof(SeriesIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SeriesDelete(SeriesDto seriesDto)
        {
            var response = await _seriesService.DeleteSeriesAsync(seriesDto.SeriesServiceId);
            if (response != null && response.IsSuccess)
            {
                TempData["success"] = response.Message ?? $"La serie {seriesDto.SeriesTitle} ha sido eliminada correctamente.";
                return RedirectToAction(nameof(SeriesIndex));
            }

            TempData["error"] = response?.Message ?? "Error al eliminar la serie.";
            return View(seriesDto);
        }
        #endregion
    }
}
