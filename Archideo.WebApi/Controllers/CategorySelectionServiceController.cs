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
    public class CategorySelectionServiceController : ControllerBase
    {
        private readonly ProductCategoryBusiness productcategoryBusiness = ProductCategoryBusiness.Instance;

        /// <summary>
        /// Ürüne kategori ataması yapar 
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("SaveCategorySelection")]
        public string SaveCategorySelection(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "productId")?.Value;
                var categoryIdStr = _parameters.FirstOrDefault(x => x.Key == "categoryId")?.Value;

                if (string.IsNullOrEmpty(productIdStr) || string.IsNullOrEmpty(categoryIdStr))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "ProductId ve CategoryId zorunludur.",
                        Status = false,
                        Response = null
                    });
                }

                if (!int.TryParse(productIdStr, out int productId) || !int.TryParse(categoryIdStr, out int categoryId))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "ProductId ve CategoryId geçerli sayısal değer olmalıdır.",
                        Status = false,
                        Response = null
                    });
                }

                var productCategory = new Productcategory()
                {
                    ProductId = productId,
                    CategoryId = categoryId
                };

                productCategory = productcategoryBusiness.Add<Productcategory>(productCategory);

                if (productCategory != null && productCategory.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Kategori seçimi başarıyla kaydedildi.",
                        Status = true,
                        Response = JsonConvert.SerializeObject(productCategory)
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 500,
                        Message = "Kategori seçimi kaydedilemedi.",
                        Status = false,
                        Response = null
                    });
                }
            }
            catch (Exception ex)
            {
                var errorMessage = $"Ana Hata: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $" | İç Hata: {ex.InnerException.Message}";
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = errorMessage,
                    Status = false,
                    Response = null
                });
            }
        }
        /// <summary>
        /// Ürünün kategorisini günceller 
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateCategorySelection")]
        public string UpdateCategorySelection(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;
                var categoryIdStr = _parameters.FirstOrDefault(x => x.Key == "_categoryId")?.Value;

                if (string.IsNullOrEmpty(productIdStr) || string.IsNullOrEmpty(categoryIdStr))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "ProductId ve CategoryId zorunludur.",
                        Status = false,
                        Response = null
                    });
                }

                if (!int.TryParse(productIdStr, out int productId) || !int.TryParse(categoryIdStr, out int categoryId))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "ProductId ve CategoryId geçerli sayısal değer olmalıdır.",
                        Status = false,
                        Response = null
                    });
                }

                // Aynı productId için kayıt var mı?
                var existing = productcategoryBusiness.GetAll<Productcategory>().FirstOrDefault(x => x.ProductId == productId);

                if (existing != null)
                {
                    existing.CategoryId = categoryId;
                    var updated = productcategoryBusiness.Update<Productcategory>(existing);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Kategori güncelleme başarılı.",
                            Status = true,
                            Response = JsonConvert.SerializeObject(updated)
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 500,
                            Message = "Kategori güncelleme başarısız.",
                            Status = false,
                            Response = null
                        });
                    }
                }
                else
                {
                    // Hiç yoksa ekle
                    var newCategory = new Productcategory()
                    {
                        ProductId = productId,
                        CategoryId = categoryId
                    };
                    newCategory = productcategoryBusiness.Add<Productcategory>(newCategory);

                    if (newCategory != null && newCategory.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Kategori ekleme başarılı.",
                            Status = true,
                            Response = JsonConvert.SerializeObject(newCategory)
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 500,
                            Message = "Kategori ekleme başarısız.",
                            Status = false,
                            Response = null
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = "Beklenmedik hata: " + ex.Message,
                    Status = false,
                    Response = null
                });
            }
        }

    }
}
