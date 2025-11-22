using Archideco.ApiHelper;
using Archideco.DAL.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace ADMINPanelArchideco.Controllers
{
    public class ArticlesController : BaseController
    {

        public ArticlesController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AddArticle()
        {
            return View();
        }

        public IActionResult EditArticle()
        {
            return View();
        }

        [HttpPost]
        public JsonResult GetAllArticles()
        {
            var paramList = new List<ServiceParameterObject>();
            var url = ServiceUrl + "ArticleService/GetAllArticles";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);
            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new { Status = false, Message = "Hiç makale bulunamadı." });
        }

        [HttpPost]
        public JsonResult GetArticleById(int id)
        {
            var paramList = new List<ServiceParameterObject>()
            {
                new ServiceParameterObject("_id", id.ToString())
            };
            var url = ServiceUrl + "ArticleService/GetArticleByIdForAdmin";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);
            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new { Status = false, Message = "Makale bulunamadı." });
        }

        [HttpPost]
        public JsonResult AddArticle([FromBody] List<ServiceParameterObject> parameters)
        {
            var title = parameters.FirstOrDefault(p => p.Key == "_title")?.Value;
            var category = parameters.FirstOrDefault(p => p.Key == "_category")?.Value;
            var thumbnailUrl = parameters.FirstOrDefault(p => p.Key == "_thumbnailUrl")?.Value;
            var imageUrl = parameters.FirstOrDefault(p => p.Key == "_imageUrl")?.Value;
            var content = parameters.FirstOrDefault(p => p.Key == "_content")?.Value;
            var authorName = parameters.FirstOrDefault(p => p.Key == "_authorName")?.Value;
            var readTimeString = parameters.FirstOrDefault(p => p.Key == "_readTime")?.Value;

            int readTime = 0;
            int.TryParse(readTimeString, out readTime);

            var paramList = new List<ServiceParameterObject>()
            {
                new ServiceParameterObject("_title", title),
                new ServiceParameterObject("_category", category),
                new ServiceParameterObject("_thumbnailUrl", thumbnailUrl),
                new ServiceParameterObject("_imageUrl", imageUrl),
                new ServiceParameterObject("_content", content),
                new ServiceParameterObject("_authorName", authorName),
                new ServiceParameterObject("_readTime", readTime.ToString())
            };

            var url = ServiceUrl + "ArticleService/ArticleAdd";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
                return Json(apiResult);
            else
                return Json(new { Status = false, Message = "Makale ekleme başarısız." });
        }

        [HttpPost]
        public JsonResult UpdateArticleById([FromBody] List<ServiceParameterObject> parameters)
        {
            var id = parameters.FirstOrDefault(p => p.Key == "_id")?.Value;
            var title = parameters.FirstOrDefault(p => p.Key == "_title")?.Value;
            var category = parameters.FirstOrDefault(p => p.Key == "_category")?.Value;
            var thumbnailUrl = parameters.FirstOrDefault(p => p.Key == "_thumbnailUrl")?.Value;
            var imageUrl = parameters.FirstOrDefault(p => p.Key == "_imageUrl")?.Value;
            var content = parameters.FirstOrDefault(p => p.Key == "_content")?.Value;
            var authorName = parameters.FirstOrDefault(p => p.Key == "_authorName")?.Value;
            var readTimeStr = parameters.FirstOrDefault(p => p.Key == "_readTime")?.Value;

            int readTime = 0;
            int.TryParse(readTimeStr, out readTime);

            var paramList = new List<ServiceParameterObject>()
            {
                new ServiceParameterObject("_id", id),
                new ServiceParameterObject("_title", title),
                new ServiceParameterObject("_category", category),
                new ServiceParameterObject("_thumbnailUrl", thumbnailUrl),
                new ServiceParameterObject("_imageUrl", imageUrl),
                new ServiceParameterObject("_content", content),
                new ServiceParameterObject("_authorName", authorName),
                new ServiceParameterObject("_readTime", readTime.ToString())
            };

            var url = ServiceUrl + "ArticleService/UpdateArticleById";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
            {
                return Json(apiResult);
            }
            else
            {
                return Json(new { Status = false, Message = "Makale güncelleme işlemi başarısız." });
            }
        }

        /// <summary>
        /// Belirli bir article'ın tüm ürünlerini getirir (Cookie'den ID alır)
        /// </summary>
        [HttpPost]
        [Route("Articles/GetArticleWithProducts")]
        public JsonResult GetArticleWithProducts(int? articleId = null)
        {
            int id;

            // Önce POST ile gelen articleId parametresini kontrol et
            if (articleId.HasValue && articleId.Value > 0)
            {
                id = articleId.Value;
            }
            // Parametrede yoksa cookie'den almayı dene
            else
            {
                var articleIdStr = Request.Cookies["editingArticleId"];
                if (string.IsNullOrWhiteSpace(articleIdStr))
                {
                    return Json(new { Status = false, Message = "Article ID bulunamadı." });
                }
                if (!int.TryParse(articleIdStr, out id))
                {
                    return Json(new { Status = false, Message = "Geçersiz Article ID." });
                }
            }

            try
            {
                var paramList = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_articleId", id.ToString())
        };

                var url = ServiceUrl + "ArticleProductService/GetArticleWithProducts";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult != null && apiResult.Status)
                {
                    return Json(apiResult.Response);
                }

                return Json(new { Status = false, Message = "Bu article'da hiç ürün bulunamadı." });
            }
            catch (Exception ex)
            {
                // Loglama yapabilirsiniz
                return Json(new { Status = false, Message = "Bir hata oluştu: " + ex.Message });
            }
        }

        /// <summary>
        /// Article'a ürün ekler (Cookie'den article ID alır)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult AddProductToArticle(int productId, int articleId, string buttonUrl = null, string buttonName = null)
        {
            try
            {
                var paramList = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_articleId", articleId.ToString()),
            new ServiceParameterObject("_productId", productId.ToString())
        };

                if (!string.IsNullOrWhiteSpace(buttonUrl))
                    paramList.Add(new ServiceParameterObject("_buttonUrl", buttonUrl));

                if (!string.IsNullOrWhiteSpace(buttonName))
                    paramList.Add(new ServiceParameterObject("_buttonName", buttonName));

                var url = ServiceUrl + "ArticleProductService/AddProductToArticle";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün makaleye başarıyla eklendi." });
                }

                return Json(new { Status = false, Message = apiResult.Message ?? "Ürün eklenemedi." });
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Hata oluştu: " + ex.Message });
            }
        }

        /// <summary>
        /// Article'dan ürün siler - soft delete (Parametre veya Cookie'den article ID alır)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult RemoveProductFromArticle(int productId, int? articleId = null)
        {
            int id;

            // Önce POST ile gelen articleId parametresini kontrol et
            if (articleId.HasValue && articleId.Value > 0)
            {
                id = articleId.Value;
            }
            // Parametrede yoksa cookie'den almayı dene
            else
            {
                var articleIdStr = Request.Cookies["editingArticleId"];
                if (string.IsNullOrWhiteSpace(articleIdStr))
                {
                    return Json(new { Status = false, Message = "Article ID bulunamadı." });
                }
                if (!int.TryParse(articleIdStr, out id))
                {
                    return Json(new { Status = false, Message = "Geçersiz Article ID." });
                }
            }

            try
            {
                var paramList = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_articleId", id.ToString()),
            new ServiceParameterObject("_productId", productId.ToString())
        };

                var url = ServiceUrl + "ArticleProductService/RemoveProductFromArticle";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                if (apiResult != null && apiResult.Status)
                {
                    return Json(new { Status = true, Message = "Ürün başarıyla kaldırıldı." });
                }

                return Json(new { Status = false, Message = apiResult?.Message ?? "Ürün kaldırılamadı." });
            }
            catch (Exception ex)
            {
                // İsteğe bağlı loglama
                // _logger.LogError(ex, "RemoveProductFromArticle hatası - ArticleId: {ArticleId}, ProductId: {ProductId}", id, productId);

                return Json(new { Status = false, Message = "Bir hata oluştu: " + ex.Message });
            }
        }

        /// <summary>
        /// Article'dan ürünü kalıcı olarak siler - hard delete (Cookie'den article ID alır)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult DeleteProductFromArticle(int productId)
        {
            // Cookie'den article ID'yi al
            var articleIdStr = Request.Cookies["editingArticleId"];

            if (string.IsNullOrWhiteSpace(articleIdStr))
            {
                return Json(new { Status = false, Message = "Article ID cookie'de bulunamadı." });
            }

            if (!int.TryParse(articleIdStr, out int articleId))
            {
                return Json(new { Status = false, Message = "Geçersiz Article ID." });
            }

            var paramList = new List<ServiceParameterObject>
    {
        new ServiceParameterObject("_articleId", articleId.ToString()),
        new ServiceParameterObject("_productId", productId.ToString())
    };

            var url = ServiceUrl + "ArticleProductService/DeleteProductFromArticle";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            return Json(apiResult);
        }

        // Bu metodlar değişmeden kalabilir (cookie'ye ihtiyaç yok)
        [HttpPost]
        public JsonResult GetAllArticlesWithProducts()
        {
            var url = ServiceUrl + "ArticleProductService/GetAllArticlesWithProducts";
            var apiResult = ApiResult.SendPostRequestFromBody(url, new List<ServiceParameterObject>());

            if (apiResult.Status)
                return Json(apiResult.Response);

            return Json(new { Status = false, Message = "Hiç article bulunamadı." });
        }

        [HttpPost]
        public JsonResult GetArticlesByProduct(int productId)
        {
            var paramList = new List<ServiceParameterObject>
    {
        new ServiceParameterObject("_productId", productId.ToString())
    };

            var url = ServiceUrl + "ArticleProductService/GetArticlesByProduct";
            var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

            if (apiResult.Status)
                return Json(apiResult.Response);

            return Json(new { Status = false, Message = "Bu ürün hiçbir article'da bulunamadı." });
        }

        [HttpPost]
        public JsonResult GetAllActiveProductsWithImages()
        {
            try
            {
                var url = ServiceUrl + "ProductService/GetAllActiveProductsWithImages";
                var apiResult = ApiResult.SendPostRequestFromBody(url, new List<ServiceParameterObject>());

                if (apiResult.Status)
                {
                    // apiResult.Response zaten deserialize edilmiş obje
                    return Json(apiResult.Response);
                }

                return Json(new { Status = false, Message = "Aktif ürün bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Hata oluştu: " + ex.Message });
            }
        }
        // ESKİ METODUNUZU SİLİN VE YERİNE BUNU EKLEYİN

        // ArticlesController.cs içindeki DeleteArticle metodunu tamamen bununla değiştirin:

        [HttpPost] // Sadece bu attribute kalsın, diğerlerini silin
        public JsonResult DeleteArticle([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                var id = parameters.FirstOrDefault(p => p.Key == "_id")?.Value;

                if (string.IsNullOrEmpty(id))
                {
                    return Json(new { Status = false, Message = "Makale ID'si gereklidir." });
                }

                var paramList = new List<ServiceParameterObject>() { new ServiceParameterObject("_id", id) };
                var url = ServiceUrl + "ArticleService/DeleteArticleById";
                var apiResult = ApiResult.SendPostRequestFromBody(url, paramList);

                // Her durumda geçerli bir JSON nesnesi döndürdüğümüzden emin olalım
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Message = "Sunucu tarafında bir hata oluştu.", Detail = ex.Message });
            }
        }
        [HttpPost]
        public JsonResult ToggleArticleActive([FromBody] List<ServiceParameterObject> parameters)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== ToggleArticleActive CALLED ===");
                System.Diagnostics.Debug.WriteLine($"Parameters Count: {parameters?.Count}");

                if (parameters == null || !parameters.Any())
                {
                    return Json(new { status = false, message = "Parametre listesi boş." });
                }

                // Parametreleri logla
                foreach (var p in parameters)
                {
                    System.Diagnostics.Debug.WriteLine($"Param - Key: {p.Key}, Value: {p.Value}");
                }

                var idParam = parameters.FirstOrDefault(x => x.Key == "_id")?.Value;
                var isActiveParam = parameters.FirstOrDefault(x => x.Key == "_isActive")?.Value;

                System.Diagnostics.Debug.WriteLine($"ID Param: '{idParam}', IsActive Param: '{isActiveParam}'");

                if (string.IsNullOrEmpty(idParam) || string.IsNullOrEmpty(isActiveParam))
                {
                    return Json(new { status = false, message = "Eksik parametre gönderildi." });
                }

                var url = ServiceUrl + "ArticleService/ToggleArticleActive";

                System.Diagnostics.Debug.WriteLine($"Calling API: {url}");
                System.Diagnostics.Debug.WriteLine($"Param List Count: {parameters.Count}");

                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                System.Diagnostics.Debug.WriteLine($"API Result NULL?: {apiResult == null}");

                if (apiResult != null)
                {
                    System.Diagnostics.Debug.WriteLine($"API Status: {apiResult.Status}");
                    System.Diagnostics.Debug.WriteLine($"API Response: '{apiResult.Response}'");
                    System.Diagnostics.Debug.WriteLine($"API Response is NULL or Empty?: {string.IsNullOrEmpty(apiResult.Response)}");
                }

                // ÖNEMLİ: Response'un null olup olmadığını kontrol et
                if (apiResult != null && apiResult.Status)
                {
                    // Response null mı kontrol et
                    if (string.IsNullOrEmpty(apiResult.Response))
                    {
                        System.Diagnostics.Debug.WriteLine("WARNING: API Response is NULL or EMPTY!");
                        return Json(new
                        {
                            status = true,
                            message = "İşlem başarılı"
                        });
                    }

                    try
                    {
                        var responseObject = JsonConvert.DeserializeObject(apiResult.Response);
                        return Json(responseObject);
                    }
                    catch (Exception deserializeEx)
                    {
                        System.Diagnostics.Debug.WriteLine($"Deserialize Error: {deserializeEx.Message}");
                        return Json(new
                        {
                            status = true,
                            message = "İşlem başarılı.",
                            detail = "Response parse edilemedi"
                        });
                    }
                }
                else
                {
                    return Json(new
                    {
                        status = false,
                        message = "API çağrısı başarısız.",
                        detail = apiResult?.Response ?? "API yanıt vermedi"
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== EXCEPTION ===");
                System.Diagnostics.Debug.WriteLine($"Message: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");

                return Json(new
                {
                    status = false,
                    message = "Sunucu tarafında bir hata oluştu.",
                    detail = ex.Message
                });
            }
        }

    }
}