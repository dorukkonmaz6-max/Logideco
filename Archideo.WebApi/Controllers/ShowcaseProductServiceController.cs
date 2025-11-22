using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ShowcaseproductServiceController : ControllerBase
    {
        ShowcaseProductBusiness showcaseproductBusiness = ShowcaseProductBusiness.Instance;

        [HttpPost("AddShowcaseProduct")]
        public string AddShowcaseProduct(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var showcaseid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_showcaseid")?.Value);
                var productid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);
                var displayorder = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_displayorder")?.Value);

                var showcaseProduct = new Showcaseproduct()
                {
                    Showcaseid = showcaseid,
                    Productid = productid,
                    Displayorder = displayorder,
                    Createddate = DateTime.Now
                };

                showcaseProduct = showcaseproductBusiness.Add<Showcaseproduct>(showcaseProduct);

                if (showcaseProduct != null && showcaseProduct.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Showcase ürünü başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(showcaseProduct),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Showcase ürünü ekleme işlemi başarısız oldu.",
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
                    Message = "Showcase ürünü eklenirken hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("UpdateShowcaseProductById")]
        public string UpdateShowcaseProductById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var showcaseProduct = showcaseproductBusiness.Get<Showcaseproduct>(id);

                if (showcaseProduct != null && showcaseProduct.Id > 0)
                {
                    showcaseProduct.Showcaseid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_showcaseid")?.Value);
                    showcaseProduct.Productid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);
                    showcaseProduct.Displayorder = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_displayorder")?.Value);
                    showcaseProduct.Createddate = DateTime.Now;

                    var updated = showcaseproductBusiness.Update<Showcaseproduct>(showcaseProduct);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Showcase ürünü başarıyla güncellendi.",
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

        [HttpPost("DeleteShowcaseProductById")]
        public string DeleteShowcaseProductById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var showcaseProduct = showcaseproductBusiness.Get<Showcaseproduct>(id);

                if (showcaseProduct != null && showcaseProduct.Id > 0)
                {
                    bool isDeleted = showcaseproductBusiness.Delete<Showcaseproduct>(showcaseProduct);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Showcase ürünü başarıyla silindi.",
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

        [HttpPost("GetShowcaseProductById")]
        public string GetShowcaseProductById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var id = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_id")?.Value);
                var showcaseProduct = showcaseproductBusiness.Get<Showcaseproduct>(id);

                if (showcaseProduct != null && showcaseProduct.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Showcase ürünü başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(showcaseProduct),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Showcase ürünü bulunamadı.",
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

        [HttpPost("GetAllShowcaseProducts")]
        public string GetAllShowcaseProducts()
        {
            try
            {
                var list = showcaseproductBusiness.GetAll<Showcaseproduct>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Showcase ürünleri başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiçbir veri bulunamadı.",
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
