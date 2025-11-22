using Microsoft.AspNetCore.Mvc;

using Newtonsoft.Json;
using Archideco.ApiHelper;
using Archideco.DAL.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace Archideco.Controllers
{
    public class MobileProductDetailController : BaseController
    {
        public MobileProductDetailController(IWebHostEnvironment env, ICompositeViewEngine viewEngine, ILogger<BaseController> logger) : base(env, viewEngine, logger)
        {
        }

        public IActionResult Index(int id)
        {
            var model = GetProductDetailFromApi(id);

            if (model == null || model.Product == null)
            {
                return NotFound("Ürün bulunamadı.");
            }

            return View(model);
        }

        public IActionResult Detail(int id)
        {
            var model = GetProductDetailFromApi(id);

            if (model == null || model.Product == null)
            {
                return NotFound("Ürün bulunamadı.");
            }

            return View(model);
        }

        private ProductDetailViewModel? GetProductDetailFromApi(int productId)
        {
            var parameters = new List<ServiceParameterObject>
            {
                new ServiceParameterObject("_productId", productId.ToString())
            };

            var url = ServiceUrl + "ProductService/GetProductDetail";
            var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

            if (apiResult.Status && apiResult.Response != null)
            {
                var detail = JsonConvert.DeserializeObject<ProductDetailViewModel>(apiResult.Response.ToString());
                return detail;
            }

            return null;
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
                var userIdStr = Request.Cookies["activeUserId"];

                if (string.IsNullOrWhiteSpace(userIdStr))
                    return Json(new { Status = false, Code = 401, Message = "Oturum bulunamadı." });

                if (companyId <= 0)
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz firma ID." });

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

                return Json(apiResult);
            }
            catch (Exception ex)
            {
                return Json(new { Status = false, Code = 500, Message = "Hata: " + ex.Message });
            }
        }
        [HttpPost]
        public JsonResult GetLatestCompanyProducts(int companyId)
        {
            try
            {
                // 1. Company ID'nin geçerliliğini kontrol et.
                if (companyId <= 0)
                {
                    return Json(new { Status = false, Code = 400, Message = "Geçersiz şirket ID'si." });
                }

                // 2. API isteği için parametreleri oluştur.
                var parameters = new List<ServiceParameterObject>
        {
            new ServiceParameterObject("_companyId", companyId.ToString())
        };

                // 3. API'nin URL'ini belirle.
                var url = ServiceUrl + "ProductService/GetLatestProductsByCompanyId";

                // 4. API'ye POST isteğini gönder.
                var apiResult = ApiResult.SendPostRequestFromBody(url, parameters);

                // 5. API'den gelen yanıtı doğrudan istemciye geri döndür.
                return Json(apiResult);
            }
            catch (Exception ex)
            {
                // 6. Beklenmedik bir hata olursa standart hata mesajını döndür.
                return Json(new { Status = false, Code = 500, Message = "Sunucu tarafında bir hata oluştu: " + ex.Message });
            }
        }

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
    }
}
