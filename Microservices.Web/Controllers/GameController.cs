using Microservices.Web.Models;
using Microservices.Web.Models.Game;
using Microservices.Web.Service;
using Microservices.Web.Service.IService;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
    
namespace Microservices.Web.Controllers
{
    public class GameController : Controller 
    {
        private readonly IGameService _gameService;

        public GameController(IGameService gameService)
        {
            _gameService = gameService;
        }

    
        #region Index
        [HttpGet]
        public async Task<IActionResult> GameIndex()
        {
            List<GameDto>? list = new();
            ResponseDto? response = await _gameService.GetAllGamesAsync();

            if (response != null && response.IsSuccess)
            {
                list = JsonConvert.DeserializeObject<List<GameDto>>(
                    Convert.ToString(response.Result) ?? "[]"
                );
            }
            else
            {
                TempData["error"] = response?.Message ?? "Error obteniendo los juegos.";
            }
            return View(list);
        }
        #endregion

        [HttpGet]
        public async Task<IActionResult> GameDetails(int id)
        {
            var response = await _gameService.GetGameByIdAsync(id);
            if (response == null || !response.IsSuccess || response.Result == null)
            {
                TempData["error"] = response?.Message ?? "Juego no encontrado.";
                return RedirectToAction(nameof(GameIndex));
            }

            var vm = JsonConvert.DeserializeObject<GameDto>(Convert.ToString(response.Result) ?? "{}");
            if (vm == null)
            {
                TempData["error"] = "Juego no encontrado.";
                return RedirectToAction(nameof(GameIndex));
            }
            return View(vm);
        }

        #region Create
        [HttpGet]
        public async Task<IActionResult> GameCreate()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GameCreate(GameRegisterDto gameDto)
        {
            if (ModelState.IsValid)
            {
                ResponseDto? responseDto = await _gameService.CreateGameAsync(gameDto);
                if (responseDto != null && responseDto.IsSuccess)
                {
                    TempData["success"] = "Juego creado correctamente.";
                    return RedirectToAction(nameof(GameIndex));
                }
                TempData["error"] = responseDto?.Message ?? "Error creando el juego.";
            }
            return View(gameDto);
        }
        #endregion


        #region Update
        [HttpGet]
        public async Task<IActionResult> GameUpdate(int gameServiceId)
        {
            ResponseDto? responseDto = await _gameService.GetGameByIdAsync(gameServiceId);
            if (responseDto != null && responseDto.IsSuccess)
            {
                GameDto? gameDto = JsonConvert.DeserializeObject<GameDto>(
                    Convert.ToString(responseDto.Result) ?? "{}"
                );
                if (gameDto != null)
                {
                    return View(new GameRegisterDto
                    {
                        GameServiceId = gameDto.GameServiceId,
                        GameTitle = gameDto.GameTitle,
                        ReleaseYear = gameDto.ReleaseYear,
                        Developer = gameDto.Developer,
                        Genres = gameDto.Genres,
                        ImageUrl = gameDto.ImageUrl,
                    });
                }
                else
                {
                    TempData["error"] = "Juego no encontrado.";
                }
            }
            else
            {
                TempData["error"] = responseDto?.Message ?? "Error al obtener el juego.";
            }

            return RedirectToAction(nameof(GameIndex));
        }

        [HttpPost]
        public async Task<IActionResult> GameEdit(GameRegisterDto gameDto)
        {
            if (ModelState.IsValid)
            {
                ResponseDto responseDto = await _gameService.UpdateGameAsync(gameDto);
                if (responseDto != null && responseDto.IsSuccess)
                {
                    TempData["success"] = responseDto.Message ?? "Juego actualizado correctamente.";
                    return RedirectToAction(nameof(GameIndex));
                }
                else
                {
                    TempData["error"] = responseDto?.Message ?? "Error al actualizar el Juego.";
                }
            }
            return View(gameDto);
        }
        #endregion

        #region Delete Product
        [HttpGet]
        public async Task<IActionResult> GameDelete(int gameServiceId)
        {
            var response = await _gameService.GetGameByIdAsync(gameServiceId);
            if (response != null && response.IsSuccess && response.Result != null)
            {
                var vm = JsonConvert.DeserializeObject<GameDto>(Convert.ToString(response.Result) ?? "{}");
                if (vm != null) return View(vm);
            }

            TempData["error"] = response?.Message ?? "Juego no encontrado.";
            return RedirectToAction(nameof(GameIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GameDelete(GameDto gameDto)
        {
            var response = await _gameService.DeleteGameAsync(gameDto.GameServiceId);
            if (response != null && response.IsSuccess)
            {
                TempData["success"] = response.Message ?? $"El juego {gameDto.GameTitle} ha sido eliminado correctamente.";
                return RedirectToAction(nameof(GameIndex));
            }

            TempData["error"] = response?.Message ?? "Error al eliminar el juego.";
            return View(gameDto);
        }
        #endregion
    }
}
