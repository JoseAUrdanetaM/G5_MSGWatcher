using AutoMapper;
using Microservices.Services.SeriesService.Data;
using Microservices.Services.SeriesService.Models;
using Microservices.Services.SeriesService.Models.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Microservices.Services.SeriesService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeriesAPIController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private ResponseDto _response;
        private readonly IMapper _mapper;
        public SeriesAPIController(ApplicationDbContext db, IMapper mapper)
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
                IEnumerable<Series> SeriesList = _db.Series.ToList();
                _response.Result = _mapper.Map<IEnumerable<SeriesDto>>(SeriesList);
                _response.Message = "Lista de series obtenidas con exito";
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"Ocurrio un error al obtener la lista de series {ex.Message}";
            }

            return _response;
        }

        [HttpGet]
        [Route("{id:int}")]
        public ResponseDto Get(int id)
        {
            try
            {
                Series? series = _db.Series.FirstOrDefault(x => x.SeriesServiceId == id);
                if (series != null)
                {
                    _response.Result = _mapper.Map<SeriesDto>(series);
                    _response.Message = "Serie obtenida con exito";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "Serie no encontrada";
                }
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"Ocurrio un error al obtener la Serie con id {id}: {ex.Message}";
            }

            return _response;
        }

        [HttpGet]
        [Route("GetByName/{title}")]
        public ResponseDto GetByName(string title)
        {
            try
            {
                Series? series = _db.Series.FirstOrDefault(u => u.SeriesTitle == title);
                if (title != null)
                {
                    _response.Result = _mapper.Map<SeriesDto>(series);
                    _response.Message = $"La película {series} obtenida correctamente";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = $"La serie {title} no ha sido encontrada";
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
        public ResponseDto Post(SeriesRegisterDto seriesDto)
        {
            try
            {
                if (seriesDto != null)
                {
                    var newSeries = new Series()
                    {
                        SeriesTitle = seriesDto.SeriesTitle,
                        ReleaseYear = seriesDto.ReleaseYear,
                        FirstAired = seriesDto.FirstAired,
                        Genres = seriesDto.Genres,
                        ImageUrl = seriesDto.ImageUrl,
                    };

                    _db.Series.Add(newSeries);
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

                    _db.Series.Update(newSeries);
                    _db.SaveChanges();

                    _response.Result = seriesDto;
                    _response.Message = $"La serie {seriesDto.SeriesTitle} ha sido creada correctamente";
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "La serie no puede ser nulo";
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
        public ResponseDto Put(SeriesRegisterDto serieDto)
        {
            try
            {
                if (serieDto != null)
                {
                    Series? serie = _db.Series.FirstOrDefault(u => u.SeriesServiceId == serieDto.SeriesServiceId);

                    if (serie != null)
                    {
                        {
                            serie.SeriesTitle = serieDto.SeriesTitle;
                            serie.ReleaseYear = serieDto.ReleaseYear;
                            serie.FirstAired = serieDto.FirstAired;
                            serie.Genres = serieDto.Genres;
                            serie.ImageUrl = serieDto.ImageUrl;
                        }
                        ;

                        _db.Series.Update(serie);
                        _db.SaveChanges();

                        _response.Result = serieDto;
                        _response.Message = $"La serie {serie.SeriesTitle} ha sido actualizada correctamente";
                    }
                }
                else
                {
                    _response.IsSuccess = false;
                    _response.Message = "La serie no puede ser nulo";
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
                    Series? series = _db.Series.FirstOrDefault(u => u.SeriesServiceId == id);
                    if (series != null)
                    {
                        //if (!string.IsNullOrEmpty(game?.ImageLocalPath))
                        //{
                        //    if (System.IO.File.Exists(product.ImageLocalPath))
                        //    {
                        //        System.IO.File.Delete(product.ImageLocalPath);
                        //    }
                        //}

                        _db.Series.Remove(series);
                        _db.SaveChanges();

                        _response.Result = true;
                        _response.Message = $"La serie {series.SeriesTitle} ha sido eliminada correctamente";
                    }
                    else
                    {
                        _response.IsSuccess = false;
                        _response.Message = $"La serie no ha sido no ha sido encontrada";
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
