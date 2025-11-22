using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class FeaturedcompanyServiceController : ControllerBase
    {
        FeaturedCompanyBusiness featuredcompanyBusiness = FeaturedCompanyBusiness.Instance;

        /// <summary>
        /// Öne çıkarılan firma ekle
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddFeaturedCompany")]
        public string AddFeaturedCompany(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                var displayorder = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_displayorder")?.Value);
                var showcasetext = _parameters.FirstOrDefault(x => x.Key == "_showcasetext")?.Value;
                var buttontext = _parameters.FirstOrDefault(x => x.Key == "_buttontext")?.Value;
                var buttonurl = _parameters.FirstOrDefault(x => x.Key == "_buttonurl")?.Value;

                var entity = new Featuredcompany()
                {
                    Companyid = companyid,
                    Displayorder = displayorder,
                    Isactive = true,
                    Createddate = DateTime.Now,
                    Updateddate = DateTime.Now,
                    Showcasetext = showcasetext,
                    Buttontext = buttontext,
                    Buttonurl = buttonurl
                };

                entity = featuredcompanyBusiness.Add<Featuredcompany>(entity);

                if (entity != null && entity.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Öne çıkarılan firma başarıyla eklendi.",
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
                    Message = "Beklenmedik bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


        /// <summary>
        /// Id'e göre öne çıkarılan firma güncelle
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateFeaturedCompanyById")]
        public string UpdateFeaturedCompanyById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                var displayorder = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_displayorder")?.Value);
                var showcasetext = _parameters.FirstOrDefault(x => x.Key == "_showcasetext")?.Value;
                var buttontext = _parameters.FirstOrDefault(x => x.Key == "_buttontext")?.Value;
                var buttonurl = _parameters.FirstOrDefault(x => x.Key == "_buttonurl")?.Value;

                var entity = featuredcompanyBusiness.Get<Featuredcompany>(id);

                if (entity != null && entity.Id > 0)
                {
                    entity.Companyid = companyid;
                    entity.Displayorder = displayorder;
                    entity.Showcasetext = showcasetext;
                    entity.Buttontext = buttontext;
                    entity.Buttonurl = buttonurl;
                    entity.Isactive = true;
                    entity.Updateddate = DateTime.Now;

                    entity = featuredcompanyBusiness.Update<Featuredcompany>(entity);

                    if (entity != null && entity.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Öne çıkarılan firma başarıyla güncellendi.",
                            Response = JsonConvert.SerializeObject(entity),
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
                        Code = 404,
                        Message = "Güncellenecek veri bulunamadı.",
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
        /// Id'e göre öne çıkarılan firma sil
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteFeaturedCompanyById")]
        public string DeleteFeaturedCompanyById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var entity = featuredcompanyBusiness.Get<Featuredcompany>(id);

                if (entity != null && entity.Id > 0)
                {
                    bool deleted = featuredcompanyBusiness.Delete<Featuredcompany>(entity);

                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Silme işlemi başarılı.",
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
                        Message = "Silinecek veri bulunamadı.",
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
        /// Id'e göre öne çıkarılan firmayı getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetFeaturedCompanyById")]
        public string GetFeaturedCompanyById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var entity = featuredcompanyBusiness.Get<Featuredcompany>(id);

                if (entity != null && entity.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Veri başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(entity),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Veri bulunamadı.",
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
                    Message = "Veri getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Bütün öne çıkarılan firmaları getir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllFeaturedCompanies")]
        public string GetAllFeaturedCompanies()
        {
            try
            {
                var list = featuredcompanyBusiness.GetAll<Featuredcompany>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Veriler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç veri bulunamadı.",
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
                    Message = "Veriler getirilirken hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

[HttpPost("GetAllFeaturedCompanyDetails")]
            public string GetAllFeaturedCompanyDetails()
            {
                try
                {
                    var featuredList = featuredcompanyBusiness.GetAll<Featuredcompany>().ToList();

                    var companyBusiness = new CompanyBusiness();
                    var companyList = companyBusiness.GetAll<Company>().ToList();

                    if (featuredList.Any())
                    {
                        var combinedList = featuredList.Select(fc =>
                        {
                            var company = companyList.FirstOrDefault(c => c.Id == fc.Companyid);
                            return new
                            {
                                fc.Id,
                                fc.Companyid,
                                fc.Displayorder,
                                fc.Isactive,
                                fc.Showcasetext,
                                fc.Buttontext,
                                fc.Buttonurl,
                                CompanyName = company?.Companyname,
                                CompanyLogoUrl = company?.Logourl
                            };
                        }).ToList();
                    
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Veriler başarıyla getirildi.",
                            Response = JsonConvert.SerializeObject(combinedList),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Hiç veri bulunamadı.",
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
                        Message = "Veriler getirilirken hata oluştu.",
                        Response = ex.Message,
                        Status = false
                    });
                }
            }



        }

    }
    

