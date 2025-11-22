using Archideco.CommonObject;
using Archideco.DAL.Business;
using Archideco.DAL.Context;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Archideo.WebApi.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ArticleProductServiceController : ControllerBase
    {
        ArticleProductBusiness articleProductBusiness = new ArticleProductBusiness();

        /// <summary>
        /// Article'a ürün ekler.
        /// </summary>
        [HttpPost("AddProductToArticle")]
        public string AddProductToArticle(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var articleIdStr = _parameters.FirstOrDefault(x => x.Key == "_articleId")?.Value;
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;
                var buttonUrl = _parameters.FirstOrDefault(x => x.Key == "_buttonUrl")?.Value;
                var buttonName = _parameters.FirstOrDefault(x => x.Key == "_buttonName")?.Value;

                if (string.IsNullOrWhiteSpace(articleIdStr) || string.IsNullOrWhiteSpace(productIdStr))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik (_articleId, _productId).",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var articleId = Convert.ToInt32(articleIdStr);
                var productId = Convert.ToInt32(productIdStr);

                // Product var mı kontrol et (aktifliği artık kontrol etmiyoruz)
                using (var context = new ArchidecoDbContext())
                {
                    var product = context.Products.FirstOrDefault(p => p.Id == productId);

                    if (product == null)
                    {
                        return JsonConvert.SerializeObject(new ApiResult()
                        {
                            Code = 404,
                            Message = "Ürün bulunamadı.",
                            Response = string.Empty,
                            Status = false
                        });
                    }
                }

                // Article'a ürün ekleme işlemi
                var result = articleProductBusiness.AddProductToArticle(articleId, productId, buttonUrl, buttonName);

                if (result)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürün article'a başarıyla eklendi.",
                        Response = string.Empty,
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 400,
                    Message = "Ürün article'a eklenemedi. Article bulunamadı.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Ürün eklenirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }


        /// <summary>
        /// Belirli bir article'ın tüm ürünlerini getirir
        /// </summary>
        [HttpPost("GetArticleWithProducts")]
        public string GetArticleWithProducts(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var articleIdStr = _parameters.FirstOrDefault(x => x.Key == "_articleId")?.Value;

                if (string.IsNullOrWhiteSpace(articleIdStr))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik (_articleId).",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var articleId = Convert.ToInt32(articleIdStr);
                var articleWithProducts = articleProductBusiness.GetArticleWithProducts(articleId);

                if (articleWithProducts != null && articleWithProducts.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürünler başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(articleWithProducts),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 404,
                    Message = "Bu article'da hiç ürün bulunamadı.",
                    Response = "[]",
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Ürünler getirilirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Article'dan ürün siler (soft delete)
        /// </summary>
        [HttpPost("RemoveProductFromArticle")]
        public string RemoveProductFromArticle(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var articleIdStr = _parameters.FirstOrDefault(x => x.Key == "_articleId")?.Value;
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;

                if (string.IsNullOrWhiteSpace(articleIdStr) || string.IsNullOrWhiteSpace(productIdStr))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik (_articleId, _productId).",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var articleId = Convert.ToInt32(articleIdStr);
                var productId = Convert.ToInt32(productIdStr);

                var result = articleProductBusiness.RemoveProductFromArticle(articleId, productId);

                if (result)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürün article'dan başarıyla silindi.",
                        Response = string.Empty,
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 404,
                    Message = "Ürün article'da bulunamadı veya article mevcut değil.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Ürün silinirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Tüm article'ları ve ürünlerini getirir
        /// </summary>
        [HttpPost("GetAllArticlesWithProducts")]
        public string GetAllArticlesWithProducts(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var articlesWithProducts = articleProductBusiness.GetAllArticlesWithProducts();

                if (articlesWithProducts != null && articlesWithProducts.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Article'lar ve ürünleri başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(articlesWithProducts),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 404,
                    Message = "Hiç article bulunamadı.",
                    Response = "[]",
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Article'lar getirilirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Article'dan ürünü kalıcı olarak siler (hard delete)
        /// </summary>
        [HttpPost("DeleteProductFromArticle")]
        public string DeleteProductFromArticle(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var articleIdStr = _parameters.FirstOrDefault(x => x.Key == "_articleId")?.Value;
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;

                if (string.IsNullOrWhiteSpace(articleIdStr) || string.IsNullOrWhiteSpace(productIdStr))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik (_articleId, _productId).",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var articleId = Convert.ToInt32(articleIdStr);
                var productId = Convert.ToInt32(productIdStr);

                var result = articleProductBusiness.DeleteProductFromArticle(articleId, productId);

                if (result)
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Ürün kalıcı olarak silindi.",
                        Response = string.Empty,
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 404,
                    Message = "Ürün bulunamadı veya silinemiyor.",
                    Response = string.Empty,
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Ürün silinirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }

        /// <summary>
        /// Belirli bir ürünün hangi article'larda kullanıldığını getirir
        /// </summary>
        [HttpPost("GetArticlesByProduct")]
        public string GetArticlesByProduct(List<ServiceParameterObject> _parameters)
        {
            try
            {
                var productIdStr = _parameters.FirstOrDefault(x => x.Key == "_productId")?.Value;

                if (string.IsNullOrWhiteSpace(productIdStr))
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 400,
                        Message = "Gerekli parametreler eksik (_productId).",
                        Response = string.Empty,
                        Status = false
                    });
                }

                var productId = Convert.ToInt32(productIdStr);
                var articles = articleProductBusiness.GetArticlesByProduct(productId);

                if (articles != null && articles.Any())
                {
                    return JsonConvert.SerializeObject(new ApiResult()
                    {
                        Code = 200,
                        Message = "Article'lar başarıyla getirildi.",
                        Response = JsonConvert.SerializeObject(articles),
                        Status = true
                    });
                }

                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 404,
                    Message = "Bu ürün hiçbir article'da bulunamadı.",
                    Response = "[]",
                    Status = false
                });
            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(new ApiResult()
                {
                    Code = 500,
                    Message = $"Article'lar getirilirken hata oluştu: {ex.Message}",
                    Response = string.Empty,
                    Status = false
                });
            }
        }
    }
}