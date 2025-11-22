using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CompanyVideoServiceController : ControllerBase
    {
        CompanyVideoBusiness companyVideoBusiness = CompanyVideoBusiness.Instance;

        /// <summary>
        /// Firma videosu ekleme işlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddCompanyVideo")]
        public string AddCompanyVideo(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                var title = _parameters.FirstOrDefault(x => x.Key == "_title")?.Value;
                var videourl = _parameters.FirstOrDefault(x => x.Key == "_videourl")?.Value;
                var thumbnailurl = _parameters.FirstOrDefault(x => x.Key == "_thumbnailurl")?.Value;

                var video = new Companyvideo()
                {
                    Companyid = companyid,
                    Title = title,
                    Videourl = videourl,
                    Thumbnailurl = thumbnailurl,
                    Createddate = DateTime.Now,
                    Isactive = true
                };

                video = companyVideoBusiness.Add<Companyvideo>(video);

                if (video != null && video.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Video başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(video),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Video ekleme işlemi başarısız oldu.",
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
                    Message = "Beklenmedik bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre firma videosunu güncelleme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateCompanyVideoById")]
        public string UpdateCompanyVideoById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var video = companyVideoBusiness.Get<Companyvideo>(id);

                if (video != null && video.Id > 0)
                {
                    video.Companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                    video.Title = _parameters.FirstOrDefault(x => x.Key == "_title")?.Value;
                    video.Videourl = _parameters.FirstOrDefault(x => x.Key == "_videourl")?.Value;
                    video.Thumbnailurl = _parameters.FirstOrDefault(x => x.Key == "_thumbnailurl")?.Value;
                    video.Isactive = Convert.ToBoolean(_parameters.FirstOrDefault(x => x.Key == "_isactive")?.Value ?? "true");

                    var updated = companyVideoBusiness.Update<Companyvideo>(video);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Video başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(updated),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Güncelleme işlemi başarısız oldu.",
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
                        Message = "Güncellenecek video bulunamadı.",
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
                    Message = "Güncelleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre firma videosunu getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetCompanyVideoById")]
        public string GetCompanyVideoById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var video = companyVideoBusiness.Get<Companyvideo>(id);

                if (video != null && video.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Video başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(video),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Video bulunamadı.",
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
                    Message = "Getirme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Firma ID'sine göre videoları getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetVideosByCompanyId")]
        public string GetVideosByCompanyId(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                var videos = companyVideoBusiness.GetAll<Companyvideo>()
                    .Where(x => x.Companyid == companyid && x.Isactive == true)
                    .OrderByDescending(x => x.Createddate)
                    .ToList();

                if (videos.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Videolar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(videos),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Bu firmaya ait video bulunamadı.",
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
                    Message = "Listeleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre firma videosunu sil
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteCompanyVideoById")]
        public string DeleteCompanyVideoById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var video = companyVideoBusiness.Get<Companyvideo>(id);

                if (video != null && video.Id > 0)
                {
                    bool deleted = companyVideoBusiness.Delete<Companyvideo>(video);

                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Video başarıyla silindi.",
                            Response = string.Empty,
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Silme işlemi başarısız oldu.",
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
                        Message = "Silinecek video bulunamadı.",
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

        /// <summary>
        /// Bütün firma videolarını getir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllCompanyVideos")]
        public string GetAllCompanyVideos()
        {
            try
            {
                var list = companyVideoBusiness.GetAll<Companyvideo>()
                    .Where(x => x.Isactive == true)
                    .OrderByDescending(x => x.Createddate)
                    .ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Video listesi başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç video bulunamadı.",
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
                    Message = "Listeleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}