using Microservices.Web.Models;
using Microservices.Web.Models.Movie;
using Microservices.Web.Models.Series;
using Microservices.Web.Service;
using Microservices.Web.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Microservices.Web.Controllers
{
    public class MovieController : Controller
    {
            private readonly IMovieService _movieService;

            public MovieController(IMovieService movieService)
            {
                _movieService = movieService;
            }

            #region Index
            [HttpGet]
            public async Task<IActionResult> MovieIndex()
            {
                List<MovieDto>? list = new();
                ResponseDto? response = await _movieService.GetAllMoviesAsync();

                if (response != null && response.IsSuccess)
                {
                    list = JsonConvert.DeserializeObject<List<MovieDto>>(
                        Convert.ToString(response.Result) ?? "[]"
                    );
                }
                else
                {
                    TempData["error"] = response?.Message ?? "Error obteniendo las películas.";
                }
                return View(list);
            }
        #endregion

            #region Create
            [HttpGet]
            public async Task<IActionResult> MovieCreate()
            {
                return View();
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> MovieCreate(MovieRegisterDto movieDto)
            {
                if (ModelState.IsValid)
                {
                    ResponseDto? responseDto = await _movieService.CreateMovieAsync(movieDto);
                    if (responseDto != null && responseDto.IsSuccess)
                    {
                        TempData["success"] = "Película creada correctamente.";
                        return RedirectToAction(nameof(MovieIndex));
                    }
                    TempData["error"] = responseDto?.Message ?? "Error creando la película.";
                }
                return View(movieDto);
            }
        #endregion

        [HttpGet]
        public async Task<IActionResult> MovieDetails(int id)
        {
            var response = await _movieService.GetMovieByIdAsync(id);
            if (response == null || !response.IsSuccess || response.Result == null)
            {
                TempData["error"] = response?.Message ?? "Pelicula no encontrada.";
                return RedirectToAction(nameof(MovieIndex));
            }

            var vm = JsonConvert.DeserializeObject<MovieDto>(Convert.ToString(response.Result) ?? "{}");
            if (vm == null)
            {
                TempData["error"] = "Serie no encontrada.";
                return RedirectToAction(nameof(MovieIndex));
            }
            return View(vm);
        }

        #region Update
        [HttpGet]
        public async Task<IActionResult> MovieUpdate(int movieServiceId)
        {
            ResponseDto? responseDto = await _movieService.GetMovieByIdAsync(movieServiceId);
            if (responseDto != null && responseDto.IsSuccess)
            {
                MovieDto? movieDto = JsonConvert.DeserializeObject<MovieDto>(
                    Convert.ToString(responseDto.Result) ?? "{}"
                );
                if (movieDto != null)
                {
                    return View(new MovieRegisterDto
                    {
                        MovieServiceId = movieDto.MovieServiceId,
                        MovieTitle = movieDto.MovieTitle,
                        ReleaseYear = movieDto.ReleaseYear,
                        Publisher = movieDto.Publisher,
                        Genres = movieDto.Genres,
                        ImageUrl = movieDto.ImageUrl,
                    });
                }
                else
                {
                    TempData["error"] = "Película no encontrada.";
                }
            }
            else
            {
                TempData["error"] = responseDto?.Message ?? "Error al obtener la película.";
            }

            return RedirectToAction(nameof(MovieIndex));
        }

        [HttpPost]
        public async Task<IActionResult> MovieEdit(MovieRegisterDto movieDto)
        {
            if (ModelState.IsValid)
            {
                ResponseDto responseDto = await _movieService.UpdateMovieAsync(movieDto);
                if (responseDto != null && responseDto.IsSuccess)
                {
                    TempData["success"] = responseDto.Message ?? "Película actualizada correctamente.";
                    return RedirectToAction(nameof(MovieIndex));
                }
                else
                {
                    TempData["error"] = responseDto?.Message ?? "Error al actualizar la película.";
                }
            }
            return View(movieDto);
        }
        #endregion

        #region Delete Product
        [HttpGet]
        public async Task<IActionResult> MovieDelete(int movieServiceId)
        {
            var response = await _movieService.GetMovieByIdAsync(movieServiceId);
            if (response != null && response.IsSuccess && response.Result != null)
            {
                var vm = JsonConvert.DeserializeObject<MovieDto>(Convert.ToString(response.Result) ?? "{}");
                if (vm != null) return View(vm);
            }

            TempData["error"] = response?.Message ?? "Película no encontrada.";
            return RedirectToAction(nameof(MovieIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MovieDelete(MovieDto movieDto)
        {
            var response = await _movieService.DeleteMovieAsync(movieDto.MovieServiceId);
            if (response != null && response.IsSuccess)
            {
                TempData["success"] = response.Message ?? $"La película {movieDto.MovieTitle} ha sido eliminada correctamente.";
                return RedirectToAction(nameof(MovieIndex));
            }

            TempData["error"] = response?.Message ?? "Error al eliminar la película.";
            return View(movieDto);
        }
        #endregion
    }
}
