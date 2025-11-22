using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class PrivacyAgreementServiceController : ControllerBase
    {
        PrivacyAgreementBusiness privacyAgreementBusiness = PrivacyAgreementBusiness.Instance;

        [HttpPost("AddPrivacyAgreement")]
        public string AddPrivacyAgreement(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var title = _parameters.FirstOrDefault(x => x.Key == "_title")?.Value;
                var text = _parameters.FirstOrDefault(x => x.Key == "_text")?.Value;

                var entity = new PrivacyAgreement()
                {
                    Title = title,
                    Text = text
                };

                var added = privacyAgreementBusiness.Add<PrivacyAgreement>(entity);

                if (added != null && added.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Gizlilik sözleşmesi başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(added),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Ekleme işlemi başarısız.",
                        Response = string.Empty,
                        Status = false
                    });
                }
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("UpdatePrivacyAgreement")]
        public string UpdatePrivacyAgreement(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                if (string.IsNullOrEmpty(idStr) || !int.TryParse(idStr, out int id))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Geçerli bir ID girilmedi.",
                        Status = false
                    });
                }

                var entity = privacyAgreementBusiness.Get<PrivacyAgreement>(id);

                if (entity != null && entity.Id > 0)
                {
                    entity.Title = _parameters.FirstOrDefault(x => x.Key == "_title")?.Value;
                    entity.Text = _parameters.FirstOrDefault(x => x.Key == "_text")?.Value;

                    var updated = privacyAgreementBusiness.Update<PrivacyAgreement>(entity);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Güncelleme işlemi başarılı.",
                            Response = JsonConvert.SerializeObject(updated),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Güncelleme başarısız.",
                            Status = false
                        });
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 404,
                        Message = "Kayıt bulunamadı.",
                        Status = false
                    });
                }
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Hata: {ex.Message}",
                    Status = false
                });
            }
        }

        [HttpPost("GetPrivacyAgreementById")]
        public string GetPrivacyAgreementById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var entity = privacyAgreementBusiness.Get<PrivacyAgreement>(id);

                if (entity != null && entity.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Kayıt başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(entity),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 404,
                        Message = "Kayıt bulunamadı.",
                        Status = false
                    });
                }
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Beklenmedik hata: {ex.Message}",
                    Status = false
                });
            }
        }

        [HttpPost("DeletePrivacyAgreement")]
        public string DeletePrivacyAgreement(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                if (string.IsNullOrEmpty(idStr) || !int.TryParse(idStr, out int id))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Geçerli bir ID girilmedi.",
                        Status = false
                    });
                }

                var entity = privacyAgreementBusiness.Get<PrivacyAgreement>(id);

                if (entity != null && entity.Id > 0)
                {
                    bool deleted = privacyAgreementBusiness.Delete<PrivacyAgreement>(entity);

                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Kayıt başarıyla silindi.",
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Silme işlemi başarısız.",
                            Status = false
                        });
                    }
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 404,
                        Message = "Silinecek kayıt bulunamadı.",
                        Status = false
                    });
                }
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Hata: {ex.Message}",
                    Status = false
                });
            }
        }

        [HttpPost("GetAllPrivacyAgreements")]
        public string GetAllPrivacyAgreements()
        {
            try
            {
                var list = privacyAgreementBusiness.GetAll<PrivacyAgreement>().ToList();

                if (list != null && list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Kayıtlar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 404,
                        Message = "Hiç kayıt bulunamadı.",
                        Status = false
                    });
                }
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Hata: {ex.Message}",
                    Status = false
                });
            }
        }
    }
}
