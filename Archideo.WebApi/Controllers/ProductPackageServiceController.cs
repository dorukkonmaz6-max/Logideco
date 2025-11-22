using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Context;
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
    public class ProductPackageServiceController : ControllerBase
    {
        private readonly ProductPackageBusiness productPackageBusiness;

        public ProductPackageServiceController()
        {
            productPackageBusiness = new ProductPackageBusiness();
        }

        /// <summary>
        /// Pakete ürün ekler.
        /// </summary>
        [HttpPost("AddProductToPackage")]
        public string AddProductToPackage(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageIdStr = _parameters.FirstOrDefault(x => x.Key == "_packageId")?.Value;
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr) || string.IsNullOrWhiteSpace(productIdStr))
                {
                    return SerializeApiResult(400, "Gerekli parametreler eksik (_packageId, _productId).", string.Empty, false);
                }

                var packageId = Convert.ToInt32(packageIdStr);
                var productId = Convert.ToInt32(productIdStr);

                // Product var mı kontrol et
                using (var context = new ArchidecoDbContext())
                {
                    var product = context.Products.FirstOrDefault(p => p.Id == productId);

                    if (product == null)
                    {
                        return SerializeApiResult(404, "Ürün bulunamadı.", string.Empty, false);
                    }
                }

                var result = productPackageBusiness.AddProductToPackage(packageId, productId);

                if (result)
                {
                    return SerializeApiResult(200, "Ürün pakete başarıyla eklendi.", string.Empty, true);
                }

                return SerializeApiResult(400, "Ürün pakete eklenemedi. Paket bulunamadı veya ürün zaten pakette mevcut.", string.Empty, false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Ürün eklenirken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// Pakete birden fazla ürün ekler.
        /// </summary>
        [HttpPost("AddMultipleProductsToPackage")]
        public string AddMultipleProductsToPackage(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageIdStr = _parameters.FirstOrDefault(x => x.Key == "_packageId")?.Value;
                var productIdsStr = _parameters.FirstOrDefault(x => x.Key == "_productIds")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr) || string.IsNullOrWhiteSpace(productIdsStr))
                {
                    return SerializeApiResult(400, "Gerekli parametreler eksik (_packageId, _productIds).", string.Empty, false);
                }

                var packageId = Convert.ToInt32(packageIdStr);
                var productIds = JsonConvert.DeserializeObject<List<int>>(productIdsStr);

                if (productIds == null || !productIds.Any())
                {
                    return SerializeApiResult(400, "Ürün ID listesi boş olamaz.", string.Empty, false);
                }

                var result = productPackageBusiness.AddMultipleProductsToPackage(packageId, productIds);

                if (result)
                {
                    return SerializeApiResult(200, "Ürünler pakete başarıyla eklendi.", string.Empty, true);
                }

                return SerializeApiResult(400, "Ürünler pakete eklenemedi. Paket bulunamadı.", string.Empty, false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Ürünler eklenirken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

        /// <summary>
        // API Controller metodu
        /// <summary>
        /// Paketteki ürünleri resimleriyle birlikte getirir.
        /// </summary>
        [HttpPost("GetPackageProductsWithImages")]
        public string GetPackageProductsWithImages(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageIdStr = _parameters.FirstOrDefault(x => x.Key == "_packageId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr))
                {
                    return SerializeApiResult(400, "Gerekli parametreler eksik (_packageId).", string.Empty, false);
                }

                var packageId = Convert.ToInt32(packageIdStr);
                var products = productPackageBusiness.GetPackageProductsWithImages(packageId);

                if (products != null && products.Any())
                {
                    return SerializeApiResult(200, "Ürünler başarıyla getirildi.", products, true);
                }

                return SerializeApiResult(404, "Bu pakette hiç ürün bulunamadı.", new List<Product>(), false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Ürünler getirilirken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// Paketten ürün kaldırır.
        /// </summary>
        [HttpPost("RemoveProductFromPackage")]
        public string RemoveProductFromPackage(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageIdStr = _parameters.FirstOrDefault(x => x.Key == "_packageId")?.Value;
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr) || string.IsNullOrWhiteSpace(productIdStr))
                {
                    return SerializeApiResult(400, "Gerekli parametreler eksik (_packageId, _productId).", string.Empty, false);
                }

                var packageId = Convert.ToInt32(packageIdStr);
                var productId = Convert.ToInt32(productIdStr);

                var result = productPackageBusiness.RemoveProductFromPackage(packageId, productId);

                if (result)
                {
                    return SerializeApiResult(200, "Ürün paketten başarıyla kaldırıldı.", string.Empty, true);
                }

                return SerializeApiResult(404, "Ürün pakette bulunamadı.", string.Empty, false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Ürün kaldırılırken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// Paketteki tüm ürünleri kaldırır.
        /// </summary>
        [HttpPost("RemoveAllProductsFromPackage")]
        public string RemoveAllProductsFromPackage(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageIdStr = _parameters.FirstOrDefault(x => x.Key == "_packageId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr))
                {
                    return SerializeApiResult(400, "Gerekli parametreler eksik (_packageId).", string.Empty, false);
                }

                var packageId = Convert.ToInt32(packageIdStr);
                var result = productPackageBusiness.RemoveAllProductsFromPackage(packageId);

                if (result)
                {
                    return SerializeApiResult(200, "Paketteki tüm ürünler başarıyla kaldırıldı.", string.Empty, true);
                }

                return SerializeApiResult(404, "Pakette ürün bulunamadı.", string.Empty, false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Ürünler kaldırılırken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// Paketin detaylı bilgilerini ürünleriyle birlikte getirir.
        /// </summary>
        [HttpPost("GetPackageDetailWithProducts")]
        public string GetPackageDetailWithProducts(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageIdStr = _parameters.FirstOrDefault(x => x.Key == "_packageId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr))
                {
                    return SerializeApiResult(400, "Gerekli parametreler eksik (_packageId).", string.Empty, false);
                }

                var packageId = Convert.ToInt32(packageIdStr);
                var package = productPackageBusiness.GetPackageDetailWithProducts(packageId);

                if (package != null)
                {
                    return SerializeApiResult(200, "Paket detayları başarıyla getirildi.", package, true);
                }

                return SerializeApiResult(404, "Paket bulunamadı.", string.Empty, false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Paket detayları getirilirken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// Tüm aktif paketleri ürünleriyle birlikte getirir.
        /// </summary>
        [HttpPost("GetAllActivePackagesWithProducts")]
        public string GetAllActivePackagesWithProducts(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packages = productPackageBusiness.GetAllActivePackagesWithProducts();

                if (packages != null && packages.Any())
                {
                    return SerializeApiResult(200, "Paketler başarıyla getirildi.", packages, true);
                }

                return SerializeApiResult(404, "Hiç aktif paket bulunamadı.", "[]", false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Paketler getirilirken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// Tüm paketleri getirir (aktif/pasif).
        /// </summary>
        [HttpPost("GetAllPackages")]
        public string GetAllPackages(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packages = productPackageBusiness.GetAllPackages();

                if (packages != null && packages.Any())
                {
                    return SerializeApiResult(200, "Tüm paketler başarıyla getirildi.", packages, true);
                }

                return SerializeApiResult(404, "Hiç paket bulunamadı.", "[]", false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Paketler getirilirken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

       

        /// <summary>
        /// Bir ürünün hangi paketlerde olduğunu getirir.
        /// </summary>
        [HttpPost("GetPackagesByProductId")]
        public string GetPackagesByProductId(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;

                if (string.IsNullOrWhiteSpace(productIdStr))
                {
                    return SerializeApiResult(400, "Gerekli parametreler eksik (_productId).", string.Empty, false);
                }

                var productId = Convert.ToInt32(productIdStr);
                var packages = productPackageBusiness.GetPackagesByProductId(productId);

                if (packages != null && packages.Any())
                {
                    return SerializeApiResult(200, "Paketler başarıyla getirildi.", packages, true);
                }

                return SerializeApiResult(404, "Bu ürün hiçbir pakette bulunamadı.", "[]", false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Paketler getirilirken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// Paketteki ürün sayısını getirir.
        /// </summary>
        [HttpPost("GetProductCountInPackage")]
        public string GetProductCountInPackage(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageIdStr = _parameters.FirstOrDefault(x => x.Key == "_packageId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr))
                {
                    return SerializeApiResult(400, "Gerekli parametreler eksik (_packageId).", string.Empty, false);
                }

                var packageId = Convert.ToInt32(packageIdStr);
                var count = productPackageBusiness.GetProductCountInPackage(packageId);

                return SerializeApiResult(200, "Ürün sayısı başarıyla getirildi.", count.ToString(), true);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Ürün sayısı getirilirken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// Paketteki tüm ilişkileri getirir.
        /// </summary>
        [HttpPost("GetPackageProductRelations")]
        public string GetPackageProductRelations(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageIdStr = _parameters.FirstOrDefault(x => x.Key == "_packageId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr))
                {
                    return SerializeApiResult(400, "Gerekli parametreler eksik (_packageId).", string.Empty, false);
                }

                var packageId = Convert.ToInt32(packageIdStr);
                var relations = productPackageBusiness.GetPackageProductRelations(packageId);

                if (relations != null && relations.Any())
                {
                    return SerializeApiResult(200, "Paket ilişkileri başarıyla getirildi.", relations, true);
                }

                return SerializeApiResult(404, "Bu pakette hiç ilişki bulunamadı.", "[]", false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Paket ilişkileri getirilirken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// Yeni paket oluşturur.
        /// </summary>
        [HttpPost("CreatePackage")]
        public string CreatePackage(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageName = _parameters.FirstOrDefault(x => x.Key == "_packageName")?.Value;
                var description = _parameters.FirstOrDefault(x => x.Key == "_description")?.Value;
                var buttonText = _parameters.FirstOrDefault(x => x.Key == "_buttonText")?.Value;
                var buttonUrl = _parameters.FirstOrDefault(x => x.Key == "_buttonUrl")?.Value;
                var displayOrderStr = _parameters.FirstOrDefault(x => x.Key == "_displayOrder")?.Value;
                var isActiveStr = _parameters.FirstOrDefault(x => x.Key == "_isActive")?.Value;

                if (string.IsNullOrWhiteSpace(packageName))
                {
                    return SerializeApiResult(400, "Paket adı gereklidir (_packageName).", string.Empty, false);
                }

                var package = new Productpackage
                {
                    Packagename = packageName ?? string.Empty,
                    Description = description ?? string.Empty,
                    Buttontext = buttonText ?? string.Empty,
                    Buttonurl = buttonUrl ?? string.Empty,
                    Displayorder = string.IsNullOrWhiteSpace(displayOrderStr) ? 0 : Convert.ToInt32(displayOrderStr),
                    Isactive = string.IsNullOrWhiteSpace(isActiveStr) ? true : Convert.ToBoolean(isActiveStr),
                    Createddate = DateTime.UtcNow,
                    Updateddate = DateTime.UtcNow
                };

                var packageId = productPackageBusiness.CreatePackage(package);

                return SerializeApiResult(200, "Paket başarıyla oluşturuldu.", packageId.ToString(), true);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Paket oluşturulurken hata oluştu: {ex.Message} | Inner: {ex.InnerException?.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// Paketi günceller.
        /// </summary>
        [HttpPost("UpdatePackage")]
        public string UpdatePackage(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageIdStr = _parameters.FirstOrDefault(x => x.Key == "_packageId")?.Value;
                var packageName = _parameters.FirstOrDefault(x => x.Key == "_packageName")?.Value;
                var description = _parameters.FirstOrDefault(x => x.Key == "_description")?.Value;
                var buttonText = _parameters.FirstOrDefault(x => x.Key == "_buttonText")?.Value;
                var buttonUrl = _parameters.FirstOrDefault(x => x.Key == "_buttonUrl")?.Value;
                var displayOrderStr = _parameters.FirstOrDefault(x => x.Key == "_displayOrder")?.Value;
                var isActiveStr = _parameters.FirstOrDefault(x => x.Key == "_isActive")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr))
                {
                    return SerializeApiResult(400, "Paket ID gereklidir (_packageId).", string.Empty, false);
                }

                var packageId = Convert.ToInt32(packageIdStr);

                var package = new Productpackage
                {
                    Id = packageId,
                    Packagename = packageName ?? string.Empty,
                    Description = description ?? string.Empty,
                    Buttontext = buttonText ?? string.Empty,
                    Buttonurl = buttonUrl ?? string.Empty,
                    Displayorder = string.IsNullOrWhiteSpace(displayOrderStr) ? 0 : Convert.ToInt32(displayOrderStr),
                    Isactive = string.IsNullOrWhiteSpace(isActiveStr) ? true : Convert.ToBoolean(isActiveStr)
                };

                var result = productPackageBusiness.UpdatePackage(package);

                if (result)
                {
                    return SerializeApiResult(200, "Paket başarıyla güncellendi.", string.Empty, true);
                }

                return SerializeApiResult(404, "Paket bulunamadı.", string.Empty, false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Paket güncellenirken hata oluştu: {ex.Message} | Inner: {ex.InnerException?.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// Paketi siler (hard delete).
        /// </summary>
        [HttpPost("DeletePackage")]
        public string DeletePackage(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var packageIdStr = _parameters.FirstOrDefault(x => x.Key == "_packageId")?.Value;

                if (string.IsNullOrWhiteSpace(packageIdStr))
                {
                    return SerializeApiResult(400, "Gerekli parametreler eksik (_packageId).", string.Empty, false);
                }

                var packageId = Convert.ToInt32(packageIdStr);
                var result = productPackageBusiness.DeletePackage(packageId);

                if (result)
                {
                    return SerializeApiResult(200, "Paket başarıyla silindi.", string.Empty, true);
                }

                return SerializeApiResult(404, "Paket bulunamadı.", string.Empty, false);
            }
            catch (Exception ex)
            {
                return SerializeApiResult(500, $"Paket silinirken hata oluştu: {ex.Message}", string.Empty, false);
            }
        }

        /// <summary>
        /// API sonuçlarını JSON formatına dönüştürür.
        /// </summary>
        private string SerializeApiResult(int code, string message, object response, bool status)
        {
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore
            };

            string responseString;
            if (response is string)
            {
                responseString = (string)response;
            }
            else
            {
                responseString = JsonConvert.SerializeObject(response, settings);
            }

            return JsonConvert.SerializeObject(new ApiResult()
            {
                Code = code,
                Message = message,
                Response = responseString,
                Status = status
            }, settings);
        }
        [HttpPost("GetPackageDetailWithProductsViewModel")]
        public string GetPackageDetailWithProductsViewModel(List<ServiceParameterObject> _parameters)
        {
            try
            {
                // 1. Gelen parametrelerden packageId'yi al
                var packageIdStr = _parameters.FirstOrDefault(x => x.Key == "_packageId")?.Value;

                // 2. Parametre geçerliliğini kontrol et
                if (string.IsNullOrWhiteSpace(packageIdStr))
                {
                    return SerializeApiResult(400, "Gerekli parametre eksik (_packageId).", string.Empty, false);
                }

                var packageId = Convert.ToInt32(packageIdStr);

                // 3. Business katmanındaki yeni metodu çağır
                // ÖNEMLİ: GetPackageDetailsViewModel metodunun ProductPackageBusiness sınıfı içinde olduğundan emin olun.
                var packageViewModel = productPackageBusiness.GetPackageDetailsViewModel(packageId);

                // 4. Sonucu kontrol et ve API cevabını oluştur
                if (packageViewModel != null)
                {
                    // Başarılı ise ViewModel'i JSON olarak dön
                    return SerializeApiResult(200, "Paket detayları başarıyla getirildi.", packageViewModel, true);
                }

                // Paket bulunamadıysa 404 döndür
                return SerializeApiResult(404, "Paket bulunamadı.", string.Empty, false);
            }
            catch (Exception ex)
            {
                // Herhangi bir hata olursa 500 döndür
                return SerializeApiResult(500, $"Paket detayları getirilirken bir hata oluştu: {ex.Message}", string.Empty, false);
            }
        }
    }
}