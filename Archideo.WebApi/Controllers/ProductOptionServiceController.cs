using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Archideco.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Archideco.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductOptionServiceController : ControllerBase
    {
        ProductOptionBusiness optionBusiness = ProductOptionBusiness.Instance;

        [HttpPost("AddProductOption")]
        public string AddProductOption(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);
                var optionId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_optionid")?.Value);

                var entity = new Productoption()
                {
                   OptionId = optionId,
                   ProductId = productId,
                };

                entity = optionBusiness.Add<Productoption>(entity);

                if (entity != null && entity.ProductId > 0 && entity.OptionId > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürün opsiyonu başarıyla eklendi.",
                        Response = JsonConvert.SerializeObject(entity),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Ürün opsiyonu ekleme işlemi başarısız oldu.",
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
                    Message = "Ekleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("UpdateProductOptionById")]
        public string UpdateProductOptionById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);
                var optionId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_optionid")?.Value);

                var entity = optionBusiness.GetAll<Productoption>()
                     .FirstOrDefault(x => x.ProductId == productId && x.OptionId == optionId);


                if (entity != null)
                {
                    entity.Stock = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_stock")?.Value);

                    var updated = optionBusiness.Update<Productoption>(entity);

                    if (updated != null && updated.ProductId > 0 && updated.OptionId > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Ürün opsiyonu başarıyla güncellendi.",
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
                        Message = "Güncellenecek ürün opsiyonu bulunamadı.",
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
                    Message = "Güncelleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("DeleteProductOptionById")]
        public string DeleteProductOptionById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);
                var optionId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_optionid")?.Value);

                var entity = optionBusiness.GetAll<Productoption>()
                            .FirstOrDefault(x => x.ProductId == productId && x.OptionId == optionId);


                if (entity != null)
                {
                    bool deleted = optionBusiness.Delete<Productoption>(entity);

                    if (deleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Ürün opsiyonu başarıyla silindi.",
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
                        Message = "Silinecek ürün opsiyonu bulunamadı.",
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
                    Message = "Silme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetProductOptionById")]
        public string GetProductOptionById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);
                var optionId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_optionid")?.Value);

                var entity = optionBusiness.GetAll<Productoption>()
                    .FirstOrDefault(x => x.ProductId == productId && x.OptionId == optionId);


                if (entity != null)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürün opsiyonu başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(entity),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Ürün opsiyonu bulunamadı.",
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
                    Message = "Getirme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetAllProductOptions")]
        public string GetAllProductOptions()
        {
            try
            {
                var list = optionBusiness.GetAll<Productoption>().ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürün opsiyonları başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç ürün opsiyonu bulunamadı.",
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
                    Message = "Listeleme işlemi sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetOptionsByProductId")]
        public string GetOptionsByProductId(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productid")?.Value);

                // Ürüne ait optionları getir
                var list = optionBusiness.GetAll<Productoption>()
                    .Where(x => x.ProductId == productId)
                    .ToList();

                if (list.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürüne ait opsiyonlar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(list),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Bu ürüne ait opsiyon bulunamadı.",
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
                    Message = "Opsiyonları getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

    }
}
