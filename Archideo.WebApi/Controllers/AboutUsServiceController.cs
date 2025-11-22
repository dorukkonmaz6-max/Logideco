using System;
using System.Collections.Generic;
using System.Linq; // FirstOrDefault, Any, ToList
using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AboutUsServiceController : ControllerBase
    {
        AboutUsBusiness aboutusBusiness = AboutUsBusiness.Instance;

        /// <summary>
        /// Hakkımızda bölümü ekler
        /// </summary>
        [HttpPost("AddAboutUs")]
        public string AddAboutUs(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var contentTr = _parameters.FirstOrDefault(x => x.Key == "_contentTurkish")?.Value;
                var contentEn = _parameters.FirstOrDefault(x => x.Key == "_contentEnglish")?.Value;
                var imageUrl = _parameters.FirstOrDefault(x => x.Key == "_imageUrl")?.Value;

                var about = new Aboutu
                {
                    Contentturkish = contentTr,
                    Contentenglish = contentEn,
                    Imageurl = imageUrl,
                    Isactive = true
                };

                about = aboutusBusiness.Add<Aboutu>(about);

                if (about != null && about.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 200,
                        Message = "Hakkımızda bilgisi başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(about),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 400,
                    Message = "Hakkımızda bilgisi ekleme işlemi başarısız oldu, daha sonra tekrar deneyiniz.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = "Hata (AddAboutUs): " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre hakkımızda bilgilerini günceller
        /// </summary>
        [HttpPost("UpdateAboutUsById")]
        public string UpdateAboutUsById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                var id = Convert.ToInt32(idStr);

                var about = aboutusBusiness.Get<Aboutu>(id);

                if (about != null && about.Id > 0)
                {
                    about.Contentturkish = _parameters.FirstOrDefault(x => x.Key == "_contentTurkish")?.Value;
                    about.Contentenglish = _parameters.FirstOrDefault(x => x.Key == "_contentEnglish")?.Value;
                    about.Imageurl = _parameters.FirstOrDefault(x => x.Key == "_imageUrl")?.Value;

                    var updatedAbout = aboutusBusiness.Update<Aboutu>(about);

                    if (updatedAbout != null && updatedAbout.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult
                        {
                            Code = 200,
                            Message = "Hakkımızda bilgisi başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(updatedAbout),
                            Status = true
                        });
                    }

                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 400,
                        Message = "Güncelleme işlemi başarısız oldu.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 400,
                    Message = "Güncellenecek veri bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = "Hata (UpdateAboutUsById): " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre Hakkımızda bilgilerini getirir
        /// </summary>
        [HttpPost("GetAboutUsById")]
        public string GetAboutUsById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                var id = Convert.ToInt32(idStr);

                var about = aboutusBusiness.Get<Aboutu>(id);

                if (about != null && about.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 200,
                        Message = "Hakkımızda bilgisi başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(about),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 400,
                    Message = "Hakkımızda bilgisi bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = "Hata (GetAboutUsById): " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre Hakkımızda silme işlemi yapar
        /// </summary>
        [HttpPost("DeleteAboutUsById")]
        public string DeleteAboutUsById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                var id = Convert.ToInt32(idStr);

                var about = aboutusBusiness.Get<Aboutu>(id);

                if (about != null && about.Id > 0)
                {
                    bool isDeleted = aboutusBusiness.Delete<Aboutu>(about);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult
                        {
                            Code = 200,
                            Message = "Silme başarılı.",
                            Response = string.Empty,
                            Status = true
                        });
                    }

                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 400,
                        Message = "Silme işlemi başarısız.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 400,
                    Message = "Veri bulunamadı, silme işlemi yapılamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = "Hata (DeleteAboutUsById): " + ex.Message,
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Tüm hakkımızda bilgilerini getirir
        /// </summary>
        [HttpPost("GetAllAboutUs")]
        public string GetAllAboutUs()
        {
            try
            {
                var aboutList = aboutusBusiness.GetAll<Aboutu>().ToList();

                if (aboutList.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 200,
                        Message = "Hakkımızda bilgileri başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(aboutList),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 400,
                    Message = "Herhangi bir hakkımızda bilgisi bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = $"Hata (GetAllAboutUs): {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
