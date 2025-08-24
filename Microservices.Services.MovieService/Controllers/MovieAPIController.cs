using AutoMapper;
using Microservices.Services.MovieService.Data;
using Microservices.Services.MovieService.Models;
using Microservices.Services.MovieService.Models.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Microservices.Services.MovieService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private ResponseDto _response;
        private readonly IMapper _mapper;
        public MovieAPIController(ApplicationDbContext db, IMapper mapper)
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
                IEnumerable <Movie> movieList = _db.Movies.ToList();
                _response.Result = _mapper.Map<IEnumerable<MovieDto>>(movieList);
                _response.Message = "Lista de películas obtenidos con exito";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"Ocurrio un error al obtener la lista de películas {ex.Message}";
            }

            return _response;
        }

        [HttpGet]
        [Route("{id:int}")]
        public ResponseDto Get(int id)
        {
            try
            {
                Movie? movie = _db.Movies.FirstOrDefault(x => x.MovieServiceId == id);
                if (movie != null)
                {
                    _response.Result = _mapper.Map<MovieDto>(movie);
                    _response.Message = "Película obtenida con exito";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "Película no encontrada";
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"Ocurrio un error al obtener la película con id {id}: {ex.Message}";
            }

            return _response;
        }

        [HttpGet]
        [Route("GetByName/{title}")]
        public ResponseDto GetByName(string title)
        {
            try
            {
                Movie? movie = _db.Movies.FirstOrDefault(u => u.MovieTitle == title);
                if (title != null)
                {
                    _response.Result = _mapper.Map<MovieDto>(movie);
                    _response.Message = $"La película {movie.MovieTitle} obtenida correctamente";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = $"La película {title} no ha sido encontrada";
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
        public ResponseDto Post(MovieRegisterDto movieDto)
        {
            try
            {
                if (movieDto != null)
                {
                    var newMovie = new Movie()
                    {
                        MovieTitle = movieDto.MovieTitle,
                        ReleaseYear = movieDto.ReleaseYear,
                        Publisher = movieDto.Publisher,
                        Genres = movieDto.Genres,
                        ImageUrl = movieDto.ImageUrl,
                    };

                    _db.Movies.Add(newMovie);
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

                    _db.Movies.Update(newMovie);
                    _db.SaveChanges();

                    _response.Result = movieDto;
                    _response.Message = $"La película {movieDto.MovieTitle} ha sido creada correctamente";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "La película no puede ser nulo";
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
        public ResponseDto Put(MovieRegisterDto movieDto)
        {
            try
            {
                if (movieDto != null)
                {
                    Movie? movie = _db.Movies.FirstOrDefault(u => u.MovieServiceId == movieDto.MovieServiceId);

                    if (movie != null)
                    {
                        {
                            movie.MovieTitle = movieDto.MovieTitle;
                            movie.ReleaseYear = movieDto.ReleaseYear;
                            movie.Publisher = movieDto.Publisher;
                            movie.Genres = movieDto.Genres;
                            movie.ImageUrl = movieDto.ImageUrl;
                        };

                        _db.Movies.Update(movie);
                        _db.SaveChanges();

                        _response.Result = movieDto;
                        _response.Message = $"La película {movie.MovieTitle} ha sido actualizada correctamente";
                    }
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "La película no puede ser nulo";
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
                    _response.Message = "El id de la película no es valido";
                }
                else
                {
                    Movie? movie = _db.Movies.FirstOrDefault(u => u.MovieServiceId == id);
                    if (movie != null)
                    {
                        //if (!string.IsNullOrEmpty(game?.ImageLocalPath))
                        //{
                        //    if (System.IO.File.Exists(product.ImageLocalPath))
                        //    {
                        //        System.IO.File.Delete(product.ImageLocalPath);
                        //    }
                        //}

                        _db.Movies.Remove(movie);
                        _db.SaveChanges();

                        _response.Result = true;
                        _response.Message = $"La película {movie.MovieTitle} ha sido eliminada correctamente";
                    }
                    else
                    {
                        _response.IsSuccess = false;
                        _response.Message = $"La película no ha sido encontrada";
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
