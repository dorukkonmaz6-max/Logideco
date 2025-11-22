using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BrandServiceController : ControllerBase
    {
        BrandBusiness brandBusiness = BrandBusiness.Instance;

        /// <summary>
        /// Marka ekleme işlemi
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddBrand")]
        public string AddBrand(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var brandname = _parameters.FirstOrDefault(x => x.Key == "_brandname")?.Value;
                var brandcode = _parameters.FirstOrDefault(x => x.Key == "_brandcode")?.Value;
                var logourl = _parameters.FirstOrDefault(x => x.Key == "_logourl")?.Value;
                var description = _parameters.FirstOrDefault(x => x.Key == "_description")?.Value;

                var brand = new Brand()
                {
                    Brandname = brandname,
                    Brandcode = brandcode,
                    Logourl = logourl,
                    Description = description,
                    Isactive = true,
                    Createddate = DateTime.Now,
                    Updateddate = DateTime.Now
                };

                brand = brandBusiness.Add<Brand>(brand);

                if (brand != null && brand.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Marka başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(brand),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Marka ekleme işlemi başarısız oldu.",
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
        /// Id'ye göre marka güncelleme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateBrandById")]
        public string UpdateBrandById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var brand = brandBusiness.Get<Brand>(id);

                if (brand != null && brand.Id > 0)
                {
                    var brandname = _parameters.FirstOrDefault(x => x.Key == "_brandname")?.Value;
                    var brandcode = _parameters.FirstOrDefault(x => x.Key == "_brandcode")?.Value;
                    var logourl = _parameters.FirstOrDefault(x => x.Key == "_logourl")?.Value;
                    var description = _parameters.FirstOrDefault(x => x.Key == "_description")?.Value;

                    brand.Brandname = brandname;
                    brand.Brandcode = brandcode;
                    brand.Logourl = logourl;
                    brand.Description = description;
                    brand.Isactive = true;
                    brand.Updateddate = DateTime.Now;

                    var updated = brandBusiness.Update<Brand>(brand);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Marka başarıyla güncellendi.",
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
                        Message = "Güncellenecek marka bulunamadı.",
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
        /// Id'e göre marka silme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteBrandById")]
        public string DeleteBrandById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var brand = brandBusiness.Get<Brand>(id);

                if (brand != null && brand.Id > 0)
                {
                    bool isDeleted = brandBusiness.Delete<Brand>(brand);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Marka başarıyla silindi.",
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
                        Message = "Silinecek marka bulunamadı.",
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
        /// Id'e göre markayı getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetBrandById")]
        public string GetBrandById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var brand = brandBusiness.Get<Brand>(id);

                if (brand != null && brand.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Marka başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(brand),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Marka bulunamadı.",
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
                    Message = "Marka getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Bütün markaları getir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllBrands")]
        public string GetAllBrands()
        {
            try
            {
                var brands = brandBusiness.GetAll<Brand>().ToList();

                if (brands.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Markalar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(brands),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç marka bulunamadı.",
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
                    Message = $"Hata: {ex.Message} - StackTrace: {ex.StackTrace}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
    
}
