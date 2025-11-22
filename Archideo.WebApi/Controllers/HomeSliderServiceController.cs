using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class HomeSliderServiceController : ControllerBase
    {
        HomeSliderBusiness homesliderBusiness = HomeSliderBusiness.Instance;

        /// <summary>
        /// Slider için slide ekleme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddHomeslider")]
        public string AddHomeslider(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                var titleTurkish = _parameters.FirstOrDefault(x => x.Key == "_titleturkish")?.Value;
                var titleEnglish = _parameters.FirstOrDefault(x => x.Key == "_titleenglish")?.Value;
                var descriptionTurkish = _parameters.FirstOrDefault(x => x.Key == "_descriptionturkish")?.Value;
                var descriptionEnglish = _parameters.FirstOrDefault(x => x.Key == "_descriptionenglish")?.Value;
                var buttonTextTurkish = _parameters.FirstOrDefault(x => x.Key == "_buttontextturkish")?.Value;
                var buttonTextEnglish = _parameters.FirstOrDefault(x => x.Key == "_buttontextenglish")?.Value;
                var imageurl = _parameters.FirstOrDefault(x => x.Key == "_imageurl")?.Value;
                var buttonurl = _parameters.FirstOrDefault(x => x.Key == "_buttonurl")?.Value;

                var homeslider = new Homeslider()
                {
                    Titleturkish = titleTurkish,
                    Titleenglish = titleEnglish,
                    Descriptionturkish = descriptionTurkish,
                    Descriptionenglish = descriptionEnglish,
                    Buttontextturkish = buttonTextTurkish,
                    Buttontextenglish = buttonTextEnglish,
                    Buttonurl = buttonurl,
                    Imageurl = imageurl,
                    Isactive = true
                };

                homeslider = homesliderBusiness.Add<Homeslider>(homeslider);

                if (homeslider != null && homeslider.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Slider elemanı başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(homeslider),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Slider elemanı ekleme işlemi başarısız oldu.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (Exception)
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

        /// <summary>
        /// Id'e göre slide'ı getirir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetHomesliderById")]
        public string GetHomesliderById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var homeslider = homesliderBusiness.Get<Homeslider>(id);

                if (homeslider != null && homeslider.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Slider elemanı başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(homeslider),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Slider elemanı bulunamadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Slider elemanı getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre Slide'ı günceller
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateHomesliderById")]
        public string UpdateHomesliderById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var homeslider = homesliderBusiness.Get<Homeslider>(id);

                if (homeslider != null && homeslider.Id > 0)
                {
                    homeslider.Titleturkish = _parameters.FirstOrDefault(x => x.Key == "_titleturkish")?.Value;
                    homeslider.Titleenglish = _parameters.FirstOrDefault(x => x.Key == "_titleenglish")?.Value;
                    homeslider.Descriptionturkish = _parameters.FirstOrDefault(x => x.Key == "_descriptionturkish")?.Value;
                    homeslider.Descriptionenglish = _parameters.FirstOrDefault(x => x.Key == "_descriptionenglish")?.Value;
                    homeslider.Buttontextturkish = _parameters.FirstOrDefault(x => x.Key == "_buttontextturkish")?.Value;
                    homeslider.Buttontextenglish = _parameters.FirstOrDefault(x => x.Key == "_buttontextenglish")?.Value;
                    homeslider.Imageurl = _parameters.FirstOrDefault(x => x.Key == "_imageurl")?.Value;
                    homeslider.Buttonurl = _parameters.FirstOrDefault(x => x.Key == "_buttonurl")?.Value;
                    homeslider.Isactive = true;

                    var updated = homesliderBusiness.Update<Homeslider>(homeslider);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Slider elemanı başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(updated),
                            Status = true
                        });
                    }

                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Slider elemanı güncelleme işlemi başarısız oldu.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 400,
                    Message = "Güncellenecek slider elemanı bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Güncelleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Bütün slideları getirir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllHomesliders")]
        public string GetAllHomesliders()
        {
            try
            {
                var list = homesliderBusiness.GetAll<Homeslider>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Slider elemanları başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 400,
                    Message = "Herhangi bir slider elemanı bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Slider elemanları getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre slide silme işlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteHomesliderById")]
        public string DeleteHomesliderById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var homeslider = homesliderBusiness.Get<Homeslider>(id);

                if (homeslider != null && homeslider.Id > 0)
                {
                    bool isDeleted = homesliderBusiness.Delete<Homeslider>(homeslider);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Slider elemanı başarıyla silindi.",
                            Response = string.Empty,
                            Status = true
                        });
                    }

                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Slider elemanı silme işlemi başarısız oldu.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 400,
                    Message = "Silinecek slider elemanı bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Silme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
