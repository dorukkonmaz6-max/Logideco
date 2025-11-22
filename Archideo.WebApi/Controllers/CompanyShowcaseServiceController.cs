using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideco.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CompanyShowcaseServiceController : ControllerBase
    {
        CompanyShowcaseBusiness showcaseBusiness = CompanyShowcaseBusiness.Instance;

        /// <summary>
        /// Aktif vitrin kaydını getirir
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpPost("GetCurrentShowcase")]
        public string GetCurrentShowcase(List<ServiceParameterObject> parameters)
        {
            try
            {
                var showcase = showcaseBusiness.GetAll<Companyshowcase>().FirstOrDefault(x => x.Isactive == true);
                if (showcase != null && showcase.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Vitrin kaydı başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(showcase),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Vitrin kaydı bulunamadı.",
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
                    Message = "Vitrin kaydı getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


        [HttpPost("AddCompanyShowcase")]
        public string AddCompanyShowcase(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                var showcasetext = _parameters.FirstOrDefault(x => x.Key == "_showcasetext")?.Value;
                var buttontext = _parameters.FirstOrDefault(x => x.Key == "_buttontext")?.Value;
                var buttonurl = _parameters.FirstOrDefault(x => x.Key == "_buttonurl")?.Value;

                var entity = new Companyshowcase()
                {
                    Companyid = companyid,
                    Showcasetext = showcasetext,
                    Buttontext = buttontext,
                    Buttonurl = buttonurl,
                    Isactive = true,
                    Createddate = DateTime.Now,
                    Updateddate = DateTime.Now
                };

                entity = showcaseBusiness.Add<Companyshowcase>(entity);

                if (entity != null && entity.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Vitrin başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(entity),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Ekleme işlemi başarısız oldu.",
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
                    Message = "Ekleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("UpdateCompanyShowcaseById")]
        public string UpdateCompanyShowcaseById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var showcase = showcaseBusiness.Get<Companyshowcase>(id);

                if (showcase != null && showcase.Id > 0)
                {
                    var companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                    var showcasetext = _parameters.FirstOrDefault(x => x.Key == "_showcasetext")?.Value;
                    var buttontext = _parameters.FirstOrDefault(x => x.Key == "_buttontext")?.Value;
                    var buttonurl = _parameters.FirstOrDefault(x => x.Key == "_buttonurl")?.Value;

                    showcase.Companyid = companyid;
                    showcase.Showcasetext = showcasetext;
                    showcase.Buttontext = buttontext;
                    showcase.Buttonurl = buttonurl;
                    showcase.Isactive = true;
                    showcase.Updateddate = DateTime.Now;

                    var updated = showcaseBusiness.Update<Companyshowcase>(showcase);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Vitrin başarıyla güncellendi.",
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
                        Message = "Güncellenecek vitrin bulunamadı.",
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

        [HttpPost("DeleteCompanyShowcaseById")]
        public string DeleteCompanyShowcaseById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var showcase = showcaseBusiness.Get<Companyshowcase>(id);

                if (showcase != null && showcase.Id > 0)
                {
                    bool deleted = showcaseBusiness.Delete<Companyshowcase>(showcase);

                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Vitrin başarıyla silindi.",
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
                        Message = "Silinecek vitrin bulunamadı.",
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
                    Message = "Silme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetCompanyShowcaseById")]
        public string GetCompanyShowcaseById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var showcase = showcaseBusiness.Get<Companyshowcase>(id);

                if (showcase != null && showcase.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Vitrin başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(showcase),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Vitrin bulunamadı.",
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

        [HttpPost("GetAllCompanyShowcases")]
        public string GetAllCompanyShowcases()
        {
            try
            {
                var list = showcaseBusiness.GetAll<Companyshowcase>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Vitrinler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç vitrin bulunamadı.",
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
