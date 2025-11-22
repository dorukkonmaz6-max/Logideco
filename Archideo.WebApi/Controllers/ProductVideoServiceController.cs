using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Archideco.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductVideoServiceController : ControllerBase
    {
        ProductVideoBusiness videoBusiness = ProductVideoBusiness.Instance;

        [HttpPost("AddProductVideo")]
        public string AddProductVideo(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);
                var videourl = _parameters.FirstOrDefault(x => x.Key == "_videourl")?.Value;
                var videoname = _parameters.FirstOrDefault(x => x.Key == "_videoname")?.Value;
                var videosize = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_videosize")?.Value);
                var videoduration = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_videoduration")?.Value);
                var videoorder = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_videoorder")?.Value);
                var thumbnailurl = _parameters.FirstOrDefault(x => x.Key == "_thumbnailurl")?.Value;
                var titleturkish = _parameters.FirstOrDefault(x => x.Key == "_titleturkish")?.Value;
                var titleenglish = _parameters.FirstOrDefault(x => x.Key == "_titleenglish")?.Value;

                var entity = new Productvideo()
                {
                    Productid = productid,
                    Videourl = videourl,
                    Videoname = videoname,
                    Videosize = videosize,
                    Videoduration = videoduration,
                    Videoorder = videoorder,
                    Thumbnailurl = thumbnailurl,
                    Titleturkish = titleturkish,
                    Titleenglish = titleenglish,
                    Isactive = true,
                    Createddate = DateTime.Now
                };

                entity = videoBusiness.Add<Productvideo>(entity);

                if (entity != null && entity.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Video başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(entity),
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
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Ekleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("UpdateProductVideoById")]
        public string UpdateProductVideoById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var video = videoBusiness.Get<Productvideo>(id);

                if (video != null && video.Id > 0)
                {
                    video.Productid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);
                    video.Videourl = _parameters.FirstOrDefault(x => x.Key == "_videourl")?.Value;
                    video.Videoname = _parameters.FirstOrDefault(x => x.Key == "_videoname")?.Value;
                    video.Videosize = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_videosize")?.Value);
                    video.Videoduration = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_videoduration")?.Value);
                    video.Videoorder = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_videoorder")?.Value);
                    video.Thumbnailurl = _parameters.FirstOrDefault(x => x.Key == "_thumbnailurl")?.Value;
                    video.Titleturkish = _parameters.FirstOrDefault(x => x.Key == "_titleturkish")?.Value;
                    video.Titleenglish = _parameters.FirstOrDefault(x => x.Key == "_titleenglish")?.Value;
                    video.Isactive = true;

                    var updated = videoBusiness.Update<Productvideo>(video);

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
                            Message = "Video güncelleme başarısız oldu.",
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

        [HttpPost("DeleteProductVideoById")]
        public string DeleteProductVideoById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var video = videoBusiness.Get<Productvideo>(id);

                if (video != null && video.Id > 0)
                {
                    bool deleted = videoBusiness.Delete<Productvideo>(video);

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

        [HttpPost("GetProductVideoById")]
        public string GetProductVideoById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var video = videoBusiness.Get<Productvideo>(id);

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
            catch (Exception)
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

        [HttpPost("GetAllProductVideos")]
        public string GetAllProductVideos()
        {
            try
            {
                var list = videoBusiness.GetAll<Productvideo>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Videolar başarıyla getirildi.",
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
            catch (Exception)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Listeleme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetProductVideosByProductId")]
        public string GetProductVideosByProductId(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);

                var videos = videoBusiness
                    .GetAll<Productvideo>()
                    .Where(v => v.Productid == productId)
                    .OrderBy(v => v.Videoorder)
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
                        Message = "Bu ürüne ait video bulunamadı.",
                        Response = "[]",
                        Status = false
                    });
                }
            }
            catch (Exception)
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
