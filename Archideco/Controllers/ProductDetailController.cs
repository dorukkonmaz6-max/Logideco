using Microsoft.AspNetCore.Mvc;
using Archideco.DAL.Business;
using Archideco.DAL.Models;
using Newtonsoft.Json;
using Archideco.ApiHelper;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace Archideco.Controllers
{
    public class ProductDetailController : BaseController
    {
        public ProductDetailController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index(int id)
        {
            var parameters = new List<ServiceParameterObject>()
        {
            new ServiceParameterObject("_productId", id.ToString())
        };

            var url = ServiceUrl + "ProductService/GetProductDetail";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status && apiResult.Response != null)
            {
                var detail = JsonConvert.DeserializeObject<ProductDetailViewModel>(apiResult.Response.ToString());

                if (detail != null && detail.Product != null && detail.Product.Id > 0)
                {
                    return View(detail);
                }
                else
                {
                    return NotFound("Ürün bulunamadı.");
                }
            }
            else
            {
                return NotFound("Ürün detayları getirilemedi.");
            }
        }
        [HttpPost]
        public JsonResult GetAllUserLists()
        {
            try
            {
                // Kullanıcı giriş yapmış mı, kontrol et
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                // Parametreleri oluştur
                var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_userId", userIdStr)
        };

                // API'ye POST isteği gönder
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserListService/GetAllUserLists",
                    parameters
                );

                // API yanıtını direkt döndür
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }
        [HttpPost]
        public JsonResult AddProductToUserList(int productId, string listName)
        {
            try
            {
                // Kullanıcı giriş yapmış mı, kontrol et
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                // Parametreleri kontrol et
                if (productId <= 0 || string.IsNullOrWhiteSpace(listName))
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz parametreler." });

                // Parametreleri oluştur
                var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_userId", userIdStr),
            new ServiceParameterObject("_productId", productId.ToString()),
            new ServiceParameterObject("_listName", listName)
        };

                // API'ye POST isteği gönder
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserListService/AddProductToUserList",
                    parameters
                );

                // API yanıtını direkt döndür
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }
        [HttpPost]
        public JsonResult CreateUserList(string listName)
        {
            try
            {
                // Kullanıcı giriş yapmış mı, kontrol et
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                // Liste adı kontrolü
                if (string.IsNullOrWhiteSpace(listName))
                    return Json(new { Status = false, Code = 400, Message = "Liste adı boş olamaz." });

                // Parametreleri oluştur
                var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_userId", userIdStr),
            new ServiceParameterObject("_listName", listName)
        };

                // API'ye POST isteği gönder
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserListService/CreateUserList",
                    parameters
                );

                // API yanıtını direkt döndür
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult FollowCompany(int companyId)
        {
            try
            {
                // Kullanıcı giriş yapmış mı, kontrol et
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                // CompanyId kontrolü
                if (companyId <= 0)
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz şirket ID." });

                // Parametreleri oluştur
                var parameters = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_userid", userIdStr),
                    new ServiceParameterObject("_companyid", companyId.ToString())
                };

                // API'ye POST isteği gönder
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserCompanyFollowService/AddFollow",
                    parameters
                );

                // API yanıtını direkt döndür
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }
        [HttpPost]
        public JsonResult CheckUserFollowingCompany(int companyId)
        {
            try
            {
                // Kullanıcı giriş yapmış mı, kontrol et
                var userIdStr = Request.Cookies["activeUserId"];
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                // CompanyId kontrolü
                if (companyId <= 0)
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz şirket ID." });

                // Parametreleri oluştur
                var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_userid", userIdStr),
            new ServiceParameterObject("_companyid", companyId.ToString())
        };

                // API'ye POST isteği gönder
                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserCompanyFollowService/IsUserFollowingCompany",
                    parameters
                );

                // Debug için log
                Console.WriteLine($"Check Follow API Result: {JsonConvert.SerializeObject(apiResult)}");

                // API yanıtını direkt döndür
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Check Follow Error: {ex.Message}");
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }

        public JsonResult UnfollowCompany(int companyId)
        {
            try
            {
                // ASP.NET Core'da çerez değeri doğrudan string olarak alınır.
                var userIdStr = Request.Cookies["activeUserId"];

                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                if (companyId <= 0)
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz firma ID." });

                // Kullanıcı ID'sinin geçerli bir sayı olup olmadığını kontrol etmek iyi bir pratiktir.
                if (!int.TryParse(userIdStr, out int userId))
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz kullanıcı ID formatı." });

                var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_userid", userId.ToString()),
            new ServiceParameterObject("_companyid", companyId.ToString())
        };

                var apiResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "UserCompanyFollowService/UnfollowUserCompany",
                    parameters
                );

                // API'den gelen yanıt zaten JSON formatında olduğu için doğrudan döndürebilirsiniz.
                // Eğer ApiResult.SendPostRequestFromBody zaten bir nesne dönüyorsa, Json() sarmalayıcısına gerek kalmayabilir.
                // Ancak JsonResult döndürmek için bu doğru bir kullanımdır.
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }

        /// <summary>
        /// Kullanıcının giriş yapıp yapmadığını kontrol eder
        /// </summary>
        [HttpPost]
        public JsonResult CheckUserLogin()
        {
            try
            {
                var userIdStr = GetCookie("activeUserId");
                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, IsLoggedIn = false, Message = "Kullanıcı giriş yapmamış." });

                return Json(new { Status = true, IsLoggedIn = true, UserId = userIdStr });
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, IsLoggedIn = false, Message = "Hata: " + ex.Message });
            }
        }

        /// <summary>
        /// Firmaya ürün üzerinden mesaj gönderir
        /// </summary>
        [HttpPost]
        public JsonResult SendMessageToCompany(int companyId, int productId, string message)
        {
            try
            {
                // Kullanıcı giriş kontrolü - MessagesController ile aynı yaklaşım
                var senderId = GetCookie("activeUserId");
                if (string.IsNullOrEmpty(senderId))
                    return Json(new { success = false, redirect = "/Login/Index", message = "Mesaj göndermek için giriş yapmalısınız." });

                // Parametreleri kontrol et (message opsiyonel, null/empty olabilir)
                if (companyId <= 0 || productId <= 0)
                    return Json(new { success = false, message = "Geçersiz şirket veya ürün bilgisi." });

                // Önce firma sahibinin kullanıcı ID'sini al
                var companyUserParams = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_companyId", companyId.ToString())
                };

                var companyUserResult = ApiResult.SendPostRequestFromBody(
                    ServiceUrl + "MessageService/GetUserIdWithCompanyId",
                    companyUserParams
                );

                if (!companyUserResult.Status || companyUserResult.Response == null)
                    return Json(new { success = false, message = "Firma sahibi bulunamadı." });

                var receiverData = JsonConvert.DeserializeObject<dynamic>(companyUserResult.Response.ToString());
                var receiverId = receiverData.Id.ToString();

                // İlk önce otomatik ürün kartı mesajını gönder
                var productCardMessage = $"[PRODUCT:{productId}]"; // Ürün ID'si ile işaretlenmiş mesaj
                var autoMessageParams = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_senderid", senderId),
                    new ServiceParameterObject("_receiverid", receiverId),
                    new ServiceParameterObject("_content", productCardMessage),
                    new ServiceParameterObject("_productid", productId.ToString())
                };

                var autoMessageUrl = ServiceUrl + "MessageService/AddMessage";
                var autoMessageResult = ApiResult.SendPostRequestFromBody(autoMessageUrl, autoMessageParams);

                if (!autoMessageResult.Status)
                {
                    return Json(new { success = false, message = "Ürün bilgisi gönderilemedi." });
                }

                // Ardından kullanıcının mesajını gönder (varsayılan mesaj veya kullanıcının yazdığı)
                var userMessage = string.IsNullOrWhiteSpace(message)
                    ? "Merhaba, ürün ile ilgili bilgi almak istiyorum."
                    : message;

                var messageParams = new List<ServiceParameterObject>
                {
                    new ServiceParameterObject("_senderid", senderId),
                    new ServiceParameterObject("_receiverid", receiverId),
                    new ServiceParameterObject("_content", userMessage),
                    new ServiceParameterObject("_productid", productId.ToString())
                };

                var url = ServiceUrl + "MessageService/AddMessage";
                var apiResult = ApiResult.SendPostRequestFromBody(url, messageParams);

                if (apiResult.Status && apiResult.Response != null)
                {
                    var addedMessage = JsonConvert.DeserializeObject<MessageViewModel>(apiResult.Response.ToString());
                    return Json(new { success = true, message = "Mesaj başarıyla gönderildi.", data = addedMessage });
                }
                else
                {
                    return Json(new { success = false, message = "Mesaj gönderilemedi." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

    }
}
