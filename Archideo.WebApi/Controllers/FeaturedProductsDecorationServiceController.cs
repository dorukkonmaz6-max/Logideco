using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class FeaturedProductsDecorationServiceController : ControllerBase
    {
        FeaturedProductsDecorationBusiness featuredBusiness = FeaturedProductsDecorationBusiness.Instance;


        /// <summary>
        /// Öne çıkarılan ürün alanı dekorasyon kısmı ekleme
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddFeaturedProductDecoration")]
        public string AddFeaturedProductDecoration(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);
                var displayOrder = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_displayorder")?.Value);

                var featured = new Featuredproductsdecoration()
                {
                    Productid = productId,
                    Displayorder = displayOrder,
                    Isactive = true,
                    Createddate = DateTime.Now,
                    Updateddate = DateTime.Now
                };

                featured = featuredBusiness.Add<Featuredproductsdecoration>(featured);

                if (featured != null && featured.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Öne çıkarılan ürün başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(featured),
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
                    Message = "Beklenmeyen bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateFeaturedProductDecorationById")]
        public string UpdateFeaturedProductDecorationById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var featured = featuredBusiness.Get<Featuredproductsdecoration>(id);

                if (featured != null && featured.Id > 0)
                {
                    var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);
                    var displayOrder = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_displayorder")?.Value);

                    featured.Productid = productId;
                    featured.Displayorder = displayOrder;
                    featured.Isactive = true;
                    featured.Updateddate = DateTime.Now;

                    var updated = featuredBusiness.Update<Featuredproductsdecoration>(featured);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Öne çıkarılan ürün başarıyla güncellendi.",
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
                    Message = "Güncelleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("DeleteFeaturedProductDecorationById")]
        public string DeleteFeaturedProductDecorationById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var featured = featuredBusiness.Get<Featuredproductsdecoration>(id);

                if (featured != null && featured.Id > 0)
                {
                    bool isDeleted = featuredBusiness.Delete<Featuredproductsdecoration>(featured);

                    if (isDeleted)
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
                    Message = "Silme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetFeaturedProductDecorationById")]
        public string GetFeaturedProductDecorationById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var featured = featuredBusiness.Get<Featuredproductsdecoration>(id);

                if (featured != null && featured.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Veri başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(featured),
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

        [HttpPost("GetAllFeaturedProductDecorations")]
        public string GetAllFeaturedProductDecorations()
        {
            try
            {
                var featuredList = featuredBusiness.GetAll<Featuredproductsdecoration>().ToList();

                if (featuredList.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Veriler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(featuredList),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Herhangi bir veri bulunamadı.",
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
    }
}
