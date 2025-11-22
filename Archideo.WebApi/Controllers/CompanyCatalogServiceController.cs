using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CompanyCatalogServiceController : ControllerBase
    {
        CompanyCatalogBusiness companyCatalogBusiness = CompanyCatalogBusiness.Instance;

        /// <summary>
        /// Firma katalogu ekleme işlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddCompanyCatalog")]
        public string AddCompanyCatalog(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                var title = _parameters.FirstOrDefault(x => x.Key == "_title")?.Value;
                var imageurl = _parameters.FirstOrDefault(x => x.Key == "_imageurl")?.Value;
                var fileurl = _parameters.FirstOrDefault(x => x.Key == "_fileurl")?.Value;

                var catalog = new Companycatalog()
                {
                    Companyid = companyid,
                    Title = title,
                    Imageurl = imageurl,
                    Fileurl = fileurl,
                    Createddate = DateTime.Now,
                    Isactive = true
                };

                catalog = companyCatalogBusiness.Add<Companycatalog>(catalog);

                if (catalog != null && catalog.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Katalog başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(catalog),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Katalog ekleme işlemi başarısız oldu.",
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
        /// Id'e göre firma katalogunu güncelleme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateCompanyCatalogById")]
        public string UpdateCompanyCatalogById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var catalog = companyCatalogBusiness.Get<Companycatalog>(id);

                if (catalog != null && catalog.Id > 0)
                {
                    catalog.Companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                    catalog.Title = _parameters.FirstOrDefault(x => x.Key == "_title")?.Value;
                    catalog.Imageurl = _parameters.FirstOrDefault(x => x.Key == "_imageurl")?.Value;
                    catalog.Fileurl = _parameters.FirstOrDefault(x => x.Key == "_fileurl")?.Value;
                    catalog.Isactive = Convert.ToBoolean(_parameters.FirstOrDefault(x => x.Key == "_isactive")?.Value ?? "true");

                    var updated = companyCatalogBusiness.Update<Companycatalog>(catalog);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Katalog başarıyla güncellendi.",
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
                        Message = "Güncellenecek katalog bulunamadı.",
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
        /// Id'e göre firma katalogunu getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetCompanyCatalogById")]
        public string GetCompanyCatalogById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var catalog = companyCatalogBusiness.Get<Companycatalog>(id);

                if (catalog != null && catalog.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Katalog başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(catalog),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Katalog bulunamadı.",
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
        /// Firma ID'sine göre katalogları getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetCatalogsByCompanyId")]
        public string GetCatalogsByCompanyId(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyid")?.Value);
                var catalogs = companyCatalogBusiness.GetAll<Companycatalog>()
                    .Where(x => x.Companyid == companyid && x.Isactive == true)
                    .OrderByDescending(x => x.Createddate)
                    .ToList();

                if (catalogs.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Kataloglar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(catalogs),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Bu firmaya ait katalog bulunamadı.",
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
        /// Id'e göre firma katalogunu sil
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteCompanyCatalogById")]
        public string DeleteCompanyCatalogById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var catalog = companyCatalogBusiness.Get<Companycatalog>(id);

                if (catalog != null && catalog.Id > 0)
                {
                    bool deleted = companyCatalogBusiness.Delete<Companycatalog>(catalog);

                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Katalog başarıyla silindi.",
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
                        Message = "Silinecek katalog bulunamadı.",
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
        /// Bütün firma kataloglarını getir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllCompanyCatalogs")]
        public string GetAllCompanyCatalogs()
        {
            try
            {
                var list = companyCatalogBusiness.GetAll<Companycatalog>()
                    .Where(x => x.Isactive == true)
                    .OrderByDescending(x => x.Createddate)
                    .ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Katalog listesi başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç katalog bulunamadı.",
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