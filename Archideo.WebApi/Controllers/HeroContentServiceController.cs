using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HeroContentServiceController : ControllerBase
    {
        HeroContentBusiness herocontentBusiness = HeroContentBusiness.Instance;

        [HttpPost("AddHeroContent")]
        public string AddHeroContent(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var maintitle = _parameters.FirstOrDefault(x => x.Key == "_maintitle")?.Value;
                var buttontext = _parameters.FirstOrDefault(x => x.Key == "_buttontext")?.Value;
                var buttonurl = _parameters.FirstOrDefault(x => x.Key == "_buttonurl")?.Value;

                var hero = new Herocontent()
                {
                    Maintitle = maintitle,
                    Buttontext = buttontext,
                    Buttonurl = buttonurl,
                    Isactive = true,
                    Createddate = DateTime.Now,
                    Updateddate = DateTime.Now
                };

                hero = herocontentBusiness.Add<Herocontent>(hero);

                if (hero != null && hero.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Hero içerik başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(hero),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hero içerik ekleme işlemi başarısız oldu.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Beklenmeyen hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("UpdateHeroContentById")]
        public IActionResult UpdateHeroContentById([FromBody] List<ServiceParameterObject> _parameters)
        {
            try
            {
                if (_parameters == null || !_parameters.Any())
                {
                    return BadRequest(new ApiResult { Code = 400, Message = "Parametreler boş.", Status = false });
                }

                var idParam = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                if (string.IsNullOrEmpty(idParam) || !int.TryParse(idParam, out int id))
                {
                    return BadRequest(new ApiResult { Code = 400, Message = "Geçersiz veya eksik ID.", Status = false });
                }

                var hero = herocontentBusiness.Get<Herocontent>(id);

                if (hero == null || hero.Id <= 0)
                {
                    return BadRequest(new ApiResult { Code = 400, Message = "Güncellenecek hero içerik bulunamadı.", Status = false });
                }

                hero.Maintitle = _parameters.FirstOrDefault(x => x.Key == "_maintitle")?.Value;
                hero.Buttontext = _parameters.FirstOrDefault(x => x.Key == "_buttontext")?.Value;
                hero.Buttonurl = _parameters.FirstOrDefault(x => x.Key == "_buttonurl")?.Value;
                hero.Updateddate = DateTime.Now;

                var updated = herocontentBusiness.Update<Herocontent>(hero);

                if (updated != null && updated.Id > 0)
                {
                    return Ok(new ApiResult
                    {
                        Code = 200,
                        Message = "Hero içerik başarıyla güncellendi.",
                        Response = JsonConvert.SerializeObject(updated),
                        Status = true
                    });
                }
                else
                {
                    return BadRequest(new ApiResult
                    {
                        Code = 400,
                        Message = "Hero içerik güncelleme işlemi başarısız oldu.",
                        Status = false
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResult
                {
                    Code = 500,
                    Message = "Güncelleme sırasında hata oluştu: " + ex.Message,
                    Status = false
                });
            }
        }


        [HttpPost("DeleteHeroContentById")]
        public string DeleteHeroContentById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var hero = herocontentBusiness.Get<Herocontent>(id);

                if (hero != null && hero.Id > 0)
                {
                    bool isDeleted = herocontentBusiness.Delete<Herocontent>(hero);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Hero içerik başarıyla silindi.",
                            Response = string.Empty,
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Hero içerik silme işlemi başarısız oldu.",
                            Response = string.Empty,
                            Status = false
                        });
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Silinecek hero içerik bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Silme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetHeroContentById")]
        public string GetHeroContentById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var hero = herocontentBusiness.Get<Herocontent>(id);

                if (hero != null && hero.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Hero içerik başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(hero),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hero içerik bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetAllHeroContents")]
        public string GetAllHeroContents()
        {
            try
            {
                var list = herocontentBusiness.GetAll<Herocontent>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Hero içerikler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç hero içerik bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
