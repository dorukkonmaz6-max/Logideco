using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CompanyServiceController : ControllerBase
    {
        CompanyBusiness companyBusiness = CompanyBusiness.Instance;


        /// <summary>
        /// Firma ekleme işlemi
        /// </summary>
        [HttpPost("AddCompany")]
        public string AddCompany(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var companyname = _parameters.FirstOrDefault(x => x.Key == "_companyname")?.Value;
                var website = _parameters.FirstOrDefault(x => x.Key == "_website")?.Value;
                var districtidStr = _parameters.FirstOrDefault(x => x.Key == "_districtid")?.Value;
                var professiongroup = _parameters.FirstOrDefault(x => x.Key == "_professiongroup")?.Value;
                var taxnumber = _parameters.FirstOrDefault(x => x.Key == "_taxnumber")?.Value;
                var tradetitle = _parameters.FirstOrDefault(x => x.Key == "_tradetitle")?.Value;
                var descriptionturkish = _parameters.FirstOrDefault(x => x.Key == "_descriptionturkish")?.Value;
                var descriptionenglish = _parameters.FirstOrDefault(x => x.Key == "_descriptionenglish")?.Value;
                var featuredorderStr = _parameters.FirstOrDefault(x => x.Key == "_featuredorder")?.Value;
                var companyauthorized = _parameters.FirstOrDefault(x => x.Key == "_companyauthorized")?.Value;
                var origin = _parameters.FirstOrDefault(x => x.Key == "_origin")?.Value;
                var phone = _parameters.FirstOrDefault(x => x.Key == "_phone")?.Value;
                var fax = _parameters.FirstOrDefault(x => x.Key == "_fax")?.Value;
                var adress = _parameters.FirstOrDefault(x => x.Key == "_adress")?.Value;
                var twitter = _parameters.FirstOrDefault(x => x.Key == "_twitter")?.Value;
                var instagram = _parameters.FirstOrDefault(x => x.Key == "_instagram")?.Value;
                var facebook = _parameters.FirstOrDefault(x => x.Key == "_facebook")?.Value;
                var youtube = _parameters.FirstOrDefault(x => x.Key == "_youtube")?.Value;
                var linkedIn = _parameters.FirstOrDefault(x => x.Key == "_linkedIn")?.Value;
                var logourl = _parameters.FirstOrDefault(x => x.Key == "_logourl")?.Value;
                var coverimgurl = _parameters.FirstOrDefault(x => x.Key == "_coverimgurl")?.Value;

                int? districtid = null;
                if (int.TryParse(districtidStr, out int dId)) districtid = dId;

                int? featuredorder = null;
                if (int.TryParse(featuredorderStr, out int fOrder)) featuredorder = fOrder;

                var company = new Company()
                {
                    Companyname = companyname,
                    Website = website,
                    Districtid = districtid,
                    Professiongroup = professiongroup,
                    Taxnumber = taxnumber,
                    Tradetitle = tradetitle,
                    Descriptionturkish = descriptionturkish,
                    Descriptionenglish = descriptionenglish,
                    Registrationdate = DateTime.Now,
                    Isactive = true,
                    Featuredorder = featuredorder,
                    Companyauthorized = companyauthorized,
                    Origin = origin,
                    Phone = phone,
                    Fax = fax,
                    Adress = adress,
                    Twitter = twitter,
                    Instagram = instagram,
                    Facebook = facebook,
                    Youtube = youtube,
                    LinkedIn = linkedIn,
                    Logourl = logourl,
                    Coverimgurl = coverimgurl
                };

                var addedCompany = companyBusiness.Add<Company>(company);

                if (addedCompany != null && addedCompany.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Firma başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(addedCompany),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Firma ekleme işlemi başarısız oldu.",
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
                    Message = $"Hata: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'ye göre firma güncelleme işlemi
        /// </summary>
        [HttpPost("UpdateCompanyById")]
        public string UpdateCompanyById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;

                if (!int.TryParse(idStr, out int id))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Geçersiz Id parametresi.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var company = companyBusiness.Get<Company>(id);

                if (company != null && company.Id > 0)
                {
                    company.Companyname = _parameters.FirstOrDefault(x => x.Key == "_companyname")?.Value;
                    company.Website = _parameters.FirstOrDefault(x => x.Key == "_website")?.Value;

                    var districtidStr = _parameters.FirstOrDefault(x => x.Key == "_districtid")?.Value;
                    if (int.TryParse(districtidStr, out int dId)) company.Districtid = dId;

                    company.Professiongroup = _parameters.FirstOrDefault(x => x.Key == "_professiongroup")?.Value;
                    company.Taxnumber = _parameters.FirstOrDefault(x => x.Key == "_taxnumber")?.Value;
                    company.Tradetitle = _parameters.FirstOrDefault(x => x.Key == "_tradetitle")?.Value;
                    company.Descriptionturkish = _parameters.FirstOrDefault(x => x.Key == "_descriptionturkish")?.Value;
                    company.Descriptionenglish = _parameters.FirstOrDefault(x => x.Key == "_descriptionenglish")?.Value;

                    var featuredorderStr = _parameters.FirstOrDefault(x => x.Key == "_featuredorder")?.Value;
                    if (int.TryParse(featuredorderStr, out int fOrder)) company.Featuredorder = fOrder;

                    company.Companyauthorized = _parameters.FirstOrDefault(x => x.Key == "_companyauthorized")?.Value;
                    company.Origin = _parameters.FirstOrDefault(x => x.Key == "_origin")?.Value;
                    company.Phone = _parameters.FirstOrDefault(x => x.Key == "_phone")?.Value;
                    company.Fax = _parameters.FirstOrDefault(x => x.Key == "_fax")?.Value;
                    company.Adress = _parameters.FirstOrDefault(x => x.Key == "_adress")?.Value;
                    company.Twitter = _parameters.FirstOrDefault(x => x.Key == "_twitter")?.Value;
                    company.Instagram = _parameters.FirstOrDefault(x => x.Key == "_instagram")?.Value;
                    company.Facebook = _parameters.FirstOrDefault(x => x.Key == "_facebook")?.Value;
                    company.Youtube = _parameters.FirstOrDefault(x => x.Key == "_youtube")?.Value;
                    company.LinkedIn = _parameters.FirstOrDefault(x => x.Key == "_linkedIn")?.Value;
                    company.Logourl = _parameters.FirstOrDefault(x => x.Key == "_logourl")?.Value;
                    company.Coverimgurl = _parameters.FirstOrDefault(x => x.Key == "_coverimgurl")?.Value;

                    company.Isactive = true;

                    var updated = companyBusiness.Update<Company>(company);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Firma başarıyla güncellendi.",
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
                        Message = "Güncellenecek firma bulunamadı.",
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
                    Message = $"Güncelleme sırasında hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'ye göre firma silme işlemi
        /// </summary>
        [HttpPost("DeleteCompanyById")]
        public string DeleteCompanyById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;

                if (!int.TryParse(idStr, out int id))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Geçersiz Id parametresi.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var company = companyBusiness.Get<Company>(id);

                if (company != null && company.Id > 0)
                {
                    var isDeleted = companyBusiness.Delete<Company>(company);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Firma başarıyla silindi.",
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
                        Message = "Silinecek firma bulunamadı.",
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
                    Message = $"Silme sırasında hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetCompanyById")]
        public string GetCompanyById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;

                if (!int.TryParse(idStr, out int id))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Geçersiz Id parametresi.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var companyDetail = companyBusiness.GetCompanyDetailById(id);

                if (companyDetail != null)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Firma başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(companyDetail), 
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 404,
                        Message = "Firma bulunamadı.",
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
                    Message = $"Firma getirme sırasında hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Bütün firmaları getirir
        /// </summary>
        [HttpPost("GetAllCompanies")]
        public string GetAllCompanies()
        {
            try
            {
                var list = companyBusiness.GetAllCompaniesWithRelations();

                if (list != null && list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Firmalar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Firma bulunamadı.",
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
                    Message = $"Firmalar getirme sırasında hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetCompanyLogoByCompanyId")]
        public string GetCompanyLogoByCompanyId([FromBody] List<ServiceParameterObject> _parameters)
        {
            try
            {
                if (_parameters == null)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Parametre listesi boş.",
                        Status = false
                    });
                }

                var idStr = _parameters.FirstOrDefault(x => x.Key == "_id")?.Value;

                if (!int.TryParse(idStr, out int id))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Geçersiz Id parametresi.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var companyLogoUrl = companyBusiness.GetCompanyLogoByCompanyId(id);


                if (!string.IsNullOrEmpty(companyLogoUrl))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Firma Logosu başarıyla getirildi.",
                        Response = companyLogoUrl,
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 404,
                        Message = "Firma Logosu bulunamadı.",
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
                    Message = $"Firma logosu getirme sırasında hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}
