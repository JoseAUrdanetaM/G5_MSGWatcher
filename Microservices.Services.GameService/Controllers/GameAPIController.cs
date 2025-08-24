using AutoMapper;
using Microservices.Services.GameService.Data;
using Microservices.Services.GameService.Models;
using Microservices.Services.GameService.Models.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Azure.Core.HttpHeader;

namespace Microservices.Services.GameService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private ResponseDto _response;
        private readonly IMapper _mapper;
        public GameAPIController(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _response = new ResponseDto();
            _mapper = mapper;
        }

        [HttpGet]
        public ResponseDto Get()
        {
            try
            {
                IEnumerable<Game> gameList = _db.Games.ToList();
                _response.Result = _mapper.Map<IEnumerable<GameDto>>(gameList);
                _response.Message = "Lista de juegos obtenidos con exito";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"Ocurrio un error al obtener la lista de juegos {ex.Message}";
            }

            return _response;
        }

        [HttpGet]
        [Route("{id:int}")]
        public ResponseDto Get(int id)
        {
            try
            {
                Game? game = _db.Games.FirstOrDefault(x => x.GameServiceId == id);
                if (game != null)
                {
                    _response.Result = _mapper.Map<GameDto>(game);
                    _response.Message = "Juego obtenido con exito";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "Juego no encontrado";
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"Ocurrio un error al obtener el juego con id {id}: {ex.Message}";
            }

            return _response;
        }

        [HttpGet]
        [Route("GetByName/{title}")]
        public ResponseDto GetByName(string title)
        {
            try
            {
                Game? game = _db.Games.FirstOrDefault(u => u.GameTitle == title);
                if (title != null)
                {
                    _response.Result = _mapper.Map<GameDto>(game);
                    _response.Message = $"El juego {game.GameTitle} obtenido correctamente";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = $"El juego {title} no ha sido encontrado";
                }

            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            return _response;
        }


        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public ResponseDto Post(GameRegisterDto gameDto)
        {
            try
            {
                if (gameDto != null)
                {
                    var newGame = new Game()
                    {
                        GameTitle = gameDto.GameTitle,
                        ReleaseYear = gameDto.ReleaseYear,
                        Developer = gameDto.Developer,
                        Genres = gameDto.Genres,
                        ImageUrl = gameDto.ImageUrl,
                    };

                    _db.Games.Add(newGame);
                    _db.SaveChanges();

                    //if (gameDto.Image != null)
                    //{
                    //    string fileName = newProduct.ProductId + Path.GetExtension(productDto.Image.FileName);
                    //    string filePath = @"wwwroot\ProductImages\" + fileName;
                    //    var filePathDirectory = Path.Combine(Directory.GetCurrentDirectory(), filePath);
                    //    using (var fileStream = new FileStream(filePathDirectory, FileMode.Create))
                    //    {
                    //        productDto.Image.CopyTo(fileStream);
                    //    }
                    //    var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.Value}{HttpContext.Request.PathBase.Value}";
                    //    newProduct.ImageUrl = $"{baseUrl}/ProductImages/{fileName}";
                    //    newProduct.ImageLocalPath = filePath;
                    //}
                    //else
                    //{
                    //    newProduct.ImageUrl = "https://placehold.co/600*400";
                    //}

                    _db.Games.Update(newGame);
                    _db.SaveChanges();

                    _response.Result = gameDto;
                    _response.Message = $"El juego {gameDto.GameTitle} ha sido creado correctamente";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "El juego no puede ser nulo";
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        [HttpPut]
        //[Authorize(Roles = "Admin")]
        public ResponseDto Put(GameRegisterDto gameDto)
        {
            try
            {
                if (gameDto != null)
                {
                    Game? game = _db.Games.FirstOrDefault(u => u.GameServiceId == gameDto.GameServiceId);

                    if (game != null)
                    {
                        {
                            game.GameTitle = gameDto.GameTitle;
                            game.ReleaseYear = gameDto.ReleaseYear;
                            game.Developer = gameDto.Developer;
                            game.Genres = gameDto.Genres;
                            game.ImageUrl = gameDto.ImageUrl;
                        };

                        _db.Games.Update(game);
                        _db.SaveChanges();

                        _response.Result = gameDto;
                        _response.Message = $"El juego {gameDto.GameTitle} ha sido actualizado correctamente";
                    }
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "El juego no puede ser nulo";
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            return _response;
        }

        [HttpDelete]
        //[Authorize(Roles = "Admin")]
        [Route("{id:int}")]
        public ResponseDto Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _response.IsSuccess = false;
                    _response.Message = "El id del juego no es valido";
                }
                else
                {
                    Game? game = _db.Games.FirstOrDefault(u => u.GameServiceId == id);
                    if (game != null)
                    {
                        //if (!string.IsNullOrEmpty(game?.ImageLocalPath))
                        //{
                        //    if (System.IO.File.Exists(product.ImageLocalPath))
                        //    {
                        //        System.IO.File.Delete(product.ImageLocalPath);
                        //    }
                        //}

                        _db.Games.Remove(game);
                        _db.SaveChanges();

                        _response.Result = true;
                        _response.Message = $"El juego {game.GameTitle} ha sido eliminado correctamente";
                    }
                    else
                    {
                        _response.IsSuccess = false;
                        _response.Message = $"El juego no ha sido encontrado";
                    }
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = ex.Message;
            }

            return _response;
        }
    }
}
