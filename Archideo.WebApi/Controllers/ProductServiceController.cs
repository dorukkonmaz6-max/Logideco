using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductServiceController : ControllerBase
    {
        ProductBusiness productBusiness = ProductBusiness.Instance;
        ProductImageBusiness productImageBusiness = ProductImageBusiness.Instance;


        /// <summary>
        /// Belirli bir firmaya (CompanyId) ait ürünleri getirir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetProductsByCompanyId")]
        public string GetProductsByCompanyId(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var companyId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyId")?.Value);

                var products = productBusiness
                    .GetAll<Product>()
                    .Where(p => p.Companyid == companyId)
                    .ToList();

                var productImages = productImageBusiness.GetAll<Productimage>().ToList();

                if (products.Any())
                {
                    var resultList = products.Select(p => new
                    {
                        p.Id,
                        p.Nameturkish,
                        p.Nameenglish,
                        p.Descriptionturkish,
                        p.Descriptionenglish,
                        ImageUrl = productImages
                            .Where(img => img.Productid == p.Id)
                            .OrderBy(img => img.Id)
                            .Select(img => img.Imageurl)
                            .FirstOrDefault() ?? "/images/default.png"
                    }).ToList();

                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Firmaya ait ürünler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(resultList),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Bu firmaya ait ürün bulunamadı.",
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

        [HttpPost("DeleteProductWithRelations")]
        public IActionResult DeleteProductWithRelations([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var productIdStr = parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;
                if (string.IsNullOrEmpty(productIdStr) || !int.TryParse(productIdStr, out int productId))
                {
                    return BadRequest(new { Status = false, Message = "Geçerli bir ürün ID gönderin." });
                }

                var result = ProductBusiness.Instance.DeleteProductWithRelations(productId);

                if (result)
                {
                    return Ok(new { Status = true, Message = "Ürün ve tüm ilişkili veriler silindi." });
                }
                else
                {
                    return BadRequest(new { Status = false, Message = "Ürün bulunamadı veya silinemedi." });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Status = false, Message = "Silme sırasında hata oluştu: " + ex.Message });
            }
        }


        /// <summary>
        /// Ürün ekleme işlemi yapar
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("AddNewProduct")]
        public string AddNewProduct(List<ServiceParameterObject> _parameters)
        {
            try
            {

                int? brandId = null;
                var brandIdStr = _parameters.FirstOrDefault(x => x.Key == "_brandId")?.Value;
                if (!string.IsNullOrEmpty(brandIdStr) && int.TryParse(brandIdStr, out int parsedBrandId))
                {
                    brandId = parsedBrandId;
                }

                int? collectionId = null;
                var collectionIdStr = _parameters.FirstOrDefault(x => x.Key == "_collectionId")?.Value;
                if (!string.IsNullOrEmpty(collectionIdStr) && int.TryParse(collectionIdStr, out int parsedCollectionId))
                {
                    collectionId = parsedCollectionId;
                }

                var productCode = _parameters.FirstOrDefault(x => x.Key == "_productCode")?.Value;
                var companyId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyId")?.Value);
                var descriptionEnglish = _parameters.FirstOrDefault(x => x.Key == "_descriptionEnglish")?.Value;
                var descriptionTurkish = _parameters.FirstOrDefault(x => x.Key == "_descriptionTurkish")?.Value;
                var nameTurkish = _parameters.FirstOrDefault(x => x.Key == "_nameTurkish")?.Value;
                var nameEnglish = _parameters.FirstOrDefault(x => x.Key == "_nameEnglish")?.Value;
                var minOrder = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_minOrder")?.Value);
                var deliveryTime = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_deliveryTime")?.Value);
                var isFeatured = _parameters.FirstOrDefault(x => x.Key == "_isFeatured");

                var product = new Product()
                {
                    Deliverytime = deliveryTime,
                    Minorder = minOrder,
                    Companyid = companyId,
                    Brandid = 1,
                    Collectionid = collectionId,
                    Productcode = productCode,
                    Nameturkish = nameTurkish,
                    Nameenglish = nameEnglish,
                    Descriptionenglish = descriptionEnglish,
                    Descriptionturkish = descriptionTurkish,
                    Createddate = DateTime.Now,
                    Updateddate = DateTime.Now,
                    Isactive = true,
                    Isfeatured = false,

                };
                product = productBusiness.Add<Product>(product);

                if (product != null && product.Id > 0)
                {
                    return JsonConvert.SerializeObject(

                        new ApiResult()
                        {
                            Code = 200,
                            Message = "Ürün başarıyla eklenmiştir.",
                            Response = JsonConvert.SerializeObject(product),
                            Status = true
                        }

                        );
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Ürün Ekleme İşlemi Başarısız",
                        Response = string.Empty,
                        Status = false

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
        /// Id'e göre product'ı getir
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("GetProductById")]
        public string GetProductById(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productId")?.Value);

                var product = productBusiness.Get<Product>(productId);

                if (product != null && product.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Başarılı",
                        Response = JsonConvert.SerializeObject(product),
                        Status = true

                    });

                }

                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Başarısız",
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
                    Message = "Beklenmedik Durum Oluştu",
                    Response = string.Empty,
                    Status = false
                });

            }
        }

        /// <summary>
        /// Id'e göre product günceller
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("UpdateProduct")]
        public string UpdateProduct(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productId")?.Value);
                var product = productBusiness.Get<Product>(productId);

                if (product != null && product.Id > 0)
                {
                    product.Productcode = _parameters.FirstOrDefault(x => x.Key == "_productCode")?.Value;
                    product.Companyid = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_companyId")?.Value);
                    product.Descriptionenglish = _parameters.FirstOrDefault(x => x.Key == "_descriptionEnglish")?.Value;
                    product.Descriptionturkish = _parameters.FirstOrDefault(x => x.Key == "_descriptionTurkish")?.Value;
                    product.Nameturkish = _parameters.FirstOrDefault(x => x.Key == "_nameTurkish")?.Value;
                    product.Nameenglish = _parameters.FirstOrDefault(x => x.Key == "_nameEnglish")?.Value;
                    product.Updateddate = DateTime.Now;
                    product.Isfeatured = false;

                    var updated = productBusiness.Update<Product>(product);

                    if (updated != null && updated.Id > 0)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Ürün Güncellemesi Başarılı Oldu.",
                            Response = JsonConvert.SerializeObject(updated),
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Ürün güncelleme işlemi başarısız oldu.",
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
                        Message = "Güncellenecek ürün bulunamadı.",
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
                    Message = "Ürün güncelleme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Id'e göre ürün silme işlemi yapar
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("DeleteProduct")]
        public string DeleteProduct(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productId")?.Value);
                var product = productBusiness.Get<Product>(productId);

                if (product != null && product.Id > 0)
                {
                    bool isDeleted = productBusiness.Delete<Product>(product);

                    if (isDeleted)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 200,
                            Message = "Ürün başarıyla silindi.",
                            Response = string.Empty,
                            Status = true
                        });
                    }
                    else
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 400,
                            Message = "Ürün silme işlemi başarısız oldu.",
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
                        Message = "Silinecek ürün bulunamadı.",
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
                    Message = "Ürün silme sırasında beklenmeyen bir hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Tüm ürünleri getirir
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetAllProducts")]
        public string GetAllProducts()
        {
            try
            {
                var products = productBusiness.GetAll<Product>().ToList();

                if (products.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürünler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(products),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Hiç ürün bulunamadı.",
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
                    Message = "Ürünleri getirme sırasında hata oluştu.",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        [HttpPost("GetProductDetail")]
        public string GetProductDetail(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productId = Convert.ToInt32(_parameters.FirstOrDefault(x => x.Key == "_productId")?.Value);
                var detail = productBusiness.GetProductDetail(productId);

                if (detail != null && detail.Product != null && detail.Product.Id > 0)
                {
                    var jsonSettings = new JsonSerializerSettings
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                    };

                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürün detayları başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(detail, jsonSettings),
                        Status = true
                    });

                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Ürün bulunamadı.",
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
        /// Ürünün aktiflik durumunu değiştirir (Isactive true/false)
        /// </summary>
        /// <param name="_parameters"></param>
        /// <returns></returns>
        [HttpPost("ToggleProductIsFeatured")]
        public string ToggleProductIsFeatured(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var idParam = _parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;
                var isFeaturedParam = _parameters.FirstOrDefault(x => x.Key == "_isFeatured")?.Value;

                if (string.IsNullOrWhiteSpace(idParam) || string.IsNullOrWhiteSpace(isFeaturedParam))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Eksik parametre gönderildi.",
                        Status = false
                    });
                }

                int id = Convert.ToInt32(idParam);
                bool isFeatured = Convert.ToBoolean(isFeaturedParam);

                var product = productBusiness.Get<Product>(id);

                if (product == null || product.Id <= 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 404,
                        Message = "Ürün bulunamadı.",
                        Status = false
                    });
                }


                product.Isfeatured = isFeatured;
                product.Updateddate = DateTime.Now;

                var updated = productBusiness.Update<Product>(product);

                if (updated != null && updated.Id > 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürünün aktiflik durumu başarıyla güncellendi.",
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Ürün güncellenemedi.",
                        Status = false
                    });
                }
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Beklenmedik bir hata oluştu: {ex.Message}",
                    Status = false
                });
            }
        }
        [HttpPost("GetAllProductDetails")]
        public string GetAllProductDetails()
        {
            try
            {
                var details = productBusiness.GetAllProductDetails();

                if (details != null && details.Count > 0)
                {
                    var jsonSettings = new Newtonsoft.Json.JsonSerializerSettings
                    {
                        ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
                    };

                    return Newtonsoft.Json.JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 200,
                        Message = "Tüm ürün detayları başarıyla getirildi.",
                        Status = true,
                        Response = Newtonsoft.Json.JsonConvert.SerializeObject(details, jsonSettings)
                    });
                }
                else
                {
                    return Newtonsoft.Json.JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 400,
                        Message = "Ürün bulunamadı.",
                        Status = false,
                        Response = string.Empty
                    });
                }
            }
            catch (Exception ex)
            {
                return Newtonsoft.Json.JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = $"Hata: {ex.Message}",
                    Status = false,
                    Response = string.Empty
                });
            }
        }
        [HttpPost("GetAllActiveProductsWithImages")]
        public string GetAllActiveProductsWithImages()
        {
            try
            {
                var products = productBusiness.GetAllActiveProductsWithImages();
                if (products != null && products.Count > 0)
                {
                    var jsonSettings = new Newtonsoft.Json.JsonSerializerSettings
                    {
                        ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
                    };
                    return Newtonsoft.Json.JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 200,
                        Message = "Aktif ürünler ve resimleri başarıyla getirildi.",
                        Status = true,
                        Response = Newtonsoft.Json.JsonConvert.SerializeObject(products, jsonSettings)
                    });
                }
                else
                {
                    return Newtonsoft.Json.JsonConvert.SerializeObject(new ApiResult
                    {
                        Code = 400,
                        Message = "Aktif ürün bulunamadı.",
                        Status = false,
                        Response = string.Empty
                    });
                }
            }
            catch (Exception ex)
            {
                return Newtonsoft.Json.JsonConvert.SerializeObject(new ApiResult
                {
                    Code = 500,
                    Message = $"Hata: {ex.Message}",
                    Status = false,
                    Response = string.Empty
                });
            }
        }

        /// <summary>
        /// Belirtilen firmaya ait, en son eklenen 4 aktif ürünün detaylı bilgisini getirir.
        /// </summary>
        /// <param name="_parameters">İstek parametreleri. İçinde '_companyId' anahtarlı bir değer olmalıdır.</param>
        /// <returns>Ürün detaylarını içeren ApiResult nesnesi.</returns>
        [HttpPost("GetLatestProductsByCompanyId")]
        public string GetLatestProductsByCompanyId(List<ServiceParameterObject> _parameters)
        {
            try
            {
                // 1. Parametreleri doğrula ve çıkar
                var companyIdParam = _parameters.FirstOrDefault(x => x.Key == "_companyId");
                if (companyIdParam == null || companyIdParam.Value == null || !int.TryParse(companyIdParam.Value, out int companyId) || companyId <= 0)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Geçerli bir '_companyId' parametresi sağlanmadı.",
                        Response = string.Empty,
                        Status = false
                    });
                }

                // 2. İş mantığını çağır (async metodu senkron ortamda çalıştırıyoruz)
                var productDetails = productBusiness.GetLatestProductsByCompanyAsync(companyId).GetAwaiter().GetResult();

                // 3. Sonuçları kontrol et ve API yanıtını oluştur
                if (productDetails != null && productDetails.Any())
                {
                    // ReferenceLoopHandling.Ignore, döngüsel referans hatalarını önler.
                    var jsonSettings = new JsonSerializerSettings
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
                    };

                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Firmaya ait en son ürünler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(productDetails, jsonSettings),
                        Status = true
                    });
                }
                else
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 404, // Not Found daha uygun bir kod
                        Message = "Bu firmaya ait aktif ürün bulunamadı.",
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
                    Message = $"Sunucu tarafında bir hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


    }
}
