using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class FaqServiceController : ControllerBase
    {
        FaqBusiness faqBusiness = FaqBusiness.Instance;

        /// <summary>
        /// SSS Ekleme İşlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddFaq")]
        public string AddFaq(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var questionTurkish = _parameters.FirstOrDefault(x => x.Key == "_questionTurkish")?.Value;
                var questionEnglish = _parameters.FirstOrDefault(x => x.Key == "_questionEnglish")?.Value;
                var answerTurkish = _parameters.FirstOrDefault(x => x.Key == "_answerTurkish")?.Value;
                var answerEnglish = _parameters.FirstOrDefault(x => x.Key == "_answerEnglish")?.Value;

                var faq = new Faq()
                {
                    Questionturkish = questionTurkish,
                    Questionenglish = questionEnglish,
                    Answerturkish = answerTurkish,
                    Answerenglish = answerEnglish,
                    Isactive = true,
                    Createddate = DateTime.Now,
                    Updateddate = DateTime.Now
                };

                faq = faqBusiness.Add<Faq>(faq);

                if (faq != null && faq.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "SSS başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(faq),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "SSS ekleme işlemi başarısız oldu.",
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

        /// <summary>
        /// Id'e göre SSS Ekleme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetFaqById")]
        public string GetFaqById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var faq = faqBusiness.Get<Faq>(id);

                if (faq != null && faq.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "SSS başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(faq),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "SSS bulunamadı.",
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
                    Message = "SSS getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre SSS Update
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateFaqById")]
        public string UpdateFaqById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var faq = faqBusiness.Get<Faq>(id);

                if (faq != null && faq.Id > 0)
                {
                    faq.Questionturkish = _parameters.FirstOrDefault(x => x.Key == "_questionTurkish")?.Value;
                    faq.Questionenglish = _parameters.FirstOrDefault(x => x.Key == "_questionEnglish")?.Value;
                    faq.Answerturkish = _parameters.FirstOrDefault(x => x.Key == "_answerTurkish")?.Value;
                    faq.Answerenglish = _parameters.FirstOrDefault(x => x.Key == "_answerEnglish")?.Value;
                    faq.Updateddate = DateTime.Now;

                    var updated = faqBusiness.Update<Faq>(faq);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "SSS başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(updated),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "SSS güncelleme işlemi başarısız oldu.",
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
                        Message = "Güncellenecek SSS bulunamadı.",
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
                    Message = "SSS güncelleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Bütün SSS leri getirir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllFaqs")]
        public string GetAllFaqs()
        {
            try
            {
                var faqs = faqBusiness.GetAll<Faq>().ToList();

                if (faqs.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "SSS başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(faqs),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç SSS bulunamadı.",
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
                    Message = "SSS getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre SSS silme işlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteFaqById")]
        public string DeleteFaqById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var faq = faqBusiness.Get<Faq>(id);

                if (faq != null && faq.Id > 0)
                {
                    bool isDeleted = faqBusiness.Delete<Faq>(faq);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "SSS başarıyla silindi.",
                            Response = string.Empty,
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "SSS silme işlemi başarısız oldu.",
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
                        Message = "SSS bulunamadı, silme işlemi yapılamadı.",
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
                    Message = "SSS silme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
